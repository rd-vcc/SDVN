
using SimpleTCP;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace SDVN.ViewModel
{
    public class TCPServerManager
    {
        private static TCPServerManager _instance;
        public SimpleTcpServer server { get; private set; } //Lam Server Alarm 960B luon
        public SimpleTcpClient client { get; private set; }
        public event Action<string> DataReceived;
        public event Action<string> STLDataReceived;
        public event Action<string> _400BDataReceived;
        public event Action<string> _550BDataReceived;
        public event Action<string> ClientConnected;
        public event Action<string> Client550B_Connected;
        public event Action<string> Client400B_Connected;
        public event Action<string> ClientSTL_Connected;
        public event Action<string> ClientDisconnected;
        private List<TcpClient> connectedClients = new List<TcpClient>();
        private string _ip = "172.17.109.101";
        private int _port = 8501;
        private bool _eventsAttached;
        public bool ClientIsConnected = false;
        private CancellationTokenSource _cancellationTokenSource;
        public event Action<bool> ConnectionStatusChanged;
        public event Action<string> ClientDataReceived;
        public event Action<bool> CommandSent; // true = thành công, false = thất bại
        private readonly DispatcherTimer _retryTimer = new DispatcherTimer();
        public SimpleTcpServer ServerAlarmSTL { get; private set; }
        public SimpleTcpServer ServerAlarm400B { get; private set; }
        public SimpleTcpServer ServerAlarm550B { get; private set; }
        private TCPServerManager()
        {
            server = new SimpleTcpServer();
            server.StringEncoder = Encoding.UTF8;
            server.Delimiter = 0x13;
            server.DataReceived += Server_DataReceived;
            server.ClientConnected += Server_ClientConnected;
            server.ClientDisconnected += Server_ClientDisconnected;
            server.DelimiterDataReceived += Server_DelimiterDataReceived;

            client = new SimpleTcpClient();
            client.StringEncoder = Encoding.UTF8;
            client.DataReceived += Client_DataReceived;
            _retryTimer.Interval = TimeSpan.FromMilliseconds(500);
            _retryTimer.Tick += (_, __) =>
            {
                if (!IsConnected())
                    TryConnect();
            };
            ServerAlarmSTL = new SimpleTcpServer();
            ServerAlarmSTL.StringEncoder = Encoding.UTF8;
            ServerAlarmSTL.Delimiter = 0x13;
            ServerAlarmSTL.DataReceived += ServerAlarmSTL_DataReceived;
            ServerAlarmSTL.ClientConnected += ServerAlarmSTL_ClientConnected;

            ServerAlarm400B = new SimpleTcpServer();
            ServerAlarm400B.StringEncoder = Encoding.UTF8;
            ServerAlarm400B.Delimiter = 0x13;
            ServerAlarm400B.DataReceived += ServerAlarm400B_DataReceived;
            ServerAlarm400B.ClientConnected += ServerAlarm400B_ClientConnected;

            ServerAlarm550B = new SimpleTcpServer();
            ServerAlarm550B.StringEncoder = Encoding.UTF8;
            ServerAlarm550B.Delimiter = 0x13;
            ServerAlarm550B.DataReceived += ServerAlarm550B_DataReceived;
            ServerAlarm550B.ClientConnected += ServerAlarm550B_ClientConnected;
        }

        private void ServerAlarm550B_ClientConnected(object sender, TcpClient e)
        {
            string clientInfo = $"Client 550B connected: {e.Client.RemoteEndPoint}";
            Client550B_Connected?.Invoke(clientInfo);
        }

        private void ServerAlarm400B_ClientConnected(object sender, TcpClient e)
        {
            string clientInfo = $"Client 400B connected: {e.Client.RemoteEndPoint}";
            Client400B_Connected?.Invoke(clientInfo);
        }

        private void ServerAlarmSTL_ClientConnected(object sender, TcpClient e)
        {
            string clientInfo = $"Client STL connected: {e.Client.RemoteEndPoint}";
            ClientSTL_Connected?.Invoke(clientInfo);
        }

        private void ServerAlarm550B_DataReceived(object sender, Message e)
        {
            string message = e.MessageString;
            _550BDataReceived?.Invoke(message);
        }

        private void ServerAlarm400B_DataReceived(object sender, Message e)
        {
            string message = e.MessageString;
            _400BDataReceived?.Invoke(message);
        }

        private void ServerAlarmSTL_DataReceived(object sender, Message e)
        {
            string message = e.MessageString;
            STLDataReceived?.Invoke(message);
        }

        private bool IsConnected() => client?.TcpClient?.Connected == true;
        private void TryConnect()
        {
            try
            {
                if (!IsConnected())
                {
                    client.Connect(_ip, _port);
                    ConnectionStatusChanged?.Invoke(true);
                }
            }
            catch
            {
                // Chưa vào được thì lần tick kế tiếp thử tiếp
                ConnectionStatusChanged?.Invoke(false);
            }
        }
        public void StartAutoReconnect(string ip, int port)
        {
            _ip = ip;
            _port = port;

            TryConnect();        // thử ngay lập tức
            _retryTimer.Start(); // sau đó 500ms/lần kiểm tra & kết nối lại nếu rớt
        }

        public void Stop()
        {
            _retryTimer.Stop();
            try { client.Disconnect(); } catch { }
            ConnectionStatusChanged?.Invoke(false);
        }
        public static TCPServerManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new TCPServerManager();
                }
                return _instance;
            }
        }
        #region Server
        public void Connect(string ip, int port)
        {
            try
            {
                if (server.IsStarted)
                {
                    server.Stop();
                }
                IPAddress iPAddress = IPAddress.Parse(ip);
                server.Start(iPAddress, port);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting server: {ex.Message}");
            }
        }
        public void Connect(int port)
        {
            try
            {
                if (server.IsStarted)
                {
                    server.Stop();
                }
                server.Start(IPAddress.Any, port);
                if (server.IsStarted)
                {
                    Console.WriteLine("Open server Successful!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting server: {ex.Message}");
            }
        }
        public void ConnectSTL(int port)
        {
            try
            {
                if (ServerAlarmSTL.IsStarted)
                {
                    ServerAlarmSTL.Stop();
                }
                ServerAlarmSTL.Start(IPAddress.Any, port);
                if (ServerAlarmSTL.IsStarted)
                {
                    Console.WriteLine("Open ServerAlarmSTL Successful!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting ServerAlarmSTL: {ex.Message}");
            }
        }

        public void Connect400B(int port)
        {
            try
            {
                if (ServerAlarm400B.IsStarted)
                {
                    ServerAlarm400B.Stop();
                }
                ServerAlarm400B.Start(IPAddress.Any, port);
                if (ServerAlarm400B.IsStarted)
                {
                    Console.WriteLine("Open ServerAlarm400B Successful!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting ServerAlarm400B: {ex.Message}");
            }
        }
        public void Connect550B(int port)
        {
            try
            {
                if (ServerAlarm550B.IsStarted)
                {
                    ServerAlarm550B.Stop();
                }
                ServerAlarm550B.Start(IPAddress.Any, port);
                if (ServerAlarm550B.IsStarted)
                {
                    Console.WriteLine("Open ServerAlarm550B Successful!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting ServerAlarm550B: {ex.Message}");
            }
        }

        public bool IsStarted()
        {
            return server.IsStarted;
        }
        public void Disconnect()
        {
            if(server.IsStarted == true)
            {
                server.Stop();
                connectedClients.Clear();
                Console.WriteLine("Server stopped.");
            }
        }
        public void SendMessageToAll(string message)
        {
            foreach (var client in connectedClients)
            {
                SendMessageToClient(client, message);
            }
        }
        public void SendMessageToClient(TcpClient client, string message)
        {
            try
            {
                if (client != null && client.Connected)
                {
                    NetworkStream stream = client.GetStream();
                    StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);
                    writer.Write(message);
                    writer.Flush();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending message to client: {ex.Message}");
            }
        }
        private void Server_DelimiterDataReceived(object sender, Message e)
        {
            Console.WriteLine($"Delimiter data received: {e.MessageString}");
        }

        private void Server_ClientDisconnected(object sender, System.Net.Sockets.TcpClient e)
        {
            connectedClients.Remove(e);
            ClientDisconnected?.Invoke("Client Disconnected");
        }

        private void Server_ClientConnected(object sender, System.Net.Sockets.TcpClient e)
        {
            connectedClients.Add(e);
            string clientInfo = $"Client connected: {e.Client.RemoteEndPoint}";
            ClientConnected?.Invoke(clientInfo);
        }

        private void Server_DataReceived(object sender, Message e)
        {
            string message = e.MessageString;
            DataReceived?.Invoke(message);
        }
        #endregion

        #region Client
        //public void ClientConnect(string ip, int port)
        //{

        //    try
        //    {
        //        //StartConnectionMonitor();
        //        client.Connect(ip, port);
        //        ClientIsConnected = true;
        //        //ConnectionStatusChanged?.Invoke(true);

        //    }
        //    catch
        //    {
        //        ClientIsConnected = false;
        //        //ConnectionStatusChanged?.Invoke(false);
        //    }
        //}
        public void ClientConnect(string ip, int port) => StartAutoReconnect(ip, port);
        public void SendCommand(string command)
        {
            try
            {
                if (client.TcpClient.Connected)
                {
                    client.WriteLine(command);
                    CommandSent?.Invoke(true);
                }
                else 
                { 
                    Console.WriteLine("Can't Send Command");
                    CommandSent?.Invoke(false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                CommandSent?.Invoke(false);
            }
        }
        public void ClientDisconnect()
        {
            if (client.TcpClient.Connected)
            {
                client.Disconnect();
                ClientIsConnected = false;
                //ConnectionStatusChanged?.Invoke(false);
            }
        }
        private void Client_DataReceived(object sender, Message e)
        {
            string message = e.MessageString;
            ClientDataReceived?.Invoke(message);
        }
        /// <summary>
        /// Kiểm tra kết nối định kỳ để phát hiện mất kết nối
        /// </summary>
        private void StartConnectionMonitor()
        {
            Task.Run(async () =>
            {
                while (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    try
                    {
                        if (client.TcpClient == null || !client.TcpClient.Connected)
                        {
                            if (ClientIsConnected) // chỉ thông báo khi trước đó có kết nối
                            {
                                ClientIsConnected = false;
                                ConnectionStatusChanged?.Invoke(false);
                            }
                        }
                        else
                        {
                            if (!ClientIsConnected) // Khi kết nối được phục hồi
                            {
                                ClientIsConnected = true;
                                ConnectionStatusChanged?.Invoke(true);
                            }
                        }
                    }
                    catch
                    {
                        ClientIsConnected = false;
                        ConnectionStatusChanged?.Invoke(false);
                    }
                    await Task.Delay(1000); // Kiểm tra mỗi giây
                }
            });
        }
        #endregion
    }
}
