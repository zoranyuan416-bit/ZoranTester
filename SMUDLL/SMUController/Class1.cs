using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using stelightStdSMUApi;
namespace Drive
{
    public class SteSMU_3002 
    {

        private stelightStdSMUApi.StelightSMUApi mySMU1;
        private stelightStdSMUApi.StelightSMUApi mySMU2;
        private object lockobj = new object();
        public SteSMU_3002(string SMUAddress1, string SMUAddress2)
        {
            if (SMUAddress1.Contains("."))
            {
                mySMU1 = new stelightStdSMUApi.StelightSMUApi(SMUAddress1 + "::" + "8807");
            }
            else
            {
                mySMU1 = new stelightStdSMUApi.StelightSMUApi(SMUAddress1);
            }
            if (SMUAddress2.Contains("."))
            {
                mySMU2 = new stelightStdSMUApi.StelightSMUApi(SMUAddress2 + "::" + "8807");
            }
            else
            {
                mySMU2 = new stelightStdSMUApi.StelightSMUApi(SMUAddress2);
            }
            //mySMU1 = new stelightStdSMUApi.StelightSMUApi(SMUAddress1);
            //mySMU2 = new stelightStdSMUApi.StelightSMUApi(SMUAddress2);

            string IDN1 = mySMU1.Identification();
            if (string.IsNullOrEmpty(IDN1))
            {
                throw new Exception("获取SMU1 IDN信息出错");
            }
            string IDN2 = mySMU2.Identification();
            if (string.IsNullOrEmpty(IDN2))
            {
                throw new Exception("获取SMU2 IDN信息出错");
            }
        }
        public void ConfigDriverStrength(int channel, int Strength)
        {
            lock (lockobj)
            {
                switch (Strength)
                {
                    case 0:
                        mySMU1.ConfigSourceTransSpeed(channel, Function.VOLT, TransientSpeed.NORM);
                        mySMU2.ConfigSourceTransSpeed(channel, Function.VOLT, TransientSpeed.NORM);
                        break;
                    case 1:
                        mySMU1.ConfigSourceTransSpeed(channel, Function.VOLT, TransientSpeed.FAST);
                        mySMU2.ConfigSourceTransSpeed(channel, Function.VOLT, TransientSpeed.FAST);
                        break;
                    case 2:
                        mySMU1.ConfigSourceTransSpeed(channel, Function.VOLT, TransientSpeed.SLOW);
                        mySMU2.ConfigSourceTransSpeed(channel, Function.VOLT, TransientSpeed.SLOW);
                        break;
                    default:
                        break;
                }
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="bandWidth"></param>
        public void ConfigBandWidth(int channel, double bandWidth)
        {
            lock (lockobj)
            {

                mySMU1.ConfigNPLC(channel, bandWidth);
                mySMU2.ConfigNPLC(channel, bandWidth);
            }
        }
        public void CloseDevice()
        {
            mySMU1.Clear();
            mySMU2.Clear();
        }

        public void InitialSMU()
        {
            lock (lockobj)
            {
                mySMU1.ConfigVoltageRange(1, 10);
                mySMU1.ConfigVoltageRange(2, 10);
                mySMU2.ConfigVoltageRange(1, 10);
                mySMU2.ConfigVoltageRange(2, 10);
                mySMU1.ConfigSystemSyncMode(SyncMode.MAST);
                mySMU2.ConfigSystemSyncMode(SyncMode.SLAV);
                mySMU1.ConfigInternalSyncMode(1, SyncMode.MAST);
                mySMU1.ConfigInternalSyncMode(2, SyncMode.SLAV);
                mySMU2.ConfigInternalSyncMode(2, SyncMode.MAST);
                mySMU1.ConfigSyncModeEnable(1, 1);
                mySMU1.ConfigSyncModeEnable(2, 1);
                mySMU2.ConfigSyncModeEnable(1, 1);
                mySMU2.ConfigSyncModeEnable(2, 0);
                //result = mySMU1.InitSmuDevice();
                //CheckResult("InitSmuDevice");
                //result = mySMU1.InitSmuConfig();
                //CheckResult("InitSmuConfig");
                //result = mySMU2.InitSmuDevice();
                //CheckResult("InitSmuDevice");
                //result = mySMU2.InitSmuConfig();
                //CheckResult("InitSmuConfig");
            }

        }
        public void ConfigOutputMode(int Channel, OutputMode mode)
        {
            lock (lockobj)
            {
                if (Channel < 3)
                {
                    switch ((int)mode)
                    {
                        case 0:
                            mySMU1.ConfigVoltOperateMode(Channel, SourceMode.FIX);
                            break;
                        case 1:
                            mySMU1.ConfigVoltOperateMode(Channel, SourceMode.SWE);
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch ((int)mode)
                    {
                        case 0:
                            mySMU2.ConfigVoltOperateMode(Channel - 2, SourceMode.FIX);
                            break;
                        case 1:
                            mySMU2.ConfigVoltOperateMode(Channel - 2, SourceMode.SWE);
                            break;
                        default:
                            break;
                    }

                }
            }
        }
        public void SetOutputStatus(int Channel, Status status)
        {
            lock (lockobj)
            {
                if (Channel < 3)
                {
                    mySMU1.ConfigSourceOutputFunction(Channel, (int)status);
                }
                else
                {
                    mySMU2.ConfigSourceOutputFunction(Channel - 2, (int)status);
                }
            }
        }
        public void ConfigSourceMode(int Channel, SMUMode mode)
        {
            lock (lockobj)
            {
                if (Channel < 3)
                {
                    switch ((int)mode)
                    {
                        case 0:
                            mySMU1.ConfigSourceMode(Channel, Function.CURR);
                            break;
                        case 1:
                            mySMU1.ConfigSourceMode(Channel, Function.VOLT);
                            break;
                        case 2:
                            mySMU1.ConfigSourceMode(Channel, Function.CURR);
                            break;
                        case 3:
                            mySMU1.ConfigSourceMode(Channel, Function.VOLT);
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch ((int)mode)
                    {
                        case 0:
                            mySMU2.ConfigSourceMode(Channel - 2, Function.CURR);
                            break;
                        case 1:
                            mySMU2.ConfigSourceMode(Channel - 2, Function.VOLT);
                            break;
                        case 2:
                            mySMU2.ConfigSourceMode(Channel - 2, Function.CURR);
                            break;
                        case 3:
                            mySMU2.ConfigSourceMode(Channel - 2, Function.VOLT);
                            break;
                        default:
                            break;
                    }
                }

            }
        }

        public void ConfigChannelRange(int channel, int range)
        {
            if (channel < 3)
            {
                mySMU1.ConfigCurrentRange(channel, range / 1000);
            }
            else
            {
                mySMU2.ConfigCurrentRange(channel - 2, range / 1000);
            }
        }
        /// <summary>
        /// 设置电流源模式
        /// </summary>
        /// <param name="channel">1-6</param>
        /// <param name="sourceType">V meter 00, V source 01, I source 02, I meter 03</param>
        /// <param name="amplitude">设置unit mV mA</param>
        /// <param name="range">1000/100/10/1 mA,电压源也要设置，如果是电压源模式一般是设置为最大</param>
        /// <param name="camp">钳制电压</param>
        public void SetNormalSource(int channel, int sourceType, double amplitude, double range, double camp)
        {
            lock (lockobj)
            {
                double currrange = 0;
                if (channel < 3)
                {
                    mySMU1.ConfigSyncModeEnable(channel, 0);
                    mySMU1.ConfigSourceOutputFunction(channel, 0);
                    mySMU1.ConfigVoltOperateMode(channel, SourceMode.FIX);
                    mySMU1.FetchCurrentRange(channel, ref currrange);
                    if (currrange != (double)range / 1000)
                    {
                        mySMU1.ConfigCurrentRange(channel, (double)range / 1000);
                    }
                    if (sourceType == 01)
                    {
                        mySMU1.ConfigSourceCurrentClampAmplitude(channel, camp / 1000);
                    }
                    else if (sourceType == 2)
                    {
                        mySMU1.ConfigSourceVoltageClampAmplitude(channel, camp / 1000);
                    }
                    switch (sourceType)
                    {
                        case 0:
                            if (mySMU1.FetchSourceMode(channel) != "CURR")
                            {
                                mySMU1.ConfigSourceMode(channel, Function.CURR);
                            }
                            break;
                        case 1:
                            if (mySMU1.FetchSourceMode(channel) != "VOLT")
                            {
                                mySMU1.ConfigSourceMode(channel, Function.VOLT);
                            }
                            break;
                        case 2:
                            if (mySMU1.FetchSourceMode(channel) != "CURR")
                            {
                                mySMU1.ConfigSourceMode(channel, Function.CURR);
                            }
                            break;
                        case 3:
                            if (mySMU1.FetchSourceMode(channel) != "VOLT")
                            {
                                mySMU1.ConfigSourceMode(channel, Function.VOLT);
                            }
                            break;
                        default:
                            break;
                    }
                    if (sourceType == 01)
                    {
                        mySMU1.ConfigSourceVoltageAmplitude(channel, amplitude / 1000);//V  A
                    }
                    else if (sourceType == 2)
                    {
                        mySMU1.ConfigSourceCurrentAmplitude(channel, amplitude / 1000);//V  A                 
                    }
                    mySMU1.ConfigSourceOutputFunction(channel, 1);
                }
                else
                {
                    mySMU2.ConfigSyncModeEnable(channel - 2, 0);
                    mySMU2.ConfigSourceOutputFunction(channel - 2, 0);
                    mySMU2.ConfigVoltOperateMode(channel - 2, SourceMode.FIX);


                    mySMU2.FetchCurrentRange(channel - 2, ref currrange);
                    if (currrange != (double)range / 1000)
                    {
                        mySMU2.ConfigCurrentRange(channel - 2, (double)range / 1000);
                    }

                    if (sourceType == 01)
                    {
                        mySMU2.ConfigSourceCurrentClampAmplitude(channel - 2, camp / 1000);
                    }
                    else if (sourceType == 2)
                    {
                        mySMU2.ConfigSourceVoltageClampAmplitude(channel - 2, camp / 1000);
                    }
                    switch (sourceType)
                    {
                        case 0:
                            if (mySMU2.FetchSourceMode(channel) != "CURR")
                            {
                                mySMU2.ConfigSourceMode(channel - 2, Function.CURR);
                            }
                            break;
                        case 1:
                            if (mySMU2.FetchSourceMode(channel) != "VOLT")
                            {
                                mySMU2.ConfigSourceMode(channel - 2, Function.VOLT);
                            }
                            break;
                        case 2:
                            if (mySMU2.FetchSourceMode(channel) != "CURR")
                            {
                                mySMU2.ConfigSourceMode(channel - 2, Function.CURR);
                            }
                            break;
                        case 3:
                            if (mySMU2.FetchSourceMode(channel) != "VOLT")
                            {
                                mySMU2.ConfigSourceMode(channel - 2, Function.VOLT);
                            }
                            break;
                        default:
                            break;
                            //case 0:
                            //    mySMU2.ConfigSourceMode(channel - 2, Function.CURR);
                            //    break;
                            //case 1:
                            //    mySMU2.ConfigSourceMode(channel - 2, Function.VOLT);
                            //    break;
                            //case 2:
                            //    mySMU2.ConfigSourceMode(channel - 2, Function.CURR);
                            //    break;
                            //case 3:
                            //    mySMU2.ConfigSourceMode(channel - 2, Function.VOLT);
                            //    break;
                            //default:
                            //    break;
                    }
                    if (sourceType == 01)
                    {
                        mySMU2.ConfigSourceVoltageAmplitude(channel - 2, amplitude / 1000);//V  A
                    }
                    else if (sourceType == 2)
                    {
                        mySMU2.ConfigSourceCurrentAmplitude(channel - 2, amplitude / 1000);//V  A                 
                    }
                    mySMU2.ConfigSourceOutputFunction(channel - 2, 1);
                }
            }
        }
        public void SetChannelOutputOFF(int channel)
        {
            lock (lockobj)
            {
                if (channel < 3)
                {

                    mySMU1.ConfigSyncModeEnable(channel, 0);
                    mySMU1.ConfigSourceOutputFunction(channel, 0);
                }
                else
                {
                    mySMU2.ConfigSyncModeEnable(channel - 2, 0);
                    mySMU2.ConfigSourceOutputFunction(channel - 2, 0);
                }

            }

        }

        public double ReadNormalVoltage(int channel)
        {
            lock (lockobj)
            {
                double value = 0;
                if (channel < 3)
                {
                    System.Diagnostics.Stopwatch SP = new System.Diagnostics.Stopwatch();
                    SP.Start();
                    value = mySMU1.FetchSenseVoltage(channel) * 1000;
                    SP.Stop();
                    string a0 = SP.ElapsedMilliseconds.ToString();
                }
                else
                {
                    value = mySMU2.FetchSenseVoltage(channel - 2) * 1000;
                }
                return Math.Round(value, 12);
            }
        }

        public double ReadNormalCurrent(int channel)
        {
            lock (lockobj)
            {
                double value = 0;
                if (channel < 3)
                {
                    value = mySMU1.FetchSenseCurrent(channel) * 1000;
                }
                else
                {
                    value = mySMU2.FetchSenseCurrent(channel - 2) * 1000;
                }
                return Math.Round(value, 12);
            }

        }
        public double[] FetchSweepData(int Channel, SweepMode mode, int Points)
        {
            lock (lockobj)
            {
                List<double> temp = new List<double>();
                double[] data;
                if (Channel < 3)
                {
                    switch ((int)mode)
                    {
                        case 1:
                            data = mySMU1.FetchSweepVoltData(Channel);
                            break;
                        case 2:
                            data = mySMU1.FetchSweepCurrData(Channel);
                            break;
                        default:
                            data = new double[Points];
                            break;
                    }
                }
                else
                {
                    switch ((int)mode)
                    {
                        case 1:
                            data = mySMU2.FetchSweepVoltData(Channel - 2);
                            break;
                        case 2:
                            data = mySMU2.FetchSweepCurrData(Channel - 2);
                            break;
                        default:
                            data = new double[Points];
                            break;
                    }
                }
                return data.Select(x => Math.Round(x * 1000, 6)).ToArray();
            }
        }

        public int StartGroupSweep(int SourceChannel, int GroupID, double StartCurrent, double EndCurrent, double StepCurrent, int delay, ref List<double> sweepList)
        {

            lock (lockobj)
            {

                //mySMU1.ConfigSourceMode(SourceChannel, Function.VOLT);
                //api.ConfigVoltOperateMode(SourceChannel, SourceMode.SWE);
                //api.ConfigSweepSpacing(SourceChannel, SpacMode.LIN);
                //api.ConfigSourceDelay(SourceChannel, 0.001);
                //api.ConfigSweepInitial(SourceChannel, Function.VOLT, 0);
                //api.ConfigSweepFinal(SourceChannel, Function.VOLT, 0);
                //api.ConfigSweepStart(SourceChannel, Function.VOLT, 0);
                //api.ConfigSweepStop(SourceChannel, Function.VOLT, 1);
                //api.ConfigSweepPoint(SourceChannel, 1000);
                //api.ConfigTrigCount(SourceChannel, 1000);
                //api.ConfigSourceOutputFunction(SourceChannel, 1);
                //api.Initiate(channel);
                //SetChannelOutputOFF(SourceChannel);

                //int nullListCount = (int)Math.Abs((StartCurrent - EndCurrent) / StepCurrent) - 1;
                //sweepList = new List<double>();
                //for (int i = 0; i < nullListCount; i++)
                //{
                //    sweepList.Add(StartCurrent + StepCurrent * (i + 1));
                //}

                //int result = mySMU.ConfigSweepChannelGroupId(SourceChannel, GroupID);

                //result = mySMU.ConfigSweepGroupDelay(GroupID, delay);
                //CheckResult("ConfigSweepGroupDelay");
                //result = mySMU.ConfigGroupSweepPointNumber(GroupID, nullListCount);
                //CheckResult("ConfigGroupSweepPointNumber");

                //result = mySMU.ConfigOutputMode(SourceChannel, 0x01);//0x01 sweep 0x00 normal
                //CheckResult("ConfigOutputMode");
                //if (EndCurrent > 200)
                //{
                //    result = mySMU.ConfigSweepRange(SourceChannel, 2000);//current range，1000/100/10/1 mA
                //    CheckResult("ConfigSweepRange");
                //}
                //else
                //{
                //    result = mySMU.ConfigSweepRange(SourceChannel, 200);//current range，1000/100/10/1 mA
                //    CheckResult("ConfigSweepRange");
                //}

                //result = mySMU.ConfigSweepMode(SourceChannel, 0x02);//V meter 00, V source 01, I source 02, I meter 03
                //CheckResult("ConfigSweepMode");
                //result = mySMU.ConfigCurrentSourceListSweep(SourceChannel, StartCurrent, EndCurrent, nullListCount, delay, sweepList);
                //CheckResult("ConfigCurrentSourceListSweep");
                //result = mySMU.ConfigSweepOutputFunction(SourceChannel, 1);//01 enable 00 disable
                //CheckResult("ConfigSweepOutputFunction");

                ////Start Sweep
                //result = mySMU.StartGroupSweep(GroupID);
                //CheckResult("FetchSourceVoltageMeasure");

                //return nullListCount;
                return 0;
            }
        }

        public int StartGroupSweep(int SourceChannel, int PDChannel, int MPDChannel, int GroupID, double StartCurrent, double EndCurrent, double StepCurrent, int delay, ref List<double> sweepList, int PDModle, int Range, double PdVoltage)
        {

            lock (lockobj)
            {

                System.Diagnostics.Stopwatch SP = new System.Diagnostics.Stopwatch();
                SP.Start();
                SetChannelOutputOFF(SourceChannel);
                SP.Stop();
                string a0 = SP.ElapsedMilliseconds.ToString();
                SP.Restart();
                SetChannelOutputOFF(PDChannel - 2);
                SetChannelOutputOFF(MPDChannel);


                mySMU1.ConfigSyncModeEnable(SourceChannel, 1);
                mySMU2.ConfigSyncModeEnable(PDChannel - 2, 1);
                mySMU1.ConfigSyncModeEnable(MPDChannel, 1);
                mySMU2.ConfigSyncModeEnable(2, 0);

                SP.Stop();
                string a1 = SP.ElapsedMilliseconds.ToString();
                SP.Restart();
                //LD config
                if (mySMU1.FetchSourceMode(SourceChannel) != "CURR")
                {
                    mySMU1.ConfigSourceMode(SourceChannel, Function.CURR);
                }
                mySMU1.ConfigVoltOperateMode(SourceChannel, SourceMode.SWE);
                mySMU1.ConfigSweepSpacing(SourceChannel, SpacMode.LIN);

                SP.Stop();
                string a2 = SP.ElapsedMilliseconds.ToString();
                SP.Restart();

                mySMU1.ConfigSweepInitial(SourceChannel, Function.CURR, 0);
                mySMU1.ConfigSweepFinal(SourceChannel, Function.CURR, 0);
                mySMU1.ConfigSweepStart(SourceChannel, Function.CURR, StartCurrent / 1000);
                mySMU1.ConfigSweepStop(SourceChannel, Function.CURR, EndCurrent / 1000);
                mySMU1.ConfigSweepStep(SourceChannel, Function.CURR, StepCurrent / 1000);

                SP.Stop();
                string a3 = SP.ElapsedMilliseconds.ToString();
                SP.Restart();

                int nullListCount = mySMU1.FetchSweepPoint(SourceChannel);
                mySMU1.ConfigTrigCount(SourceChannel, nullListCount);
                sweepList = new List<double>();

                for (int i = 0; i < nullListCount; i++)
                {
                    sweepList.Add(StartCurrent + StepCurrent * i);
                }
                if (EndCurrent > 100)
                {
                    double currrangeLD = 0;
                    mySMU1.FetchCurrentRange(SourceChannel, ref currrangeLD);
                    if (currrangeLD != 1)
                    {
                        mySMU1.ConfigCurrentRange(SourceChannel, 1);//current range
                    }
                }
                else
                {
                    double currrangeLD = 0;
                    mySMU1.FetchCurrentRange(SourceChannel, ref currrangeLD);
                    if (currrangeLD != 0.1)
                    {
                        mySMU1.ConfigCurrentRange(SourceChannel, 0.1);//current range
                    }
                }
                mySMU1.ConfigSourceVoltageClampAmplitude(SourceChannel, 3);
                mySMU1.ConfigSourceOutputFunction(SourceChannel, 1);
                mySMU1.ConfigSourceDelay(SourceChannel, (double)delay / 1000);
                //PD Config
                if (mySMU2.FetchSourceMode(PDChannel - 2) != "VOLT")
                {
                    mySMU2.ConfigSourceMode(PDChannel - 2, Function.VOLT);
                }
                mySMU2.ConfigVoltOperateMode(PDChannel - 2, SourceMode.SWE);
                mySMU2.ConfigSweepSpacing(PDChannel - 2, SpacMode.LIN);

                SP.Stop();
                string a4 = SP.ElapsedMilliseconds.ToString();
                SP.Restart();

                mySMU2.ConfigSweepInitial(PDChannel - 2, Function.VOLT, PdVoltage / 1000);
                mySMU2.ConfigSweepFinal(PDChannel - 2, Function.VOLT, PdVoltage / 1000);
                mySMU2.ConfigSweepStart(PDChannel - 2, Function.VOLT, PdVoltage / 1000);
                mySMU2.ConfigSweepStop(PDChannel - 2, Function.VOLT, PdVoltage / 1000);
                //mySMU2.ConfigSweepInitial(PDChannel - 2, Function.VOLT, PdVoltage / 1000);
                //mySMU2.ConfigSweepFinal(PDChannel - 2, Function.VOLT, PdVoltage / 1000);
                //mySMU2.ConfigSweepStart(PDChannel - 2, Function.VOLT, 0);
                //mySMU2.ConfigSweepStop(PDChannel - 2, Function.VOLT, 5);
                mySMU2.ConfigSweepPoint(PDChannel - 2, nullListCount);
                mySMU2.ConfigTrigCount(PDChannel - 2, nullListCount);
                double currrangePD = 0;
                mySMU2.FetchCurrentRange(PDChannel - 2, ref currrangePD);
                if (currrangePD != (double)Range / 1000)
                {
                    mySMU2.ConfigCurrentRange(PDChannel - 2, (double)Range / 1000);//current range
                }
                mySMU2.ConfigSourceCurrentClampAmplitude(PDChannel - 2, (double)Range / 1000);
                mySMU2.ConfigSourceOutputFunction(PDChannel - 2, 1);
                mySMU2.ConfigSourceDelay(PDChannel - 2, (double)delay / 1000);

                SP.Stop();
                string a5 = SP.ElapsedMilliseconds.ToString();
                SP.Restart();


                // MPD Config
                if (mySMU1.FetchSourceMode(MPDChannel) != "VOLT")
                {
                    mySMU1.ConfigSourceMode(MPDChannel, Function.VOLT);
                }
                mySMU1.ConfigVoltOperateMode(MPDChannel, SourceMode.SWE);
                mySMU1.ConfigSweepSpacing(MPDChannel, SpacMode.LIN);

                mySMU1.ConfigSweepInitial(MPDChannel, Function.VOLT, 0);
                mySMU1.ConfigSweepFinal(MPDChannel, Function.VOLT, 0);
                mySMU1.ConfigSweepStart(MPDChannel, Function.VOLT, 0);
                mySMU1.ConfigSweepStop(MPDChannel, Function.VOLT, 0);
                mySMU1.ConfigSweepPoint(MPDChannel, nullListCount);
                mySMU1.ConfigTrigCount(MPDChannel, nullListCount);
                double currrangeMPD = 0;
                mySMU1.FetchCurrentRange(MPDChannel, ref currrangeMPD);
                if (currrangeMPD != 0.01)
                {
                    mySMU1.ConfigCurrentRange(MPDChannel, 0.01);//current range
                }
                mySMU1.ConfigSourceCurrentClampAmplitude(MPDChannel, 0.01);
                mySMU1.ConfigSourceOutputFunction(MPDChannel, 1);
                mySMU1.ConfigSourceDelay(MPDChannel, (double)delay / 1000);

                SP.Stop();
                string a6 = SP.ElapsedMilliseconds.ToString();
                SP.Restart();

                // Double SPAN = SP.Elapsed.TotalSeconds;
                //Start Sweep
                mySMU2.Initiate(PDChannel - 2);
                mySMU1.Initiate(MPDChannel);
                mySMU1.Initiate(SourceChannel);
                SP.Stop();
                string a7 = SP.ElapsedMilliseconds.ToString();

                return nullListCount;
            }
        }

    }
}
