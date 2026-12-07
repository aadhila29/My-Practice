using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using USBSharePro.Services;

namespace USBSharePro.Views;

/// <summary>
/// Manual-IP host/client UI for the secure USB control plane.
/// Actual device export remains unavailable until a signed redirection driver is installed.
/// </summary>
public sealed class NetworkUsbView : UserControl
{
    private readonly SecureUsbHostService _host = new();
    private readonly SecureUsbClientService _client = new();
    private readonly TextBox _port = new() { Text = "45821", Width = 110 };
    private readonly TextBox _ip = new() { Text = "192.168.1.10", Width = 180 };
    private readonly TextBox _fingerprint = new() { MinWidth = 360 };
    private readonly PasswordBox _pairingCode = new() { Width = 150 };
    private readonly TextBox _clientName = new() { Text = Environment.MachineName, Width = 180 };
    private readonly TextBlock _hostInfo = new() { TextWrapping = TextWrapping.Wrap, Foreground = (Brush)Application.Current.Resources["AccentBrush"] };
    private readonly TextBlock _status = new() { Text = "Not connected", TextWrapping = TextWrapping.Wrap, Foreground = (Brush)Application.Current.Resources["MutedBrush"] };
    private readonly ListBox _devices = new() { MinHeight = 120, Background = (Brush)Application.Current.Resources["PanelBrush"], Foreground = (Brush)Application.Current.Resources["TextBrush"] };

    public NetworkUsbView()
    {
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock { Text = "IP-based USB host / client", FontSize = 21, FontWeight = FontWeights.SemiBold });
        panel.Children.Add(new TextBlock
        {
            Text = "Use a trusted private LAN or Wi-Fi network. Start the host on the PC where the USB device is physically connected, then pair from the client PC using the host IP, certificate fingerprint and one-time code.",
            TextWrapping = TextWrapping.Wrap, Foreground = (Brush)Application.Current.Resources["MutedBrush"], Margin = new Thickness(0, 8, 0, 18)
        });

        panel.Children.Add(Section("1. Host mode", "Run this on the PC that has the USB device."));
        var hostRow = new WrapPanel();
        hostRow.Children.Add(new TextBlock { Text = "TCP port", VerticalAlignment = VerticalAlignment.Center });
        hostRow.Children.Add(_port);
        var startHost = new Button { Content = "Start USB Host" };
        startHost.Click += async (_, _) =>
        {
            try
            {
                if (!int.TryParse(_port.Text, out var port)) throw new ArgumentException("Port must be a number.");
                await _host.StartAsync(port);
                _hostInfo.Text = $"HOST RUNNING\nPort: {_host.Port}\nOne-time pairing code: {_host.GetPairingCodeForLocalDisplay()}\nCertificate SHA-256 fingerprint:\n{_host.CertificateFingerprint}\nShare the code and fingerprint securely with the client operator.";
                _status.Text = "Host listening. Allow TCP port " + port + " through Windows Firewall on Private networks only.";
                startHost.IsEnabled = false;
            }
            catch (Exception ex) { _status.Text = "Host start failed: " + ex.Message; }
        };
        hostRow.Children.Add(startHost);
        panel.Children.Add(hostRow);
        panel.Children.Add(_hostInfo);

        panel.Children.Add(Section("2. Client mode", "Enter the host PC's IP address and verify its fingerprint out-of-band."));
        panel.Children.Add(Field("Host IPv4 address", _ip));
        panel.Children.Add(Field("Host certificate SHA-256 fingerprint", _fingerprint));
        panel.Children.Add(Field("One-time pairing code", _pairingCode));
        panel.Children.Add(Field("Client name", _clientName));
        var connect = new Button { Content = "Connect and pair", HorizontalAlignment = HorizontalAlignment.Left };
        connect.Click += async (_, _) =>
        {
            try
            {
                connect.IsEnabled = false;
                if (!int.TryParse(_port.Text, out int port) || port is < 1024 or > 65535)
                    throw new ArgumentException("Port must be a number from 1024 through 65535.");
                await _client.ConnectAndPairAsync(_ip.Text.Trim(), port,
                    _fingerprint.Text.Trim(), _pairingCode.Password.Trim(), _clientName.Text.Trim());
                _status.Text = "TLS connection established and host pairing verified.";
                var found = await _client.GetDevicesAsync();
                _devices.ItemsSource = found.Select(d => $"{d.DisplayName} | {d.DeviceInstanceId}").ToArray();
                if (found.Length == 0)
                    _status.Text += " No shareable devices returned. The USB redirection driver is not installed in this build.";
            }
            catch (Exception ex) { _status.Text = "Connection failed: " + ex.Message; }
            finally { connect.IsEnabled = true; }
        };
        panel.Children.Add(connect);
        panel.Children.Add(Section("Remote USB devices", "Devices reported by the host-side redirection driver."));
        panel.Children.Add(_devices);
        panel.Children.Add(_status);

        panel.Children.Add(new Border
        {
            Background = (Brush)Application.Current.Resources["PanelBrush"],
            CornerRadius = new CornerRadius(8), Padding = new Thickness(14), Margin = new Thickness(0, 18, 0, 0),
            Child = new TextBlock
            {
                Text = "Driver status: NOT INSTALLED. This build implements the encrypted host/client control connection and pairing UI. It does not yet attach arbitrary remote USB hardware to Windows. That requires a signed host capture component and client virtual USB bus driver.",
                TextWrapping = TextWrapping.Wrap, Foreground = (Brush)Application.Current.Resources["AccentBrush"]
            }
        });

        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        Unloaded += async (_, _) =>
        {
            await _client.DisposeAsync();
            await _host.DisposeAsync();
        };
    }

    private static TextBlock Section(string title, string description) =>
        new() { Text = title + "\n" + description, FontSize = 16, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 16, 0, 8) };

    private static FrameworkElement Field(string label, Control control)
    {
        var stack = new StackPanel { Margin = new Thickness(0, 3, 0, 5) };
        stack.Children.Add(new TextBlock { Text = label, Foreground = (Brush)Application.Current.Resources["MutedBrush"] });
        stack.Children.Add(control);
        return stack;
    }
}
