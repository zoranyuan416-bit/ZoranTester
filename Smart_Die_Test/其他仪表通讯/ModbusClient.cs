using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    //public delegate void MsgCallBack(int addr, int val);

    //public class ModbusClient
    //{
    //    private SerialPort SPort = new SerialPort();
    //    private int RcvValue = 0;
    //    public MsgCallBack pMsgCallBack;

    //    //打开串口
    //    public bool Open(string portName)
    //    {
    //        try
    //        {
    //            if (!SPort.IsOpen)
    //            {
    //                SPort.PortName = portName;
    //                SPort.BaudRate = 38400;
    //                SPort.DataBits = 8;
    //                SPort.Parity = Parity.None;
    //                SPort.StopBits = StopBits.One;
    //                SPort.ReadTimeout = -1;
    //                SPort.WriteTimeout = -1;
    //                SPort.DataReceived += SPort_DataReceived;
    //                SPort.Open();
    //            }

    //            return SPort.IsOpen;
    //        }
    //        catch
    //        {
    //            MyMessageBox.Show("打开连接出错");
    //            return false;
    //        }
    //    }

    //    void SPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    //    {
    //        if (!SPort.IsOpen) return;
    //        Delay(50);
    //        if (SPort.BytesToRead > 0)
    //        {
    //            byte[] dataBytes = new byte[SPort.BytesToRead];
    //            SPort.Read(dataBytes, 0, SPort.BytesToRead);
    //            if (CheckResponse(dataBytes, dataBytes.Length))
    //            {
    //                RcvValue = PressResponseBuff(dataBytes);
    //            }
    //            else
    //                RcvValue = -998;
    //        }
    //    }
    //    ///Rx:001-20 03 04 04 D2 16 2E E4 44
    //    private int PressResponseBuff(byte[] response)
    //    {
    //        var rcvValue = -998;
    //        if ((response[1] == 0x03) && (response[2] == 0x04))
    //        {
    //            rcvValue = (response[5] << 24) + (response[6] << 16) + (response[3] << 8) + response[4];
    //        }
    //        return rcvValue;
    //    }
    //    //关闭串口
    //    public bool Close()
    //    {
    //        try
    //        {
    //            if (SPort.IsOpen)
    //                SPort.Close();
    //            return SPort.IsOpen;
    //        }
    //        catch
    //        {
    //            return false;
    //        }
    //    }

    //    #region 检查CRC校验
    //    private bool CheckResponse(byte[] response, int Length)
    //    {
    //        byte[] CRC = new byte[2];
    //        GetCRC(response, Length, ref CRC);
    //        try
    //        {
    //            if (CRC[0] == response[Length - 2] && CRC[1] == response[Length - 1])
    //                return true;
    //            else
    //                return false;
    //        }
    //        catch
    //        {
    //            return false;
    //        }
    //    }
    //    #endregion

    //    #region 计算CRC
    //    private void GetCRC(byte[] message, int Length, ref byte[] CRC)
    //    {
    //        ushort CRCFull = 0xFFFF;
    //        byte CRCHigh = 0xFF, CRCLow = 0xFF;
    //        char CRCLSB;

    //        for (int i = 0; i < Length - 2; i++)
    //        {
    //            CRCFull = (ushort)(CRCFull ^ message[i]);

    //            for (int j = 0; j < 8; j++)
    //            {
    //                CRCLSB = (char)(CRCFull & 0x0001);
    //                CRCFull = (ushort)((CRCFull >> 1) & 0x7FFF);

    //                if (CRCLSB == 1)
    //                    CRCFull = (ushort)(CRCFull ^ 0xA001);
    //            }
    //        }
    //        CRC[1] = CRCHigh = (byte)((CRCFull >> 8) & 0xFF);
    //        CRC[0] = CRCLow = (byte)(CRCFull & 0xFF);
    //    }
    //    #endregion

    //    public static void Delay(int milliSecond)
    //    {
    //        int start = Environment.TickCount;
    //        while (Math.Abs(Environment.TickCount - start) < milliSecond)
    //        {
    //            Application.DoEvents();
    //        }
    //    }

    //    private object obj = new object();
    //    public double GetFromPLC(int address, int start = 0, int Count = 2)
    //    {
    //        byte funcCode = 0x03;
    //        byte[] message = new byte[8];
    //        message[0] = (byte)address;
    //        message[1] = funcCode;//读功能码
    //        message[2] = (byte)(start >> 8);//Modbus的地址小一
    //        message[3] = (byte)(start & 0xFF);
    //        message[4] = (byte)(Count >> 8);
    //        message[5] = (byte)(Count & 0xFF);
    //        byte[] CRC = new byte[2];
    //        GetCRC(message, message.Length, ref CRC);
    //        message[message.Length - 2] = CRC[0];
    //        message[message.Length - 1] = CRC[1];
    //        lock (obj)
    //        {
    //            SPort.DiscardInBuffer();
    //            SPort.DiscardOutBuffer();
    //            RcvValue = -999;

    //            for (int i = 0; i < 3; i++)
    //            {
    //                SPort.Write(message, 0, message.Length);
    //                DateTime time = DateTime.Now;
    //                while (true)
    //                {
    //                    Delay(10);
    //                    if (RcvValue != -999 && RcvValue != -998) break;
    //                    if (DateTime.Now.Subtract(time).TotalMilliseconds > 200)
    //                        break;
    //                }
    //                if (RcvValue != -999 && RcvValue != -998) break;
    //            }

    //            return Math.Abs(RcvValue * 0.1);
    //        }
    //    }


    //    public void ZeroClear(int address)
    //    {
    //        byte funcCode = 0x06;
    //        byte[] message = new byte[8];
    //        message[0] = (byte)address;
    //        message[1] = funcCode;//读功能码
    //        message[2] = (byte)(2 >> 8);//Modbus的地址小一
    //        message[3] = (byte)(2 & 0xFF);
    //        message[4] = (byte)(1 >> 8);
    //        message[5] = (byte)(1 & 0xFF);
    //        byte[] CRC = new byte[2];
    //        GetCRC(message, message.Length, ref CRC);
    //        message[message.Length - 2] = CRC[0];
    //        message[message.Length - 1] = CRC[1];

    //        lock (obj)
    //        {
    //            SPort.DiscardInBuffer();
    //            SPort.DiscardOutBuffer();
    //            RcvValue = -999;
    //            for (int i = 0; i < 3; i++)
    //            {
    //                SPort.Write(message, 0, message.Length);
    //                DateTime time = DateTime.Now;
    //                Delay(20);
    //            }
    //        }

    //    }

    //}
}
