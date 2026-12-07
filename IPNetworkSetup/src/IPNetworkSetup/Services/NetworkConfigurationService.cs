using System.Globalization;
using System.Management;
using System.Net;
using System.Net.Sockets;
using IPNetworkSetup.Models;

namespace IPNetworkSetup.Services;

public sealed class NetworkConfigurationService
{
    private const string AdapterQuery =
        "SELECT * FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = TRUE";

    public IReadOnlyList<NetworkAdapterInfo> GetAdapters()
    {
        using var searcher = new ManagementObjectSearcher(AdapterQuery);
        using var results = searcher.Get();
        var adapters = new List<NetworkAdapterInfo>();

        foreach (ManagementObject adapter in results)
        {
            using (adapter)
            {
                var addresses = adapter["IPAddress"] as string[] ?? Array.Empty<string>();
                var masks = adapter["IPSubnet"] as string[] ?? Array.Empty<string>();
                var ipv4Index = Array.FindIndex(addresses, IsIPv4);
                var ipv4 = ipv4Index >= 0 ? addresses[ipv4Index] : "";
                var mask = ipv4Index >= 0 && ipv4Index < masks.Length ? masks[ipv4Index] : "";
                var gateways = adapter["DefaultIPGateway"] as string[] ?? Array.Empty<string>();
                var dns = (adapter["DNSServerSearchOrder"] as string[] ?? Array.Empty<string>())
                    .Where(IsIPv4)
                    .ToArray();

                adapters.Add(new NetworkAdapterInfo(
                    Convert.ToInt32(adapter["Index"], CultureInfo.InvariantCulture),
                    Convert.ToString(adapter["Description"], CultureInfo.InvariantCulture) ?? "Network adapter",
                    Convert.ToBoolean(adapter["DHCPEnabled"], CultureInfo.InvariantCulture),
                    ipv4,
                    mask,
                    FirstIPv4(gateways),
                    string.Join(", ", dns)));
            }
        }

        return adapters.OrderBy(adapter => adapter.Description, StringComparer.CurrentCultureIgnoreCase).ToArray();
    }

    public void ApplyStatic(int adapterIndex, string address, string subnetMask, string gateway, string primaryDns, string alternateDns)
    {
        ValidateIPv4(address, "IP address");
        ValidateSubnetMask(subnetMask);
        ValidateIPv4(gateway, "Default gateway");
        ValidateIPv4(primaryDns, "Preferred DNS");
        if (!string.IsNullOrWhiteSpace(alternateDns))
            ValidateIPv4(alternateDns, "Alternate DNS");

        WithAdapter(adapterIndex, adapter =>
        {
            InvokeAndCheck(adapter, "EnableStatic", new Dictionary<string, object>
            {
                ["IPAddress"] = new[] { address },
                ["SubnetMask"] = new[] { subnetMask }
            });
            InvokeAndCheck(adapter, "SetGateways", new Dictionary<string, object>
            {
                ["DefaultIPGateway"] = new[] { gateway },
                ["GatewayCostMetric"] = new ushort[] { 1 }
            });

            var dnsServers = string.IsNullOrWhiteSpace(alternateDns)
                ? new[] { primaryDns }
                : new[] { primaryDns, alternateDns };
            InvokeAndCheck(adapter, "SetDNSServerSearchOrder", new Dictionary<string, object>
            {
                ["DNSServerSearchOrder"] = dnsServers
            });
            return true;
        });
    }

    public void RestoreDhcp(int adapterIndex)
    {
        WithAdapter(adapterIndex, adapter =>
        {
            InvokeAndCheck(adapter, "EnableDHCP");
            InvokeAndCheck(adapter, "SetDNSServerSearchOrder", new Dictionary<string, object>
            {
                ["DNSServerSearchOrder"] = null!
            });
            return true;
        });
    }

    public static bool IsIPv4(string value) =>
        IPAddress.TryParse(value, out var address) && address.AddressFamily == AddressFamily.InterNetwork;

    private static string FirstIPv4(IEnumerable<string> addresses) =>
        addresses.FirstOrDefault(IsIPv4) ?? "";

    private static void ValidateIPv4(string value, string label)
    {
        var parts = value.Split('.');
        if (parts.Length != 4 ||
            parts.Any(part => !byte.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
            throw new ArgumentException($"{label} must be a valid IPv4 address (for example, 192.168.1.20).");
    }

    private static void ValidateSubnetMask(string value)
    {
        var parts = value.Split('.');
        if (parts.Length != 4 ||
            parts.Any(part => !byte.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
            throw new ArgumentException("Subnet mask must be a valid IPv4 subnet mask (for example, 255.255.255.0).");

        var hasOne = false;
        var hasZero = false;
        foreach (var part in parts)
        {
            var octet = byte.Parse(part, CultureInfo.InvariantCulture);
            for (var bit = 7; bit >= 0; bit--)
            {
                var set = (octet & (1 << bit)) != 0;
                if (set && hasZero)
                    throw new ArgumentException("Subnet mask bits must be contiguous.");
                hasOne |= set;
                hasZero |= !set;
            }
        }

        if (!hasOne)
            throw new ArgumentException("Subnet mask cannot be 0.0.0.0.");
    }

    private static void WithAdapter(int adapterIndex, Func<ManagementObject, bool> action)
    {
        using var searcher = new ManagementObjectSearcher(AdapterQuery);
        using var results = searcher.Get();

        foreach (ManagementObject adapter in results)
        {
            using (adapter)
            {
                if (Convert.ToInt32(adapter["Index"], CultureInfo.InvariantCulture) == adapterIndex)
                {
                    action(adapter);
                    return;
                }
            }
        }

        throw new InvalidOperationException("The selected network adapter is no longer available. Refresh the adapter list and try again.");
    }

    private static void InvokeAndCheck(ManagementObject adapter, string methodName, IDictionary<string, object>? values = null)
    {
        using var parameters = values is null ? null : adapter.GetMethodParameters(methodName);
        if (parameters is not null)
        {
            foreach (var entry in values!)
                parameters[entry.Key] = entry.Value;
        }

        using var result = adapter.InvokeMethod(methodName, parameters, null);
        if (result is null)
            throw new InvalidOperationException($"Windows returned no result for {methodName}.");

        var returnValue = Convert.ToUInt32(result["ReturnValue"], CultureInfo.InvariantCulture);
        if (returnValue != 0 && returnValue != 1)
            throw new InvalidOperationException($"Windows could not apply {methodName} (network configuration error {returnValue}).");
    }
}
