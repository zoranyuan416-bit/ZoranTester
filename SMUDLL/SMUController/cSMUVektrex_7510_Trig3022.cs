using IStelightSMU;
using NationalInstruments.VisaNS;
using NLog.Targets.Wrappers;
using StdSMUApi;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vektrex.SpikeSafe.CSharp.Lib;
using static System.Collections.Specialized.BitVector32;

namespace SMUController
{
    public class cSMUVektrex_7510_Trig3022 : ISMU
    {
        public bool IsInitial { get; set; }
        public bool IsDryRun { get; set; }
        public string DemoFile { get; set; }
        public SMUConfigCollection SMUConfig { get; set; } = new SMUConfigCollection();
        SMUConfigCollection SMU3022FConfig = new SMUConfigCollection();
        SMUConfigCollection SMUVektrexConfig = new SMUConfigCollection();

        public string SmuConfigPath { get; set; } = @"C:\LIV\Config";

        public event OnMessageHandle OnMessage;
        Dictionary<string, MessageBasedSession> DicSMU = new Dictionary<string, MessageBasedSession>();
        Dictionary<string, StdSMUApi.SMUApi> DicSMU3022F = new Dictionary<string, StdSMUApi.SMUApi>();
        Dictionary<string, TcpSocket> DicSMUVektrex = new Dictionary<string, TcpSocket>();


        public double ChangeVolteageMeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit, double VoltRange = 10, double CurrentRange = 0.1, int WaitTime = 0, double Nplc = 1)
        {
            throw new NotImplementedException();
        }

        public void CheckMonitorError(string resourceName, string ChannelName, ref string Message)
        {
            throw new NotImplementedException();
        }

        public void CloseSMU()
        {
            for (int i = 0; i < DicSMUVektrex.Keys.Count; i++)
            {

            }

            for (int i = 0; i < DicSMU.Keys.ToArray().Count(); i++)
            {
                DicSMU[DicSMU.Keys.ToArray()[i]].Clear();
                DicSMU[DicSMU.Keys.ToArray()[i]].Dispose();
            }
        }

        public string DownLoadScript(double startV, double stepV, double rev_Bias_Max, double limitI, double rangeV, double vr_dc_lim, int delay)
        {
            throw new NotImplementedException();
        }

