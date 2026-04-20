using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
namespace TCP_Server_Desktop.Services
{
    public class TcpServerService
    {
        private TcpListener? _listener;
        public event Action<string>? OnLog;
        public event Action<int>? OnServerStarted;
        public void Start()
        {
            int port = 5000;
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            OnServerStarted?.Invoke(port);
            Task.Run(async () =>
            {
                while (true)
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    Handle(client);
                }
            });
        }
        private void Handle(TcpClient client)
        {
            Task.Run(async () =>
            {
                var stream = client.GetStream();
                byte[] buffer = new byte[1024];
                while (true)
                {
                    int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                    string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                    OnLog?.Invoke(msg);
                    string response = "OK: " + msg;
                    byte[] data = Encoding.UTF8.GetBytes(response);
                    await stream.WriteAsync(data, 0, data.Length);
                }
            });
        }
    }
}