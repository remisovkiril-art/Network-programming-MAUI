using System;
using Microsoft.Maui.Controls;
using TCP_Server_Desktop.Services;
namespace TCP_Server_Desktop
{
    public partial class MainPage : ContentPage
    {
        private TcpServerService? _server;
        public MainPage()
        {
            InitializeComponent();
        }
        private void OnStartClicked(object sender, EventArgs e)
        {
            _server = new TcpServerService();
            _server.OnServerStarted += (port) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    LogEditor.Text += $"Server started: {port}\n";
                });
            };
            _server.OnLog += (msg) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    LogEditor.Text += msg + "\n";
                });
            };
            _server.Start();
        }
    }
}