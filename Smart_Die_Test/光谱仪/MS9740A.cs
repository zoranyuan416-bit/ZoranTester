using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NationalInstruments.VisaNS;
namespace Smart_Die_Test
{
    public class MS9740A : IOSA
    {

        private MessageBasedSession drive;

        private bool _IsExist = false;
        public void SetStartWaveLength(double data)
        {
            if (data > 1750 || data < 600)
            {
                throw new Exception("Set Start Wavelength out of range");

            }
            drive.Write("STA " + data.ToString("0.00"));
        }

        public double GetStartWaveLength()
        {
            string d = drive.Query("STA?");

            double wl;

            if (double.TryParse(d, out wl))
            {
                return wl;
            }
            else
            {
                throw new Exception("Get Start Wavelength Error");
            }
        }
        public double GetStopWaveLength()
        {
            string d = drive.Query("STO?");

            double wl;

            if (double.TryParse(d, out wl))
            {
                return wl;
            }
            else
            {
                throw new Exception("Get Stop Wavelength Error");
            }
        }

        public double GetCenterWaveLength()
        {
            string d = drive.Query("CNT?");

            double wl;

            if (double.TryParse(d, out wl))
            {
                return wl;
            }
            else
            {
                throw new Exception("Get Center Wavelength Error");
            }
        }
        public double GetResolution()
        {
            string d = drive.Query("RES?");

            double wl;

            if (double.TryParse(d, out wl))
            {
                return wl;
            }
            else
            {
                throw new Exception("Get Resolution Error");
            }
        }
        public void SetRefLvf(double data)
        {

            drive.Write("RLV " + data.ToString("0.00"));
        }
        public void SetResolution(double data)
        {

            drive.Write("RES " + data.ToString("0.00"));
        }
        public void SetCenterWavelenth(double data)
        {
            if (data > 1750 || data < 600)
            {
                throw new Exception("Set Center Wavelength out of range");

            }
            drive.Write("CNT " + data.ToString("0.00"));
        }
        public void SetStopWavelength(double data)
        {
            if (data > 1750 || data < 600)
            {
                throw new Exception("Set Stop Wavelength out of range");

            }
            drive.Write("STO " + data.ToString("0.00"));
        }

        public void SetSpan(double data)
        {
            if (data > 1200 || data < 0.2)
            {
                throw new Exception("Set Span out of range");

            }
            drive.Write("SPN " + data.ToString("0.00"));
        }


        public void SetSweepMode(string mode)
        {
            drive.Write(mode);
        }
        public void SetSamplingPoints(string Sampling)
        {
            drive.Write("MPT " + Sampling);
        }

        public void SetReapetSweep()
        {
            drive.Write("SRT");

        }


        public string GetSweepResult()
        {
            return drive.Query("APR?");
        }


        public string GetRawTitle()
        {
            string title = drive.Query("DCA?");
            return title;
        }
        public string GetRawData()
        {
            string title = drive.Query("DMA?");


            return title;
        }
        public void SingleSweep()
        {
            drive.Write("SSI");

        }
        public void SetSmooth(string smooth)
        {
            drive.Write("SMT " + smooth);
        }
        public bool QueryCmdComplete()
        {
            return drive.Query("*OPC?").Contains("1");
        }
        public MS9740A(string Address)
        {
            try
            {
                drive = new MessageBasedSession(Address);
                drive.Timeout = 10000;
                drive.DefaultBufferSize = 100000;
                string msg = drive.Query("*IDN?");

                //if (!msg.Contains("MS9740"))
                //{
                //   // throw new Exception("连接设备异常反馈值：" + msg);
                //}
                drive.Write("*RST");
                drive.Write("*CLS");
                _IsExist = true;
            }
            catch
            {
                _IsExist = false;
            }
        }

        public void ResetDevice()
        {
            drive.Write("*RST");
            drive.Write("*CLS");

            if (!QueryCmdComplete())
            {
                throw new Exception("Reset MS9740 Failed");
            }
        }

        public void SetSweepMode2(string mode, double cw)
        {
            throw new NotImplementedException();
        }

        public void SetCommand(string cmd)
        {
            drive.Write(cmd);
        }
        public string GetResult(string cmd)
        {
            return drive.Query(cmd);
        }

        public string GetSweepResultWithNDW()
        {
            return drive.Query("APR? DFBNDW");
        }

        public double ReadSPwidth(string db)
        {
            drive.Write(Encoding.UTF8.GetBytes("AP DFB,NDW," + db + "\n"));
            drive.Write(Encoding.UTF8.GetBytes("SSI" + "\n"));
            QueryCmdComplete();
            drive.Write(Encoding.UTF8.GetBytes("APR? DFBNDW" + "\n"));
            string recvStr = drive.ReadString();
            string[] Paras = recvStr.Split('\r')[0].Split(',');

            return Convert.ToDouble(Paras[11]);
        }

        public bool IsOSAExist
        {
            get { return _IsExist; }
        }
    }
}
