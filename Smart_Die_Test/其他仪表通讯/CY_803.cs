using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class CY_803 : IDisposable, IShaftCard
    {
        System.IO.Ports.SerialPort sp = new System.IO.Ports.SerialPort();
        object CYObj = new object();
        public bool IsReadPosReal { get; set; } = true;
        public bool WaitCmdCompelte()
        {
            System.Threading.Thread.Sleep(200);
            return false;
            bool lret = false;
            DateTime StartTime = DateTime.Now;
            while (true)
            {
                string RefStr = sp.ReadExisting();
                if (RefStr == "0")
                {
                    lret = true;
                    break;
                }
                if (DateTime.Now.Subtract(StartTime).TotalSeconds > 5)
                {
                    lret = false;
                    break;
                }
            }
            return lret;
        }
        public string  Open(string PortName,string PortNum,string bandrate)
        {
     
            try
            {
                sp.Parity = System.IO.Ports.Parity.None;
                sp.BaudRate = int.Parse(bandrate);
                sp.DataBits = 8;
                sp.StopBits = System.IO.Ports.StopBits.One;
                sp.PortName = PortNum;
                sp.Open();
                sp.DiscardInBuffer();
                sp.DiscardOutBuffer();
                return "0";
             
            }
            catch
            { }
            return "-1";
        }
        public bool SetMotorSpeed(int addr, string motorNum, int speed)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return false;
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:Speed:M{0} {1}\r\n", new object[] { motorNum, speed });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    return WaitCmdCompelte();
                }
                catch
                { }
            }
            return true;
        }
        public bool SetMotorSpeedStart(int addr, string motorNum, int speed)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return false;
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:SStart:M{0} {1}\r\n", new object[] { motorNum, speed });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    return WaitCmdCompelte();
                }
                catch
                { }
            }
            return true;
        }
        public bool SetMotorSpeedStop(int addr, string motorNum, int speed)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return false;
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:SStop:M{0} {1}\r\n", new object[] { motorNum, speed });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    return WaitCmdCompelte();
                }
                catch
                { }
            }
            return true;
        }

        public bool SetMotorSpeedHome(int addr, string motorNum, int speed)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return false;
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:Shome:M{0} {1}\r\n", new object[] { motorNum, speed });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    System.Threading.Thread.Sleep(100);
                    string ReadSPString = sp.ReadExisting();

                    return WaitCmdCompelte();
                }
                catch
                { }
            }
            return true;
        }
        public bool SetMotorSpeedAdd(int addr, string motorNum, int speed)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return false;
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:SAdd:M{0} {1}\r\n", new object[] { motorNum, speed });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    return WaitCmdCompelte();
                }
                catch
                { }
            }
            return true;
        }
        public bool MotorHome(int addr, string motorNum)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return false;
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:Home:M{0}\r\n", new object[] { motorNum });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    return WaitCmdCompelte();
                }
                catch
                { }
            }
            return true;
        }
        public string ReadMotoHomeStatus(int addr, string motorNum)
        {
            System.Threading.Thread.Sleep(10);
            string Reslut = "0";
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return "0";
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:Home:M{0}?\r\n", new object[] { motorNum });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    System.Threading.Thread.Sleep(100);
                    string ReadStr = sp.ReadExisting();
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    try
                    {
                        if (ReadStr.Contains("H" + motorNum))
                        {
                            Reslut = ReadStr.Split(':')[1].Trim();
                        }
                    }
                    catch
                    { }
                }
                catch
                { }
            }
            return Reslut;
        }
        public bool SetMotorPostion(int addr, string motorNum, long steps)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return false;
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:POS:M{0} {1}\r\n", new object[] { motorNum, steps });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    return WaitCmdCompelte();
                }
                catch
                { }
            }
            return true;
        }
        public string ReadMotorPostion(int addr, string motorNum)
        {
            System.Threading.Thread.Sleep(10);
            string Reslut = "0";
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return "0";
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:POS:M{0}?\r\n", new object[] { motorNum });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    System.Threading.Thread.Sleep(100);
                    string ReadStr = sp.ReadExisting();
                    if (ReadStr.Contains("P" + motorNum))
                    {
                        Reslut = ReadStr.Split(':')[1].Trim();
                    }
                    Reslut = System.Text.RegularExpressions.Regex.Replace(Reslut, @"[^\d]*", "");
                }
                catch
                { }
            }
            return Reslut;
        }
        public string ReadMotoRunStatus(int addr, string motorNum)
        {
            System.Threading.Thread.Sleep(10);
            string Reslut = "0";
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return "0";
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:Run:POS:M{0}?\r\n", new object[] { motorNum });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    System.Threading.Thread.Sleep(100);
                    string ReadStr = sp.ReadExisting();
                    if (ReadStr.Contains("R" + motorNum))
                    {
                        Reslut = ReadStr.Split(':')[1].Trim();
                    }
                }
                catch
                { }
            }
            return Reslut;
        }
        public string MotorMoveTo(int addr, string motorNum, long steps)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return "1";
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:MoveTo:M{0} {1}\r\n", new object[] { motorNum, steps });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    return WaitCmdCompelte() == true ? "1" : "0";
                }
                catch
                { }
            }
            return "0";
        }
        public string MotorSave(int addr)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return "0";
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = "@199:Motor:Save\r\n";
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    return WaitCmdCompelte() == true ? "1" : "0";
                }
                catch
                { }
            }
            return "0";
        }
        public string MotorRun(int addr, string motorNum, long steps)
        {
            System.Threading.Thread.Sleep(10);
            lock (CYObj)
            {
                try
                {
                    if (sp.IsOpen == false)
                    {
                        sp.Open();
                        if (sp.IsOpen == false)
                        {
                            return "1";
                        }
                    }
                    sp.DiscardInBuffer();
                    sp.DiscardOutBuffer();
                    string cmd = string.Format("@199:Motor:Run:M{0} {1}\r\n", new object[] { motorNum, steps });
                    sp.Write(cmd.ToCharArray(), 0, cmd.Length);
                    System.Threading.Thread.Sleep(100);
                    DateTime StartTime = DateTime.Now;
                    while (true)
                    {
                        if (ReadMotoRunStatus(addr, motorNum) == "0")
                            break;
                        if (DateTime.Now.Subtract(StartTime).TotalMinutes > 1)
                        {
                            return "1";
                        }
                    }
                }
                catch
                { }
            }
            return "0";
        }

        public string MotorRun(int addr, string motorNum, long steps, bool IsWait)
        {
            return "";
        }
        //public string ReadAdc(int addr)
        //{
        //    lock (CYObj)
        //    {
        //        if (sp.IsOpen == false)
        //        {
        //            sp.Open();
        //            if (sp.IsOpen == false)
        //            {
        //                return "0";
        //            }
        //        }
        //        sp.DiscardInBuffer();
        //        sp.DiscardOutBuffer();
        //        string cmd = "@199:ADC?\r\n";
        //        sp.Write(cmd.ToCharArray(), 0, cmd.Length);
        //        try
        //        {
        //            return sp.ReadExisting();
        //            //return Convert.ToDouble(ReadStr.Trim());
        //        }
        //        catch
        //        { }
        //    }

        //    return "0";
        //}
        public void Dispose()
        {
            try
            {
                sp.Close();
            }
            catch
            { }
        }

        public Hashtable CardAxisStatus(int addr, string motorNum)
        {
            throw new NotImplementedException();
        }

        public bool MotorHomeByNLimit(int addr, string motorNum)
        {
            throw new NotImplementedException();
        }

        public string MotorMoveTo(int addr, string motorNum, long steps, bool IsWait)
        {
            throw new NotImplementedException();
        }

        public double ReadMotorPostion(int addr, string motorNum, int step)
        {
            return 0;
        }
    }
}
