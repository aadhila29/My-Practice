using System.Management;
using USBSharePro.Models;

namespace USBSharePro.Services;

public sealed class UsbInventoryService
{
    public Task<IReadOnlyList<UsbDeviceInfo>> GetUsbDevicesAsync()
    {
        return Task.Run<IReadOnlyList<UsbDeviceInfo>>(() =>
        {
            var results = new List<UsbDeviceInfo>();
            using var searcher = new ManagementObjectSearcher(
                "SELECT Name, DeviceID, Status, Manufacturer FROM Win32_PnPEntity WHERE PNPDeviceID LIKE 'USB%' OR PNPDeviceID LIKE 'USBSTOR%'");
            using var collection = searcher.Get();
            foreach (ManagementObject item in collection)
            {
                results.Add(new UsbDeviceInfo
                {
                    Name = Convert.ToString(item["Name"]) ?? "Unknown USB device",
                    DeviceId = Convert.ToString(item["DeviceID"]) ?? "",
                    Status = Convert.ToString(item["Status"]) ?? "Unknown",
                    Manufacturer = Convert.ToString(item["Manufacturer"]) ?? "Unknown"
                });
            }
            return results.OrderBy(x => x.Name).ToList();
        });
    }
}
