using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;

namespace USBSharePro.Services;

public sealed class FileTransferService : IAsyncDisposable
{
    public const int DefaultPort = 45822;
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;

    public bool IsReceiving => _listener is not null;

    public Task StartReceiverAsync(string destinationFolder, Action<string> log)
    {
        if (_listener is not null) throw new InvalidOperationException("Receiver is already running.");
        Directory.CreateDirectory(destinationFolder);
        _cts = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Any, DefaultPort);
        try
        {
            _listener.Start();
            _ = AcceptLoopAsync(destinationFolder, log, _cts.Token);
        }
        catch
        {
            _listener.Stop();
            _listener = null;
            _cts.Dispose();
            _cts = null;
            throw;
        }
        return Task.CompletedTask;
    }

    public async Task StopReceiverAsync()
    {
        if (_cts is not null)
        {
            await _cts.CancelAsync();
            _listener?.Stop();
            _listener = null;
            _cts.Dispose();
            _cts = null;
        }
    }

    private async Task AcceptLoopAsync(string folder, Action<string> log, CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested && _listener is not null)
            {
                var client = await _listener.AcceptTcpClientAsync(token);
                _ = ReceiveOneAsync(client, folder, log, token);
            }
        }
        catch (OperationCanceledException) { }
        catch (ObjectDisposedException) { }
        catch (Exception ex) { log($"Receiver error: {ex.Message}"); }
    }

    private static async Task ReceiveOneAsync(TcpClient client, string folder, Action<string> log, CancellationToken token)
    {
        using (client)
        await using (var stream = client.GetStream())
        using (var reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true))
        {
            try
            {
                // Protocol: UTF-8 filename length + filename + 64-bit file length + bytes.
                int nameLength = reader.ReadInt32();
                if (nameLength < 1 || nameLength > 240) throw new InvalidDataException("Invalid filename length.");
                byte[] nameBytes = reader.ReadBytes(nameLength);
                if (nameBytes.Length != nameLength) throw new EndOfStreamException();
                string suppliedName = Encoding.UTF8.GetString(nameBytes);
                string safeName = Path.GetFileName(suppliedName);
                if (string.IsNullOrWhiteSpace(safeName)) throw new InvalidDataException("Invalid filename.");
                foreach (char invalid in Path.GetInvalidFileNameChars())
                    safeName = safeName.Replace(invalid, '_');
                if (safeName.Length > 240) safeName = safeName[..240];
                long length = reader.ReadInt64();
                if (length < 0 || length > 20L * 1024 * 1024 * 1024) throw new InvalidDataException("File size is outside the 20 GB limit.");
                string target = CreateUniqueTarget(folder, safeName);
                await using var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
                byte[] buffer = new byte[81920];
                long remaining = length;
                while (remaining > 0)
                {
                    int read = await stream.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, remaining)), token);
                    if (read == 0) throw new EndOfStreamException("Transfer ended early.");
                    await output.WriteAsync(buffer.AsMemory(0, read), token);
                    remaining -= read;
                }
                log($"Received {safeName} ({length:N0} bytes) from {client.Client.RemoteEndPoint}.");
            }
            catch (Exception ex) { log($"Transfer failed: {ex.Message}"); }
        }
    }

    private static string CreateUniqueTarget(string folder, string safeName)
    {
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string baseName = $"{timestamp}_{safeName}";
        string target = Path.Combine(folder, baseName);
        int suffix = 1;
        while (File.Exists(target))
        {
            string name = Path.GetFileNameWithoutExtension(baseName);
            string extension = Path.GetExtension(baseName);
            target = Path.Combine(folder, $"{name}_{suffix++}{extension}");
        }
        return target;
    }

    public async Task SendFileAsync(string host, string filePath, CancellationToken token = default)
    {
        if (!IPAddress.TryParse(host, out var address) || address.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException("Enter a valid IPv4 address.", nameof(host));
        var info = new FileInfo(filePath);
        if (!info.Exists) throw new FileNotFoundException("File not found.", filePath);
        if (info.Length > 20L * 1024 * 1024 * 1024)
            throw new ArgumentException("File size is outside the 20 GB limit.", nameof(filePath));
        byte[] name = Encoding.UTF8.GetBytes(info.Name);
        if (name.Length is < 1 or > 240)
            throw new ArgumentException("Filename is too long.", nameof(filePath));
        using var client = new TcpClient();
        await client.ConnectAsync(host, DefaultPort, token);
        await using var stream = client.GetStream();
        using var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
        writer.Write(name.Length);
        writer.Write(name);
        writer.Write(info.Length);
        writer.Flush();
        await using var input = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
        await input.CopyToAsync(stream, token);
        await stream.FlushAsync(token);
    }

    public async ValueTask DisposeAsync()
    {
        if (_cts is not null)
        {
            await _cts.CancelAsync();
            _listener?.Stop();
            _listener = null;
            _cts.Dispose();
            _cts = null;
        }
    }
}
