using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{

   public class cMovetemControl
    {
       System.IO.Ports.SerialPort Sp = new System.IO.Ports.SerialPort();
       public bool IsOpen = false;
       public bool Initial(string Com)
       {
           try
           {
               return true;
               Sp = new System.IO.Ports.SerialPort(Com, 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
               Sp.Open();
               IsOpen = true;
               return true;
           }
           catch
           { }
           return false;
       }
       public bool HomeAction()
       {
           try
           {
               return true;
               string Cmd = "ABE50000CD";

               byte[] CmdByt = strToToHexByte(Cmd);

               Sp.Write(CmdByt, 0, CmdByt.Length);
               System.Threading.Thread.Sleep(1000);
               return true;
           }
           catch
           { }
           return false;
       }
       public bool ActionAutoZoom(double ZoomSize)
       {
           try
           {
               return true;
               string ZoomSizeStr=Convert.ToString(Convert.ToInt16( (ZoomSize * 100)),2).PadLeft(16,'0');
               string LowSizeStr = Convert.ToString(Convert.ToInt16((ZoomSize * 100)), 2).PadLeft(16, '0').Substring(8, 8);
               string HighSizeStr = Convert.ToString(Convert.ToInt16((ZoomSize * 100)), 2).PadLeft(16, '0').Substring(0, 8);
               string HighSizeStr1 = string.Format("{0:X}", System.Convert.ToInt32(HighSizeStr.Substring(0, 4), 2));
               string HighSizeStr2 = string.Format("{0:X}", System.Convert.ToInt32(HighSizeStr.Substring(4, 4), 2));
               string LowSizeStr1 = string.Format("{0:X}", System.Convert.ToInt32(LowSizeStr.Substring(0, 4), 2));// LowSizeStr.Substring(0, 4);
               string LowSizeStr2 = string.Format("{0:X}", System.Convert.ToInt32(LowSizeStr.Substring(4, 4), 2));
               //
              
               string Cmd = "AB11" + HighSizeStr1 + HighSizeStr2 + LowSizeStr1 + LowSizeStr2 + "CD";

               byte[] CmdByt = strToToHexByte(Cmd);

               Sp.Write(CmdByt, 0, CmdByt.Length);
               System.Threading.Thread.Sleep(1000);
             
               return true;
           }
           catch
           { }
           return false;
       }
       /// <字符串转16进制格式,不够自动前面补零>
       /// 
       /// </summary>
       /// <param name="hexString"></param>
       /// <returns></returns>
       private static byte[] strToToHexByte(string hexString)
       {
           int i;
           hexString = hexString.Replace(" ", "");//清除空格
           if ((hexString.Length % 2) != 0)//奇数个
           {
               byte[] returnBytes = new byte[(hexString.Length + 1) / 2];
               try
               {
                   for (i = 0; i < (hexString.Length - 1) / 2; i++)
                   {
                       returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
                   }
                   returnBytes[returnBytes.Length - 1] = Convert.ToByte(hexString.Substring(hexString.Length - 1, 1).PadLeft(2, '0'), 16);
               }
               catch
               {
                    // MyMessageBox.Show("含有非16进制字符", "提示");
                    return null;
               }
               return returnBytes;
           }
           else
           {
               byte[] returnBytes = new byte[(hexString.Length) / 2];
               try
               {
                   for (i = 0; i < returnBytes.Length; i++)
                   {
                       returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
                   }
               }
               catch
               {
                    //MyMessageBox.Show("含有非16进制字符", "提示");
                    return null;
               }
               return returnBytes;
           }
       }

       public void Close()
       {
           if (Sp.IsOpen)
               Sp.Close();
       }
       public short GetHighWord(int intval)
       {
           return (short)(intval >> 16);
       }

       public short GetLowWord(int intval)
       {
           return (short)intval;
       }
    }
}
