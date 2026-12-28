using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NationalInstruments.VisaNS;
namespace Smart_Die_Test
{
    public class AQ6370_Socket : IOSA
    {
        private MessageBasedSession drive;
        public double GetCenterWaveLength()
        {
            throw new NotImplementedException();
        }
        private bool _IsExist = false;
        public AQ6370_Socket(string Address)
        {
            try
            {
                drive = new MessageBasedSession(Address);
                drive.Timeout = 120000;
                drive.DefaultBufferSize = 100000;
                drive.TerminationCharacterEnabled = true;


                string msg = drive.Query("*IDN?\n");


                //if (!msg.Contains("6370"))
                //{
                //    throw new Exception("连接设备异常反馈值：" + msg);
                //}
                drive.Write("*RST\n");
                drive.Write("*CLS\n");
                _IsExist = true;
            }
            catch
            { _IsExist = false; }
        }

        public string GetRawData()
        {
            return drive.Query(":TRACE:Y? TRA\n").Replace(",", "\r\n");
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
            return Convert.ToDouble(drive.Query(":SENSe:WAVelength:STARt?" + "\n")) * 1e9;
        }

        public double GetStopWaveLength()
        {
            return Convert.ToDouble(drive.Query(":SENSe:WAVelength:STOP?" + "\n")) * 1e9;
        }

        public string GetSweepResult()
        {
            drive.Write(":CALCulate\n");
            return drive.Query(":CALCulate:DATA?\n");
        }

        public bool QueryCmdComplete()
        {
            return drive.Query("*OPC?\n").Contains("1");
        }

        public void ResetDevice()
        {
            drive.Write("*RST\n");
            drive.Write("*CLS\n");
        }

        public void SetCenterWavelenth(double data)
        {
            drive.Write("SENS:WAV:CENT " + data + "NM\n");
        }

        public void SetReapetSweep()
        {
            drive.Write(":INITIATE:SMODE REPEAT\n");
        }

        public void SetRefLvf(double data)
        {
            drive.Write("DISP:WIND:TRAC:Y1:SCAL:RLEV " + data + "\n");
        }

        public void SetResolution(double data)
        {
            drive.Write(":SENSE:BANDWIDTH:RESOLUTION " + data + "NM" + "\n");
        }

        public void SetSamplingPoints(string Sampling)
        {
            drive.Write(":SENSE:SWE:POIN " + Sampling + "\n");
        }
        public double QuerySamplingPoints()
        {
            return Convert.ToDouble(drive.Query(":SENSE:SWE:POIN?" + "\n"));
        }
        public void SetSmooth(string smooth)
        {
            throw new NotImplementedException();
        }

        public void SetSpan(double data)
        {
            drive.Write(":SENSE:WAV:SPAN " + data + "NM" + "\n");
        }

        public void SetStartWaveLength(double data)
        {
            drive.Write(":SENSe:WAVelength:STARt " + data + "NM" + "\n");
        }

        public void SetStopWavelength(double data)
        {
            drive.Write(":SENSe:WAVelength:STOP " + data + "NM" + "\n");
        }

        public void SetSweepMode(string mode)
        {
            if (mode.Contains("SMSR"))
            {
                drive.Write(":CALCulate: PARAMETER:SMSR:MODE "+mode.Split(',')[0]+ "\n");
                drive.Write(":SENSE:SENSE " + mode.Split(',')[1] + "\n");
            }
            else
            {
                drive.Write(":CALCulate:CATegory " + mode + "\n");
                drive.Write(":SENSE:SENSE 2" + "\n");
            }
            //drive.Write(":CALCulate:CATegory " + mode + "\n");
            //drive.Write(":SENSE:SENSE 2" + "\n");
        }

        public void SingleSweep()
        {
            drive.Write(":INITIATE:SMODE SINGle" + "\n");
            drive.Write(":INITIATE" + "\n");
         //   drive.Write("*RST" + "\n");
        }

        public void SetSweepMode2(string mode, double cw)
        {
            drive.Write(":CALCulate:CATegory " + mode + "\n");

            drive.Write(":CALCULATE: PARAMETER:DFBLD SWID,TH," + cw.ToString() + "\n");
        }

        public void SetCommand(string cmd)
        {
            drive.Write(cmd + "\n");
        }
        public string GetResult(string cmd)
        {
            return drive.Query(cmd + "\n");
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

        public bool IsOSAExist
        {
            get { return _IsExist; }
        }
    }
}
