using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Smart_Die_Test.Hardware.Composition;

namespace Smart_Die_Test
{

    //  public delegate void OnClientData(string Msg, RecDataType DataType);
    public class SocketSevre
    {
        Thread threadWatch = null;
        Socket socketWatch = null;
        public event OnClientData ClientData;
        internal Action<object, string> UnloadData;
        private Socket _unloadPeer;
        public bool IsListen = false;
        public int PortNo = 0;

        /// <summary>
        /// 创建服务
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void InitialSever(int serPort, string IP)
        {
            try
            {
                socketWatch = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPAddress address = IPAddress.Parse(IP);
                IPEndPoint endpoint = new IPEndPoint(address, serPort);
                socketWatch.Bind(endpoint);
                socketWatch.Listen(10);
                threadWatch = new Thread(WatchConnection);
                threadWatch.IsBackground = true;
                threadWatch.Start();
                ShowMsg("服务器监听成功......");
                PortNo = serPort;
                IsListen = true;
            }
            catch (Exception exp)
            {
                if (ClientData != null)
                    ClientData("服务器未成功开启", RecDataType.ErrorInfor);
                MessageBox.Show("相机通讯服务器未成功开启");
            }
        }


        string sokClinetConnection = null;
        Dictionary<string, Socket> dict = new Dictionary<string, Socket>();
        Dictionary<string, Thread> dictThread = new Dictionary<string, Thread>();

        /// <summary>
        /// 监听客户端的请求方法
        /// </summary>
        /// <param name="obj"></param>
        private void WatchConnection(object obj)
        {
            while (true)
            {
                // 负责通信的套接字
                Socket sokConnection = socketWatch.Accept();
                if (UnloadData != null)
                {
                    sokConnection.SendTimeout = 3000;
                    Interlocked.Exchange(ref _unloadPeer, sokConnection);
                    var unloadThread = new Thread(() => ReceiveUnload(sokConnection)) { IsBackground = true };
                    unloadThread.Start();
                    continue;
                }
                dict.Add(sokConnection.RemoteEndPoint.ToString(), sokConnection);
                sokClinetConnection = sokConnection.RemoteEndPoint.ToString();
                //创建通信线程
                ParameterizedThreadStart pts = new ParameterizedThreadStart(RecMsg);// 委托
                Thread thr = new Thread(pts);
                thr.IsBackground = true;
                thr.Start(sokConnection);
                dictThread.Add(sokConnection.RemoteEndPoint.ToString(), thr);
                ShowMsg("客户端连接成功......" + sokConnection.RemoteEndPoint.ToString());
            }
        }

        private void ReceiveUnload(Socket peer)
        {
            try
            {
                byte[] buffer = new byte[20000];
                int count;
                while ((count = peer.Receive(buffer)) != 0)
                    UnloadData(peer, Encoding.UTF8.GetString(buffer, 0, count));
            }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
            finally
            {
                Interlocked.CompareExchange(ref _unloadPeer, null, peer);
                UnloadData(peer, null);
                peer.Close();
            }
        }

        internal UnloadVisionSend WriteUnload(string command, Func<object, bool> start)
        {
            return SocketClient.SendUnload(Volatile.Read(ref _unloadPeer), Encoding.UTF8.GetBytes(command), start);
        }

        /// <summary>
        /// 服务端负责监听客户端发送消息的方法
        /// </summary>
        void RecMsg(object socketClient)
        {
            Socket socketClients = socketClient as Socket;
            while (true)
            {
                byte[] arrMsgRec = new byte[1024 * 1024 * 2];

                int length = -1;
                try
                {
                    length = socketClients.Receive(arrMsgRec);
                    string strMsgRec = System.Text.Encoding.UTF8.GetString(arrMsgRec, 0, length);
                    if (strMsgRec.Length < 1) return;
                    if (ClientData != null)
                        ClientData(strMsgRec, RecDataType.RecClientData);
                }
                catch (SocketException ex)
                {
                    ShowMsg("异常：" + ex.Message);
                    // 从 通信套接字 集合中删除被中断连接的套接字对象
                    dict.Remove(socketClients.RemoteEndPoint.ToString());
                    // 从 通信线程 集合中删除被中断连接的套接字对象
                    dictThread.Remove(socketClients.RemoteEndPoint.ToString());
                    break;
                }
                catch (Exception ex)
                {
                    ShowMsg("异常：" + ex.Message);
                    break;
                }
            }
        }

        private void ShowMsg(string p)
        {
            //Global.logView.LogInfor(p, System.Drawing.Color.Black);
            if (ClientData != null)
                ClientData(p, RecDataType.Infor);
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Write(string strMsg)
        {
            if (UnloadData != null) throw new InvalidOperationException("Use the owned vision request to send on this socket");
            byte[] arrMsg = System.Text.Encoding.UTF8.GetBytes(strMsg);
            try
            {
                dict[sokClinetConnection].Send(arrMsg);
                ShowMsg("发送了数据出去：" + strMsg);
            }
            catch (SocketException ex)
            {
                ShowMsg("发送时异常：" + ex.Message);
            }
            catch (Exception ex)
            {
                ShowMsg("发送时异常：" + ex.Message);
            }
            // sokConnection.Send(arrMsg);
            ShowMsg("发送了数据出去：" + strMsg);

        }
    }

}
