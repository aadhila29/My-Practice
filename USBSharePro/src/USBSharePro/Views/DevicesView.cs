using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using USBSharePro.Services;

namespace USBSharePro.Views;

public sealed class DevicesView : UserControl
{
    private readonly DataGrid _grid = new() { AutoGenerateColumns = false, IsReadOnly = true, HeadersVisibility = DataGridHeadersVisibility.Column };
    private readonly TextBlock _status = new() { Foreground = (Brush)Application.Current.Resources["MutedBrush"], Margin = new Thickness(0, 10, 0, 0) };

    public DevicesView()
    {
        _grid.Columns.Add(new DataGridTextColumn { Header = "Device", Binding = new System.Windows.Data.Binding("Name"), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
        _grid.Columns.Add(new DataGridTextColumn { Header = "Status", Binding = new System.Windows.Data.Binding("Status"), Width = 110 });
        _grid.Columns.Add(new DataGridTextColumn { Header = "Manufacturer", Binding = new System.Windows.Data.Binding("Manufacturer"), Width = 150 });
        _grid.Columns.Add(new DataGridTextColumn { Header = "Device ID", Binding = new System.Windows.Data.Binding("DeviceId"), Width = new DataGridLength(3, DataGridLengthUnitType.Star) });
        var refresh = new Button { Content = "Refresh devices", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 12) };
        refresh.Click += async (_, _) => await LoadAsync();
        var panel = new DockPanel();
        DockPanel.SetDock(refresh, Dock.Top);
        DockPanel.SetDock(_status, Dock.Bottom);
        panel.Children.Add(refresh);
        panel.Children.Add(_status);
        panel.Children.Add(_grid);
        Content = panel;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            _status.Text = "Scanning Windows Plug-and-Play inventory...";
            _grid.ItemsSource = await new UsbInventoryService().GetUsbDevicesAsync();
            _status.Text = $"{_grid.Items.Count} USB / USB storage device entries found.";
        }
        catch (Exception ex) { _status.Text = $"Could not read device inventory: {ex.Message}"; }
    }
}
