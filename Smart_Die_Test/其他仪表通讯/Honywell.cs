using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class Honywell_SerialPort
    {
        private System.IO.Ports.SerialPort sp;
        public bool Initial(string PortName)
        {
            try
            {
                sp = new System.IO.Ports.SerialPort(PortName, 115200);
                sp.DtrEnable = true;
                sp.Open();
                if (sp.IsOpen) return true;
                return false;
            }
            catch (Exception e)
            {
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor(e.ToString());
                STD_IFrameWork.异常信息.Instance.ShowPannel();
                return false;
            }
            return true;
        }
        public string StartRead()
        {
            if (sp == null) return null;
            if (sp.IsOpen == false) return null;
            sp.DiscardInBuffer();
            sp.DiscardOutBuffer();
            byte[] writeByte = STD_IFrameWork.DataHelper.HexStringToByteArray("16540D");
            sp.Write(writeByte, 0, writeByte.Length);
            System.Threading.Thread.Sleep(1000);
            return sp.ReadExisting().Trim();
        }
        public void StopRead()
        {
            if (sp == null) return;
            if (sp.IsOpen == false) return;
            byte[] writeByte = STD_IFrameWork.DataHelper.HexStringToByteArray("16550D");
            sp.Write(writeByte, 0, writeByte.Length);
        }
    }

    public class Honywell
    {
        private Socket sp;
        public bool Initial(string PortName)
        {
            try
            {
                sp = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                sp.Connect(PortName, 2001);
                sp.ReceiveTimeout = 3000;
                if (sp.Connected) return true;

                return false;
            }
            catch (Exception e)
            {
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor(e.ToString());
                STD_IFrameWork.异常信息.Instance.ShowPannel();
                return false;
            }
        }

        /// <summary>
        /// 上料：1， 下料：2
        /// </summary>
        /// <returns></returns>
        public string StartRead(string strMsg)
        {
            string ReadStr = "";
            if (sp == null) return null;
            if (sp.Connected == false) return null;
            int RepeatCount = 3;
            for (int i = 0; i < RepeatCount; i++)
            {
                try
                {
                    byte[] buffer = new byte[200];
                    buffer = Encoding.Default.GetBytes(strMsg);
                    sp.Send(buffer);
                    System.Threading.Thread.Sleep(50);
                    byte[] buff = new byte[2000];
                    int r = sp.Receive(buff);
                    string str = Encoding.Default.GetString(buff, 0, r);
                    ReadStr = str;
                    if (string.IsNullOrWhiteSpace(str.Trim().Replace("\n", "").Replace("\r", "").Replace("\r\n", "")) == false && str.Contains("NoRead") == false)//Brain 20250424
                    {
                        break;
                    }
                }
                catch (Exception ex)
                {

                }

            }
            return ReadStr;
        }
        public void StopRead()
        {
            if (sp == null) return;
            if (sp.Connected == false) return;
            //byte[] writeByte = STD_IFrameWork.DataHelper.HexStringToByteArray("16550D");
            //sp.Write(writeByte, 0, writeByte.Length);
        }
    }
}
