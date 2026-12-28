using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class MatrixSwitch
    {
        public SerialPort SwitchPort = null;
        public string ConStr = "";
        static int lockedValue = 0;

        public Dictionary<int, bool> ReadSwitchDic = new Dictionary<int, bool>();
        public Dictionary<int, bool> WriteSwitchDic = new Dictionary<int, bool>();
        public Dictionary<int, int> SwitchUsedCountDic = new Dictionary<int, int>();

        public Dictionary<eMatrixOut, Dictionary<eMatrixIn, int>> MatrixSwitchDic = new Dictionary<eMatrixOut, Dictionary<eMatrixIn, int>>();
        public Dictionary<ePDChannel, int> PdSwitchDic;

        public MatrixSwitch()
        {
            MatrixSwitchDic[eMatrixOut.Probe1] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 1,
                [eMatrixIn.SMU1] = 2,
                [eMatrixIn.SMU2] = 3,
                [eMatrixIn.SMU3] = 4,
                [eMatrixIn.Reserved1] = 5,
                [eMatrixIn.Reserved2] = 6
            };

            MatrixSwitchDic[eMatrixOut.Probe2] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 7,
                [eMatrixIn.SMU1] = 8,
                [eMatrixIn.SMU2] = 9,
                [eMatrixIn.SMU3] = 10,
                [eMatrixIn.Reserved1] = 11,
                [eMatrixIn.Reserved2] = 12
            };

            MatrixSwitchDic[eMatrixOut.Probe3] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 13,
                [eMatrixIn.SMU1] = 14,
                [eMatrixIn.SMU2] = 15,
                [eMatrixIn.SMU3] = 16,
                [eMatrixIn.Reserved1] = 17,
                [eMatrixIn.Reserved2] = 18
            };

            MatrixSwitchDic[eMatrixOut.PogoPin] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 19,
                [eMatrixIn.SMU1] = 20,
                [eMatrixIn.SMU2] = 21,
                [eMatrixIn.SMU3] = 22,
                [eMatrixIn.Reserved1] = 23,
                [eMatrixIn.Reserved2] = 24
            };

            MatrixSwitchDic[eMatrixOut.TO2_N] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 25,
                [eMatrixIn.SMU1] = 26,
                [eMatrixIn.SMU2] = 27,
                [eMatrixIn.SMU3] = 28,
                [eMatrixIn.Reserved1] = 29,
                [eMatrixIn.Reserved2] = 30
            };

            MatrixSwitchDic[eMatrixOut.TO2_P] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 31,
                [eMatrixIn.SMU1] = 32,
                [eMatrixIn.SMU2] = 33,
                [eMatrixIn.SMU3] = 34,
                [eMatrixIn.Reserved1] = 35,
                [eMatrixIn.Reserved2] = 36
            };

            MatrixSwitchDic[eMatrixOut.TO1_N] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 37,
                [eMatrixIn.SMU1] = 38,
                [eMatrixIn.SMU2] = 39,
                [eMatrixIn.SMU3] = 40,
                [eMatrixIn.Reserved1] = 41,
                [eMatrixIn.Reserved2] = 42
            };

            MatrixSwitchDic[eMatrixOut.TO1_P] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 43,
                [eMatrixIn.SMU1] = 44,
                [eMatrixIn.SMU2] = 45,
                [eMatrixIn.SMU3] = 46,
                [eMatrixIn.Reserved1] = 47,
                [eMatrixIn.Reserved2] = 48
            };

            MatrixSwitchDic[eMatrixOut.Reserved1] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 53,
                [eMatrixIn.SMU1] = 54,
                [eMatrixIn.SMU2] = 55,
                [eMatrixIn.SMU3] = 56,
                [eMatrixIn.Reserved1] = 57,
                [eMatrixIn.Reserved2] = 58
            };

            MatrixSwitchDic[eMatrixOut.Reserved2] = new Dictionary<eMatrixIn, int>
            {
                [eMatrixIn.GND] = 59,
                [eMatrixIn.SMU1] = 60,
                [eMatrixIn.SMU2] = 61,
                [eMatrixIn.SMU3] = 62,
                [eMatrixIn.Reserved1] = 63,
                [eMatrixIn.Reserved2] = 64
            };

            PdSwitchDic = new Dictionary<ePDChannel, int>()
            {
                [ePDChannel.PD1] = 49,
                [ePDChannel.PD2] = 50,
                [ePDChannel.PD3] = 51,
                [ePDChannel.PD4] = 52,
            };

        }
        public bool IsConnect = false;
        public bool IsInit = false;
        public void InitialConnect()
        {
            try
            {
                if (SwitchPort != null)
                {
                    SwitchPort.Close();
                    SwitchPort.Dispose();
                }
                SwitchPort = new SerialPort(ConStr, 115200, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                SwitchPort.ReadTimeout = -1;
                SwitchPort.WriteTimeout = -1;
                if (!SwitchPort.IsOpen)
                {
                    SwitchPort.Open();
                }
                IsConnect = SwitchPort.IsOpen;
                SwitchPort.DataReceived += new SerialDataReceivedEventHandler(SwitchReceiveData);
            }
            catch (Exception e)
            {
                if (SwitchPort != null)
                {
                    SwitchPort.Close();
                    SwitchPort.Dispose();
                }
                SwitchPort = null;
                IsConnect = false;
                SetLog("Exception," + e.Message);
            }
        }

        public void InitialSwitch()
        {
            while (Interlocked.Exchange(ref lockedValue, 1) != 0)
            {
                Thread.Sleep(10);
            }
            try
            {
                if (SwitchPort == null) InitialConnect();
                if (SwitchPort.IsOpen)
                {
                    //关闭所有开关
                    SwitchPort.DiscardInBuffer();
                    SwitchPort.DiscardOutBuffer();
                    SetLog(string.Format("[Send],0000000000000000", new object[] { }));
                    SwitchPort.Write("IO:SET 0000000000000000\n");
                    for (int i = 0; i < 64; i++)
                    {
                        ReadSwitchDic[i + 1] = false;
                        WriteSwitchDic[i + 1] = false;
                        SwitchUsedCountDic[i + 1] = 0;
                    }
                    Thread.Sleep(200);
                }

            }
            catch (Exception e)
            {
                if (SwitchPort != null)
                {
                    SwitchPort.Close();
                    SwitchPort.Dispose();
                }
                SwitchPort = null;
                IsConnect = false;
                SetLog("Exception," + e.Message);
            }
            Interlocked.Exchange(ref lockedValue, 0);
        }

        public bool IsCheckRight()
        {
            while (Interlocked.Exchange(ref lockedValue, 1) != 0)
            {
                Thread.Sleep(10);
            }
            bool IsOK = true;
            try
            {
                Thread.Sleep(100);
                SwitchPort.Write("IO:READ?\n");
                Thread.Sleep(300);
                var keyArray = WriteSwitchDic.Keys.ToArray();
                for (int i = 0; i < keyArray.Length; i++)
                {
                    if (WriteSwitchDic[keyArray[i]] != ReadSwitchDic[keyArray[i]])
                    {
                        IsOK = false;
                        SetLog("[Check],Wrong:" + i);
                        break;
                    }
                }
                if (!IsOK)
                {
                    IsOK = true;
                    Thread.Sleep(200);
                    SwitchPort.Write("IO:READ?\n");
                    Thread.Sleep(300);
                    for (int i = 0; i < keyArray.Length; i++)
                    {
                        if (WriteSwitchDic[keyArray[i]] != ReadSwitchDic[keyArray[i]])
                        {
                            IsOK = false;
                            SetLog("[Check],Wrong:" + i);
                            break;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                IsOK = false;
                SetLog(string.Format("[Check],{0}", new object[] { e.Message }));
            }

            Interlocked.Exchange(ref lockedValue, 0);
            return IsOK;

        }

        private void UpDateSwitchUsedCount()
        {
            while (Interlocked.Exchange(ref lockedValue, 1) != 0)
            {
                Thread.Sleep(10);
            }
            try
            {
                if (IsInit)
                {
                    if (SwitchPort.IsOpen)
                    {
                        //更新所有继电器使用次数
                        var keyArray = SwitchUsedCountDic.Keys.ToArray();
                        for (int i = 0; i < keyArray.Length; i++)
                        {
                            SwitchPort.Write(string.Format("WRITE:Count {0} {1}\n", new object[] { keyArray[i], SwitchUsedCountDic[keyArray[i]] }));
                            Thread.Sleep(50);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                if (SwitchPort != null)
                {
                    SwitchPort.Close();
                    SwitchPort.Dispose();
                }
                SwitchPort = null;
                SetLog("Exception," + e.Message);
            }
            Interlocked.Exchange(ref lockedValue, 0);
        }

        public void ChangeMatrixSwitch(List<int> SwChannel, List<bool> SwStatus)
        {
            while (Interlocked.Exchange(ref lockedValue, 1) != 0)
            {
                Thread.Sleep(10);
            }
            try
            {
                if (SwitchPort == null) InitialConnect();
                if (SwitchPort.IsOpen)
                {
                    SwitchPort.DiscardInBuffer();
                    SwitchPort.DiscardOutBuffer();

                    for (int i = 0; i < SwChannel.Count; i++)
                    {
                        WriteSwitchDic[SwChannel[i]] = SwStatus[i];
                        SwitchUsedCountDic[SwChannel[i]]++;
                    }
                    char[] binArray = new char[WriteSwitchDic.Count];
                    foreach (var t in WriteSwitchDic)
                    {
                        binArray[t.Key - 1] = t.Value ? '1' : '0';
                    }
                    var sendMsg = BinStringToHexString(binArray);
                    SwitchPort.Write(string.Format("IO:SET {0}\n", new object[] { sendMsg }));
                    SetLog(string.Format("[Send],{0}", new object[] { sendMsg }));
                    Thread.Sleep(50);
                }
            }
            catch (Exception e)
            {
                SetLog(string.Format("[Send],{0}", new object[] { e.Message }));
            }

            Interlocked.Exchange(ref lockedValue, 0);
        }

        public void SendToMatrixSwitch()
        {
            while (Interlocked.Exchange(ref lockedValue, 1) != 0)
            {
                Thread.Sleep(10);
            }
            try
            {
                if (SwitchPort == null) InitialConnect();
                if (SwitchPort.IsOpen)
                {
                    SwitchPort.DiscardInBuffer();
                    SwitchPort.DiscardOutBuffer();

                    var keyArray = WriteSwitchDic.Keys.ToArray();
                    for (int i = 0; i < keyArray.Length; i++)
                    {
                        if (WriteSwitchDic[keyArray[i]] != ReadSwitchDic[keyArray[i]])
                        {
                            SwitchUsedCountDic[i]++;
                        }
                    }

                    char[] binArray = new char[WriteSwitchDic.Count];
                    foreach (var t in WriteSwitchDic)
                    {
                        binArray[t.Key - 1] = t.Value ? '1' : '0';
                    }
                    var sendMsg = BinStringToHexString(binArray);
                    SwitchPort.Write(string.Format("IO:SET {0}\n", new object[] { sendMsg }));
                    SetLog(string.Format("[Send],{0}", new object[] { sendMsg }));
                    Thread.Sleep(100);
                }
            }
            catch (Exception e)
            {
                SetLog(string.Format("[Send],{0}", new object[] { e.Message }));
            }

            Interlocked.Exchange(ref lockedValue, 0);
        }

        bool IsCheck = false;
        public bool SendToMatrixSwitchWithCheck()
        {
            while (Interlocked.Exchange(ref lockedValue, 1) != 0)
            {
                Thread.Sleep(5);
            }

            bool IsOK = true;
            try
            {
                if (SwitchPort == null) InitialConnect();
                if (SwitchPort.IsOpen)
                {
                    SwitchPort.DiscardInBuffer();
                    SwitchPort.DiscardOutBuffer();
                    var keyArray = WriteSwitchDic.Keys.ToArray();
                    for (int i = 0; i < keyArray.Length; i++)
                    {
                        if (WriteSwitchDic[keyArray[i]] != ReadSwitchDic[keyArray[i]])
                        {
                            SwitchUsedCountDic[keyArray[i]]++;
                        }
                    }

                    char[] binArray = new char[WriteSwitchDic.Count];
                    foreach (var t in WriteSwitchDic)
                    {
                        binArray[t.Key - 1] = t.Value ? '1' : '0';
                    }
                    var sendMsg = BinStringToHexString(binArray);
                    SetLog(string.Format("[Send],{0}", new object[] { sendMsg }));
                    IsCheck = false;
                    SwitchPort.Write(string.Format("IO:SET {0}\n", new object[] { sendMsg }));
                    Thread.Sleep(100);
                    IsOK = IsCheck;
                    try
                    {
                        if (!IsOK)
                        {
                            IsOK = true;
                            Thread.Sleep(100);
                            SwitchPort.Write("IO:READ?\n");
                            Thread.Sleep(50);
                            for (int i = 0; i < keyArray.Length; i++)
                            {
                                if (WriteSwitchDic[keyArray[i]] != ReadSwitchDic[keyArray[i]])
                                {
                                    IsOK = false;
                                    SetLog("[Check],Wrong:" + i);
                                    break;
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        IsOK = false;
                        SetLog(string.Format("[Check],{0}", new object[] { e.Message }));
                    }
                }
            }
            catch (Exception e)
            {
                IsOK = false;
                SetLog(string.Format("[Send],{0}", new object[] { e.Message }));
            }
            Interlocked.Exchange(ref lockedValue, 0);
            return IsOK;
        }


        public void SwitchReceiveData(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                Thread.Sleep(30);
                SerialPort serialPort = (SerialPort)sender;
                int bytesToRead = serialPort.BytesToRead;
                byte[] data = new byte[bytesToRead];
                serialPort.Read(data, 0, bytesToRead);
                string dataStr = Encoding.Default.GetString(data, 0, data.Length).TrimEnd();
                if (!string.IsNullOrEmpty(dataStr))
                {
                    SetLog(string.Format("[Rec],{0}", new object[] { dataStr }));

                    if (dataStr.Contains("ok"))
                    {
                        IsCheck = true;
                    }
                    else if (dataStr.Contains("IO"))
                    {
                        int indexStart = dataStr.IndexOf(' ') + 1;
                        string hexStr = dataStr.Substring(indexStart, 16);
                        if (hexStr.Length == 16)
                        {
                            var b = HexString2BinString(hexStr);
                            if (b.Length >= ReadSwitchDic.Count)
                            {
                                for (int i = 0; i < ReadSwitchDic.Count; i++)
                                {
                                    ReadSwitchDic[i + 1] = b[i] == '1';
                                }
                            }
                        }
                    }
                    else if (dataStr.Contains("Relay"))
                    {
                        int IndexStart = dataStr.IndexOf(' ') + 1;
                        string hexStr = dataStr.Substring(IndexStart);
                    }
                    else if (dataStr.Contains("RelayAll"))
                    {
                        int IndexStart = dataStr.IndexOf(' ') + 1;
                        string hexStr = dataStr.Substring(IndexStart);
                    }

                }
            }
            catch (Exception ex)
            {
                SetLog(string.Format("[Rec],{0}", new object[] { ex.Message }));
            }
        }


        private static string BinStringToHexString(char[] binCharArray)
        {
            try
            {
                string returnStr = "";
                char[] binArray = new char[binCharArray.Length];
                Array.Copy(binCharArray, binArray, binArray.Length);
                Array.Reverse(binArray);
                string binString = new string(binArray);
                binString = binString.Replace(" ", "");
                binString = binString.Replace("-", "");
                if ((binString.Length % 4) != 0) return null;
                byte[] returnBytes = new byte[binString.Length / 4];
                for (int i = 0; i < returnBytes.Length; i++)
                {
                    int d = Convert.ToInt32(binString.Substring(i * 4, 4), 2);
                    returnStr += d.ToString("X");
                }
                return returnStr;
            }
            catch (Exception e)
            {
            }
            return null;
        }

        private static char[] HexString2BinString(string hexString)
        {
            try
            {
                string result = "";
                hexString = hexString.Replace(" ", "");
                hexString = hexString.Replace("-", "");
                if ((hexString.Length % 2) != 0) return null;
                byte[] returnBytes = new byte[hexString.Length / 2];
                for (int i = 0; i < returnBytes.Length; i++)
                {
                    returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
                    result += Convert.ToString(returnBytes[i], 2).PadLeft(8, '0');
                }
                var charArray = result.ToCharArray();
                Array.Reverse(charArray);
                return charArray;
            }
            catch (Exception ex)
            {
            }

            return null;
        }


        private static object obj = new object();
        public void SetLog(string Message)
        {
            try
            {
                string Path = "C:\\LIV\\Log\\SwitchLog\\";
                if (!Directory.Exists(Path))
                    Directory.CreateDirectory(Path);
                Message = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss_fff") + " =>> " + Message + "\r\n";
                lock (obj)
                {
                    using (StreamWriter sw = new StreamWriter(Path + DateTime.Now.ToString("yyyy_MM_dd_") + ConStr + ".txt", true))
                    {
                        sw.Write(Message);
                    }
                }
            }
            catch
            {
            }
        }


        public enum eMatrixOut
        {
            Probe1,
            Probe2,
            Probe3,
            PogoPin,
            TO2_N,
            TO2_P,
            TO1_N,
            TO1_P,
            Reserved1,
            Reserved2,
        }

        public enum eMatrixIn
        {
            SMU1,
            SMU2,
            SMU3,
            GND,
            Reserved1,
            Reserved2,
        }

        public enum ePDChannel
        {
            PD1,
            PD2,
            PD3,
            PD4,
        }
    }
}
