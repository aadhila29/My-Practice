namespace IPNetworkSetup.Models;

public sealed record NetworkAdapterInfo(
    int Index,
    string Description,
    bool DhcpEnabled,
    string IPv4Address,
    string SubnetMask,
    string Gateway,
    string DnsServers)
{
    public string DisplayName => $"{Description} (adapter {Index})";
}
