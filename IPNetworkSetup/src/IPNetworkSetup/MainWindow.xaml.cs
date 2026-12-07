using System.Diagnostics;
using System.Management;
using System.Windows;
using IPNetworkSetup.Models;
using IPNetworkSetup.Services;

namespace IPNetworkSetup;

public partial class MainWindow : Window
{
    private readonly NetworkConfigurationService _network = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e) => RefreshAdapters();

    private void OpenMobileHotspot_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("ms-settings:network-mobilehotspot")
            {
                UseShellExecute = true
            });
            StatusText.Text = "In Windows Settings, select the USB-tethered connection, choose Wi-Fi sharing, then turn on Mobile Hotspot.";
        }
        catch (InvalidOperationException ex)
        {
            ShowError("Could not open Windows Mobile Hotspot settings: " + ex.Message);
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            ShowError("Could not open Windows Mobile Hotspot settings: " + ex.Message);
        }
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshAdapters();

    private void AdapterList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (AdapterList.SelectedItem is not NetworkAdapterInfo adapter)
            return;

        AddressBox.Text = adapter.IPv4Address;
        SubnetMaskBox.Text = adapter.SubnetMask;
        GatewayBox.Text = adapter.Gateway;
        PrimaryDnsBox.Text = adapter.DnsServers.Split(',', StringSplitOptions.TrimEntries).FirstOrDefault() ?? "";
        AlternateDnsBox.Text = adapter.DnsServers.Split(',', StringSplitOptions.TrimEntries).Skip(1).FirstOrDefault() ?? "";
        CurrentSettings.Text = $"Current mode: {(adapter.DhcpEnabled ? "Automatic (DHCP)" : "Manual")}\n" +
                               $"IPv4: {Display(adapter.IPv4Address)}   Gateway: {Display(adapter.Gateway)}   DNS: {Display(adapter.DnsServers)}";
    }

    private void ApplyStatic_Click(object sender, RoutedEventArgs e)
    {
        if (AdapterList.SelectedItem is not NetworkAdapterInfo adapter)
        {
            ShowError("Select a network adapter first.");
            return;
        }

        try
        {
            _network.ApplyStatic(adapter.Index, AddressBox.Text.Trim(), SubnetMaskBox.Text.Trim(),
                GatewayBox.Text.Trim(), PrimaryDnsBox.Text.Trim(), AlternateDnsBox.Text.Trim());
            RefreshAdapters(adapter.Index, "Static network settings applied.");
        }
        catch (ArgumentException ex)
        {
            ShowError(ex.Message);
        }
        catch (ManagementException ex)
        {
            ShowError("Windows could not apply all network settings. The adapter may have been partially updated; review its settings or restore DHCP. " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowError("Administrator permission is required to change network settings: " + ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ShowError("Windows could not apply all network settings. The adapter may have been partially updated; review its settings or restore DHCP. " + ex.Message);
        }
    }

    private void RestoreDhcp_Click(object sender, RoutedEventArgs e)
    {
        if (AdapterList.SelectedItem is not NetworkAdapterInfo adapter)
        {
            ShowError("Select a network adapter first.");
            return;
        }

        try
        {
            _network.RestoreDhcp(adapter.Index);
            RefreshAdapters(adapter.Index, "Automatic IP and DNS configuration requested (DHCP).");
        }
        catch (ManagementException ex)
        {
            ShowError("Windows could not restore automatic network settings: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowError("Administrator permission is required to change network settings: " + ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void RefreshAdapters(int? selectIndex = null, string? successMessage = null)
    {
        try
        {
            var adapters = _network.GetAdapters();
            AdapterList.ItemsSource = adapters;
            AdapterList.SelectedItem = adapters.FirstOrDefault(adapter => adapter.Index == selectIndex)
                                       ?? adapters.FirstOrDefault();
            StatusText.Text = successMessage ?? (adapters.Count == 0
                ? "No enabled network adapters were found."
                : $"Found {adapters.Count} enabled network adapter(s).");
        }
        catch (ManagementException ex)
        {
            ShowError("Could not read network adapters: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowError("Could not read network adapters: " + ex.Message);
        }
    }

    private static string Display(string value) => string.IsNullOrWhiteSpace(value) ? "Not set" : value;

    private void ShowError(string message)
    {
        StatusText.Text = message;
        MessageBox.Show(this, message, "IP Network Setup", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
