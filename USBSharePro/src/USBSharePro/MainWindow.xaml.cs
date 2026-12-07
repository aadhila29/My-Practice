using System.Windows;
using System.Windows.Controls;
using USBSharePro.Services;
using USBSharePro.Views;

namespace USBSharePro;

public partial class MainWindow : Window
{
    private readonly FileTransferService _transfer = new();

    public MainWindow()
    {
        InitializeComponent();
        ShowOverview();
    }

    private void ShowOverview()
    {
        PageTitle.Text = "Overview";
        PageSubtitle.Text = "Manage connected devices and share files across your network.";
        PageContent.Content = new OverviewView(
            () => Devices_Click(this, new RoutedEventArgs()),
            () => Transfer_Click(this, new RoutedEventArgs()),
            () => NetworkUsb_Click(this, new RoutedEventArgs()));
    }

    private void Overview_Click(object sender, RoutedEventArgs e) => ShowOverview();

    private void Devices_Click(object sender, RoutedEventArgs e)
    {
        PageTitle.Text = "USB Devices";
        PageSubtitle.Text = "Live Plug-and-Play inventory reported by Windows.";
        PageContent.Content = new DevicesView();
    }

    private void Transfer_Click(object sender, RoutedEventArgs e)
    {
        PageTitle.Text = "File Transfer";
        PageSubtitle.Text = "Send files to another USB Share Pro PC on your LAN or Wi-Fi.";
        PageContent.Content = new TransferView(_transfer, message => StatusText.Text = message);
    }

    private void NetworkUsb_Click(object sender, RoutedEventArgs e)
    {
        PageTitle.Text = "Network USB";
        PageSubtitle.Text = "USB-over-network redirection integration.";
        PageContent.Content = new NetworkUsbView();
    }

    protected override async void OnClosed(EventArgs e)
    {
        await _transfer.DisposeAsync();
        base.OnClosed(e);
    }
}
