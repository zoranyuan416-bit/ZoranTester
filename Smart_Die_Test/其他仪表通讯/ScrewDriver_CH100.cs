using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    /// <summary>
    /// 字节数组转换的帮助类
    /// </summary>
    public class BytesTools
    {
        public static string ByteArrToHex(byte[] cmd, int offset, int length, bool isAddEmpty = true)
        {
            //if (cmd == null || cmd.Length == 0) return null;
            StringBuilder sb = new StringBuilder();
            for (int i = offset; i < offset + length; i++)
            {
                sb.Append(cmd[i].ToString("X2"));
                if (isAddEmpty) sb.Append(" ");
            }
            return sb.ToString();
        }

        /// <summary>
        /// 字节数组转换成十六进制字符串,指定是否每个字节加一个空格
        /// </summary>
        public static string ByteArrToHex(byte[] cmd, bool isAddEmpty = true)
        {
            return ByteArrToHex(cmd, 0, cmd.Length, isAddEmpty);
        }
        /// <summary>
        /// 将16进制字符串转换成byte数组（）,每2个字符转换为1个byte
        /// </summary>
        public static byte[] HexToByteArr(string data)
        {
            data = data.Replace(" ", "");
            int count = data.Length;
            if (data.Length % 2 != 0)
            {
                count--;
                //throw new Exception("转换的数据格式不正确");
            }
            List<byte> dataList = new List<byte>();
            for (int i = 0; i < count; i += 2)
            {
                dataList.Add(Convert.ToByte(data.Substring(i, 2), 16));
            }
            return dataList.ToArray();
        }
        /// <summary>
        /// 查找指定数组的位置，未找到返回-1
        /// </summary>
        /// <param name="src">要查找的源数据</param>
        /// <param name="offset">源数据偏移量</param>
        /// <param name="count">源数据长度</param>
        /// <param name="tar">查找的目标数据</param>
        /// <returns>返回首次出现的位置</returns>
        public static int FindBytes(byte[] src, int offset, int count, params byte[] tar)
        {
            if (tar.Length == 0) return 0;
            int index = -1;
            for (int i = 0; i <= count - tar.Length; i++)
            {
                for (int j = 0; j < tar.Length; j++)
                {
                    if (src[offset + i] != tar[j])
                    {
                        if (index >= 0) i = index - offset;
                        index = -1;
                        break;
                    }
                    if (index == -1) index = offset + i;
                    i++;
                }
                if (index >= 0) break;
            }

            return index;
        }

        /// <summary>
        /// 低字节与高字节转换
        /// </summary>
        public static byte[] LittleToBigEndian(byte[] source, int startIndex, int count)
        {
            byte[] bs = new byte[count];
            for (int i = 0; i < count; i++)
            {
                bs[i] = source[count - 1 - i + startIndex];
            }
            return bs;
        }
        /// <summary>
        /// 将data数组的顺序翻转（高低位转换）
        /// </summary>
        public static byte[] Reverse(byte[] data)
        {
            byte tmp;
            for (int i = 0; i < data.Length / 2; i++)
            {
                tmp = data[i];
                data[i] = data[data.Length - 1 - i];
                data[data.Length - 1 - i] = tmp;
            }
            return data;
        }
        /// <summary>
        /// 低字节与高字节转换
        /// </summary>
        public static byte[] LittleToBigEndian(byte[] source)
        {
            return LittleToBigEndian(source, 0, source.Length);
        }
        /// <summary>
        /// 计算CRC校验码
        /// Cyclic Redundancy Check 循环冗余校验码
        /// 是数据通信领域中最常用的一种差错校验码
        /// 特征是信息字段和校验字段的长度可以任意选定
        /// </summary>
        public static byte[] CRC16_C(byte[] buffer, int startIndex, int endIndex)
        {
            byte num = 0xff;
            byte num2 = 0xff;

            byte num3 = 1;
            byte num4 = 160;

            for (int i = startIndex; i <= endIndex; i++)
            {
                //位异或运算
                num = (byte)(num ^ buffer[i]);

                for (int j = 0; j <= 7; j++)
                {
                    byte num5 = num2;
                    byte num6 = num;

                    //位右移运算
                    num2 = (byte)(num2 >> 1);
                    num = (byte)(num >> 1);

                    //位与运算
                    if ((num5 & 1) == 1)
                    {
                        //位或运算
                        num = (byte)(num | 0x80);
                    }
                    if ((num6 & 1) == 1)
                    {
                        num2 = (byte)(num2 ^ num4);
                        num = (byte)(num ^ num3);
                    }
                }
            }
            return new byte[] { num, num2 };
        }
        /// <summary>
        /// 计算CRC校验码
        /// Cyclic Redundancy Check 循环冗余校验码
        /// 是数据通信领域中最常用的一种差错校验码
        /// 特征是信息字段和校验字段的长度可以任意选定
        /// </summary>
        public static byte[] CRC16_C(byte[] buffer)
        {
            return CRC16_C(buffer, 0, buffer.Length - 1);
        }
        /// <summary>
        /// 字节数组转换为单精度浮点（低字节在前，高字节在后）
        /// </summary>
        public static float BytesToFloat(byte[] data, int startIndex)
        {
            byte[] bs = LittleToBigEndian(data, startIndex, 4);
            float r = BitConverter.ToSingle(bs, 0);
            return r;
        }

        /// <summary>
        /// 字节数组转换为短整型
        /// </summary>
        /// <param name="data">数组</param>
        /// <param name="startIndex">起始序号，包含</param>
        /// <param name="changLH">是否转换大小端，默认：true 进行转换，只有"低字节在前，高字节在后"时才需要转换</param>
        /// <returns></returns>
        public static short BytesToShort(byte[] data, int startIndex, bool changLH = true)
        {
            byte[] bs = new byte[2];
            if (changLH)
                bs = LittleToBigEndian(data, startIndex, 2);
            else
                Array.Copy(data, startIndex, bs, 0, 2);

            return BitConverter.ToInt16(bs, 0);
        }

        public static ushort CRC16ByRedundancy(byte[] data, int startIndex, int endIndex)
        {
            ushort crc = 0xFFFF;
            for (int i = startIndex; i <= endIndex; i++)
            {
                crc = (ushort)(crc >> 8 ^ data[i]);
                for (byte j = 0; j < 8; j++)
                {
                    int check = crc & 0x0001;
                    crc >>= 1;
                    if (check == 0x0001)
                    {
                        crc ^= 0xA001;
                    }
                }
            }
            return crc;
        }

        public static ushort HZCRC16ByNum(byte[] data, int startIndex, int endIndex)
        {
            ushort crc = 0;
            for (int i = startIndex; i <= endIndex; i++)
            {
                crc = (ushort)(crc ^ data[i] << 8);
                for (byte j = 0; j < 8; j++)
                {
                    if ((crc & 0x8000) != 0)
                    {
                        crc = (ushort)(crc << 1 ^ 0x1021);
                    }
                    else crc <<= 1;
                }
            }
            return crc;
        }
        public static ushort HZCRC16ByNum(byte[] data)
        {
            return HZCRC16ByNum(data, 0, data.Length - 1);
        }
        public static byte[] HZCRC16(byte[] data, int startIndex, int endIndex)
        {
            var crc = HZCRC16ByNum(data, startIndex, endIndex);
            byte[] r = BitConverter.GetBytes(crc);
            return r;
        }
        public static byte[] HZCRC16(byte[] data)
        {
            return HZCRC16(data, 0, data.Length - 1);
        }
    }

    public delegate void OnScrewClientData(string Msg);
    ///<summary>
    ///CH100电批
    ///</summary>   
    public class ScrewDriver_CH100
    {
        Socket clientSocket;
        private string _Ip = "";
        private int _SvPortNo;
        //接收服务端发送的数据
        public event OnScrewClientData RevData;
        public void Connect(int Port, string Ip)
        {
            try
            {
                IPAddress ip = IPAddress.Parse(Ip);
                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                //连接服务端
                clientSocket.Connect(ip, Convert.ToInt32(Port));
                _SvPortNo = Port;
                _Ip = Ip;
            }
            catch
            {
                if (RevData != null)
                    RevData($"{Ip}:{Port} Connect UnSuceefully");
            }
        }
        private bool Reconnect()
        {
            try
            {
                clientSocket?.Shutdown(SocketShutdown.Both);
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"{ex.Message}", $"{ex.Message}", System.Drawing.Color.Red);
            }

            try
            {
                clientSocket?.Close();
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"{ex.Message}", $"{ex.Message}", System.Drawing.Color.Red);
            }

            Thread.Sleep(200); // why: 给系统释放端口时间

            Connect(_SvPortNo, _Ip);
            if (clientSocket.Connected)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 拧紧
        /// </summary>
        /// <returns></returns>
        public bool Tighten()
        {
        A_Retry:
            bool retry = false;
            try
            {
                byte[] src = new byte[12];
                src[0] = 0x00; //报文序列号，2字节00 00
                src[1] = 0x00;

                src[2] = 0x00; //Modbus协议标志，2字节00 00
                src[3] = 0x00;

                src[4] = 0x00; //Unit长度+PDU的长度
                src[5] = 0x06;

                src[6] = 0x02;//从站号 02

                src[7] = 0x06;//功能码 03读 06写

                src[8] = 0x02;//寄存器地址，2字节
                src[9] = 0x02;

                src[10] = 0x00;//修改的值，2字节
                src[11] = 0x11;
                clientSocket.Send(src);
                string ReciveData = "";
                Thread.Sleep(50);
                return HandleResponse(0x06, ReciveData, "Tighten Fail");
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"{ex.Message}", $"{ex.Message}", System.Drawing.Color.Red);
                for (int i = 0; i < 3; i++)
                {
                    retry = Reconnect();
                    if (retry)
                    {
                        break;
                    }
                    Thread.Sleep(200);
                }
            }
            if (retry)
            {
                goto A_Retry;
            }
            return false;
        }

        /// <summary>
        /// 拧松
        /// </summary>
        /// <returns></returns>
        public bool Unscrew()
        {
        A_Retry:
            bool retry = false;
            try
            {
                byte[] src = new byte[12];
                src[0] = 0x00; //报文序列号，2字节00 00
                src[1] = 0x00;

                src[2] = 0x00; //Modbus协议标志，2字节00 00
                src[3] = 0x00;

                src[4] = 0x00; //Unit长度+PDU的长度
                src[5] = 0x06;

                src[6] = 0x02;//从站号 02

                src[7] = 0x06;//功能码 03读 06写

                src[8] = 0x02;//寄存器地址，2字节
                src[9] = 0x02;

                src[10] = 0x00;//修改的值，2字节
                src[11] = 0x33;
                clientSocket.Send(src);
                string ReciveData = "";
                Thread.Sleep(50);
                return HandleResponse(0x06, ReciveData, "Unscrew Fail");
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"{ex.Message}", $"{ex.Message}", System.Drawing.Color.Red);
                for (int i = 0; i < 3; i++)
                {
                    retry = Reconnect();
                    if (retry)
                    {
                        break;
                    }
                    Thread.Sleep(200);
                }
            }
            if (retry)
            {
                goto A_Retry;
            }
            return false;
        }

        /// <summary>
        /// 切换任务
        /// </summary>
        /// <param name="num">0-22</param>
        /// <returns></returns>
        public bool SwitchTask(int num)
        {
        A_Retry:
            bool retry = false;
            try
            {
                byte[] src = new byte[12];
                src[0] = 0x00; //报文序列号，2字节00 00
                src[1] = 0x00;

                src[2] = 0x00; //Modbus协议标志，2字节00 00
                src[3] = 0x00;

                src[4] = 0x00; //Unit长度+PDU的长度
                src[5] = 0x06;

                src[6] = 0x02;//从站号 02

                src[7] = 0x06;//功能码 03读 06写

                src[8] = 0x02;//寄存器地址，2字节
                src[9] = 0x01;

                src[10] = 0x00;//修改的值，2字节
                src[11] = (byte)num;
                clientSocket.Send(src);
                string ReciveData = "";
                Thread.Sleep(150);
                return HandleResponse(0x06, ReciveData, "SwitchTask Fail");
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"{ex.Message}", $"{ex.Message}", System.Drawing.Color.Red);
                for (int i = 0; i < 3; i++)
                {
                    retry = Reconnect();
                    if (retry)
                    {
                        break;
                    }
                    Thread.Sleep(200);
                }
            }
            if (retry)
            {
                goto A_Retry;
            }
            return false;

        }

        /// <summary>
        /// 统一处理响应消息
        /// </summary>
        /// <param name="response">响应消息</param>
        /// <param name="errorMsg">假如出错后，返回的错误信息</param>
        /// <returns></returns>
        private bool HandleResponse(byte cmd, string response, string errorMsg)
        {
            return true;//判断IO，不通过返回值判断
            if (!string.IsNullOrEmpty(response))
            {
                if (BytesTools.HexToByteArr(response)[7] == cmd)
                    return true;
                else if (BytesTools.HexToByteArr(response)[7] == 0x83)
                {
                    switch (BytesTools.HexToByteArr(response)[8])
                    {
                        case 0x01:
                            errorMsg += ":Function error";//非法功能
                            break;
                        case 0x02:
                            errorMsg += ":Address error";//非法数据地址
                            break;
                        case 0x03:
                            errorMsg += ":Data error";//非法数据值
                            break;
                        case 0x04:
                            errorMsg += ":Drive error";//从站设备故障
                            break;
                        case 0x06:
                            errorMsg += ":Drive busy";//设备忙
                            break;
                        case 0x12:
                            errorMsg += ":Write error";//不支持写入
                            break;
                        case 0x0A:
                            errorMsg += ":Value out of range";//设定值超范围
                            break;

                    }
                    //   ErrorEvent?.Invoke(DriverExcEnum.Unknown, DriverId, errorMsg);
                }


            }
            return false;
        }
    }
}
