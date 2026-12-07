# IP Network Setup

A small WPF desktop utility for setting manual IPv4 and DNS settings on Windows 10/11 network adapters.

## Features

- Lists enabled network adapters and their current IPv4 settings.
- Applies a static IPv4 address, subnet mask, default gateway, and primary/optional alternate DNS.
- Restores automatic IP and DNS configuration (DHCP).
- Opens Windows Mobile Hotspot settings to share a USB-tethered phone's mobile internet over Wi-Fi.
- Requests administrator permission when the app starts because Windows requires it to change network settings.

Changing the active adapter can briefly interrupt the internet connection. Use settings provided by your network administrator or ISP. Choosing an incorrect address can disconnect this PC; the DHCP button restores automatic settings when the network provides DHCP.

## Share a phone's mobile data

1. Connect the phone to the PC by USB and enable USB tethering on the phone.
2. Open **IP Network Setup** and select **Open Windows Mobile Hotspot**.
3. In Windows Settings, select the USB-tethered connection as the source, choose Wi-Fi for sharing, and turn on Mobile Hotspot.
4. Connect your Android phone, iPhone, or laptop to the hotspot using its Wi-Fi name and password.

Windows provides the hotspot's local addressing and routing. Other devices do not need a manually entered IP address or proxy. If Windows does not offer Mobile Hotspot, check that the PC's Wi-Fi adapter and driver support it.

## Requirements

- Windows 10 or Windows 11
- .NET 8 SDK

## Build and run

From this directory in PowerShell:

```powershell
dotnet restore .\IPNetworkSetup.sln
dotnet run --project .\src\IPNetworkSetup\IPNetworkSetup.csproj
```

Windows displays a UAC prompt when the app starts. Accept it to allow the app to change network configuration.

## Publish a self-contained x64 executable

```powershell
dotnet publish .\src\IPNetworkSetup\IPNetworkSetup.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The published executable is under `src\IPNetworkSetup\bin\Release\net8.0-windows\win-x64\publish\`.
