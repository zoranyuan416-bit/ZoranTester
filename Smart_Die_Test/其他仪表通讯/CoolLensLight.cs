using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public class CoolLensLight : ILightController
    {
        private readonly SerialPort _serialPort = null;

        private readonly object _spObj = new object();

        public CoolLensLight()
        {
            this._serialPort = new SerialPort
            {
                BaudRate = 9600,
                Parity = System.IO.Ports.Parity.None,
                DataBits = 8,
                StopBits = System.IO.Ports.StopBits.One
            };
            _serialPort.DataReceived += new SerialDataReceivedEventHandler(ReceiveData);
        }


        public bool OpenLightPort(string portName)
        {
            try
            {
                lock (_spObj)
                {
                    if (_serialPort.IsOpen)
                    {
                        _serialPort.Close();
                    }
                    _serialPort.PortName = portName;
                    _serialPort.Open();
                    return _serialPort.IsOpen;
                }
            }
            catch (Exception e)
            {

                MyMessageBox.Show(e.Message.ToString());
                return false;
            }
        }

        public void CloseLightPort()
        {
            try
            {
                lock (_spObj)
                {
                    if (_serialPort.IsOpen)
                    {
                        _serialPort.Close();
                    }
                }
            }
            catch (Exception e)
            {
                MyMessageBox.Show(e.Message.ToString());
            }
        }

        private string StartStr = "$";
        public enum cmdStr
        {
            OPEN = 0x01,
            CLOSE = 0x02,
            SET = 0x03
        }


        public bool SetChannel(int channel, cmdStr cmd, int lightValue)
        {
            try
            {
                lock (_spObj)
                {
                    StringBuilder sb = new StringBuilder();
                    if (!_serialPort.IsOpen) return false;
                    sb.Append(StartStr);
                    sb.Append((int)cmd);
                    sb.Append(channel);
                    sb.Append(lightValue.ToString("X").PadLeft(3, '0'));
                    string crcStr = CRC(sb.ToString());
                    sb.Append(crcStr);
                    byte[] data = System.Text.Encoding.Default.GetBytes(sb.ToString());
                    _serialPort.Write(data, 0, data.Length);
                    Thread.Sleep(10);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
                return false;
            }
        }

        public void ReceiveData(object sender, SerialDataReceivedEventArgs e)
        {
            Thread.Sleep(100);
            SerialPort _SerialPort = (SerialPort)sender;
            int _bytesToRead = _SerialPort.BytesToRead;
            byte[] data = new byte[_bytesToRead];
            _SerialPort.Read(data, 0, _bytesToRead);
            string dataStr = Encoding.Default.GetString(data, 0, data.Length).TrimEnd();
        }

        /// <summary>
        /// CRC异或校验
        /// </summary>
        /// <param name="cmdStr">命令字符串</param>
        /// <returns></returns>
        private static string CRC(string cmdStr)
        {
            try
            {
                byte[] a = Encoding.ASCII.GetBytes(cmdStr);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < a.Length; i++)
                {
                    sb.Append(a[i].ToString("X"));
                }
                string cmdX = sb.ToString();
                int CRCCode = 0;
                for (int i = 1; i < cmdX.Length / 2; i++)
                {
                    string cmdHex = cmdX.Substring(i * 2, 2);
                    if (i == 1)
                    {
                        string cmdPrvHex = cmdX.Substring((i - 1) * 2, 2);
                        CRCCode = (byte)Convert.ToInt32(cmdPrvHex, 16) ^ (byte)Convert.ToInt32(cmdHex, 16);
                    }
                    else
                    {
                        CRCCode = (byte)CRCCode ^ (byte)Convert.ToInt32(cmdHex, 16);
                    }
                }
                return Convert.ToString(CRCCode, 16).ToUpper();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool OpenChannel(int Channel, int LightValue)
        {
            cmdStr cmd = cmdStr.SET;
            return SetChannel(Channel, cmd, LightValue);
        }

        public bool CloseChannel(int Channel)
        {
            cmdStr cmd = cmdStr.CLOSE;
            return SetChannel(Channel, cmd, 0);
        }

        public bool ReadChannel(int Channel, ref double LightValue)
        {
            // CoolLens has no response parser in this driver.  A successful
            // write must not be reported as a measured brightness value.
            return false;
        }
    }
}
