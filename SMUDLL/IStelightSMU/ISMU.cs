using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IStelightSMU
{
    public delegate void OnMessageHandle(string Msg, int ErrorCode);
    public interface ISMU
    {        
        event OnMessageHandle OnMessage;
        bool IsInitial { set; get; }
        bool IsDryRun { set; get; }
        string DemoFile { set; get; }
        SMUConfigCollection SMUConfig { set; get; }
        string SmuConfigPath { set; get; }
        void SMUCommonSetting();
        void InitialSMU();
        void CloseSMU();

        void StartDCSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0);

        void StartPulseSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd);


        void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt);

        void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt);
      
        void EASweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt);

        void EASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt);

        void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData,
                        ref List<double> CurrentData_5Times, ref List<double> VoltData_5Times, ref List<double> PdData_5Times, ref List<double> MpdData_5Times,

            double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0);
      
        bool SetBias_3022F(SweepCurrentStruct StructConfig, double EAVolt);
        void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0);

        void EASweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt, bool SOAEnable = false, double SOACur_mA = 0);

        void EASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt, bool SOAEnable = false, double SOACur_mA = 0);


        void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true);

        void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true);

        void StartDCSweepWithSOA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, ref List<double> SOACurrentData, double SOAVoltage, double initialCurrent = 0, double FinalCurrent = 0);

        void StartSOASweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0);

        void EAPulseSweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt);


        void EASweepWithMpd(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double PdReserveVolt);

        void EASweepWithMpd(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double PdReserveVolt, double LDCur);

        object Get3022F();
        void Set3022F(object value);

        void EAIRSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData);
        void StartDCStepSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage);
        double ReadNormalVoltage(string resourceName);
        double ReadNormalCurrent(string resourceName);
        void SetOutputStatus(string resourceName, int status);
        void EndPulseLd(string resourceName);
        void EndLd(string resourceName);
        void StartPluseLd(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double PulseOnTime, double PulseOffTime, int TimesCount = 10000);
        void StartLd(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double CurrentRange = 1000);
        void StartVolt(string resourceName, string ChannelName, double VoltLev, double CurrentRange = 1000, double VoltRange = 10, double CurrentClamp = 1000, double Nplc = 1);
        double MeasureVolt(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double CurrentRange = 1000, double VoltRange = 10, int WaitTime = 0, double Nplc = 1);
        double MeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit, double VoltRange = 10, double CurrentRange = 100, int WaitTime = 0, double Nplc = 1);
     
        double SetLevVoltLev(string resourceName, string ChannelName, double VoltLev,int WaitTime);
        double MeasureCurrentWithOutConfig(string resourceName, string ChannelName, double VoltLev, double CurrentLimit, double VoltRange = 10, double CurrentRange = 0.1, int WaitTime = 0, double Nplc = 1);

        double ChangeVolteageMeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit, double VoltRange = 10, double CurrentRange = 0.1, int WaitTime = 0, double Nplc = 1);
        void SOASweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false);

        void SOAPulseSweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt);

        void SOASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false);

        void MutilChannelVoltSweep(SweepCurrentStruct StructConfig, ref List<double> LDCurrentData, ref List<double> LDVoltData, ref List<double> EACurrentData, ref List<double> EAVoltData, string NoSweepDev);//Only for hx Rd 漏电流和隔离电阻测试

        void MultichannelCurSweep(SweepCurrentStruct StructConfig, ref List<double> LDCurrentData, ref List<double> LDVoltData, ref List<double> EACurrentData, ref List<double> EAVoltData, bool IsEANeed);

        void CheckMonitorError(string resourceName, string ChannelName, ref string Message);

        void LIVSweepWithCurLimit(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt);

        void LIVSweepWithCurLimit_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt);

        void ResetSMU(string resourceName);

        void StartDCSweepSingle(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0);

        void StartPulseSweepSingle(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0);


        void SOASweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt);
        void SOASweepWithAllByCur(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double LDCur, double EAVolt, double PdVolt, double MpdVolt, bool IsEAEnable = false);

        void LIVSweepWithSOAByVolt(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, ref List<double> SOACurData, double EAVolt, double SOAVolt, double PdVolt, double MpdVolt, bool IsEAEnable = false);


        void SOASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt);


        void StartFFPSweepDC(SweepCurrentStruct StructConfig, double FixValue, int SweepPoint);

        void StartFFPSweepPulse(SweepCurrentStruct StructConfig, double FixValue, int SweepPoint);
 
        void FetchFFPData(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData);

        /// <summary>
        /// LMT:反向电压扫描测试
        /// </summary>
        /// <param name="resourceName">源表</param>
        /// <param name="startV">开始电压：-0.5</param>
        /// <param name="stepV">电压步距：-0.1</param>
        /// <param name="rev_Bias_Max">截至电压：-5V</param>
        /// <param name="limitI">限流</param>
        /// <param name="rangeV">电压量程</param>
        /// <param name="vr_dc_lim">加电电压和回读电压的差值</param>
        /// <param name="delay">加电后延迟进行回读</param>
        /// <returns></returns>
        double LMTReverseVolt(string resourceName, double startV, double stepV, double rev_Bias_Max, double limitI,double rangeV, double vr_dc_lim, int delay, ref List<string> rawCurrent, ref List<string> rawVoltage);

        void LMTConnectivity(string resourceName, double currentLevel, double voltLimit, double voltRange, double currentRange, int waitTime, ref double realCurrent, ref double realVolt);
        string DownLoadScript(double startV, double stepV, double rev_Bias_Max, double limitI, double rangeV, double vr_dc_lim, int delay);

        void LIVVoltSweepWithEA(SweepVoltStruct StructConfig, double MPDBias, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData);

    }
}
