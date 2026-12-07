using Microsoft.Win32;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using USBSharePro.Services;

namespace USBSharePro.Views;

public sealed class TransferView : UserControl
{
    private readonly FileTransferService _service;
    private readonly Action<string> _status;
    private readonly TextBox _ip = new() { Text = "192.168.1.100", Width = 190 };
    private readonly TextBox _file = new() { IsReadOnly = true, MinWidth = 340 };
    private readonly TextBox _log = new() { IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MinHeight = 180 };
    private string? _selectedFile;
    private readonly string _receiveFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "USBSharePro");

    public TransferView(FileTransferService service, Action<string> status)
    {
        _service = service;
        _status = status;
        var panel = new StackPanel();
        panel.Children.Add(Section("Receive files", "Start a receiver on this PC. Share this PC's LAN/Wi-Fi IPv4 address with the sender."));
        var receiver = new Button { Content = "Start Receiver", HorizontalAlignment = HorizontalAlignment.Left };
        receiver.Click += async (_, _) =>
        {
            try
            {
                if (!_service.IsReceiving)
                {
                    await _service.StartReceiverAsync(_receiveFolder, AddLog);
                    AddLog($"Listening on TCP port {FileTransferService.DefaultPort}. Saving to {_receiveFolder}");
                    receiver.Content = "Stop Receiver";
                }
                else
                {
                    await _service.StopReceiverAsync();
                    AddLog("Receiver stopped.");
                    receiver.Content = "Start Receiver";
                }
            }
            catch (Exception ex) { AddLog(ex.Message); }
        };
        panel.Children.Add(receiver);
        panel.Children.Add(new TextBlock { Text = $"Save folder: {_receiveFolder}", Foreground = (Brush)Application.Current.Resources["MutedBrush"], Margin = new Thickness(0, 8, 0, 18), TextWrapping = TextWrapping.Wrap });

        panel.Children.Add(Section("Send a file", "Both computers must be on the same reachable LAN or Wi-Fi network."));
        var row = new WrapPanel();
        row.Children.Add(new TextBlock { Text = "Receiver IP", VerticalAlignment = VerticalAlignment.Center });
        row.Children.Add(_ip);
        var choose = new Button { Content = "Choose file" };
        choose.Click += (_, _) =>
        {
            var dialog = new OpenFileDialog { Title = "Choose a file to send" };
            if (dialog.ShowDialog() == true) { _selectedFile = dialog.FileName; _file.Text = dialog.FileName; }
        };
        row.Children.Add(choose);
        panel.Children.Add(row);
        panel.Children.Add(_file);
        var send = new Button { Content = "Send file", HorizontalAlignment = HorizontalAlignment.Left };
        send.Click += async (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_selectedFile)) { AddLog("Choose a file first."); return; }
            try
            {
                send.IsEnabled = false;
                await _service.SendFileAsync(_ip.Text.Trim(), _selectedFile);
                AddLog("File sent successfully.");
            }
            catch (Exception ex) { AddLog($"Send failed: {ex.Message}"); }
            finally { send.IsEnabled = true; }
        };
        panel.Children.Add(send);
        panel.Children.Add(Section("Activity", ""));
        panel.Children.Add(_log);
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    private static TextBlock Section(string title, string desc)
    {
        var t = new TextBlock { Text = title + (string.IsNullOrWhiteSpace(desc) ? "" : "\n" + desc), FontSize = 16, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 12, 0, 8), TextWrapping = TextWrapping.Wrap };
        return t;
    }

    private void AddLog(string message)
    {
        Dispatcher.Invoke(() => { _log.AppendText($"[{DateTime.Now:T}] {message}{Environment.NewLine}"); _log.ScrollToEnd(); _status(message); });
    }
}
