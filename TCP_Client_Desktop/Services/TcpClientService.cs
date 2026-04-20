using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
namespace TCP_Client_Desktop.Services
{
    public class TcpClientService
    {
        private TcpClient? _client;
        private NetworkStream? _stream;
        public event Action<string>? OnMessageReceived;
        public async Task<bool> Connect(string host, int port)
        {
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(host, port);
                _stream = _client.GetStream();
                Listen();
                return true;
            }
            catch
            {
                return false;
            }
        }
        private void Listen()
        {
            Task.Run(async () =>
            {
                byte[] buffer = new byte[1024];

                while (true)
                {
                    int bytes = await _stream.ReadAsync(buffer, 0, buffer.Length);
                    string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                    OnMessageReceived?.Invoke(msg);
                }
            });
        }
        public async Task Send(string message)
        {
            if (_stream == null) return;
            byte[] data = Encoding.UTF8.GetBytes(message);
            await _stream.WriteAsync(data, 0, data.Length);
        }
    }
}