        public void EAIRSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData)
        {
            throw new NotImplementedException();
        }

        public void EAPulseSweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void EASweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void EASweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt, bool SOAEnable = false, double SOACur_mA = 0)
        {
            throw new NotImplementedException();
        }

        public void EASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void EASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt, bool SOAEnable = false, double SOACur_mA = 0)
        {
            throw new NotImplementedException();
        }

        public void EASweepWithMpd(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double PdReserveVolt)
        {
            throw new NotImplementedException();
        }
        public void EASweepWithMpd(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double PdReserveVolt, double LDCur)
        {
            throw new NotImplementedException();
        }
        public void LIVSweepWithCurLimit(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void LIVSweepWithCurLimit_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true)
        {
            throw new NotImplementedException();
        }

        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true)
        {
            throw new NotImplementedException();
        }

        public void LIVSweepWithSOAByVolt(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, ref List<double> SOACurData, double EAVolt, double SOAVolt, double PdVolt, double MpdVolt, bool IsEAEnable = false)
        {
            throw new NotImplementedException();
        }

        public double MeasureCurrentWithOutConfig(string resourceName, string ChannelName, double VoltLev, double CurrentLimit, double VoltRange = 10, double CurrentRange = 0.1, int WaitTime = 0, double Nplc = 1)
        {
            throw new NotImplementedException();
        }

        public void MultichannelCurSweep(SweepCurrentStruct StructConfig, ref List<double> LDCurrentData, ref List<double> LDVoltData, ref List<double> EACurrentData, ref List<double> EAVoltData, bool IsEANeed)
        {
            throw new NotImplementedException();
        }

        public void MutilChannelVoltSweep(SweepCurrentStruct StructConfig, ref List<double> LDCurrentData, ref List<double> LDVoltData, ref List<double> EACurrentData, ref List<double> EAVoltData, string NoSweepDev)
        {
            throw new NotImplementedException();
        }

        #region 0.连接释放
        public void InitialSMU()
        {
            string dmm7510Path = SmuConfigPath + "\\SMUConfig_Vektrex7510.xml";
            string smu3022Path = SmuConfigPath + "\\SMU3022FConfig.xml";
            string smuVektrex = SmuConfigPath + "\\SMUConfigVektrex.xml";

            if (IsInitial == true) return;
            IsInitial = true;
            DicSMU.Clear();
            SMUConfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(dmm7510Path, SMUConfig.GetType());
            for (int i = 0; i < SMUConfig.SMU.Count; i++)
            {
                if (DicSMU.ContainsKey(SMUConfig.SMU[i].IpString) == false)
                {
                    try
                    {
                        var resourceName = SMUConfig.SMU[i].IpString;
                        var drive = new MessageBasedSession(resourceName);
                        drive.Timeout = 10000;
                        drive.DefaultBufferSize = 10000000;
                        drive.Write("*LANG SCPI");//使用SCPI指令
                        drive.Write("ABOR");
                        drive.Write("*RST");
                        drive.Write("*CLS");
                        //设置数字IO-1为触发输入，上升沿模式
                        drive.Write(":DIG:LINE1:MODE TRIG,IN");
                        drive.Write(":TRIG:DIG1:IN:EDGE RIS");
                        //drive.Write("VOLT:AZER OFF");
                        drive.Write("CURR:AZER OFF");
                        drive.Write("CURR:DEL:AUTO OFF");

                        string smuInfo = drive.Query("*IDN?");

                        System.Threading.Thread.Sleep(2000);
                        DicSMU.Add(SMUConfig.SMU[i].IpString, drive);
                    }
                    catch (Exception exp)
                    {
                        IsInitial = false;
                        string msg = $"SMU connection failed, please check.Error msg:[{exp.Message}]";
                        MessageBox.Show(msg);
                    }
                }
            }

            DicSMUVektrex.Clear();
            int smuVekTrexPort = 8282;
            SMUVektrexConfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(smuVektrex, SMUVektrexConfig.GetType());
            for (int i = 0; i < SMUVektrexConfig.SMU.Count; i++)
            {
                string smuVekTrexIP = SMUVektrexConfig.SMU[i].IpString;
                if (!DicSMUVektrex.ContainsKey(smuVekTrexIP))
                {
                    try
                    {
                        TcpSocket tcpSocket = new TcpSocket();
                        tcpSocket.Connect(smuVekTrexIP, smuVekTrexPort);
                        tcpSocket.SendScpiCommand("*RST");
                        tcpSocket.SendScpiCommand("*IDN?");
                        string text = tcpSocket.ReadData(true);
                        tcpSocket.SendScpiCommand("SOUR0:VOLT?");
                        text = tcpSocket.ReadData(true);
                        tcpSocket.SendScpiCommand("SOUR0:CURR?");
                        text = tcpSocket.ReadData(true);

                        tcpSocket.SendScpiCommand("OUTP0:TRIG:SLOP POS");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:VOLT 10");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:CURR 0.1");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:VOLT:PROT:RAMP:DV 1");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:FUNC:SHAP DC");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:CURR:PROT 50");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:VOLT:PROT:MODE SHUTDOWN");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:PULS:CCOM 4");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:PULS:RCOM 4");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:CURR:RANG:AUTO 1");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:CURR 0.1");
                        ReadAllEvents.LogAllEvents(tcpSocket);

                        tcpSocket.SendScpiCommand("SOUR1:VOLT:PROT:RAMP:DT 0.05");
                        ReadAllEvents.LogAllEvents(tcpSocket);



                        tcpSocket.SendScpiCommand("OUTP1:RAMP FAST");
                        ReadAllEvents.LogAllEvents(tcpSocket);




                        tcpSocket.SendScpiCommand("VOLT:ABOR");
                        ReadAllEvents.LogAllEvents(tcpSocket);
                        DicSMUVektrex.Add(smuVekTrexIP, tcpSocket);
                        System.Threading.Thread.Sleep(2000);


                    }
                    catch (Exception exp)
                    {
                        IsInitial = false;
                        string msg = $"SMU connection failed, please check.Error msg:[{exp.Message}]";
                        MessageBox.Show(msg);
                    }
                }
            }

            DicSMU3022F.Clear();
            SMU3022FConfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(smu3022Path, SMU3022FConfig.GetType());
            for (int i = 0; i < SMU3022FConfig.SMU.Count; i++)
            {
                if (DicSMU3022F.ContainsKey(SMU3022FConfig.SMU[i].IpString) == false)
                {
                    try
                    {
                        SMUApi tmp = new SMUApi(SMU3022FConfig.SMU[i].IpString);
                        string IDN1 = tmp.Identification();
                        tmp.ConfigOutputRelay(1, RelayPattern.OOPen);
                        tmp.ConfigOutputRelay(2, RelayPattern.OOPen);
                        DicSMU3022F.Add(SMU3022FConfig.SMU[i].IpString, tmp);
                    }
                    catch (Exception exp)
                    {
                        IsInitial = false;
                        string msg = $"SMU connection failed, please check.Error msg:[{exp.Message}]";
                        MessageBox.Show(msg);
                    }
                }
            }

            IsInitial = true;
        }
        public void ResetSMU(string resourceName)
        {

        }
        #endregion

        #region 1.单点加电
        double GetVoltFormMsg(string tableMsg)
        {
            Match match = Regex.Match(tableMsg, @"\(CH1\s+([+-]?\d*\.\d+)\s+([+-]?\d*\.\d+)", RegexOptions.IgnoreCase);
            double volt = 0;
            if (match.Success)
            {
                volt = double.Parse(match.Groups[1].Value);
                double ch1_2 = double.Parse(match.Groups[2].Value);
            }
            return volt;
        }
        double GetCurrentFormMsg(string tableMsg)
        {
            Match match = Regex.Match(tableMsg, @"\(CH1\s+([+-]?\d*\.\d+)\s+([+-]?\d*\.\d+)", RegexOptions.IgnoreCase);
            double current = 0;
            if (match.Success)
            {
                double ch1_1 = double.Parse(match.Groups[1].Value);
                current = double.Parse(match.Groups[2].Value);
            }
            return current;
        }
        public double MeasureVolt(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double CurrentRange = 1000, double VoltRange = 10, int WaitTime = 0, double Nplc = 1)
        {
            var smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
            if (smu != null)
            {
                if (DicSMUVektrex.ContainsKey(smu.IpString))
                {
                    switch (resourceName)
                    {
                        case "Dev1":
                        case "Dev4":
                            {
                                try
                                {
                                    #region 0.加电
                                    DicSMUVektrex[smu.IpString].SendScpiCommand("*RST");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:FUNC:SHAP DC");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT {10}");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:CURR {CurrentLev / 1000}");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:RAMP:DV 1");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:RAMP:DT 0.05");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:MODE SHUTDOWN");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:CURR:RANG:AUTO 1");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1:RAMP FAST");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1 1");
                                    ReadAllEvents.ReadUntilEvent(DicSMUVektrex[smu.IpString], (int)SpikeSafeEvents.CHANNEL_READY);
                                    #endregion

                                    #region 1.测量
                                    System.Threading.Thread.Sleep(200);
                                    DicSMUVektrex[smu.IpString].SendScpiCommand("MEM:TABL:READ");
                                    string data = DicSMUVektrex[smu.IpString].ReadData();
                                    return GetVoltFormMsg(data);
                                    #endregion
                                }
                                catch (Exception EX)
                                {

                                }
                                break;
                            }
                    }
                }
            }
            return 0;
        }
        public double MeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit, double VoltRange = 10, double CurrentRange = 100, int WaitTime = 0, double Nplc = 1)
        {
            double cur = 0;
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    //sbStrs = new StringBuilder();
                                    //sbStrs.Append(string.Format("node[{0}].{1}.source.func = node[{0}].{1}.OUTPUT_DCVOLTS \n", new object[] { node, channel }));
                                    //sbStrs.Append(string.Format("node[{0}].{1}.source.rangev= {2} \n", new object[] { node, channel, VoltRange }));
                                    //sbStrs.Append(string.Format("node[{0}].{1}.source.rangei= {2} \n", new object[] { node, channel, CurrentRange / 1000 }));
                                    //sbStrs.Append(string.Format("node[{0}].{1}.source.limiti= {2} \n", new object[] { node, channel, CurrentLimit / 1000 }));
                                    //sbStrs.Append(string.Format("node[{0}].{1}.measure.rangev= {2} \n", new object[] { node, channel, VoltRange }));
                                    //sbStrs.Append(string.Format("node[{0}].{1}.measure.rangei= {2} \n", new object[] { node, channel, CurrentRange / 1000 }));
                                    //sbStrs.Append(string.Format("node[{0}].{1}.measure.delay = {2} \n", new object[] { node, channel, 0 }));
                                    //sbStrs.Append(string.Format("node[{0}].{1}.measure.nplc = {2} \n", new object[] { node, channel, Nplc }));
                                    //sbStrs.Append(string.Format("node[{0}].{1}.source.levelv = {2} \n", new object[] { node, channel, VoltLev }));
                                    //sbStrs.Append(string.Format("node[{0}].{1}.source.output = 1 \n", new object[] { node, channel }));
                                    //DicSMU[session].Write(sbStrs.ToString());
                                    //System.Threading.Thread.Sleep(WaitTime);
                                    //sbStrs = new StringBuilder();
                                    //sbStrs.Append(string.Format("reading = node[{0}].{1}.measure.i() \n", new object[] { node, channel }));
                                    //sbStrs.Append("print(reading) \n");
                                    //string vReading1 = DicSMU[session].Query(sbStrs.ToString());
                                    //double.TryParse(vReading1, out cur);
                                    break;
                                }
                            case "Dev2":
                            case "Dev3":
                            case "Dev5":
                            case "Dev6":
                                {
                                    double samplerate = Math.Round(1 / (Nplc * 20));
                                    if (samplerate > 1e6) samplerate = 1e6;
                                    if (samplerate < 1e3) samplerate = 1e3;

                                    double aperture = Math.Round(Nplc / 50, 3);
                                    if (aperture < 1e-6) aperture = 1e-6;
                                    if (aperture > 1e-3) aperture = 1e-3;

                                    //DicSMU[session].Write("TRIG:LOAD 'EMPTY'");
                                    DicSMU[session].Write("TRACe:POINts 1000000,'defbuffer1'");
                                    DicSMU[session].Write("TRACe:CLEar 'defbuffer1'");
                                    DicSMU[session].Write($":DIG:CURR:RANG {CurrentRange / 1000}");
                                    DicSMU[session].Write("DIG:FUNC 'CURRent'");
                                    DicSMU[session].Write($"DIG:CURR:SRATE {samplerate}");
                                    DicSMU[session].Write($"DIG:CURR:APER {aperture}");
                                    DicSMU[session].Write($":SENS:DIG:COUN {1}");
                                    DicSMU[session].Write($"TRACe:TRIG:DIG");
                                    string[] res = DicSMU[session].Query("TRAC:DATA? " + 1 + ", " + 1).Split(',');
                                    if (res.Length > 0)
                                    {
                                        cur = Convert.ToDouble(res[0]);
                                    }
                                    DicSMU[session].Write("TRACe:CLEar 'defbuffer1'");

                                    break;
                                }
                        }
                    }
                }
                else
                {
                    var smu3022F = SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName);
                    if (smu3022F != null)
                    {
                        if (DicSMU3022F.ContainsKey(smu3022F.IpString))
                        {
                            int Channel = Convert.ToInt16(smu3022F.Channel);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceMode(Channel, Function.VOLT);
                            DicSMU3022F[smu3022F.IpString].ConfigFunctionShape(Channel, FunctionShape.DC);
                            DicSMU3022F[smu3022F.IpString].ConfigSyncModeEnable(Channel, 0);
                            DicSMU3022F[smu3022F.IpString].ConfigNPLC(Channel, Nplc);
                            DicSMU3022F[smu3022F.IpString].ConfigCurrOperateMode(Channel, SourceMode.FIX);
                            DicSMU3022F[smu3022F.IpString].ConfigVoltageRange(Channel, (double)VoltRange);
                            DicSMU3022F[smu3022F.IpString].ConfigCurrentRange(Channel, (double)CurrentRange / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceCurrentClampAmplitude(Channel, CurrentLimit / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceVoltageAmplitude(Channel, VoltLev);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceOutputFunction(Channel, 1);
                            System.Threading.Thread.Sleep(WaitTime);
                            return DicSMU3022F[smu3022F.IpString].FetchSenseCurrent(Channel);
                        }
                    }
                }
            }
            catch
            { }
            return cur;
        }
        public double ReadNormalCurrent(string resourceName)
        {
            double curMeasure = 0;
            bool changeCap = false;
            //SingleSMUNConfig smu = new SingleSMUNConfig();

            try
            {
                var smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    switch (resourceName)
                    {
                        case "Dev1":
                        case "Dev4":
                            {
                                smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                                DicSMUVektrex[smu.IpString].SendScpiCommand("MEM:TABL:READ");
                                string data = DicSMUVektrex[smu.IpString].ReadData();
                                curMeasure = GetCurrentFormMsg(data);
                                break;
                            }
                    }
                }

                else if (SMUConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
                {
                    switch (resourceName)
                    {
                        case "Dev2":
                        case "Dev3":
                        case "Dev5":
                        case "Dev6":
                            {
                                smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                                var session = smu.IpString;
                                DicSMU[session].Write("TRACe:CLEar 'defbuffer1'");
                                DicSMU[session].Write("TRACe:TRIG:DIG 'defbuffer1'");

                                string[] res = DicSMU[session].Query("TRAC:DATA? " + 1 + ", " + 1).Split(',');
                                if (res.Length > 0)
                                {
                                    curMeasure = Convert.ToDouble(res[0]);
                                }
                                break;
                            }
                    }

                }
                else if (SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
                {
                    var source = SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName);
                    if (DicSMU3022F.ContainsKey(source.IpString))
                    {
                        int channel = Convert.ToInt16(source.Channel);
                        var cur = DicSMU3022F[source.IpString].FetchSenseCurrent(channel);
                        return cur;
                    }
                }
            }
            catch
            { }
            return curMeasure;
        }
        public double ReadNormalVoltage(string resourceName)
        {
            double voltMeasure = 0;
            try
            {
                var smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    switch (resourceName)
                    {
                        case "Dev1":
                        case "Dev4":
                            {
                                smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                                DicSMUVektrex[smu.IpString].SendScpiCommand("MEM:TABL:READ");
                                string data = DicSMUVektrex[smu.IpString].ReadData();
                                voltMeasure = GetVoltFormMsg(data);
                                break;
                            }
                    }
                }
                else
                {
                    var smu3022F = SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName);
                    if (smu3022F != null)
                    {
                        if (DicSMU3022F.ContainsKey(smu3022F.IpString))
                        {
                            int channel = Convert.ToInt16(smu3022F.Channel);
                            return DicSMU3022F[smu3022F.IpString].FetchSenseVoltage(channel);
                        }
                    }
                }
            }
            catch (Exception ex)
            { }
            return voltMeasure;
        }
        public void SetOutputStatus(string resourceName, int status)
        {
            try
            {
                var smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMUVektrex.ContainsKey(smu.IpString))
                    {
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1 0");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);
                                    SpikeSafeInfo spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[smu.IpString]);
                                    Discharge.WaitForSpikeSafeChannelDischarge(DicSMUVektrex[smu.IpString], spikeSafeInfo, 20);
                                    break;
                                }
                        }
                    }
                }
                else if (SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
                {
                    var source = SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName);
                    if (DicSMU3022F.ContainsKey(source.IpString))
                    {
                        int channel = Convert.ToInt16(source.Channel);
                        if (status > 0) status = 0;
                        DicSMU3022F[source.IpString].ConfigSourceOutputFunction(channel, (int)status);
                    }
                }
            }
            catch (Exception e)
            {
            }
        }
        public void StartLd(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double CurrentRange = 1000)
        {
            double voltLimit = 10;
            double current = Math.Round(CurrentLev / 1000, 3);
            if (current > 1)
            {
                voltLimit = 30;
            }
            try
            {
                OnMessage.Invoke($"StartLd current={current},voltLimit={voltLimit}", 1);

                var smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMUVektrex.ContainsKey(smu.IpString))
                    {
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    #region 0.加电

                                    DicSMUVektrex[smu.IpString].SendScpiCommand("*RST");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:FUNC:SHAP DC");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT {voltLimit}");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:CURR {current}");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:RAMP:DV 1");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:RAMP:DT 0.05");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:MODE SHUTDOWN");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:CURR:RANG:AUTO 1");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1:RAMP FAST");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1 1");
                                    ReadAllEvents.LogAllEvents(DicSMUVektrex[smu.IpString]);
                                    ReadAllEvents.ReadUntilEvent(DicSMUVektrex[smu.IpString], (int)SpikeSafeEvents.CHANNEL_READY);
                                    System.Threading.Thread.Sleep(100);
                                    #endregion
                                    break;
                                }
                        }
                    }
                }
                else
                {
                    var smu3022F = SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName);
                    if (smu3022F != null)
                    {
                        if (DicSMU3022F.ContainsKey(smu3022F.IpString))
                        {
                            int Channel = Convert.ToInt16(smu3022F.Channel);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceMode(Channel, Function.CURR);

                            DicSMU3022F[smu3022F.IpString].ConfigFunctionShape(Channel, FunctionShape.DC);
                            DicSMU3022F[smu3022F.IpString].ConfigSyncModeEnable(Channel, 0);
                            DicSMU3022F[smu3022F.IpString].ConfigVoltOperateMode(Channel, SourceMode.FIX);
                            if (Math.Abs(CurrentRange - 1000) < 0.01)
                            {
                                CurrentRange = CurOutRange3022F(CurrentLev);
                            }
                            else
                            {
                                CurrentRange = CurrentRange / 1000;
                            }
                            DicSMU3022F[smu3022F.IpString].ConfigCurrentRange(Channel, CurrentRange);
                            DicSMU3022F[smu3022F.IpString].ConfigVoltageRange(Channel, 6);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceVoltageClampAmplitude(Channel, VoltLimit);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceCurrentClampAmplitude(Channel, CurrentLev * 1.1 / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceCurrentAmplitude(Channel, CurrentLev / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceOutputFunction(Channel, 1);
                        }
                    }
                }
            }
            catch (Exception EX)
            {
                OnMessage.Invoke($"{EX}", -1);
            }

        }
        public void StartPluseLd(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double PulseOnTime, double PulseOffTime, int TimesCount = 10000)
        {
            try
            {
                double pulseWidth = PulseOnTime / 1000;
                double pulsePeriod = (PulseOnTime + PulseOffTime) / 1000;
                double pulseOff = PulseOffTime / 1000;
                double cuurentLev = CurrentLev / 1000;
                var smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMUVektrex.ContainsKey(smu.IpString))
                    {
                        int node = Convert.ToInt16(smu.Channel);
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { node });
                                    string Trigger1 = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { node });

                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:FUNC:SHAP PULSED");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:PULS:TON {pulseWidth}");//单位s
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:PULS:TOFF {pulseOff}");//单位s
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:PULS:OFFSET {0}");//单位s
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:PULS:CCOM 2");//Medium
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:PULS:RCOM 2");//Fast
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT {VoltLimit}");//单位V
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:CURR {currentCheck(cuurentLev)}"); //单位A
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:CURR:RANG:AUTO 1");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:MODE SHUTDOWN");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1:RAMP FAST");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1 1");
                                    ReadAllEvents.ReadUntilEvent(DicSMUVektrex[smu.IpString], (int)SpikeSafeEvents.CHANNEL_READY);

                                    break;
                                }
                        }
                    }
                }
                else
                {
                    var smu3022F = SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName);
                    if (smu3022F != null)
                    {
                        if (DicSMU3022F.ContainsKey(smu3022F.IpString))
                        {
                            int Channel = Convert.ToInt16(smu3022F.Channel);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceMode(Channel, Function.CURR);

                            DicSMU3022F[smu3022F.IpString].ConfigFunctionShape(Channel, FunctionShape.PULS);
                            DicSMU3022F[smu3022F.IpString].ConfigSyncModeEnable(Channel, 0);
                            DicSMU3022F[smu3022F.IpString].ConfigVoltOperateMode(Channel, SourceMode.FIX);
                            double curRange = CurOutRange3022F(CurrentLev);
                            DicSMU3022F[smu3022F.IpString].ConfigCurrentRange(Channel, curRange);
                            DicSMU3022F[smu3022F.IpString].ConfigVoltageRange(Channel, 6);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceVoltageClampAmplitude(Channel, VoltLimit);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceCurrentAmplitude(Channel, CurrentLev / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigPulseWidth(Channel, PulseOnTime / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigPulseDelay(Channel, PulseOffTime / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigNPLC(Channel, (PulseOnTime / 2) / 20);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceDelay(Channel, (PulseOnTime / 3) / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceOutputFunction(Channel, 1);
                        }
                    }
                }
            }
            catch (Exception e)
            {
            }
        }
        public double VoltOutRange3022F(double VoltRange)
        {
            double volt = Math.Abs(VoltRange);
            //if (volt <= 0.2)
            //    return 0.2;
            if (volt <= 6)
                return 6;
            return 20;
        }
        public double CurOutRange3022F(double CurFix)
        {
            double Cur = Math.Abs(CurFix);
            if (Cur <= 150)
                return 0.15;
            return 1.5;
        }
        public void EndLd(string resourceName)
        {
            try
            {
                var smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMUVektrex.ContainsKey(smu.IpString))
                    {
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1 0");
                                    SpikeSafeInfo spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[smu.IpString]);
                                    Discharge.WaitForSpikeSafeChannelDischarge(DicSMUVektrex[smu.IpString], spikeSafeInfo, 20);
                                    break;
                                }
                        }
                    }
                }
                else
                {
                    var smu3022F = SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName);
                    if (smu3022F != null)
                    {
                        if (DicSMU3022F.ContainsKey(smu3022F.IpString))
                        {
                            int channel = Convert.ToInt16(smu3022F.Channel);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceOutputFunction(channel, 0);
                        }
                    }
                }
            }
            catch (Exception e)
            {
            }
        }
        public void EndPulseLd(string resourceName)
        {
            try
            {
                var smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMUVektrex.ContainsKey(smu.IpString))
                    {
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    string isPulseComplete = string.Empty;
                                    Stopwatch sw = new Stopwatch();
                                    sw.Start();
                                    while (isPulseComplete != "TRUE")
                                    {
                                        DicSMUVektrex[smu.IpString].SendScpiCommand("SOUR1:PULS:END?");
                                        isPulseComplete = DicSMUVektrex[smu.IpString].ReadData();
                                        if (sw.ElapsedMilliseconds > 1000)
                                        {
                                            break;
                                        }
                                        //ReadAllEvents.LogAllEvents(DicSMUVektrex[LD]);
                                    }
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1 0");
                                    SpikeSafeInfo spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[smu.IpString]);
                                    Discharge.WaitForSpikeSafeChannelDischarge(DicSMUVektrex[smu.IpString], spikeSafeInfo, 20);
                                    break;
                                }
                        }

                    }
                }
                else
                {
                    var smu3022F = SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName);
                    if (smu3022F != null)
                    {
                        if (DicSMU3022F.ContainsKey(smu3022F.IpString))
                        {
                            int channel = Convert.ToInt16(smu3022F.Channel);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceOutputFunction(channel, 0);
                        }
                    }
                }
            }
            catch (Exception e)
            {
            }
        }
        public void LMTConnectivity(string resourceName, double currentLevel, double voltLimit, double voltRange, double currentRange, int waitTime, ref double realCurrent, ref double realVolt)
        {
            try
            {
                realCurrent = 0;
                realVolt = 0;
                var smu = SMUVektrexConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMUVektrex.ContainsKey(smu.IpString))
                    {
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    double currentLev = currentLevel / 1000;
                                    #region 0.加电
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT {voltLimit}");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:CURR {currentCheck(currentLev, 1)}");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:RAMP:DV 1");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:RAMP:DT 0.05");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:VOLT:PROT:MODE SHUTDOWN");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"SOUR1:CURR:RANG:AUTO 1");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1:RAMP FAST");
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1 1");
                                    ReadAllEvents.ReadUntilEvent(DicSMUVektrex[smu.IpString], (int)SpikeSafeEvents.CHANNEL_READY);
                                    #endregion
                                    System.Threading.Thread.Sleep(waitTime);
                                    #region 1.测量
                                    DicSMUVektrex[smu.IpString].SendScpiCommand("MEM:TABL:READ");
                                    string data = DicSMUVektrex[smu.IpString].ReadData();
                                    realCurrent = GetCurrentFormMsg(data);
                                    realVolt = GetVoltFormMsg(data);
                                    #endregion
                                    #region 2.下电
                                    DicSMUVektrex[smu.IpString].SendScpiCommand($"OUTP1 0");
                                    SpikeSafeInfo spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[smu.IpString]);
                                    Discharge.WaitForSpikeSafeChannelDischarge(DicSMUVektrex[smu.IpString], spikeSafeInfo, 20);
                                    #endregion
                                    break;
                                }
                        }
                    }
                }
            }
            catch
            { }
        }

        public double DFBVoltCamp_V = 3;
        public double EACurCamp_mA = 100;
        public double SOAVoltCamp_V = 3;

        public int SweepTimeOut_s = 5;
        public bool SetBias_3022F(SweepCurrentStruct StructConfig, double EAVolt)
        {
            try
            {
                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                //EA
                if (thirdSession3022 != null)
                {
                    double sourceLimitV = DFBVoltCamp_V;
                    double sourceLimitIEA = EACurCamp_mA / 1000;
                    double EAVoltRange = VoltOutRange3022F(EAVolt);
                    double EACurRange = CurOutRange3022F(EACurCamp_mA);

                    int thirdChannel = 0;
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);

                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                    DicSMU3022F[thirdSession3022.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSyncModeEnable(thirdChannel, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                    DicSMU3022F[thirdSession3022.IpString].ConfigCurrOperateMode(thirdChannel, SourceMode.FIX);
                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltageRange(thirdChannel, (double)EAVoltRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigCurrentRange(thirdChannel, (double)EACurRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, sourceLimitIEA);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceVoltageAmplitude(thirdChannel, EAVolt);

                    return true;
                    //DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                }
            }
            catch (Exception ex)
            {
            }

            return false;
        }

        #endregion

        #region 2.LIV扫描
        void Dmm7510SetSweep(string session, double sampleRate, double measAperture, double measDelay, double range, double points, string bufferName)
        {
            //规范采样频率
            double minMeasAperture = 1 / sampleRate;
            if (minMeasAperture > measAperture)
            {
                measAperture = minMeasAperture;
            }
            DicSMU[session].Write("ABORt");


            DicSMU[session].Write("DIG:FUNC 'CURRent'");
            DicSMU[session].Write($"DIG:CURR:SRATE {sampleRate}");
            DicSMU[session].Write($"DIG:CURR:APER {measAperture}");
            DicSMU[session].Write("DIG:CURR:REL:STAT OFF");
            DicSMU[session].Write($"DIG:CURR:RANG {range}");

            DicSMU[session].Write("TRIG:LOAD 'Empty'");
            DicSMU[session].Write($"TRIG:BLOC:BUFF:CLE 1,'{bufferName}'");

            //DicSMU[session].Write("TRIG:BLOC:WAIT 2,DIG1,ENT");
            DicSMU[session].Write("TRIG:BLOC:WAIT 2,EXT,ENT");

            DicSMU[session].Write(":TRIG:EXT:IN:EDGE RIS");

            DicSMU[session].Write($"TRIG:BLOC:DEL:CONS 3,{measDelay}");
            DicSMU[session].Write($"TRIG:BLOC:DIG 4,'{bufferName}',1");
            DicSMU[session].Write($"TRIG:BLOC:BRAN:COUN 5,{points},2");
        }

        void Dmm7510SetSweep_DCP(string session, double range, int trigerPoints, int meaPoint, string bufferName)
        {
            double sampleRate = 1E6;
            //规范采样频率

            DicSMU[session].Write("DIG:FUNC 'CURRent'");
            DicSMU[session].Write($"DIG:CURR:SRATE {sampleRate}");
            // DicSMU[session].Write($"DIG:CURR:APER {measAperture}");
            DicSMU[session].Write("DIG:CURR:REL:STAT OFF");
            DicSMU[session].Write($"DIG:CURR:RANG {range}");

            DicSMU[session].Write("TRIG:LOAD 'Empty'");
            DicSMU[session].Write($"TRIG:BLOC:BUFF:CLE 1,'{bufferName}'");

            //DicSMU[session].Write("TRIG:BLOC:WAIT 2,DIG1,ENT");
            DicSMU[session].Write("TRIG:BLOC:WAIT 2,EXT,ENT");

            DicSMU[session].Write(":TRIG:EXT:IN:EDGE RIS");

            DicSMU[session].Write($"TRIG:BLOC:DEL:CONS 3,{0}");
            DicSMU[session].Write($"TRIG:BLOC:DIG 4,'{bufferName}',{meaPoint}");
            DicSMU[session].Write($"TRIG:BLOC:BRAN:COUN 5,{trigerPoints},2");
        }

        void Dmm7510SetSweepWithoutTrg(string session, double sampleRate, double measAperture, double measDelay, double range, double points, string bufferName)
        {
            //规范采样频率
            double minMeasAperture = 1 / sampleRate;
            if (minMeasAperture > measAperture)
            {
                measAperture = minMeasAperture;
            }

            DicSMU[session].Write("DIG:FUNC 'CURRent'");
            DicSMU[session].Write($"DIG:CURR:SRATE {sampleRate}");
            DicSMU[session].Write($"DIG:CURR:APER {measAperture * 0.9}");
            DicSMU[session].Write("DIG:CURR:REL:STAT OFF");
            DicSMU[session].Write($"DIG:CURR:RANG {range}");

            DicSMU[session].Write("TRIG:LOAD 'Empty'");
            DicSMU[session].Write($"TRIG:BLOC:BUFF:CLE 1,'{bufferName}'");
            DicSMU[session].Write("TRIG:BLOC:WAIT 2,NONE");
            DicSMU[session].Write(":TRIG:DIG1:IN:EDGE RIS");

            DicSMU[session].Write($"TRIG:BLOC:DEL:CONS 3,{measDelay}");
            DicSMU[session].Write($"TRIG:BLOC:DIG 4,'{bufferName}',1");
            DicSMU[session].Write($"TRIG:BLOC:BRAN:COUN 5,{points},2");
        }

        void Dmm7510FetchCurrent(string session, string bufferName, ref List<double> currents)
        {

            DicSMU[session].Write("ABORt");

            System.Threading.Thread.Sleep(100);
            currents = new List<double>();
            try
            {
                DateTime time = DateTime.Now;
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[session].Query("TRIG:STAT?");
                        if (IsComplete.ToUpper().Contains("IDLE")|| IsComplete.ToUpper().Contains("ABORTED"))
                            break;
                    }
                    catch (Exception e)
                    {
                        OnMessage.Invoke($"Dmm7510FetchCurrent Exception1:{e.Message}", -1);
                    }
                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        return;
                    }
                    System.Threading.Thread.Sleep(20);
                }
                System.Threading.Thread.Sleep(100);
                DicSMU[session].Write("ABORt");
                string bufferLength = DicSMU[session].Query($":TRACe:ACTual? '{bufferName}'").Replace("\n", "");
                string msg = $"TRAC:DATA? 1,{bufferLength},'{bufferName}'";
                string[] readPdData = DicSMU[session].Query(msg).Split(',');

                for (int i = 0; i < readPdData.Length; i++)
                {
                    try
                    {
                        currents.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                    }
                    catch (Exception e)
                    {
                        OnMessage.Invoke($"Dmm7510FetchCurrent Exception3:{e.Message}", -1);
                    }
                }
            }
            catch (Exception e)
            {
                OnMessage.Invoke($"Dmm7510FetchCurrent Exception2:{e.Message}", -1);
                DicSMU[session].Write("ABORt");
            }
        }
        double currentCheck(double targetCurrent, double maxCurrent = 10)
        {
            if (targetCurrent > maxCurrent)
            {
                return maxCurrent;
            }
            return targetCurrent;
        }
        void VektrexSetCWCurrentSweep(string ldsession, string pdsession, string mpdsession, double range, List<double> currents, double delay, ref List<double> Volts, ref List<double> PDs, ref List<double> MPDs, double voltCompliance = 10)
        {
            Volts = new List<double>();
            PDs = new List<double>();
            MPDs = new List<double>();
            double digiAperture = 50;//us
            double measAperture = 5E-5;//s
            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;

            Stopwatch sw = new Stopwatch();
            sw.Start();
            DicSMUVektrex[ldsession].SendScpiCommand("SOUR1:FUNC:SHAP DCDYNAMIC");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[ldsession]);
            //DicSMUVektrex[ldsession].SendScpiCommand("SOUR1:CURR:PROT 50");
            //ReadAllEvents.LogAllEvents(DicSMUVektrex[ldsession]);
            DicSMUVektrex[ldsession].SendScpiCommand($"SOUR1:CURR {currentCheck(currents[0])}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[ldsession]);
            DicSMUVektrex[ldsession].SendScpiCommand($"SOUR1:VOLT {voltCompliance}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[ldsession]);
            DicSMUVektrex[ldsession].SendScpiCommand($"SOUR1:CURR:RANG HIGH");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[ldsession]);

            DicSMUVektrex[ldsession].SendScpiCommand("OUTP1 1");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[ldsession]);
            ReadAllEvents.ReadUntilEvent(DicSMUVektrex[ldsession], (int)SpikeSafeEvents.CHANNEL_READY);
            long time1 = sw.ElapsedMilliseconds;
            Threading.Wait(delay / 2);
            double volt = 0;
            double pdcurrent = 0;
            double mpdcurrent = 0;
            var voltTask = Task.Run(() => VekTrex_SingleMeasureVolt(ldsession, 50, 0));
            var pdTask = Task.Run(() => Dmm7510_SingleReadCurrent(pdsession, sampleRate, measAperture, range));
            var mpdTask = Task.Run(() => Dmm7510_SingleReadCurrent(mpdsession, sampleRate, measAperture, range));
            Task.WaitAll(voltTask, pdTask, mpdTask);

            Volts.Add(voltTask.Result);
            PDs.Add(pdTask.Result);
            MPDs.Add(mpdTask.Result);

            for (int i = 1; i < currents.Count; i++)
            {
                try
                {
                    Threading.Wait(delay / 2);
                    //sw.Restart();
                    DicSMUVektrex[ldsession].SendScpiCommand($"SOUR1:CURR {currentCheck(currents[i])}");
                    ReadAllEvents.LogAllEvents(DicSMUVektrex[ldsession]);
                    MemoryTableReadData.LogMemoryTableRead(DicSMUVektrex[ldsession]);
                    Threading.Wait(delay / 2);

                    voltTask = Task.Run(() => VekTrex_SingleMeasureVolt(ldsession, 50, 0));
                    pdTask = Task.Run(() => Dmm7510_SingleReadCurrent(pdsession, sampleRate, measAperture, range));
                    mpdTask = Task.Run(() => Dmm7510_SingleReadCurrent(mpdsession, sampleRate, measAperture, range));
                    Task.WaitAll(voltTask, pdTask, mpdTask);

                    Volts.Add(voltTask.Result);
                    PDs.Add(pdTask.Result);
                    MPDs.Add(mpdTask.Result);
                }
                catch (Exception ex)
                {

                }

            }

            DicSMUVektrex[ldsession].SendScpiCommand("OUTP1 0");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[ldsession]);
            SpikeSafeInfo spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[ldsession]);
            Discharge.WaitForSpikeSafeChannelDischarge(DicSMUVektrex[ldsession], spikeSafeInfo, 20);
        }
        bool VektrexSetPulseCurrentSweep(string session, double tON, double tOFF, double cStart, double cStop, int sweepPoint, double voltCompliance = 5, int CCOM = 4, int RCOM = 4, string RampMode = "DEFAULT", bool EnableCorr = true)
        {
            try
            {
                //voltCompliance = cStop > 0.8 ? 30 : 10;
                string cRange = cStop <= 0.8 ? "LOW" : "HIGH";
                double start = Math.Round(cStart, 3);
                double stop = Math.Round(cStop, 3);
                DicSMUVektrex[session].SendScpiCommand($"OUTP1 0");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                SpikeSafeInfo spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[session]);
                Discharge.WaitForSpikeSafeChannelDischarge(DicSMUVektrex[session], spikeSafeInfo, 20);

                DicSMUVektrex[session].SendScpiCommand("SOUR1:FUNC:SHAP PULSEDSWEEP");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:TON {3E-4}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:TOFF {3E-4}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                if (tON > tOFF)
                {
                    DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(0)}");
                    EnableCorr = false;
                }



                DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:TON {tON}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:TOFF {tOFF}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                DicSMUVektrex[session].SendScpiCommand($"SOUR1:CURR:RANG {cRange}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                DicSMUVektrex[session].SendScpiCommand($"OUTP1:RAMP {RampMode}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                DicSMUVektrex[session].SendScpiCommand($"SOUR1:CURR:STAR {start}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                DicSMUVektrex[session].SendScpiCommand($"SOUR1:CURR:STOP {stop}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                DicSMUVektrex[session].SendScpiCommand($"SOUR1:CURR:STEP {sweepPoint}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                DicSMUVektrex[session].SendScpiCommand($"SOUR1:VOLT {voltCompliance}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[session]);

                #region set the pulse correctio
                SpikeSafeEnums.LoadImpedance loadImpedanceLI;
                Enum.TryParse(CCOM.ToString(), out loadImpedanceLI);

                SpikeSafeEnums.RiseTime riseTime;
                Enum.TryParse(RCOM.ToString(), out riseTime);
                //EnableCorr = false;

                if (EnableCorr)
                {
                    //start = 0.8;
                    if (spikeSafeInfo.SupportsPulseWidthCorrection)
                    {
                        double pulseWidthCorrection = Convert.ToDouble(PulseWidthCorrection.GetOptimumPulseWidthCorrection(
                            spikeSafeModelMaxCurrentAmps: 20,
                            setCurrentAmps: start,
                            loadImpedance: loadImpedanceLI,
                            riseTime: riseTime));
                        OnMessage?.Invoke($"pulseWidthCorrection:{pulseWidthCorrection}", 1);
                        //pulseWidthCorrection = 0;
                        //double pulseWidthCorrection = 0;
                        DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(pulseWidthCorrection)}");
                        ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                    }
                }

                #endregion

                DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:CCOM {CCOM}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:RCOM {RCOM}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                #region set the pulse offset
                //Enable adjust 
                DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:AADJ 1");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                //Set offset
                double offset = 0;
                DicSMUVektrex[session].SendScpiCommand($"SOUR1:PULS:OFFSET {offset}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                #endregion

                return true;
            }
            catch (Exception ex)
            {
                OnMessage?.Invoke($"VektrexSetPulseCurrentSweep Execute Error:{ex.Message}", -1);
                return false;
            }

        }
        bool VektrexSetMesVoltSweep(string session, double measAperture, double voltRange, int sweepPoint, double measDelay, ref double estimatedCompleteTimeSeconds)
        {
            try
            {
                string slop = "RISING";
                DicSMUVektrex[session].SendScpiCommand("VOLT:ABOR");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand("VOLT1:SAMP:MODE LINEAR");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand($"VOLT1:APER {measAperture}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand("VOLT1:RANG 10");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand($"VOLT1:TRIG:COUN {sweepPoint}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand("VOLT1:READ:COUN 1");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand($"VOLT1:TRIG:DEL {measDelay}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand($"VOLT1:TRIG:EDGE {slop}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand("VOLT1:TRIG:SOUR HARDWARE");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                DicSMUVektrex[session].SendScpiCommand("VOLT1:INIT");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                estimatedCompleteTimeSeconds = DigitizerDataFetch.GetNewVoltageDataEstimatedCompleteTime((int)measAperture, 1, sweepPoint, (int)measDelay);

                return true;
            }
            catch (Exception ex)
            {
                OnMessage?.Invoke($"VektrexSetMesVoltSweep Execute Error:{ex.Message}", -1);
                return false;
            }


        }
        bool VektrexFetchVolt(string session, double estimatedCompleteTimeSeconds, ref List<double> Volts)
        {
            Volts = new List<double>();
            List<DigitizerData> digitizerData = new List<DigitizerData>();
            try
            {
                // wait for the Digitizer measurements to complete. We need to wait for the data acquisition to complete before fetching the data
                DigitizerDataFetch.WaitForNewVoltageData(DicSMUVektrex[session], estimatedCompleteTimeSeconds, enableLogging: null, timeout: 10, digitizerNumber: null);
                // fetch complete data
                digitizerData = DigitizerDataFetch.FetchVoltageData(DicSMUVektrex[session], enableLogging: null, digitizerNumber: null);
            }
            catch (Exception err)
            {
                DicSMUVektrex[session].SendScpiCommand("VOLT:ABOR:PART");
                // wait for the Digitizer partial measurements to complete. It's expected that the wait time here will be small since we are fetching partial data after an abort.
                DigitizerDataFetch.WaitForNewVoltageData(
                    spikeSafeSocket: DicSMUVektrex[session],
                    waitTime: 0.01,
                    enableLogging: null,
                    timeout: 10,
                    digitizerNumber: null);

                // fetch whatever data is available
                digitizerData = DigitizerDataFetch.FetchVoltageData(
                    spikeSafeSocket: DicSMUVektrex[session],
                    enableLogging: null,
                    digitizerNumber: null);
            }


            foreach (var item in digitizerData)
            {
                Volts.Add(item.VoltageReading * 1000);
            }
            return true;
        }

        #region //手动写1个监控输出ready
        bool WaitVertrexReady(string session)
        {
            bool ready = false;
            DicSMUVektrex[session].SendScpiCommand($"OUTP1 0");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            SpikeSafeInfo spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[session]);
            Discharge.WaitForSpikeSafeChannelDischarge(DicSMUVektrex[session], spikeSafeInfo, 20);

            DicSMUVektrex[session].SendScpiCommand($"OUTP1 1");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

            int code = (int)SpikeSafeEvents.CHANNEL_READY;
            List<EventData> list = new List<EventData>();
            bool flag = false;
            Stopwatch sw = new Stopwatch();
            sw.Start();
            while (!flag)
            {
                DicSMUVektrex[session].SendScpiCommand("SYST:ERR?", true);
                string text = DicSMUVektrex[session].ReadData(true);
                OnMessage.Invoke($"WaitVertrexReady {text}", 0);
                if (sw.ElapsedMilliseconds > 5000)//5s超时退出
                {
                    break;
                }
                if (!string.IsNullOrEmpty(text))
                {
                    EventData eventData = EventData.Parse(text);
                    if (eventData.Code != code)
                    {
                        list.Add(eventData);
                        if (eventData.Code >= 200)
                        {
                            OnMessage.Invoke($"{eventData.Code},{eventData.Message}", -1);
                        }
                    }
                    else
                    {
                        list.Add(eventData);
                        ready = flag = true;
                    }
                    continue;
                }
                System.Threading.Thread.Sleep(10);
            }
            return ready;
        }
        #endregion

        bool VektrexOpenOutput(string session)
        {
            try
            {
                int index = 0;
            Retry:

                //ReadAllEvents.ReadUntilEvent(DicSMUVektrex[session], (int)SpikeSafeEvents.CHANNEL_READY);
                if (!WaitVertrexReady(session))
                {
                    index++;
                    if (index <= 3)
                    {
                        DicSMUVektrex[session].SendScpiCommand($"OUTP1 0");
                        ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                        System.Threading.Thread.Sleep(200);
                        goto Retry;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                OnMessage.Invoke($"{ex}", -1);
            }
            return false;
        }

        bool VektrexCloseOutput(string session)
        {
            try
            {
                DicSMUVektrex[session].SendScpiCommand("OUTP1 0");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                return true;
            }
            catch (Exception)
            {

            }
            return false;
        }
        bool VektrexPulseTrig(string session, ref bool triggerOK, bool waitFinished = true)
        {
            triggerOK = true;
            string isPulseComplete = string.Empty;
            try
            {
                DicSMUVektrex[session].SendScpiCommand($"OUTP1:TRIG");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
                if (!waitFinished)
                {
                    DicSMUVektrex[session].SendScpiCommand("SOUR1:PULS:END?");
                    isPulseComplete = DicSMUVektrex[session].ReadData();
                    OnMessage($"FFP VektrexPulseTrig Result:{isPulseComplete}", 0);
                    if (isPulseComplete.ToUpper().Contains("ERROR"))
                    {
                        triggerOK = false;
                    }
                    return true;
                }
                Stopwatch sw = new Stopwatch();
                sw.Start();
                while (isPulseComplete != "TRUE")
                {
                    DicSMUVektrex[session].SendScpiCommand("SOUR1:PULS:END?");
                    isPulseComplete = DicSMUVektrex[session].ReadData();
                    if (sw.ElapsedMilliseconds > 30000)
                    {
                        break;
                    }
                }

                //DicSMUVektrex[session].SendScpiCommand("OUTP1 0");
                //ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);

                return true;

            }
            catch (Exception ex)
            {
                OnMessage?.Invoke($"VektrexSetMesVoltSweep Execute Error:{ex.Message}", -1);
                triggerOK = false;
                return false;
            }
        }
        double Dmm7510_SingleReadCurrent(string session, double sampleRate, double measAperture, double range)
        {
            double cur = 0;
            //规范采样频率
            double minMeasAperture = 1 / sampleRate;
            if (minMeasAperture > measAperture)
            {
                measAperture = minMeasAperture;
            }
            DicSMU[session].Write("TRACe:POINts 1000000,'defbuffer1'");
            DicSMU[session].Write("TRACe:CLEar 'defbuffer1'");
            DicSMU[session].Write($":DIG:CURR:RANG {range}");
            DicSMU[session].Write("DIG:FUNC 'CURRent'");
            DicSMU[session].Write($"DIG:CURR:SRATE {sampleRate}");
            DicSMU[session].Write($"DIG:CURR:APER {measAperture}");
            DicSMU[session].Write($":SENS:DIG:COUN {1}");
            DicSMU[session].Write($"TRACe:TRIG:DIG");
            string[] res = DicSMU[session].Query("TRAC:DATA? " + 1 + ", " + 1).Split(',');
            if (res.Length > 0)
            {
                cur = Convert.ToDouble(res[0]);
            }
            DicSMU[session].Write("TRACe:CLEar 'defbuffer1'");
            return cur * 1000;
        }
        double VekTrex_SingleMeasureVolt(string session, double measAperture, double measDelay)
        {
            double volt = 0;
            DicSMUVektrex[session].SendScpiCommand("VOLT1:SAMP:MODE LINEAR");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            DicSMUVektrex[session].SendScpiCommand($"VOLT1:APER {measAperture}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            DicSMUVektrex[session].SendScpiCommand("VOLT1:RANG 10");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            DicSMUVektrex[session].SendScpiCommand($"VOLT1:TRIG:COUN {1}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            DicSMUVektrex[session].SendScpiCommand("VOLT1:READ:COUN 1");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            DicSMUVektrex[session].SendScpiCommand($"VOLT1:TRIG:DEL {measDelay}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            DicSMUVektrex[session].SendScpiCommand($"VOLT1:TRIG:EDGE RISING");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            DicSMUVektrex[session].SendScpiCommand("VOLT1:TRIG:SOUR SOFTWARE");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            DicSMUVektrex[session].SendScpiCommand("VOLT1:INIT");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            DigitizerDataFetch.WaitForNewVoltageData(DicSMUVektrex[session], 0);
            ReadAllEvents.LogAllEvents(DicSMUVektrex[session]);
            List<DigitizerData> digitizerData = DigitizerDataFetch.FetchVoltageData(DicSMUVektrex[session]);
            if (digitizerData.Count > 0)
            {
                volt = digitizerData[0].VoltageReading * 1000;
            }

            return volt;
        }
        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData,
            ref List<double> CurrentData_5Times, ref List<double> VoltData_5Times, ref List<double> PdData_5Times, ref List<double> MpdData_5Times,
            double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0)
        {
            Logger("开始LIV扫描。");
            Stopwatch swTotal = new Stopwatch();
            swTotal.Start();
            Stopwatch sw1 = new Stopwatch();

            bool isEnableMPD = true;//禁用MPD触发
            VoltData = new List<double>();
            EACurData = new List<double>();
            PdData = new List<double>();
            MpdData = new List<double>();
            CurrentData = new List<double>();

            var VoltData1 = new List<double>();
            var EACurData1 = new List<double>();
            var PdData1 = new List<double>();
            var MpdData1 = new List<double>();
            var PdData1_DCP = new List<double>();
            var MpdData1_DCP = new List<double>();

            var VoltData2 = new List<double>();
            var EACurData2 = new List<double>();
            var PdData2 = new List<double>();
            var MpdData2 = new List<double>();
            var PdData2_DCP = new List<double>();
            var MpdData2_DCP = new List<double>();

            var VoltData3 = new List<double>();
            var EACurData3 = new List<double>();
            var PdData3 = new List<double>();
            var MpdData3 = new List<double>();
            var PdData3_DCP = new List<double>();
            var MpdData3_DCP = new List<double>();

            int OgrCount = 0;
            int testCount = StructConfig.TestCount;
            List<double> sequence = new List<double>();
            StringBuilder sbStrs = new StringBuilder();

            try
            {
                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                if (thirdSession3022 != null)
                {
                    int thirdChannel = 0;
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                }

            }
            catch (Exception ex)
            {

            }

            var LDSession = SMUVektrexConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            var PDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            var MPDSession = new SingleSMUNConfig();

            string LD = string.Empty;
            string PD = string.Empty;
            string MPD = string.Empty;
            if (isEnableMPD)
            {
                MPDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (LDSession == null || PDSession == null || MPDSession == null)
                    return;
                MPD = MPDSession.IpString;
            }
            else
            {
                if (LDSession == null || PDSession == null)
                    return;
            }

            LD = LDSession.IpString;
            PD = PDSession.IpString;

            #region 1.参数配置
            RamanParameter _Parameter = StructConfig.Raman;
            int SweepPoint = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
            OgrCount = SweepPoint;
            for (int i = 0; i < SweepPoint; i++)
            {
                CurrentData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                sequence.Add((StructConfig.StartCureent + StructConfig.StepCurrent * i) / 1000);
                EACurData.Add(0);

            }
            double cStart = StructConfig.StartCureent / 1000;//A
            double cStop = StructConfig.StopCurrent / 1000;
            double sourceRangeV = StructConfig.MasterSensRange;
            double pdRange = StructConfig.FrontPdRange / 1000;
            double mpdRange = StructConfig.RearPdRange / 1000;
            double tON = StructConfig.PulseOnTime / 1000;//s
            if (tON < 1E-5)
            {
                tON = 1E-5;
            }
            double tOFF = StructConfig.PulseOffTime / 1000;
            if ((tOFF + tON) <= 0.000301)
            {
                tOFF = 0.000301 - tON;
            }
            double measDelay = StructConfig.SourceDelay / 1000;
            double measAperture = StructConfig.SourceNPLC / 1000;
            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;
            double delay_volt = 10;//上升沿最佳
            double aperture_volt = 4;
            if (tON > 1e-4)
            {
                delay_volt = 10;
                aperture_volt = tON * 1E6 * 0.5;
            }
            #endregion
            List<double> _VoltData = new List<double>();
            List<double> _PdData = new List<double>();
            List<double> _MpdData = new List<double>();
            List<double> ListVoltData = new List<double>();
            List<double> ListPdData = new List<double>();
            List<double> ListMpdData = new List<double>();
            for (int i = 0; i < testCount; i++)
            {
                VoltData1 = new List<double>();
                EACurData1 = new List<double>();
                PdData1 = new List<double>();
                MpdData1 = new List<double>();
                PdData1_DCP = new List<double>();
                MpdData1_DCP = new List<double>();

                VoltData2 = new List<double>();
                EACurData2 = new List<double>();
                PdData2 = new List<double>();
                MpdData2 = new List<double>();
                PdData2_DCP = new List<double>();
                MpdData2_DCP = new List<double>();

                VoltData3 = new List<double>();
                EACurData3 = new List<double>();
                PdData3 = new List<double>();
                MpdData3 = new List<double>();
                PdData3_DCP = new List<double>();
                MpdData3_DCP = new List<double>();

                string folderPath = DateTime.Now.ToString("yyyy-mm-dd-HH-mm-ss");

                {
                    double SSS1 = _Parameter.LIV_segment1 / 1000;
                    List<double> FirstSweepPoints = sequence.Where(x => x <= SSS1).ToList();
                    tON = _Parameter.LIV_on1 / 1E+6;
                    tOFF = _Parameter.LIV_off1 / 1E+6;
                    measAperture = _Parameter.LIV_aperture1 / 1E+6;
                    measDelay = _Parameter.LIV_delay1 / 1E+6;
                    pdRange = _Parameter.LIV_pdrange1 / 1E+3;
                    aperture_volt = _Parameter.LIV_digi_aperture1;
                    delay_volt = _Parameter.LIV_digi_delay1;
                    SSS1 = FirstSweepPoints.Last();
                    List<double> SecondSweepPoints = new List<double>();
                    if (sequence.Max() > _Parameter.LIV_segment1 / 1000)
                    {
                        SecondSweepPoints = sequence.Where(x => x >= SSS1).ToList();
                    }
                    if (SecondSweepPoints.Count == 0)
                    {
                        SecondSweepPoints.Add(0);
                        SecondSweepPoints.Add(0);
                    }

                    double tON2 = _Parameter.LIV_on2 / 1E+6;
                    double tOFF2 = _Parameter.LIV_off2 / 1E+6;
                    double measAperture2 = _Parameter.LIV_aperture2 / 1E+6;
                    double measDelay2 = _Parameter.LIV_delay2 / 1E+6;
                    double pdRange2 = _Parameter.LIV_pdrange2 / 1E+3;
                    double aperture_volt2 = _Parameter.LIV_digi_aperture2;
                    double delay_volt2 = _Parameter.LIV_digi_delay2;
                    PulseTest(true, LD, PD,MPD,
                        FirstSweepPoints.First(), FirstSweepPoints.Last(), FirstSweepPoints.Count,
                        tON, tOFF,
                        measDelay, measAperture,
                        delay_volt, aperture_volt,
                        _Parameter.LIV_CCOM1, _Parameter.LIV_RCOM1, _Parameter.LIV_RampMode,
                        _Parameter.LIV_COMP_Volt1,
                        _Parameter.LIV_EnableCorr,
                        SecondSweepPoints.First(), SecondSweepPoints.Last(), SecondSweepPoints.Count,
                        tON2, tOFF2,
                        measDelay2, measAperture2,
                        delay_volt2, aperture_volt,
                        _Parameter.LIV_CCOM2, _Parameter.LIV_RCOM2, _Parameter.LIV_RampMode2,
                        _Parameter.LIV_COMP_Volt2,
                        ref VoltData1, ref PdData1,ref MpdData1, ref VoltData2, ref PdData2,ref MpdData2, pdRange,mpdRange);
                    if (VoltData2.Count > 0)
                    {
                        VoltData2.RemoveAt(0);
                    }
                    if (PdData2.Count > 0)
                    {
                        PdData2.RemoveAt(0);
                    }
                    if (MpdData2.Count>0)
                    {
                        MpdData2.RemoveAt(0);
                    }
                    _VoltData = VoltData1.Concat(VoltData2).ToList();
                    _PdData = PdData1.Concat(PdData2).ToList();
                    _MpdData = MpdData1.Concat(MpdData2).ToList();
                }
            }
            ListVoltData.AddRange(_VoltData);
            ListPdData.AddRange(_PdData);
            ListMpdData.AddRange(_MpdData);
            VoltData = CalculateAverageByGroup(ListVoltData.ToArray(), OgrCount).ToList();
            PdData = CalculateAverageByGroup(ListPdData.ToArray(), OgrCount).ToList();
            MpdData = CalculateAverageByGroup(ListMpdData.ToArray(), OgrCount).ToList();
            swTotal.Stop();
            Logger($"结束LIV扫描,耗时：{swTotal.ElapsedMilliseconds}");

        }
        private void Logger(string msg)
        {
            return;
            string file = AppDomain.CurrentDomain.BaseDirectory + "Log.txt";
            using (StreamWriter sw = new StreamWriter(file, true))
            {
                string _msg = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff") + "," + msg;
                sw.WriteLine(_msg);
            }
        }
        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0)
        {
            Logger("开始LIV扫描。");
            Stopwatch swTotal = new Stopwatch();
            swTotal.Start();
            Stopwatch sw1 = new Stopwatch();

            bool isEnableMPD = true;//禁用MPD触发
            VoltData = new List<double>();
            EACurData = new List<double>();
            PdData = new List<double>();
            MpdData = new List<double>();
            CurrentData = new List<double>();

            var VoltData1 = new List<double>();
            var EACurData1 = new List<double>();
            var PdData1 = new List<double>();
            var MpdData1 = new List<double>();
            var PdData1_DCP = new List<double>();
            var MpdData1_DCP = new List<double>();

            var VoltData2 = new List<double>();
            var EACurData2 = new List<double>();
            var PdData2 = new List<double>();
            var MpdData2 = new List<double>();
            var PdData2_DCP = new List<double>();
            var MpdData2_DCP = new List<double>();

            var VoltData3 = new List<double>();
            var EACurData3 = new List<double>();
            var PdData3 = new List<double>();
            var MpdData3 = new List<double>();
            var PdData3_DCP = new List<double>();
            var MpdData3_DCP = new List<double>();

            int OgrCount = 0;
            int testCount = StructConfig.TestCount;
            List<double> sequence = new List<double>();
            StringBuilder sbStrs = new StringBuilder();

            try
            {
                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                if (thirdSession3022 != null)
                {
                    int thirdChannel = 0;
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                }

            }
            catch (Exception ex)
            {

            }

            var LDSession = SMUVektrexConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            var PDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            var MPDSession = new SingleSMUNConfig();

            string LD = string.Empty;
            string PD = string.Empty;
            string MPD = string.Empty;
            if (isEnableMPD)
            {
                MPDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (LDSession == null || PDSession == null || MPDSession == null)
                    return;
                MPD = MPDSession.IpString;
            }
            else
            {
                if (LDSession == null || PDSession == null)
                    return;
            }

            LD = LDSession.IpString;
            PD = PDSession.IpString;

            #region 1.参数配置
            RamanParameter _Parameter = StructConfig.Raman;
            int SweepPoint = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
            OgrCount = SweepPoint;

            for (int i = 0; i < SweepPoint; i++)
            {
                CurrentData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                sequence.Add((StructConfig.StartCureent + StructConfig.StepCurrent * i) / 1000);
                EACurData.Add(0);

            }
            if (StructConfig.IsList)
            {
                if (File.Exists(StructConfig.ListPath))
                {

                    sequence.Clear();
                    try
                    {
                        string[] readData = System.IO.File.ReadAllLines(StructConfig.ListPath);
                        for (int n = 0; n < StructConfig.TestCount; n++)
                        {
                            OgrCount = 0;
                            for (int i = 0; i < readData.Length; i++)
                            {
                                sequence.Add(Convert.ToDouble(readData[i]) / 1000);
                                OgrCount = OgrCount + 1;
                            }
                        }
                    }
                    catch
                    { }
                    SweepPoint = sequence.Count;
                }
            }

            double cStart = StructConfig.StartCureent / 1000;//A
            double cStop = StructConfig.StopCurrent / 1000;
            double sourceRangeV = StructConfig.MasterSensRange;

            double pdRange = StructConfig.FrontPdRange / 1000;
            double mpdRange = StructConfig.RearPdRange / 1000;


            double tON = StructConfig.PulseOnTime / 1000;//s
            if (tON < 1E-5)
            {
                tON = 1E-5;
            }
            double tOFF = StructConfig.PulseOffTime / 1000;
            if ((tOFF + tON) <= 0.000301)
            {
                tOFF = 0.000301 - tON;
            }
            double measDelay = StructConfig.SourceDelay / 1000;
            double measAperture = StructConfig.SourceNPLC / 1000;
            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;

            double delay_volt = 10;//上升沿最佳
            double aperture_volt = 4;
            if (tON > 1e-4)
            {
                delay_volt = 10;
                aperture_volt = tON * 1E6 * 0.5;
            }
            #endregion


            List<double> _VoltData = new List<double>();
            List<double> _PdData = new List<double>();
            List<double> _MpdData = new List<double>();
            List<double> ListVoltData = new List<double>();
            List<double> ListPdData = new List<double>();
            List<double> ListMpdData = new List<double>();
            for (int i = 0; i < testCount; i++)
            {
                VoltData1 = new List<double>();
                EACurData1 = new List<double>();
                PdData1 = new List<double>();
                MpdData1 = new List<double>();
                PdData1_DCP = new List<double>();
                MpdData1_DCP = new List<double>();

                VoltData2 = new List<double>();
                EACurData2 = new List<double>();
                PdData2 = new List<double>();
                MpdData2 = new List<double>();
                PdData2_DCP = new List<double>();
                MpdData2_DCP = new List<double>();

                VoltData3 = new List<double>();
                EACurData3 = new List<double>();
                PdData3 = new List<double>();
                MpdData3 = new List<double>();
                PdData3_DCP = new List<double>();
                MpdData3_DCP = new List<double>();

                string folderPath = DateTime.Now.ToString("yyyy-mm-dd-HH-mm-ss");

                if (_Parameter.LIV_enableDCP)
                {
                    #region 第1段小于等于800mA
                    double SSS1 = _Parameter.LIV_segment1 / 1000;
                    List<double> FirstSweepPoints = sequence.Where(x => x <= _Parameter.LIV_segment1 / 1000).ToList();
                    FirstSweepPoints = new List<double>();
                    foreach (var item in sequence)
                    {
                        if (item <= SSS1)
                        {
                            FirstSweepPoints.Add(item);
                        }
                    }
                    if (FirstSweepPoints.Count > 0)
                    {

                        #region 0.参数计算

                        tON = _Parameter.LIV_on1 / 1E+6;
                        tOFF = _Parameter.LIV_off1 / 1E+6;
                        measAperture = _Parameter.LIV_aperture1 / 1E+6;
                        measDelay = _Parameter.LIV_delay1 / 1E+6;
                        pdRange = _Parameter.LIV_pdrange1 / 1E+3;
                        sampleRate = Math.Round(1 / measAperture);
                        if (sampleRate > 1e6) sampleRate = 1e6;
                        if (sampleRate < 1e3) sampleRate = 1e3;
                        aperture_volt = _Parameter.LIV_digi_aperture1;
                        delay_volt = _Parameter.LIV_digi_delay1;
                        SweepParam param_1 = new SweepParam()
                        {
                            SweepCurrents = FirstSweepPoints,
                            LD = LD,
                            PD = PD,
                            MPD = MPD,
                            tOFF = tOFF,
                            tON = tON,
                            cVolt = StructConfig.Raman.LIV_COMP_Volt1,
                            CCOM = _Parameter.LIV_CCOM1,
                            RCOM = _Parameter.LIV_RCOM1,
                            RampMode = _Parameter.LIV_RampMode,
                            enableCorr = _Parameter.LIV_EnableCorr,
                            measAperture = measAperture,
                            measDelay = measDelay,
                            pdRange = pdRange,
                            mpdRange = mpdRange,
                            sampleRate = sampleRate,
                            aperture_volt = aperture_volt,
                            delay_volt = delay_volt,
                        };
                        #endregion

                        #region 1.执行扫描

                        if (_Parameter.LIV_enableDCP)
                        {
                            //DCP1_1-----使用默认脉冲扫描
                            OnMessage("第一段扫描DCP模式1开始", 1);
                            var fistResult = PulseSweepDCP(param_1);
                            VoltData1 = fistResult.VoltData;
                            PdData1 = fistResult.PdData;
                            MpdData1 = fistResult.MpdData;
                            RecoredDCP(fistResult, folderPath, "1_DCP_1");
                            OnMessage("第一段扫描DCP模式1结束", 1);

                            //DCP1_2-----使用默认脉冲+脉冲offset扫描
                            param_1.tON = param_1.tON + _Parameter.LIV_dcp_offset / 1E+6;
                            OnMessage("第一段扫描DCP模式2开始", 1);
                            var fistResult_DCP = PulseSweepDCP(param_1);
                            VoltData1 = fistResult_DCP.VoltData;
                            PdData1_DCP = fistResult_DCP.PdData;
                            MpdData1_DCP = fistResult_DCP.MpdData;
                            RecoredDCP(fistResult_DCP, folderPath, "1_DCP_2");
                            OnMessage("第一段扫描DCP模式2结束", 1);
                        }
                        else
                        {
                            //Logger("第一段扫开始");
                            //var fistResult = PulseSweep(param_1);
                            //VoltData1 = fistResult.VoltData;
                            //PdData1 = fistResult.PdData;
                            //MpdData1 = fistResult.MpdData;
                            //RecoredDCP(fistResult, folderPath, "1_Normal");
                            //OnMessage("第一段扫描结束",1);
                        }

                        #endregion

                    }
                    #endregion

                    #region 第二段小大于800mA_Mid
                    double start2 = _Parameter.LIV_segment1 / 1000;
                    if (_Parameter.LIV_BackPoint > 0)
                    {
                        if (_Parameter.LIV_segment1 / 1000 < sequence.Max())//如果分界点小于全局最大点才需要第二段扫描
                        {
                            if (FirstSweepPoints.Count > _Parameter.LIV_BackPoint)
                            {
                                start2 = FirstSweepPoints[FirstSweepPoints.Count - _Parameter.LIV_BackPoint];
                            }
                        }
                    }
                    double SS2 = _Parameter.LIV_segment2 / 1000;

                    List<double> SecondSweepPoints = sequence.Where(x => x > start2 && x <= _Parameter.LIV_segment2 / 1000).ToList();
                    SecondSweepPoints = new List<double>();
                    foreach (var item in sequence)
                    {
                        if (item > start2 && item <= SS2)
                        {
                            SecondSweepPoints.Add(item);
                        }
                    }
                    if (SecondSweepPoints.Count > 0)
                    {
                        #region 0.参数计算
                        tON = _Parameter.LIV_on2 / 1E+6;
                        tOFF = _Parameter.LIV_off2 / 1E+6;
                        measAperture = _Parameter.LIV_aperture2 / 1E+6;
                        measDelay = _Parameter.LIV_delay2 / 1E+6;
                        pdRange = _Parameter.LIV_pdrange2 / 1E+3;
                        sampleRate = Math.Round(1 / measAperture);
                        if (sampleRate > 1e6) sampleRate = 1e6;
                        if (sampleRate < 1e3) sampleRate = 1e3;
                        aperture_volt = _Parameter.LIV_digi_aperture2;
                        delay_volt = _Parameter.LIV_digi_delay2;
                        SweepParam param_2 = new SweepParam()
                        {
                            SweepCurrents = SecondSweepPoints,
                            LD = LD,
                            PD = PD,
                            MPD = MPD,
                            tOFF = tOFF,
                            tON = tON,
                            cVolt = StructConfig.Raman.LIV_COMP_Volt2,
                            CCOM = _Parameter.LIV_CCOM2,
                            RCOM = _Parameter.LIV_RCOM2,
                            RampMode = _Parameter.LIV_RampMode2,
                            enableCorr = _Parameter.LIV_EnableCorr,
                            measAperture = measAperture,
                            measDelay = measDelay,
                            pdRange = pdRange,
                            mpdRange = mpdRange,
                            sampleRate = sampleRate,
                            aperture_volt = aperture_volt,
                            delay_volt = delay_volt,
                        };
                        #endregion

                        #region 1.执行计算

                        if (_Parameter.LIV_enableDCP)
                        {
                            //DCP1_1-----使用默认脉冲扫描
                            OnMessage("第二段扫描DCP模式1开始", 1);
                            var fistResult = PulseSweepDCP(param_2);
                            VoltData2 = fistResult.VoltData;
                            PdData2 = fistResult.PdData;
                            MpdData2 = fistResult.MpdData;
                            RecoredDCP(fistResult, folderPath, "2_DCP_1");
                            OnMessage("第二段扫描DCP模式1结束", 1);

                            //DCP1_2-----使用默认脉冲+脉冲offset扫描
                            param_2.tON = param_2.tON + _Parameter.LIV_dcp_offset / 1E+6;
                            OnMessage("第二段扫描DCP模式2开始", 1);
                            var fistResult_DCP = PulseSweepDCP(param_2);
                            VoltData2 = fistResult_DCP.VoltData;
                            PdData2_DCP = fistResult_DCP.PdData;
                            MpdData2_DCP = fistResult_DCP.MpdData;
                            RecoredDCP(fistResult_DCP, folderPath, "2_DCP_2");
                            OnMessage("第二段扫描DCP模式2结束", 1);
                        }
                        else
                        {
                            //Logger("第一段扫开始");
                            //var fistResult = PulseSweep(param_2);
                            //VoltData2 = fistResult.VoltData;
                            //PdData2 = fistResult.PdData;
                            //MpdData2 = fistResult.MpdData;
                            //RecoredDCP(fistResult, folderPath, "2_Normal");
                            //OnMessage("第一段扫描结束",1);
                        }

                        #endregion

                    }
                    #endregion

                    #region 第三段Mid～Final
                    double SS3 = _Parameter.LIV_segment2 / 1000;
                    List<double> ThirdSweepPoints = sequence.Where(x => x > _Parameter.LIV_segment2 / 1000).ToList();
                    ThirdSweepPoints = new List<double>();
                    foreach (var item in sequence)
                    {
                        if (item > SS3)
                        {
                            ThirdSweepPoints.Add(item);
                        }
                    }

                    if (ThirdSweepPoints.Count > 0)
                    {
                        #region 0.参数设置

                        tON = _Parameter.LIV_on3 / 1E+6;
                        tOFF = _Parameter.LIV_off3 / 1E+6;
                        measAperture = _Parameter.LIV_aperture3 / 1E+6;
                        measDelay = _Parameter.LIV_delay3 / 1E+6;
                        pdRange = _Parameter.LIV_pdrange3 / 1E+3;
                        sampleRate = Math.Round(1 / measAperture);
                        if (sampleRate > 1e6) sampleRate = 1e6;
                        if (sampleRate < 1e3) sampleRate = 1e3;
                        aperture_volt = _Parameter.LIV_digi_aperture3;
                        delay_volt = _Parameter.LIV_digi_delay3;
                        SweepParam param_3 = new SweepParam()
                        {
                            SweepCurrents = SecondSweepPoints,
                            LD = LD,
                            PD = PD,
                            MPD = MPD,
                            tOFF = tOFF,
                            tON = tON,
                            cVolt = StructConfig.Raman.LIV_COMP_Volt3,
                            CCOM = _Parameter.LIV_CCOM3,
                            RCOM = _Parameter.LIV_RCOM3,
                            RampMode = _Parameter.LIV_RampMode3,
                            enableCorr = _Parameter.LIV_EnableCorr,
                            measAperture = measAperture,
                            measDelay = measDelay,
                            pdRange = pdRange,
                            mpdRange = mpdRange,
                            sampleRate = sampleRate,
                            aperture_volt = aperture_volt,
                            delay_volt = delay_volt,
                        };
                        #endregion

                        #region 1.执行扫描

                        if (_Parameter.LIV_enableDCP)
                        {
                            //DCP3_1-----使用默认脉冲扫描
                            Logger("第三段扫描DCP模式1开始");
                            var fistResult = PulseSweepDCP(param_3);
                            VoltData3 = fistResult.VoltData;
                            PdData3 = fistResult.PdData;
                            MpdData3 = fistResult.MpdData;
                            RecoredDCP(fistResult, folderPath, "3_DCP_1");
                            Logger("第三段扫描DCP模式1结束");

                            //DCP3_2-----使用默认脉冲+脉冲offset扫描
                            param_3.tON = param_3.tON + _Parameter.LIV_dcp_offset / 1E+6;
                            Logger("第三段扫描DCP模式2开始");
                            var fistResult_DCP = PulseSweepDCP(param_3);
                            VoltData3 = fistResult_DCP.VoltData;
                            PdData3_DCP = fistResult_DCP.PdData;
                            MpdData3_DCP = fistResult_DCP.MpdData;
                            RecoredDCP(fistResult_DCP, folderPath, "3_DCP_2");
                            Logger("第三段扫描DCP模式2结束");
                        }
                        else
                        {
                            Logger("第三段扫开始");
                            var fistResult = PulseSweep(param_3);
                            VoltData3 = fistResult.VoltData;
                            PdData3 = fistResult.PdData;
                            MpdData3 = fistResult.MpdData;
                            RecoredDCP(fistResult, folderPath, "3_Normal");
                            Logger("第一段扫描结束");
                        }
                        #endregion

                    }
                    #endregion

                    if (_Parameter.LIV_SplicingType == "Single")//单向拼接，只剔除第二段
                    {
                        if (VoltData2.Count > 0)
                        {
                            for (int remIndex = 0; remIndex < _Parameter.LIV_BackPoint - 1; remIndex++)
                            {
                                VoltData2.RemoveAt(0);
                                PdData2.RemoveAt(0);
                                MpdData2.RemoveAt(0);
                            }
                        }
                    }
                    else//双向拼接，剔除第{param.Index}段
                    {
                        int firstPoint = (int)Math.Floor((double)_Parameter.LIV_BackPoint / 2);
                        int lastPoint = _Parameter.LIV_BackPoint - firstPoint;

                        for (int remIndex = 0; remIndex < lastPoint; remIndex++)
                        {
                            if (VoltData2.Count > 0)
                            {
                                VoltData2.RemoveAt(0);
                                PdData2.RemoveAt(0);
                                MpdData2.RemoveAt(0);
                            }
                        }
                        for (int remIndex = 0; remIndex < firstPoint; remIndex++)
                        {
                            if (VoltData1.Count > 0)
                            {
                                VoltData1.RemoveAt(VoltData1.Count - 1);
                                PdData1.RemoveAt(PdData1.Count - 1);
                                MpdData1.RemoveAt(MpdData1.Count - 1);
                            }
                        }
                    }


                    _VoltData = VoltData1.Concat(VoltData2).ToList();
                    _PdData = PdData1.Concat(PdData2).ToList();
                    _MpdData = MpdData1.Concat(MpdData2).ToList();

                    //if (VoltData3.Count > 0)
                    //    VoltData3.RemoveAt(0);
                    //if (PdData3.Count > 0)
                    //    PdData3.RemoveAt(0);
                    //if (MpdData3.Count > 0)
                    //    MpdData3.RemoveAt(0);
                    _VoltData = _VoltData.Concat(VoltData3).ToList();
                    _PdData = _PdData.Concat(PdData3).ToList();
                    _MpdData = _MpdData.Concat(MpdData3).ToList();


                }
                else
                {
                    double SSS1 = _Parameter.LIV_segment1 / 1000;
                    List<double> FirstSweepPoints = sequence.Where(x => x <= SSS1).ToList();
                    tON = _Parameter.LIV_on1 / 1E+6;
                    tOFF = _Parameter.LIV_off1 / 1E+6;
                    measAperture = _Parameter.LIV_aperture1 / 1E+6;
                    measDelay = _Parameter.LIV_delay1 / 1E+6;
                    pdRange = _Parameter.LIV_pdrange1 / 1E+3;
                    aperture_volt = _Parameter.LIV_digi_aperture1;
                    delay_volt = _Parameter.LIV_digi_delay1;
                    SSS1 = FirstSweepPoints[FirstSweepPoints.Count - 6];
                    List<double> SecondSweepPoints = new List<double>();
                    if (sequence.Max() > _Parameter.LIV_segment1 / 1000)
                    {
                        SecondSweepPoints = sequence.Where(x => x >= SSS1).ToList();
                    }
                    if (SecondSweepPoints.Count == 0)
                    {
                        SecondSweepPoints.Add(0);
                        SecondSweepPoints.Add(0);
                    }

                    double tON2 = _Parameter.LIV_on2 / 1E+6;
                    double tOFF2 = _Parameter.LIV_off2 / 1E+6;
                    double measAperture2 = _Parameter.LIV_aperture2 / 1E+6;
                    double measDelay2 = _Parameter.LIV_delay2 / 1E+6;
                    double pdRange2 = _Parameter.LIV_pdrange2 / 1E+3;
                    double aperture_volt2 = _Parameter.LIV_digi_aperture2;
                    double delay_volt2 = _Parameter.LIV_digi_delay2;


                    PulseTest(false, LD, PD,MPD,
                        FirstSweepPoints.First(), FirstSweepPoints.Last(), FirstSweepPoints.Count,
                        tON, tOFF,
                        measDelay, measAperture,
                        delay_volt, aperture_volt,
                        _Parameter.LIV_CCOM1, _Parameter.LIV_RCOM1, _Parameter.LIV_RampMode,
                        _Parameter.LIV_COMP_Volt1,
                        _Parameter.LIV_EnableCorr,
                        SecondSweepPoints.First(), SecondSweepPoints.Last(), SecondSweepPoints.Count,
                        tON2, tOFF2,
                        measDelay2, measAperture2,
                        delay_volt2, aperture_volt,
                        _Parameter.LIV_CCOM2, _Parameter.LIV_RCOM2, _Parameter.LIV_RampMode2,
                        _Parameter.LIV_COMP_Volt2,
                        ref VoltData1, ref PdData1,ref MpdData1, ref VoltData2, ref PdData2,ref MpdData2, pdRange,mpdRange);

                    //数据处理
                    double pointV1 = VoltData1[VoltData1.Count - 4] * 0.8 + VoltData2[2] * 0.2;
                    double pointV2 = VoltData1[VoltData1.Count - 3] * 0.6 + VoltData2[3] * 0.4;
                    double pointV3 = VoltData1[VoltData1.Count - 2] * 0.4 + VoltData2[4] * 0.6;
                    double pointV4 = VoltData1[VoltData1.Count - 1] * 0.2 + VoltData2[5] * 0.8;

                    List<double> insert_V = new List<double>()
                    {
                        pointV1,pointV2,pointV3,pointV4
                    };

                    double pointP1 = PdData1[PdData1.Count - 4] * 0.8 + PdData2[2] * 0.2;
                    double pointP2 = PdData1[PdData1.Count - 3] * 0.6 + PdData2[3] * 0.4;
                    double pointP3 = PdData1[PdData1.Count - 2] * 0.4 + PdData2[4] * 0.6;
                    double pointP4 = PdData1[PdData1.Count - 1] * 0.2 + PdData2[5] * 0.8;
                    List<double> insert_P = new List<double>()
                    {
                        pointP1,pointP2,pointP3,pointP4
                    };

                    double pointMP1 = MpdData1[MpdData1.Count - 4] * 0.8 + MpdData2[2] * 0.2;
                    double pointMP2 = MpdData1[MpdData1.Count - 3] * 0.6 + MpdData2[3] * 0.4;
                    double pointMP3 = MpdData1[MpdData1.Count - 2] * 0.4 + MpdData2[4] * 0.6;
                    double pointMP4 = MpdData1[MpdData1.Count - 1] * 0.2 + MpdData2[5] * 0.8;
                    List<double> insert_MP = new List<double>()
                    {
                        pointMP1,pointMP2,pointMP3,pointMP4
                    };


                    if (VoltData1.Count > 0)
                    {
                        VoltData1.RemoveAt(VoltData1.Count - 1);
                        VoltData1.RemoveAt(VoltData1.Count - 1);
                        VoltData1.RemoveAt(VoltData1.Count - 1);
                        VoltData1.RemoveAt(VoltData1.Count - 1);
                    }
                    if (PdData1.Count > 0)
                    {
                        PdData1.RemoveAt(PdData1.Count - 1);
                        PdData1.RemoveAt(PdData1.Count - 1);
                        PdData1.RemoveAt(PdData1.Count - 1);
                        PdData1.RemoveAt(PdData1.Count - 1);
                    }
                    if (MpdData1.Count>0)
                    {
                        MpdData1.RemoveAt(MpdData1.Count - 1);
                        MpdData1.RemoveAt(MpdData1.Count - 1);
                        MpdData1.RemoveAt(MpdData1.Count - 1);
                        MpdData1.RemoveAt(MpdData1.Count - 1);
                    }

                    if (VoltData2.Count > 0)
                    {
                        VoltData2.RemoveAt(0);
                        VoltData2.RemoveAt(0);
                        VoltData2.RemoveAt(0);
                        VoltData2.RemoveAt(0);
                        VoltData2.RemoveAt(0);
                        VoltData2.RemoveAt(0);

                    }
                    if (PdData2.Count > 0)
                    {
                        PdData2.RemoveAt(0);
                        PdData2.RemoveAt(0);
                        PdData2.RemoveAt(0);
                        PdData2.RemoveAt(0);
                        PdData2.RemoveAt(0);
                        PdData2.RemoveAt(0);
                    }
                    if (MpdData2.Count > 0)
                    {
                        MpdData2.RemoveAt(0);
                        MpdData2.RemoveAt(0);
                        MpdData2.RemoveAt(0);
                        MpdData2.RemoveAt(0);
                        MpdData2.RemoveAt(0);
                        MpdData2.RemoveAt(0);
                    }

                    _VoltData = VoltData1.Concat(insert_V).ToList();
                    _VoltData = _VoltData.Concat(VoltData2).ToList();
                    _PdData = PdData1.Concat(insert_P).ToList();
                    _PdData = _PdData.Concat(PdData2).ToList();
                    _MpdData = MpdData1.Concat(insert_MP).ToList();
                    _MpdData = _MpdData.Concat(MpdData2).ToList();
                }
                System.Threading.Thread.Sleep(100);
            }

            ListVoltData.AddRange(_VoltData);
            ListPdData.AddRange(_PdData);
            ListMpdData.AddRange(_MpdData);
            VoltData = CalculateAverageByGroup(ListVoltData.ToArray(), OgrCount).ToList();
            PdData = CalculateAverageByGroup(ListPdData.ToArray(), OgrCount).ToList();
            MpdData = CalculateAverageByGroup(ListMpdData.ToArray(), OgrCount).ToList();

            swTotal.Stop();
            Logger($"结束LIV扫描,耗时：{swTotal.ElapsedMilliseconds}");

        }

        private void PulseTest(bool isCw, string LDSession, string PDSession,string MPDSession,
            double startCurrent1, double stopCurrent1, int Point1,
            double On1, double Off1,
            double Dmm_delay1, double Dmm_Aperture1,
            double Digitizer_Delay1, double Digitizer_Aperture1,
            int CCOM1, int RCOM1, string RampMode1,
            double cVolt1,
            bool EnableCorr1,
            double startCurrent2, double stopCurrent2, int Point2,
            double On2, double Off2,
            double Dmm_delay2, double Dmm_Aperture2,
            double Digitizer_Delay2, double Digitizer_Aperture2,
            int CCOM2, int RCOM2, string RampMode2,
            double cVolt2, 

            ref List<double> VoltData1, ref List<double> PdData1,ref List<double>MPDData1, 
            ref List<double> VoltData2, ref List<double> PdData2, ref List<double> MPDData2, 
            double pdRange=0.1, double mpdRange= 0.1)
        {
            SweepResult result = new SweepResult();
            int index = 0;
            SpikeSafeInfo spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[LDSession]);
        retry:
            result = new SweepResult();
            index++;
            if (index > 10)
            {
                return;
            }
            //第一段 LD
            if (On1 > Off1)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(0)}");
                EnableCorr1 = false;
            }
            string sweepShap = isCw ? "STAIRCASESWEEP" : "PULSEDSWEEP";
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP0:TRIG:SLOP POS");
            DicSMUVektrex[LDSession].SendScpiCommand($"SYST:REM:POL OPEN");
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:FUNC:SHAP {sweepShap}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);

            if (!isCw)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TON 0.001");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TOFF 0.009");
            }
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:OFFSET 0");
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP1:TRIG:SOUR INT");
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP1:TRIG:DEL 10");
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP1:TRIG:POL RISING");
            if (!isCw)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STAR 0.1");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STOP 0.1");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STEP 2");
            }
            else
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STAR 0.1");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STOP 0.1");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STEP 2");
            }

            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            if (isCw)
            {
                int cwOn1 = (int)(On1 * 1e3);
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:STA:SWE:TON {cwOn1}");
            }
            else
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TON {On1}");
            }
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            if (!isCw)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TOFF {Off1}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            }
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP1:RAMP {RampMode1}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CCOM {CCOM1}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:RCOM {RCOM1}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);

            //DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CCOM 2");
            //DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:RCOM 1");
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:VOLT {cVolt1}");
            string MODEL = stopCurrent1 > 0.8 ? "HIGH" : "LOW";
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:RANG {MODEL}");
            if (!isCw)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STAR {startCurrent1}");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STOP {stopCurrent1}");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STEP {Point1}");
            }
            else
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STAR {startCurrent1}");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STOP {stopCurrent1}");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STEP {Point1}");
            }

            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            //补偿
            #region set the pulse correctio
            SpikeSafeEnums.LoadImpedance loadImpedanceLI;
            Enum.TryParse(CCOM1.ToString(), out loadImpedanceLI);
            SpikeSafeEnums.RiseTime riseTime;
            Enum.TryParse(RCOM1.ToString(), out riseTime);
            if (EnableCorr1)
            {
                if (spikeSafeInfo.SupportsPulseWidthCorrection)
                {
                    double pulseWidthCorrection = Convert.ToDouble(PulseWidthCorrection.GetOptimumPulseWidthCorrection(
                        spikeSafeModelMaxCurrentAmps: 20,
                        setCurrentAmps: startCurrent1,
                        loadImpedance: loadImpedanceLI,
                        riseTime: riseTime));
                    OnMessage?.Invoke($"pulseWidthCorrection:{pulseWidthCorrection}", 1);

                    DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(pulseWidthCorrection)}");
                    ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
                }
            }
            else
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(0)}");
                EnableCorr1 = false;
            }
            #endregion

            //第一段 PD
            DicSMU[PDSession].Write("ABORt");
            DicSMU[PDSession].Write("DIG:FUNC 'CURRent'");

            double sampleRate1 = Math.Round(1 / Math.Round(Dmm_Aperture1, 6));
            if (sampleRate1 > 1000000)
            {
                sampleRate1 = 1000000;
            }
            DicSMU[PDSession].Write($"DIG:CURR:SRAT {sampleRate1}");
            DicSMU[PDSession].Write($"DIG:CURR:APER {Math.Round(Dmm_Aperture1, 6)}");
            DicSMU[PDSession].Write($"DIG:CURR:RANG {pdRange}");
            DicSMU[PDSession].Write("DIG:CURR:REL:STAT OFF");
            DicSMU[PDSession].Write("TRIG:LOAD 'Empty'");
            DicSMU[PDSession].Write("TRIG:BLOC:BUFF:CLE 1");
            DicSMU[PDSession].Write("TRIG:BLOC:WAIT 2, EXT, ENT");
            DicSMU[PDSession].Write(":TRIG:EXT:IN:EDGE RIS");
            DicSMU[PDSession].Write($"TRIG:BLOC:DEL:CONS 3, {Dmm_delay1}");
            DicSMU[PDSession].Write("TRIG:BLOC:DIG 4, 'defbuffer1', 1");
            DicSMU[PDSession].Write($"TRIG:BLOC:BRAN:COUN 5, {Point1}, 2");
            DicSMU[PDSession].Write("INIT");

            //第一段 MPD
            DicSMU[MPDSession].Write("ABORt");
            DicSMU[MPDSession].Write("DIG:FUNC 'CURRent'");
            DicSMU[MPDSession].Write($"DIG:CURR:SRAT {sampleRate1}");
            DicSMU[MPDSession].Write($"DIG:CURR:APER {Math.Round(Dmm_Aperture1, 6)}");
            DicSMU[MPDSession].Write($"DIG:CURR:RANG {mpdRange}");
            DicSMU[MPDSession].Write("DIG:CURR:REL:STAT OFF");
            DicSMU[MPDSession].Write("TRIG:LOAD 'Empty'");
            DicSMU[MPDSession].Write("TRIG:BLOC:BUFF:CLE 1");
            DicSMU[MPDSession].Write("TRIG:BLOC:WAIT 2, EXT, ENT");
            DicSMU[MPDSession].Write(":TRIG:EXT:IN:EDGE RIS");
            DicSMU[MPDSession].Write($"TRIG:BLOC:DEL:CONS 3, {Dmm_delay1}");
            DicSMU[MPDSession].Write("TRIG:BLOC:DIG 4, 'defbuffer1', 1");
            DicSMU[MPDSession].Write($"TRIG:BLOC:BRAN:COUN 5, {Point1}, 2");
            DicSMU[MPDSession].Write("INIT");


            //第一段 Volt
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT:ABOR");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:SAMP:MODE LINEAR");
            DicSMUVektrex[LDSession].SendScpiCommand($"VOLT1:APER {Digitizer_Aperture1}");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:RANG 10");
            DicSMUVektrex[LDSession].SendScpiCommand($"VOLT1:TRIG:COUN {Point1}");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:READ:COUN 1");
            DicSMUVektrex[LDSession].SendScpiCommand($"VOLT1:TRIG:DEL {Digitizer_Delay1}");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:TRIG:EDGE RISING");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:TRIG:SOUR HARDWARE");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:INIT");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            double estimatedCompleteTimeSeconds = 0;
            estimatedCompleteTimeSeconds = DigitizerDataFetch.GetNewVoltageDataEstimatedCompleteTime((int)Digitizer_Aperture1, 1, Point1, (int)Digitizer_Delay1);

            //第一段输出
            VektrexOpenOutput(LDSession);
            VektrexOpenOutput(LDSession);

            System.Threading.Thread.Sleep(200);
            bool isok = false;
            VektrexPulseTrig(LDSession, ref isok);
            VoltData1 = new List<double>();
            VektrexFetchVolt(LDSession, estimatedCompleteTimeSeconds, ref VoltData1);
            PdData1 = new List<double>();
            Dmm7510FetchCurrent(PDSession, "defbuffer1", ref PdData1);
            MPDData1 = new List<double>();
            Dmm7510FetchCurrent(MPDSession, "defbuffer1", ref MPDData1);

            VektrexCloseOutput(LDSession);
            if (VoltData1.Count != PdData1.Count || PdData1.Count!= MPDData1.Count)
            {
                OnMessage?.Invoke($"第一段第{index}次失败{VoltData1.Count} {PdData1.Count} {MPDData1.Count}", -1);

                goto retry;
            }
            if (stopCurrent2 == 0)
            {
                return;
            }
            string folder = "C:\\LIV\\Rawdata";
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            string file = $"C:\\LIV\\Rawdata\\{DateTime.Now.ToString("yyyy-MM-HH-mm-ss")}";
            if (!Directory.Exists(file))
            {
                Directory.CreateDirectory(file);
            }

            using (StreamWriter sw = new StreamWriter($"{file}\\1.csv", true))
            {
                string title = $"current,po,mpo,volt";
                sw.WriteLine(title);
                for (int i = 0; i < PdData1.Count; i++)
                {
                    double currt = startCurrent1 * 1000 + i * 35;
                    string res = $"{currt},{PdData1[i]},{MPDData1.Count},{VoltData1[i]}";
                    sw.WriteLine(res);
                }
            }
            //第二段LD
            if (On2 > Off2)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(0)}");
                EnableCorr1 = false;
            }
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP0:TRIG:SLOP POS");
            DicSMUVektrex[LDSession].SendScpiCommand($"SYST:REM:POL OPEN");
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:VOLT {cVolt2}");
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:RANG HIGH");
            if (isCw)
            {
                int cwOn2 = (int)(On2 * 1e3);
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TON {cwOn2}");
            }
            else
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TON {On2}");
            }
            if (!isCw)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TOFF {Off2}");
            }

            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP1:RAMP {RampMode2}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CCOM {CCOM2}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:RCOM {RCOM2}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);

            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STAR {startCurrent2}");
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STOP {stopCurrent2}");
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STEP {Point2}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            //补偿
            #region set the pulse correctio
            Enum.TryParse(CCOM2.ToString(), out loadImpedanceLI);
            Enum.TryParse(RCOM2.ToString(), out riseTime);
            if (EnableCorr1)
            {
                if (spikeSafeInfo.SupportsPulseWidthCorrection)
                {
                    double pulseWidthCorrection = Convert.ToDouble(PulseWidthCorrection.GetOptimumPulseWidthCorrection(
                        spikeSafeModelMaxCurrentAmps: 20,
                        setCurrentAmps: startCurrent2,
                        loadImpedance: loadImpedanceLI,
                        riseTime: riseTime));
                    OnMessage?.Invoke($"pulseWidthCorrection:{pulseWidthCorrection}", 1);

                    DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(pulseWidthCorrection)}");
                    ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
                }
            }

            #endregion

            //第二段PD
            double sampleRate2 = Math.Round(1 / Math.Round(Dmm_Aperture2, 6));
            if (sampleRate2 > 1000000)
            {
                sampleRate2 = 1000000;
            }
            DicSMU[PDSession].Write($"DIG:CURR:SRAT {sampleRate2}");
            DicSMU[PDSession].Write($"DIG:CURR:APER {Math.Round(Dmm_Aperture2, 6)}");
            DicSMU[PDSession].Write("TRIG:LOAD 'Empty'");
            DicSMU[PDSession].Write("TRIG:BLOC:BUFF:CLE 1");
            DicSMU[PDSession].Write("TRIG:BLOC:WAIT 2, EXT, ENT");
            DicSMU[PDSession].Write($"TRIG:BLOC:DEL:CONS 3, {Dmm_delay2}");
            DicSMU[PDSession].Write("TRIG:BLOC:DIG 4, 'defbuffer1', 1");
            DicSMU[PDSession].Write($"TRIG:BLOC:BRAN:COUN 5, {Point2}, 2");
            DicSMU[PDSession].Write("INIT");

            //第二段MPD
            DicSMU[MPDSession].Write($"DIG:CURR:SRAT {sampleRate2}");
            DicSMU[MPDSession].Write($"DIG:CURR:APER {Math.Round(Dmm_Aperture2, 6)}");
            DicSMU[MPDSession].Write("TRIG:LOAD 'Empty'");
            DicSMU[MPDSession].Write("TRIG:BLOC:BUFF:CLE 1");
            DicSMU[MPDSession].Write("TRIG:BLOC:WAIT 2, EXT, ENT");
            DicSMU[MPDSession].Write($"TRIG:BLOC:DEL:CONS 3, {Dmm_delay2}");
            DicSMU[MPDSession].Write("TRIG:BLOC:DIG 4, 'defbuffer1', 1");
            DicSMU[MPDSession].Write($"TRIG:BLOC:BRAN:COUN 5, {Point2}, 2");
            DicSMU[MPDSession].Write("INIT");

            //第二段 Volt
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT:ABOR");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:SAMP:MODE LINEAR");
            DicSMUVektrex[LDSession].SendScpiCommand($"VOLT1:APER {Digitizer_Aperture2}");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:RANG 10");
            DicSMUVektrex[LDSession].SendScpiCommand($"VOLT1:TRIG:COUN {Point2}");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:READ:COUN 1");
            DicSMUVektrex[LDSession].SendScpiCommand($"VOLT1:TRIG:DEL {Digitizer_Delay2}");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:TRIG:EDGE RISING");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:TRIG:SOUR HARDWARE");
            DicSMUVektrex[LDSession].SendScpiCommand("VOLT1:INIT");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            estimatedCompleteTimeSeconds = DigitizerDataFetch.GetNewVoltageDataEstimatedCompleteTime((int)Digitizer_Aperture1, 1, Point1, (int)Digitizer_Delay1);

            //第二段输出
            VektrexOpenOutput(LDSession);
            isok = false;
            VektrexPulseTrig(LDSession, ref isok);

            VoltData2 = new List<double>();
            VektrexFetchVolt(LDSession, estimatedCompleteTimeSeconds, ref VoltData2);
            PdData2 = new List<double>();
            Dmm7510FetchCurrent(PDSession, "defbuffer1", ref PdData2);
            MPDData2 = new List<double>();
            Dmm7510FetchCurrent(MPDSession, "defbuffer1", ref MPDData2);

            VektrexCloseOutput(LDSession);
            if (VoltData2.Count != PdData2.Count|| PdData2.Count!= MPDData2.Count)
            {
                OnMessage?.Invoke($"第二段第{index}次失败{VoltData2.Count} {PdData2.Count} {MPDData2.Count}", -1);

                goto retry;
            }
            using (StreamWriter sw = new StreamWriter($"{file}\\2.csv", true))
            {
                string title = $"current,po,mpo,volt";
                sw.WriteLine(title);
                for (int i = 0; i < PdData2.Count; i++)
                {
                    double currt = startCurrent2 * 1000 + i * 35;
                    string res = $"{currt},{PdData2[i]},{MPDData2[i]},{VoltData2[i]}";
                    sw.WriteLine(res);
                }
            }
        }

        private void PulseTestForFFP(bool isCw, string LDSession, double startCurrent1, double stopCurrent1, int Point1,
            double On1, double Off1, double cVolt1)
        {
            SweepResult result = new SweepResult();
            int index = 0;
            SpikeSafeInfo spikeSafeInfo = SpikeSafeInfoParser.Parse(DicSMUVektrex[LDSession]);
            result = new SweepResult();
            index++;
            if (index > 10)
            {
                return;
            }
            //第一段 LD
            if (On1 > Off1)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(0)}");
            }
            string sweepShap = isCw ? "STAIRCASESWEEP" : "PULSEDSWEEP";
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP0:TRIG:SLOP POS");
            DicSMUVektrex[LDSession].SendScpiCommand($"SYST:REM:POL OPEN");
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:FUNC:SHAP {sweepShap}");
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);

            if (!isCw)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TON 0.001");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TOFF 0.009");
            }
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:OFFSET 0");
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP1:TRIG:SOUR INT");
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP1:TRIG:DEL 10");
            DicSMUVektrex[LDSession].SendScpiCommand($"OUTP1:TRIG:POL RISING");
            if (!isCw)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STAR 0.1");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STOP 0.1");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STEP 2");
            }
            else
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STAR 0.1");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STOP 0.1");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STEP 2");
            }

            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            if (isCw)
            {
                int cwOn1 = (int)(On1 * 1e3);
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:STA:SWE:TON {cwOn1}");
            }
            else
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TON {On1}");
            }
            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            if (!isCw)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:TOFF {Off1}");
                ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            }
            //DicSMUVektrex[LDSession].SendScpiCommand($"OUTP1:RAMP {RampMode1}");
            //ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            //DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CCOM {CCOM1}");
            //ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            //DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:RCOM {RCOM1}");
            //ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            //DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CCOM 2");
            //DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:RCOM 1");
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:VOLT {cVolt1}");
            string MODEL = stopCurrent1 > 0.8 ? "HIGH" : "LOW";
            DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:RANG {MODEL}");
            if (!isCw)
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STAR {startCurrent1}");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STOP {stopCurrent1}");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STEP {Point1}");
            }
            else
            {
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STAR {startCurrent1}");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STOP {stopCurrent1}");
                DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:CURR:STA:SWE:STEP {Point1}");
            }

            ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            //补偿
            #region set the pulse correctio
            //SpikeSafeEnums.LoadImpedance loadImpedanceLI;
            //Enum.TryParse(CCOM1.ToString(), out loadImpedanceLI);
            //SpikeSafeEnums.RiseTime riseTime;
            //Enum.TryParse(RCOM1.ToString(), out riseTime);
            //if (EnableCorr1)
            //{
            //    if (spikeSafeInfo.SupportsPulseWidthCorrection)
            //    {
            //        double pulseWidthCorrection = Convert.ToDouble(PulseWidthCorrection.GetOptimumPulseWidthCorrection(
            //            spikeSafeModelMaxCurrentAmps: 20,
            //            setCurrentAmps: startCurrent1,
            //            loadImpedance: loadImpedanceLI,
            //            riseTime: riseTime));
            //        OnMessage?.Invoke($"pulseWidthCorrection:{pulseWidthCorrection}", 1);

            //        DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(pulseWidthCorrection)}");
            //        ReadAllEvents.LogAllEvents(DicSMUVektrex[LDSession]);
            //    }
            //}
            //else
            //{
            //    DicSMUVektrex[LDSession].SendScpiCommand($"SOUR1:PULS:CORR {Precision.GetPrecisePulseWidthCorrectionCommandArgument(0)}");
            //    EnableCorr1 = false;
            //}
            #endregion            
            //第一段输出
            VektrexOpenOutput(LDSession);
            System.Threading.Thread.Sleep(200);
            bool isok = false;
            VektrexPulseTrig(LDSession, ref isok,false);
        }
        void RecoredDCP(SweepResult result, string folderName, string fileName)
        {
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DCPData");
            string fullPath = Path.Combine(folderPath, folderName);
            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
            }
            if (result.PdData.Count != result.VoltData.Count)
            {
                result.VoltData = new double[result.PdData.Count].ToList();
            }
            string filePath = Path.Combine(fullPath, fileName + ".csv");
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                string title = "Index,Current(mA),PD(mW),MPD(mW),Volt(V)";
                sw.WriteLine(title);
                for (int i = 0; i < result.PdData.Count; i++)
                {
                    string msg = $"{i},{result.CurrentData[i]},{result.PdData[i]},{result.MpdData[i]},{result.VoltData[i]}";
                    sw.WriteLine(msg);
                }
            }
        }
        SweepResult PulseSweep(SweepParam param)
        {
            int index = 0;
            SweepResult result = new SweepResult();
            var VoltData1 = new List<double>();
            var PdData1 = new List<double>();
            var MpdData1 = new List<double>();
        Retry:
            result = new SweepResult();
            VoltData1 = new List<double>();
            PdData1 = new List<double>();
            MpdData1 = new List<double>();
            Stopwatch sw = new Stopwatch();
            index++;
            if (index > 10)
            {
                return result;
            }

            #region 1.LD加电配置

            VektrexSetPulseCurrentSweep(param.LD, param.tON, param.tOFF, param.SweepCurrents.First(), param.SweepCurrents.Last(), param.SweepCurrents.Count, param.cVolt, param.CCOM, param.RCOM, param.RampMode, param.enableCorr);
            Logger($"第{param.Index}段参数下载耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();
            VektrexOpenOutput(param.LD);
            Logger($"第{param.Index}段打开源输出耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();

            #endregion

            #region 2.PD测量配置

            Dmm7510SetSweep(param.PD, param.sampleRate, param.measAperture, param.measDelay, param.pdRange, param.SweepCurrents.Count, "defbuffer1");
            if (param.EnbaleMPD)
            {
                Dmm7510SetSweep(param.MPD, param.sampleRate, param.measAperture, param.measDelay, param.mpdRange, param.SweepCurrents.Count, "defbuffer1");
            }
            Logger($"第{param.Index}段PD,MPD参数下载耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();

            #endregion

            #region 3.电压测量配置
            double estimatedCompleteTimeSeconds = 0;
            VektrexSetMesVoltSweep(param.LD, param.aperture_volt, 10, param.SweepCurrents.Count, param.delay_volt, ref estimatedCompleteTimeSeconds);
            Logger($"第{param.Index}段Volt参数下载耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();

            #endregion

            #region 5.等待触发

            DicSMU[param.PD].Write($"INIT");
            if (param.EnbaleMPD)
            {
                DicSMU[param.MPD].Write($"INIT");
            }
            OnMessage?.Invoke("VektrexPulseTrig", 1);
            bool triggerOK = true;
            VektrexPulseTrig(param.LD, ref triggerOK);
            Logger($"第{param.Index}段进行触发并等待触发结束耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();

            #endregion

            #region 6.数据捕获
            VektrexFetchVolt(param.LD, estimatedCompleteTimeSeconds, ref VoltData1);

            if (VoltData1.Count != param.SweepCurrents.Count)
            {
                VektrexCloseOutput(param.LD);
                OnMessage?.Invoke($"VektrexFetchVolt {index} Fail:{VoltData1.Count}", -1);
                goto Retry;
            }

            OnMessage?.Invoke($"VektrexFetchVolt:{VoltData1.Count}", 1);
            Dmm7510FetchCurrent(param.PD, "defbuffer1", ref PdData1);

            if (PdData1.Count != param.SweepCurrents.Count)
            {
                VektrexCloseOutput(param.LD);
                OnMessage?.Invoke($"Dmm7510FetchCurrent {index} Fail:{PdData1.Count}", -1);
                goto Retry;
            }

            OnMessage?.Invoke($"Dmm7510FetchCurrent PD {PdData1.Count}", 1);
            MpdData1 = new double[PdData1.Count].ToList();
            double vCounts = VoltData1.Count;
            double pdCounts = PdData1.Count;
            double mpdCounts = PdData1.Count;
            if (param.EnbaleMPD)
            {
                Dmm7510FetchCurrent(param.MPD, "defbuffer1", ref MpdData1);
                OnMessage?.Invoke($"Dmm7510FetchCurrent MPD {MpdData1.Count}", 1);
                mpdCounts = MpdData1.Count;
                if (mpdCounts != param.SweepCurrents.Count)
                {
                    VektrexCloseOutput(param.LD);
                    OnMessage?.Invoke($"Dmm7510FetchCurrent MPD {index} Fail:{PdData1.Count}", -1);
                    goto Retry;
                }
            }

            #endregion
            Logger($"第{param.Index}段扫描触发和数据获取耗时{sw.ElapsedMilliseconds}");
            sw.Restart();

            VektrexCloseOutput(param.LD);

            result.CurrentData = param.SweepCurrents;
            result.VoltData = VoltData1;
            result.PdData = PdData1;
            result.MpdData = MpdData1;

            return result;
        }
        SweepResult PulseSweepDCP(SweepParam param)
        {
            //PD默认使用最大采集速率，1us采集一个点,默认测量延时为0，测量孔径时间默认为每个触发的采集点数

            param.sampleRate = 1e6;
            param.measDelay = 0;
            int PDPoints = (int)Math.Truncate(param.measAperture * 1e6);//1us采集一个点

            SweepResult result = new SweepResult();
            var VoltData1 = new List<double>();
            var PdData1 = new List<double>();
            var MpdData1 = new List<double>();

            Stopwatch sw = new Stopwatch();
            #region 1.LD加电配置

            VektrexSetPulseCurrentSweep(param.LD, param.tON, param.tOFF, param.SweepCurrents.First(), param.SweepCurrents.Last(), param.SweepCurrents.Count, param.cVolt, param.CCOM, param.RCOM, param.RampMode, param.enableCorr);
            Logger($"第{param.Index}段参数下载耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();
            VektrexOpenOutput(param.LD);
            Logger($"第{param.Index}段打开源输出耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();

            #endregion

            #region 2.PD测量配置

            Dmm7510SetSweep_DCP(param.PD, param.pdRange, param.SweepCurrents.Count, PDPoints, "defbuffer1");
            if (param.EnbaleMPD)
            {
                Dmm7510SetSweep_DCP(param.MPD, param.mpdRange, param.SweepCurrents.Count, PDPoints, "defbuffer1");
            }
            Logger($"第{param.Index}段PD,MPD参数下载耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();

            #endregion

            #region 3.电压测量配置
            double estimatedCompleteTimeSeconds = 0;
            VektrexSetMesVoltSweep(param.LD, param.aperture_volt, 10, param.SweepCurrents.Count, param.delay_volt, ref estimatedCompleteTimeSeconds);
            Logger($"第{param.Index}段Volt参数下载耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();

            #endregion

            #region 5.等待触发

            DicSMU[param.PD].Write($"INIT");
            if (param.EnbaleMPD)
            {
                DicSMU[param.MPD].Write($"INIT");
            }
            OnMessage?.Invoke("VektrexPulseTrig", 1);
            bool triggerOK = true;
            VektrexPulseTrig(param.LD, ref triggerOK);
            Logger($"第{param.Index}段进行触发并等待触发结束耗时：{sw.ElapsedMilliseconds}");
            sw.Restart();

            #endregion

            #region 6.数据捕获
            VektrexFetchVolt(param.LD, estimatedCompleteTimeSeconds, ref VoltData1);
            OnMessage?.Invoke($"VektrexFetchVolt:{VoltData1.Count}", 1);
            Dmm7510FetchCurrent(param.PD, "defbuffer1", ref PdData1);
            OnMessage?.Invoke($"Dmm7510FetchCurrent PD {PdData1.Count}", 1);
            MpdData1 = new double[PdData1.Count].ToList();
            double vCounts = VoltData1.Count;
            double pdCounts = PdData1.Count;
            double mpdCounts = PdData1.Count;
            if (param.EnbaleMPD)
            {
                Dmm7510FetchCurrent(param.MPD, "defbuffer1", ref MpdData1);
                OnMessage?.Invoke($"Dmm7510FetchCurrent MPD {MpdData1.Count}", 1);
                mpdCounts = MpdData1.Count;
            }

            #endregion
            Logger($"第{param.Index}段扫描触发和数据获取耗时{sw.ElapsedMilliseconds}");
            sw.Restart();

            VektrexCloseOutput(param.LD);

            result.CurrentData = param.SweepCurrents.SelectMany(x => Enumerable.Repeat(x, PDPoints)).ToList(); ;
            result.VoltData = VoltData1.SelectMany(x => Enumerable.Repeat(x, PDPoints)).ToList();
            result.PdData = PdData1;
            result.MpdData = MpdData1;

            return result;
        }

        public class SweepResult
        {
            public SweepResult()
            {
                CurrentData = new List<double>();
                VoltData = new List<double>();
                PdData = new List<double>();
                MpdData = new List<double>();
            }
            public List<double> CurrentData { get; set; }
            public List<double> VoltData { get; set; }
            public List<double> PdData { get; set; }
            public List<double> MpdData { get; set; }
        }
        public class SweepParam
        {
            public SweepParam() { }
            public int Index { get; set; }
            public List<double> SweepCurrents { get; set; }
            public string LD { get; set; }
            public string PD { get; set; }
            public bool EnbaleMPD { get; set; }
            public string MPD { get; set; }

            public double tON { get; set; }
            public double tOFF { get; set; }
            public double cVolt { get; set; }
            public int CCOM { get; set; }
            public int RCOM { get; set; }
            public string RampMode { get; set; }
            public bool enableCorr { get; set; }
            public double measAperture { get; set; }
            public double measDelay { get; set; }
            public double pdRange { get; set; }
            public double mpdRange { get; set; }

            public double sampleRate { get; set; }
            public double aperture_volt { get; set; }
            public double delay_volt { get; set; }


        }

        void DCP_PulseSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false)
        {
            Logger("开始LIV扫描。");
            Stopwatch swTotal = new Stopwatch();
            swTotal.Start();
            Stopwatch sw1 = new Stopwatch();

            bool isEnableMPD = false;//禁用MPD触发
            VoltData = new List<double>();
            EACurData = new List<double>();
            PdData = new List<double>();
            MpdData = new List<double>();
            CurrentData = new List<double>();

            var VoltData1 = new List<double>();
            var EACurData1 = new List<double>();
            var PdData1 = new List<double>();
            var MpdData1 = new List<double>();

            var VoltData2 = new List<double>();
            var EACurData2 = new List<double>();
            var PdData2 = new List<double>();
            var MpdData2 = new List<double>();

            var VoltData3 = new List<double>();
            var EACurData3 = new List<double>();
            var PdData3 = new List<double>();
            var MpdData3 = new List<double>();

            int OgrCount = 0;
            int testCount = StructConfig.TestCount;
            List<double> sequence = new List<double>();
            StringBuilder sbStrs = new StringBuilder();

            try
            {
                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                int thirdChannel = 0;
                thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
            }
            catch (Exception ex)
            {

            }

            var LDSession = SMUVektrexConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            var PDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            var MPDSession = new SingleSMUNConfig();

            string LD = string.Empty;
            string PD = string.Empty;
            string MPD = string.Empty;
            if (isEnableMPD)
            {
                MPDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (LDSession == null || PDSession == null || MPDSession == null)
                    return;
                MPD = MPDSession.IpString;
            }
            else
            {
                if (LDSession == null || PDSession == null)
                    return;
            }

            LD = LDSession.IpString;
            PD = PDSession.IpString;

            #region 1.参数配置
            RamanParameter _Parameter = StructConfig.Raman;
            int SweepPoint = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
            OgrCount = SweepPoint;

            for (int i = 0; i < SweepPoint; i++)
            {
                CurrentData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                sequence.Add((StructConfig.StartCureent + StructConfig.StepCurrent * i) / 1000);
                EACurData.Add(0);

            }
            if (StructConfig.IsList)
            {
                if (File.Exists(StructConfig.ListPath))
                {

                    sequence.Clear();
                    try
                    {
                        string[] readData = System.IO.File.ReadAllLines(StructConfig.ListPath);
                        for (int n = 0; n < StructConfig.TestCount; n++)
                        {
                            OgrCount = 0;
                            for (int i = 0; i < readData.Length; i++)
                            {
                                sequence.Add(Convert.ToDouble(readData[i]) / 1000);
                                OgrCount = OgrCount + 1;
                            }
                        }
                    }
                    catch
                    { }
                    SweepPoint = sequence.Count;
                }
            }

            double cStart = StructConfig.StartCureent / 1000;//A
            double cStop = StructConfig.StopCurrent / 1000;
            double sourceRangeV = StructConfig.MasterSensRange;

            double pdRange = StructConfig.FrontPdRange / 1000;
            double mpdRange = StructConfig.RearPdRange / 1000;


            double tON = StructConfig.PulseOnTime / 1000;//s
            if (tON < 1E-5)
            {
                tON = 1E-5;
            }
            double tOFF = StructConfig.PulseOffTime / 1000;
            if ((tOFF + tON) <= 0.000301)
            {
                tOFF = 0.000301 - tON;
            }
            double measDelay = StructConfig.SourceDelay / 1000;
            double measAperture = StructConfig.SourceNPLC / 1000;
            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;

            double delay = 10;//上升沿最佳
            double aperture = 4;
            if (tON > 1e-4)
            {
                delay = 10;
                aperture = tON * 1E6 * 0.5;
            }
            #endregion


            List<double> _VoltData = new List<double>();
            List<double> _PdData = new List<double>();
            List<double> _MpdData = new List<double>();
            List<double> ListVoltData = new List<double>();
            List<double> ListPdData = new List<double>();
            List<double> ListMpdData = new List<double>();
        }


        private double[] CalculateAverageByGroup(double[] array, int n)
        {
            return array.Select((value, index) => new { value, index })
                        .GroupBy(x => x.index / n, x => x.value)
                        .SelectMany(g => g.Select((v, i) => new { v, i }))
                        .GroupBy(x => x.i, x => x.v)
                        .Select(g => g.Average())
                        .ToArray();
        }

        #endregion

        #region 3.FFP扫描
        public void StartFFPSweepDC(SweepCurrentStruct StructConfig, double FixValue, int SweepPoint)
        {
            var MasterSession = SMUVektrexConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            if (MasterSession == null || SlaveSession == null)
                return;
            var LD = MasterSession.IpString;
            var PD = SlaveSession.IpString;

            #region 1.PD测量配置
            double measDelay = StructConfig.SourceDelay / 1000;
            double measAperture = StructConfig.SourceNPLC / 1000;
            double sampleRate = Math.Round(1 / measAperture);
            int bufferIndex = StructConfig.BufferIndex < 1 ? 1 : StructConfig.BufferIndex;
            string bufferI = $"defbuffer{bufferIndex}";
            double rangeDMM1 = StructConfig.FrontPdRange / 1000;

            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;
            int retryIndex = 0;
            retryIndex++;
            Dmm7510SetSweep(PD, sampleRate, measAperture, measDelay, rangeDMM1, SweepPoint, bufferI);
            DicSMU[PD].Write($"INIT");
            #endregion

            double tON = StructConfig.PulseOnTime / 1000;
            double tOFF = StructConfig.PulseOffTime / 1000;
            double cStart = FixValue / 1000;

            PulseTestForFFP(true, LD, cStart, cStart, SweepPoint, tON, tOFF, 10);


        }
        public void StartFFPSweepPulse(SweepCurrentStruct StructConfig, double FixValue, int SweepPoint)
        {
            var MasterSession = SMUVektrexConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            if (MasterSession == null || SlaveSession == null)
                return;
            var LD = MasterSession.IpString;
            var PD = SlaveSession.IpString;

            #region 1.PD测量配置
            double measDelay = StructConfig.SourceDelay / 1000;
            double measAperture = StructConfig.SourceNPLC / 1000;
            double sampleRate = Math.Round(1 / measAperture);
            int bufferIndex = StructConfig.BufferIndex < 1 ? 1 : StructConfig.BufferIndex;
            string bufferI = $"defbuffer{bufferIndex}";
            double rangeDMM1 = StructConfig.FrontPdRange / 1000;

            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;
            int retryIndex = 0;
            retryIndex++;
            Dmm7510SetSweep(PD, sampleRate, measAperture, measDelay, rangeDMM1, SweepPoint, bufferI);
            DicSMU[PD].Write($"INIT");
            #endregion

            #region 2.LD扫描配置
            double tON = StructConfig.PulseOnTime / 1000;
            double tOFF = StructConfig.PulseOffTime / 1000;
            double cStart = FixValue / 1000;

            PulseTestForFFP(false, LD, cStart, cStart, SweepPoint, tON, tOFF, 10);
          
            #endregion
        }
        public void FetchFFPData(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData)
        {

            var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            if (SlaveSession == null)
                return;
            var Session2 = SlaveSession.IpString;
            int subNode1 = Convert.ToInt32(SlaveSession.Channel);
            if (StructConfig.BufferIndex < 1)
            {
                StructConfig.BufferIndex = 1;
            }
            string bufferI = $"defbuffer{StructConfig.BufferIndex}";
            Dmm7510FetchCurrent(Session2, bufferI, ref PdData);
            PdData = PdData.Select(x => x * 1000).ToList();

        }
        #endregion

        #region 4.Vr扫描

        public double LMTReverseVolt(string resourceName, double startV, double stepV, double rev_Bias_Max, double limitI, double rangeV, double vr_dc_lim, int delay, ref List<string> rawCurrent, ref List<string> rawVoltage)
        {
            var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == resourceName);
            int Channel = 0;
            string IP = "";
            double reverseVolt = 0;

            if (thirdSession3022 != null)
            {
                Channel = Convert.ToInt16(thirdSession3022.Channel);
                IP = thirdSession3022.IpString;

                for (double volt = startV; volt < rev_Bias_Max; volt += stepV)//跳出循环条件3：加电目标值大于rev_Bias_Max 退出循环
                {
                    reverseVolt = volt;
                    DicSMU3022F[IP].ConfigSourceMode(Channel, Function.VOLT);
                    DicSMU3022F[IP].ConfigFunctionShape(Channel, FunctionShape.DC);
                    DicSMU3022F[IP].ConfigSyncModeEnable(Channel, 0);
                    DicSMU3022F[IP].ConfigNPLC(Channel, 1);
                    DicSMU3022F[IP].ConfigCurrOperateMode(Channel, SourceMode.FIX);
                    DicSMU3022F[IP].ConfigVoltageRange(Channel, (double)6);
                    DicSMU3022F[IP].ConfigCurrentRange(Channel, (double)limitI / 1000);
                    DicSMU3022F[IP].ConfigSourceCurrentClampAmplitude(Channel, limitI / 1000);
                    DicSMU3022F[IP].ConfigSourceVoltageAmplitude(Channel, volt);
                    DicSMU3022F[IP].ConfigSourceOutputFunction(Channel, 1);
                    System.Threading.Thread.Sleep(delay);
                    double RealCurrent = DicSMU3022F[IP].FetchSenseCurrent(Channel);
                    double RealVolt = DicSMU3022F[IP].FetchSenseCurrent(Channel);
                    reverseVolt = RealVolt;
                    //跳出循环条件1：如果( DUT加电V值-DUT测量V值 )的绝对值大于0.5V 退出循环
                    if (Math.Abs(volt - RealVolt) > 0.5)
                    {
                        break;
                    }
                    //跳出循环条件2：回读电压绝对值小于Vr_dc_lim 退出循环
                    if (Math.Abs(RealVolt) < vr_dc_lim)
                    {
                        break;
                    }

                }
                //下电
                DicSMU3022F[IP].ConfigSourceOutputFunction(Channel, 0);
            }
            return reverseVolt;

        }

        #endregion

        public double SetLevVoltLev(string resourceName, string ChannelName, double VoltLev, int WaitTime)
        {
            throw new NotImplementedException();
        }
        public void SMUCommonSetting()
        {
            //throw new NotImplementedException();
        }

        public void SOAPulseSweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void SOASweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false)
        {
            throw new NotImplementedException();
        }

        public void SOASweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void SOASweepWithAllByCur(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double LDCur, double EAVolt, double PdVolt, double MpdVolt, bool IsEAEnable = false)
        {
            throw new NotImplementedException();
        }

        public void SOASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false)
        {
            throw new NotImplementedException();
        }

        public void SOASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void StartDCStepSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage)
        {
            throw new NotImplementedException();
        }

        public void StartDCSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            throw new NotImplementedException();
        }

        public void StartDCSweepSingle(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            throw new NotImplementedException();
        }

        public void StartDCSweepWithSOA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, ref List<double> SOACurrentData, double SOAVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            throw new NotImplementedException();
        }

        public void StartPulseSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd)
        {
            throw new NotImplementedException();
        }

        public void StartPulseSweepSingle(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            throw new NotImplementedException();
        }

        public void StartSOASweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            throw new NotImplementedException();
        }

        public void StartVolt(string resourceName, string ChannelName, double VoltLev, double CurrentRange = 1000, double VoltRange = 10, double CurrentClamp = 1000, double Nplc = 1)
        {
            throw new NotImplementedException();
        }

        public object Get3022F()
        {
            throw new NotImplementedException();
        }

        public void Set3022F(object value)
        {
            DicSMU3022F = (Dictionary<string, SMUApi>)value;
        }

        public void LIVVoltSweepWithEA(SweepVoltStruct StructConfig, double MPDBias, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData)
        {
            throw new NotImplementedException();
        }

        public class Parameter
        {
            public double LIV_pdrange1 { get; set; }
            public double LIV_on1 { get; set; }
            public double LIV_off1 { get; set; }
            public double LIV_delay1 { get; set; }
            public double LIV_aperture1 { get; set; }
            public double LIV_digi_delay1 { get; set; }
            public double LIV_digi_aperture1 { get; set; }
            public double LIV_segment1 { get; set; }
            public int LIV_CCOM1 { get; set; }
            public int LIV_RCOM1 { get; set; }

            public double LIV_pdrange2 { get; set; }
            public double LIV_on2 { get; set; }
            public double LIV_off2 { get; set; }
            public double LIV_delay2 { get; set; }
            public double LIV_aperture2 { get; set; }
            public double LIV_digi_delay2 { get; set; }
            public double LIV_digi_aperture2 { get; set; }
            public double LIV_segment2 { get; set; }
            public int LIV_CCOM2 { get; set; }
            public int LIV_RCOM2 { get; set; }

            public double LIV_pdrange3 { get; set; }
            public double LIV_on3 { get; set; }
            public double LIV_off3 { get; set; }
            public double LIV_delay3 { get; set; }
            public double LIV_aperture3 { get; set; }
            public double LIV_digi_delay3 { get; set; }
            public double LIV_digi_aperture3 { get; set; }
            public int LIV_CCOM3 { get; set; }
            public int LIV_RCOM3 { get; set; }

        }

    }

}
