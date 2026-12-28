using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class ModbusClient_Tcp
    {
        private object _objLock = new object();

        private bool _IsConnect = false;
        /// <summary>
        /// 是否已连接
        /// </summary>
        public bool IsConnected
        {
            get { return _IsConnect; }
            set
            {
                _IsConnect = value;
            }
        }
        TcpClient msender;
        Socket msock;
        string ip;
        int port;

        public ModbusClient_Tcp(string ip, int port)
        {
            this.ip = ip;
            this.port = port;
            IsConnected = false;
        }

        public void Reconnect()
        {
            try
            {
                lock(_objLock)
                {
                    DisConnect();
                    Thread.Sleep(50);
                    Connect();
                }
            }
            catch (Exception ex)
            {
            }
        }


        public void DisConnect()
        {
            try
            {
                msender?.Close();
                msock?.Close();
                msock?.Dispose();
                IsConnected = false;
            }
            catch (Exception ex)
            {
                SetLog(ex.Message);
            }
        }

        /// <summary>
        /// 连接PLC
        /// </summary>
        public void Connect()
        {
            if (!IsConnected)
            {
                try
                {
                    msender = new TcpClient(ip, port);
                    msock = msender.Client;
                    msock.ReceiveTimeout = 3000;
                    IsConnected = true;
                }
                catch
                { }
            }
        }

        static int lockedValue = 0;

        public double GetFromPLC(int address, bool IsClear = false, int start = 0, int Count = 2)
        {
            while (Interlocked.Exchange(ref lockedValue, 1) != 0)
            {
                Thread.Sleep(50);
            }
            byte[] headByte = { 0x00, 0x01, 0x00, 0x00, 0x00, 0x06 };
            byte[] message = new byte[6];
            if (IsClear)
            {
                message[0] = (byte)address;
                message[1] = 0x06;
                message[2] = (byte)(2 >> 8);
                message[3] = (byte)(2 & 0xFF);
                message[4] = (byte)(1 >> 8);
                message[5] = (byte)(1 & 0xFF);
                byte[] SendByte = headByte.Concat(message).ToArray();
                try
                {
                    double RcvValue = -999;
                    msock.Send(SendByte, SocketFlags.None);
                    byte[] buffer = new byte[2048];
                    int rcvCount = msock.Receive(buffer);
                    return 0;
                }
                catch (SocketException ex)
                {
                    Reconnect();
                    SetLog(ex.Message);
                    return 0;
                }
                finally
                {
                    Interlocked.Exchange(ref lockedValue, 0);

                }
            }
            else
            {
                message[0] = (byte)address;
                message[1] = 0x03;
                message[2] = (byte)(start >> 8);
                message[3] = (byte)(start & 0xFF);
                message[4] = (byte)(Count >> 8);
                message[5] = (byte)(Count & 0xFF);
                byte[] SendByte = headByte.Concat(message).ToArray();
                try
                {
                    double RcvValue = -999;
                    byte[] buffer = new byte[2048];
                    msock.Send(SendByte, SocketFlags.None);
                    Thread.Sleep(10);
                    var rcvCount = msock.Receive(buffer);
                    if (rcvCount > 0)
                    {
                        RcvValue = PressResponseBuff(buffer);
                    }
                    return Math.Abs(RcvValue * 0.01); // zxf 20241203
                }
                catch (SocketException ex)
                {
                    Reconnect();
                    SetLog(ex.Message);
                    return -999;
                }
                finally
                {
                    Interlocked.Exchange(ref lockedValue, 0);
                }
            }
        }

        private int PressResponseBuff(byte[] response)
        {
            var rcvValue = -998;
            try
            {
                if ((response[7] == 0x03) && (response[8] == 0x04))
                {
                    rcvValue = (response[11] << 24) + (response[12] << 16) + (response[9] << 8) + response[10];
                }
            }
            catch (Exception ex)
            {
                Reconnect();
                SetLog(ex.Message);
            }

            return rcvValue;
        }


        public void ZeroClear(int address)
        {
            while (Interlocked.Exchange(ref lockedValue, 1) != 0)
            {
                Thread.Sleep(10);
            }

            byte[] headByte = { 0x00, 0x01, 0x00, 0x00, 0x00, 0x06 };
            byte[] message = new byte[6];
            message[0] = (byte)address;
            message[1] = 0x06;
            message[2] = (byte)(2 >> 8);
            message[3] = (byte)(2 & 0xFF);
            message[4] = (byte)(1 >> 8);
            message[5] = (byte)(1 & 0xFF);
            byte[] SendByte = headByte.Concat(message).ToArray();
            try
            {
                double RcvValue = -999;
                System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
                msock.Send(SendByte, SocketFlags.None);
                byte[] buffer = new byte[2048];
                int rcvCount = msock.Receive(buffer);

            }
            catch (SocketException ex)
            {
                Reconnect();
                SetLog(ex.Message);
            }
            finally
            {
                Interlocked.Exchange(ref lockedValue, 0);
            }
        }

        private static object obj = new object();

        public static void SetLog(string Message)
        {
            try
            {
                lock (obj)
                {
                    Message = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " =>> " + Message + "\r\n";
                    string Path = "C:\\PinMonitorLog\\";
                    Directory.CreateDirectory(Path);
                    using (StreamWriter sw = new StreamWriter(Path + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", true))
                    {
                        sw.Write(Message);
                    }
                }
            }
            catch
            {
            }
        }
    }
}
