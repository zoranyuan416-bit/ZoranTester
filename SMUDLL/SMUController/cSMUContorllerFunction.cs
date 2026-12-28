
using stelightStdSMUApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IStelightSMU
{

    public class SweepCurrentStruct
    {
        [Category("01.扫描参数设置")]
        [DisplayName("04.前光pd的Range(mA)")]
        public double FrontPdRange { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("05.后光pd的Range(mA)")]
        public double RearPdRange { set; get; }
        public double StartCureent { set; get; }
        public double StepCurrent { set; get; }
        public double StopCurrent { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("06.Ld的Range(mA)")]
        public double MasterCurrentRange { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("07.测量电压的Range(V)")]
        public double MasterSensRange { set; get; }
        public string MasterSessionName { set; get; }
        public string SlaverSessionName { set; get; }
        public string SecondSlaverSessionName { set; get; }

        public string ThirdSlaverSessionName { set; get; }
        public string FourthSlaverSessionName { set; get; }


        [Category("01.扫描参数设置")]
        [DisplayName("08.源测量NPLC时间(us)")]
        public double SourceNPLC { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("09.前光测量PdNPLC时间(us)")]
        public double Pd1NPLC { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("10.背光测量PdNPLC时间(us)")]
        public double Pd2NPLC { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("11.脉冲扫描的低电平时间(us)")]
        public double PulseOffTime { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("12.脉冲扫描的高电平时间(us)")]
        public double PulseOnTime { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("13.源souceDelay时间(us)")]
        public double SourceDelay { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("14.前光SourceDelay时间(us)")]
        public double Pd1SourceDelay { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("15.后光SourceDelay时间(us)")]
        public double Pd2SourceDelay { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("16.扫描模式 true list false swe")]
        public bool IsList { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("17.list 文件路径 ")]
        public string ListPath { set; get; }

        public int SenseMode { set; get; }
    }
    public class cSMUContorllerFunction
    {
        public bool IsDryRun = true;
        public string DemoFile = System.Windows.Forms.Application.StartupPath + "\\TestDemo.csv";
        private double[] _Mastersequence { get; set; }
        public static SMUConfigCollection SMUConfig = new SMUConfigCollection();
        public static Dictionary<string, stelightStdSMUApi.StelightSMUApi> DicSMU = new Dictionary<string, stelightStdSMUApi.StelightSMUApi>();
        private static bool IsInitial = false;

        public static string SmuConfigPath = @"C:\LIV\Config";
        public void InitialSMU()
        {
            //    DicSMU.Clear();
            SMUConfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(SmuConfigPath + "\\SMUConfig.xml", SMUConfig.GetType());

            if (IsInitial == true) return;
            DicSMU.Clear();
            SMUConfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(SmuConfigPath + "\\SMUConfig.xml", SMUConfig.GetType());

            for (int i = 0; i < SMUConfig.SMU.Count; i++)
            {
                if (DicSMU.ContainsKey(SMUConfig.SMU[i].IpString) == false)
                {
                    try
                    {

                        stelightStdSMUApi.StelightSMUApi tmp = new stelightStdSMUApi.StelightSMUApi(SMUConfig.SMU[i].IpString);
                        string IDN1 = tmp.Identification();
                        DicSMU.Add(SMUConfig.SMU[i].IpString, tmp);

                    }
                    catch
                    { }
                }
            }
            IsInitial = true;
        }

        private static object lockObj = new object();

        private void RecordLog(string Msg)
        {
            return;
            StackFrame frame = new StackFrame(2);       //偏移一个函数位,也即是获取当前函数的前一个调用函数
            MethodBase method = frame.GetMethod();
            Msg = Msg.Trim();

            Task.Run(new Action(() =>
            {
                try
                {
                    lock (lockObj)
                    {
                        Msg = (method.Name + ">>" + Msg);
                        System.IO.Directory.CreateDirectory(Application.StartupPath + "\\SMULOG\\");
                        var path = Application.StartupPath + "\\SMULOG\\" + DateTime.Now.ToString("yyyy-MM-dd") + ".log";
                        if (!System.IO.File.Exists(path)) System.IO.File.Create(path);

                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(path, true))
                        {
                            sw.Write(Msg + Environment.NewLine);
                            sw.Close();
                        }

                    }
                }
                catch (Exception ex)
                {
                }
            }));

        }
        public void Mastersequence(SweepCurrentStruct StructConfig)
        {
            double StartCurrent = StructConfig.StartCureent / 1000;
            double EndCurrent = StructConfig.StopCurrent / 1000;
            double StepCurrnt = StructConfig.StepCurrent / 1000;
            int Points = (int)((EndCurrent - StartCurrent) / StepCurrnt) + 1;
            double[] sequence = new double[Points];
            for (int ii = 0; ii < Points; ii++)
            {
                sequence[ii] = StartCurrent + StepCurrnt * ii;
            }
            _Mastersequence = sequence;
        }

        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData,
ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData,
double EAVolt, double PdVolt, double MpdVolt)
        {
            double startCur = StructConfig.StartCureent;
            double endCur = StructConfig.StopCurrent;
            double stepCur = StructConfig.StepCurrent;
            int points = (int)Math.Abs(Math.Round((startCur - endCur) / stepCur)) + 1;
            double[] sequence = new double[points];
            for (int ii = 0; ii < points; ii++)
            {
                sequence[ii] = startCur + stepCur * ii;
                CurrentData.Add(startCur + stepCur * ii);
            }

            //Master
            int firstChannel = 0;
            int thirdChannel = 0;
            int secondChannel = 0;
            int fourthChannel = 0;
            //LD
            var firstSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            //PD
            var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            //EA
            var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            //MPD
            var fourthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);

            if (firstSession == null || thirdSession == null)
                return;

            List<SingleSMUNConfig> smuList = new List<SingleSMUNConfig>();
            smuList.Add(firstSession);
            smuList.Add(secondSession);
            smuList.Add(thirdSession);
            smuList.Add(fourthSession);
            //EA
            if (DicSMU.ContainsKey(thirdSession.IpString))
            {
                thirdChannel = Convert.ToInt16(thirdSession.Channel);
                DicSMU[thirdSession.IpString].configSourceSync(thirdChannel, false);
                DicSMU[thirdSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[thirdSession.IpString].ConfigInternalSyncMode(thirdChannel, SyncMode.MAST);
                DicSMU[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                DicSMU[thirdSession.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                DicSMU[thirdSession.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                DicSMU[thirdSession.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.PULS);
                DicSMU[thirdSession.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[thirdSession.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                DicSMU[thirdSession.IpString].ConfigSenseMode(thirdChannel, 1);

                double voltRange = VoltOutRange(EAVolt * 1000);
                DicSMU[thirdSession.IpString].ConfigVoltageRange(thirdChannel, voltRange);
                DicSMU[thirdSession.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, voltRange);
                DicSMU[thirdSession.IpString].ConfigCurrentRange(thirdChannel, voltRange);
                DicSMU[thirdSession.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, 1);

                DicSMU[thirdSession.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, EAVolt);
                DicSMU[thirdSession.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, 0);
                DicSMU[thirdSession.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, EAVolt);
                DicSMU[thirdSession.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, 0);
                DicSMU[thirdSession.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                DicSMU[thirdSession.IpString].ConfigSweepPoint(thirdChannel, points);
                DicSMU[thirdSession.IpString].ConfigTrigCount(thirdChannel, points);

                DicSMU[thirdSession.IpString].ConfigPulseWidth(thirdChannel, StructConfig.PulseOnTime / 1000);
                DicSMU[thirdSession.IpString].ConfigPulseDelay(thirdChannel, StructConfig.PulseOffTime / 1000);
                DicSMU[thirdSession.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[thirdSession.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);
            }
            //MPD
            if (DicSMU.ContainsKey(fourthSession.IpString))
            {
                fourthChannel = Convert.ToInt16(fourthSession.Channel);
                DicSMU[fourthSession.IpString].configSourceSync(fourthChannel, false);
                DicSMU[fourthSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[fourthSession.IpString].ConfigInternalSyncMode(fourthChannel, SyncMode.SLAV);
                DicSMU[fourthSession.IpString].ConfigSyncModeEnable(fourthChannel, 1);

                DicSMU[fourthSession.IpString].ConfigVoltOperateMode(fourthChannel, SourceMode.SWE);
                DicSMU[fourthSession.IpString].ConfigSweepSpacing(fourthChannel, SpacMode.LIN);
                DicSMU[fourthSession.IpString].ConfigFunctionShape(fourthChannel, FunctionShape.PULS);
                DicSMU[fourthSession.IpString].ConfigSourceTransSpeed(fourthChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[fourthSession.IpString].ConfigSourceMode(fourthChannel, Function.VOLT);
                DicSMU[fourthSession.IpString].ConfigSenseMode(fourthChannel, 1);

                DicSMU[fourthSession.IpString].ConfigVoltageRange(fourthChannel, 10);
                DicSMU[fourthSession.IpString].ConfigCurrentRange(fourthChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[fourthSession.IpString].ConfigSourceCurrentClampAmplitude(fourthChannel, StructConfig.FrontPdRange / 1000);

                DicSMU[fourthSession.IpString].ConfigSweepStart(fourthChannel, Function.VOLT, MpdVolt);
                DicSMU[fourthSession.IpString].ConfigSweepStep(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepStop(fourthChannel, Function.VOLT, MpdVolt);
                DicSMU[fourthSession.IpString].ConfigSweepInitial(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepFinal(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepPoint(fourthChannel, points);
                DicSMU[fourthSession.IpString].ConfigTrigCount(fourthChannel, points);
                DicSMU[fourthSession.IpString].ConfigPulseWidth(fourthChannel, StructConfig.PulseOnTime / 1000);
                DicSMU[fourthSession.IpString].ConfigPulseDelay(fourthChannel, StructConfig.PulseOffTime / 1000);
                DicSMU[fourthSession.IpString].ConfigNPLC(fourthChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[fourthSession.IpString].ConfigSourceDelay(fourthChannel, (double)StructConfig.Pd1SourceDelay / 1000);
            }
            //PD
            if (DicSMU.ContainsKey(secondSession.IpString))
            {
                secondChannel = Convert.ToInt16(secondSession.Channel);
                DicSMU[secondSession.IpString].configSourceSync(secondChannel, false);
                DicSMU[secondSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                DicSMU[secondSession.IpString].ConfigInternalSyncMode(secondChannel, SyncMode.SLAV);
                DicSMU[secondSession.IpString].ConfigSyncModeEnable(secondChannel, 1);

                DicSMU[secondSession.IpString].ConfigVoltOperateMode(secondChannel, SourceMode.SWE);
                DicSMU[secondSession.IpString].ConfigSweepSpacing(secondChannel, SpacMode.LIN);
                DicSMU[secondSession.IpString].ConfigFunctionShape(secondChannel, FunctionShape.PULS);
                DicSMU[secondSession.IpString].ConfigSourceTransSpeed(secondChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[secondSession.IpString].ConfigSourceMode(secondChannel, Function.VOLT);
                DicSMU[secondSession.IpString].ConfigSenseMode(secondChannel, 1);

                DicSMU[secondSession.IpString].ConfigVoltageRange(secondChannel, 1);
                DicSMU[secondSession.IpString].ConfigCurrentRange(secondChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[secondSession.IpString].ConfigSourceCurrentClampAmplitude(secondChannel, StructConfig.FrontPdRange / 1000);

                DicSMU[secondSession.IpString].ConfigSweepStart(secondChannel, Function.VOLT, PdVolt);
                DicSMU[secondSession.IpString].ConfigSweepStep(secondChannel, Function.VOLT, 0);
                DicSMU[secondSession.IpString].ConfigSweepStop(secondChannel, Function.VOLT, PdVolt);
                DicSMU[secondSession.IpString].ConfigSweepInitial(secondChannel, Function.VOLT, 0);
                DicSMU[secondSession.IpString].ConfigSweepFinal(secondChannel, Function.VOLT, 0);
                DicSMU[secondSession.IpString].ConfigSweepPoint(secondChannel, points);
                DicSMU[secondSession.IpString].ConfigTrigCount(secondChannel, points);

                DicSMU[secondSession.IpString].ConfigPulseWidth(secondChannel, StructConfig.PulseOnTime / 1000);
                DicSMU[secondSession.IpString].ConfigPulseDelay(secondChannel, StructConfig.PulseOffTime / 1000);
                DicSMU[secondSession.IpString].ConfigNPLC(secondChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[secondSession.IpString].ConfigSourceDelay(secondChannel, (double)StructConfig.Pd1SourceDelay / 1000);
            }
            //LD
            if (DicSMU.ContainsKey(firstSession.IpString))
            {
                firstChannel = Convert.ToInt16(firstSession.Channel);
                DicSMU[firstSession.IpString].ConfigInternalSyncMode(firstChannel, SyncMode.MAST);
                DicSMU[firstSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                DicSMU[firstSession.IpString].configSourceSync(firstChannel, false);
                DicSMU[firstSession.IpString].ConfigSyncModeEnable(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigCurrOperateMode(firstChannel, SourceMode.SWE);
                DicSMU[firstSession.IpString].ConfigSweepSpacing(firstChannel, SpacMode.LIN);
                DicSMU[firstSession.IpString].ConfigFunctionShape(firstChannel, FunctionShape.PULS);

                DicSMU[firstSession.IpString].ConfigSourceTransSpeed(firstChannel, Function.CURR, TransientSpeed.FAST);
                DicSMU[firstSession.IpString].ConfigSourceMode(firstChannel, Function.CURR);
                DicSMU[firstSession.IpString].ConfigSenseMode(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigVoltageRange(firstChannel, 10);
                DicSMU[firstSession.IpString].ConfigCurrentRange(firstChannel, StructConfig.MasterCurrentRange / 1000);
                DicSMU[firstSession.IpString].ConfigSourceVoltageClampAmplitude(firstChannel, 3);

                DicSMU[firstSession.IpString].ConfigSweepStart(firstChannel, Function.CURR, startCur / 1000);
                DicSMU[firstSession.IpString].ConfigSweepStop(firstChannel, Function.CURR, endCur / 1000);
                DicSMU[firstSession.IpString].ConfigSweepStep(firstChannel, Function.CURR, stepCur / 1000);
                DicSMU[firstSession.IpString].ConfigSweepInitial(firstChannel, Function.CURR, 0);
                DicSMU[firstSession.IpString].ConfigSweepFinal(firstChannel, Function.CURR, 0);
                DicSMU[firstSession.IpString].ConfigSweepPoint(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigTrigCount(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigPulseWidth(firstChannel, StructConfig.PulseOnTime / 1000);
                DicSMU[firstSession.IpString].ConfigPulseDelay(firstChannel, StructConfig.PulseOffTime / 1000);
                DicSMU[firstSession.IpString].ConfigNPLC(firstChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[firstSession.IpString].ConfigSourceDelay(firstChannel, (double)StructConfig.SourceDelay / 1000);
            }

            TryConfigOutPut(smuList, 1);
            DicSMU[secondSession.IpString].Initiate(secondChannel);
            DicSMU[fourthSession.IpString].Initiate(fourthChannel);
            DicSMU[thirdSession.IpString].Initiate(thirdChannel);


            DateTime time = DateTime.Now;
            while (true)
            {
                int lret2 = DicSMU[secondSession.IpString].FetchStatusOperationCondition(secondChannel);

                int lret3 = DicSMU[thirdSession.IpString].FetchStatusOperationCondition(thirdChannel);
                int lret4 = DicSMU[fourthSession.IpString].FetchStatusOperationCondition(fourthChannel);
                if (lret2 == 8 && lret3 == 8 && lret4 == 8)
                    break;
                if (DateTime.Now.Subtract(time).TotalSeconds > 3)
                {
                    RecordLog("LIV Pulse 通道Init超时！");
                    break;
                }
            }

            DicSMU[firstSession.IpString].Initiate(firstChannel);

            time = DateTime.Now;
            while (true)
            {
                int lret1 = DicSMU[firstSession.IpString].FetchStatusOperationCondition(firstChannel);
                int lret2 = DicSMU[thirdSession.IpString].FetchStatusOperationCondition(thirdChannel);
                int lret3 = DicSMU[secondSession.IpString].FetchStatusOperationCondition(secondChannel);
                int lret4 = DicSMU[fourthSession.IpString].FetchStatusOperationCondition(fourthChannel);
                if (lret1 == 1024 && lret2 == 1024 && lret3 == 1024 && lret4 == 1024)
                    break;
                if (DateTime.Now.Subtract(time).TotalSeconds > 20)
                {
                  
                    RecordLog("LIV Pulse扫描异常！");
                    break;
                }
            }

            var readVoltData = DicSMU[firstSession.IpString].FetchSweepVoltData(firstChannel);
            var readEACurData = DicSMU[thirdSession.IpString].FetchSweepCurrData(thirdChannel);
            var readPdData = DicSMU[secondSession.IpString].FetchSweepCurrData(secondChannel);
            var readMpdData = DicSMU[fourthSession.IpString].FetchSweepCurrData(fourthChannel);

            MpdData = readMpdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            EACurData = readEACurData.Select(x => Math.Round(x * 1000, 6)).ToList();
            PdData = readPdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            VoltData = readVoltData.Select(x => Math.Round(x * 1000, 6)).ToList();

            DicSMU[fourthSession.IpString].ConfigSyncModeEnable(fourthChannel, 0);
            DicSMU[secondSession.IpString].ConfigSyncModeEnable(secondChannel, 0);
            DicSMU[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 0);
            DicSMU[firstSession.IpString].ConfigSyncModeEnable(firstChannel, 0);
            //  TryConfigOutPut(smuList, 0);
        }

        public void StartPulseSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd)
        {
            bool SingleSmu = false;
            if (IsDryRun)
            {
                if (System.IO.File.Exists(DemoFile))
                {
                    string[] readlines = System.IO.File.ReadAllLines(DemoFile);
                    for (int i = 1; i < readlines.Count(); i++)
                    {
                        CurrentData.Add(Convert.ToDouble(readlines[i].Split(',')[0]));
                        PdData.Add(Convert.ToDouble(readlines[i].Split(',')[1]));
                        VoltData.Add(Convert.ToDouble(readlines[i].Split(',')[2]));
                        RearPd.Add(Convert.ToDouble(readlines[i].Split(',')[3]));
                    }
                }
                return;
            }
            System.Diagnostics.Stopwatch wst = new System.Diagnostics.Stopwatch();
            wst.Start();
            double StartCurrent = StructConfig.StartCureent / 1000;
            double EndCurrent = StructConfig.StopCurrent / 1000;
            double StepCurrnt = StructConfig.StepCurrent / 1000;
            int Points = (int)((EndCurrent - StartCurrent) / StepCurrnt) + 1;
            double[] sequence = new double[Points];
            for (int ii = 0; ii < Points; ii++)
            {
                CurrentData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
                sequence[ii] = StartCurrent + StepCurrnt * ii;
            }
            //Master
            int MasterChannel = 0;
            int SlaverChannel = 0;
            int SecondSlaverChannel = 0;
            //Master Ch1 Source Setting
            if (SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName) != null)
            {
                if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString))
                {
                    MasterChannel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).Channel);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigInternalSyncMode(MasterChannel, SyncMode.MAST);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigVoltOperateMode(MasterChannel, SourceMode.SWE);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigFunctionShape(MasterChannel, stelightStdSMUApi.FunctionShape.PULS);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSyncModeEnable(MasterChannel, 1);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceTransSpeed(MasterChannel, Function.CURR, TransientSpeed.FAST);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceMode(MasterChannel, Function.CURR);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigCurrentRange(MasterChannel, StructConfig.MasterCurrentRange / 1000);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceVoltageClampAmplitude(MasterChannel, 3);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSenseMode(MasterChannel, 1);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigVoltageRange(MasterChannel, StructConfig.MasterSensRange);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigNPLC(MasterChannel, (double)StructConfig.SourceNPLC / 20);


                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSweepSpacing(MasterChannel, SpacMode.LIN);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSweepStart(MasterChannel, Function.CURR, StartCurrent);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSweepStop(MasterChannel, Function.CURR, EndCurrent);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSweepStep(MasterChannel, Function.CURR, StepCurrnt);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSweepInitial(MasterChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSweepFinal(MasterChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigPulseWidth(MasterChannel, StructConfig.PulseOnTime / 1000);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigPulseDelay(MasterChannel, StructConfig.PulseOffTime / 1000);
                    Points = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].FetchSweepPoint(MasterChannel);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSweepPoint(MasterChannel, Points);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigTrigCount(MasterChannel, Points);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceOutputFunction(MasterChannel, 1);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceDelay(MasterChannel, (double)StructConfig.SourceDelay / 1000);
                }
            }
            //CH2 Setting
            if (SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName) != null)
            {
                if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString))
                {
                    SlaverChannel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).Channel);
                    //开启单通道模式  
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].configSourceSync(SlaverChannel, false);
                    //配置内部的同步模式 
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigInternalSyncMode(SlaverChannel, SyncMode.SLAV);
                    //配置系统的同步模式
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSystemSyncMode(SyncMode.MAST);
                    //配置内部的同步模式 
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigInternalSyncMode(SlaverChannel, SyncMode.SLAV);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigVoltOperateMode(SlaverChannel, SourceMode.SWE);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigFunctionShape(SlaverChannel, stelightStdSMUApi.FunctionShape.PULS);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSyncModeEnable(SlaverChannel, 1);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceTransSpeed(SlaverChannel, Function.CURR, TransientSpeed.FAST);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceMode(SlaverChannel, Function.VOLT);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigCurrentRange(SlaverChannel, StructConfig.FrontPdRange / 1000);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceCurrentClampAmplitude(SlaverChannel, 0.1);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSenseMode(SlaverChannel, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigVoltageRange(SlaverChannel, 1);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigNPLC(SlaverChannel, (double)StructConfig.Pd1NPLC / 20);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSweepSpacing(SlaverChannel, SpacMode.LIN);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSweepStart(SlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSweepStep(SlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSweepStop(SlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSweepInitial(SlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSweepFinal(SlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSweepPoint(SlaverChannel, Points);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigTrigCount(SlaverChannel, Points);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceOutputFunction(SlaverChannel, 1);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigPulseWidth(SlaverChannel, StructConfig.PulseOnTime / 1000);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigPulseDelay(SlaverChannel, StructConfig.PulseOffTime / 1000);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceDelay(SlaverChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                }
            }
            if (SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName) != null && SingleSmu == false)
            {
                if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString))
                {
                    SecondSlaverChannel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).Channel);
                    //  DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].configSourceSync(SecondSlaverChannel, true);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigInternalSyncMode(SecondSlaverChannel, SyncMode.SLAV);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigVoltOperateMode(SecondSlaverChannel, SourceMode.SWE);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigFunctionShape(SecondSlaverChannel, stelightStdSMUApi.FunctionShape.PULS);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSyncModeEnable(SecondSlaverChannel, 1);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceTransSpeed(SecondSlaverChannel, Function.CURR, TransientSpeed.FAST);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceMode(SecondSlaverChannel, Function.VOLT);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigCurrentRange(SecondSlaverChannel, StructConfig.FrontPdRange / 1000);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceCurrentClampAmplitude(SecondSlaverChannel, 0.1);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSenseMode(SecondSlaverChannel, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigVoltageRange(SecondSlaverChannel, 1);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigNPLC(SecondSlaverChannel, (double)StructConfig.Pd2NPLC / 20);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSweepSpacing(SecondSlaverChannel, SpacMode.LIN);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSweepStart(SecondSlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSweepStep(SecondSlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSweepStop(SecondSlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSweepInitial(SecondSlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSweepFinal(SecondSlaverChannel, Function.CURR, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSweepPoint(SecondSlaverChannel, Points);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigTrigCount(SecondSlaverChannel, Points);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceOutputFunction(SecondSlaverChannel, 1);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigPulseWidth(SecondSlaverChannel, StructConfig.PulseOnTime / 1000);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigPulseDelay(SecondSlaverChannel, StructConfig.PulseOffTime / 1000);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceDelay(SecondSlaverChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                }
            }
            if (SingleSmu == false)
                DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].Initiate(SecondSlaverChannel);
            DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].Initiate(SlaverChannel);
            DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].Initiate(MasterChannel);
            wst.Stop();

            wst.Restart();
            while (true)
            {
                int lret = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].FetchStatusOperationCondition(MasterChannel);
                int lret1 = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].FetchStatusOperationCondition(SlaverChannel);
                if (lret == 1024 && lret1 == 1024)
                    break;
            }
            double[] _ReadVotltData;
            double[] _ReadPdData;
            double[] _ReadRearPd;
            wst.Stop();

            wst.Restart();
            _ReadVotltData = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].FetchSweepVoltData(MasterChannel);
            _ReadPdData = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].FetchSweepCurrData(SlaverChannel);
            _ReadRearPd = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].FetchSweepCurrData(SecondSlaverChannel);
            if (SingleSmu == false)
                _ReadRearPd = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].FetchSweepCurrData(SecondSlaverChannel);
            PdData = _ReadPdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            wst.Stop();

            wst.Restart();
            if (SingleSmu == false)
                RearPd = _ReadRearPd.Select(x => Math.Round(x * -1000, 6)).ToList();
            VoltData = _ReadVotltData.Select(x => Math.Round(x * 1000, 6)).ToList();
            // CurrentData = sequence.Select(x => x * 1000).ToList();
            DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceOutputFunction(SecondSlaverChannel, 0);
            DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceOutputFunction(SlaverChannel, 0);
            DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceOutputFunction(MasterChannel, 0);
        }


        private void ListAdd(stelightStdSMUApi.StelightSMUApi api, List<double> valueList, int channel, Function function = Function.CURR)
        {
            try
            {
                int listCount = valueList.Count;
                List<double> value = new List<double>();
                if (listCount <= 100)
                {
                    for (int index = 0; index < listCount; index++)
                    {
                        value.Add(valueList[index]);
                    }
                    api.ListData(value.ToArray(), function, channel);
                }
                else if (listCount > 100)
                {
                    for (int index = 0; index < listCount; index++)
                    {
                        value.Add(valueList[index]);
                        if ((index + 1) % 100 == 0)
                        {
                            if (index == 99)
                            {
                                api.ListData(value.ToArray(), function, channel);
                                value.Clear();
                            }
                            else
                            {
                                api.ListAppend(value.ToArray(), function, channel);
                                value.Clear();
                            }
                        }
                    }
                    api.ListAppend(value.ToArray(), function, channel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData,
        ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData,
        double EAVolt, double PdVolt, double MpdVolt)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Restart();

            double startCur = StructConfig.StartCureent;
            double endCur = StructConfig.StopCurrent;
            double stepCur = StructConfig.StepCurrent;
            int points = (int)Math.Abs(Math.Round((startCur - endCur) / stepCur)) + 1;
            double[] sequence = new double[points];
            for (int ii = 0; ii < points; ii++)
            {
                sequence[ii] = startCur + stepCur * ii;
                CurrentData.Add(startCur + stepCur * ii);
            }
            //Master
            int firstChannel = 0;
            int thirdChannel = 0;
            int secondChannel = 0;
            int fourthChannel = 0;
            //LD
            var firstSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            //PD
            var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            //EA
            var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            //MPD
            var fourthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);

            if (firstSession == null || thirdSession == null)
                return;

            List<SingleSMUNConfig> smuList = new List<SingleSMUNConfig>();
            smuList.Add(firstSession);
            smuList.Add(secondSession);
            smuList.Add(thirdSession);
            smuList.Add(fourthSession);

            //EA
            if (DicSMU.ContainsKey(thirdSession.IpString))
            {
                thirdChannel = Convert.ToInt16(thirdSession.Channel);
                DicSMU[thirdSession.IpString].configSourceSync(thirdChannel, false);
                DicSMU[thirdSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[thirdSession.IpString].ConfigInternalSyncMode(thirdChannel, SyncMode.MAST);
                DicSMU[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                DicSMU[thirdSession.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                DicSMU[thirdSession.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                DicSMU[thirdSession.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                DicSMU[thirdSession.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[thirdSession.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                DicSMU[thirdSession.IpString].ConfigSenseMode(thirdChannel, 1);

                double voltRange = VoltOutRange(EAVolt * 1000);
                DicSMU[thirdSession.IpString].ConfigVoltageRange(thirdChannel, voltRange);
                DicSMU[thirdSession.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, voltRange);
                DicSMU[thirdSession.IpString].ConfigCurrentRange(thirdChannel, voltRange);
                DicSMU[thirdSession.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, 1);

                DicSMU[thirdSession.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, EAVolt);
                DicSMU[thirdSession.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, 0);
                DicSMU[thirdSession.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, EAVolt);
                DicSMU[thirdSession.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, 0);
                DicSMU[thirdSession.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                DicSMU[thirdSession.IpString].ConfigSweepPoint(thirdChannel, points);
                DicSMU[thirdSession.IpString].ConfigTrigCount(thirdChannel, points);

                DicSMU[thirdSession.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[thirdSession.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.SourceDelay / 1000);

            }
            //MPD
            if (DicSMU.ContainsKey(fourthSession.IpString))
            {
                fourthChannel = Convert.ToInt16(fourthSession.Channel);
                DicSMU[fourthSession.IpString].configSourceSync(fourthChannel, false);
                DicSMU[fourthSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[fourthSession.IpString].ConfigInternalSyncMode(fourthChannel, SyncMode.SLAV);
                DicSMU[fourthSession.IpString].ConfigSyncModeEnable(fourthChannel, 1);

                DicSMU[fourthSession.IpString].ConfigVoltOperateMode(fourthChannel, SourceMode.SWE);
                DicSMU[fourthSession.IpString].ConfigSweepSpacing(fourthChannel, SpacMode.LIN);
                DicSMU[fourthSession.IpString].ConfigFunctionShape(fourthChannel, FunctionShape.DC);
                DicSMU[fourthSession.IpString].ConfigSourceTransSpeed(fourthChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[fourthSession.IpString].ConfigSourceMode(fourthChannel, Function.VOLT);
                DicSMU[fourthSession.IpString].ConfigSenseMode(fourthChannel, 1);

                DicSMU[fourthSession.IpString].ConfigVoltageRange(fourthChannel, 10);
                DicSMU[fourthSession.IpString].ConfigCurrentRange(fourthChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[fourthSession.IpString].ConfigSourceCurrentClampAmplitude(fourthChannel, StructConfig.FrontPdRange / 1000);

                DicSMU[fourthSession.IpString].ConfigSweepStart(fourthChannel, Function.VOLT, MpdVolt);
                DicSMU[fourthSession.IpString].ConfigSweepStep(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepStop(fourthChannel, Function.VOLT, MpdVolt);
                DicSMU[fourthSession.IpString].ConfigSweepInitial(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepFinal(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepPoint(fourthChannel, points);
                DicSMU[fourthSession.IpString].ConfigTrigCount(fourthChannel, points);

                DicSMU[fourthSession.IpString].ConfigNPLC(fourthChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[fourthSession.IpString].ConfigSourceDelay(fourthChannel, (double)StructConfig.SourceDelay / 1000);

            }
            //PD
            if (DicSMU.ContainsKey(secondSession.IpString))
            {
                secondChannel = Convert.ToInt16(secondSession.Channel);
                DicSMU[secondSession.IpString].configSourceSync(secondChannel, false);
                DicSMU[secondSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                DicSMU[secondSession.IpString].ConfigInternalSyncMode(secondChannel, SyncMode.SLAV);
                DicSMU[secondSession.IpString].ConfigSyncModeEnable(secondChannel, 1);

                DicSMU[secondSession.IpString].ConfigVoltOperateMode(secondChannel, SourceMode.SWE);
                DicSMU[secondSession.IpString].ConfigSweepSpacing(secondChannel, SpacMode.LIN);
                DicSMU[secondSession.IpString].ConfigFunctionShape(secondChannel, FunctionShape.DC);
                DicSMU[secondSession.IpString].ConfigSourceTransSpeed(secondChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[secondSession.IpString].ConfigSourceMode(secondChannel, Function.VOLT);
                DicSMU[secondSession.IpString].ConfigSenseMode(secondChannel, 1);

                DicSMU[secondSession.IpString].ConfigVoltageRange(secondChannel, 10);
                DicSMU[secondSession.IpString].ConfigCurrentRange(secondChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[secondSession.IpString].ConfigSourceCurrentClampAmplitude(secondChannel, StructConfig.FrontPdRange / 1000);

                DicSMU[secondSession.IpString].ConfigSweepStart(secondChannel, Function.VOLT, PdVolt);
                DicSMU[secondSession.IpString].ConfigSweepStep(secondChannel, Function.VOLT, 0);
                DicSMU[secondSession.IpString].ConfigSweepStop(secondChannel, Function.VOLT, PdVolt);
                DicSMU[secondSession.IpString].ConfigSweepInitial(secondChannel, Function.VOLT, 0);
                DicSMU[secondSession.IpString].ConfigSweepFinal(secondChannel, Function.VOLT, 0);
                DicSMU[secondSession.IpString].ConfigSweepPoint(secondChannel, points);
                DicSMU[secondSession.IpString].ConfigTrigCount(secondChannel, points);

                DicSMU[secondSession.IpString].ConfigNPLC(secondChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[secondSession.IpString].ConfigSourceDelay(secondChannel, (double)StructConfig.SourceDelay / 1000);

            }
            //LD
            if (DicSMU.ContainsKey(firstSession.IpString))
            {
                firstChannel = Convert.ToInt16(firstSession.Channel);
                DicSMU[firstSession.IpString].ConfigInternalSyncMode(firstChannel, SyncMode.MAST);
                DicSMU[firstSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                DicSMU[firstSession.IpString].configSourceSync(firstChannel, false);
                DicSMU[firstSession.IpString].ConfigSyncModeEnable(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigCurrOperateMode(firstChannel, SourceMode.SWE);
                DicSMU[firstSession.IpString].ConfigSweepSpacing(firstChannel, SpacMode.LIN);
                DicSMU[firstSession.IpString].ConfigFunctionShape(firstChannel, FunctionShape.DC);

                DicSMU[firstSession.IpString].ConfigSourceTransSpeed(firstChannel, Function.CURR, TransientSpeed.FAST);
                DicSMU[firstSession.IpString].ConfigSourceMode(firstChannel, Function.CURR);
                DicSMU[firstSession.IpString].ConfigSenseMode(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigVoltageRange(firstChannel, 10);
                DicSMU[firstSession.IpString].ConfigCurrentRange(firstChannel, StructConfig.MasterCurrentRange / 1000);
                DicSMU[firstSession.IpString].ConfigSourceVoltageClampAmplitude(firstChannel, 3);

                DicSMU[firstSession.IpString].ConfigSweepStart(firstChannel, Function.CURR, startCur / 1000);
                DicSMU[firstSession.IpString].ConfigSweepStop(firstChannel, Function.CURR, endCur / 1000);
                DicSMU[firstSession.IpString].ConfigSweepStep(firstChannel, Function.CURR, stepCur / 1000);
                DicSMU[firstSession.IpString].ConfigSweepInitial(firstChannel, Function.CURR, 0);
                DicSMU[firstSession.IpString].ConfigSweepFinal(firstChannel, Function.CURR, 0);
                DicSMU[firstSession.IpString].ConfigSweepPoint(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigTrigCount(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigNPLC(firstChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[firstSession.IpString].ConfigSourceDelay(firstChannel, (double)StructConfig.SourceDelay / 1000);

            }

            TryConfigOutPut(smuList, 1);

            RecordLog("LIV 配置花费：" + stopwatch.Elapsed.TotalMilliseconds.ToString("0.00"));
            stopwatch.Restart();

            //FetchSweepConfigLog(firstSession,Function.CURR);
            DicSMU[secondSession.IpString].Initiate(secondChannel);
            DicSMU[fourthSession.IpString].Initiate(fourthChannel);
            DicSMU[thirdSession.IpString].Initiate(thirdChannel);
            DateTime time = DateTime.Now;
            //while (true)
            //{
            //    int lret2 = DicSMU[secondSession.IpString].FetchStatusOperationCondition(secondChannel);
            //    int lret3 = DicSMU[thirdSession.IpString].FetchStatusOperationCondition(thirdChannel);
            //    int lret4 = DicSMU[fourthSession.IpString].FetchStatusOperationCondition(fourthChannel);
            //    if (lret2 == 8 && lret3 == 8 && lret4 == 8)
            //        break;
            //    if (DateTime.Now.Subtract(time).TotalSeconds > 3)
            //    {
            //        RecordLog("LIV CW 通道Init超时！");
            //        break;
            //    }
            //}

            //System.Threading.Thread.Sleep(500);

            DicSMU[firstSession.IpString].Initiate(firstChannel);

            time = DateTime.Now;
            while (true)
            {
                int lret1 = DicSMU[firstSession.IpString].FetchStatusOperationCondition(firstChannel);
                int lret2 = DicSMU[thirdSession.IpString].FetchStatusOperationCondition(thirdChannel);
                int lret3 = DicSMU[secondSession.IpString].FetchStatusOperationCondition(secondChannel);
                int lret4 = DicSMU[fourthSession.IpString].FetchStatusOperationCondition(fourthChannel);
                if (lret1 == 1024 && lret2 == 1024 && lret3 == 1024 && lret4 == 1024)
                    break;
                if (DateTime.Now.Subtract(time).TotalSeconds > 10)
                {
                   
                    RecordLog("LIV CW扫描异常！");
                    break;
                }
            }

            RecordLog("LIV 扫描花费：" + stopwatch.Elapsed.TotalMilliseconds.ToString("0.00"));
            stopwatch.Restart();
            var readVoltData = DicSMU[firstSession.IpString].FetchSweepVoltData(firstChannel);
            var readEACurData = DicSMU[thirdSession.IpString].FetchSweepCurrData(thirdChannel);
            var readPdData = DicSMU[secondSession.IpString].FetchSweepCurrData(secondChannel);
            var readMpdData = DicSMU[fourthSession.IpString].FetchSweepCurrData(fourthChannel);

            MpdData = readMpdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            EACurData = readEACurData.Select(x => Math.Round(x * 1000, 6)).ToList();
            PdData = readPdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            VoltData = readVoltData.Select(x => Math.Round(x * 1000, 6)).ToList();

            DicSMU[fourthSession.IpString].ConfigSyncModeEnable(fourthChannel, 0);
            DicSMU[secondSession.IpString].ConfigSyncModeEnable(secondChannel, 0);
            DicSMU[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 0);
            DicSMU[firstSession.IpString].ConfigSyncModeEnable(firstChannel, 0);
            //    TryConfigOutPut(smuList, 0);

            RecordLog("LIV 获取数据花费：" + stopwatch.Elapsed.TotalMilliseconds.ToString("0.00"));
            stopwatch.Stop();
        }
        public void StartDCSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
          
            for (int n = 0; n < SMUConfig.SMUSweepTimes; n++)
            {
                bool SingleSmu = false;
                if (IsDryRun)
                {
                    if (System.IO.File.Exists(DemoFile))
                    {
                        string[] readlines = System.IO.File.ReadAllLines(DemoFile);
                        for (int i = 1; i < readlines.Count(); i++)
                        {
                            CurrentData.Add(Convert.ToDouble(readlines[i].Split(',')[0]));
                            PdData.Add(Convert.ToDouble(readlines[i].Split(',')[1]));
                            VoltData.Add(Convert.ToDouble(readlines[i].Split(',')[2]));
                            RearPd.Add(Convert.ToDouble(readlines[i].Split(',')[3]));
                        }
                    }
                    return;
                }
                System.Diagnostics.Stopwatch wst = new System.Diagnostics.Stopwatch();
                wst.Start();
                double StartCurrent = 0;
                double EndCurrent = 0;
                double StepCurrnt = 0;
                int Points = 0;
                StartCurrent = StructConfig.StartCureent / 1000;
                EndCurrent = StructConfig.StopCurrent / 1000;
                StepCurrnt = StructConfig.StepCurrent / 1000;
                if (StepCurrnt == 0) StepCurrnt = 0.5 / 1000;
                Points = (int)Math.Round((EndCurrent - StartCurrent) / StepCurrnt) + 1;
                double[] sequence = new double[Points];
                for (int ii = 0; ii < Points; ii++)
                {
                    sequence[ii] = StartCurrent + StepCurrnt * ii;
                    CurrentData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
                }
                List<double> ListCurrent = new List<double>();
                List<double> ListVOlt = new List<double>();
                if (StructConfig.IsList)
                {
                    CurrentData.Clear();
                    string[] readcurrent = System.IO.File.ReadAllLines(StructConfig.ListPath);
                    for (int i = 0; i < readcurrent.Length; i++)
                    {
                        try
                        {
                            ListCurrent.Add(Convert.ToDouble(readcurrent[i]) / 1000);
                            ListVOlt.Add(0);
                        }
                        catch
                        { }
                    }
                    CurrentData = ListCurrent.Select(t => t * 1000).ToList();
                }

                RecordLog("开始配置时间：" + stopwatch.Elapsed.TotalMilliseconds);
                //Master
                int MasterChannel = 0;
                int SlaverChannel = 0;
                int SecondSlaverChannel = 0;
                //Master Ch1 Source Setting
                if (SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString))
                    {



                        //MasterChannel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).Channel);

                        //避免扫描前 小电压0.25V产出
                        //var masterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                        //DicSMU[masterSession.IpString].ConfigSourceMode(MasterChannel, Function.VOLT);
                        //DicSMU[masterSession.IpString].ConfigVoltageRange(MasterChannel, 0.1);
                        //DicSMU[masterSession.IpString].ConfigCurrentRange(MasterChannel, StructConfig.MasterCurrentRange / 1000);
                        //DicSMU[masterSession.IpString].ConfigSourceOutputFunction(MasterChannel, 1);

                        var masterAPI= DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString];
                        masterAPI.ClearScpiCommandLog();
                      //  masterAPI.Clear();

                        RecordLog("电压切换时间：" + stopwatch.Elapsed.TotalMilliseconds);
                        //配置内部的同步模式 
                        masterAPI.ConfigInternalSyncMode(MasterChannel, SyncMode.MAST);
                        RecordLog("配置内部的同步模式：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置系统的同步模式 
                        masterAPI.ConfigSystemSyncMode(SyncMode.MAST);
                        RecordLog("配置系统的同步模式：" + stopwatch.Elapsed.TotalMilliseconds);

                        //开启单通道模式 
                        masterAPI.configSourceSync(MasterChannel, false);
                        RecordLog("开启单通道模式：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置内部的同步模式 
                        masterAPI.ConfigInternalSyncMode(MasterChannel, SyncMode.MAST);
                        RecordLog("配置内部的同步模式：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置电压源的模式 
                        masterAPI.ConfigVoltOperateMode(MasterChannel, SourceMode.SWE);
                        RecordLog("配置电压源的模式：" + stopwatch.Elapsed.TotalMilliseconds);

                        if (StructConfig.IsList)
                        {
                            //配置电流源模式 
                            masterAPI.ConfigCurrOperateMode(MasterChannel, SourceMode.LIST);
                        }
                        else
                            //配置扫描的模型 
                            masterAPI.ConfigSweepSpacing(MasterChannel, SpacMode.LIN);
                        RecordLog("配置扫描类型：" + stopwatch.Elapsed.TotalMilliseconds);


                        //配置输出形态   DC or 脉冲
                        masterAPI.ConfigFunctionShape(MasterChannel, stelightStdSMUApi.FunctionShape.DC);
                        //同步模式使能 

                        masterAPI.ConfigSyncModeEnable(MasterChannel, 1);
                        RecordLog("同步模式使能：" + stopwatch.Elapsed.TotalMilliseconds);

                        // 配置上升速率
                        masterAPI.ConfigSourceTransSpeed(MasterChannel, Function.CURR, TransientSpeed.FAST);

                        RecordLog("配置上升速率：" + stopwatch.Elapsed.TotalMilliseconds);
                        //配置源的模式 
                        masterAPI.ConfigSourceMode(MasterChannel, Function.CURR);
                        RecordLog("配置源的模式：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置感应模式   o为两线制  1为四线制
                        masterAPI.ConfigSenseMode(MasterChannel, 1);
                        RecordLog("配置感应模式   o为两线制  1为四线制：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置电流量程 
                        masterAPI.ConfigCurrentRange(MasterChannel, StructConfig.MasterCurrentRange / 1000);
                        RecordLog("配置电流量程：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置电压量程 
                        masterAPI.ConfigVoltageRange(MasterChannel, StructConfig.MasterSensRange);
                        RecordLog("配置电压量程：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置钳制电压 
                        masterAPI.ConfigSourceVoltageClampAmplitude(MasterChannel, 3);
                        RecordLog("配置钳制电压：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置NPLC
                        masterAPI.ConfigNPLC(MasterChannel, (double)StructConfig.SourceNPLC / 20);
                        RecordLog("配置NPLC：" + stopwatch.Elapsed.TotalMilliseconds);

                        if (StructConfig.IsList == false)
                        {
                            //配置开始  结束  间隔  获取点数
                            masterAPI.ConfigSweepStart(MasterChannel, Function.CURR, StartCurrent);
                            //  masterAPI.ConfigSweepStep(MasterChannel, Function.CURR, StepCurrnt);
                            masterAPI.ConfigSweepStop(MasterChannel, Function.CURR, EndCurrent);
                            masterAPI.ConfigSweepStep(MasterChannel, Function.CURR, StepCurrnt);
                            Points = masterAPI.FetchSweepPoint(MasterChannel);
                        }
                        else
                        {
                            ListAdd(masterAPI, ListCurrent, MasterChannel);
                            Points = masterAPI.FetchListPoint(MasterChannel, Function.CURR);
                        }

                        RecordLog("获取点数：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置初始和结束电流
                        masterAPI.ConfigSweepInitial(MasterChannel, Function.CURR, initialCurrent / 1000);
                        masterAPI.ConfigSweepFinal(MasterChannel, Function.CURR, FinalCurrent / 1000);
                        //masterAPI.ConfigPulseWidth(MasterChannel, StructConfig.PulseOnTime / 1000);
                        //masterAPI.ConfigPulseDelay(MasterChannel, StructConfig.PulseOffTime / 1000);
                        //Points = masterAPI.FetchSweepPoint(MasterChannel);

                        //string mode = masterAPI.FetchVoltOperateMode(MasterChannel);

                        RecordLog("配置初始和结束电流：" + stopwatch.Elapsed.TotalMilliseconds);

                        //配置扫描点数及触发点数


                        masterAPI.ConfigSweepPoint(MasterChannel, Points);
                        masterAPI.ConfigTrigCount(MasterChannel, Points);
                        masterAPI.ConfigSourceDelay(MasterChannel, (double)StructConfig.SourceDelay / 1000);
                        RecordLog("配置扫描点数及触发点数：" + stopwatch.Elapsed.TotalMilliseconds);
                        //配置输出开关 
                        masterAPI.ConfigSourceOutputFunction(MasterChannel, 1);
                        RecordLog("配置输出开关：" + stopwatch.Elapsed.TotalMilliseconds);

                    }
                }
                //CH2 Setting
                RecordLog("配置结束1时间：" + stopwatch.Elapsed.TotalMilliseconds);

                if (SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString))
                    {
                        SlaverChannel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).Channel);

                        var slaverChannel = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString];
                        slaverChannel.ClearScpiCommandLog();

                        //开启单通道模式  
                        slaverChannel.configSourceSync(SlaverChannel, false);
                        //配置内部的同步模式 
                        slaverChannel.ConfigInternalSyncMode(SlaverChannel, SyncMode.SLAV);
                        //配置系统的同步模式
                        slaverChannel.ConfigSystemSyncMode(SyncMode.MAST);
                        //配置内部的同步模式 
                        slaverChannel.ConfigInternalSyncMode(SlaverChannel, SyncMode.SLAV);
                        //配置电压源的模式 
                        slaverChannel.ConfigVoltOperateMode(SlaverChannel, SourceMode.SWE);
                        //配置输出形态
                        slaverChannel.ConfigFunctionShape(SlaverChannel, stelightStdSMUApi.FunctionShape.DC);
                        //同步模式使能 
                        slaverChannel.ConfigSyncModeEnable(SlaverChannel, 1);
                        //配置源的上升速率 
                        slaverChannel.ConfigSourceTransSpeed(SlaverChannel, Function.CURR, TransientSpeed.FAST);
                        //配置源表模式
                        slaverChannel.ConfigSourceMode(SlaverChannel, Function.VOLT);
                        //配置电流量测
                        slaverChannel.ConfigCurrentRange(SlaverChannel, StructConfig.FrontPdRange / 1000);
                        //配置电流钳制
                        slaverChannel.ConfigSourceCurrentClampAmplitude(SlaverChannel, 0.1);
                        //配置四线制
                        slaverChannel.ConfigSenseMode(SlaverChannel, 1);
                        //配置电压源
                        slaverChannel.ConfigVoltageRange(SlaverChannel, 1);
                        //配置NPLC
                        slaverChannel.ConfigNPLC(SlaverChannel, (double)StructConfig.Pd1NPLC / 20);
                        if (StructConfig.IsList == false)
                        {
                            slaverChannel.ConfigSweepSpacing(SlaverChannel, SpacMode.LIN); slaverChannel.ConfigSweepStart(SlaverChannel, Function.VOLT, SlaveRevseVoltage); slaverChannel.ConfigSweepStep(SlaverChannel, Function.VOLT, 0); slaverChannel.ConfigSweepStop(SlaverChannel, Function.VOLT, SlaveRevseVoltage);
                        }
                        else
                        {
                            slaverChannel.ConfigVoltOperateMode(SlaverChannel, SourceMode.LIST); ListAdd(slaverChannel, ListVOlt, SlaverChannel, Function.VOLT);
                        }
                        //配置扫描开始前的初始值 
                        slaverChannel.ConfigSweepInitial(SlaverChannel, Function.VOLT, 0);
                        //配置扫描停止后的结束值 
                        slaverChannel.ConfigSweepFinal(SlaverChannel, Function.VOLT, 0);
                        //配置扫描点数
                        slaverChannel.ConfigSweepPoint(SlaverChannel, Points);
                        //配置触发点数
                        slaverChannel.ConfigTrigCount(SlaverChannel, Points);
                        //抓取点数
                        int dd = slaverChannel.FetchSweepPoint(SlaverChannel);
                        //配置sourse Delay
                        slaverChannel.ConfigSourceDelay(SlaverChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                        //配置输出开关
                        slaverChannel.ConfigSourceOutputFunction(SlaverChannel, 1);
                    }
                }
                RecordLog("配置结束2时间：" + stopwatch.Elapsed.TotalMilliseconds);

                if (SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName) != null && SingleSmu == false)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString))
                    {
                        SecondSlaverChannel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).Channel);
                        //  DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                        //配置单通道模式
                        var SecondSlaver = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString];
                        SecondSlaver.ClearScpiCommandLog();

                        SecondSlaver.configSourceSync(SecondSlaverChannel, true);
                        //配置内部的同步模式 
                        SecondSlaver.ConfigInternalSyncMode(SecondSlaverChannel, SyncMode.SLAV);
                        //配置电源操作模式  扫描  list  固定 
                        SecondSlaver.ConfigVoltOperateMode(SecondSlaverChannel, SourceMode.SWE);
                        // 配置形态  脉冲  或扫描
                        SecondSlaver.ConfigFunctionShape(SecondSlaverChannel, stelightStdSMUApi.FunctionShape.DC);
                        //配置系统的同步模式 
                        SecondSlaver.ConfigSyncModeEnable(SecondSlaverChannel, 1);
                        //配置上升速率
                        SecondSlaver.ConfigSourceTransSpeed(SecondSlaverChannel, Function.CURR, TransientSpeed.FAST);
                        //配置电压源  
                        SecondSlaver.ConfigSourceMode(SecondSlaverChannel, Function.VOLT);
                        //配置电流源的量测
                        SecondSlaver.ConfigCurrentRange(SecondSlaverChannel, StructConfig.RearPdRange / 1000);
                        //配置钳制电流
                        SecondSlaver.ConfigSourceCurrentClampAmplitude(SecondSlaverChannel, 0.1);
                        //配置感应模式
                        SecondSlaver.ConfigSenseMode(SecondSlaverChannel, 1);
                        //配置电压量测
                        SecondSlaver.ConfigVoltageRange(SecondSlaverChannel, 1);
                        //配置NPLC
                        SecondSlaver.ConfigNPLC(SecondSlaverChannel, (double)StructConfig.Pd2NPLC / 20);
                        //配置扫描的模型 
                        SecondSlaver.ConfigSweepSpacing(SecondSlaverChannel, SpacMode.LIN);

                        if (StructConfig.IsList == false)
                        {
                            SecondSlaver.ConfigSweepStart(SecondSlaverChannel, Function.CURR, 0);
                            SecondSlaver.ConfigSweepStep(SecondSlaverChannel, Function.CURR, 0);
                            SecondSlaver.ConfigSweepStop(SecondSlaverChannel, Function.CURR, 0);
                        }
                        else
                        {
                            SecondSlaver.ConfigVoltOperateMode(SecondSlaverChannel, SourceMode.LIST);
                            ListAdd(SecondSlaver, ListVOlt, SecondSlaverChannel, Function.VOLT);
                        }
                        //配置扫描开始前的初始值 结束时的值  点数    触发点数


                        SecondSlaver.ConfigSweepInitial(SecondSlaverChannel, Function.CURR, 0);
                        SecondSlaver.ConfigSweepFinal(SecondSlaverChannel, Function.CURR, 0);
                        SecondSlaver.ConfigSweepPoint(SecondSlaverChannel, Points);
                        SecondSlaver.ConfigTrigCount(SecondSlaverChannel, Points);
                        int dd = SecondSlaver.FetchSweepPoint(SecondSlaverChannel);
                        SecondSlaver.ConfigSourceDelay(SecondSlaverChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                        //配置输出开关 
                        SecondSlaver.ConfigSourceOutputFunction(SecondSlaverChannel, 1);
                      var errInfo  =SecondSlaver.SystemError();
                        RecordLog("errinfo：" + errInfo);
                    }
                }
                RecordLog("开始扫描时间：" + stopwatch.Elapsed.TotalMilliseconds);

                //触发
                if (SingleSmu == false)
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].Initiate(SecondSlaverChannel);
                DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].Initiate(SlaverChannel);
                DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].Initiate(MasterChannel);


                wst.Stop();

                wst.Restart();
                while (true)
                {
                    int lret = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].FetchStatusOperationCondition(MasterChannel);
                    int lret1 = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].FetchStatusOperationCondition(SlaverChannel);
                    if (lret == 1024 && lret1 == 1024)
                        break;
                }
                double[] _ReadVotltData;
                double[] _ReadPdData;
                double[] _ReadRearPd;
                wst.Stop();

                wst.Restart();
                _ReadVotltData = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].FetchSweepVoltData(MasterChannel);
                _ReadPdData = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].FetchSweepCurrData(SlaverChannel);
                _ReadRearPd = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].FetchSweepCurrData(SecondSlaverChannel);

                RecordLog("资料获取结束时间：" + stopwatch.Elapsed.TotalMilliseconds);

                if (SingleSmu == false)
                    _ReadRearPd = DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].FetchSweepCurrData(SecondSlaverChannel);
                PdData = _ReadPdData.Select(x => Math.Round(x * -1000, 6)).ToList();
                wst.Stop();

                wst.Restart();
                if (SingleSmu == false)
                    RearPd = _ReadRearPd.Select(x => Math.Round(x * -1000, 6)).ToList();
                VoltData = _ReadVotltData.Select(x => Math.Round(x * 1000, 6)).ToList();
                // CurrentData = sequence.Select(x => Math.Round(x * 1000, 0)).ToList();
                DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceOutputFunction(SecondSlaverChannel, 0);
                DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceOutputFunction(SlaverChannel, 0);
                DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceOutputFunction(MasterChannel, 0);

                RecordLog("电源完成关闭时间：" + stopwatch.Elapsed.TotalMilliseconds);
            }
        }
        public void EASweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData,
        ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData,
        double LDCur, double PdVolt, double MpdVolt)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Restart();

            double startVolt = StructConfig.StartCureent;
            double endVolt = StructConfig.StopCurrent;
            double stepVolt = StructConfig.StepCurrent;
            int points = (int)Math.Abs(Math.Round((startVolt - endVolt) / stepVolt)) + 1;
            double[] sequence = new double[points];
            for (int ii = 0; ii < points; ii++)
            {
                sequence[ii] = startVolt + stepVolt * ii;
                VoltData.Add(startVolt + stepVolt * ii);
            }

            int firstChannel = 0;
            int secondChannel = 0;
            int thirdChannel = 0;
            int fourthChannel = 0;
            //EA
            var firstSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            //MPD
            var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            //LD
            var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            //PD
            var fourthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);

            if (firstSession == null || thirdSession == null)
                return;

            List<SingleSMUNConfig> smuList = new List<SingleSMUNConfig>();
            smuList.Add(firstSession);
            smuList.Add(secondSession);
            smuList.Add(thirdSession);
            smuList.Add(fourthSession);

            //LD
            if (DicSMU.ContainsKey(thirdSession.IpString))
            {
                thirdChannel = Convert.ToInt16(thirdSession.Channel);
                DicSMU[thirdSession.IpString].configSourceSync(thirdChannel, false);
                DicSMU[thirdSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[thirdSession.IpString].ConfigInternalSyncMode(thirdChannel, SyncMode.MAST);
                DicSMU[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                DicSMU[thirdSession.IpString].ConfigCurrOperateMode(thirdChannel, SourceMode.SWE);
                DicSMU[thirdSession.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                DicSMU[thirdSession.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                DicSMU[thirdSession.IpString].ConfigSourceTransSpeed(thirdChannel, Function.CURR, TransientSpeed.FAST);
                DicSMU[thirdSession.IpString].ConfigSourceMode(thirdChannel, Function.CURR);
                DicSMU[thirdSession.IpString].ConfigSenseMode(thirdChannel, 1);

                DicSMU[thirdSession.IpString].ConfigVoltageRange(thirdChannel, 10);
                DicSMU[thirdSession.IpString].ConfigCurrentRange(thirdChannel, 1);
                DicSMU[thirdSession.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, Math.Abs(LDCur / 1000 * 1.2));

                DicSMU[thirdSession.IpString].ConfigSweepStart(thirdChannel, Function.CURR, LDCur / 1000);
                DicSMU[thirdSession.IpString].ConfigSweepStep(thirdChannel, Function.CURR, 0);
                DicSMU[thirdSession.IpString].ConfigSweepStop(thirdChannel, Function.CURR, LDCur / 1000);
                DicSMU[thirdSession.IpString].ConfigSweepInitial(thirdChannel, Function.CURR, 0);
                DicSMU[thirdSession.IpString].ConfigSweepFinal(thirdChannel, Function.CURR, 0);
                DicSMU[thirdSession.IpString].ConfigSweepPoint(thirdChannel, points);
                DicSMU[thirdSession.IpString].ConfigTrigCount(thirdChannel, points);
                DicSMU[thirdSession.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[thirdSession.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.SourceDelay / 1000);

            }
            //PD
            if (DicSMU.ContainsKey(fourthSession.IpString))
            {
                fourthChannel = Convert.ToInt16(fourthSession.Channel);
                DicSMU[fourthSession.IpString].configSourceSync(fourthChannel, false);
                DicSMU[fourthSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[fourthSession.IpString].ConfigInternalSyncMode(fourthChannel, SyncMode.SLAV);
                DicSMU[fourthSession.IpString].ConfigSyncModeEnable(fourthChannel, 1);

                DicSMU[fourthSession.IpString].ConfigVoltOperateMode(fourthChannel, SourceMode.SWE);
                DicSMU[fourthSession.IpString].ConfigSweepSpacing(fourthChannel, SpacMode.LIN);
                DicSMU[fourthSession.IpString].ConfigFunctionShape(fourthChannel, FunctionShape.DC);
                DicSMU[fourthSession.IpString].ConfigSourceTransSpeed(fourthChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[fourthSession.IpString].ConfigSourceMode(fourthChannel, Function.VOLT);
                DicSMU[fourthSession.IpString].ConfigSenseMode(fourthChannel, 1);

                DicSMU[fourthSession.IpString].ConfigVoltageRange(fourthChannel, 1);
                DicSMU[fourthSession.IpString].ConfigCurrentRange(fourthChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[fourthSession.IpString].ConfigSourceCurrentClampAmplitude(fourthChannel, StructConfig.FrontPdRange / 1000);

                DicSMU[fourthSession.IpString].ConfigSweepStart(fourthChannel, Function.VOLT, PdVolt);
                DicSMU[fourthSession.IpString].ConfigSweepStep(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepStop(fourthChannel, Function.VOLT, PdVolt);
                DicSMU[fourthSession.IpString].ConfigSweepInitial(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepFinal(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepPoint(fourthChannel, points);
                DicSMU[fourthSession.IpString].ConfigTrigCount(fourthChannel, points);
                DicSMU[fourthSession.IpString].ConfigNPLC(fourthChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[fourthSession.IpString].ConfigSourceDelay(fourthChannel, (double)StructConfig.SourceDelay / 1000);

            }

            //MPD
            if (DicSMU.ContainsKey(secondSession.IpString))
            {
                secondChannel = Convert.ToInt16(secondSession.Channel);
                DicSMU[secondSession.IpString].configSourceSync(secondChannel, false);
                DicSMU[secondSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                DicSMU[secondSession.IpString].ConfigInternalSyncMode(secondChannel, SyncMode.SLAV);
                DicSMU[secondSession.IpString].ConfigSyncModeEnable(secondChannel, 1);

                DicSMU[secondSession.IpString].ConfigVoltOperateMode(secondChannel, SourceMode.SWE);
                DicSMU[secondSession.IpString].ConfigSweepSpacing(secondChannel, SpacMode.LIN);
                DicSMU[secondSession.IpString].ConfigFunctionShape(secondChannel, FunctionShape.DC);
                DicSMU[secondSession.IpString].ConfigSourceTransSpeed(secondChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[secondSession.IpString].ConfigSourceMode(secondChannel, Function.VOLT);
                DicSMU[secondSession.IpString].ConfigSenseMode(secondChannel, 1);

                DicSMU[secondSession.IpString].ConfigVoltageRange(secondChannel, 1);
                DicSMU[secondSession.IpString].ConfigCurrentRange(secondChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[secondSession.IpString].ConfigSourceCurrentClampAmplitude(secondChannel, StructConfig.FrontPdRange / 1000);

                DicSMU[secondSession.IpString].ConfigSweepStart(secondChannel, Function.VOLT, MpdVolt);
                DicSMU[secondSession.IpString].ConfigSweepStep(secondChannel, Function.VOLT, 0);
                DicSMU[secondSession.IpString].ConfigSweepStop(secondChannel, Function.VOLT, MpdVolt);
                DicSMU[secondSession.IpString].ConfigSweepInitial(secondChannel, Function.VOLT, 0);
                DicSMU[secondSession.IpString].ConfigSweepFinal(secondChannel, Function.VOLT, 0);
                DicSMU[secondSession.IpString].ConfigSweepPoint(secondChannel, points);
                DicSMU[secondSession.IpString].ConfigTrigCount(secondChannel, points);
                DicSMU[secondSession.IpString].ConfigNPLC(secondChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[secondSession.IpString].ConfigSourceDelay(secondChannel, (double)StructConfig.SourceDelay / 1000);

            }
            //EA
            if (DicSMU.ContainsKey(firstSession.IpString))
            {
                firstChannel = Convert.ToInt16(firstSession.Channel);
                DicSMU[firstSession.IpString].ConfigInternalSyncMode(firstChannel, SyncMode.MAST);
                DicSMU[firstSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                DicSMU[firstSession.IpString].configSourceSync(firstChannel, false);
                DicSMU[firstSession.IpString].ConfigSyncModeEnable(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigCurrOperateMode(firstChannel, SourceMode.SWE);
                DicSMU[firstSession.IpString].ConfigSweepSpacing(firstChannel, SpacMode.LIN);
                DicSMU[firstSession.IpString].ConfigFunctionShape(firstChannel, FunctionShape.DC);

                DicSMU[firstSession.IpString].ConfigSourceTransSpeed(firstChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[firstSession.IpString].ConfigSourceMode(firstChannel, Function.VOLT);
                DicSMU[firstSession.IpString].ConfigSenseMode(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigVoltageRange(firstChannel, 10);
                DicSMU[firstSession.IpString].ConfigCurrentRange(firstChannel, StructConfig.MasterCurrentRange / 1000);
                DicSMU[firstSession.IpString].ConfigSourceCurrentClampAmplitude(firstChannel, StructConfig.MasterCurrentRange / 1000);

                DicSMU[firstSession.IpString].ConfigSweepStart(firstChannel, Function.VOLT, startVolt);
                DicSMU[firstSession.IpString].ConfigSweepStop(firstChannel, Function.VOLT, endVolt);
                DicSMU[firstSession.IpString].ConfigSweepStep(firstChannel, Function.VOLT, stepVolt);
                DicSMU[firstSession.IpString].ConfigSweepInitial(firstChannel, Function.VOLT, 0);
                DicSMU[firstSession.IpString].ConfigSweepFinal(firstChannel, Function.VOLT, 0);
                DicSMU[firstSession.IpString].ConfigSweepPoint(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigTrigCount(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigNPLC(firstChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[firstSession.IpString].ConfigSourceDelay(firstChannel, (double)StructConfig.SourceDelay / 1000);


                DicSMU[firstSession.IpString].ConfigInternalSyncMode(firstChannel, SyncMode.MAST);
                DicSMU[firstSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                DicSMU[firstSession.IpString].configSourceSync(firstChannel, false);
                DicSMU[firstSession.IpString].ConfigSyncModeEnable(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigCurrOperateMode(firstChannel, SourceMode.SWE);
                DicSMU[firstSession.IpString].ConfigSweepSpacing(firstChannel, SpacMode.LIN);
                DicSMU[firstSession.IpString].ConfigFunctionShape(firstChannel, FunctionShape.DC);

                DicSMU[firstSession.IpString].ConfigSourceTransSpeed(firstChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[firstSession.IpString].ConfigSourceMode(firstChannel, Function.VOLT);
                DicSMU[firstSession.IpString].ConfigSenseMode(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigVoltageRange(firstChannel, 10);
                DicSMU[firstSession.IpString].ConfigCurrentRange(firstChannel, StructConfig.MasterCurrentRange / 1000);
                DicSMU[firstSession.IpString].ConfigSourceCurrentClampAmplitude(firstChannel, StructConfig.MasterCurrentRange / 1000);

                DicSMU[firstSession.IpString].ConfigSweepStart(firstChannel, Function.VOLT, startVolt);
                DicSMU[firstSession.IpString].ConfigSweepStop(firstChannel, Function.VOLT, endVolt);
                DicSMU[firstSession.IpString].ConfigSweepStep(firstChannel, Function.VOLT, stepVolt);
                DicSMU[firstSession.IpString].ConfigSweepInitial(firstChannel, Function.VOLT, 0);
                DicSMU[firstSession.IpString].ConfigSweepFinal(firstChannel, Function.VOLT, 0);
                DicSMU[firstSession.IpString].ConfigSweepPoint(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigTrigCount(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigNPLC(firstChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[firstSession.IpString].ConfigSourceDelay(firstChannel, (double)StructConfig.SourceDelay / 1000);
            }

            TryConfigOutPut(smuList, 1);

            RecordLog("EA 配置花费：" + stopwatch.Elapsed.TotalMilliseconds.ToString("0.00"));
            stopwatch.Restart();

            //    FetchSweepConfigLog(firstSession, Function.VOLT);
            DicSMU[secondSession.IpString].Initiate(secondChannel);
            DicSMU[fourthSession.IpString].Initiate(fourthChannel);
            DicSMU[thirdSession.IpString].Initiate(thirdChannel);

            DateTime time = DateTime.Now;

            DicSMU[firstSession.IpString].Initiate(firstChannel);

            time = DateTime.Now;
            while (true)
            {
                int lret1 = DicSMU[firstSession.IpString].FetchStatusOperationCondition(firstChannel);
                int lret2 = DicSMU[thirdSession.IpString].FetchStatusOperationCondition(thirdChannel);
                int lret3 = DicSMU[fourthSession.IpString].FetchStatusOperationCondition(fourthChannel);
                int lret4 = DicSMU[secondSession.IpString].FetchStatusOperationCondition(secondChannel);
                if (lret1 == 1024 && lret2 == 1024 && lret3 == 1024 && lret4 == 1024)
                    break;
                if (DateTime.Now.Subtract(time).TotalSeconds > 10)
                {
                   
                    RecordLog("EA 扫描异常！");
                    break;
                }
            }

            RecordLog("EA 扫描花费：" + stopwatch.Elapsed.TotalMilliseconds.ToString("0.00"));
            stopwatch.Restart();

            var readCurData = DicSMU[firstSession.IpString].FetchSweepCurrData(firstChannel);
            //    var readVoltData = DicSMU[firstSession.IpString].FetchSweepVoltData(firstChannel);
            var readLDCurData = DicSMU[thirdSession.IpString].FetchSweepCurrData(thirdChannel);
            var readPdData = DicSMU[fourthSession.IpString].FetchSweepCurrData(fourthChannel);
            var readMpdData = DicSMU[secondSession.IpString].FetchSweepCurrData(secondChannel);

            MpdData = readMpdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            LDCurData = readLDCurData.Select(x => Math.Round(x * -1000, 6)).ToList();
            PdData = readPdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            CurrentData = readCurData.Select(x => Math.Round(x * 1000, 6)).ToList();
            //  VoltData = readVoltData.Select(x => Math.Round(x, 3)).ToList();

            DicSMU[secondSession.IpString].ConfigSyncModeEnable(secondChannel, 0);
            DicSMU[fourthSession.IpString].ConfigSyncModeEnable(fourthChannel, 0);
            DicSMU[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 0);
            DicSMU[firstSession.IpString].ConfigSyncModeEnable(firstChannel, 0);

            // TryConfigOutPut(smuList, 0);

            RecordLog("EA 获取数据花费：" + stopwatch.Elapsed.TotalMilliseconds.ToString("0.00"));
            stopwatch.Stop();

        }
        public void EASweepWithMpd(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double PdReserveVolt)
        {
            //V
            double startVolt = StructConfig.StartCureent;
            double endVolt = StructConfig.StopCurrent;
            double stepVolt = StructConfig.StepCurrent;
            int points = (int)Math.Abs((startVolt - endVolt) / stepVolt) + 1;
            double[] sequence = new double[points];
            VoltData.Clear();
            for (int ii = 0; ii < points; ii++)
            {
                sequence[ii] = startVolt + stepVolt * ii;
                VoltData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
            }

            //Master
            int masterChannel = 0;
            int slaverChannel = 0;
            int secondSlaverChannel = 0;
            //Master Ch1 Source Setting
            var masterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            //Pd
            var slaverSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            //Mpd
            var secondSlaverSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);

            if (masterSession == null || slaverSession == null)
                return;
            var voltageOffset = 0;
            if (DicSMU.ContainsKey(masterSession.IpString))
            {
                masterChannel = Convert.ToInt16(masterSession.Channel);
                DicSMU[masterSession.IpString].ClearScpiCommandLog();
                DicSMU[masterSession.IpString].ConfigInternalSyncMode(masterChannel, SyncMode.MAST);
                DicSMU[masterSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                //配置成内部同步
                DicSMU[masterSession.IpString].configSourceSync(masterChannel, false);
                DicSMU[masterSession.IpString].ConfigSyncModeEnable(masterChannel, 1);

                DicSMU[masterSession.IpString].ConfigVoltOperateMode(masterChannel, SourceMode.SWE);
                DicSMU[masterSession.IpString].ConfigSweepSpacing(masterChannel, SpacMode.LIN);
                DicSMU[masterSession.IpString].ConfigFunctionShape(masterChannel, stelightStdSMUApi.FunctionShape.DC);

                DicSMU[masterSession.IpString].ConfigSourceTransSpeed(masterChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[masterSession.IpString].ConfigSourceMode(masterChannel, Function.VOLT);
                DicSMU[masterSession.IpString].ConfigSenseMode(masterChannel, 1);



                DicSMU[masterSession.IpString].ConfigVoltageRange(masterChannel, 10);
                DicSMU[masterSession.IpString].ConfigCurrentRange(masterChannel, StructConfig.MasterCurrentRange/1000);

                DicSMU[masterSession.IpString].ConfigSourceCurrentClampAmplitude(masterChannel, StructConfig.MasterCurrentRange / 1000);

                DicSMU[masterSession.IpString].ConfigNPLC(masterChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[masterSession.IpString].ConfigSweepStart(masterChannel, Function.VOLT, startVolt+ voltageOffset);
                DicSMU[masterSession.IpString].ConfigSweepStop(masterChannel, Function.VOLT, endVolt+ voltageOffset);
                DicSMU[masterSession.IpString].ConfigSweepStep(masterChannel, Function.VOLT, stepVolt);
                points = DicSMU[masterSession.IpString].FetchSweepPoint(masterChannel);
                DicSMU[masterSession.IpString].ConfigSweepInitial(masterChannel, Function.VOLT, 0);
                DicSMU[masterSession.IpString].ConfigSweepFinal(masterChannel, Function.VOLT, 0);
                DicSMU[masterSession.IpString].ConfigSweepPoint(masterChannel, points);
                DicSMU[masterSession.IpString].ConfigTrigCount(masterChannel, points);
                DicSMU[masterSession.IpString].ConfigSourceDelay(masterChannel, (double)StructConfig.SourceDelay / 1000);
                DicSMU[masterSession.IpString].ConfigSourceOutputFunction(masterChannel, 1);
            }
            //Pd
            if (DicSMU.ContainsKey(slaverSession.IpString))
            {
                DicSMU[slaverSession.IpString].ClearScpiCommandLog();

                slaverChannel = Convert.ToInt16(slaverSession.Channel);
                DicSMU[slaverSession.IpString].configSourceSync(slaverChannel, true);
                DicSMU[slaverSession.IpString].ConfigInternalSyncMode(slaverChannel, SyncMode.SLAV);
                DicSMU[slaverSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[slaverSession.IpString].ConfigSyncModeEnable(slaverChannel, 1);

                DicSMU[slaverSession.IpString].ConfigVoltOperateMode(slaverChannel, SourceMode.SWE);
                DicSMU[slaverSession.IpString].ConfigFunctionShape(slaverChannel, stelightStdSMUApi.FunctionShape.DC);

                DicSMU[slaverSession.IpString].ConfigSourceTransSpeed(slaverChannel, Function.CURR, TransientSpeed.FAST);
                DicSMU[slaverSession.IpString].ConfigSourceMode(slaverChannel, Function.VOLT);
                DicSMU[slaverSession.IpString].ConfigSenseMode(slaverChannel, 1);

                DicSMU[slaverSession.IpString].ConfigVoltageRange(slaverChannel, 1);
                DicSMU[slaverSession.IpString].ConfigCurrentRange(slaverChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[slaverSession.IpString].ConfigSourceCurrentClampAmplitude(slaverChannel, StructConfig.FrontPdRange / 1000);

                DicSMU[slaverSession.IpString].ConfigNPLC(slaverChannel, (double)StructConfig.Pd2NPLC / 20);
                DicSMU[slaverSession.IpString].ConfigSweepSpacing(slaverChannel, SpacMode.LIN);
                DicSMU[slaverSession.IpString].ConfigSweepStart(slaverChannel, Function.VOLT, PdReserveVolt);
                DicSMU[slaverSession.IpString].ConfigSweepStep(slaverChannel, Function.VOLT, 0);
                DicSMU[slaverSession.IpString].ConfigSweepStop(slaverChannel, Function.VOLT, PdReserveVolt);
                DicSMU[slaverSession.IpString].ConfigSweepInitial(slaverChannel, Function.VOLT, PdReserveVolt);
                DicSMU[slaverSession.IpString].ConfigSweepFinal(slaverChannel, Function.VOLT, PdReserveVolt);
                DicSMU[slaverSession.IpString].ConfigSweepPoint(slaverChannel, points);
                DicSMU[slaverSession.IpString].ConfigTrigCount(slaverChannel, points);
                int dd = DicSMU[slaverSession.IpString].FetchSweepPoint(slaverChannel);
                DicSMU[slaverSession.IpString].ConfigSourceDelay(slaverChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                DicSMU[slaverSession.IpString].ConfigSourceOutputFunction(slaverChannel, 1);
            }
            //Mpd
            if (DicSMU.ContainsKey(secondSlaverSession.IpString))
            {
                DicSMU[secondSlaverSession.IpString].ClearScpiCommandLog();

                secondSlaverChannel = Convert.ToInt16(secondSlaverSession.Channel);
                DicSMU[secondSlaverSession.IpString].ConfigInternalSyncMode(secondSlaverChannel, SyncMode.SLAV);
                DicSMU[secondSlaverSession.IpString].configSourceSync(secondSlaverChannel, false);
                DicSMU[secondSlaverSession.IpString].ConfigSyncModeEnable(secondSlaverChannel, 1);

                DicSMU[secondSlaverSession.IpString].ConfigVoltOperateMode(secondSlaverChannel, SourceMode.SWE);
                DicSMU[secondSlaverSession.IpString].ConfigFunctionShape(secondSlaverChannel, stelightStdSMUApi.FunctionShape.DC);

                DicSMU[secondSlaverSession.IpString].ConfigSourceTransSpeed(secondSlaverChannel, Function.CURR, TransientSpeed.FAST);
                DicSMU[secondSlaverSession.IpString].ConfigSourceMode(secondSlaverChannel, Function.VOLT);
                DicSMU[secondSlaverSession.IpString].ConfigSenseMode(secondSlaverChannel, 1);

                DicSMU[secondSlaverSession.IpString].ConfigVoltageRange(secondSlaverChannel, 1);
                DicSMU[secondSlaverSession.IpString].ConfigCurrentRange(secondSlaverChannel, StructConfig.RearPdRange / 1000);
                DicSMU[secondSlaverSession.IpString].ConfigSourceCurrentClampAmplitude(secondSlaverChannel, StructConfig.RearPdRange / 1000);

                DicSMU[secondSlaverSession.IpString].ConfigNPLC(slaverChannel, (double)StructConfig.Pd2NPLC / 20);
                DicSMU[secondSlaverSession.IpString].ConfigSweepSpacing(secondSlaverChannel, SpacMode.LIN);
                DicSMU[secondSlaverSession.IpString].ConfigSweepStart(secondSlaverChannel, Function.CURR, 0);
                DicSMU[secondSlaverSession.IpString].ConfigSweepStep(secondSlaverChannel, Function.CURR, 0);
                DicSMU[secondSlaverSession.IpString].ConfigSweepStop(secondSlaverChannel, Function.CURR, 0);
                DicSMU[secondSlaverSession.IpString].ConfigSweepInitial(secondSlaverChannel, Function.CURR, 0);
                DicSMU[secondSlaverSession.IpString].ConfigSweepFinal(secondSlaverChannel, Function.CURR, 0);
                DicSMU[secondSlaverSession.IpString].ConfigSweepPoint(secondSlaverChannel, points);
                DicSMU[secondSlaverSession.IpString].ConfigTrigCount(secondSlaverChannel, points);
                int dd = DicSMU[secondSlaverSession.IpString].FetchSweepPoint(secondSlaverChannel);
                DicSMU[secondSlaverSession.IpString].ConfigSourceDelay(secondSlaverChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                DicSMU[secondSlaverSession.IpString].ConfigSourceOutputFunction(secondSlaverChannel, 1);
                DicSMU[secondSlaverSession.IpString].Initiate(secondSlaverChannel);
            }


            DicSMU[slaverSession.IpString].Initiate(slaverChannel);
            DicSMU[masterSession.IpString].Initiate(masterChannel);

            DateTime time = DateTime.Now;
            while (true)
            {
                int lret = DicSMU[masterSession.IpString].FetchStatusOperationCondition(masterChannel);
                int lret1 = DicSMU[slaverSession.IpString].FetchStatusOperationCondition(slaverChannel);
                int lret2 = DicSMU[secondSlaverSession.IpString].FetchStatusOperationCondition(secondSlaverChannel);
                if (lret == 1024 && lret1 == 1024 && lret2 == 1024)
                    break;

                if (DateTime.Now.Subtract(time).TotalSeconds > 20)
                {
                    break;
                }
            }

            var readCurData = DicSMU[masterSession.IpString].FetchSweepCurrData(masterChannel);
            var readVoltage = DicSMU[masterSession.IpString].FetchSweepVoltData(masterChannel);

            var readPdData = DicSMU[slaverSession.IpString].FetchSweepCurrData(slaverChannel);
            var readMpdData = DicSMU[secondSlaverSession.IpString].FetchSweepCurrData(secondSlaverChannel);

          //  VoltData = readVoltage.Select(x => Math.Round(x * 1, 6)).ToList();

            MpdData = readMpdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            PdData = readPdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            CurrentData = readCurData.Select(x => Math.Round(x * 1000, 6)).ToList();


            DicSMU[secondSlaverSession.IpString].ConfigSyncModeEnable(secondSlaverChannel, 0);
            DicSMU[slaverSession.IpString].ConfigSyncModeEnable(slaverChannel, 0);
            DicSMU[masterSession.IpString].ConfigSyncModeEnable(masterChannel, 0);

            DicSMU[secondSlaverSession.IpString].ConfigSourceOutputFunction(secondSlaverChannel, 0);
            DicSMU[slaverSession.IpString].ConfigSourceOutputFunction(slaverChannel, 0);
            DicSMU[masterSession.IpString].ConfigSourceOutputFunction(masterChannel, 0);
            //EndLd(StructConfig.SlaverSessionName);
            //EndLd(StructConfig.SecondSlaverSessionName);
            //EndLd(StructConfig.MasterSessionName);

        }


        public void EAIRSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData)
        {
            double startVolt = StructConfig.StartCureent;
            double endVolt = StructConfig.StopCurrent;
            double stepVolt = StructConfig.StepCurrent;
            int points = (int)Math.Abs((startVolt - endVolt) / stepVolt) + 1;
            double[] sequence = new double[points];
            VoltData.Clear();
            for (int ii = 0; ii < points; ii++)
            {
                sequence[ii] = startVolt + stepVolt * ii;
                VoltData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
            }

            int masterChannel = 0;
            var masterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
    
            if (masterSession == null)
                return;
            var voltageOffset = 0;
            if (DicSMU.ContainsKey(masterSession.IpString))
            {
                masterChannel = Convert.ToInt16(masterSession.Channel);
                DicSMU[masterSession.IpString].ClearScpiCommandLog();
                DicSMU[masterSession.IpString].ConfigInternalSyncMode(masterChannel, SyncMode.MAST);
                DicSMU[masterSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                //配置内部同步
                DicSMU[masterSession.IpString].configSourceSync(masterChannel, false);
                DicSMU[masterSession.IpString].ConfigSyncModeEnable(masterChannel, 1);

                DicSMU[masterSession.IpString].ConfigVoltOperateMode(masterChannel, SourceMode.SWE);
                DicSMU[masterSession.IpString].ConfigSweepSpacing(masterChannel, SpacMode.LIN);
                DicSMU[masterSession.IpString].ConfigFunctionShape(masterChannel, stelightStdSMUApi.FunctionShape.DC);

                DicSMU[masterSession.IpString].ConfigSourceTransSpeed(masterChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[masterSession.IpString].ConfigSourceMode(masterChannel, Function.VOLT);
                DicSMU[masterSession.IpString].ConfigSenseMode(masterChannel, 1);



                DicSMU[masterSession.IpString].ConfigVoltageRange(masterChannel, StructConfig.MasterSensRange);
                DicSMU[masterSession.IpString].ConfigCurrentRange(masterChannel, StructConfig.MasterCurrentRange / 1000);

                DicSMU[masterSession.IpString].ConfigSourceCurrentClampAmplitude(masterChannel, StructConfig.MasterCurrentRange / 1000);

                DicSMU[masterSession.IpString].ConfigNPLC(masterChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU[masterSession.IpString].ConfigSweepStart(masterChannel, Function.VOLT, startVolt + voltageOffset);
                DicSMU[masterSession.IpString].ConfigSweepStop(masterChannel, Function.VOLT, endVolt + voltageOffset);
                DicSMU[masterSession.IpString].ConfigSweepStep(masterChannel, Function.VOLT, stepVolt);
                points = DicSMU[masterSession.IpString].FetchSweepPoint(masterChannel);
                DicSMU[masterSession.IpString].ConfigSweepInitial(masterChannel, Function.VOLT, 0);
                DicSMU[masterSession.IpString].ConfigSweepFinal(masterChannel, Function.VOLT, 0);
                DicSMU[masterSession.IpString].ConfigSweepPoint(masterChannel, points);
                DicSMU[masterSession.IpString].ConfigTrigCount(masterChannel, points);
                DicSMU[masterSession.IpString].ConfigSourceDelay(masterChannel, (double)StructConfig.SourceDelay / 1000);
                DicSMU[masterSession.IpString].ConfigSourceOutputFunction(masterChannel, 1);
            }

            DicSMU[masterSession.IpString].Initiate(masterChannel);

            DateTime time = DateTime.Now;
            while (true)
            {
                int lret = DicSMU[masterSession.IpString].FetchStatusOperationCondition(masterChannel);
                if (lret == 1024)
                    break;

                if (DateTime.Now.Subtract(time).TotalSeconds > 20)
                {
                    break;
                }
            }

            var readCurData = DicSMU[masterSession.IpString].FetchSweepCurrData(masterChannel);
            var readVoltage = DicSMU[masterSession.IpString].FetchSweepVoltData(masterChannel);
            CurrentData = readCurData.Select(x => Math.Round(x * 1000, 6)).ToList();

            DicSMU[masterSession.IpString].ConfigSyncModeEnable(masterChannel, 0);
            DicSMU[masterSession.IpString].ConfigSourceOutputFunction(masterChannel, 0);
        }



        public void StartDCStepSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage)
        {
            //  for (int n = 0; n < SMUConfig.SMUSweepTimes; n++)
            {
                bool SingleSmu = false;

                System.Diagnostics.Stopwatch wst = new System.Diagnostics.Stopwatch();
                wst.Start();
                double StartCurrent = 0;
                double EndCurrent = 0;
                double StepCurrnt = 0;
                int Points = 0;
                StartCurrent = StructConfig.StartCureent / 1000;
                EndCurrent = StructConfig.StopCurrent / 1000;
                StepCurrnt = StructConfig.StepCurrent / 1000;
                if (StepCurrnt == 0) StepCurrnt = 0.5 / 1000;
                Points = (int)((EndCurrent - StartCurrent) / StepCurrnt) + 1;
                double[] sequence = new double[Points];



                //Master
                int MasterChannel = 0;
                int SlaverChannel = 0;
                int SecondSlaverChannel = 0;
                //Master Ch1 Source Setting
                if (SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString))
                    {
                        MasterChannel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).Channel);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigFunctionShape(MasterChannel, stelightStdSMUApi.FunctionShape.DC);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSyncModeEnable(MasterChannel, 0);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigVoltOperateMode(MasterChannel, SourceMode.FIX);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigCurrentRange(MasterChannel, (double)StructConfig.MasterCurrentRange / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigVoltageRange(MasterChannel, StructConfig.MasterSensRange);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceVoltageClampAmplitude(MasterChannel, 3);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceMode(MasterChannel, Function.CURR);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigNPLC(MasterChannel, (double)StructConfig.Pd2NPLC / 20);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceDelay(MasterChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceCurrentAmplitude(MasterChannel, StartCurrent / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceOutputFunction(MasterChannel, 1);
                    }
                }
                //CH2 Setting
                if (SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString))
                    {
                        SlaverChannel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).Channel);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigFunctionShape(SlaverChannel, stelightStdSMUApi.FunctionShape.DC);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSyncModeEnable(SlaverChannel, 0);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigCurrOperateMode(SlaverChannel, SourceMode.FIX);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigVoltageRange(SlaverChannel, 10);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigCurrentRange(SlaverChannel, (double)StructConfig.FrontPdRange / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceCurrentClampAmplitude(SlaverChannel, StructConfig.FrontPdRange / 1000 + 0.05);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceMode(SlaverChannel, Function.VOLT);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceVoltageAmplitude(SlaverChannel, SlaveRevseVoltage);

                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigNPLC(SlaverChannel, (double)StructConfig.Pd2NPLC / 20);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceDelay(SlaverChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceOutputFunction(SlaverChannel, 1);
                    }
                }
                if (SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName) != null && SingleSmu == false)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString))
                    {
                        SecondSlaverChannel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).Channel);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigFunctionShape(SecondSlaverChannel, stelightStdSMUApi.FunctionShape.DC);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSyncModeEnable(SecondSlaverChannel, 0);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigCurrOperateMode(SecondSlaverChannel, SourceMode.FIX);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigVoltageRange(SecondSlaverChannel, 10);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigCurrentRange(SecondSlaverChannel, (double)StructConfig.FrontPdRange / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceCurrentClampAmplitude(SecondSlaverChannel, StructConfig.FrontPdRange / 1000 + 0.05);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceMode(SecondSlaverChannel, Function.VOLT);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceVoltageAmplitude(SecondSlaverChannel, SlaveRevseVoltage);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigNPLC(SecondSlaverChannel, (double)StructConfig.Pd2NPLC / 20);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceDelay(SecondSlaverChannel, (double)StructConfig.Pd1SourceDelay / 1000);

                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceOutputFunction(SecondSlaverChannel, 1);
                    }
                }
                for (int ii = 0; ii < Points; ii++)
                {
                    sequence[ii] = StartCurrent + StepCurrnt * ii;
                    CurrentData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);

                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceCurrentAmplitude(MasterChannel, sequence[ii]);
                    System.Threading.Thread.Sleep(100);
                    VoltData.Add(DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].FetchSenseVoltage(MasterChannel) / 1000);
                    PdData.Add(DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].FetchSenseVoltage(SlaverChannel) * 1000);
                    RearPd.Add(DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].FetchSenseVoltage(SecondSlaverChannel) * 1000);

                }
                DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName).IpString].ConfigSourceOutputFunction(MasterChannel, 0);
                DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName).IpString].ConfigSourceOutputFunction(SlaverChannel, 0);
                DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName).IpString].ConfigSourceOutputFunction(SecondSlaverChannel, 0);
                //EndLd(StructConfig.SlaverSessionName);
                //EndLd(StructConfig.SecondSlaverSessionName);
                //EndLd(StructConfig.MasterSessionName);

            }
        }




        public double ReadNormalVoltage(string resourceName)
        {
            double value = 0;
            try
            {
                

                if (SMUConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString))
                    {
                        int channel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).Channel);
                        return DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].FetchSenseVoltage(channel);
                    }
                }
             
            }
            catch (Exception)
            {

              //  throw;
            }
            return Math.Round(value, 12);
        }

        public double ReadNormalCurrent(string resourceName)
        {
            double value = 0;
            // int channel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).Channel);
            if (SMUConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
            {
                var source = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (DicSMU.ContainsKey(source.IpString))
                {
                    int channel = Convert.ToInt16(source.Channel);

                    var cur = DicSMU[source.IpString].FetchSenseCurrent(channel);
                    return cur;
                }
            }
            return Math.Round(value, 12);

        }

        public void SetOutputStatus(string resourceName, int status)
        {
            try
            {
                if (SMUConfig.SMU.Find(e => e.DeviceName.ToUpper() == resourceName.ToUpper()) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName.ToUpper() == resourceName.ToUpper()).IpString))
                    {
                        int channel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName.ToUpper() == resourceName.ToUpper()).Channel);

                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName.ToUpper() == resourceName.ToUpper()).IpString].ConfigSourceOutputFunction(channel, (int)status); ;
                    }
                }

            }
            catch (Exception)
            {

             //   throw;
            }
     
        }

        public void EndPulseLd()
        {
            try
            {

            }
            catch
            { }
        }
        public void EndLd(string resourceName)
        {
            try
            {
                // int Channel =Convert.ToInt16( resourceName.Substring(2, 1));
                if (SMUConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString))
                    {
                        int Channel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).Channel);

                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceOutputFunction(Channel, 0);
                        // return DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].FetchSenseVoltage(Channel);
                    }
                }
            }
            catch
            { }
        }
        public void StartPluseLd(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double PulseOnTime, double PulseOffTime, int TimesCount = 10000)
        {

        }
        public void StartLd(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double CurrentRange = 100)
        {

            try
            {
                // int Channel =Convert.ToInt16( resourceName.Substring(2, 1));
                if (SMUConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString))
                    {
                        int Channel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).Channel);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigFunctionShape(Channel, stelightStdSMUApi.FunctionShape.DC);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSyncModeEnable(Channel, 0);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigVoltOperateMode(Channel, SourceMode.FIX);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigCurrentRange(Channel, (double)CurrentRange / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigVoltageRange(Channel, 10);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceVoltageClampAmplitude(Channel, VoltLimit);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceMode(Channel, Function.CURR);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceCurrentAmplitude(Channel, CurrentLev / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceOutputFunction(Channel, 1);
                        // return DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].FetchSenseVoltage(Channel);
                    }
                }
            }
            catch
            { }
        }
        public void StartVolt(string resourceName, string ChannelName, double VoltLev, double CurrentRange = 1000, double VoltRange = 10, double CurrentClamp = 1000, double Nplc = 1)
        {

            if (SMUConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
            {
                if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString))
                {
                    int Channel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).Channel);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigFunctionShape(Channel, stelightStdSMUApi.FunctionShape.DC);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSyncModeEnable(Channel, 0);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigNPLC(Channel, Nplc);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigCurrOperateMode(Channel, SourceMode.FIX);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigVoltageRange(Channel, (double)VoltRange);
                    if (Math.Abs(VoltLev) < 1)
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigVoltageRange(Channel, 1);
                    if (Math.Abs(VoltLev) < 0.1)
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigVoltageRange(Channel, 0.1);


                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigCurrentRange(Channel, (double)(CurrentRange) / 1000);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceCurrentClampAmplitude(Channel, CurrentClamp / 1000);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceMode(Channel, Function.VOLT);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceVoltageAmplitude(Channel, VoltLev);
                    DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceOutputFunction(Channel, 1);
                    // System.Threading.Thread.Sleep(WaitTime);
                    // return DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].FetchSenseCurrent(Channel);
                }
            }
        }

        /// <summary>
        /// 量测电压
        /// </summary>
        /// <param name="resourceName">通道名字</param>
        /// <param name="ChannelName">空</param>
        /// <param name="CurrentLev">钳制电流</param>
        /// <param name="VoltLimit">钳制电压</param>
        /// <param name="CurrentRange">电压范围</param>
        /// <param name="VoltRange">电流范围</param>
        /// <param name="WaitTime">上电后等待时间</param>
        /// <param name="Nplc">测试时间</param>
        /// <returns></returns>
        public double MeasureVolt(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double CurrentRange = 0.1, double VoltRange = 10, int WaitTime = 0, double Nplc = 1)
        {
            try
            {
                // int Channel =Convert.ToInt16( resourceName.Substring(2, 1));
                if (SMUConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString))
                    {
                        int Channel = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).Channel);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigFunctionShape(Channel, stelightStdSMUApi.FunctionShape.DC);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigNPLC(Channel, Nplc);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSyncModeEnable(Channel, 0);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigVoltOperateMode(Channel, SourceMode.FIX);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigCurrentRange(Channel, (double)CurrentRange / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigVoltageRange(Channel, VoltRange);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceVoltageClampAmplitude(Channel, VoltLimit);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceMode(Channel, Function.CURR);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceCurrentAmplitude(Channel, CurrentLev / 1000);
                        DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].ConfigSourceOutputFunction(Channel, 1);
                        System.Threading.Thread.Sleep(WaitTime);
                        return DicSMU[SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString].FetchSenseVoltage(Channel);
                    }
                }
            }
            catch
            { }
            return 0;
        }

  /// <summary>
  /// 量测电流
  /// </summary>
  /// <param name="resourceName">通道名字</param>
  /// <param name="ChannelName">空</param>
  /// <param name="VoltLev">电压钳制</param>
  /// <param name="CurrentLimit">电流钳制</param>
  /// <param name="VoltRange">电压范围</param>
  /// <param name="CurrentRange">电流范围</param>
  /// <param name="WaitTime">等待时间</param>
  /// <param name="Nplc">测试时间</param>
  /// <returns></returns>
        public double MeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit, double VoltRange = 10, double CurrentRange = 0.1, int WaitTime = 0, double Nplc = 1)
        {

            var smu = SMUConfig.SMU.Find(e => e.DeviceName.ToUpper() == resourceName.ToUpper());
            // int Channel = Convert.ToInt16(resourceName.Substring(2, 1));
            if (smu != null)
            {
                if (DicSMU.ContainsKey(smu.IpString))
                {
                    int Channel = Convert.ToInt16(smu.Channel);
                    DicSMU[smu.IpString].ConfigFunctionShape(Channel, stelightStdSMUApi.FunctionShape.DC);
                    DicSMU[smu.IpString].ConfigSyncModeEnable(Channel, 0);
                    DicSMU[smu.IpString].ConfigNPLC(Channel, Nplc);
                    DicSMU[smu.IpString].ConfigCurrOperateMode(Channel, SourceMode.FIX);
                    DicSMU[smu.IpString].ConfigVoltageRange(Channel, (double)VoltRange);
                    DicSMU[smu.IpString].ConfigCurrentRange(Channel, (double)CurrentRange / 1000);
                    DicSMU[smu.IpString].ConfigSourceCurrentClampAmplitude(Channel, CurrentLimit / 1000);
                    DicSMU[smu.IpString].ConfigSourceMode(Channel, Function.VOLT);
                    DicSMU[smu.IpString].ConfigSourceVoltageAmplitude(Channel, VoltLev);
                    DicSMU[smu.IpString].ConfigSourceOutputFunction(Channel, 1);
                    System.Threading.Thread.Sleep(WaitTime);
                    return DicSMU[smu.IpString].FetchSenseCurrent(Channel);
                }
            }
            return 0;
        }


        public double ChangeVolteageMeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit, double VoltRange = 10, double CurrentRange = 0.1, int WaitTime = 0, double Nplc = 1)
        {

            var smu = SMUConfig.SMU.Find(e => e.DeviceName.ToUpper() == resourceName.ToUpper());
            // int Channel = Convert.ToInt16(resourceName.Substring(2, 1));
            if (smu != null)
            {
                if (DicSMU.ContainsKey(smu.IpString))
                {
                    int Channel = Convert.ToInt16(smu.Channel);
                   
                    DicSMU[smu.IpString].ConfigSourceVoltageAmplitude(Channel, VoltLev);
                    System.Threading.Thread.Sleep(WaitTime);
                    return DicSMU[smu.IpString].FetchSenseCurrent(Channel);
                }
            }
            return 0;
        }
        public void SOASweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData,
       ref List<double> PdData, ref List<double> MpdData,
       double LDCur, double EAVolt, double PdVolt, double MpdVolt)
        {
            double startCur = StructConfig.StartCureent;
            double endCur = StructConfig.StopCurrent;
            double stepCur = StructConfig.StepCurrent;
            int points = (int)Math.Abs(Math.Round((startCur - endCur) / stepCur)) + 1;
            double[] sequence = new double[points];
            for (int ii = 0; ii < points; ii++)
            {
                sequence[ii] = startCur + stepCur * ii;
                CurrentData.Add(startCur + stepCur * ii);
            }

            //Master
            int firstChannel = 0;
            int secondChannel = 0;
            int thirdChannel = 0;
            int fourthChannel = 0;
            int fifthChannel = 0;

            //SOA
            var firstSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            //LD
            var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            //PD
            var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            //EA
            var fourthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
            //MPD
            var fifthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);

            if (secondSession == null || fourthSession == null)
                return;

            List<SingleSMUNConfig> smuList = new List<SingleSMUNConfig>();
            smuList.Add(firstSession);
            smuList.Add(secondSession);
            smuList.Add(thirdSession);
            smuList.Add(fourthSession);
            smuList.Add(fifthSession);

            //LD
            if (DicSMU.ContainsKey(secondSession.IpString))
            {
                secondChannel = Convert.ToInt16(secondSession.Channel);
                DicSMU[secondSession.IpString].ConfigInternalSyncMode(secondChannel, SyncMode.MAST);
                DicSMU[secondSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[secondSession.IpString].configSourceSync(secondChannel, false);
                DicSMU[secondSession.IpString].ConfigSyncModeEnable(secondChannel, 1);

                DicSMU[secondSession.IpString].ConfigCurrOperateMode(secondChannel, SourceMode.SWE);
                DicSMU[secondSession.IpString].ConfigSweepSpacing(secondChannel, SpacMode.LIN);
                DicSMU[secondSession.IpString].ConfigFunctionShape(secondChannel, FunctionShape.DC);

                DicSMU[secondSession.IpString].ConfigSourceTransSpeed(secondChannel, Function.CURR, TransientSpeed.FAST);
                DicSMU[secondSession.IpString].ConfigSourceMode(secondChannel, Function.CURR);
                DicSMU[secondSession.IpString].ConfigSenseMode(secondChannel, 1);

                DicSMU[secondSession.IpString].ConfigVoltageRange(secondChannel, 10);
                DicSMU[secondSession.IpString].ConfigCurrentRange(secondChannel, StructConfig.MasterCurrentRange / 1000);
                //   DicSMU[secondSession.IpString].ConfigSourceCurrentClampAmplitude(secondChannel, StructConfig.MasterCurrentRange / 1000);
                DicSMU[secondSession.IpString].ConfigSourceCurrentClampAmplitude(secondChannel, Math.Abs(LDCur / 1000 * 1.2));
                DicSMU[firstSession.IpString].ConfigSourceVoltageClampAmplitude(secondChannel, 3);

                DicSMU[secondSession.IpString].ConfigSweepStart(secondChannel, Function.CURR, LDCur / 1000);
                DicSMU[secondSession.IpString].ConfigSweepStop(secondChannel, Function.CURR, LDCur / 1000);
                DicSMU[secondSession.IpString].ConfigSweepStep(secondChannel, Function.CURR, 0);
                DicSMU[secondSession.IpString].ConfigSweepInitial(secondChannel, Function.CURR, 0);
                DicSMU[secondSession.IpString].ConfigSweepFinal(secondChannel, Function.CURR, 0);
                DicSMU[secondSession.IpString].ConfigSweepPoint(secondChannel, points);
                DicSMU[secondSession.IpString].ConfigTrigCount(secondChannel, points);
                DicSMU[secondSession.IpString].ConfigNPLC(secondChannel, (double)StructConfig.SourceNPLC);
                DicSMU[secondSession.IpString].ConfigSourceDelay(secondChannel, (double)StructConfig.SourceDelay / 1000);

            }

            //PD
            if (DicSMU.ContainsKey(thirdSession.IpString))
            {
                thirdChannel = Convert.ToInt16(thirdSession.Channel);
                DicSMU[thirdSession.IpString].configSourceSync(thirdChannel, false);
                DicSMU[thirdSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[thirdSession.IpString].ConfigInternalSyncMode(thirdChannel, SyncMode.SLAV);
                DicSMU[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                DicSMU[thirdSession.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                DicSMU[thirdSession.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                DicSMU[thirdSession.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                DicSMU[thirdSession.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[thirdSession.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                DicSMU[thirdSession.IpString].ConfigSenseMode(thirdChannel, 1);

                DicSMU[thirdSession.IpString].ConfigVoltageRange(thirdChannel, 1);
                DicSMU[thirdSession.IpString].ConfigCurrentRange(thirdChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[thirdSession.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[firstSession.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, 3);

                DicSMU[thirdSession.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, PdVolt);
                DicSMU[thirdSession.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, 0);
                DicSMU[thirdSession.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, PdVolt);
                DicSMU[thirdSession.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, 0);
                DicSMU[thirdSession.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                DicSMU[thirdSession.IpString].ConfigSweepPoint(thirdChannel, points);
                DicSMU[thirdSession.IpString].ConfigTrigCount(thirdChannel, points);

                DicSMU[thirdSession.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC);
                DicSMU[thirdSession.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);
            }

            //EA
            if (DicSMU.ContainsKey(fourthSession.IpString))
            {
                fourthChannel = Convert.ToInt16(fourthSession.Channel);
                DicSMU[fourthSession.IpString].configSourceSync(fourthChannel, false);
                DicSMU[fourthSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[fourthSession.IpString].ConfigInternalSyncMode(fourthChannel, SyncMode.MAST);
                DicSMU[fourthSession.IpString].ConfigSyncModeEnable(fourthChannel, 1);

                DicSMU[fourthSession.IpString].ConfigVoltOperateMode(fourthChannel, SourceMode.SWE);
                DicSMU[fourthSession.IpString].ConfigSweepSpacing(fourthChannel, SpacMode.LIN);
                DicSMU[fourthSession.IpString].ConfigFunctionShape(fourthChannel, FunctionShape.DC);
                DicSMU[fourthSession.IpString].ConfigSourceTransSpeed(fourthChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[fourthSession.IpString].ConfigSourceMode(fourthChannel, Function.VOLT);
                DicSMU[fourthSession.IpString].ConfigSenseMode(fourthChannel, 1);

                double voltRange = VoltOutRange(EAVolt * 1000);
                DicSMU[fourthSession.IpString].ConfigVoltageRange(fourthChannel, voltRange);
                DicSMU[fourthSession.IpString].ConfigSourceVoltageClampAmplitude(fourthChannel, voltRange);
                DicSMU[fourthSession.IpString].ConfigCurrentRange(fourthChannel, 1);
                DicSMU[fourthSession.IpString].ConfigSourceCurrentClampAmplitude(fourthChannel, 1);

                DicSMU[fourthSession.IpString].ConfigSweepStart(fourthChannel, Function.VOLT, EAVolt);
                DicSMU[fourthSession.IpString].ConfigSweepStep(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepStop(fourthChannel, Function.VOLT, EAVolt);
                DicSMU[fourthSession.IpString].ConfigSweepInitial(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepFinal(fourthChannel, Function.VOLT, 0);
                DicSMU[fourthSession.IpString].ConfigSweepPoint(fourthChannel, points);
                DicSMU[fourthSession.IpString].ConfigTrigCount(fourthChannel, points);
                DicSMU[fourthSession.IpString].ConfigNPLC(fourthChannel, (double)StructConfig.SourceNPLC);
                DicSMU[fourthSession.IpString].ConfigSourceDelay(fourthChannel, (double)StructConfig.Pd1SourceDelay / 1000);
            }
            //MPD
            if (DicSMU.ContainsKey(fifthSession.IpString))
            {
                fifthChannel = Convert.ToInt16(fifthSession.Channel);
                DicSMU[fifthSession.IpString].configSourceSync(fifthChannel, false);
                DicSMU[fifthSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                DicSMU[fifthSession.IpString].ConfigInternalSyncMode(fifthChannel, SyncMode.SLAV);
                DicSMU[fifthSession.IpString].ConfigSyncModeEnable(fifthChannel, 1);

                DicSMU[fifthSession.IpString].ConfigVoltOperateMode(fifthChannel, SourceMode.SWE);
                DicSMU[fifthSession.IpString].ConfigSweepSpacing(fifthChannel, SpacMode.LIN);
                DicSMU[fifthSession.IpString].ConfigFunctionShape(fifthChannel, FunctionShape.DC);
                DicSMU[fifthSession.IpString].ConfigSourceTransSpeed(fifthChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU[fifthSession.IpString].ConfigSourceMode(fifthChannel, Function.VOLT);
                DicSMU[fifthSession.IpString].ConfigSenseMode(fifthChannel, 1);

                DicSMU[fifthSession.IpString].ConfigVoltageRange(fifthChannel, 1);
                DicSMU[firstSession.IpString].ConfigSourceVoltageClampAmplitude(fifthChannel, 3);
                DicSMU[fifthSession.IpString].ConfigCurrentRange(fifthChannel, StructConfig.FrontPdRange / 1000);
                DicSMU[fifthSession.IpString].ConfigSourceCurrentClampAmplitude(fifthChannel, StructConfig.FrontPdRange / 1000);

                DicSMU[fifthSession.IpString].ConfigSweepStart(fifthChannel, Function.VOLT, MpdVolt);
                DicSMU[fifthSession.IpString].ConfigSweepStep(fifthChannel, Function.VOLT, 0);
                DicSMU[fifthSession.IpString].ConfigSweepStop(fifthChannel, Function.VOLT, MpdVolt);
                DicSMU[fifthSession.IpString].ConfigSweepInitial(fifthChannel, Function.VOLT, 0);
                DicSMU[fifthSession.IpString].ConfigSweepFinal(fifthChannel, Function.VOLT, 0);
                DicSMU[fifthSession.IpString].ConfigSweepPoint(fifthChannel, points);
                DicSMU[fifthSession.IpString].ConfigTrigCount(fifthChannel, points);
                DicSMU[fifthSession.IpString].ConfigNPLC(fifthChannel, (double)StructConfig.SourceNPLC);
                DicSMU[fifthSession.IpString].ConfigSourceDelay(fifthChannel, (double)StructConfig.Pd1SourceDelay / 1000);

            }

            //SOA
            if (DicSMU.ContainsKey(firstSession.IpString))
            {
                firstChannel = Convert.ToInt16(firstSession.Channel);
                DicSMU[firstSession.IpString].ConfigInternalSyncMode(firstChannel, SyncMode.MAST);
                DicSMU[firstSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                DicSMU[firstSession.IpString].configSourceSync(firstChannel, true);
                DicSMU[firstSession.IpString].ConfigSyncModeEnable(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigCurrOperateMode(firstChannel, SourceMode.SWE);
                DicSMU[firstSession.IpString].ConfigSweepSpacing(firstChannel, SpacMode.LIN);
                DicSMU[firstSession.IpString].ConfigFunctionShape(firstChannel, FunctionShape.DC);

                DicSMU[firstSession.IpString].ConfigSourceTransSpeed(firstChannel, Function.CURR, TransientSpeed.FAST);
                DicSMU[firstSession.IpString].ConfigSourceMode(firstChannel, Function.CURR);
                DicSMU[firstSession.IpString].ConfigSenseMode(firstChannel, 1);

                DicSMU[firstSession.IpString].ConfigVoltageRange(firstChannel, 10);
                DicSMU[firstSession.IpString].ConfigCurrentRange(firstChannel, StructConfig.MasterCurrentRange / 1000);
                DicSMU[firstSession.IpString].ConfigSourceCurrentClampAmplitude(firstChannel, StructConfig.MasterCurrentRange / 1000);
                DicSMU[firstSession.IpString].ConfigSourceVoltageClampAmplitude(firstChannel, 3);

                DicSMU[firstSession.IpString].ConfigSweepStart(firstChannel, Function.CURR, startCur / 1000);
                DicSMU[firstSession.IpString].ConfigSweepStop(firstChannel, Function.CURR, endCur / 1000);
                DicSMU[firstSession.IpString].ConfigSweepStep(firstChannel, Function.CURR, stepCur / 1000);
                DicSMU[firstSession.IpString].ConfigSweepInitial(firstChannel, Function.CURR, 0);
                DicSMU[firstSession.IpString].ConfigSweepFinal(firstChannel, Function.CURR, 0);
                DicSMU[firstSession.IpString].ConfigSweepPoint(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigTrigCount(firstChannel, points);
                DicSMU[firstSession.IpString].ConfigNPLC(firstChannel, (double)StructConfig.SourceNPLC);
                DicSMU[firstSession.IpString].ConfigSourceDelay(firstChannel, (double)StructConfig.SourceDelay / 1000);

            }

            TryConfigOutPut(smuList, 1);
            //      FetchSweepConfigLog(firstSession, Function.CURR);

            DicSMU[fifthSession.IpString].Initiate(fifthChannel);
            DicSMU[fourthSession.IpString].Initiate(fourthChannel);
            DicSMU[thirdSession.IpString].Initiate(thirdChannel);
            DicSMU[secondSession.IpString].Initiate(secondChannel);
            System.Threading.Thread.Sleep(100);
            DicSMU[firstSession.IpString].Initiate(firstChannel);
            DateTime time = DateTime.Now;
            while (true)
            {
                int lret5 = DicSMU[firstSession.IpString].FetchStatusOperationCondition(firstChannel);
                int lret1 = DicSMU[secondSession.IpString].FetchStatusOperationCondition(secondChannel);
                int lret2 = DicSMU[fourthSession.IpString].FetchStatusOperationCondition(fourthChannel);
                int lret3 = DicSMU[thirdSession.IpString].FetchStatusOperationCondition(thirdChannel);
                int lret4 = DicSMU[fifthSession.IpString].FetchStatusOperationCondition(fifthChannel);
                if (lret1 == 1024 && lret2 == 1024 && lret3 == 1024 && lret4 == 1024)
                    break;
                if (DateTime.Now.Subtract(time).TotalSeconds > 20)
                {
                    break;
                }
            }

            var readVoltData = DicSMU[firstSession.IpString].FetchSweepVoltData(firstChannel);
            var readPdData = DicSMU[thirdSession.IpString].FetchSweepCurrData(thirdChannel);
            var readMpdData = DicSMU[fifthSession.IpString].FetchSweepCurrData(fifthChannel);

            MpdData = readMpdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            PdData = readPdData.Select(x => Math.Round(x * -1000, 6)).ToList();
            VoltData = readVoltData.Select(x => Math.Round(x * 1000, 6)).ToList();

            DicSMU[fifthSession.IpString].ConfigSyncModeEnable(fifthChannel, 0);
            DicSMU[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 0);
            DicSMU[fourthSession.IpString].ConfigSyncModeEnable(fourthChannel, 0);
            DicSMU[secondSession.IpString].ConfigSyncModeEnable(secondChannel, 0);
            DicSMU[firstSession.IpString].ConfigSyncModeEnable(firstChannel, 0);

            //   TryConfigOutPut(smuList, 0);
        }
        public double VoltOutRange(double VoltRange)
        {
            double volt = Math.Abs(VoltRange);
            if (volt < 100)
                return 0.1;
            if (volt < 1000)
                return 1;
            return 10;
        }

        public void TryConfigOutPut(List<SingleSMUNConfig> Smulist, int Status)
        {
            try
            {
                for (int i = 0; i < Smulist.Count; i++)
                {
                    if (DicSMU.ContainsKey(Smulist[i].IpString))
                    {
                        int chan = Convert.ToInt16(Smulist[i].Channel);
                        DicSMU[Smulist[i].IpString].ConfigSourceOutputFunction(chan, Status);
                    }
                }
                DateTime starTime = DateTime.Now;

                while (true)
                {
                    bool IsOk = true;
                    for (int i = 0; i < Smulist.Count; i++)
                    {
                        if (DicSMU.ContainsKey(Smulist[i].IpString))
                        {
                            int chan = Convert.ToInt16(Smulist[i].Channel);
                            int temp = DicSMU[Smulist[i].IpString].FetchSourceOutputFunction(chan);
                            if (temp != Status)
                            {
                                IsOk = false;
                            }
                        }
                    }
                    if (IsOk) break;
                    if (DateTime.Now.Subtract(starTime).TotalSeconds > 3)
                        break;
                }
                // System.Threading.Thread.Sleep(100);
            }
            catch (Exception e)
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter("C:\\LIV\\Log\\" + DateTime.Now.ToString("yyyy-MM-dd") + "_SMU.log", true))
                {
                    sw.Write(DateTime.Now.ToString() + ">>" + e.Message + Environment.NewLine);
                    sw.Close();
                }
            }
        }
    }
}
