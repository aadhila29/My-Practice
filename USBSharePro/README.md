# USB Share Pro

A Windows 10/11 starter application built with C# and .NET 8 WPF.

## Included in this project
- Dark Windows desktop interface
- USB / Plug-and-Play device inventory
- Refresh device list
- LAN/Wi-Fi file receiver (TCP)
- Send a file to another USB Share Pro PC by IP address
- IP-based USB host/client control protocol on TCP 45821
- TLS with host certificate fingerprint pinning and one-time pairing code
- USB redirection driver interface and safe not-installed adapter

## Important USB redirection limitation
This project does **not** yet redirect arbitrary USB devices over a network. True USB-over-network requires a compatible USB redirection driver (typically a signed Windows kernel-mode driver) on both the host and client. A normal desktop application cannot safely replace that driver. The Network USB page explains this limitation and reserves the integration point.

The device inventory uses Windows Plug-and-Play data through `System.Management`. Device enable/disable operations are intentionally not implemented in this starter version to avoid accidentally disabling keyboards, storage, or critical devices.

## Requirements
- Windows 10 or Windows 11
- .NET 8 SDK
- Visual Studio 2022 (optional; .NET SDK is sufficient)

## Build
Open PowerShell in this folder:

```powershell
dotnet restore .\USBSharePro.sln
dotnet build .\USBSharePro.sln -c Release
dotnet run --project .\src\USBSharePro\USBSharePro.csproj
```

Published self-contained EXE (64-bit):

```powershell
dotnet publish .\src\USBSharePro\USBSharePro.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The executable will be under:
`src\USBSharePro\bin\Release\net8.0-windows\win-x64\publish\USBSharePro.exe`

## File transfer
1. Run USB Share Pro on both PCs.
2. On the receiving PC, open **File Transfer** and click **Start Receiver**.
3. Allow the app through Windows Firewall on a trusted private network.
4. On the sending PC, enter the receiver's IPv4 address and port `45822`.
5. Select a file and send it.
6. Received files are saved in the current user's Downloads\USBSharePro folder.

Use only on networks and devices you own or are authorized to use. The basic TCP transfer in this starter is not encrypted or authenticated. Use trusted private networks only; do not expose port 45822 to the public internet.

## Suggested next development stages
1. Add TLS and device-pairing authentication for file transfer.
2. Add a signed USB redirection driver integration (host and client services).
3. Add device allowlists, audit logs, and installer/signing.


## IP-based USB host/client foundation
See `docs/USB_REDIRECTION_DRIVER.md`. The secure control-plane classes are `SecureUsbHostService` and `SecureUsbClientService`. They are a foundation for device discovery and driver commands, not a complete USB data-plane implementation. The current WPF UI has not yet been wired to these classes.


The Network USB page now includes the manual-IP host/client TLS pairing UI. Device-family planning is documented in `docs/DEVICE_COMPATIBILITY.md`. The current adapter remains a safe stub until a signed USB redirection driver and virtual USB bus driver are developed.
