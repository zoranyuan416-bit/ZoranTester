using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Smart_Die_Test.Hardware.Composition;
namespace Smart_Die_Test
{
    public enum RecDataType
    {
        RecClientData,
        Infor,
        ErrorInfor,
    }
    public delegate void OnClientData(string Msg, RecDataType DataType);
    public delegate void OnConnectStatus(bool Status);
    public class SocketClient
    {
        //定义Socket对象
        Socket clientSocket;
        //创建接收消息的线程
        Thread threadReceive;
        //接收服务端发送的数据
        public event OnClientData RevData;
        public event OnConnectStatus OnConnect;
        // Opt-in for request-owned vision channels; null payload signals disconnect.
        internal Action<object, string> UnloadData;
        internal UnloadVisionGate VisionChannel;
        public void Connect(int Port, string Ip)
        {
            IPAddress ip = IPAddress.Parse(Ip);
            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            clientSocket = socket;
            try
            {
                //连接服务端
                socket.Connect(ip, Convert.ToInt32(Port));
                if (OnConnect != null)
                    OnConnect(true);
                _SvPortNo = Port;
                _Ip = Ip;
                //开启线程不停的接收服务端发送的数据
                if (VisionChannel == null)
                    threadReceive = new Thread(new ThreadStart(Receive));
                else
                {
                    ActivateVisionPeer(VisionChannel, socket);
                    new Thread(() => ReceiveUnload(socket)) { IsBackground = true }.Start();
                    return;
                }
                threadReceive.IsBackground = true;
                threadReceive.Start();
            }
            catch
            {
                if (RevData != null)
                    RevData("连接服务端失败", RecDataType.ErrorInfor);
                if (OnConnect != null)
                    OnConnect(false);
            }
        }

        private void ReceiveUnload(Socket peer)
        {
            try
            {
                byte[] buffer = new byte[20000];
                int count;
                while ((count = peer.Receive(buffer)) != 0)
                    UnloadData(peer, Encoding.Default.GetString(buffer, 0, count));
            }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
            finally
            {
                UnloadData(peer, null);
                peer.Close();
            }
        }

        internal static void ActivateVisionPeer(UnloadVisionGate channel, Socket peer)
        {
            peer.SendTimeout = 3000;
            // Publish the new generation before closing the old socket, so
            // queued data and EOF from the old receiver cannot affect it.
            var retired = (Socket)channel.Connected(peer);
            if (retired != null) retired.Close();
        }

        internal UnloadVisionSend WriteUnload(object peer, string command, Func<bool> start)
        {
            return SendUnload(peer, Encoding.Default.GetBytes(command), start);
        }

        internal static UnloadVisionSend SendUnload(object connection, byte[] payload, Func<bool> start)
        {
            var peer = connection as Socket;
            if (peer == null || !start()) return UnloadVisionSend.NotSent;
            try { return peer.Send(payload) == payload.Length ? UnloadVisionSend.Sent : UnloadVisionSend.Unknown; }
            catch (SocketException) { return UnloadVisionSend.Unknown; }
            catch (ObjectDisposedException) { return UnloadVisionSend.Unknown; }
        }
        //接收服务端消息的线程方法
        private void Receive()
        {
            try
            {
                while (true)
                {
                    byte[] buff = new byte[20000];
                    int r = clientSocket.Receive(buff);
                    string str = Encoding.Default.GetString(buff, 0, r);
                    if (str != "")
                    {
                        if (RevData != null)
                            RevData(str, RecDataType.RecClientData);
                    }
                }
            }
            catch (Exception exp)
            {
                if (RevData != null)
                    RevData("获取服务端参数失败", RecDataType.ErrorInfor);
                if (OnConnect != null)
                    OnConnect(false);
            }
        }
        private string _Ip;
        private int _SvPortNo = 0;
        public int SvPortNo { get { return _SvPortNo; } }

        public void Write(string strMsg)
        {
            if (UnloadData != null) throw new InvalidOperationException("Use the owned vision request to send on this socket");
            try
            {
                byte[] buffer = new byte[20000];
                buffer = Encoding.Default.GetBytes(strMsg);
                if (RevData != null)
                    RevData("发送数据=>" + strMsg, RecDataType.Infor);
                clientSocket.Send(buffer);
            }
            catch
            {
                if (RevData != null)
                    RevData("发送数据失败", RecDataType.ErrorInfor);
                if (OnConnect != null)
                    OnConnect(false);
            }
        }
        public void Write(byte[] buffer)
        {
            if (UnloadData != null) throw new InvalidOperationException("Use the owned vision request to send on this socket");
            try
            {
                if (RevData != null)
                    RevData("发送数据=>" + buffer.ToString(), RecDataType.Infor);
                clientSocket.Send(buffer);
            }
            catch
            {
                if (RevData != null)
                    RevData("发送数据失败", RecDataType.ErrorInfor);
                if (OnConnect != null)
                    OnConnect(false);
            }
        }
        public void Close()
        {
            if (VisionChannel != null)
            {
                var peer = clientSocket;
                VisionChannel.Disconnected(peer);
                if (peer != null) peer.Close();
                return;
            }
            //clientSocket关闭
            clientSocket.Close();
            //threadReceive关闭
            threadReceive.Abort();
        }
        public void ReConnect()
        {
            Connect(_SvPortNo, _Ip);
        }

    }
}
