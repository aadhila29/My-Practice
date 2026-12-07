namespace USBSharePro.Services;

/// <summary>
/// Boundary between the user-mode application and a separately installed,
/// signed USB redirection driver/service. No kernel driver is included here.
/// </summary>
public interface IUsbRedirectionDriver
{
    Task<IReadOnlyList<RedirectableUsbDevice>> GetShareableDevicesAsync(CancellationToken token);
    Task StartExportAsync(string deviceInstanceId, CancellationToken token);
    Task StopExportAsync(string deviceInstanceId, CancellationToken token);
    Task AttachRemoteDeviceAsync(string hostAddress, int hostPort, string remoteDeviceId, CancellationToken token);
    Task DetachRemoteDeviceAsync(string remoteDeviceId, CancellationToken token);
}

public sealed record RedirectableUsbDevice(string DeviceInstanceId, string DisplayName, string HardwareIds);

/// <summary>
/// Safe placeholder: reports that the signed driver/service is not installed.
/// Replace with a vendor-approved driver IPC adapter once the driver is built,
/// signed, installed, and tested on supported Windows versions.
/// </summary>
public sealed class DriverNotInstalledAdapter : IUsbRedirectionDriver
{
    private static InvalidOperationException Missing() =>
        new("USB redirection driver/service is not installed. Device redirection is unavailable in this build.");

    public Task<IReadOnlyList<RedirectableUsbDevice>> GetShareableDevicesAsync(CancellationToken token) => Task.FromResult<IReadOnlyList<RedirectableUsbDevice>>(Array.Empty<RedirectableUsbDevice>());
    public Task StartExportAsync(string deviceInstanceId, CancellationToken token) => Task.FromException(Missing());
    public Task StopExportAsync(string deviceInstanceId, CancellationToken token) => Task.FromException(Missing());
    public Task AttachRemoteDeviceAsync(string hostAddress, int hostPort, string remoteDeviceId, CancellationToken token) => Task.FromException(Missing());
    public Task DetachRemoteDeviceAsync(string remoteDeviceId, CancellationToken token) => Task.FromException(Missing());
}
