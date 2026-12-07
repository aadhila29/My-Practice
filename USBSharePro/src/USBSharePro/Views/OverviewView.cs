using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace USBSharePro.Views;

public sealed class OverviewView : UserControl
{
    public OverviewView(Action devices, Action transfer, Action networkUsb)
    {
        var panel = new StackPanel();
        panel.Children.Add(Card("USB device inventory", "View connected USB devices detected by Windows.", "Open USB Devices", devices));
        panel.Children.Add(Card("LAN / Wi-Fi file transfer", "Send files between PCs on the same trusted network.", "Open File Transfer", transfer));
        panel.Children.Add(Card("USB over network", "Driver integration point for remote USB redirection.", "Open Network USB", networkUsb));
        Content = panel;
    }

    private static Border Card(string title, string description, string buttonText, Action action)
    {
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = title, FontSize = 18, FontWeight = FontWeights.SemiBold });
        stack.Children.Add(new TextBlock { Text = description, Foreground = (Brush)Application.Current.Resources["MutedBrush"], Margin = new Thickness(0, 7, 0, 12) });
        var button = new Button { Content = buttonText, HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => action();
        stack.Children.Add(button);
        return new Border { Background = (Brush)Application.Current.Resources["PanelBrush"], CornerRadius = new CornerRadius(10), Padding = new Thickness(18), Margin = new Thickness(0, 0, 0, 14), Child = stack };
    }
}
