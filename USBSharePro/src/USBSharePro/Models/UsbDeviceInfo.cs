namespace USBSharePro.Models;

public sealed class UsbDeviceInfo
{
    public string Name { get; init; } = "";
    public string DeviceId { get; init; } = "";
    public string Status { get; init; } = "";
    public string Manufacturer { get; init; } = "";
    public override string ToString() => $"{Name} — {Status}";
}
