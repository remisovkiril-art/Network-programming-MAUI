using Microsoft.Maui.Controls;
using System;
using TCP_Client_Desktop.Services;
namespace TCP_Client_Desktop
{
    public partial class MainPage : ContentPage
    {
        private TcpClientService? _client;
        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnConnectClicked(object sender, EventArgs e)
        {
            string host = UrlEntry.Text;
            int port = int.Parse(PortEntry.Text);
            _client = new TcpClientService();
            _client.OnMessageReceived += (msg) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    ContentEditor.Text += msg + "\n";
                });
            };
            bool ok = await _client.Connect(host, port);
            if (ok)
            {
                MessageEntry.IsVisible = true;
                SendBtn.IsVisible = true;
                ContentEditor.Text += "Connected\n";
            }
        }
        private async void OnSendMessageClecked(object sender, EventArgs e)
        {
            await _client.Send(MessageEntry.Text);
        }
    }
}