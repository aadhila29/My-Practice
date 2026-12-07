using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Text;

namespace USBSharePro.Services;

/// <summary>
/// TLS host endpoint. The host certificate fingerprint must be verified by
/// the client out-of-band and pinned before pairing. Pairing code is a second factor.
/// </summary>
public sealed class SecureUsbHostService : IAsyncDisposable
{
    private readonly IUsbRedirectionDriver _driver;
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private X509Certificate2? _certificate;
    private string? _pairingCode;

    public SecureUsbHostService(IUsbRedirectionDriver? driver = null) =>
        _driver = driver ?? new DriverNotInstalledAdapter();

    public string? CertificateFingerprint { get; private set; }
    public int Port { get; private set; } = 45821;
    public bool IsRunning => _listener is not null;

    public Task StartAsync(int port = 45821, CancellationToken token = default)
    {
        if (IsRunning) throw new InvalidOperationException("USB host is already running.");
        if (port is < 1024 or > 65535) throw new ArgumentOutOfRangeException(nameof(port));
        _pairingCode = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)); // 8 hex chars
        _certificate = CreateEphemeralCertificate();
        CertificateFingerprint = SecureUsbProtocol.Sha256Hex(_certificate.RawData);
        Port = port;
        _cts = CancellationTokenSource.CreateLinkedTokenSource(token);
        _listener = new TcpListener(IPAddress.Any, port);
        try
        {
            _listener.Start();
            _ = AcceptLoopAsync(_cts.Token);
        }
        catch
        {
            _listener.Stop();
            _listener = null;
            _certificate?.Dispose();
            _certificate = null;
            _cts.Dispose();
            _cts = null;
            _pairingCode = null;
            CertificateFingerprint = null;
            throw;
        }
        return Task.CompletedTask;
    }

    // Display this code only to the local operator; do not log or send it in plaintext.
    public string GetPairingCodeForLocalDisplay() =>
        _pairingCode ?? throw new InvalidOperationException("Host is not running.");

    private async Task AcceptLoopAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested && _listener is not null)
            {
                var client = await _listener.AcceptTcpClientAsync(token);
                _ = HandleClientAsync(client, token);
            }
        }
        catch (OperationCanceledException) { }
        catch (ObjectDisposedException) { }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken token)
    {
        using (client)
        await using (var tls = new System.Net.Security.SslStream(client.GetStream(), false))
        {
            try
            {
                await tls.AuthenticateAsServerAsync(_certificate!, false,
                    System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13,
                    false);
                var hello = new UsbHostHello("USBSharePro/1", Environment.MachineName,
                    CertificateFingerprint!, new[] { "device-inventory", "usb-redirection-driver-required" });
                await SecureUsbProtocol.WriteLineAsync(tls, hello, token);

                var request = await SecureUsbProtocol.ReadLineAsync<UsbPairRequest>(tls, token);
                if (request.Type != "pair" || string.IsNullOrWhiteSpace(request.ClientNonce)) return;
                var expected = SecureUsbProtocol.HmacHex(_pairingCode!, $"client|{request.ClientName}|{request.ClientNonce}");
                if (!SecureUsbProtocol.FixedTimeHexEquals(expected, request.Proof)) return;

                var hostNonce = SecureUsbProtocol.B64(SecureUsbProtocol.RandomBytes(32));
                var responseProof = SecureUsbProtocol.HmacHex(_pairingCode!, $"host|{request.ClientNonce}|{hostNonce}");
                await SecureUsbProtocol.WriteLineAsync(tls, new UsbPairResponse("paired", hostNonce, responseProof), token);

                while (!token.IsCancellationRequested)
                {
                    var command = await SecureUsbProtocol.ReadLineAsync<UsbCommand>(tls, token);
                    if (command.Type == "list")
                    {
                        var devices = await _driver.GetShareableDevicesAsync(token);
                        await SecureUsbProtocol.WriteLineAsync(tls, new UsbListResponse("devices", devices.ToArray()), token);
                    }
                    else if (command.Type == "export-start")
                        await _driver.StartExportAsync(command.DeviceInstanceId, token);
                    else if (command.Type == "export-stop")
                        await _driver.StopExportAsync(command.DeviceInstanceId, token);
                    else
                        return;
                }
            }
            catch { /* Per-client errors must not stop the host listener. */ }
        }
    }

    private static X509Certificate2 CreateEphemeralCertificate()
    {
        using var rsa = RSA.Create(3072);
        var request = new CertificateRequest("CN=USBSharePro Host", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, false));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment, false));
        var cert = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5), DateTimeOffset.UtcNow.AddDays(30));
        return new X509Certificate2(cert.Export(X509ContentType.Pfx));
    }

    public async ValueTask DisposeAsync()
    {
        if (_cts is not null)
        {
            await _cts.CancelAsync();
            _listener?.Stop();
            _listener = null;
            _certificate?.Dispose();
            _certificate = null;
            _cts.Dispose();
            _cts = null;
            _pairingCode = null;
        }
    }
}
