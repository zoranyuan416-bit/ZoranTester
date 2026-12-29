using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    class JIALILightControl : ILightController
    {
        private readonly SerialPort _serialPort = null;

        private readonly object _spObj = new object();
        public StringBuilder strRec = new StringBuilder();
        public StringBuilder strRend = new StringBuilder();
        public JIALILightControl()
        {
            this._serialPort = new SerialPort
            {
                BaudRate = 115200,
                Parity = System.IO.Ports.Parity.None,
                DataBits = 8,
                StopBits = System.IO.Ports.StopBits.One
            };
            _serialPort.DataReceived += new SerialDataReceivedEventHandler(PortDataReceive);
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
            catch (Exception)
            {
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
                        _serialPort.Close();
                }
            }
            catch
            {
            }
        }
        public void PortDataReceive(object sender, SerialDataReceivedEventArgs e)
        {

            Thread.Sleep(20);
            try
            {
                int Readlen = _serialPort.BytesToRead;
                if (Readlen == 1)
                {   //设置亮度时，控制器接收到指令后返回的指令为$或&，因此为1个字节
                    byte[] DataRec = new byte[1];
                    _serialPort.Read(DataRec, 0, 1);
                    string RecDataBuffer = Encoding.ASCII.GetString(DataRec);
                    strRec.Clear();
                    strRec = new StringBuilder(RecDataBuffer);

                }

                if (Readlen == 8)
                {
                    //232通讯 ，获取亮度时，新款控制器接收到指令后返回的指令为8个字节
                    byte[] DataRec = new byte[8];
                    _serialPort.Read(DataRec, 0, 8);
                    string RecDataBuffer = Encoding.ASCII.GetString(DataRec);
                    strRec.Clear();
                    strRec = new StringBuilder(RecDataBuffer);
                }
                if (Readlen == 9)
                {
                    //232通讯 获取亮度时，部分老款控制器接收到指令后返回的指令为9个字节，前置多一个"$"，因此删除
                    byte[] DataRec = new byte[9];
                    _serialPort.Read(DataRec, 0, 9);
                    string RecDataBuffer = Encoding.ASCII.GetString(DataRec);
                    strRec.Clear();
                    RecDataBuffer = RecDataBuffer.Replace("$$", "$");
                    strRec = new StringBuilder(RecDataBuffer);
                }
                if (Readlen == 3)
                {
                    //485通讯，成功返回3位
                    byte[] DataRec = new byte[3];
                    _serialPort.Read(DataRec, 0, 3);
                    string RecDataBuffer = Encoding.ASCII.GetString(DataRec);
                    strRec.Clear();
                    strRec = new StringBuilder(RecDataBuffer);
                }
                if (Readlen == 10)
                {
                    //485通讯，获取亮度成功返回11位
                    byte[] DataRec = new byte[10];
                    _serialPort.Read(DataRec, 0, 10);
                    string RecDataBuffer = Encoding.ASCII.GetString(DataRec);
                    strRec.Clear();
                    strRec = new StringBuilder(RecDataBuffer);
                }
                _serialPort.DiscardInBuffer();





            }
            catch (Exception)
            {


            }
        }
        public bool CloseChannel(int Channel)
        {
            try
            {
                lock (_spObj)
                {
                    if (!_serialPort.IsOpen) return false;
                    string value_str = Convert.ToInt32(0).ToString("X");
                    if (value_str.Length == 1)
                    {
                        value_str = "00" + value_str;
                    }

                    switch (value_str.Length)
                    {
                        case 1:
                            value_str = "00" + value_str;
                            break;
                        case 2:
                            value_str = "0" + value_str;
                            break;
                        default:
                            break;
                    }
                    string msg = "$3" + Channel + value_str;
                    msg = msg + GetXorResualt(msg);
                    _serialPort.Write(msg);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool OpenChannel(int Channel, int LightValue)
        {
            try
            {
                lock (_spObj)
                {
                    if (!_serialPort.IsOpen) return false;
                    string value_str = Convert.ToInt32(LightValue).ToString("X");
                    if (value_str.Length == 1)
                    {
                        value_str = "00" + value_str;
                    }

                    switch (value_str.Length)
                    {
                        case 1:
                            value_str = "00" + value_str;
                            break;
                        case 2:
                            value_str = "0" + value_str;
                            break;
                        default:
                            break;
                    }
                    string msg = "$3" + Channel + value_str;
                    msg = msg + GetXorResualt(msg);
                    _serialPort.Write(msg);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool ReadChannel(int Channel, ref double LightValue)
        {
            try
            {
                lock (_spObj)
                {
                    if (!_serialPort.IsOpen) return false;
                    string dataRec = "$4" + Channel + "000";
                    dataRec = dataRec + GetXorResualt(dataRec);
                    strRec.Clear();
                    _serialPort.Write(dataRec);
                    Thread.Sleep(100);
                    dataRec = strRec.ToString();
                    if (dataRec.Length < 6) return false;
                    dataRec = dataRec.Substring(3, 3);
                    int convertTodec = Convert.ToInt32(dataRec, 16);
                    LightValue = (double)convertTodec;
                    return true;
                }
            }
            catch (Exception)
            {

                return false;
            }
        }
        public string GetXorResualt(string msg)
        {
            //获取字节数组
            byte[] b = Encoding.ASCII.GetBytes(msg);
            // xorResult 存放校验结注意：初值首元素值
            byte xorResult = b[0];
            // 求xor校验注意：XOR运算第二元素始
            for (int i = 1; i < b.Length; i++)
            {
                xorResult ^= b[i];
            }
            // 运算xorResultXOR校验结，^=为异或符号
            // MessageBox.Show();
            return xorResult.ToString("X");

        }
    }
}
