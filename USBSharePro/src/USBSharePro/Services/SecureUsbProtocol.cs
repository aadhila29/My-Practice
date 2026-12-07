using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.IO;

namespace USBSharePro.Services;

public sealed record UsbHostHello(string Protocol, string HostName, string CertificateSha256, string[] Capabilities);
public sealed record UsbPairRequest(string Type, string ClientName, string ClientNonce, string Proof);
public sealed record UsbPairResponse(string Type, string HostNonce, string Proof);
public sealed record UsbListRequest(string Type);
public sealed record UsbListResponse(string Type, RedirectableUsbDevice[] Devices);
public sealed record UsbCommand(string Type, string DeviceInstanceId);

public static class SecureUsbProtocol
{
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public static byte[] RandomBytes(int count) => RandomNumberGenerator.GetBytes(count);
    public static string B64(byte[] value) => Convert.ToBase64String(value);
    public static byte[] FromB64(string value) => Convert.FromBase64String(value);
    public static string Sha256Hex(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));

    public static string HmacHex(string secret, string message)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(message)));
    }

    public static bool FixedTimeHexEquals(string a, string b)
    {
        try
        {
            var aa = Convert.FromHexString(a);
            var bb = Convert.FromHexString(b);
            return aa.Length == bb.Length && CryptographicOperations.FixedTimeEquals(aa, bb);
        }
        catch { return false; }
    }

    public static async Task WriteLineAsync(Stream stream, object value, CancellationToken token)
    {
        var json = JsonSerializer.Serialize(value, JsonOptions) + "\n";
        var bytes = Encoding.UTF8.GetBytes(json);
        await stream.WriteAsync(bytes, token);
        await stream.FlushAsync(token);
    }

    public static async Task<T> ReadLineAsync<T>(Stream stream, CancellationToken token)
    {
        using var ms = new MemoryStream();
        var one = new byte[1];
        while (ms.Length < 64 * 1024)
        {
            int n = await stream.ReadAsync(one, token);
            if (n == 0) throw new EndOfStreamException("Peer disconnected.");
            if (one[0] == (byte)'\n') break;
            ms.WriteByte(one[0]);
        }
        if (ms.Length >= 64 * 1024) throw new InvalidDataException("Protocol message too large.");
        return JsonSerializer.Deserialize<T>(Encoding.UTF8.GetString(ms.ToArray()), JsonOptions)
               ?? throw new InvalidDataException("Invalid protocol message.");
    }
}
