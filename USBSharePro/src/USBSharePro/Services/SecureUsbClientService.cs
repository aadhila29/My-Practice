using System.Net.Sockets;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Authentication;

namespace USBSharePro.Services;

/// <summary>
/// Client requires an exact SHA-256 certificate fingerprint obtained from the
/// host operator through a trusted separate channel before it will pair.
/// </summary>
public sealed class SecureUsbClientService : IAsyncDisposable
{
    private TcpClient? _tcp;
    private System.Net.Security.SslStream? _tls;
    private string? _pairingCode;

    public async Task ConnectAndPairAsync(string hostIp, int port, string expectedFingerprint,
        string pairingCode, string clientName, CancellationToken token = default)
    {
        if (_tcp is not null) throw new InvalidOperationException("Already connected.");
        if (!System.Net.IPAddress.TryParse(hostIp, out _)) throw new ArgumentException("Enter a valid IP address.");
        if (string.IsNullOrWhiteSpace(expectedFingerprint) || string.IsNullOrWhiteSpace(pairingCode))
            throw new ArgumentException("Certificate fingerprint and pairing code are required.");

        _tcp = new TcpClient();
        await _tcp.ConnectAsync(hostIp, port, token);
        _tls = new System.Net.Security.SslStream(_tcp.GetStream(), false, (_, cert, _, errors) =>
        {
            if (cert is null || errors != SslPolicyErrors.RemoteCertificateChainErrors && errors != SslPolicyErrors.RemoteCertificateNameMismatch &&
                errors != (SslPolicyErrors.RemoteCertificateChainErrors | SslPolicyErrors.RemoteCertificateNameMismatch) &&
                errors != SslPolicyErrors.None) return false;
            var actual = SecureUsbProtocol.Sha256Hex(new X509Certificate2(cert).RawData);
            return string.Equals(actual, NormalizeFingerprint(expectedFingerprint), StringComparison.OrdinalIgnoreCase);
        });
        await _tls.AuthenticateAsClientAsync(new System.Net.Security.SslClientAuthenticationOptions
        {
            TargetHost = "USBSharePro Host",
            EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
        }, token);

        var hello = await SecureUsbProtocol.ReadLineAsync<UsbHostHello>(_tls, token);
        var actualFingerprint = SecureUsbProtocol.Sha256Hex(new X509Certificate2(_tls.RemoteCertificate!).RawData);
        if (!string.Equals(actualFingerprint, NormalizeFingerprint(expectedFingerprint), StringComparison.OrdinalIgnoreCase))
            throw new AuthenticationException("Host certificate fingerprint does not match.");

        _pairingCode = pairingCode;
        var nonce = SecureUsbProtocol.B64(SecureUsbProtocol.RandomBytes(32));
        var proof = SecureUsbProtocol.HmacHex(pairingCode, $"client|{clientName}|{nonce}");
        await SecureUsbProtocol.WriteLineAsync(_tls, new UsbPairRequest("pair", clientName, nonce, proof), token);
        var response = await SecureUsbProtocol.ReadLineAsync<UsbPairResponse>(_tls, token);
        var expectedProof = SecureUsbProtocol.HmacHex(pairingCode, $"host|{nonce}|{response.HostNonce}");
        if (response.Type != "paired" || !SecureUsbProtocol.FixedTimeHexEquals(expectedProof, response.Proof))
            throw new AuthenticationException("Pairing failed. Check the pairing code.");
    }

    public async Task<RedirectableUsbDevice[]> GetDevicesAsync(CancellationToken token = default)
    {
        if (_tls is null) throw new InvalidOperationException("Connect and pair first.");
        await SecureUsbProtocol.WriteLineAsync(_tls, new UsbCommand("list", ""), token);
        var response = await SecureUsbProtocol.ReadLineAsync<UsbListResponse>(_tls, token);
        return response.Devices;
    }

    public async Task StartExportAsync(string deviceInstanceId, CancellationToken token = default)
    {
        if (_tls is null) throw new InvalidOperationException("Connect and pair first.");
        await SecureUsbProtocol.WriteLineAsync(_tls, new UsbCommand("export-start", deviceInstanceId), token);
    }

    public async Task StopExportAsync(string deviceInstanceId, CancellationToken token = default)
    {
        if (_tls is null) throw new InvalidOperationException("Connect and pair first.");
        await SecureUsbProtocol.WriteLineAsync(_tls, new UsbCommand("export-stop", deviceInstanceId), token);
    }

    private static string NormalizeFingerprint(string value) =>
        new(value.Where(Uri.IsHexDigit).ToArray());

    public async ValueTask DisposeAsync()
    {
        if (_tls is not null) await _tls.DisposeAsync();
        _tcp?.Dispose();
        _tls = null;
        _tcp = null;
        _pairingCode = null;
    }
}
