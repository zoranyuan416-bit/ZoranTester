using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class cLightController : ILightController
    {
        System.IO.Ports.SerialPort sp;
        int TimeOut = 100;
        private object SpObj = new object();
        public bool Initial(string Com)
        {
            try
            {
                sp = new System.IO.Ports.SerialPort(Com, 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                sp.Open();
                return true;
            }
            catch
            { }
            return false;
        }
        public bool OpenChannel(int Channel, int LightValue)
        {
            try
            {
                lock (SpObj)
                {
                    string cmd = "#3" + Channel.ToString() + Convert.ToString(LightValue, 16).PadLeft(3, '0').ToUpper();
                    List<byte> Cmd1 = new List<byte>();
                    for (int i = 0; i < cmd.Length; i++)
                    {
                        Cmd1.Add((byte)Asc(cmd.Substring(i, 1)));
                    }
                    string CheckSum = GetBCCXorCode(Cmd1.ToArray());
                    sp.Write(cmd + CheckSum);
                    DateTime StartNow = DateTime.Now;
                    System.Threading.Thread.Sleep(10);
                    cmd = "#1" + Channel.ToString() + Convert.ToString(LightValue, 16).PadLeft(3, '0').ToUpper();
                    Cmd1.Clear();
                    for (int i = 0; i < cmd.Length; i++)
                    {
                        Cmd1.Add((byte)Asc(cmd.Substring(i, 1)));
                    }
                    CheckSum = GetBCCXorCode(Cmd1.ToArray());
                    sp.Write(cmd + CheckSum);
                    StartNow = DateTime.Now;
                    System.Threading.Thread.Sleep(10);
                }
                return true;
            }
            catch
            { }
            return false;
        }
        public bool CloseChannel(int Channel)
        {
            lock (SpObj)
            {
                List<byte> Cmd1 = new List<byte>();
                string cmd = string.Format("#2{0}029", new object[] { Channel.ToString() });
                for (int i = 0; i < cmd.Length; i++)
                {
                    Cmd1.Add((byte)Asc(cmd.Substring(i, 1)));
                }
                string CheckSum = GetBCCXorCode(Cmd1.ToArray());
                sp.Write(cmd + CheckSum);
                DateTime StartNow = DateTime.Now;
                System.Threading.Thread.Sleep(10);
            }
            return true;
        }
        public bool ReadChannel(int Channel, ref double LightValue)
        {
            lock (SpObj)
            {
                string Cmd = "#4" + Channel.ToString();
                string ConnCmd = Cmd + "000";
                List<byte> Cmd1 = new List<byte>();
                for (int i = 0; i < ConnCmd.Length; i++)
                {
                    Cmd1.Add((byte)Asc(ConnCmd.Substring(i, 1)));
                }
                string CheckSum = GetBCCXorCode(Cmd1.ToArray());
                sp.Write(ConnCmd + CheckSum);
                DateTime StartNow = DateTime.Now;
                System.Threading.Thread.Sleep(10);
            }
            return true;
        }
        /// <summary>
        /// BCC和校验代码返回16进制
        /// </summary>
        /// <param name="data">需要校验的数据包</param>
        /// <returns></returns>
        public string GetBCCXorCode(byte[] data)
        {
            byte CheckCode = 0;
            int len = data.Length;
            for (int i = 0; i < len; i++)
            {
                CheckCode ^= data[i];
            }
            return Convert.ToString(CheckCode, 16).ToUpper();
        }
        public static int Asc(string character)
        {
            if (character.Length == 1)
            {
                System.Text.ASCIIEncoding asciiEncoding = new System.Text.ASCIIEncoding();
                int intAsciiCode = (int)asciiEncoding.GetBytes(character)[0];
                return (intAsciiCode);
            }
            else
            {
                throw new Exception("Character is not valid.");
            }

        }


    }
}
