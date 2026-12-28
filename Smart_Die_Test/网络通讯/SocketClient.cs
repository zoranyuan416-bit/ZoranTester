using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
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
        public void Connect(int Port, string Ip)
        {
            IPAddress ip = IPAddress.Parse(Ip);
            clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                //连接服务端
                clientSocket.Connect(ip, Convert.ToInt32(Port));
                if (OnConnect != null)
                    OnConnect(true);
                _SvPortNo = Port;
                _Ip = Ip;
                //开启线程不停的接收服务端发送的数据
                threadReceive = new Thread(new ThreadStart(Receive));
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
