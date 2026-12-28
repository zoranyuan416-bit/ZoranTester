using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class TCM1031
    {
        object _object = new object();
        SerialPort SP_TCM;
        //  private bool 
        public TCM1031(string _COM, int _Baud = 57600)
        {
            if (_COM != null)
                SP_TCM = new SerialPort(_COM, _Baud);
        }
        #region OPEN/Close
        public bool SP_Open()
        {
            lock (_object)
            {
                try
                {
                    SP_TCM.Close();
                    if (!SP_TCM.IsOpen) SP_TCM.Open();
                    Thread.Sleep(100);

                    return true;
                }
                catch (Exception e)
                {
                    return false;
                }
            }


        }
        public bool SP_Close()
        {
            lock (_object)
            {
                try
                {
                    if (SP_TCM.IsOpen) SP_TCM.Close();
                    Thread.Sleep(100);

                    return true;
                }
                catch
                {
                    return false;
                }
            }


        }
        #endregion


        public double TargetValue = -1;
        public double OffsetValue = -1;


        #region SET&Save
        public bool TargetTemp_Adjust(double Target_Temp)
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCADJUSTTEMP=" + Target_Temp.ToString() + "\r");
                    Thread.Sleep(100);

                    SP_TCM.Write("TC1:TCADJUSTTEMP!" + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }

        }
        public bool TargetTemp_MINTEMPSET(double Target_Temp)
        {
            lock (_object)
            {
                try
                {

                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCMINSETTEMP=" + Target_Temp.ToString() + "\r");
                    Thread.Sleep(100);


                    SP_TCM.Write("TC1:TCMINSETTEMP!" + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TargetTemp_MAXTEMPSET(double Target_Temp)
        {
            lock (_object)
            {
                try
                {

                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCMAXSETTEMP=" + Target_Temp.ToString() + "\r");
                    Thread.Sleep(100);


                    SP_TCM.Write("TC1:TCMAXSETTEMP!" + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TargetTemp_SET(double Target_Temp)
        {
            lock (_object)
            {
                try
                {

                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCSETTEMP=" + Target_Temp.ToString() + "\r");
                    Thread.Sleep(100);


                    SP_TCM.Write("TC1:TCSETTEMP!" + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TCMAXV_SET(double _TCMAXV)
        {
            lock (_object)
            {
                try
                {

                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCMAXV=" + _TCMAXV.ToString() + "\r");
                    Thread.Sleep(100);

                    SP_TCM.Write("TC1:TCMAXV!" + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool Temp_Speed_SET(double _Speed)//度/s
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer(); SP_TCM.DiscardInBuffer();

                    SP_TCM.Write("TC1:TCRAMPSPEED=" + _Speed.ToString() + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TCM_OutputStatus_SET(int value)//
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCSW=" + value.ToString() + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TCM_OUTPUT_MaxVoltage_SET(double value)//
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCMAXV=" + value.ToString() + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");

                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TCM_OVPV_SET(double value)//
        {
            lock (_object)
            {
                try
                {

                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCADJUSTOVPV=" + value.ToString() + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TCM_OCPC_SET(double value)//
        {
            lock (_object)
            {
                try
                {

                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCADJUSTOCPC=" + value.ToString() + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TCM_OTPHT_SET(double value)//
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCOTPHT=" + value.ToString() + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");

                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool TCM_PIDInterVal_SET(double InterValTime)//0:P/1:PI/2:PID
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCCTRLINTERVAL=" + InterValTime + "\r");
                    Thread.Sleep(100);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool TCM_PID_SET(double _p = 0.5, double _i = 40, double _d = 0.1)//0:P/1:PI/2:PID
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCPIDTYPE=2" + "\r");
                    Thread.Sleep(100);
                    SP_TCM.Write("TC1:TCPIDTYPE!" + "\r");
                    Thread.Sleep(100);
                    SP_TCM.Write("TC1:TCP=" + _p.ToString() + "\r");
                    Thread.Sleep(100);
                    SP_TCM.Write("TC1:TCP!" + "\r");
                    Thread.Sleep(100);
                    SP_TCM.Write("TC1:TCTI=" + _i.ToString() + "\r");
                    Thread.Sleep(100);
                    SP_TCM.Write("TC1:TCTI!" + "\r");
                    Thread.Sleep(100);
                    SP_TCM.Write("TC1:TCTD=" + _d.ToString() + "\r");
                    Thread.Sleep(100);
                    SP_TCM.Write("TC1:TCTD!" + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TCM_TempAdjustStep_SET(double value = 0.01)//
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();
                    SP_TCM.Write("TC1:TCSTEPTEMP=" + value.ToString() + "\r");
                    Thread.Sleep(100);
                    SP_TCM.Write("TC1:TCSTEPTEMP!" + "\r");
                    Thread.Sleep(100);
                    //string temp = SP_TCM.ReadTo("\r");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public bool TCM_OutPutMode_SET(int value = 2)//0:Cooler/1:Heater/2:Bidirectional
        {
            lock (_object)
            {
                try
                {

                    if (!SP_TCM.IsOpen) SP_Open(); SP_TCM.DiscardInBuffer(); SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCMODE=" + value.ToString() + "\r");
                    Thread.Sleep(100);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        #endregion

        #region Query
        public double Temp_Adjust_Query()
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen)
                        SP_Open();


                    SP_TCM.DiscardInBuffer();
                    SP_TCM.DiscardOutBuffer();
                    SP_TCM.Write("TC1:TCADJUSTTEMP?" + "\r");
                    Thread.Sleep(100);

                    string Temp = "";

                    for (int i = 0; i < 10; i++)
                    {
                        Temp = SP_TCM.ReadExisting();
                        if (Temp.Contains("TC1:TCADJUSTTEMP"))
                        {
                            break;
                        }
                        System.Threading.Thread.Sleep(100);
                    }
                    //byte[] buffer = new byte[1024];
                    //int length = SP_TCM.Read(buffer, 0, SP_TCM.BytesToRead);
                    //while(length<SP_TCM.BytesToRead)
                    //{
                    //    length += SP_TCM.Read(buffer, length, SP_TCM.BytesToRead);

                    //}
                    //string Temp = ASCIIEncoding.UTF8.GetString(buffer);
                    Temp = Temp.Split('=')[1].Split('\r')[0];
                    double _Temp = double.Parse(Temp);
                    return _Temp;
                }
                catch
                {
                    return 1111;
                }
            }

        }
        public double Temp_Setting_Query()
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen)
                        SP_Open();

                    SP_TCM.DiscardInBuffer();
                    SP_TCM.DiscardOutBuffer();

                    SP_TCM.Write("TC1:TCSETTEMP?" + "\r");
                    Thread.Sleep(100);
                    string Temp = "";

                    for (int i = 0; i < 10; i++)
                    {
                        Temp = SP_TCM.ReadExisting();
                        if (Temp.Contains("TC1:TCSETTEMP"))
                        {
                            break;
                        }
                        System.Threading.Thread.Sleep(100);
                    }
                    double _Temp = double.Parse(Temp);
                    return _Temp;
                }
                catch
                {
                    return 1111;
                }
            }

        }
        public double Temp_Actual_Query()
        {
            lock (_object)
            {
                for (int i = 0; i < 3; i++)
                {
                    try
                    {
                        if (!SP_TCM.IsOpen)
                            SP_Open();
                        SP_TCM.DiscardInBuffer();
                        SP_TCM.DiscardOutBuffer();
                        SP_TCM.Write("TC1:TCACTUALTEMP?" + "\r");
                        Thread.Sleep(200);
                        string Temp = "";
                        System.Windows.Forms.Application.DoEvents();
                        Temp = SP_TCM.ReadExisting();
                        if (Temp.Contains("TC1:TCACTUALTEMP="))
                        {
                            if (Temp.Split('\r')[0].Split('=').Length == 2)
                            {
                                string temp = Temp.Split('\r')[0].Split('=')[1];
                                double _Temp = double.Parse(temp);
                                return _Temp;
                            }
                        }
                    }
                    catch
                    {
                    }
                }

                return 111;
            }

        }
        public int TCM_SW_Query()
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen)
                        SP_Open();
                    SP_TCM.DiscardInBuffer();
                    SP_TCM.DiscardOutBuffer();


                    SP_TCM.Write("TC1:TCOE?" + "\r");

                    Thread.Sleep(100);
                    string Temp = "";

                    for (int i = 0; i < 10; i++)
                    {
                        Temp = SP_TCM.ReadExisting();
                        //if (Temp.Contains("TC1:TCACTUALTEMP"))
                        //{
                        //    break;
                        //}
                        if (Temp.Contains("TC1:TCOE"))
                        {
                            break;
                        }
                        System.Threading.Thread.Sleep(100);
                    }
                    int _Temp = int.Parse(Temp.Trim().Substring(Temp.Trim().Length - 1, 1));
                    return _Temp;
                }
                catch
                {
                    return 1111;
                }
            }

        }
        public int TCM_Err_Query()
        {
            lock (_object)
            {
                try
                {
                    if (!SP_TCM.IsOpen)
                        SP_Open();
                    SP_TCM.DiscardInBuffer();
                    SP_TCM.DiscardOutBuffer();


                    SP_TCM.Write("TC1:TCERRORSTATUS? " + "\r");
                    Thread.Sleep(100);
                    string Temp = "";

                    for (int i = 0; i < 10; i++)
                    {
                        Temp = SP_TCM.ReadExisting();
                        //if (Temp.Contains("TC1:TCACTUALTEMP"))
                        //{
                        //    break;
                        //}
                        if (Temp.Contains("TC1:TCERRORSTATUS"))
                        {
                            break;
                        }
                        System.Threading.Thread.Sleep(100);
                    }
                    int _Temp = int.Parse(Temp.Trim().Split('=')[1]);

                    //外部,过压,过流,过温,温度传感器开路,

                    return _Temp;
                }
                catch
                {
                    return 1111;
                }
            }

        }
        #endregion

        #region Save


        #endregion

    }
}
