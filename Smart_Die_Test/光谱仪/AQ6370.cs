using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NationalInstruments.VisaNS;
namespace Smart_Die_Test
{
    public class AQ6370 : IOSA
    {
        private MessageBasedSession drive;
        public double GetCenterWaveLength()
        {
            throw new NotImplementedException();
        }

        public AQ6370(string Address)
        {
            try
            {
                drive = new MessageBasedSession(Address);
                drive.Timeout = 10000;
                drive.DefaultBufferSize = 100000;


                string msg = drive.Query("*IDN?");


                if (!msg.Contains("6370") && !msg.Contains("6360"))
                {
                    throw new Exception("连接设备异常反馈值：" + msg);
                }
                drive.Write("*RST");
                drive.Write("*CLS");
                _IsExist = true;
            }
            catch
            { _IsExist = false; }
        }

        public string GetRawData()
        {
            return drive.Query(":TRACE:Y? TRA").Replace(",", "\r\n");
        }

        public string GetRawTitle()
        {
            string title = GetStartWaveLength() + "," + GetStopWaveLength() + "," + QuerySamplingPoints() + "\r\n";
            return title;
        }

        public double GetResolution()
        {
            throw new NotImplementedException();
        }

        public double GetStartWaveLength()
        {
            return Convert.ToDouble(drive.Query(":SENSe:WAVelength:STARt?")) * 1e9;
        }

        public double GetStopWaveLength()
        {
            return Convert.ToDouble(drive.Query(":SENSe:WAVelength:STOP?")) * 1e9;
        }

        public string GetSweepResult()
        {
            drive.Write(":CALCulate");
            return drive.Query(":CALCulate:DATA?");
        }

        public bool QueryCmdComplete()
        {
            return drive.Query("*OPC?").Contains("1");
        }

        public void ResetDevice()
        {
            drive.Write("*RST");
            drive.Write("*CLS");
        }

        public void SetCenterWavelenth(double data)
        {
            drive.Write("SENS:WAV:CENT " + data + "NM");
        }

        public void SetReapetSweep()
        {
            drive.Write(":INITIATE:SMODE REPEAT");
        }

        public void SetRefLvf(double data)
        {
            drive.Write("DISP:WIND:TRAC:Y1:SCAL:RLEV " + data);
        }

        public void SetResolution(double data)
        {
            drive.Write(":SENSE:BANDWIDTH:RESOLUTION " + data + "NM");
        }

        public void SetSamplingPoints(string Sampling)
        {
            drive.Write(":SENSE:SWE:POIN " + Sampling);
        }
        public double QuerySamplingPoints()
        {
            return Convert.ToDouble(drive.Query(":SENSE:SWE:POIN?"));
        }
        public void SetSmooth(string smooth)
        {
            throw new NotImplementedException();
        }

        public void SetSpan(double data)
        {
            drive.Write(":SENSE:WAV:SPAN " + data + "NM");
        }

        public void SetStartWaveLength(double data)
        {
            drive.Write(":SENSe:WAVelength:STARt " + data + "NM");
        }

        public void SetStopWavelength(double data)
        {
            drive.Write(":SENSe:WAVelength:STOP " + data + "NM");
        }

        public void SetSweepMode(string mode)
        {
            if (mode.Contains("SMSR"))
            {
                drive.Write(":CALCulate: PARAMETER:CATegory:SMSR:MODE +" + mode.Split(',')[0] + "\n");
                drive.Write(":SENSE:SENSE +" + mode.Split(',')[1] + "\n");
            }
            else
            {
                drive.Write(":CALCulate:CATegory " + mode + "\n");
                drive.Write(":SENSE:SENSE 2" + "\n");
            }
        }

        public void SingleSweep()
        {
            drive.Write(":INITIATE:SMODE SINGle");
            drive.Write(":INITIATE");
        }

        public void SetSweepMode2(string mode, double cw)
        {
            drive.Write(":CALCulate:CATegory " + mode);

            drive.Write(":CALCULATE: PARAMETER:DFBLD SWID,TH," + cw.ToString());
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
            throw new NotImplementedException();
        }

        public double ReadSPwidth(string db)
        {
            SetCommand(":CALCULATE:PARAMETER:SWTHRESH:TH " + db + "DB" + "\n");
            SetCommand(":CALCULATE:PARAMETER:SWTHRESH:K " + 1 + "\n");
            SetCommand(":CALCULATE:PARAMETER:SWTHRESH:MFIT " + 0 + "\n");
            SetCommand(":CALCULATE:CATegory SWTHresh" + "\n");
            SetCommand(":CALCULATE" + "\n");
            SetCommand(":CALCulate:DATA?" + "\n");
            string Reslut = GetSweepResult();
            return Convert.ToDouble(Reslut.Split(',')[1]) * 10e8;
        }

        private bool _IsExist = false;
        public bool IsOSAExist
        {
            get { return _IsExist; }
        }
    }
}
