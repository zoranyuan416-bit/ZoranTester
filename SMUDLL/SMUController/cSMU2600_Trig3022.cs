using IStelightSMU;
using Ivi.Driver;
using NationalInstruments.VisaNS;
using StdSMUApi;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMUController
{
    public class cSMU2600_Trig3022 : ISMU, IDisposable
    {
        [DllImport("winmm")]
        static extern uint timeGetTime(); // 单位：ms
        private MessageBasedSession drive;
        public event IStelightSMU.OnMessageHandle OnMessage;
        public bool IsInitial { get; set; } = false;

        private IStelightSMU.SMUConfigCollection _SMUConfig = new SMUConfigCollection();
        public string DemoFile { get; set; }

        public IStelightSMU.SMUConfigCollection SMUConfig
        {
            get { return _SMUConfig; }
            set { _SMUConfig = value; }
        }

        public string SmuConfigPath { get; set; } = @"C:\LIV\Config";


        public double DFBVoltCamp_V = 3;
        public double EACurCamp_mA = 100;
        public double SOAVoltCamp_V = 3;

        public int SweepTimeOut_s = 30;


        Dictionary<string, MessageBasedSession> DicSMU = new Dictionary<string, MessageBasedSession>();
        Dictionary<string, StdSMUApi.SMUApi> DicSMU3022F = new Dictionary<string, StdSMUApi.SMUApi>();
        IStelightSMU.SMUConfigCollection SMU3022FConfig = new SMUConfigCollection();

        public void InitialSMU()
        {
            if (IsInitial == true) return;
            IsInitial = true;
            DicSMU.Clear();
            SMUConfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(SmuConfigPath + "\\SMUConfig.xml", SMUConfig.GetType());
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
                        //Brain 20250212
                        //// Tsp init 
                        //StringBuilder sbStrs = new StringBuilder();
                        //sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        //drive.Write(sbStrs.ToString());
                        //System.Threading.Thread.Sleep(2000);

                        drive.Write("reset(true)");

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

            DicSMU3022F.Clear();
            SMU3022FConfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(SmuConfigPath + "\\SMU3022FConfig.xml", typeof(SMUConfigCollection));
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
                        string msg = $"SMU connection failed, please check.Error msg:[{exp.Message}]";
                        MessageBox.Show(msg);
                        IsInitial = false;

                    }
                }
            }



        }

        public void CloseSMU()
        {
            for (int i = 0; i < DicSMU.Keys.ToArray().Count(); i++)
            {
                DicSMU[DicSMU.Keys.ToArray()[i]].Clear();
                DicSMU[DicSMU.Keys.ToArray()[i]].Dispose();
            }
        }
        public void SMUCommonSetting()
        {
            try
            {
                for (int i = 0; i < SMUConfig.SMU.Count; i++)
                {
                    var resourceName = SMUConfig.SMU[i].DeviceName;
                    var session = SMUConfig.SMU[i].IpString;
                    string node = SMUConfig.SMU[i].Channel;

                    StringBuilder sbStrs = new StringBuilder();
                    switch (resourceName)
                    {
                        case "Dev1":
                        case "Dev4":
                            {
                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].smua.sense = node[{0}].smua.SENSE_REMOTE \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 1 \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.source.autorangev = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.source.autorangei = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.measure.autorangev = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].smua.measure.autorangei = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.measure.autozero = 0 \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.source.highc = 0 \n", new object[] { node }));//by yxg20251105,关闭highc模式，发散角扫描时会有过冲。
                                //sbStrs.Append(string.Format("node[{0}].smu.digitize.sense = smu.SENSE_4WIRE \n", new object[] { node }));//add_by_yxg

                                DicSMU[session].Write(sbStrs.ToString());

                                //string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { node });
                                //string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { node });

                                //sbStrs = new StringBuilder();

                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { node, ArmTrigger }));

                                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { node }));

                                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
                                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { node, SMU1DioTrig1 }));
                                //DicSMU[session].Write(sbStrs.ToString());
                                break;
                            }

                        case "Dev2":
                        case "Dev5":
                            {
                                break;
                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].dmm.measure.autorange = node[{0}].dmm.OFF \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].defbuffer1.fillmode = node[{0}].buffer.FILL_ONCE \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());

                                string DMM1Trigger2 = string.Format("node[{0}].trigger.EVENT_TIMER2", new object[] { node });
                                string DMM1Trigger1 = string.Format("node[{0}].trigger.EVENT_TIMER1", new object[] { node });
                                string DMM1Trigger3 = string.Format("node[{0}].trigger.EVENT_TIMER3", new object[] { node });

                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].digio.line[1].mode = node[{0}].digio.MODE_TRIGGER_OUT \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.digout[1].logic = node[{0}].trigger.LOGIC_POSITIVE \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.digout[1].pulsewidth = 2e-6 \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.digout[1].stimulus = {1}\n", new object[] { node, DMM1Trigger2 }));

                                DicSMU[session].Write(sbStrs.ToString());


                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].tsplink.line[1].reset() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].tsplink.line[1].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[1].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { node }));

                                sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].logic = node[{0}].trigger.LOGIC_POSITIVE \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
                                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].stimulus = {1} \n", new object[] { node, DMM1Trigger3 }));
                                DicSMU[session].Write(sbStrs.ToString());

                                break;
                            }
                        case "Dev3":
                        case "Dev6":
                            {
                                break;
                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].dmm.measure.autorange = node[{0}].dmm.OFF \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].defbuffer1.fillmode = node[{0}].buffer.FILL_ONCE \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());

                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());

                                break;
                            }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                IsInitial = false;
            }

        }


        //public void SMUCommonSetting()
        //{
        //    try
        //    {
        //        for (int i = 0; i < SMUConfig.SMU.Count; i++)
        //        {
        //            var resourceName = SMUConfig.SMU[i].DeviceName;
        //            var session = SMUConfig.SMU[i].IpString;
        //            string node = SMUConfig.SMU[i].Channel;

        //            StringBuilder sbStrs = new StringBuilder();
        //            switch (resourceName)
        //            {
        //                case "Dev1":
        //                case "Dev4":
        //                    {
        //                        sbStrs = new StringBuilder();
        //                        sbStrs.Append(string.Format("node[{0}].smua.sense = node[{0}].smua.SENSE_REMOTE \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 1 \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].smua.source.autorangev = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].smua.source.autorangei = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].smua.measure.autorangev = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].smua.measure.autorangei = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].smua.measure.autozero = 0 \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].smua.source.highc = 1 \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].smu.digitize.sense = smu.SENSE_4WIRE \n", new object[] { node }));//add_by_yxg

        //                        DicSMU[session].Write(sbStrs.ToString());


        //                        string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { node });
        //                        sbStrs = new StringBuilder();
        //                        sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 8 \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].digio.trigger[1].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
        //                        sbStrs.Append(string.Format("node[{0}].digio.trigger[1].stimulus = {1} \n", new object[] { node, SMUSourceTrigger }));
        //                        DicSMU[session].Write(sbStrs.ToString());

        //                        //string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { node });
        //                        //string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { node });

        //                        //sbStrs = new StringBuilder();

        //                        //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
        //                        //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { node, ArmTrigger }));

        //                        //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { node }));

        //                        //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { node }));
        //                        //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
        //                        //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { node, SMU1DioTrig1 }));
        //                        //DicSMU[session].Write(sbStrs.ToString());
        //                        break;
        //                    }

        //                case "Dev2":
        //                case "Dev5":
        //                    {
        //                        break;
        //                        sbStrs = new StringBuilder();
        //                        sbStrs.Append(string.Format("node[{0}].dmm.measure.autorange = node[{0}].dmm.OFF \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].defbuffer1.fillmode = node[{0}].buffer.FILL_ONCE \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { node }));
        //                        DicSMU[session].Write(sbStrs.ToString());

        //                        string DMM1Trigger2 = string.Format("node[{0}].trigger.EVENT_TIMER2", new object[] { node });
        //                        string DMM1Trigger1 = string.Format("node[{0}].trigger.EVENT_TIMER1", new object[] { node });
        //                        string DMM1Trigger3 = string.Format("node[{0}].trigger.EVENT_TIMER3", new object[] { node });

        //                        sbStrs = new StringBuilder();
        //                        sbStrs.Append(string.Format("node[{0}].digio.line[1].mode = node[{0}].digio.MODE_TRIGGER_OUT \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].trigger.digout[1].logic = node[{0}].trigger.LOGIC_POSITIVE \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].trigger.digout[1].pulsewidth = 2e-6 \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].trigger.digout[1].stimulus = {1}\n", new object[] { node, DMM1Trigger2 }));

        //                        DicSMU[session].Write(sbStrs.ToString());


        //                        sbStrs = new StringBuilder();
        //                        sbStrs.Append(string.Format("node[{0}].tsplink.line[1].reset() \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].tsplink.line[1].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[1].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { node }));

        //                        sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].logic = node[{0}].trigger.LOGIC_POSITIVE \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
        //                        sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].stimulus = {1} \n", new object[] { node, DMM1Trigger3 }));
        //                        DicSMU[session].Write(sbStrs.ToString());

        //                        break;
        //                    }
        //                case "Dev3":
        //                case "Dev6":
        //                    {
        //                        break;
        //                        sbStrs = new StringBuilder();
        //                        sbStrs.Append(string.Format("node[{0}].dmm.measure.autorange = node[{0}].dmm.OFF \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].defbuffer1.fillmode = node[{0}].buffer.FILL_ONCE \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { node }));
        //                        DicSMU[session].Write(sbStrs.ToString());

        //                        sbStrs = new StringBuilder();
        //                        sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { node }));
        //                        sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { node }));
        //                        DicSMU[session].Write(sbStrs.ToString());

        //                        break;
        //                    }
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        MessageBox.Show(e.Message);
        //        IsInitial = false;
        //    }

        //}

        private void DMM1ConfigDigit(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture, double measDelay, double periodTime)
        {
            double DMM1DelayBase = 8e-6;
            double DMM1ReadOffset = 1e-6;
            double SMUSourOffset = 0;
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine1 = string.Format("node[{0}].trigger.EVENT_TSPLINK1", new object[] { subNode1 });
            string DMM1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { subNode1 });
            string DMM1Trigger1 = string.Format("node[{0}].trigger.EVENT_TIMER1", new object[] { subNode1 });
            string DMM1Trigger2 = string.Format("node[{0}].trigger.EVENT_TIMER2", new object[] { subNode1 });
            string DMM1Trigger3 = string.Format("node[{0}].trigger.EVENT_TIMER3", new object[] { subNode1 });
            string Notify1 = string.Format("node[{0}].trigger.EVENT_NOTIFY1", new object[] { subNode1 });

            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;

            StringBuilder sbStrs = new StringBuilder();
            sbStrs.Append($"node[{subNode1}].defbuffer1.capacity = {Points * 2}\n");
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, rangeDMM }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = 1 \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count = {1} \n", new object[] { subNode1, Points - 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { subNode1, periodTime }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].start.generate = node[{0}].trigger.ON \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].start.stimulus = {1} \n", new object[] { subNode1, DMM1TspTriggerLine1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].enable = node[{0}].trigger.ON \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].count = {1} \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].delay = {1} \n", new object[] { subNode1, DMM1DelayBase + SMUSourOffset }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].start.stimulus = {1} \n", new object[] { subNode1, DMM1Trigger1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].enable = node[{0}].trigger.ON \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].count = {1} \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].delay = {1} \n", new object[] { subNode1, DMM1DelayBase + measDelay + DMM1ReadOffset }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].start.stimulus = {1} \n", new object[] { subNode1, DMM1Trigger1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].enable = node[{0}].trigger.ON \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();

            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1Trigger3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER,{1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].digio.line[1].mode = node[{0}].digio.MODE_TRIGGER_OUT \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.digout[1].logic = node[{0}].trigger.LOGIC_POSITIVE \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.digout[1].pulsewidth = 2e-6 \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.digout[1].stimulus = {1}\n", new object[] { subNode1, DMM1Trigger2 }));

            //DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[1].reset() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[1].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[1].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));

            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].logic = node[{0}].trigger.LOGIC_POSITIVE \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].pulsewidth = {1} \n", new object[] { subNode1, 10e-6 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].stimulus = {1} \n", new object[] { subNode1, DMM1Trigger3 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());

        }
        private void DMM2ConfigDigit(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture)
        {
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_TSPLINK3", new object[] { subNode1 });

            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;
            StringBuilder sbStrs = new StringBuilder();
            sbStrs.Append($"node[{subNode1}].defbuffer1.capacity = {Points * 2}\n");
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, rangeDMM }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1, measAperture }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, 1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();

            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,{1}) \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER, {1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

        }

        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
    ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            try
            {
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var ThirdSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (MasterSession == null || ThirdSlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;

                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);//PD
                int subNode2 = Convert.ToInt32(ThirdSlaveSession.Channel);//MPD

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;

                double[] curQueue = new double[Points];
                for (int i = 0; i < Points; i++)
                {
                    curQueue[i] = StructConfig.StartCureent + StructConfig.StepCurrent * i;
                }
                double startCur = StructConfig.StartCureent / 1000;
                double endCur = StructConfig.StopCurrent / 1000;

                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double sourceLimitV = DFBVoltCamp_V;
                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EAVoltRange = VoltOutRange3022F(EAVolt);
                double EACurRange = CurOutRange3022F(EACurCamp_mA);



                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                double EAsourceRangeV = StructConfig.MasterSensRange;
                double EAmeasRangeV = StructConfig.MasterSensRange;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                if (measDelay < 50e-6)
                {
                    measDelay = 50e-6;
                }

                double periodTime = measDelay + measAperture + 50e-6;

                DMM1ConfigDigit(SlaveSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(ThirdSlaveSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double OffsetCur = 800e-6;
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, OffsetCur }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));

                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { masterNode }));

                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                //DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur + OffsetCur, endCur + OffsetCur, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region 3022F
                // System.Threading.Thread.Sleep(100);
                var thirdSession = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                int thirdChannel = 0;
                //EA
                if (DicSMU3022F.ContainsKey(thirdSession.IpString))
                {
                    thirdChannel = Convert.ToInt16(thirdSession.Channel);
                    DicSMU3022F[thirdSession.IpString].configSourceSync(thirdChannel, true);
                    DicSMU3022F[thirdSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[thirdSession.IpString].ConfigInternalSyncMode(thirdChannel, StdSMUApi.SyncMode.SLAV);
                    DicSMU3022F[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                    DicSMU3022F[thirdSession.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                    DicSMU3022F[thirdSession.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                    DicSMU3022F[thirdSession.IpString].ConfigSenseMode(thirdChannel, 1);


                    DicSMU3022F[thirdSession.IpString].ConfigVoltageRange(thirdChannel, EAVoltRange);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, EAVoltRange);

                    DicSMU3022F[thirdSession.IpString].ConfigCurrentRange(thirdChannel, EACurRange);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, sourceLimitIEA);

                    DicSMU3022F[thirdSession.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepPoint(thirdChannel, Points);
                    DicSMU3022F[thirdSession.IpString].ConfigTrigCount(thirdChannel, Points);

                    DicSMU3022F[thirdSession.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceOutputFunction(thirdChannel, 1);

                    DicSMU3022F[thirdSession.IpString].Initiate(thirdChannel);
                    DateTime dt3022 = DateTime.Now;
                    while (true)
                    {
                        int lret2 = DicSMU3022F[thirdSession.IpString].FetchStatusOperationCondition(thirdChannel);
                        if (lret2 == 8) break;
                        if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                    }
                }

                #endregion
                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_ON \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        DicSMU3022F[thirdSession.IpString].Abort(thirdChannel);
                        DicSMU3022F[thirdSession.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);
                DicSMU3022F[thirdSession.IpString].Abort(thirdChannel);
                DicSMU3022F[thirdSession.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                try
                {
                    //数据获取
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');


                    double[] readEACurData = DicSMU3022F[thirdSession.IpString].FetchSweepCurrData(thirdChannel);

                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            CurrentData.Add(curQueue[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            EACurData.Add(Math.Round(readEACurData[i] * 1000, 6));
                        }
                        catch (Exception e)
                        {
                        }
                    }
                    //try
                    //{
                    //    string MainPath = @"C:\RawData\";
                    //    System.IO.Directory.CreateDirectory(MainPath);
                    //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                    //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                    //    {
                    //        for (int i = 0; i < CurrentData.Count; i++)
                    //        {
                    //            sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { CurrentData[i], readPdData[i].TrimEnd(), readRearPdData[i].TrimEnd(), readVoltData[i].TrimEnd() }));
                    //        }
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //}

                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    DicSMU3022F[thirdSession.IpString].Abort(thirdChannel);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                }
            }
            catch (Exception e)
            {
            }
        }

        //LMT 专门调整
        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
         ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            try
            {
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var ThirdSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (MasterSession == null || ThirdSlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;

                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);
                int subNode2 = Convert.ToInt32(ThirdSlaveSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                int SampCount = 1;
                List<double> curQueue = new List<double>();
                for (int i = 0; i < Points; i++)
                {
                    for (int j = 0; j < SampCount; j++)
                    {
                        curQueue.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                    }
                }
                double startCur = StructConfig.StartCureent / 1000;
                double endCur = StructConfig.StopCurrent / 1000;
                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;

                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                double sourceLimitV = DFBVoltCamp_V;
                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EAmeasRangeI = CurOutRange3022F(EACurCamp_mA);
                double EAVoltRange = VoltOutRange3022F(EAVolt);


                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                double PulseRangeV = 5;
                double PulseRangeI = 1;
                double protectVsrc = 10;
                double protectVsns = 10;
                double pulseWidth = StructConfig.PulseOnTime / 1000;

                double pulsePeriod = (StructConfig.PulseOnTime + StructConfig.PulseOffTime) / 1000;

                if (measDelay < 2e-6)
                {
                    measDelay = 2e-6;
                }
                if (measAperture < 1e-6)
                {
                    measAperture = 1e-6;
                }

                if (pulseWidth < (measDelay + measAperture))
                {
                    pulseWidth = measDelay + measAperture;
                }

                if (pulseWidth < 10e-6)
                {
                    pulseWidth = 10e-6;
                }

                double periodTime = measDelay + measAperture;

                if (periodTime < pulsePeriod)
                {
                    periodTime = pulsePeriod;
                }

                DMM1ConfigDigit(SlaveSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(ThirdSlaveSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double offsetI = 800e-6;

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { masterNode, SampCount }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, offsetI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));

                //DicSMU[Session1].Write(sbStrs.ToString());

                //sbStrs = new StringBuilder();

                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { masterNode }));

                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                //DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { masterNode, PulseRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { masterNode, PulseRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { masterNode, protectVsrc }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { masterNode, protectVsns }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { masterNode, measAperture }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, pulseWidth }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur, endCur, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region 3022F
                //System.Threading.Thread.Sleep(100);
                var thirdSession = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                int thirdChannel = 0;
                //EA
                if (DicSMU3022F.ContainsKey(thirdSession.IpString))
                {
                    thirdChannel = Convert.ToInt16(thirdSession.Channel);
                    DicSMU3022F[thirdSession.IpString].configSourceSync(thirdChannel, true);
                    DicSMU3022F[thirdSession.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[thirdSession.IpString].ConfigInternalSyncMode(thirdChannel, StdSMUApi.SyncMode.SLAV);
                    DicSMU3022F[thirdSession.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                    DicSMU3022F[thirdSession.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                    DicSMU3022F[thirdSession.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                    DicSMU3022F[thirdSession.IpString].ConfigSenseMode(thirdChannel, 1);


                    DicSMU3022F[thirdSession.IpString].ConfigVoltageRange(thirdChannel, EAVoltRange);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, EAVoltRange);
                    DicSMU3022F[thirdSession.IpString].ConfigCurrentRange(thirdChannel, EAmeasRangeI);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, sourceLimitIEA);

                    DicSMU3022F[thirdSession.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession.IpString].ConfigSweepPoint(thirdChannel, Points);
                    DicSMU3022F[thirdSession.IpString].ConfigTrigCount(thirdChannel, Points);

                    DicSMU3022F[thirdSession.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                    DicSMU3022F[thirdSession.IpString].ConfigSourceOutputFunction(thirdChannel, 1);

                    DicSMU3022F[thirdSession.IpString].Initiate(thirdChannel);
                    DateTime dt3022 = DateTime.Now;
                    while (true)
                    {
                        int lret2 = DicSMU3022F[thirdSession.IpString].FetchStatusOperationCondition(thirdChannel);
                        if (lret2 == 8) break;
                        if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                    }
                }

                #endregion

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_ON \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 2)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        DicSMU3022F[thirdSession.IpString].Abort(thirdChannel);
                        DicSMU3022F[thirdSession.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);
                DicSMU3022F[thirdSession.IpString].Abort(thirdChannel);
                DicSMU3022F[thirdSession.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    double[] readEACurData = DicSMU3022F[thirdSession.IpString].FetchSweepCurrData(thirdChannel);

                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            CurrentData.Add(curQueue[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            EACurData.Add(Math.Round(readEACurData[i] * 1000, 6));
                        }
                        catch (Exception e)
                        {
                        }
                    }
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    DicSMU3022F[thirdSession.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                }
            }
            catch (Exception e)
            {
            }
        }

        public void EASweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
            ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt)
        {
            try
            {
                //MPD
                var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                //LD
                var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                //PD
                var fourthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);

                if (thirdSession == null || fourthSession == null)
                    return;

                //LD
                var Session1 = thirdSession.IpString;

                int masterNode = Convert.ToInt32(thirdSession.Channel);
                int subNode1 = Convert.ToInt32(fourthSession.Channel);
                int subNode2 = Convert.ToInt32(secondSession.Channel);


                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                List<double> sequence = new List<double>();
                for (int ii = 0; ii < Points; ii++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
                }

                double startVolt = StructConfig.StartCureent;
                double endVolt = StructConfig.StopCurrent;
                double stepVolt = StructConfig.StepCurrent;

                double sourceRangeV = 6;
                double measRangeV = 6;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double EAsourceRangeV = StructConfig.MasterSensRange;

                double sourceLimitV = DFBVoltCamp_V;
                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EAmeasRangeI = CurOutRange3022F(EACurCamp_mA);


                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                if (measDelay < 50e-6)
                    measDelay = 50e-6;

                double periodTime = measDelay + measAperture + 50e-6;

                DMM1ConfigDigit(fourthSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(secondSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                #region SMU1

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = node[{0}].smua.OUTPUT_DCAMPS \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));

                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { masterNode }));

                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                //DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, LDCur / 1000, LDCur / 1000, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region 3022F

                //System.Threading.Thread.Sleep(100);
                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                int thirdChannel = 0;

                try
                {
                    //EA
                    if (DicSMU3022F.ContainsKey(thirdSession3022.IpString))
                    {
                        thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                        DicSMU3022F[thirdSession3022.IpString].configSourceSync(thirdChannel, true);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                        DicSMU3022F[thirdSession3022.IpString].ConfigInternalSyncMode(thirdChannel, StdSMUApi.SyncMode.SLAV);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                        DicSMU3022F[thirdSession3022.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                        DicSMU3022F[thirdSession3022.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSenseMode(thirdChannel, 1);

                        DicSMU3022F[thirdSession3022.IpString].ConfigVoltageRange(thirdChannel, EAsourceRangeV);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, EAsourceRangeV);

                        DicSMU3022F[thirdSession3022.IpString].ConfigCurrentRange(thirdChannel, EAmeasRangeI);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, sourceLimitIEA);

                        DicSMU3022F[thirdSession3022.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, startVolt);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, stepVolt);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, endVolt);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, startVolt);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSweepPoint(thirdChannel, Points);
                        DicSMU3022F[thirdSession3022.IpString].ConfigTrigCount(thirdChannel, Points);

                        DicSMU3022F[thirdSession3022.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                        DicSMU3022F[thirdSession3022.IpString].Initiate(thirdChannel);

                        DateTime dt3022 = DateTime.Now;
                        while (true)
                        {
                            int lret2 = DicSMU3022F[thirdSession3022.IpString].FetchStatusOperationCondition(thirdChannel);
                            if (lret2 == 8) break;
                            if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                        }
                    }
                }
                catch
                {
                    DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                }

                #endregion
                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 2)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());


                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);
                DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;

                    //sbStrs = new StringBuilder();
                    //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    //string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    double[] readEACurData = DicSMU3022F[thirdSession3022.IpString].FetchSweepCurrData(thirdChannel);

                    // double[] readEAVoltData = DicSMU3022F[thirdSession3022.IpString].FetchSweepVoltData(thirdChannel);


                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            VoltData.Add(sequence[i]);
                            CurrentData.Add(Math.Round(Convert.ToDouble(readEACurData[i]) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            //LDCurData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            LDCurData.Add(0);
                        }
                        catch (Exception e)
                        {
                        }
                        //try
                        //{
                        //    string MainPath = @"C:\RawData\";
                        //    System.IO.Directory.CreateDirectory(MainPath);
                        //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                        //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                        //    {
                        //        for (int i = 0; i < PdData.Count; i++)
                        //        {
                        //            sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { readEAVoltData[i], readEACurData[i], PdData[i], MpdData[i] }));
                        //        }
                        //    }
                        //}
                        //catch (Exception e)
                        //{
                        //}
                    }
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                }
            }
            catch (Exception e)
            {

            }
        }

        public void EASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt)
        {
            try
            {
                //MPD
                var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                //LD
                var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                //PD
                var fourthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);

                if (secondSession == null || thirdSession == null || fourthSession == null)
                    return;

                //LD
                var Session1 = thirdSession.IpString;

                int masterNode = Convert.ToInt32(thirdSession.Channel);
                int subNode1 = Convert.ToInt32(fourthSession.Channel);
                int subNode2 = Convert.ToInt32(secondSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                List<double> sequence = new List<double>();
                for (int ii = 0; ii < Points; ii++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
                }

                double startVolt = StructConfig.StartCureent;
                double endVolt = StructConfig.StopCurrent;
                double stepVolt = StructConfig.StepCurrent;

                double sourceRangeV = 6;
                double measRangeV = 6;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double EAsourceRangeV = StructConfig.MasterSensRange;
                double EAmeasRangeV = StructConfig.MasterSensRange;

                double sourceLimitV = DFBVoltCamp_V;
                double EAmeasRangeI = CurOutRange3022F(EACurCamp_mA);
                double sourceLimitIEA = EACurCamp_mA / 1000;


                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;


                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;
                double PulseRangeV = 5;
                double PulseRangeI = 1;
                double protectVsrc = 10;
                double protectVsns = 10;
                double pulseWidth = StructConfig.PulseOnTime / 1000;

                if (measDelay < 2e-6)
                {
                    measDelay = 2e-6;
                }
                if (measAperture < 1e-6)
                {
                    measAperture = 1e-6;
                }

                double periodTime = measDelay + measAperture;

                double PulseOnTime = StructConfig.PulseOnTime / 1000;
                double PulseOffTime = StructConfig.PulseOffTime / 1000;

                if (PulseOnTime < measDelay + measAperture)
                {
                    PulseOnTime = measDelay + measAperture;
                }
                if (pulseWidth < 10e-6)
                {
                    pulseWidth = 10e-6;
                }

                if (periodTime < PulseOnTime + PulseOffTime)
                {
                    periodTime = PulseOnTime + PulseOffTime;
                }

                DMM1ConfigDigit(fourthSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(secondSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                #region SMU1

                double offsetI = 00e-6;
                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = node[{0}].smua.OUTPUT_DCAMPS \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { masterNode, 1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, offsetI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));


                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { masterNode }));

                ////3022
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                //DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { masterNode, PulseRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { masterNode, PulseRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { masterNode, protectVsrc }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { masterNode, protectVsns }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { masterNode, measAperture }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, pulseWidth }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, LDCur / 1000, LDCur / 1000, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                #region 3022F

                // System.Threading.Thread.Sleep(100);
                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                int thirdChannel = 0;

                //EA
                if (DicSMU3022F.ContainsKey(thirdSession3022.IpString))
                {
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    DicSMU3022F[thirdSession3022.IpString].configSourceSync(thirdChannel, true);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigInternalSyncMode(thirdChannel, StdSMUApi.SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                    DicSMU3022F[thirdSession3022.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSenseMode(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltageRange(thirdChannel, EAmeasRangeV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, EAmeasRangeV);

                    DicSMU3022F[thirdSession3022.IpString].ConfigCurrentRange(thirdChannel, EAmeasRangeI);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, sourceLimitIEA);

                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, startVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, stepVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, endVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, startVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepPoint(thirdChannel, Points);
                    DicSMU3022F[thirdSession3022.IpString].ConfigTrigCount(thirdChannel, Points);

                    DicSMU3022F[thirdSession3022.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                    DicSMU3022F[thirdSession3022.IpString].Initiate(thirdChannel);

                    DateTime dt3022 = DateTime.Now;
                    while (true)
                    {
                        int lret2 = DicSMU3022F[thirdSession3022.IpString].FetchStatusOperationCondition(thirdChannel);
                        if (lret2 == 8) break;
                        if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                    }
                }

                #endregion
                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 2)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);
                DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;
                    //sbStrs = new StringBuilder();
                    //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    //string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    double[] readEACurData = DicSMU3022F[thirdSession3022.IpString].FetchSweepCurrData(thirdChannel);

                    // double[] readEAVoltData = DicSMU3022F[thirdSession3022.IpString].FetchSweepVoltData(thirdChannel);

                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            VoltData.Add(sequence[i]);
                            CurrentData.Add(Math.Round(Convert.ToDouble(readEACurData[i]) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            //LDCurData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            LDCurData.Add(0);

                        }
                        catch (Exception e)
                        {
                        }
                    }
                    //try
                    //{
                    //    string MainPath = @"C:\RawData\";
                    //    System.IO.Directory.CreateDirectory(MainPath);
                    //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                    //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                    //    {
                    //        for (int i = 0; i < CurrentData.Count; i++)
                    //        {
                    //            sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { readEAVoltData[i], readEACurData[i], PdData[i], MpdData[i] }));
                    //        }
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //}
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                }
            }
            catch (Exception e)
            {
            }
        }


        #region LMT
        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,ref List<double> MpdData, ref List<double> EACurData,
            ref List<double> CurrentData_5Times, ref List<double> VoltData_5Times, ref List<double> PdData_5Times, ref List<double> MpdData_5Times,
            double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0)//Brain  LMT
        {
            try
            {

                LIVSweepWithEANew_ArmLayer(StructConfig, ref CurrentData, ref VoltData, ref PdData,
ref MpdData, ref EACurData, ref CurrentData_5Times, ref VoltData_5Times, ref PdData_5Times, ref MpdData_5Times, EAVolt, PdVolt, MpdVolt, EAEnable, SOAEnable, SOACur_mA);
                return;
            }
            catch (Exception e)
            {

            }
        }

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

        private void DMM11ConfigDigit(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture, double measDelay, double periodTime, int testCount)
        {
            double DMM1DelayBase = 8e-6;
            double DMM1ReadOffset = 1e-6;
            double SMUSourOffset = 0;
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine1 = string.Format("node[{0}].trigger.EVENT_TSPLINK1", new object[] { subNode1 });
            string DMM1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { subNode1 });
            string DMM1Trigger1 = string.Format("node[{0}].trigger.EVENT_TIMER1", new object[] { subNode1 });
            string DMM1Trigger2 = string.Format("node[{0}].trigger.EVENT_TIMER2", new object[] { subNode1 });
            string DMM1Trigger3 = string.Format("node[{0}].trigger.EVENT_TIMER3", new object[] { subNode1 });
            string Notify1 = string.Format("node[{0}].trigger.EVENT_NOTIFY1", new object[] { subNode1 });

            double sampleRate = Math.Round((1 / (measAperture + measDelay)) * testCount);
            if (sampleRate > 1e6)
                sampleRate = 1e6;
            if (sampleRate < 1e3)
                sampleRate = 1e3;

            StringBuilder sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, rangeDMM }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, testCount }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count = {1} \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { subNode1, periodTime }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].start.generate = node[{0}].trigger.ON \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].start.stimulus = {1} \n", new object[] { subNode1, DMM1TspTriggerLine1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[1].enable = node[{0}].trigger.ON \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].count = {1} \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].delay = {1} \n", new object[] { subNode1, DMM1DelayBase + SMUSourOffset }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].start.stimulus = {1} \n", new object[] { subNode1, DMM1Trigger1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[2].enable = node[{0}].trigger.ON \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].count = {1} \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].delay = {1} \n", new object[] { subNode1, measDelay }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].start.stimulus = {1} \n", new object[] { subNode1, DMM1Trigger1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.timer[3].enable = node[{0}].trigger.ON \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append($"node[{subNode1}].defbuffer1.capacity = {Points * testCount}\n");

            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1Trigger3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,{1}) \n", new object[] { subNode1, testCount }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER,{1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

        }
        private void DMM22ConfigDigit(SingleSMUNConfig Session, int Points, double rangeDMM, double measDelay, double measAperture, int testCount)
        {
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_TSPLINK3", new object[] { subNode1 });

            double sampleRate = Math.Round((1 / (measAperture + measDelay)) * testCount);
            if (sampleRate > 1e6)
                sampleRate = 1e6;
            if (sampleRate < 1e3)
                sampleRate = 1e3;
            StringBuilder sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, rangeDMM }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1, measAperture }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, testCount }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();
            sbStrs.Append($"node[{subNode1}].defbuffer1.capacity = {Points * testCount}\n");
            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,{1}) \n", new object[] { subNode1, testCount }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER, {1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

        }

        private string[] GetSegmentAverages(double[] data, int length)
        {
            if (data == null || data.Length == 0 || length <= 0)
            {
                throw new ArgumentException("输入数据无效或长度必须大于0。");
            }

            List<string> averages = new List<string>();
            for (int i = 0; i < data.Length; i += length)
            {
                // 获取当前段的数据
                int segmentSize = Math.Min(length, data.Length - i);
                double[] segment = new double[segmentSize];
                Array.Copy(data, i, segment, 0, segmentSize);

                // 计算平均值
                List<double> tmp = new List<double>();
                if (segmentSize == 50) // 50个点，去掉开头和结尾15个点，取中间20个点
                {
                    tmp = segment.Skip(15).ToList().Take(20).ToList();
                }
                else
                {
                    tmp = segment.ToList();
                }

                if (tmp?.Count > 3)
                {
                    tmp.Remove(tmp.Max());
                    tmp.Remove(tmp.Min());
                }

                double average = tmp.Average();
                averages.Add(average.ToString());
            }

            return averages.ToArray();
        }

        private double[] ParseStringArrayToDouble(string[] stringData)
        {
            List<double> numericData = new List<double>();
            foreach (var item in stringData)
            {
                if (double.TryParse(item, out double number))
                {
                    numericData.Add(number);
                }
                else
                {
                    Console.WriteLine($"警告: 无法解析 '{item}'，已跳过。");
                }
            }
            return numericData.ToArray();
        }

        #endregion

        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
         ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0)
        {
            try
            {
                int groupSize = 0;
                List<double> _CurrentDatas = new List<double>();
                List<double> _VoltDatas = new List<double>();
                List<double> _PdDatas = new List<double>();
                List<double> _MpdDatas = new List<double>();
                List<double> _EACurDatas = new List<double>();
                for (int i = 0; i < StructConfig.TestCount; i++)
                {
                    List<double> _CurrentData = new List<double>();
                    List<double> _VoltData = new List<double>();
                    List<double> _PdData = new List<double>();
                    List<double> _MpdData = new List<double>();
                    List<double> _EACurData = new List<double>();
                    LIVSweepWithEANew_ArmLayer_Pulse(StructConfig, ref _CurrentData, ref _VoltData, ref _PdData, ref _MpdData, ref _EACurData, 0, 0, 0);
                    _CurrentDatas.AddRange(_CurrentData);
                    _VoltDatas.AddRange(_VoltData);
                    _PdDatas.AddRange(_PdData);
                    _MpdDatas.AddRange(_MpdData);
                    _EACurDatas.AddRange(_EACurData);
                    groupSize = _CurrentData.Count;
                }
                CurrentData = CalculateColumnAverages(_CurrentDatas, groupSize);
                VoltData = CalculateColumnAverages(_VoltDatas, groupSize);
                PdData = CalculateColumnAverages(_PdDatas, groupSize);
                MpdData = CalculateColumnAverages(_MpdDatas, groupSize);
                EACurData = CalculateColumnAverages(_EACurDatas, groupSize);

                return;
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var ThirdSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (MasterSession == null || ThirdSlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;

                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);
                int subNode2 = Convert.ToInt32(ThirdSlaveSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                int SampCount = 1;
                List<double> sequence = new List<double>();

                for (int i = 0; i < Points; i++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                }

                if (StructConfig.IsList)
                {
                    if (File.Exists(StructConfig.ListPath))
                    {
                        sequence.Clear();
                        try
                        {
                            string[] readData = System.IO.File.ReadAllLines(StructConfig.ListPath);
                            for (int i = 0; i < readData.Length; i++)
                            {
                                sequence.Add(Convert.ToDouble(readData[i]));
                            }
                        }
                        catch
                        { }
                        Points = sequence.Count;
                    }
                }
                double startCur = StructConfig.StartCureent / 1000;
                double endCur = StructConfig.StopCurrent / 1000;
                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;

                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;


                double sourceLimitV = DFBVoltCamp_V;

                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EAVoltRange = VoltOutRange3022F(EAVolt);
                double EACurRange = CurOutRange3022F(EACurCamp_mA);

                double SOALimitV = SOAVoltCamp_V;
                double SOAVoltRange = VoltOutRange3022F(SOALimitV);
                double SOACurRange = CurOutRange3022F(SOACur_mA);

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                double PulseRangeV = 5;
                double PulseRangeI = 1;
                double protectVsrc = 10;
                double protectVsns = 10;
                double pulseWidth = StructConfig.PulseOnTime / 1000;

                double pulsePeriod = (StructConfig.PulseOnTime + StructConfig.PulseOffTime) / 1000;

                if (measDelay < 2e-6)
                {
                    measDelay = 2e-6;
                }
                if (measAperture < 1e-6)
                {
                    measAperture = 1e-6;
                }

                if (pulseWidth < (measDelay + measAperture))
                {
                    pulseWidth = measDelay + measAperture;
                }

                if (pulseWidth < 10e-6)
                {
                    pulseWidth = 10e-6;
                }

                double periodTime = measDelay + measAperture;

                if (periodTime < pulsePeriod)
                {
                    periodTime = pulsePeriod;
                }

                DMM1ConfigDigit(SlaveSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(ThirdSlaveSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double offsetI = 800e-6;

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { masterNode, SampCount }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, offsetI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { masterNode, PulseRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { masterNode, PulseRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { masterNode, protectVsrc }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { masterNode, protectVsns }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { masterNode, measAperture }));
                DicSMU[Session1].Write(sbStrs.ToString());


                if (StructConfig.IsList)
                {
                    ListAdd(Session1, masterNode, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, pulseWidth }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, pulseWidth }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur, endCur, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }

                #endregion

                #region 3022F

                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                int thirdChannel = 0;
                //EA
                if (thirdSession3022 != null && DicSMU3022F.ContainsKey(thirdSession3022.IpString))
                {
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    DicSMU3022F[thirdSession3022.IpString].configSourceSync(thirdChannel, true);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigInternalSyncMode(thirdChannel, StdSMUApi.SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                    DicSMU3022F[thirdSession3022.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSenseMode(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltageRange(thirdChannel, EAVoltRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigCurrentRange(thirdChannel, EACurRange);

                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, EAVoltRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, sourceLimitIEA);

                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepPoint(thirdChannel, Points);
                    DicSMU3022F[thirdSession3022.IpString].ConfigTrigCount(thirdChannel, Points);

                    DicSMU3022F[thirdSession3022.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);


                }

                int SOAChannel = 2;
                var FourSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);
                //SOA
                if (FourSession3022 != null && DicSMU3022F.ContainsKey(FourSession3022.IpString))
                {
                    SOAChannel = Convert.ToInt16(FourSession3022.Channel);
                    DicSMU3022F[FourSession3022.IpString].ConfigInternalSyncMode(SOAChannel, SyncMode.SLAV);
                    // DicSMU3022F[FourSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[FourSession3022.IpString].configSourceSync(SOAChannel, true);
                    DicSMU3022F[FourSession3022.IpString].ConfigSyncModeEnable(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigCurrOperateMode(SOAChannel, SourceMode.SWE);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepSpacing(SOAChannel, SpacMode.LIN);
                    DicSMU3022F[FourSession3022.IpString].ConfigFunctionShape(SOAChannel, FunctionShape.DC);

                    DicSMU3022F[FourSession3022.IpString].ConfigSourceTransSpeed(SOAChannel, Function.CURR, TransientSpeed.FAST);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceMode(SOAChannel, Function.CURR);
                    DicSMU3022F[FourSession3022.IpString].ConfigSenseMode(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigVoltageRange(SOAChannel, SOAVoltRange);
                    DicSMU3022F[FourSession3022.IpString].ConfigCurrentRange(SOAChannel, SOACurRange);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceVoltageClampAmplitude(SOAChannel, SOALimitV);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceCurrentClampAmplitude(SOAChannel, SOACur_mA / 1000);

                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStart(SOAChannel, Function.CURR, SOACur_mA / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStop(SOAChannel, Function.CURR, SOACur_mA / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStep(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepInitial(SOAChannel, Function.CURR, SOACur_mA / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepFinal(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepPoint(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigTrigCount(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigNPLC(SOAChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceDelay(SOAChannel, (double)StructConfig.SourceDelay / 1000);
                }

                if (EAEnable)
                {
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                    DicSMU3022F[thirdSession3022.IpString].Initiate(thirdChannel);
                    DateTime dt3022 = DateTime.Now;
                    while (true)
                    {
                        int lret2 = DicSMU3022F[thirdSession3022.IpString].FetchStatusOperationCondition(thirdChannel);
                        if (lret2 == 8) break;
                        if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                    }
                }

                if (SOAEnable)
                {
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 1);
                    DicSMU3022F[FourSession3022.IpString].Initiate(SOAChannel);
                    DateTime dt3022 = DateTime.Now;
                    while (true)
                    {
                        int lret2 = DicSMU3022F[FourSession3022.IpString].FetchStatusOperationCondition(SOAChannel);
                        if (lret2 == 8) break;
                        if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                        System.Threading.Thread.Sleep(10);
                    }
                }

                #endregion

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_ON \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        if (EAEnable)
                        {
                            DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                        }

                        if (SOAEnable)
                        {
                            System.Threading.Thread.Sleep(20);
                            DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                            DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                        }
                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);
                if (EAEnable)
                {
                    DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                }

                if (SOAEnable)
                {
                    System.Threading.Thread.Sleep(20);
                    DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                }

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    List<double> EACurList = new List<double>();
                    if (EAEnable)
                    {
                        double[] readEACurData = DicSMU3022F[thirdSession3022.IpString].FetchSweepCurrData(thirdChannel);
                        EACurList = readEACurData.ToList();
                    }

                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            CurrentData.Add(sequence[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            if (EAEnable)
                            {
                                EACurData.Add(Math.Round(EACurList[i] * 1000, 6));
                            }
                            else
                            {
                                EACurData.Add(0);
                            }
                        }
                        catch (Exception e)
                        {
                        }
                    }
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    if (EAEnable)
                    {
                        DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                    }

                    if (SOAEnable)
                    {
                        System.Threading.Thread.Sleep(20);
                        DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                        DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                    }
                }
            }
            catch (Exception e)
            {
            }
        }
        public static List<double> CalculateColumnAverages(List<double> data, int groupSize)
        {
            List<double> result = new List<double>();

            try
            {

                int groupCount = data.Count / groupSize;


                for (int i = 0; i < groupSize; i++)
                {
                    double sum = 0;

                    for (int g = 0; g < groupCount; g++)
                    {
                        int index = g * groupSize + i;

                        if (index < data.Count)
                            sum += data[index];
                    }

                    result.Add(sum / groupCount);
                }

            }
            catch (Exception)
            {

            }
       
            return result;
        }

        public void LIVSweepWithSOAByVolt(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, ref List<double> SOACurData, double EAVolt, double SOAVolt, double PdVolt, double MpdVolt, bool IsEAEnable = false)
        {
            try
            {
                bool EAEnable = IsEAEnable;
                bool SOAEnable = true;
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var ThirdSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (MasterSession == null || ThirdSlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;

                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);//PD
                int subNode2 = Convert.ToInt32(ThirdSlaveSession.Channel);//MPD

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;

                List<double> sequence = new List<double>();

                for (int i = 0; i < Points; i++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                }

                if (StructConfig.IsList)
                {
                    if (File.Exists(StructConfig.ListPath))
                    {
                        sequence.Clear();
                        try
                        {
                            string[] readData = System.IO.File.ReadAllLines(StructConfig.ListPath);
                            for (int i = 0; i < readData.Length; i++)
                            {
                                sequence.Add(Convert.ToDouble(readData[i]));
                            }
                        }
                        catch
                        { }
                        Points = sequence.Count;
                    }
                }

                double startCur = StructConfig.StartCureent / 1000;
                double endCur = StructConfig.StopCurrent / 1000;

                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;


                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                double EAsourceRangeV = StructConfig.MasterSensRange;
                double EAmeasRangeV = StructConfig.MasterSensRange;

                double sourceLimitV = DFBVoltCamp_V;
                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EAVoltRange = VoltOutRange3022F(EAVolt);
                double EACurRange = CurOutRange3022F(EACurCamp_mA);

                double SOALimitI = EACurCamp_mA;
                double SOAVoltRange = VoltOutRange3022F(SOAVolt);
                double SOACurRange = CurOutRange3022F(SOALimitI);

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                if (measDelay < 50e-6)
                {
                    measDelay = 50e-6;
                }

                double periodTime = measDelay + measAperture + 50e-6;

                DMM1ConfigDigit(SlaveSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(ThirdSlaveSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double OffsetCur = 800e-6;
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, OffsetCur }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                if (StructConfig.IsList)
                {
                    ListAdd(Session1, masterNode, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur + OffsetCur, endCur + OffsetCur, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }

                #endregion

                #region 3022F
                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                int thirdChannel = 0;
                //EA
                if (thirdSession3022 != null && DicSMU3022F.ContainsKey(thirdSession3022.IpString))
                {
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    DicSMU3022F[thirdSession3022.IpString].configSourceSync(thirdChannel, true);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigInternalSyncMode(thirdChannel, StdSMUApi.SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                    DicSMU3022F[thirdSession3022.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSenseMode(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltageRange(thirdChannel, EAVoltRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigCurrentRange(thirdChannel, EACurRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, EAVoltRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, sourceLimitIEA);

                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepPoint(thirdChannel, Points);
                    DicSMU3022F[thirdSession3022.IpString].ConfigTrigCount(thirdChannel, Points);

                    DicSMU3022F[thirdSession3022.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);

                }


                int SOAChannel = 2;
                var FourSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);
                //SOA
                if (FourSession3022 != null && DicSMU3022F.ContainsKey(FourSession3022.IpString))
                {
                    SOAChannel = Convert.ToInt16(FourSession3022.Channel);
                    DicSMU3022F[FourSession3022.IpString].ConfigInternalSyncMode(SOAChannel, SyncMode.SLAV);
                    //DicSMU3022F[FourSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[FourSession3022.IpString].configSourceSync(SOAChannel, true);
                    DicSMU3022F[FourSession3022.IpString].ConfigSyncModeEnable(SOAChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltOperateMode(SOAChannel, SourceMode.SWE);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepSpacing(SOAChannel, SpacMode.LIN);
                    DicSMU3022F[FourSession3022.IpString].ConfigFunctionShape(SOAChannel, FunctionShape.DC);

                    DicSMU3022F[FourSession3022.IpString].ConfigSourceTransSpeed(SOAChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceMode(SOAChannel, Function.VOLT);
                    DicSMU3022F[FourSession3022.IpString].ConfigSenseMode(SOAChannel, 1);


                    DicSMU3022F[FourSession3022.IpString].ConfigVoltageRange(SOAChannel, SOAVoltRange);
                    DicSMU3022F[FourSession3022.IpString].ConfigCurrentRange(SOAChannel, SOACurRange);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceCurrentClampAmplitude(SOAChannel, SOALimitI);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceVoltageClampAmplitude(SOAChannel, SOAVoltRange);

                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStart(SOAChannel, Function.VOLT, SOAVolt);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStop(SOAChannel, Function.VOLT, SOAVolt);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStep(SOAChannel, Function.VOLT, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepInitial(SOAChannel, Function.VOLT, SOAVolt);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepFinal(SOAChannel, Function.VOLT, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepPoint(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigTrigCount(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigNPLC(SOAChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceDelay(SOAChannel, (double)StructConfig.SourceDelay / 1000);

                }

                if (EAEnable)
                {
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                    DicSMU3022F[thirdSession3022.IpString].Initiate(thirdChannel);
                    DateTime dt3022 = DateTime.Now;
                    while (true)
                    {
                        int lret2 = DicSMU3022F[thirdSession3022.IpString].FetchStatusOperationCondition(thirdChannel);
                        if (lret2 == 8) break;
                        if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                        System.Threading.Thread.Sleep(10);
                    }
                }

                if (SOAEnable)
                {
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 1);
                    DicSMU3022F[FourSession3022.IpString].Initiate(SOAChannel);
                    DateTime dt3022 = DateTime.Now;
                    while (true)
                    {
                        int lret2 = DicSMU3022F[FourSession3022.IpString].FetchStatusOperationCondition(SOAChannel);
                        if (lret2 == 8) break;
                        if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                        System.Threading.Thread.Sleep(10);
                    }
                }

                #endregion
                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_ON \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        if (IsEAEnable)
                        {
                            DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                        }

                        if (SOAEnable)
                        {
                            System.Threading.Thread.Sleep(20);
                            DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                            DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                        }

                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);
                if (IsEAEnable)
                {
                    DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                }

                if (SOAEnable)
                {
                    System.Threading.Thread.Sleep(20);
                    DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                }

                try
                {
                    //数据获取
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    List<double> EACurList = new List<double>();
                    if (EAEnable)
                    {
                        double[] readEACurData = DicSMU3022F[thirdSession3022.IpString].FetchSweepCurrData(thirdChannel);
                        EACurList = readEACurData.ToList();
                    }

                    List<double> SOACurList = new List<double>();
                    if (SOAEnable)
                    {
                        double[] readSOACurData = DicSMU3022F[thirdSession3022.IpString].FetchSweepCurrData(SOAChannel);
                        SOACurList = readSOACurData.ToList();
                    }

                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            CurrentData.Add(sequence[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            if (EAEnable)
                            {
                                EACurData.Add(Math.Round(EACurList[i] * 1000, 6));
                            }
                            else
                            {
                                EACurData.Add(0);
                            }

                            if (SOAEnable)
                            {
                                SOACurData.Add(Math.Round(SOACurList[i] * 1000, 6));
                            }
                            else
                            {
                                SOACurData.Add(0);
                            }


                        }
                        catch (Exception e)
                        {
                        }
                    }
                    //try
                    //{
                    //    string MainPath = @"C:\RawData\";
                    //    System.IO.Directory.CreateDirectory(MainPath);
                    //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                    //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                    //    {
                    //        for (int i = 0; i < CurrentData.Count; i++)
                    //        {
                    //            sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { CurrentData[i], readPdData[i].TrimEnd(), readRearPdData[i].TrimEnd(), readVoltData[i].TrimEnd() }));
                    //        }
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //}

                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    if (EAEnable)
                    {
                        DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                    }

                    if (SOAEnable)
                    {
                        System.Threading.Thread.Sleep(20);
                        DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                        DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                    }
                }
            }
            catch (Exception e)
            {
            }
        }
        public void EASweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
            ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt, bool SOAEnable = false, double SOACur_mA = 0)
        {
            try
            {
                //MPD
                var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                //LD
                var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                //PD
                var fourthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);

                if (thirdSession == null || fourthSession == null)
                    return;

                //LD
                var Session1 = thirdSession.IpString;

                int masterNode = Convert.ToInt32(thirdSession.Channel);
                int subNode1 = Convert.ToInt32(fourthSession.Channel);
                int subNode2 = Convert.ToInt32(secondSession.Channel);


                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                List<double> sequence = new List<double>();
                for (int ii = 0; ii < Points; ii++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
                }

                double startVolt = StructConfig.StartCureent;
                double endVolt = StructConfig.StopCurrent;
                double stepVolt = StructConfig.StepCurrent;

                double sourceRangeV = 6;
                double measRangeV = 6;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double sourceLimitV = DFBVoltCamp_V;

                double EAsourceRangeV = StructConfig.MasterSensRange;
                double EAmeasRangeV = StructConfig.MasterSensRange;

                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EACurRange = CurOutRange3022F(EACurCamp_mA);

                double SOALimitV = SOAVoltCamp_V;
                double SOAVoltRange = VoltOutRange3022F(SOALimitV);
                double SOACurRange = CurOutRange3022F(SOACur_mA);

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                if (measDelay < 50e-6)
                    measDelay = 50e-6;

                double periodTime = measDelay + measAperture + 50e-6;

                DMM1ConfigDigit(fourthSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(secondSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                #region SMU1

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = node[{0}].smua.OUTPUT_DCAMPS \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, LDCur / 1000 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, LDCur / 1000, LDCur / 1000, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region 3022F

                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                int thirdChannel = 1;
                //EA
                if (thirdSession3022 != null && DicSMU3022F.ContainsKey(thirdSession3022.IpString))
                {
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    DicSMU3022F[thirdSession3022.IpString].configSourceSync(thirdChannel, true);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigInternalSyncMode(thirdChannel, StdSMUApi.SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                    DicSMU3022F[thirdSession3022.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSenseMode(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltageRange(thirdChannel, EAsourceRangeV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigCurrentRange(thirdChannel, EACurRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, EAsourceRangeV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, sourceLimitIEA);

                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, startVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, stepVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, endVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, startVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepPoint(thirdChannel, Points);
                    DicSMU3022F[thirdSession3022.IpString].ConfigTrigCount(thirdChannel, Points);

                    DicSMU3022F[thirdSession3022.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);

                }


                int SOAChannel = 2;
                var FourSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);
                //SOA
                if (FourSession3022 != null && DicSMU3022F.ContainsKey(FourSession3022.IpString))
                {
                    SOAChannel = Convert.ToInt16(FourSession3022.Channel);
                    DicSMU3022F[FourSession3022.IpString].ConfigInternalSyncMode(SOAChannel, SyncMode.SLAV);
                    //DicSMU3022F[FourSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[FourSession3022.IpString].configSourceSync(SOAChannel, true);
                    DicSMU3022F[FourSession3022.IpString].ConfigSyncModeEnable(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigCurrOperateMode(SOAChannel, SourceMode.SWE);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepSpacing(SOAChannel, SpacMode.LIN);
                    DicSMU3022F[FourSession3022.IpString].ConfigFunctionShape(SOAChannel, FunctionShape.DC);

                    DicSMU3022F[FourSession3022.IpString].ConfigSourceTransSpeed(SOAChannel, Function.CURR, TransientSpeed.FAST);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceMode(SOAChannel, Function.CURR);
                    DicSMU3022F[FourSession3022.IpString].ConfigSenseMode(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigVoltageRange(SOAChannel, SOAVoltRange);
                    DicSMU3022F[FourSession3022.IpString].ConfigCurrentRange(SOAChannel, SOACurRange);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceVoltageClampAmplitude(SOAChannel, SOALimitV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(SOAChannel, SOACur_mA / 1000);


                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStart(SOAChannel, Function.CURR, SOACur_mA / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStop(SOAChannel, Function.CURR, SOACur_mA / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStep(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepInitial(SOAChannel, Function.CURR, SOACur_mA / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepFinal(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepPoint(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigTrigCount(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigNPLC(SOAChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceDelay(SOAChannel, (double)StructConfig.SourceDelay / 1000);


                }

                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                DicSMU3022F[thirdSession3022.IpString].Initiate(thirdChannel);
                DateTime dt3022 = DateTime.Now;
                while (true)
                {
                    int lret2 = DicSMU3022F[thirdSession3022.IpString].FetchStatusOperationCondition(thirdChannel);
                    if (lret2 == 8) break;
                    if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                    System.Threading.Thread.Sleep(10);
                }

                if (SOAEnable)
                {
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 1);
                    DicSMU3022F[FourSession3022.IpString].Initiate(SOAChannel);
                    DateTime dt30221 = DateTime.Now;
                    while (true)
                    {
                        int lret2 = DicSMU3022F[FourSession3022.IpString].FetchStatusOperationCondition(SOAChannel);
                        if (lret2 == 8) break;
                        if (DateTime.Now.Subtract(dt30221).TotalSeconds > 3) break;
                        System.Threading.Thread.Sleep(10);
                    }
                }

                #endregion
                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(500);
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        if (SOAEnable)
                        {
                            System.Threading.Thread.Sleep(20);
                            DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                            DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                        }

                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);
                DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                if (SOAEnable)
                {
                    System.Threading.Thread.Sleep(20);
                    DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                }

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;

                    //sbStrs = new StringBuilder();
                    //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    //string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    double[] readEACurData = DicSMU3022F[thirdSession3022.IpString].FetchSweepCurrData(thirdChannel);

                    // double[] readEAVoltData = DicSMU3022F[thirdSession3022.IpString].FetchSweepVoltData(thirdChannel);


                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            VoltData.Add(sequence[i]);
                            CurrentData.Add(Math.Round(Convert.ToDouble(readEACurData[i]) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            //LDCurData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            LDCurData.Add(0);
                        }
                        catch (Exception e)
                        {
                        }

                    }
                    //try
                    //{
                    //    string MainPath = @"C:\RawData\";
                    //    System.IO.Directory.CreateDirectory(MainPath);
                    //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                    //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                    //    {
                    //        sw.Write(string.Format("{0} \r\n", new object[] { string.Join(",", sequence) }));
                    //        sw.Write(string.Format("{0} \r\n", new object[] { string.Join(",", readEACurData) }));
                    //        sw.Write(string.Format("{0} \r\n", new object[] { string.Join(",", readPdData) }));
                    //        sw.Write(string.Format("{0} \r\n", new object[] { string.Join(",", readRearPdData) }));
                    //        //for (int i = 0; i < PdData.Count; i++)
                    //        //{
                    //        //    sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { readEAVoltData[i], readEACurData[i], PdData[i], MpdData[i] }));
                    //        //}
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //}
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                    if (SOAEnable)
                    {
                        System.Threading.Thread.Sleep(20);
                        DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                        DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                    }
                }
            }
            catch (Exception e)
            {

            }
        }

        public void EASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt, bool SOAEnable = false, double SOACur_mA = 0)
        {
            try
            {
                //MPD
                var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                //LD
                var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                //PD
                var fourthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);

                if (secondSession == null || thirdSession == null || fourthSession == null)
                    return;

                //LD
                var Session1 = thirdSession.IpString;


                int masterNode = Convert.ToInt32(thirdSession.Channel);
                int subNode1 = Convert.ToInt32(fourthSession.Channel);
                int subNode2 = Convert.ToInt32(secondSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                List<double> sequence = new List<double>();
                for (int ii = 0; ii < Points; ii++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
                }

                double startVolt = StructConfig.StartCureent;
                double endVolt = StructConfig.StopCurrent;
                double stepVolt = StructConfig.StepCurrent;

                double sourceRangeV = 6;
                double measRangeV = 6;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double sourceLimitV = DFBVoltCamp_V;

                double EAsourceRangeV = StructConfig.MasterSensRange;
                double EAmeasRangeV = StructConfig.MasterSensRange;

                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EACurRange = CurOutRange3022F(EACurCamp_mA);

                double SOALimitV = SOAVoltCamp_V;
                double SOAVoltRange = VoltOutRange3022F(SOALimitV);
                double SOACurRange = CurOutRange3022F(SOACur_mA);


                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;


                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;
                double PulseRangeV = 5;
                double PulseRangeI = 1;
                double protectVsrc = 10;
                double protectVsns = 10;
                double pulseWidth = StructConfig.PulseOnTime / 1000;

                if (measDelay < 2e-6)
                {
                    measDelay = 2e-6;
                }
                if (measAperture < 1e-6)
                {
                    measAperture = 1e-6;
                }

                double periodTime = measDelay + measAperture;

                double PulseOnTime = StructConfig.PulseOnTime / 1000;
                double PulseOffTime = StructConfig.PulseOffTime / 1000;

                if (PulseOnTime < measDelay + measAperture)
                {
                    PulseOnTime = measDelay + measAperture;
                }
                if (pulseWidth < 10e-6)
                {
                    pulseWidth = 10e-6;
                }

                if (periodTime < PulseOnTime + PulseOffTime)
                {
                    periodTime = PulseOnTime + PulseOffTime;
                }

                DMM1ConfigDigit(fourthSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(secondSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                #region SMU1

                double offsetI = 00e-6;
                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = node[{0}].smua.OUTPUT_DCAMPS \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { masterNode, 1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, offsetI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());


                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { masterNode, PulseRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { masterNode, PulseRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { masterNode, protectVsrc }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { masterNode, protectVsns }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { masterNode, measAperture }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, pulseWidth }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, LDCur / 1000, LDCur / 1000, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                #region 3022F

                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                int thirdChannel = 0;

                //EA
                if (DicSMU3022F.ContainsKey(thirdSession3022.IpString))
                {
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    DicSMU3022F[thirdSession3022.IpString].configSourceSync(thirdChannel, true);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigInternalSyncMode(thirdChannel, StdSMUApi.SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSyncModeEnable(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltOperateMode(thirdChannel, SourceMode.SWE);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepSpacing(thirdChannel, SpacMode.LIN);
                    DicSMU3022F[thirdSession3022.IpString].ConfigFunctionShape(thirdChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceTransSpeed(thirdChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceMode(thirdChannel, Function.VOLT);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSenseMode(thirdChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltageRange(thirdChannel, EAsourceRangeV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigCurrentRange(thirdChannel, EACurRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceVoltageClampAmplitude(thirdChannel, EAsourceRangeV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(thirdChannel, sourceLimitIEA);

                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStart(thirdChannel, Function.VOLT, startVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStep(thirdChannel, Function.VOLT, stepVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStop(thirdChannel, Function.VOLT, endVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepInitial(thirdChannel, Function.VOLT, startVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepFinal(thirdChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepPoint(thirdChannel, Points);
                    DicSMU3022F[thirdSession3022.IpString].ConfigTrigCount(thirdChannel, Points);

                    DicSMU3022F[thirdSession3022.IpString].ConfigNPLC(thirdChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceDelay(thirdChannel, (double)StructConfig.Pd1SourceDelay / 1000);



                }


                int SOAChannel = 2;
                var FourSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);
                //SOA
                if (FourSession3022 != null && DicSMU3022F.ContainsKey(FourSession3022.IpString))
                {
                    SOAChannel = Convert.ToInt16(FourSession3022.Channel);
                    DicSMU3022F[FourSession3022.IpString].ConfigInternalSyncMode(SOAChannel, SyncMode.SLAV);

                    DicSMU3022F[FourSession3022.IpString].configSourceSync(SOAChannel, true);
                    DicSMU3022F[FourSession3022.IpString].ConfigSyncModeEnable(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigCurrOperateMode(SOAChannel, SourceMode.SWE);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepSpacing(SOAChannel, SpacMode.LIN);
                    DicSMU3022F[FourSession3022.IpString].ConfigFunctionShape(SOAChannel, FunctionShape.DC);

                    DicSMU3022F[FourSession3022.IpString].ConfigSourceTransSpeed(SOAChannel, Function.CURR, TransientSpeed.FAST);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceMode(SOAChannel, Function.CURR);
                    DicSMU3022F[FourSession3022.IpString].ConfigSenseMode(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigVoltageRange(SOAChannel, SOAVoltRange);
                    DicSMU3022F[FourSession3022.IpString].ConfigCurrentRange(SOAChannel, SOACurRange);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceVoltageClampAmplitude(SOAChannel, SOALimitV);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceCurrentClampAmplitude(SOAChannel, SOACur_mA / 1000);

                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStart(SOAChannel, Function.CURR, SOACur_mA / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStop(SOAChannel, Function.CURR, SOACur_mA / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStep(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepInitial(SOAChannel, Function.CURR, SOACur_mA / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepFinal(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepPoint(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigTrigCount(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigNPLC(SOAChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceDelay(SOAChannel, (double)StructConfig.SourceDelay / 1000);

                }

                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                DicSMU3022F[thirdSession3022.IpString].Initiate(thirdChannel);
                DateTime dt3022 = DateTime.Now;
                while (true)
                {
                    int lret2 = DicSMU3022F[thirdSession3022.IpString].FetchStatusOperationCondition(thirdChannel);
                    if (lret2 == 8) break;
                    if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                }

                if (SOAEnable)
                {
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 1);
                    DicSMU3022F[FourSession3022.IpString].Initiate(SOAChannel);
                    DateTime dt30221 = DateTime.Now;
                    while (true)
                    {
                        int lret2 = DicSMU3022F[FourSession3022.IpString].FetchStatusOperationCondition(SOAChannel);
                        if (lret2 == 8) break;
                        if (DateTime.Now.Subtract(dt30221).TotalSeconds > 3) break;
                        System.Threading.Thread.Sleep(10);
                    }
                }

                #endregion
                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                        if (SOAEnable)
                        {
                            System.Threading.Thread.Sleep(20);
                            DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                            DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                        }
                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);
                DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);
                if (SOAEnable)
                {
                    System.Threading.Thread.Sleep(20);
                    DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                }

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;
                    //sbStrs = new StringBuilder();
                    //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    //string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    double[] readEACurData = DicSMU3022F[thirdSession3022.IpString].FetchSweepCurrData(thirdChannel);

                    // double[] readEAVoltData = DicSMU3022F[thirdSession3022.IpString].FetchSweepVoltData(thirdChannel);

                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            VoltData.Add(sequence[i]);
                            CurrentData.Add(Math.Round(Convert.ToDouble(readEACurData[i]) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            //LDCurData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            LDCurData.Add(0);

                        }
                        catch (Exception e)
                        {
                        }
                    }
                    //try
                    //{
                    //    string MainPath = @"C:\RawData\";
                    //    System.IO.Directory.CreateDirectory(MainPath);
                    //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                    //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                    //    {
                    //        for (int i = 0; i < CurrentData.Count; i++)
                    //        {
                    //            sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { readEAVoltData[i], readEACurData[i], PdData[i], MpdData[i] }));
                    //        }
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //}
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                    System.Threading.Thread.Sleep(20);
                    DicSMU3022F[thirdSession3022.IpString].Abort(thirdChannel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                    if (SOAEnable)
                    {
                        System.Threading.Thread.Sleep(20);
                        DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                        DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                    }

                }
            }
            catch (Exception e)
            {
            }
        }

        public void StartDCSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {

            try
            {
                StartDCSweepTest(StructConfig, ref CurrentData, ref PdData, ref VoltData, ref RearPd, 0);
                return;

                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var SecSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                if (MasterSession == null || SlaveSession == null || SecSlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;

                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);
                int subNode2 = Convert.ToInt32(SecSlaveSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                List<double> sequence = new List<double>();

                for (int i = 0; i < Points; i++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                }

                if (StructConfig.IsList)
                {
                    if (File.Exists(StructConfig.ListPath))
                    {
                        sequence.Clear();
                        try
                        {
                            string[] readData = System.IO.File.ReadAllLines(StructConfig.ListPath);
                            for (int i = 0; i < readData.Length; i++)
                            {
                                sequence.Add(Convert.ToDouble(readData[i]));
                            }
                        }
                        catch
                        { }
                        Points = sequence.Count;
                    }
                }

                double startCur = StructConfig.StartCureent / 1000;
                double endCur = StructConfig.StopCurrent / 1000;

                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;
                double sourceLimitV = DFBVoltCamp_V;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                if (measDelay < 50e-6)
                    measDelay = 50e-6;

                double periodTime = measDelay + measAperture + 50e-6;

                DMM1ConfigDigit(SlaveSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(SecSlaveSession, Points, rangeDMM2, measAperture);


                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double OffsetCur = 600e-6;
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, OffsetCur }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));

                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { masterNode }));

                DicSMU[Session1].Write(sbStrs.ToString());

                if (StructConfig.IsList)
                {
                    ListAdd(Session1, masterNode, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur + OffsetCur, endCur + OffsetCur, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }

                #endregion

                ////Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                //        System.Threading.Thread.Sleep(500);
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 2)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        DicSMU[Session1].Write(sbStrs.ToString());
                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            CurrentData.Add(sequence[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            RearPd.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                        }
                        catch (Exception e)
                        {
                        }
                    }
                    try
                    {
                        string MainPath = @"C:\RawData\";
                        System.IO.Directory.CreateDirectory(MainPath);
                        string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                        {
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { CurrentData[i], PdData[i], RearPd[i], VoltData[i] }));
                            }
                        }
                    }
                    catch (Exception e)
                    {
                    }

                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
            }
            catch (Exception e)
            {
            }
        }


        public void StartDCSweepTest(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
     ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            StructConfig.TestCount = 1; // 
            Stopwatch stp = new Stopwatch();
            Stopwatch stp1 = new Stopwatch();
            stp.Start();
            stp.Stop();
            stp1.Start();

            Debug.WriteLine("Start TotalTest" + stp.ElapsedMilliseconds);
            stp.Restart();
            for (int ii = 0; ii < StructConfig.TestCount; ii++)
            {
                try
                {




                    var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                    var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                    var SecSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                    if (MasterSession == null || SlaveSession == null || SecSlaveSession == null)
                        return;
                    var Session1 = MasterSession.IpString;
                    var Session2 = SlaveSession.IpString;
                    var Session3 = SecSlaveSession.IpString;

                    int masterNode = Convert.ToInt32(MasterSession.Channel);
                    int subNode1 = Convert.ToInt32(SlaveSession.Channel);
                    int subNode2 = Convert.ToInt32(SecSlaveSession.Channel);

                    int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                    List<double> sequence = new List<double>();

                    for (int i = 0; i < Points; i++)
                    {
                        sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                    }

                    if (StructConfig.IsList)
                    {
                        if (File.Exists(StructConfig.ListPath))
                        {
                            sequence.Clear();
                            try
                            {
                                string[] readData = System.IO.File.ReadAllLines(StructConfig.ListPath);
                                for (int i = 0; i < readData.Length; i++)
                                {
                                    sequence.Add(Convert.ToDouble(readData[i]));
                                }
                            }
                            catch
                            { }
                            Points = sequence.Count;
                        }
                    }

                    double startCur = StructConfig.StartCureent / 1000;
                    double endCur = StructConfig.StopCurrent / 1000;

                    double sourceRangeV = StructConfig.MasterSensRange;
                    double measRangeV = StructConfig.MasterSensRange;
                    double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                    double measRangeI = StructConfig.MasterCurrentRange / 1000;
                    double sourceLimitV = DFBVoltCamp_V;

                    double measDelay = StructConfig.SourceDelay / 1000;
                    double measAperture = StructConfig.SourceNPLC / 1000;
                    double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                    double rangeDMM2 = StructConfig.RearPdRange / 1000;

                    double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                    if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                    if (measDelay < 50e-6)
                        measDelay = 50e-6;

                    double periodTime = measDelay + measAperture + 50e-6;


                    //DMM1ConfigDigit(SlaveSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                    //DMM1ConfigDigit(SecSlaveSession, Points, rangeDMM2, measAperture, measDelay, periodTime);

                    DMM2ConfigDigit0204(SlaveSession, Points, rangeDMM1, measAperture);
                    DMM2ConfigDigit0204(SecSlaveSession, Points, rangeDMM2, measAperture);
                    //DMMConfigDigitSlave_ex(SlaveSession, Points, rangeDMM1, measAperture, periodTime, StructConfig.TestCount);
                    //DMMConfigDigitSlave_ex(SecSlaveSession, Points, rangeDMM2, measAperture, periodTime, mmpCount);

                    StringBuilder sbStrs = new StringBuilder();

                    string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                    string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { masterNode });
                    string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });
                    #region SMU1

                    double OffsetCur = 00e-6;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, OffsetCur }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());


                    string SMUTimer1 = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { masterNode });
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { masterNode, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count= 1 \n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].passthrough = false \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].stimulus = {1} \n", new object[] { masterNode, SMUSourceTrigger }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 8 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].digio.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                    sbStrs.Append(string.Format("node[{0}].digio.trigger[1].stimulus = {1} \n", new object[] { masterNode, SMUTimer1 }));

                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].reset() \n", new object[] { masterNode }));
                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].clear() \n", new object[] { masterNode }));
                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].mode = 8 \n", new object[] { masterNode }));
                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].stimulus = {1} \n", new object[] { masterNode, SMUTimer1 }));

                    DicSMU[Session1].Write(sbStrs.ToString());

                    if (StructConfig.IsList)
                    {
                        ListAdd(Session1, masterNode, sequence.Select(x => x / 1000).ToList());
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));
                        DicSMU[Session1].Write(sbStrs.ToString());
                    }
                    else
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur + OffsetCur, endCur + OffsetCur, Points }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = 0 \n", new object[] { masterNode, ArmTrigger }));
                        DicSMU[Session1].Write(sbStrs.ToString());
                    }

                    #endregion

                    stp.Stop();
                    Debug.WriteLine("Start Initial Trigger" + stp.ElapsedMilliseconds);
                    stp.Restart();

                    ////Trigger 初始化
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                    DateTime time = DateTime.Now;
                    System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 2)));

                    while (true)
                    {
                        try
                        {
                            string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].status.operation.sweeping.condition) \n", new object[] { masterNode }));
                            if (IsComplete.Contains("0"))
                                break;
                        }
                        catch (Exception e)
                        {
                        }

                        if (DateTime.Now.Subtract(time).TotalSeconds > 10)
                        {
                            sbStrs = new StringBuilder();
                            sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { masterNode }));
                            DicSMU[Session1].Write(sbStrs.ToString());
                            break;
                        }
                        System.Threading.Thread.Sleep(10);
                    }
                    System.Threading.Thread.Sleep(80);
                    //等待结束
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    stp.Stop();
                    Debug.WriteLine("Start Over Trigger" + stp.ElapsedMilliseconds);
                    stp.Restart();
                    try
                    {
                        string a = DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode }));
                        //int count = Convert.ToInt32(a.Trim().ToString());
                        //if (count <= 0)
                        //    return;
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                        string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
                        stp.Stop();
                        Debug.WriteLine("Read Votlage Over" + stp.ElapsedMilliseconds);
                        stp.Restart();
                        // pd
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                        string[] _readPdData = DicSMU[Session2].Query(sbStrs.ToString()).Split(',');
                        double[] vR1 = ParseStringArrayToDouble(_readPdData);
                        string[] readPdData = GetSegmentAverages(vR1, 1);
                        stp.Stop();
                        Debug.WriteLine("Read Pd Over" + stp.ElapsedMilliseconds);
                        stp.Restart();
                        // mpd
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                        string[] _readRearPdData = DicSMU[Session3].Query(sbStrs.ToString()).Split(',');
                        double[] vR2 = ParseStringArrayToDouble(_readRearPdData);
                        string[] readRearPdData = GetSegmentAverages(vR2, 1); //
                        stp.Stop();
                        Debug.WriteLine("Read Mpd Over" + stp.ElapsedMilliseconds);
                        stp.Restart();
                        for (int i = 0; i < readVoltData.Length; i++)
                        {
                            try
                            {
                                CurrentData.Add(sequence[i]);
                                VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                                PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                                RearPd.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            }
                            catch (Exception e)
                            {
                            }
                        }
                        try
                        {
                            string MainPath = @"C:\RawData\";
                            System.IO.Directory.CreateDirectory(MainPath);
                            string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                            {
                                for (int i = 0; i < CurrentData.Count; i++)
                                {
                                    sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { CurrentData[i], PdData[i], RearPd[i], VoltData[i] }));
                                }
                            }
                        }
                        catch (Exception e)
                        {
                        }
                        stp.Stop();
                        Debug.WriteLine("Data Over" + stp.ElapsedMilliseconds);
                        stp.Restart();
                    }
                    catch (Exception e)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());
                    }
                }
                catch (Exception e)
                {
                }
            }

            stp1.Stop();
            Debug.WriteLine("End TotalTest   " + stp1.ElapsedMilliseconds);
            stp1.Restart();

        }


        private void DMMConfigDigitSlave(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture)
        {
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_TSPLINK3", new object[] { subNode1 });

            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;
            StringBuilder sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, rangeDMM }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1, measAperture }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, 1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();
            sbStrs.Append($"node[{subNode1}].defbuffer1.capacity = {Points * 1}\n"); // zxf
            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,{1}) \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER, {1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_FALLING \n", new object[] { subNode1 }));

            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

        }
        private void DMMConfigDigitSlave_ex(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture, double periodTime, int testCount)
        {
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_TSPLINK3", new object[] { subNode1 });

            //double sampleRate = Math.Round(1 / measAperture);
            double sampleRate = Math.Round((1 / (measAperture)) * (testCount));
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;
            StringBuilder sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, rangeDMM }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = {1} \n", new object[] { subNode1, measAperture * 0.9 }));
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, testCount }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();
            sbStrs.Append($"node[{subNode1}].defbuffer1.capacity = {Points * testCount}\n");

            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,{1}) \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,{1}) \n", new object[] { subNode1, testCount }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER, {1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_FALLING \n", new object[] { subNode1 }));

            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

        }


        public void ListAdd(string IpString, int masterNode, List<double> sequence)
        {
            int Span = 20;
            StringBuilder sbStrs = new StringBuilder();
            DicSMU[IpString].Write("mytable = {}\n");
            int count = (int)Math.Ceiling((double)sequence.Count / Span);
            for (int i = 0; i < count; i++)
            {
                sbStrs = new StringBuilder();
                for (int j = 0; j < Span; j++)
                {
                    if (i * Span + j >= sequence.Count) break;

                    sbStrs.Append(string.Format("table.insert(mytable,{0})\n", new object[] { sequence[i * Span + j] }));
                }
                DicSMU[IpString].Write(sbStrs.ToString());
            }

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].smua.trigger.source.listi(mytable)\n", new object[] { masterNode }));
            DicSMU[IpString].Write(sbStrs.ToString());
        }

        public void StartPulseSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
    ref List<double> RearPd)
        {
            try
            {
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var SecSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                if (MasterSession == null || SlaveSession == null || SecSlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;

                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);
                int subNode2 = Convert.ToInt32(SecSlaveSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                int SampCount = 1;
                List<double> curQueue = new List<double>();
                for (int i = 0; i < Points; i++)
                {
                    for (int j = 0; j < SampCount; j++)
                    {
                        curQueue.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                    }
                }
                double startCur = StructConfig.StartCureent / 1000;
                double endCur = StructConfig.StopCurrent / 1000;
                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;
                double sourceLimitV = DFBVoltCamp_V;
                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                double PulseRangeV = 5;
                double PulseRangeI = 1;
                double protectVsrc = 10;
                double protectVsns = 10;
                double pulseWidth = StructConfig.PulseOnTime / 1000;

                double pulsePeriod = (StructConfig.PulseOnTime + StructConfig.PulseOffTime) / 1000;

                if (measDelay < 3e-6)
                {
                    measDelay = 3e-6;
                }
                if (measAperture < 1e-6)
                {
                    measAperture = 1e-6;
                }

                if (pulseWidth < (measDelay + measAperture))
                {
                    pulseWidth = measDelay + measAperture;
                }

                if (pulseWidth < 10e-6)
                {
                    pulseWidth = 10e-6;
                }
                double periodTime = measDelay + measAperture;

                if (periodTime < pulsePeriod)
                {
                    periodTime = pulsePeriod;
                }

                DMM1ConfigDigit(SlaveSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(SecSlaveSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double offsetI = 800e-6;

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { masterNode, SampCount }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, offsetI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));

                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { masterNode }));

                //DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { masterNode, PulseRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { masterNode, PulseRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { masterNode, protectVsrc }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { masterNode, protectVsns }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { masterNode, measAperture }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, pulseWidth }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur + offsetI, endCur + offsetI, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 2)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());
                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            CurrentData.Add(curQueue[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            RearPd.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                        }
                        catch (Exception e)
                        {
                        }
                    }
                    //try
                    //{
                    //    string MainPath = @"C:\RawData\";
                    //    System.IO.Directory.CreateDirectory(MainPath);
                    //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";


                    //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                    //    {
                    //        for (int i = 0; i < CurrentData.Count; i++)
                    //        {
                    //            sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { CurrentData[i], PdData[i], RearPd[i], VoltData[i] }));
                    //        }
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //}

                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
            }
            catch (Exception e)
            {
            }
        }


        public void SOASweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
    ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false)
        {
            try
            {
                //LD
                var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                //PD
                var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                //MPD
                var fifthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);

                if (secondSession == null || thirdSession == null || fifthSession == null)
                    return;
                //LD
                var Session1 = secondSession.IpString;
                //PD
                var Session2 = thirdSession.IpString;
                //MPD
                var Session3 = fifthSession.IpString;

                int masterNode = Convert.ToInt32(secondSession.Channel);
                int subNode1 = Convert.ToInt32(thirdSession.Channel);
                int subNode2 = Convert.ToInt32(fifthSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                List<double> sequence = new List<double>();
                for (int ii = 0; ii < Points; ii++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
                }

                double startCur = StructConfig.StartCureent;
                double endCur = StructConfig.StopCurrent;
                double stepCur = StructConfig.StepCurrent;


                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double sourceLimitV = DFBVoltCamp_V;
                double sourceRangeV = VoltOutRange(DFBVoltCamp_V);
                double measRangeV = sourceRangeV;

                double EAvoltRangeV = VoltOutRange3022F(EAVolt);
                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EACurRange = CurOutRange3022F(EACurCamp_mA);

                double SOAVoltRangeV = VoltOutRange3022F(SOAVoltCamp_V);

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                if (measAperture < 50e-6)
                    measAperture = 50e-6;
                if (measDelay < 8e-6)
                    measDelay = 8e-6;

                double periodTime = measDelay + measAperture + 50e-6;

                DMM1ConfigDigit(thirdSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(fifthSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, LDCur / 1000, LDCur / 1000, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region 3022F

                int EAChannel = 1;
                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                //EA
                if (DicSMU3022F.ContainsKey(thirdSession3022.IpString))
                {
                    EAChannel = Convert.ToInt16(thirdSession3022.Channel);
                    DicSMU3022F[thirdSession3022.IpString].configSourceSync(EAChannel, true);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigInternalSyncMode(EAChannel, StdSMUApi.SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSyncModeEnable(EAChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltOperateMode(EAChannel, SourceMode.SWE);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepSpacing(EAChannel, SpacMode.LIN);
                    DicSMU3022F[thirdSession3022.IpString].ConfigFunctionShape(EAChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceTransSpeed(EAChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceMode(EAChannel, Function.VOLT);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSenseMode(EAChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltageRange(EAChannel, EAvoltRangeV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigCurrentRange(EAChannel, EACurRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceVoltageClampAmplitude(EAChannel, EAvoltRangeV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(EAChannel, sourceLimitIEA);

                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStart(EAChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStep(EAChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStop(EAChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepInitial(EAChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepFinal(EAChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepPoint(EAChannel, Points);
                    DicSMU3022F[thirdSession3022.IpString].ConfigTrigCount(EAChannel, Points);

                    DicSMU3022F[thirdSession3022.IpString].ConfigNPLC(EAChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceDelay(EAChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                }

                int SOAChannel = 2;
                var FourSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                //SOA
                if (DicSMU3022F.ContainsKey(FourSession3022.IpString))
                {
                    SOAChannel = Convert.ToInt16(FourSession3022.Channel);
                    DicSMU3022F[FourSession3022.IpString].ConfigInternalSyncMode(SOAChannel, SyncMode.SLAV);
                    DicSMU3022F[FourSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[FourSession3022.IpString].configSourceSync(SOAChannel, true);
                    DicSMU3022F[FourSession3022.IpString].ConfigSyncModeEnable(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigCurrOperateMode(SOAChannel, SourceMode.SWE);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepSpacing(SOAChannel, SpacMode.LIN);
                    DicSMU3022F[FourSession3022.IpString].ConfigFunctionShape(SOAChannel, FunctionShape.DC);

                    DicSMU3022F[FourSession3022.IpString].ConfigSourceTransSpeed(SOAChannel, Function.CURR, TransientSpeed.FAST);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceMode(SOAChannel, Function.CURR);
                    DicSMU3022F[FourSession3022.IpString].ConfigSenseMode(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigVoltageRange(SOAChannel, SOAVoltRangeV);
                    DicSMU3022F[FourSession3022.IpString].ConfigCurrentRange(SOAChannel, StructConfig.MasterCurrentRange / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceVoltageClampAmplitude(SOAChannel, SOAVoltCamp_V);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceCurrentClampAmplitude(SOAChannel, StructConfig.MasterCurrentRange / 1000);

                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStart(SOAChannel, Function.CURR, startCur / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStop(SOAChannel, Function.CURR, endCur / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStep(SOAChannel, Function.CURR, stepCur / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepInitial(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepFinal(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepPoint(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigTrigCount(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigNPLC(SOAChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceDelay(SOAChannel, (double)StructConfig.SourceDelay / 1000);
                }


                DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 1);
                DicSMU3022F[FourSession3022.IpString].Initiate(SOAChannel);

                if (EAEnable)
                {
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(EAChannel, 1);
                    DicSMU3022F[thirdSession3022.IpString].Initiate(EAChannel);
                }


                DateTime dt3022 = DateTime.Now;
                while (true)
                {
                    int lret1 = 8;
                    if (EAEnable)
                    {
                        lret1 = DicSMU3022F[thirdSession3022.IpString].FetchStatusOperationCondition(EAChannel);
                    }
                    int lret2 = DicSMU3022F[FourSession3022.IpString].FetchStatusOperationCondition(SOAChannel);
                    if (lret1 == 8 && lret2 == 8) break;
                    if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                }

                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session2].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session2].Write(sbStrs.ToString());

                        DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                        DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                        if (EAEnable)
                        {
                            DicSMU3022F[thirdSession3022.IpString].Abort(EAChannel);
                            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(EAChannel, 0);
                        }


                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                if (EAEnable)
                {
                    System.Threading.Thread.Sleep(20);
                    DicSMU3022F[thirdSession3022.IpString].Abort(EAChannel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(EAChannel, 0);
                }

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session2].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session3].Query(sbStrs.ToString()).Split(',');

                    var readVoltData = DicSMU3022F[FourSession3022.IpString].FetchSweepVoltData(SOAChannel);

                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            CurrentData.Add(sequence[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i]) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                        }
                        catch (Exception e)
                        {
                        }
                    }
                    //try
                    //{
                    //    string MainPath = @"C:\RawData\";
                    //    System.IO.Directory.CreateDirectory(MainPath);
                    //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                    //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                    //    {
                    //        for (int i = 0; i < PdData.Count; i++)
                    //        {
                    //            sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { VoltData[i], PdData[i], MpdData[i], CurrentData[i] }));
                    //        }
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //}

                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session2].Write(sbStrs.ToString());

                    DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                    if (EAEnable)
                    {
                        DicSMU3022F[thirdSession3022.IpString].Abort(EAChannel);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(EAChannel, 0);
                    }
                }
            }
            catch (Exception e)
            {
            }
        }

        public void SOASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
     ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false)
        {
            try
            {
                //LD
                var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                //PD
                var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                //MPD
                var fifthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);

                if (secondSession == null || thirdSession == null || fifthSession == null)
                    return;
                //LD
                var Session1 = secondSession.IpString;

                int masterNode = Convert.ToInt32(secondSession.Channel);
                int subNode1 = Convert.ToInt32(thirdSession.Channel);
                int subNode2 = Convert.ToInt32(fifthSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                List<double> sequence = new List<double>();
                for (int ii = 0; ii < Points; ii++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * ii);
                }

                double startCur = StructConfig.StartCureent;
                double endCur = StructConfig.StopCurrent;
                double stepCur = StructConfig.StepCurrent;


                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double sourceLimitV = DFBVoltCamp_V;
                double sourceRangeV = VoltOutRange(DFBVoltCamp_V);
                double measRangeV = sourceRangeV;

                double EAVoltRangeV = VoltOutRange3022F(EAVolt);
                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EACurRange = CurOutRange3022F(EACurCamp_mA);

                double SOAVoltRangeV = VoltOutRange3022F(SOAVoltCamp_V);


                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;
                double PulseRangeV = 5;
                double PulseRangeI = 1;
                double protectVsrc = 10;
                double protectVsns = 10;
                double pulseWidth = StructConfig.PulseOnTime / 1000;

                double pulsePeriod = (StructConfig.PulseOnTime + StructConfig.PulseOffTime) / 1000;

                if (measDelay < 3e-6)
                {
                    measDelay = 3e-6;
                }
                if (measAperture < 1e-6)
                {
                    measAperture = 1e-6;
                }

                if (pulseWidth < (measDelay + measAperture))
                {
                    pulseWidth = measDelay + measAperture;
                }

                if (pulseWidth < 10e-6)
                {
                    pulseWidth = 10e-6;
                }

                double periodTime = measDelay + measAperture;

                if (periodTime < pulsePeriod)
                {
                    periodTime = pulsePeriod;
                }

                StringBuilder sbStrs = new StringBuilder();

                DMM1ConfigDigit(thirdSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(fifthSession, Points, rangeDMM2, measAperture);

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double offsetI = 00e-6;

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = node[{0}].smua.OUTPUT_DCAMPS \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { masterNode, 1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, offsetI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));

                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].mode = 6 \n", new object[] { masterNode }));

                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                //DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { masterNode, PulseRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { masterNode, PulseRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { masterNode, protectVsrc }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { masterNode, protectVsns }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { masterNode, measAperture }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, pulseWidth }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, LDCur / 1000, LDCur / 1000, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region 3022F

                //System.Threading.Thread.Sleep(100);
                int EAChannel = 1;
                var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                //EA
                if (DicSMU3022F.ContainsKey(thirdSession3022.IpString))
                {
                    EAChannel = Convert.ToInt16(thirdSession3022.Channel);
                    DicSMU3022F[thirdSession3022.IpString].configSourceSync(EAChannel, true);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigInternalSyncMode(EAChannel, StdSMUApi.SyncMode.SLAV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSyncModeEnable(EAChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltOperateMode(EAChannel, SourceMode.SWE);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepSpacing(EAChannel, SpacMode.LIN);
                    DicSMU3022F[thirdSession3022.IpString].ConfigFunctionShape(EAChannel, FunctionShape.DC);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceTransSpeed(EAChannel, Function.VOLT, TransientSpeed.FAST);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceMode(EAChannel, Function.VOLT);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSenseMode(EAChannel, 1);

                    DicSMU3022F[thirdSession3022.IpString].ConfigVoltageRange(EAChannel, EAVoltRangeV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigCurrentRange(EAChannel, EACurRange);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceVoltageClampAmplitude(EAChannel, EAVoltRangeV);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceCurrentClampAmplitude(EAChannel, sourceLimitIEA);

                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStart(EAChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStep(EAChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepStop(EAChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepInitial(EAChannel, Function.VOLT, EAVolt);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepFinal(EAChannel, Function.VOLT, 0);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSweepPoint(EAChannel, Points);
                    DicSMU3022F[thirdSession3022.IpString].ConfigTrigCount(EAChannel, Points);

                    DicSMU3022F[thirdSession3022.IpString].ConfigNPLC(EAChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceDelay(EAChannel, (double)StructConfig.Pd1SourceDelay / 1000);
                }

                int SOAChannel = 2;
                var FourSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                //SOA
                if (DicSMU3022F.ContainsKey(FourSession3022.IpString))
                {
                    SOAChannel = Convert.ToInt16(FourSession3022.Channel);
                    DicSMU3022F[FourSession3022.IpString].ConfigInternalSyncMode(SOAChannel, SyncMode.SLAV);
                    DicSMU3022F[FourSession3022.IpString].ConfigSystemSyncMode(SyncMode.SLAV);
                    DicSMU3022F[FourSession3022.IpString].configSourceSync(SOAChannel, true);
                    DicSMU3022F[FourSession3022.IpString].ConfigSyncModeEnable(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigCurrOperateMode(SOAChannel, SourceMode.SWE);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepSpacing(SOAChannel, SpacMode.LIN);
                    DicSMU3022F[FourSession3022.IpString].ConfigFunctionShape(SOAChannel, FunctionShape.DC);

                    DicSMU3022F[FourSession3022.IpString].ConfigSourceTransSpeed(SOAChannel, Function.CURR, TransientSpeed.FAST);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceMode(SOAChannel, Function.CURR);
                    DicSMU3022F[FourSession3022.IpString].ConfigSenseMode(SOAChannel, 1);

                    DicSMU3022F[FourSession3022.IpString].ConfigVoltageRange(SOAChannel, SOAVoltRangeV);
                    DicSMU3022F[FourSession3022.IpString].ConfigCurrentRange(SOAChannel, StructConfig.MasterCurrentRange / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceVoltageClampAmplitude(SOAChannel, SOAVoltCamp_V);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceCurrentClampAmplitude(SOAChannel, StructConfig.MasterCurrentRange / 1000);

                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStart(SOAChannel, Function.CURR, startCur / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStop(SOAChannel, Function.CURR, endCur / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepStep(SOAChannel, Function.CURR, stepCur / 1000);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepInitial(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepFinal(SOAChannel, Function.CURR, 0);
                    DicSMU3022F[FourSession3022.IpString].ConfigSweepPoint(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigTrigCount(SOAChannel, Points);
                    DicSMU3022F[FourSession3022.IpString].ConfigNPLC(SOAChannel, (double)StructConfig.SourceNPLC / 20);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceDelay(SOAChannel, (double)StructConfig.SourceDelay / 1000);
                }


                DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 1);
                DicSMU3022F[FourSession3022.IpString].Initiate(SOAChannel);
                if (EAEnable)
                {
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(EAChannel, 1);
                    DicSMU3022F[thirdSession3022.IpString].Initiate(EAChannel);
                }

                DateTime dt3022 = DateTime.Now;
                while (true)
                {
                    int lret1 = 8;
                    if (EAEnable)
                    {
                        lret1 = DicSMU3022F[thirdSession3022.IpString].FetchStatusOperationCondition(EAChannel);
                    }
                    int lret2 = DicSMU3022F[FourSession3022.IpString].FetchStatusOperationCondition(SOAChannel);
                    if (lret1 == 8 && lret2 == 8) break;
                    if (DateTime.Now.Subtract(dt3022).TotalSeconds > 3) break;
                }

                #endregion


                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 2)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                        DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                        if (EAEnable)
                        {
                            DicSMU3022F[thirdSession3022.IpString].Abort(EAChannel);
                            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(EAChannel, 0);
                        }
                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);

                if (EAEnable)
                {
                    System.Threading.Thread.Sleep(20);
                    DicSMU3022F[thirdSession3022.IpString].Abort(EAChannel);
                    DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(EAChannel, 0);
                }

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    var readVoltData = DicSMU3022F[FourSession3022.IpString].FetchSweepVoltData(SOAChannel);

                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            CurrentData.Add(sequence[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i]) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                        }
                        catch (Exception e)
                        {
                        }
                    }
                    //try
                    //{
                    //    string MainPath = @"C:\RawData\";
                    //    System.IO.Directory.CreateDirectory(MainPath);
                    //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                    //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                    //    {
                    //        for (int i = 0; i < PdData.Count; i++)
                    //        {
                    //            sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { VoltData[i], PdData[i], MpdData[i], CurrentData[i] }));
                    //        }
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //}

                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    DicSMU3022F[FourSession3022.IpString].Abort(SOAChannel);
                    DicSMU3022F[FourSession3022.IpString].ConfigSourceOutputFunction(SOAChannel, 0);
                    if (EAEnable)
                    {
                        DicSMU3022F[thirdSession3022.IpString].Abort(EAChannel);
                        DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(EAChannel, 0);
                    }
                }
            }
            catch (Exception e)
            {
            }
        }

        public void SOAPulseSweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt)
        {

        }

        public void MutilChannelVoltSweep(SweepCurrentStruct StructConfig, ref List<double> LDCurrentData, ref List<double> LDVoltData,
            ref List<double> EACurrentData, ref List<double> EAVoltData, string SweepDev)
        {
            try
            {
                return;
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var SecSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);

                if (MasterSession == null || SlaveSession == null || SecSlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;
                var Session2 = SlaveSession.IpString;
                var Session3 = SecSlaveSession.IpString;


                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);
                int subNode2 = Convert.ToInt32(SecSlaveSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;

                string NoSweepDev = "";
                if (SweepDev.ToUpper() == "LD")
                    NoSweepDev = "EA";
                else if (SweepDev.ToUpper() == "EA")
                    NoSweepDev = "LD";

                double[] sequence = new double[Points];
                for (int i = 0; i < Points; i++)
                {
                    sequence[i] = StructConfig.StartCureent + StructConfig.StepCurrent * i;
                    if (NoSweepDev == "LD")
                        LDVoltData.Add(0);
                    else
                        LDVoltData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                    if (NoSweepDev == "EA")
                        EAVoltData.Add(0);
                    else
                        EAVoltData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                }


                double startCur = StructConfig.StartCureent;
                double endCur = StructConfig.StopCurrent;

                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;
                double sourceLimitV = 3;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                if (measAperture < 10e-6)
                    measAperture = 10e-6;
                if (measAperture < 8e-6)
                    measAperture = 8e-6;

                double periodTime = measDelay + measAperture + 100e-6;

                StringBuilder sbStrs = new StringBuilder();

                #region DMM5710-1
                string DMM1TspTriggerLine1 = string.Format("node[{0}].trigger.EVENT_TSPLINK1", new object[] { subNode1 });
                string DMM1Trigger1 = string.Format("node[{0}].trigger.EVENT_TIMER1", new object[] { subNode1 });
                string DMM1Trigger2 = string.Format("node[{0}].trigger.EVENT_TIMER2", new object[] { subNode1 });
                string DMM1Trigger3 = string.Format("node[{0}].trigger.EVENT_TIMER3", new object[] { subNode1 });

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].dmm.measure.range = {1} \n", new object[] { subNode1, rangeDMM1 }));
                sbStrs.Append(string.Format("node[{0}].dmm.measure.nplc = {1} \n", new object[] { subNode1, measAperture * 50 }));
                sbStrs.Append(string.Format("node[{0}].dmm.measure.count = 1 \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count = {1} \n", new object[] { subNode1, Points }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { subNode1, periodTime }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].start.generate = node[{0}].trigger.ON \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].start.stimulus = {1} \n", new object[] { subNode1, DMM1TspTriggerLine1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].enable = node[{0}].trigger.ON \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();

                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].reset() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].count = {1} \n", new object[] { subNode1, 1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].delay = {1} \n", new object[] { subNode1, 8e-6 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].start.stimulus = {1} \n", new object[] { subNode1, DMM1Trigger1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].enable = node[{0}].trigger.ON \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.timer[3].reset() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[3].count = {1} \n", new object[] { subNode1, 1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[3].delay = {1} \n", new object[] { subNode1, measDelay }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[3].start.stimulus = {1} \n", new object[] { subNode1, DMM1Trigger2 }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[3].enable = node[{0}].trigger.ON \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
                sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1Trigger2 }));
                sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1) \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER,{1},2) \n", new object[] { subNode1, Points }));
                sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());


                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].tsplink.line[1].reset() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].tsplink.line[1].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[1].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));

                sbStrs.Append(string.Format("node[{0}].tsplink.line[2].reset() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].tsplink.line[2].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[2].logic = node[{0}].trigger.LOGIC_POSITIVE \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[2].pulsewidth = {1} \n", new object[] { subNode1, 2e-6 }));
                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[2].stimulus = {1} \n", new object[] { subNode1, DMM1Trigger2 }));

                sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].logic = node[{0}].trigger.LOGIC_POSITIVE \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].pulsewidth = {1} \n", new object[] { subNode1, 2e-6 }));
                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkout[3].stimulus = {1} \n", new object[] { subNode1, DMM1Trigger3 }));
                DicSMU[Session2].Write(sbStrs.ToString());

                #endregion

                #region SMU1
                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string TspTrigger2 = string.Format("node[{0}].tsplink.trigger[2].EVENT_ID", new object[] { masterNode });

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measAperture * 50 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = node[{0}].tsplink.TRIG_SYNCHRONOUSM \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 2e-6 }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));

                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].mode = node[{0}].tsplink.TRIG_SYNCHRONOUSM \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { masterNode, startCur, endCur, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, TspTrigger2 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_ON \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 2)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session2].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        DicSMU[Session2].Write(sbStrs.ToString());
                        break;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                try
                {
                    //数据获取
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { masterNode }));
                    string[] readCurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    //sbStrs = new StringBuilder();
                    //sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    //string[] readPdData = DicSMU[Session2].Query(sbStrs.ToString()).Split(',');

                    for (int i = 0; i < readCurData.Length; i++)
                    {
                        try
                        {
                            LDCurrentData.Add(Math.Round(Convert.ToDouble(readCurData[i].TrimEnd()) * 1000, 6));
                            EACurrentData.Add(0);
                        }
                        catch (Exception e)
                        {
                        }
                    }

                    //try
                    //{
                    //    string MainPath = @"C:\RawData\";
                    //    System.IO.Directory.CreateDirectory(MainPath);
                    //    string saverawdatafilepath = MainPath + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";

                    //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                    //    {
                    //        for (int i = 0; i < readPdData.Length; i++)
                    //        {
                    //            sw.Write(string.Format("{0},{1} \r\n", new object[] { LDCurrentData[i], readVoltData[i].TrimEnd() }));
                    //        }
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //}

                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session2].Write(sbStrs.ToString());
                }
            }
            catch (Exception e)
            {
            }


        }

        public void MultichannelCurSweep(SweepCurrentStruct StructConfig, ref List<double> LDCurrentData, ref List<double> LDVoltData,
            ref List<double> EACurrentData, ref List<double> EAVoltData, bool IsEANeed)
        {

        }

        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
            ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true)
        {

        }

        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
            ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true)
        {

        }

        public void LIVSweepWithCurLimit(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
            ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {

        }
        public void LIVSweepWithCurLimit_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
            ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {

        }

        public void StartDCSweepWithSOA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
            ref List<double> RearPd, ref List<double> SOACurrentData, double SOAVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {

        }

        public void StartSOASweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
            ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {

        }
        public void EAPulseSweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt)
        {

        }

        public void EASweepWithMpd(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
            ref List<double> MpdData, double PdReserveVolt)
        {

        }

        public void StartDCStepSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
            ref List<double> RearPd, double SlaveRevseVoltage)
        {

        }

        public double ReadNormalVoltage(string resourceName)
        {
            double voltMeasure = 0;
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("print( node[{0}].{1}.measure.v()) \n", new object[] { node, channel }));
                                    string vReading = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading, out voltMeasure);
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
                            return DicSMU3022F[smu3022F.IpString].FetchSenseVoltage(channel);
                        }
                    }
                }
            }
            catch (Exception ex)
            { }
            return voltMeasure;
        }

        public double ReadNormalCurrent(string resourceName)
        {
            double curMeasure = 0;
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("print(node[{0}].{1}.measure.i()) \n", new object[] { node, channel }));
                                    string vReading = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading, out curMeasure);
                                    break;
                                }
                            case "Dev2":
                            case "Dev3":
                            case "Dev5":
                            case "Dev6":
                                {
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("print(node[{0}].dmm.digitize.read()) \n", new object[] { node }));
                                    string vReading = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading, out curMeasure);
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
                        var cur = DicSMU3022F[source.IpString].FetchSenseCurrent(channel);
                        return cur;
                    }
                }
            }
            catch
            { }
            return curMeasure;

        }

        public void SetOutputStatus(string resourceName, int status)
        {
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sbStrs.Append(string.Format("node[{0}].{1}.abort() \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.trigger.source.pulsewidth= 0 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.leveli= 0 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.levelv= 0 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.output = {2} \n", new object[] { node, channel, status }));
                                    break;
                                }
                        }
                        DicSMU[session].Write(sbStrs.ToString());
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

        public void EndPulseLd(string resourceName)
        {
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sbStrs.Append(string.Format("node[{0}].{1}.abort() \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.output = 0 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.trigger.source.pulsewidth= 0 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { node, channel }));
                                    break;
                                }
                        }
                        DicSMU[session].Write(sbStrs.ToString());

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

        public void EndLd(string resourceName)
        {
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sbStrs.Append(string.Format("node[{0}].{1}.abort() \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.leveli= 0 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.levelv= 0 \n", new object[] { node, channel }));

                                    sbStrs.Append(string.Format("node[{0}].{1}.source.output = 0 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.trigger.source.pulsewidth= 0 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { node, channel }));
                                    break;
                                }
                        }
                        DicSMU[session].Write(sbStrs.ToString());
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

        public void StartPluseLd(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double PulseOnTime,
            double PulseOffTime, int TimesCount = 10000)
        {
            try
            {
                double pulseWidth = PulseOnTime / 1000;
                double pulsePeriod = (PulseOnTime + PulseOffTime) / 1000;
                double measDelay = 1e-6;
                double measAperture = 1e-6;

                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {

                                    DicSMU[session].Write("reset(true)");
                                    Thread.Sleep(500);
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.sense = node[{0}].smua.SENSE_REMOTE \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 1 \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.measure.autozero = 0 \n", new object[] { node }));
                                    DicSMU[session].Write(sbStrs.ToString());




                                    string ArmTrigger = string.Format("node[{0}].smua.trigger.SWEEPING_EVENT_ID", new object[] { node });
                                    string Trigger1 = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { node });

                                    sbStrs = new StringBuilder();

                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { node, 10 }));
                                    DicSMU[session].Write(sbStrs.ToString());
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { node, 10 }));

                                    DicSMU[session].Write(sbStrs.ToString());
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { node, 40 }));
                                    DicSMU[session].Write(sbStrs.ToString());
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { node, 40 }));
                                    DicSMU[session].Write(sbStrs.ToString());
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { node, 0 }));
                                    DicSMU[session].Write(sbStrs.ToString());
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = 5e-6 \n", new object[] { node }));
                                    DicSMU[session].Write(sbStrs.ToString());
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = 5e-6 \n", new object[] { node }));

                                    DicSMU[session].Write(sbStrs.ToString());

                                    //sbStrs = new StringBuilder();
                                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { node }));
                                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { node }));
                                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { node }));
                                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { node, 20e-6 }));
                                    //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { node, Trigger1 }));
                                    //DicSMU[session].Write(sbStrs.ToString());

                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count = {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { node, pulsePeriod }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].passthrough = true \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].stimulus = {1} \n", new object[] { node, ArmTrigger }));
                                    DicSMU[session].Write(sbStrs.ToString());

                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[1].smua.ENABLE \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = {1}\n", new object[] { node, pulseWidth }));
                                    sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { node, 1 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { node, 3 }));

                                    double ldsource = CurrentLev / 1000;
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{1}, 1) \n", new object[] { node, ldsource }));
                                    
                                    DicSMU[session].Write(sbStrs.ToString());
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 0 \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1\n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { node, Trigger1 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 1\n", new object[] { node }));
                                    DicSMU[session].Write(sbStrs.ToString());
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { node }));
                                    DicSMU[session].Write(sbStrs.ToString());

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

        public void StartLd(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double CurrentRange = 1000)
        {
            double volt = 0;
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.func = node[{0}].{1}.OUTPUT_DCAMPS \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.rangev= {2} \n", new object[] { node, channel, 6 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.rangei= {2} \n", new object[] { node, channel, CurOutRange(CurrentLev) }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.limitv= {2} \n", new object[] { node, channel, VoltLimit }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.rangev= {2} \n", new object[] { node, channel, 6 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.rangei= {2} \n", new object[] { node, channel, CurOutRange(CurrentLev) }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.delay = {2} \n", new object[] { node, channel, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.nplc = {2} \n", new object[] { node, channel, 0.1 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.leveli = {2} \n", new object[] { node, channel, CurrentLev / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.output = 1 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("reading = node[{0}].{1}.measure.v() \n", new object[] { node, channel }));
                                    sbStrs.Append("print(reading) \n");
                                    string vReading1 = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading1, out volt);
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
            catch
            { }

        }

        public void StartVolt(string resourceName, string ChannelName, double VoltLev, double CurrentRange = 1000,
            double VoltRange = 10, double CurrentClamp = 1000, double Nplc = 1)
        {
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.func = node[{0}].{1}.OUTPUT_DCVOLTS \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.rangev= {2} \n", new object[] { node, channel, VoltRange }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.rangei= {2} \n", new object[] { node, channel, CurrentRange / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.limiti= {2} \n", new object[] { node, channel, CurrentClamp / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.rangev= {2} \n", new object[] { node, channel, VoltRange }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.rangei= {2} \n", new object[] { node, channel, CurrentRange / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.nplc = {2} \n", new object[] { node, channel, Nplc }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.levelv = {2} \n", new object[] { node, channel, VoltLev }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.output = 1 \n", new object[] { node, channel }));
                                    DicSMU[session].Write(sbStrs.ToString());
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
                            DicSMU3022F[smu3022F.IpString].ConfigVoltageRange(Channel, VoltOutRange3022F((VoltLev)));
                            DicSMU3022F[smu3022F.IpString].ConfigCurrentRange(Channel, (double)(CurrentRange) / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceCurrentClampAmplitude(Channel, CurrentClamp / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceVoltageAmplitude(Channel, VoltLev);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceOutputFunction(Channel, 1);
                        }
                    }
                }
            }
            catch
            { }
        }

        public double MeasureVolt(string resourceName, string ChannelName, double CurrentLev, double VoltLimit,
            double CurrentRange = 0.1, double VoltRange = 10, int WaitTime = 0, double Nplc = 1)
        {
            double volt = 0;
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.func = node[{0}].{1}.OUTPUT_DCAMPS \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.rangev= {2} \n", new object[] { node, channel, VoltRange }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.rangei= {2} \n", new object[] { node, channel, CurrentRange / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.limitv= {2} \n", new object[] { node, channel, VoltLimit }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.rangev= {2} \n", new object[] { node, channel, VoltRange }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.rangei= {2} \n", new object[] { node, channel, CurrentRange / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.delay = {2} \n", new object[] { node, channel, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.nplc = {2} \n", new object[] { node, channel, Nplc }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.leveli = {2} \n", new object[] { node, channel, CurrentLev / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.output = 1 \n", new object[] { node, channel }));
                                    DicSMU[session].Write(sbStrs.ToString());
                                    System.Threading.Thread.Sleep(WaitTime);
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("reading = node[{0}].{1}.measure.v() \n", new object[] { node, channel }));
                                    sbStrs.Append("print(reading) \n");
                                    string vReading1 = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading1, out volt);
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
                            DicSMU3022F[smu3022F.IpString].ConfigNPLC(Channel, Nplc);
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

                            DicSMU3022F[smu3022F.IpString].ConfigCurrentRange(Channel, (double)CurrentRange);
                            DicSMU3022F[smu3022F.IpString].ConfigVoltageRange(Channel, VoltRange);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceVoltageClampAmplitude(Channel, VoltLimit);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceCurrentAmplitude(Channel, CurrentLev / 1000);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceOutputFunction(Channel, 1);
                            System.Threading.Thread.Sleep(WaitTime);
                            return DicSMU3022F[smu3022F.IpString].FetchSenseVoltage(Channel);
                        }
                    }
                }
            }
            catch
            { }
            return volt;

        }

        public double MeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit,
            double VoltRange = 10, double CurrentRange = 1000, int WaitTime = 0, double Nplc = 1)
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
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.func = node[{0}].{1}.OUTPUT_DCVOLTS \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.rangev= {2} \n", new object[] { node, channel, VoltRange }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.rangei= {2} \n", new object[] { node, channel, CurrentRange / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.limiti= {2} \n", new object[] { node, channel, CurrentLimit / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.rangev= {2} \n", new object[] { node, channel, VoltRange }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.rangei= {2} \n", new object[] { node, channel, CurrentRange / 1000 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.delay = {2} \n", new object[] { node, channel, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.measure.nplc = {2} \n", new object[] { node, channel, Nplc }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.levelv = {2} \n", new object[] { node, channel, VoltLev }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.output = 1 \n", new object[] { node, channel }));
                                    DicSMU[session].Write(sbStrs.ToString());
                                    System.Threading.Thread.Sleep(WaitTime);
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("reading = node[{0}].{1}.measure.i() \n", new object[] { node, channel }));
                                    sbStrs.Append("print(reading) \n");
                                    string vReading1 = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading1, out cur);
                                    break;
                                }
                            case "Dev2":
                            case "Dev3":
                            case "Dev5":
                            case "Dev6":
                                {
                                    channel = "dmm";
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { node, CurrentRange / 1000 }));
                                    double samplerate = Math.Round(1 / (Nplc * 20));
                                    if (samplerate > 1e6) samplerate = 1e6;
                                    if (samplerate < 1e3) samplerate = 1e3;

                                    double aperture = Math.Round(Nplc / 50, 3);
                                    if (aperture < 1e-6) aperture = 1e-6;
                                    if (aperture > 1e-3) aperture = 1e-3;

                                    sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { node, samplerate }));
                                    sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = {1} \n", new object[] { node, aperture }));
                                    sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = 1 \n", new object[] { node }));
                                    sbStrs.Append(string.Format("print(node[{0}].dmm.digitize.read()) \n", new object[] { node }));

                                    string vReading3 = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading3, out cur);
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

        public double SetLevVoltLev(string resourceName, string ChannelName, double VoltLev, int WaitTime)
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
                        int node = Convert.ToInt16(smu.Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {

                                    sbStrs.Append(string.Format("node[{0}].{1}.source.levelv = {2} \n", new object[] { node, channel, VoltLev }));
                                    DicSMU[session].Write(sbStrs.ToString());
                                    System.Threading.Thread.Sleep(WaitTime);
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("reading = node[{0}].{1}.measure.i() \n", new object[] { node, channel }));
                                    sbStrs.Append("print(reading) \n");
                                    string vReading1 = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading1, out cur);
                                    break;
                                }
                            case "Dev2":
                            case "Dev3":
                            case "Dev5":
                            case "Dev6":
                                {
                                    System.Threading.Thread.Sleep(WaitTime);
                                    sbStrs.Append(string.Format("print(node[{0}].dmm.digitize.read()) \n", new object[] { node }));
                                    string vReading3 = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading3, out cur);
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
                            DicSMU3022F[smu3022F.IpString].ConfigSourceVoltageAmplitude(Channel, VoltLev);
                            DicSMU3022F[smu3022F.IpString].ConfigSourceOutputFunction(Channel, 1);
                            return DicSMU3022F[smu3022F.IpString].FetchSenseCurrent(Channel);
                        }
                    }
                }
            }
            catch
            { }
            return cur;
        }
        public double ChangeVolteageMeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit,
            double VoltRange = 10, double CurrentRange = 0.1, int WaitTime = 0, double Nplc = 1)
        {
            return 0;
        }


        public void CheckMonitorError(string resourceName, string ChannelName, ref string Message)
        {
            // throw new NotImplementedException();
        }

        public double VoltOutRange(double VoltRange)
        {
            double volt = Math.Abs(VoltRange);
            //if (volt <= 100)
            //    return 1;
            if (volt <= 6)
                return 6;
            return 40;
        }

        public double CurOutRange(double CurFix)
        {
            double Cur = Math.Abs(CurFix);
            if (Cur > 1500) return 3;
            if (Cur > 1000) return 1.5;

            if (Cur <= 10) return 0.01;
            if (Cur <= 100) return 0.1;

            return 1;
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


        public bool IsDryRun
        {
            get;
            set;
        }

        public void Dispose()
        {

        }

        public void ResetSMU(string resourceName)
        {

        }

        public void StartDCSweepSingle(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
            ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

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

            //Master
            int MasterChannel = 0;
            int SlaverChannel = 0;
            int SecondSlaverChannel = 0;
            //Master Ch1 Source Setting

            var Session = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            if (Session != null)
            {
                if (!DicSMU3022F.ContainsKey(Session.IpString)) return;

                MasterChannel = Convert.ToInt16(Session.Channel);
                var masterAPI = DicSMU3022F[Session.IpString];
                masterAPI.ClearScpiCommandLog();
                masterAPI.ConfigInternalSyncMode(MasterChannel, SyncMode.MAST);
                masterAPI.ConfigSystemSyncMode(SyncMode.MAST);
                masterAPI.configSourceSync(MasterChannel, true);
                masterAPI.ConfigInternalSyncMode(MasterChannel, SyncMode.MAST);
                //配置电压源的模式 
                masterAPI.ConfigVoltOperateMode(MasterChannel, SourceMode.SWE);
                if (StructConfig.IsList)
                {
                    //配置电流源模式 
                    masterAPI.ConfigCurrOperateMode(MasterChannel, SourceMode.LIST);
                }
                else
                    //配置扫描的模型 
                    masterAPI.ConfigSweepSpacing(MasterChannel, SpacMode.LIN);
                //配置输出形态   DC or 脉冲
                masterAPI.ConfigFunctionShape(MasterChannel, FunctionShape.DC);
                //同步模式使能 
                masterAPI.ConfigSyncModeEnable(MasterChannel, 1);
                // 配置上升速率
                masterAPI.ConfigSourceTransSpeed(MasterChannel, Function.CURR, TransientSpeed.FAST);

                //配置源的模式 
                masterAPI.ConfigSourceMode(MasterChannel, Function.CURR);

                //配置感应模式   o为两线制  1为四线制
                masterAPI.ConfigSenseMode(MasterChannel, 1);

                //配置电流量程 
                masterAPI.ConfigCurrentRange(MasterChannel, StructConfig.MasterCurrentRange / 1000);

                //配置电压量程 
                masterAPI.ConfigVoltageRange(MasterChannel, StructConfig.MasterSensRange);
                //配置钳制电压 
                masterAPI.ConfigSourceVoltageClampAmplitude(MasterChannel, StructConfig.DFBLimitV);
                double SourceLimitI = Math.Min(SMUConfig.SMUCurLimit, StructConfig.MasterCurrentRange / 1000);
                masterAPI.ConfigSourceCurrentClampAmplitude(MasterChannel, SourceLimitI);
                //配置NPLC
                masterAPI.ConfigNPLC(MasterChannel, (double)StructConfig.SourceNPLC / 20);

                if (StructConfig.IsList == false)
                {
                    //配置开始  结束  间隔  获取点数
                    masterAPI.ConfigSweepStart(MasterChannel, Function.CURR, StartCurrent);

                    masterAPI.ConfigSweepStop(MasterChannel, Function.CURR, EndCurrent);
                    masterAPI.ConfigSweepStep(MasterChannel, Function.CURR, StepCurrnt);
                }
                else
                {
                    ListAdd(masterAPI, ListCurrent, MasterChannel);
                    Points = ListCurrent.Count;
                }

                masterAPI.ConfigSweepInitial(MasterChannel, Function.CURR, initialCurrent / 1000);
                masterAPI.ConfigSweepFinal(MasterChannel, Function.CURR, FinalCurrent / 1000);
                masterAPI.ConfigSweepPoint(MasterChannel, Points);
                masterAPI.ConfigTrigCount(MasterChannel, Points);
                masterAPI.ConfigSourceDelay(MasterChannel, (double)StructConfig.SourceDelay / 1000);
                masterAPI.ConfigSourceOutputFunction(MasterChannel, 1);


            }

            DicSMU3022F[Session.IpString].Initiate(MasterChannel);

            wst.Stop();

            wst.Restart();
            while (true)
            {
                int lret = DicSMU3022F[Session.IpString].FetchStatusOperationCondition(MasterChannel);
                if (lret == 1024)
                    break;
            }

            wst.Stop();

            wst.Restart();
            double[] _ReadVotltData = DicSMU3022F[Session.IpString].FetchSweepVoltData(MasterChannel);
            VoltData = _ReadVotltData.Select(x => Math.Round(x * 1000, 6)).ToList();
            DicSMU3022F[Session.IpString].ConfigSourceOutputFunction(MasterChannel, 0);

        }

        private void ListAdd(StdSMUApi.SMUApi api, List<double> valueList, int channel, Function function = Function.CURR)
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
            }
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
            if (DicSMU3022F.ContainsKey(masterSession.IpString))
            {
                masterChannel = Convert.ToInt16(masterSession.Channel);
                DicSMU3022F[masterSession.IpString].ClearScpiCommandLog();
                DicSMU3022F[masterSession.IpString].ConfigInternalSyncMode(masterChannel, SyncMode.MAST);
                DicSMU3022F[masterSession.IpString].ConfigSystemSyncMode(SyncMode.MAST);
                //配置内部同步
                DicSMU3022F[masterSession.IpString].configSourceSync(masterChannel, false);
                DicSMU3022F[masterSession.IpString].ConfigSyncModeEnable(masterChannel, 1);

                DicSMU3022F[masterSession.IpString].ConfigVoltOperateMode(masterChannel, SourceMode.SWE);
                DicSMU3022F[masterSession.IpString].ConfigSweepSpacing(masterChannel, SpacMode.LIN);
                DicSMU3022F[masterSession.IpString].ConfigFunctionShape(masterChannel, FunctionShape.DC);

                DicSMU3022F[masterSession.IpString].ConfigSourceTransSpeed(masterChannel, Function.VOLT, TransientSpeed.FAST);
                DicSMU3022F[masterSession.IpString].ConfigSourceMode(masterChannel, Function.VOLT);
                DicSMU3022F[masterSession.IpString].ConfigSenseMode(masterChannel, 1);

                DicSMU3022F[masterSession.IpString].ConfigVoltageRange(masterChannel, StructConfig.MasterSensRange);
                DicSMU3022F[masterSession.IpString].ConfigCurrentRange(masterChannel, StructConfig.MasterCurrentRange / 1000);
                double SourceLimitI = Math.Min(SMUConfig.SMUCurLimit, StructConfig.MasterCurrentRange / 1000);
                DicSMU3022F[masterSession.IpString].ConfigSourceCurrentClampAmplitude(masterChannel, SourceLimitI);

                DicSMU3022F[masterSession.IpString].ConfigNPLC(masterChannel, (double)StructConfig.SourceNPLC / 20);
                DicSMU3022F[masterSession.IpString].ConfigSweepStart(masterChannel, Function.VOLT, startVolt + voltageOffset);
                DicSMU3022F[masterSession.IpString].ConfigSweepStop(masterChannel, Function.VOLT, endVolt + voltageOffset);
                DicSMU3022F[masterSession.IpString].ConfigSweepStep(masterChannel, Function.VOLT, stepVolt);
                DicSMU3022F[masterSession.IpString].ConfigSweepInitial(masterChannel, Function.VOLT, 0);
                DicSMU3022F[masterSession.IpString].ConfigSweepFinal(masterChannel, Function.VOLT, 0);
                DicSMU3022F[masterSession.IpString].ConfigSweepPoint(masterChannel, points);
                DicSMU3022F[masterSession.IpString].ConfigTrigCount(masterChannel, points);
                DicSMU3022F[masterSession.IpString].ConfigSourceDelay(masterChannel, (double)StructConfig.SourceDelay / 1000);
                DicSMU3022F[masterSession.IpString].ConfigSourceOutputFunction(masterChannel, 1);
            }

            DicSMU3022F[masterSession.IpString].Initiate(masterChannel);

            DateTime time = DateTime.Now;
            while (true)
            {
                int lret = DicSMU3022F[masterSession.IpString].FetchStatusOperationCondition(masterChannel);
                if (lret == 1024)
                    break;

                if (DateTime.Now.Subtract(time).TotalSeconds > 20)
                {
                    break;
                }
            }

            var readCurData = DicSMU3022F[masterSession.IpString].FetchSweepCurrData(masterChannel);
            // var readVoltage = DicSMU3022F[masterSession.IpString].FetchSweepVoltData(masterChannel);
            CurrentData = readCurData.Select(x => Math.Round(x * 1000, 6)).ToList();

            DicSMU3022F[masterSession.IpString].ConfigSyncModeEnable(masterChannel, 0);
            DicSMU3022F[masterSession.IpString].ConfigSourceOutputFunction(masterChannel, 0);
        }

        public double MeasureCurrentWithOutConfig(string resourceName, string ChannelName, double VoltLev, double CurrentLimit, double VoltRange = 10, double CurrentRange = 0.1, int WaitTime = 0, double Nplc = 1)
        {
            double cur = 0;
            try
            {
                if (SMUConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString))
                    {
                        var session = SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString;
                        int node = Convert.ToInt32(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (node)
                        {
                            case 2:
                            case 3:
                                {
                                    channel = "dmm";
                                    sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { node }));
                                    sbStrs.Append(string.Format("print(node[{0}].dmm.digitize.read()) \n", new object[] { node }));
                                    string vReading3 = DicSMU[session].Query(sbStrs.ToString());
                                    double.TryParse(vReading3, out cur);
                                    break;
                                }
                        }
                    }
                }
            }
            catch
            { }
            return cur;
        }

        public void EASweepWithMpd(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double PdReserveVolt, double LDCur)
        {

        }

        public void SOASweepWithAll(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void SOASweepWithAllByCur(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double LDCur, double EAVolt, double PdVolt, double MpdVolt, bool IsEAEnable = false)
        {
            throw new NotImplementedException();
        }

        public void SOASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void StartFFPSweepDC_Old(SweepCurrentStruct StructConfig, double FixValue, int SweepPoint)
        {
            try
            {
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                if (MasterSession == null || SlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;

                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);

                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;
                double sourceLimitV = DFBVoltCamp_V;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                if (measDelay < 50e-6)
                    measDelay = 50e-6;

                double periodTime = measDelay + measAperture + 50e-6;

                DMM1ConfigDigit(SlaveSession, SweepPoint, rangeDMM1, measAperture, measDelay, periodTime);
                StringBuilder sbStrs = new StringBuilder();
                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double OffsetCur = 0;
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, OffsetCur }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));

                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { masterNode }));

                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, SweepPoint }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, FixValue / 1000, FixValue / 1000, SweepPoint }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
            }
            catch (Exception e)
            {
            }
        }
        public void StartFFPSweepDC(SweepCurrentStruct StructConfig, double FixValue, int SweepPoint)
        {
            StringBuilder sbStrs = new StringBuilder();
            try
            {
              
                //StructConfig.ThirdSlaverSessionName = "Dev3";
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var SecSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (MasterSession == null || SlaveSession == null || SecSlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;
                var Session2 = SlaveSession.IpString;
                var Session3 = SecSlaveSession.IpString;
                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);
                int subNode2 = Convert.ToInt32(SecSlaveSession.Channel);
                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;
                double sourceLimitV = DFBVoltCamp_V;
                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                if (measDelay < 50e-6)
                    measDelay = 50e-6;
                double periodTime = measDelay + measAperture + 50e-6;
                //System.Threading.Thread.Sleep(200);


                sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].smua.reset() \n", new object[] { masterNode }));
                //DicSMU[Session1].Write(sbStrs.ToString());
                //System.Threading.Thread.Sleep(200);
                sbStrs = new StringBuilder();

                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { Convert.ToInt32(SlaveSession.Channel)}));
                DicSMU[SlaveSession.IpString].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();

                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { Convert.ToInt32(SecSlaveSession.Channel) }));
                DicSMU[SecSlaveSession.IpString].Write(sbStrs.ToString());

                DMM2ConfigDigit0204(SlaveSession, SweepPoint, rangeDMM1, measAperture, StructConfig.BufferIndex);
                DMM2ConfigDigit0204(SecSlaveSession, SweepPoint, rangeDMM1, measAperture);
                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double OffsetCur = 0.001;// FixValue / 1000;
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, OffsetCur }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                //20250220 leo
                sbStrs.Append(string.Format("node[{0}].smua.source.delay = {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());


                string SMUTimer1 = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { masterNode });
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count= 1 \n", new object[] { masterNode, SweepPoint }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].passthrough = false \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].stimulus = {1} \n", new object[] { masterNode, SMUSourceTrigger }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 8 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].stimulus = {1} \n", new object[] { masterNode, SMUTimer1 }));

                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].mode = 8 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[3].stimulus = {1} \n", new object[] { masterNode, SMUTimer1 }));

                DicSMU[Session1].Write(sbStrs.ToString());


                //20250220 leo
                sbStrs = new StringBuilder();
                //设置ArmLayer的Count= StructConfig.TestCount
                sbStrs.Append(string.Format("node[{0}].smua.trigger.arm.count  = 1 \n", new object[] { masterNode, StructConfig.TestCount }));
                //ArmLayer 初始化后等待Timer的trigger信号        
                sbStrs.Append(string.Format("node[{0}].smua.trigger.arm.stimulus = 0 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, SweepPoint }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, FixValue / 1000, FixValue / 1000, SweepPoint }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = 0 \n", new object[] { masterNode, ArmTrigger }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                #region SMU1

                //double OffsetCur = 0;
                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, OffsetCur }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                //DicSMU[Session1].Write(sbStrs.ToString());

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { masterNode, ArmTrigger }));

                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { masterNode }));

                //DicSMU[Session1].Write(sbStrs.ToString());

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, SweepPoint }));
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, FixValue / 1000, FixValue / 1000, SweepPoint }));
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                //DicSMU[Session1].Write(sbStrs.ToString());

                #endregion


                ////Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());            
            }
            catch (Exception e)
            {
            }
        }

        public void StartFFPSweepPulse(SweepCurrentStruct StructConfig, double FixValue, int SweepPoint)
        {
            try
            {
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                if (MasterSession == null || SlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;
                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);

                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;
                double sourceLimitV = DFBVoltCamp_V;
                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;

                double PulseRangeV = 5;
                double PulseRangeI = 1;
                double protectVsrc = 10;
                double protectVsns = 10;
                double pulseWidth = StructConfig.PulseOnTime / 1000;

                double pulsePeriod = (StructConfig.PulseOnTime + StructConfig.PulseOffTime) / 1000;

                if (measDelay < 3e-6)
                {
                    measDelay = 3e-6;
                }
                if (measAperture < 1e-6)
                {
                    measAperture = 1e-6;
                }

                if (pulseWidth < (measDelay + measAperture))
                {
                    pulseWidth = measDelay + measAperture;
                }

                if (pulseWidth < 10e-6)
                {
                    pulseWidth = 10e-6;
                }
                double periodTime = measDelay + measAperture;

                if (periodTime < pulsePeriod)
                {
                    periodTime = pulsePeriod;
                }

                DMM1ConfigDigit(SlaveSession, SweepPoint, rangeDMM1, measAperture, measDelay, periodTime);

                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1

                double offsetI = 0;

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { masterNode, 1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, offsetI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { masterNode, PulseRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { masterNode, PulseRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { masterNode, protectVsrc }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { masterNode, protectVsns }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { masterNode, measAperture }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, pulseWidth }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, SweepPoint }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, FixValue / 1000, FixValue / 1000, SweepPoint }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));

                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

            }
            catch (Exception e)
            {
            }
        }

        public void FetchFFPData_Old(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData)
        {
            var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            if (MasterSession == null || SlaveSession == null)
                return;
            var Session1 = MasterSession.IpString;
            int masterNode = Convert.ToInt32(MasterSession.Channel);
            int subNode1 = Convert.ToInt32(SlaveSession.Channel);
            try
            {
                DateTime time = DateTime.Now;
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        return;
                    }
                    System.Threading.Thread.Sleep(20);
                }

                StringBuilder sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                if (count <= 0) return;
                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { masterNode }));
                //string[] readCurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                //string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                for (int i = 0; i < count; i++)
                {
                    try
                    {
                        PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000 * 1000, 6));
                    }
                    catch (Exception e)
                    {
                    }
                }
            }
            catch (Exception e)
            {
                StringBuilder sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                DicSMU[Session1].Write(sbStrs.ToString());
            }

        }

        public void FetchFFPData(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData)
        {
            var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            if (MasterSession == null || SlaveSession == null)
                return;
            var Session1 = MasterSession.IpString;
            var Session2 = SlaveSession.IpString;
            int masterNode = Convert.ToInt32(MasterSession.Channel);
            int subNode1 = Convert.ToInt32(SlaveSession.Channel);
            if (StructConfig.BufferIndex < 1)
            {
                StructConfig.BufferIndex = 1;
            }
            string bufferI = $"defbuffer{StructConfig.BufferIndex}";
            string bufferV = $"nvbuffer{StructConfig.BufferIndex}";
            try
            {
                DateTime time = DateTime.Now;
                while (true)
                {

                    //try
                    //{
                    //    string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].status.operation.sweeping.condition) \n", new object[] { masterNode }));
                    //    if (IsComplete.Contains("0"))
                    //        break;
                    //}
                    //catch (Exception e)
                    //{
                    //}
                    try
                    {
                        string IsComplete = DicSMU[Session2].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }
                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        return;
                    }
                    System.Threading.Thread.Sleep(20);
                }
                System.Threading.Thread.Sleep(100);
                //OnMessage?.Invoke("FF End Sweep" + StructConfig.BufferIndex, 4);
                //OnMessage?.Invoke("FF FetchData SweepData" + StructConfig.BufferIndex, 5);
                StringBuilder sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                //var a = DicSMU[Session1].Query(string.Format("print(node[{0}].smua." + bufferV + ".n)\n", new object[] { masterNode }));
                //int count = Convert.ToInt32(Convert.ToDouble(a));
                //if (count <= 0) return;
                ////sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { masterNode }));
                //string[] readCurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                //string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("printbuffer(1, node[{0}]." + bufferI + ".n, node[{0}]." + bufferI + ".readings)\n", new object[] { subNode1 }));
                string[] readPdData = DicSMU[Session2].Query(sbStrs.ToString()).Split(',');

                for (int i = 0; i < readPdData.Length; i++)
                {
                    try
                    {
                        PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000 * 1000, 6));
                    }
                    catch (Exception e)
                    {
                    }
                }
              //  OnMessage?.Invoke("FF FetchData SweepData" + StructConfig.BufferIndex, 6);
            }
            catch (Exception e)
            {
                StringBuilder sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                DicSMU[Session1].Write(sbStrs.ToString());


                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());
            }

        }

        #region New Fun Sweep 
        private void DMM2ConfigDigit0204(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture, bool IsNeedInitialTrigger = true)
        {
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_DIGIO1", new object[] { subNode1 });
            //string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_TSPLINK3", new object[] { subNode1 });

            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;

            StringBuilder sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());
            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());
            //sbStrs = new StringBuilder();
            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].dmm.measure.autorange = node[{0}].dmm.OFF \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].defbuffer1.fillmode = node[{0}].buffer.FILL_ONCE \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append($"node[{subNode1}].defbuffer1.capacity = {Points * 2 }\n");
            DicSMU[Session.IpString].Write(sbStrs.ToString());




            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            System.Threading.Thread.Sleep(100);
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, rangeDMM }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            System.Threading.Thread.Sleep(100);

            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1, measAperture }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, 1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());


            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].digio.line[1].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].digio.line[1].mode = node[{0}].digio.MODE_TRIGGER_IN \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.digin[1].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();

            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,{1}) \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER, {1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());
            if (IsNeedInitialTrigger)
            {
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                DicSMU[Session.IpString].Write(sbStrs.ToString());
            }

        }

        private void DMM2ConfigDigit0204(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture, int bufferidex)
        {
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_DIGIO1", new object[] { subNode1 });
            //string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_TSPLINK3", new object[] { subNode1 });

            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;

            StringBuilder sbStrs = new StringBuilder();
            if (bufferidex < 1)
            {
                bufferidex = 1;
            }
            string bufferI = $"defbuffer{bufferidex}";
            //sbStrs = new StringBuilder();

            //sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());


            sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());
            //sbStrs = new StringBuilder();
            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].dmm.measure.autorange = node[{0}].dmm.OFF \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}]." + bufferI + ".fillmode = node[{0}].buffer.FILL_ONCE \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}]." + bufferI + ".clear() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append($"node[{subNode1}].defbuffer{bufferidex}.capacity = {Points * 2 }\n");
            DicSMU[Session.IpString].Write(sbStrs.ToString());




            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}]." + bufferI + ".clear() \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            System.Threading.Thread.Sleep(100);
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, rangeDMM }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            System.Threading.Thread.Sleep(100);

            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1, measAperture }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, 1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());


            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].digio.line[1].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].digio.line[1].mode = node[{0}].digio.MODE_TRIGGER_IN \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.digin[1].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();

            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, " + bufferI + ") \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, " + bufferI + ",{1}) \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER, {1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());


        }

        private void DMM2ConfigDigit0219(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture, int TestCount, bool IsNeedInitialTrigger = true)
        {
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_DIGIO1", new object[] { subNode1 });
            //string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_TSPLINK3", new object[] { subNode1 });

            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;

            StringBuilder sbStrs = new StringBuilder();

            sbStrs = new StringBuilder();
            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].dmm.measure.autorange = node[{0}].dmm.OFF \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].defbuffer1.fillmode = node[{0}].buffer.FILL_ONCE \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append($"node[{subNode1}].defbuffer1.capacity = {Points * TestCount + 100 }\n");
            DicSMU[Session.IpString].Write(sbStrs.ToString());




            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, rangeDMM }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1, measAperture }));
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, 1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());


            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].digio.line[1].reset() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].digio.line[1].mode = node[{0}].digio.MODE_TRIGGER_IN \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.digin[1].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,{1}) \n", new object[] { subNode1, 1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER, {1},2) \n", new object[] { subNode1, Points * TestCount }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());
            if (IsNeedInitialTrigger)
            {
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                DicSMU[Session.IpString].Write(sbStrs.ToString());
            }

        }
        public void LIVSweepWithEANew_ArmLayer(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,ref List<double> MpdData, ref List<double> EACurData,
            ref List<double> CurrentData_5Times, ref List<double> VoltData_5Times, ref List<double> PdData_5Times, ref List<double> MpdData_5Times,
            double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0)//Brain  LMT
        {
            VoltData = new List<double>();
            EACurData = new List<double>();
            PdData = new List<double>();
            MpdData = new List<double>();
            CurrentData = new List<double>();

            CurrentData_5Times = new List<double>();
            VoltData_5Times = new List<double>();
            PdData_5Times = new List<double>();
            MpdData_5Times = new List<double>();


            int OgrCount = 0;
            List<double> sequence = new List<double>();
            StringBuilder sbStrs = new StringBuilder();

            var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            int thirdChannel = 0;
            thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);


            var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            var SecSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
            if (MasterSession == null || SlaveSession == null || SecSlaveSession == null)
                return;
            var Session1 = MasterSession.IpString;
            var Session2 = SlaveSession.IpString;
            var Session3 = SecSlaveSession.IpString;

            int masterNode = Convert.ToInt32(MasterSession.Channel);
            int subNode1 = Convert.ToInt32(SlaveSession.Channel);
            int subNode2 = Convert.ToInt32(SecSlaveSession.Channel);
            bool isBackward = StructConfig.IsBackward;
            double ldK = isBackward ? -1 : 1;//只涉及到LD的电流电压
            try
            {
                #region Parameter
                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                OgrCount = Points;

                for (int i = 0; i < Points; i++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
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
                                    sequence.Add(Convert.ToDouble(readData[i]));
                                    OgrCount = OgrCount + 1;
                                }
                            }
                        }
                        catch
                        { }
                        Points = sequence.Count;
                    }
                }

                double startCur = StructConfig.StartCureent / 1000;
                double endCur = StructConfig.StopCurrent / 1000;

                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;
                double sourceLimitV = DFBVoltCamp_V;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                if (measDelay < 50e-6)
                    measDelay = 50e-6;
                double periodTime = measDelay + measAperture + 50e-6;
                #endregion

                string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { masterNode });
                //smua.trigger.SWEEPING_EVENT_ID
                string TimerTriggerSource = string.Format("node[{0}].smua.trigger.SWEEPING_EVENT_ID", new object[] { masterNode });

                string StartTimeCT = timeGetTime().ToString();

                #region  Timer  Trigger Arm
                //先定义一个Timer  Timer  Control ARM               
                sbStrs = new StringBuilder();



                //复位Timer[1]
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { masterNode }));
                //设置Timer[1]的周期= periodTime+StructConfig.StepOffset
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { masterNode, periodTime * Points + StructConfig.StepOffset }));
                //设置Timer[1]的Count= StructConfig.TestCount
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count= {1} \n", new object[] { masterNode, StructConfig.TestCount }));
                //设置Timer[1]的立即out 一个Trigger
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].passthrough = true \n", new object[] { masterNode }));
                //设置Timer[1]的立即执行，无需等待
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].stimulus = {1} \n", new object[] { masterNode, TimerTriggerSource }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region  ArmLayer
                string ArmTimer = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { masterNode });
                sbStrs = new StringBuilder();
                //设置ArmLayer的Count= StructConfig.TestCount
                sbStrs.Append(string.Format("node[{0}].smua.trigger.arm.count  = {1} \n", new object[] { masterNode, StructConfig.TestCount }));
                //ArmLayer 初始化后等待Timer的trigger信号        
                sbStrs.Append(string.Format("node[{0}].smua.trigger.arm.stimulus = {1} \n", new object[] { masterNode, ArmTimer }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region SMU1

                //double OffsetCur = 00e-6;
                double biasLevel = StructConfig.LDBiasCurrent / 1000;//YXG 20250802 trun on 之前将电流水平设置为起点可以消除liv扫描前的电压过冲
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, biasLevel*ldK }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, 0 }));//Brain 20250217
                sbStrs.Append(string.Format("node[{0}].smua.source.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());


                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 8 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].stimulus = {1} \n", new object[] { masterNode, SMUSourceTrigger }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #region  扫描数据下载
                if (StructConfig.IsList)
                {
                    ListAdd(Session1, masterNode, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));

                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus =0\n", new object[] { masterNode, string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", masterNode) }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur* ldK/* + OffsetCur*/, endCur* ldK/* + OffsetCur*/, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.endsweep.action = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = 0\n", new object[] { masterNode, string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", masterNode) }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                #endregion


                #endregion
                string Rec1 = DicSMU[Session1].Query(string.Format("print(\"1\") \n", new object[] { masterNode }));
                System.Threading.Thread.Sleep(10);
                DMM2ConfigDigit0219(SlaveSession, Points, rangeDMM1, measAperture * 0.9, StructConfig.TestCount, StructConfig.IsList);
                DMM2ConfigDigit0219(SecSlaveSession, Points, rangeDMM2, measAperture * 0.9, StructConfig.TestCount, StructConfig.IsList);
                string EndTimeCT = timeGetTime().ToString();
                OnMessage?.Invoke($"{(StructConfig.MasterSessionName == "Dev1" ? "RightStationTestLIVSetParameterTime" : "LeftStationTestLIVSetParameterTime")} ,{StartTimeCT},{EndTimeCT}", 4);

                StartTimeCT = timeGetTime().ToString();
                #region initiate Trigger
                ////Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode2 }));
                DicSMU[Session3].Write(sbStrs.ToString());

                string Rec2 = DicSMU[Session2].Query(string.Format("print(\"1\") \n", new object[] { subNode1 }));

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                OnMessage?.Invoke($"LIV SweepStart", 4);
                System.Threading.Thread.Sleep(StructConfig.TestCount * Convert.ToInt32((periodTime * Points + StructConfig.StepOffset) * 1000));
                DateTime time = DateTime.Now;
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session2].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }
                    if (DateTime.Now.Subtract(time).TotalSeconds > 30)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { masterNode }));
                        DicSMU[Session1].Write(sbStrs.ToString());
                        break;
                    }
                    System.Threading.Thread.Sleep(10);
                }
                System.Threading.Thread.Sleep(10);
                #endregion

                EndTimeCT = timeGetTime().ToString();
                OnMessage?.Invoke($"{(StructConfig.MasterSessionName == "Dev1" ? "RightStationTestLIVTime" : "LeftStationTestLIVTime")} ,{StartTimeCT},{EndTimeCT}", 4);
                StartTimeCT = timeGetTime().ToString();
                #region Read Data
                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                List<double> LstreadCurData = new List<double>();
                List<double> LstreadVoData = new List<double>();
                List<double> LstreadPdData = new List<double>();
                List<double> LstreadRearPdData = new List<double>();
                Stopwatch StppWatchReadData = new Stopwatch();
                StppWatchReadData.Restart();



                Task ReadVoltCurrent = new Task(new Action(() => {
                    try
                    {

                        StringBuilder Tmp = new StringBuilder();
                        //Current                          
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { masterNode }));
                        string a = DicSMU[Session1].Query(Tmp.ToString());
                        string[] readCurData = a.Split(',');
                        //Volt
                        Tmp = new StringBuilder();
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                        string[] readVoltData = DicSMU[Session1].Query(Tmp.ToString()).Split(',');
                        for (int i = 0; i < readCurData.Length; i++)
                        {
                            //LstreadCurData.Add(Convert.ToDouble(readCurData[i]) * 1000);
                            //LstreadVoData.Add(Convert.ToDouble(readVoltData[i]) * 1000);
                            LstreadCurData.Add(Convert.ToDouble(readCurData[i]) * 1000 * ldK);
                            LstreadVoData.Add(Convert.ToDouble(readVoltData[i]) * 1000 * ldK);
                        }

                    }
                    catch (Exception exp)
                    { }
                }));
                Task ReadPdMpd = new Task(new Action(() => {
                    try
                    {
                        StringBuilder Tmp = new StringBuilder();
                        Tmp.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                        string[] readRearPdData = DicSMU[Session3].Query(Tmp.ToString()).Split(',');
                        for (int i = 0; i < readRearPdData.Length; i++)
                        {
                            LstreadRearPdData.Add(Convert.ToDouble(readRearPdData[i]) * 1000);
                        }
                    }
                    catch (Exception exp)
                    { }
                    try
                    {
                        StringBuilder Tmp = new StringBuilder();
                        Tmp.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                        string[] readPdData = DicSMU[Session2].Query(Tmp.ToString()).Split(',');
                        for (int i = 0; i < readPdData.Length; i++)
                        {
                            LstreadPdData.Add(Convert.ToDouble(readPdData[i]) * 1000);
                        }
                    }
                    catch (Exception ex)
                    { }
                }));
                ReadPdMpd.Start();
                ReadVoltCurrent.Start();
                System.Threading.Thread.Sleep(10);
                ReadVoltCurrent.Wait();
                ReadPdMpd.Wait();
                EndTimeCT = timeGetTime().ToString();
                OnMessage?.Invoke($"{(StructConfig.MasterSessionName == "Dev1" ? "RightStationTestLIVReadBackDataTime" : "LeftStationTestLIVReadBackDataTime")} ,{StartTimeCT},{EndTimeCT}", 4);
                OnMessage?.Invoke($"LIV FetchDataCount={LstreadCurData.Count}-{LstreadPdData.Count}-{LstreadVoData.Count}", 0);
                List<double> _LstreadCurData = new List<double>();
                List<double> _LstreadVoData = new List<double>();
                List<double> _LstreadPdData = new List<double>();
                List<double> _LstreadRearPdData = new List<double>();
                if (StructConfig.TestCount > 1)
                {

                    int DropCount = 2;
                    for (int p = 0; p < LstreadCurData.Count; p++)
                    {
                        if (p >= DropCount * Points)
                        {
                            _LstreadCurData.Add(LstreadCurData[p]);
                            _LstreadVoData.Add(LstreadVoData[p]);
                            _LstreadPdData.Add(LstreadPdData[p]);
                            _LstreadRearPdData.Add(LstreadRearPdData[p]);
                        }
                    }
                    CurrentData.Clear();
                    VoltData.Clear();
                    PdData.Clear();
                    MpdData.Clear();
                    EACurData.Clear();
                    CurrentData = CalculateAverageByGroup(LstreadCurData.ToArray(), OgrCount).ToList();
                    VoltData = CalculateAverageByGroup(LstreadVoData.ToArray(), OgrCount).ToList();
                    PdData = CalculateAverageByGroup(LstreadPdData.ToArray(), OgrCount).ToList();
                    MpdData = CalculateAverageByGroup(LstreadRearPdData.ToArray(), OgrCount).ToList();
                    for (int k = 0; k < MpdData.Count; k++)
                        EACurData.Add(0);

                    new Task(() => {
                        try
                        {
                            string timeFile = $"D:\\Semight\\Time\\OriginTime\\";
                            System.IO.Directory.CreateDirectory(timeFile);
                            string FilePath = $"{timeFile}\\{StructConfig.OCR}-{(StructConfig.MasterSessionName == "Dev1" ? "Right" : "Left")}{DateTime.Now.ToString("yyyy-MM-dd_hh_mm_ss")}.csv";
                            using (StreamWriter sw = new StreamWriter(FilePath, true))
                            {
                                sw.WriteLine("Current");
                                sw.WriteLine(string.Join(",", _LstreadCurData.ToArray()));
                                sw.WriteLine("Volt");
                                sw.WriteLine(string.Join(",", _LstreadVoData.ToArray()));
                                sw.WriteLine("Pd");
                                sw.WriteLine(string.Join(",", _LstreadPdData.ToArray()));
                                sw.WriteLine("Mpd");
                                sw.WriteLine(string.Join(",", _LstreadRearPdData.ToArray()));
                            }
                            string time25File = $"D:\\Semight\\Time\\25Time\\";
                            System.IO.Directory.CreateDirectory(time25File);
                            FilePath = $"{time25File}\\{StructConfig.OCR}-{(StructConfig.MasterSessionName == "Dev1" ? "Right" : "Left")}{DateTime.Now.ToString("yyyy-MM-dd_hh_mm_ss")}.csv";
                            using (StreamWriter sw = new StreamWriter(FilePath, true))
                            {
                                sw.WriteLine("Current");
                                sw.WriteLine(string.Join(",", LstreadCurData.ToArray()));
                                sw.WriteLine("Volt");
                                sw.WriteLine(string.Join(",", LstreadVoData.ToArray()));
                                sw.WriteLine("Pd");
                                sw.WriteLine(string.Join(",", LstreadPdData.ToArray()));
                                sw.WriteLine("Mpd");
                                sw.WriteLine(string.Join(",", LstreadRearPdData.ToArray()));
                            }
                        }
                        catch
                        { }
                    }).Start();
                    CurrentData_5Times = LstreadCurData;
                    VoltData_5Times = LstreadVoData;
                    PdData_5Times = LstreadPdData;
                    MpdData_5Times = LstreadRearPdData;
                }
                else
                {
                    CurrentData.Clear();
                    VoltData.Clear();
                    PdData.Clear();
                    MpdData.Clear();
                    EACurData.Clear();
                    CurrentData = LstreadCurData;
                    VoltData = LstreadVoData;
                    PdData = LstreadPdData;
                    MpdData = LstreadRearPdData;
                    for (int k = 0; k < MpdData.Count; k++)
                        EACurData.Add(0);
                }
                PdData[0] = 0;
                MpdData[0] = 0;
            }
            catch (Exception e)
            {
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                DicSMU[Session3].Write(sbStrs.ToString());
            }
            #endregion

        }

        public void LIVVoltSweepWithEA(SweepVoltStruct StructConfig, double MPDBias, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData)
        {
            VoltData = new List<double>();
            PdData = new List<double>();
            MpdData = new List<double>();
            CurrentData = new List<double>();
            int OgrCount = 0;
            List<double> sequence = new List<double>();
            StringBuilder sbStrs = new StringBuilder();

            var MPDBiasSession = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.MPDBiasSessionName);

            int MPDBiasChannel = Convert.ToInt16(MPDBiasSession.Channel);
            DicSMU3022F[MPDBiasSession.IpString].ConfigSourceOutputFunction(MPDBiasChannel, 1);

            var LDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.LDSessionName);
            var PDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.PDSessionName);
            var MPDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MPDSessionName);
            if (LDSession == null || PDSession == null || MPDSession == null)
                return;
            var LDIP = LDSession.IpString;
            var PDIP = PDSession.IpString;
            var MPDIP = MPDSession.IpString;

            int LDNode = Convert.ToInt32(LDSession.Channel);
            int PDNode = Convert.ToInt32(PDSession.Channel);
            int MPDNode = Convert.ToInt32(MPDSession.Channel);
            bool isBackward = StructConfig.IsBackward;
            double ldK = isBackward ? -1 : 1;//只涉及到LD的电流电压
            try
            {
                #region Parameter
                int Points = (int)Math.Abs(Math.Round((StructConfig.StartVolt - StructConfig.StopVolt) / StructConfig.StepVolt)) + 1;
                OgrCount = Points;

                for (int i = 0; i < Points; i++)
                {
                    sequence.Add(StructConfig.StartVolt + StructConfig.StepVolt * i);
                }

                double startVolt = StructConfig.StartVolt;
                double endVolt = StructConfig.StopVolt;
                double sourceRangeV = StructConfig.LDVoltRange;
                double measRangeCur = StructConfig.LDCurrentRange/1000;
                double sourceLimitI = StructConfig.LDCurrentLimit/1000;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.NPLC / 1000;
                double rangeDMM1 = StructConfig.PDRange / 1000;
                double rangeDMM2 = StructConfig.MPDRange / 1000;

                double measNplc2602 = Math.Round(StructConfig.NPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                if (measDelay < 50e-6)
                    measDelay = 50e-6;
                double periodTime = measDelay + measAperture + 50e-6;
                #endregion

                string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { LDNode });
                //smua.trigger.SWEEPING_EVENT_ID
                string TimerTriggerSource = string.Format("node[{0}].smua.trigger.SWEEPING_EVENT_ID", new object[] { LDNode });

                string StartTimeCT = timeGetTime().ToString();

                #region  Timer  Trigger Arm
                //先定义一个Timer  Timer  Control ARM               
                sbStrs = new StringBuilder();



                //复位Timer[1]
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { LDNode }));
                //设置Timer[1]的周期= periodTime+StructConfig.StepOffset
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { LDNode, periodTime * Points + StructConfig.CoolingTime }));
                //设置Timer[1]的Count= StructConfig.TestCount
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count= {1} \n", new object[] { LDNode, StructConfig.TestCount }));
                //设置Timer[1]的立即out 一个Trigger
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].passthrough = true \n", new object[] { LDNode }));
                //设置Timer[1]的立即执行，无需等待
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].stimulus = {1} \n", new object[] { LDNode, TimerTriggerSource }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                #endregion

                #region  ArmLayer
                string ArmTimer = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { LDNode });
                sbStrs = new StringBuilder();
                //设置ArmLayer的Count= StructConfig.TestCount
                sbStrs.Append(string.Format("node[{0}].smua.trigger.arm.count  = {1} \n", new object[] { LDNode, StructConfig.TestCount }));
                //ArmLayer 初始化后等待Timer的trigger信号        
                sbStrs.Append(string.Format("node[{0}].smua.trigger.arm.stimulus = {1} \n", new object[] { LDNode, ArmTimer }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                #endregion

                #region SMU1

                //double OffsetCur = 00e-6;
                double biasLevel =0;
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { LDNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { LDNode }));

                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { LDNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { LDNode, sourceLimitI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LDNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { LDNode, biasLevel }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { LDNode, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { LDNode, measRangeCur }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { LDNode, 0 }));//Brain 20250217
                sbStrs.Append(string.Format("node[{0}].smua.source.delay = {1} \n", new object[] { LDNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { LDNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { LDNode, 1 }));
                DicSMU[LDIP].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 8 \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].pulsewidth = {1} \n", new object[] { LDNode, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].stimulus = {1} \n", new object[] { LDNode, SMUSourceTrigger }));
                DicSMU[LDIP].Write(sbStrs.ToString());

                #region  扫描数据下载
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { LDNode }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LDNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LDNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { LDNode, sourceLimitI }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { LDNode, startVolt * ldK, endVolt * ldK, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.endsweep.action = 0 \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = 0\n", new object[] { LDNode, string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", LDNode) }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                #endregion


                #endregion
                string Rec1 = DicSMU[LDIP].Query(string.Format("print(\"1\") \n", new object[] { LDNode }));
                System.Threading.Thread.Sleep(10);
                DMM2ConfigDigit0219(PDSession, Points, rangeDMM1, measAperture * 0.9, StructConfig.TestCount, false);
                DMM2ConfigDigit0219(MPDSession, Points, rangeDMM2, measAperture * 0.9, StructConfig.TestCount, false);
                string EndTimeCT = timeGetTime().ToString();
                OnMessage?.Invoke($"{(StructConfig.LDSessionName == "Dev1" ? "RightStationTestLIVSetParameterTime" : "LeftStationTestLIVSetParameterTime")} ,{StartTimeCT},{EndTimeCT}", 4);

                StartTimeCT = timeGetTime().ToString();
                #region initiate Trigger
                ////Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { PDNode }));
                DicSMU[PDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { MPDNode }));
                DicSMU[MPDIP].Write(sbStrs.ToString());
                Thread.Sleep(100);

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { LDNode }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                OnMessage?.Invoke($"LIV SweepStart", 4);
                System.Threading.Thread.Sleep(StructConfig.TestCount * Convert.ToInt32((periodTime * Points) * 1000)+500);
                DateTime time = DateTime.Now;
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[PDIP].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { PDNode }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }
                    if (DateTime.Now.Subtract(time).TotalSeconds > 30)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { LDNode }));
                        DicSMU[LDIP].Write(sbStrs.ToString());
                        break;
                    }
                    System.Threading.Thread.Sleep(10);
                }
                System.Threading.Thread.Sleep(10);
                #endregion

                EndTimeCT = timeGetTime().ToString();
                OnMessage?.Invoke($"{(StructConfig.LDSessionName == "Dev1" ? "RightStationTestLIVTime" : "LeftStationTestLIVTime")} ,{StartTimeCT},{EndTimeCT}", 4);
                StartTimeCT = timeGetTime().ToString();
                #region Read Data
                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LDNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { LDNode }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                List<double> LstreadCurData = new List<double>();
                List<double> LstreadVoData = new List<double>();
                List<double> LstreadPdData = new List<double>();
                List<double> LstreadRearPdData = new List<double>();
                Stopwatch StppWatchReadData = new Stopwatch();
                StppWatchReadData.Restart();


                Task ReadVoltCurrent = new Task(new Action(() => {
                    try
                    {

                        StringBuilder Tmp = new StringBuilder();
                        //Current                          
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { LDNode }));
                        string a = DicSMU[LDIP].Query(Tmp.ToString());
                        string[] readCurData = a.Split(',');
                        //Volt
                        Tmp = new StringBuilder();
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { LDNode }));
                        string[] readVoltData = DicSMU[LDIP].Query(Tmp.ToString()).Split(',');
                        for (int i = 0; i < readCurData.Length; i++)
                        {
                            LstreadCurData.Add(Convert.ToDouble(readCurData[i]) * 1000 * ldK);
                            LstreadVoData.Add(Convert.ToDouble(readVoltData[i]) * 1000 * ldK);
                        }
                    }
                    catch (Exception exp)
                    { }
                }));
                Task ReadPdMpd = new Task(new Action(() => {
                    try
                    {
                        StringBuilder Tmp = new StringBuilder();
                        Tmp.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { MPDNode }));
                        string[] readRearPdData = DicSMU[MPDIP].Query(Tmp.ToString()).Split(',');
                        for (int i = 0; i < readRearPdData.Length; i++)
                        {
                            LstreadRearPdData.Add(Convert.ToDouble(readRearPdData[i]) * 1000);
                        }
                    }
                    catch (Exception exp)
                    { }
                    try
                    {
                        StringBuilder Tmp = new StringBuilder();
                        Tmp.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { PDNode }));
                        string[] readPdData = DicSMU[PDIP].Query(Tmp.ToString()).Split(',');
                        for (int i = 0; i < readPdData.Length; i++)
                        {
                            LstreadPdData.Add(Convert.ToDouble(readPdData[i]) * 1000);
                        }
                    }
                    catch (Exception ex)
                    { }
                }));
                ReadPdMpd.Start();
                ReadVoltCurrent.Start();
                System.Threading.Thread.Sleep(10);
                ReadVoltCurrent.Wait();
                ReadPdMpd.Wait();
                EndTimeCT = timeGetTime().ToString();
                OnMessage?.Invoke($"{(StructConfig.LDSessionName == "Dev1" ? "RightStationTestLIVReadBackDataTime" : "LeftStationTestLIVReadBackDataTime")} ,{StartTimeCT},{EndTimeCT}", 4);
                OnMessage?.Invoke($"LIV FetchDataCount={LstreadCurData.Count}-{LstreadPdData.Count}-{LstreadVoData.Count}", 0);
                #endregion
                List<double> _LstreadCurData = new List<double>();
                List<double> _LstreadVoData = new List<double>();
                List<double> _LstreadPdData = new List<double>();
                List<double> _LstreadRearPdData = new List<double>();
                if (StructConfig.TestCount > 1)
                {

                    int DropCount = 2;
                    for (int p = 0; p < LstreadCurData.Count; p++)
                    {
                        if (p >= DropCount * Points)
                        {
                            _LstreadCurData.Add(LstreadCurData[p]);
                            _LstreadVoData.Add(LstreadVoData[p]);
                            _LstreadPdData.Add(LstreadPdData[p]);
                            _LstreadRearPdData.Add(LstreadRearPdData[p]);
                        }
                    }
                    CurrentData.Clear();
                    VoltData.Clear();
                    PdData.Clear();
                    MpdData.Clear();
                    CurrentData = CalculateAverageByGroup(LstreadCurData.ToArray(), OgrCount).ToList();
                    VoltData = CalculateAverageByGroup(LstreadVoData.ToArray(), OgrCount).ToList();
                    PdData = CalculateAverageByGroup(LstreadPdData.ToArray(), OgrCount).ToList();
                    MpdData = CalculateAverageByGroup(LstreadRearPdData.ToArray(), OgrCount).ToList();

                    new Task(() => {
                        try
                        {
                            string timeFile = $"D:\\Semight\\Time\\OriginTime\\";
                            System.IO.Directory.CreateDirectory(timeFile);
                            string FilePath = $"{timeFile}\\{StructConfig.OCR}-{(StructConfig.LDSessionName == "Dev1" ? "Right" : "Left")}{DateTime.Now.ToString("yyyy-MM-dd_hh_mm_ss")}.csv";
                            using (StreamWriter sw = new StreamWriter(FilePath, true))
                            {
                                sw.WriteLine("Current");
                                sw.WriteLine(string.Join(",", _LstreadCurData.ToArray()));
                                sw.WriteLine("Volt");
                                sw.WriteLine(string.Join(",", _LstreadVoData.ToArray()));
                                sw.WriteLine("Pd");
                                sw.WriteLine(string.Join(",", _LstreadPdData.ToArray()));
                                sw.WriteLine("Mpd");
                                sw.WriteLine(string.Join(",", _LstreadRearPdData.ToArray()));
                            }
                            string time25File = $"D:\\Semight\\Time\\25Time\\";
                            System.IO.Directory.CreateDirectory(time25File);
                            FilePath = $"{time25File}\\{StructConfig.OCR}-{(StructConfig.LDSessionName == "Dev1" ? "Right" : "Left")}{DateTime.Now.ToString("yyyy-MM-dd_hh_mm_ss")}.csv";
                            using (StreamWriter sw = new StreamWriter(FilePath, true))
                            {
                                sw.WriteLine("Current");
                                sw.WriteLine(string.Join(",", LstreadCurData.ToArray()));
                                sw.WriteLine("Volt");
                                sw.WriteLine(string.Join(",", LstreadVoData.ToArray()));
                                sw.WriteLine("Pd");
                                sw.WriteLine(string.Join(",", LstreadPdData.ToArray()));
                                sw.WriteLine("Mpd");
                                sw.WriteLine(string.Join(",", LstreadRearPdData.ToArray()));
                            }
                        }
                        catch
                        { }
                    }).Start();

                }
                else
                {
                    CurrentData.Clear();
                    VoltData.Clear();
                    PdData.Clear();
                    MpdData.Clear();
                    CurrentData = LstreadCurData;
                    VoltData = LstreadVoData;
                    PdData = LstreadPdData;
                    MpdData = LstreadRearPdData;
                }
                PdData[0] = 0;
                MpdData[0] = 0;
            }
            catch (Exception e)
            {
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LDNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LDNode, 0 }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                DicSMU[PDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));
                DicSMU[MPDIP].Write(sbStrs.ToString());
            }


        }
        public void LIVSweepWithEANew_ArmLayer_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0)//Brain  LMT
        {
            int TestCount = 1;//将测试次数默认为1，大于1扫第二次时钟会异常

            VoltData = new List<double>();
            EACurData = new List<double>();
            PdData = new List<double>();
            MpdData = new List<double>();
            CurrentData = new List<double>();
            int OgrCount = 0;
            List<double> sequence = new List<double>();
            StringBuilder sbStrs = new StringBuilder();
            var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            int thirdChannel = 0;
            thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);

            var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
            var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
            var SecSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
            if (MasterSession == null || SlaveSession == null || SecSlaveSession == null)
                return;
            var Session1 = MasterSession.IpString;
            var Session2 = SlaveSession.IpString;
            var Session3 = SecSlaveSession.IpString;

            int masterNode = Convert.ToInt32(MasterSession.Channel);
            int subNode1 = Convert.ToInt32(SlaveSession.Channel);
            int subNode2 = Convert.ToInt32(SecSlaveSession.Channel);
            try
            {

                string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { masterNode });
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 8 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].pulsewidth = {1} \n", new object[] { masterNode, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].stimulus = {1} \n", new object[] { masterNode, SMUSourceTrigger }));
                DicSMU[Session1].Write(sbStrs.ToString());
                Thread.Sleep(100);


                #region Parameter
                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                OgrCount = Points;

                for (int i = 0; i < Points; i++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                }
                if (StructConfig.IsList)
                {
                    if (File.Exists(StructConfig.ListPath))
                    {

                        sequence.Clear();
                        try
                        {
                            string[] readData = System.IO.File.ReadAllLines(StructConfig.ListPath);
                            for (int n = 0; n < TestCount; n++)
                            {
                                OgrCount = 0;
                                for (int i = 0; i < readData.Length; i++)
                                {
                                    sequence.Add(Convert.ToDouble(readData[i]));
                                    OgrCount = OgrCount + 1;
                                }
                            }
                        }
                        catch
                        { }
                        Points = sequence.Count;
                    }
                }

                double startCur = StructConfig.StartCureent / 1000;
                double endCur = StructConfig.StopCurrent / 1000;

                double sourceRangeV = StructConfig.MasterSensRange;
                double measRangeV = StructConfig.MasterSensRange;
                double sourceRangeI = StructConfig.MasterCurrentRange / 1000;
                double measRangeI = StructConfig.MasterCurrentRange / 1000;
                double sourceLimitV = DFBVoltCamp_V;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);

                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                double pulseWidth = StructConfig.PulseOnTime / 1000;

                double pulsePeriod = (StructConfig.PulseOnTime + StructConfig.PulseOffTime) / 1000;
                //smua.trigger.SWEEPING_EVENT_ID
                string TimerTriggerSource = string.Format("node[{0}].smua.trigger.SWEEPING_EVENT_ID", new object[] { masterNode });
                string StartTimeCT = timeGetTime().ToString();

                bool isBackward = StructConfig.IsBackward;
                double ldK = isBackward ? -1 : 1;//只涉及到LD的电流电压

                DMM2ConfigDigit0219(SlaveSession, Points, rangeDMM1, measAperture * 0.9, TestCount, StructConfig.IsList);
                DMM2ConfigDigit0219(SecSlaveSession, Points, rangeDMM2, measAperture * 0.9, TestCount, StructConfig.IsList);
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode2 }));
                DicSMU[Session3].Write(sbStrs.ToString());

                string Rec2 = DicSMU[Session2].Query(string.Format("print(\"1\") \n", new object[] { subNode1 }));

                #endregion

                #region  Timer  Trigger  Source
                string SourceTimer1 = string.Format("node[{0}].trigger.timer[2].EVENT_ID", new object[] { masterNode });//timer延时到达时                //先定义一个Timer  Timer  Control ARM               
                sbStrs = new StringBuilder();
                //复位Timer[1]
                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].reset() \n", new object[] { masterNode }));
                //设置Timer[1]的周期= periodTime+StructConfig.StepOffset
                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].delay = {1} \n", new object[] { masterNode, pulsePeriod }));
                //设置Timer[1]的Count= TestCount
                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].count= {1} \n", new object[] { masterNode, Points }));
                //设置Timer[1]的立即out 一个Trigger
                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].passthrough = true\n", new object[] { masterNode }));
                //设置Timer[1]的立即执行，无需等待
                sbStrs.Append(string.Format("node[{0}].trigger.timer[2].stimulus = {1} \n", new object[] { masterNode, string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", masterNode) }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region  Timer  Trigger Arm
                //先定义一个Timer  Timer  Control ARM               
                sbStrs = new StringBuilder();
                //复位Timer[1]
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { masterNode }));
                //设置Timer[1]的周期= periodTime+StructConfig.StepOffset
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { masterNode, pulsePeriod * Points + StructConfig.StepOffset }));
                //设置Timer[1]的Count= TestCount
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count= {1} \n", new object[] { masterNode, 1}));
                //设置Timer[1]的立即out 一个Trigger
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].passthrough = true \n", new object[] { masterNode }));
                //设置Timer[1]的立即执行，无需等待
                sbStrs.Append(string.Format("node[{0}].trigger.timer[1].stimulus = {1} \n", new object[] { masterNode, TimerTriggerSource }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region  ArmLayer
                string ArmTimer = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { masterNode });
                sbStrs = new StringBuilder();
                //设置ArmLayer的Count= TestCount
                sbStrs.Append(string.Format("node[{0}].smua.trigger.arm.count  = {1} \n", new object[] { masterNode, 1 }));
                //ArmLayer 初始化后等待Timer的trigger信号        
                sbStrs.Append(string.Format("node[{0}].smua.trigger.arm.stimulus = {1} \n", new object[] { masterNode, ArmTimer }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region SMU1

                //double OffsetCur = 00e-6;
                double biasLevel = StructConfig.LDBiasCurrent / 1000;
                sbStrs = new StringBuilder();
               // sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { masterNode }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { masterNode, sourceRangeV }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, biasLevel* ldK }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { masterNode, 0 }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { masterNode, measRangeV }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, measRangeI }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { masterNode, 0 }));//Brain 20250217
                //sbStrs.Append(string.Format("node[{0}].smua.source.delay = {1} \n", new object[] { masterNode, measDelay }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { masterNode, measNplc2602 }));
                //sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { masterNode, 10 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { masterNode, 10 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { masterNode,40 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { masterNode, 20}));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { masterNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { masterNode, measAperture }));
                DicSMU[Session1].Write(sbStrs.ToString());




                #region  扫描数据下载
                if (StructConfig.IsList)
                {
                    ListAdd(Session1, masterNode, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));

                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus =0\n", new object[] { masterNode, string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", masterNode) }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { masterNode }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, pulseWidth }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur * ldK/* + OffsetCur*/, endCur * ldK/* + OffsetCur*/, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.endsweep.action = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1}\n", new object[] { masterNode, SourceTimer1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                #endregion


                #endregion

                string Rec1 = DicSMU[Session1].Query(string.Format("print(\"1\") \n", new object[] { masterNode }));
                System.Threading.Thread.Sleep(10);               
         
                string EndTimeCT = timeGetTime().ToString();
                OnMessage?.Invoke($"{(StructConfig.MasterSessionName=="Dev1"? "RightStationTestLIVSetParameterTime":"LeftStationTestLIVSetParameterTime")} ,{StartTimeCT},{EndTimeCT}", 4);

                StartTimeCT = timeGetTime().ToString();

                #region initiate Trigger
                ////Trigger 初始化
 
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                OnMessage?.Invoke($"LIV SweepStart", 4);

                if (TestCount>1)
                {
                    for (int i = 0; i < TestCount-1; i++)
                    {
                        System.Threading.Thread.Sleep(150 + Convert.ToInt32((pulsePeriod * Points + StructConfig.StepOffset) * 1000));
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                        DicSMU[Session1].Write(sbStrs.ToString());
                    }

                }
                //if (triggerIndex < TestCount)
                //{
                //    sbStrs = new StringBuilder();
                //    sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));

                //    //sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { masterNode }));
                //    //sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                //    //sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                //    DicSMU[Session1].Write(sbStrs.ToString());
                //    goto PulseSweep;
                //}


                DateTime time = DateTime.Now;
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session2].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { subNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }
                    if (DateTime.Now.Subtract(time).TotalSeconds > 30)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { masterNode }));
                        DicSMU[Session1].Write(sbStrs.ToString());
                        break;
                    }
                    System.Threading.Thread.Sleep(10);
                }
                System.Threading.Thread.Sleep(50);
                #endregion

                EndTimeCT = timeGetTime().ToString();
                OnMessage?.Invoke($"{(StructConfig.MasterSessionName == "Dev1" ? "RightStationTestLIVTime" : "LeftStationTestLIVTime")} ,{StartTimeCT},{EndTimeCT}", 4);
                StartTimeCT = timeGetTime().ToString();
                #region Read Data
                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                List<double> LstreadCurData = new List<double>();
                List<double> LstreadVoData = new List<double>();
                List<double> LstreadPdData = new List<double>();
                List<double> LstreadRearPdData = new List<double>();
                Stopwatch StppWatchReadData = new Stopwatch();
                StppWatchReadData.Restart();

                Task ReadVoltCurrent = new Task(new Action(() => {
                    try
                    {

                        StringBuilder Tmp = new StringBuilder();
                        //Current                          
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { masterNode }));
                        string a = DicSMU[Session1].Query(Tmp.ToString());
                        string[] readCurData = a.Split(',');
                        //Volt
                        Tmp = new StringBuilder();
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                        string[] readVoltData = DicSMU[Session1].Query(Tmp.ToString()).Split(',');
                        for (int i = 0; i < readCurData.Length; i++)
                        {
                            //LstreadCurData.Add(Convert.ToDouble(readCurData[i]) * 1000);
                            //LstreadVoData.Add(Convert.ToDouble(readVoltData[i]) * 1000);
                            LstreadCurData.Add(Convert.ToDouble(readCurData[i]) * 1000 * ldK);
                            LstreadVoData.Add(Convert.ToDouble(readVoltData[i]) * 1000 * ldK);
                        }

                    }
                    catch (Exception exp)
                    { }
                }));
                Task ReadPdMpd = new Task(new Action(() => {
                    try
                    {
                        StringBuilder Tmp = new StringBuilder();
                        Tmp.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                        string[] readRearPdData = DicSMU[Session3].Query(Tmp.ToString()).Split(',');
                        for (int i = 0; i < readRearPdData.Length; i++)
                        {
                            LstreadRearPdData.Add(Convert.ToDouble(readRearPdData[i]) * 1000);
                        }
                    }
                    catch (Exception exp)
                    { }
                    try
                    {
                        StringBuilder Tmp = new StringBuilder();
                        Tmp.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        Tmp.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                        string[] readPdData = DicSMU[Session2].Query(Tmp.ToString()).Split(',');
                        for (int i = 0; i < readPdData.Length; i++)
                        {
                            LstreadPdData.Add(Convert.ToDouble(readPdData[i]) * 1000);
                        }
                    }
                    catch (Exception ex)
                    { }
                }));
                ReadPdMpd.Start();
                ReadVoltCurrent.Start();
                System.Threading.Thread.Sleep(100);
                ReadVoltCurrent.Wait();
                ReadPdMpd.Wait();
                EndTimeCT = timeGetTime().ToString();
                OnMessage?.Invoke($"{(StructConfig.MasterSessionName == "Dev1" ? "RightStationTestLIVReadBackDataTime" : "LeftStationTestLIVReadBackDataTime")} ,{StartTimeCT},{EndTimeCT}", 4);

                OnMessage?.Invoke($"LIV FetchDataCount={LstreadCurData.Count}-{LstreadPdData.Count}-{LstreadVoData.Count}", 0);
                List<double> _LstreadCurData = new List<double>();
                List<double> _LstreadVoData = new List<double>();
                List<double> _LstreadPdData = new List<double>();
                List<double> _LstreadRearPdData = new List<double>();
                if (TestCount > 1)
                {

                    int DropCount = 2;
                    for (int p = 0; p < LstreadCurData.Count; p++)
                    {
                        if (p >= DropCount * Points)
                        {
                            _LstreadCurData.Add(LstreadCurData[p]);
                            _LstreadVoData.Add(LstreadVoData[p]);
                            _LstreadPdData.Add(LstreadPdData[p]);
                            _LstreadRearPdData.Add(LstreadRearPdData[p]);
                        }
                    }
                    CurrentData.Clear();
                    VoltData.Clear();
                    PdData.Clear();
                    MpdData.Clear();
                    EACurData.Clear();
                    CurrentData = CalculateAverageByGroup(LstreadCurData.ToArray(), OgrCount).ToList();
                    VoltData = CalculateAverageByGroup(LstreadVoData.ToArray(), OgrCount).ToList();
                    PdData = CalculateAverageByGroup(LstreadPdData.ToArray(), OgrCount).ToList();
                    MpdData = CalculateAverageByGroup(LstreadRearPdData.ToArray(), OgrCount).ToList();
                    for (int k = 0; k < MpdData.Count; k++)
                        EACurData.Add(0);

                    new Task(() => {
                        try
                        {
                            string finalPath = "D:\\Semight\\Time-Pulse\\Final";
                            System.IO.Directory.CreateDirectory(finalPath);
                            string FilePath = $"{finalPath}\\{StructConfig.OCR}-{(StructConfig.MasterSessionName=="Dev1"?"Right":"Left")}-{DateTime.Now.ToString("yyyy-MM-dd_hh_mm_ss")}.csv";
                            using (StreamWriter sw = new StreamWriter(FilePath, true))
                            {
                                sw.WriteLine("Current");
                                sw.WriteLine(string.Join(",", _LstreadCurData.ToArray()));
                                sw.WriteLine("Volt");
                                sw.WriteLine(string.Join(",", _LstreadVoData.ToArray()));
                                sw.WriteLine("Pd");
                                sw.WriteLine(string.Join(",", _LstreadPdData.ToArray()));
                                sw.WriteLine("Mpd");
                                sw.WriteLine(string.Join(",", _LstreadRearPdData.ToArray()));
                            }
                            string orgPath = "D:\\Semight\\Time-Pulse\\OrgData";
                            System.IO.Directory.CreateDirectory(orgPath);
                            FilePath = $"{orgPath}\\{StructConfig.OCR}-{(StructConfig.MasterSessionName == "Dev1" ? "Right" : "Left")}-{DateTime.Now.ToString("yyyy-MM-dd_hh_mm_ss")}.csv";
                            using (StreamWriter sw = new StreamWriter(FilePath, true))
                            {
                                sw.WriteLine("Current");
                                sw.WriteLine(string.Join(",", LstreadCurData.ToArray()));
                                sw.WriteLine("Volt");
                                sw.WriteLine(string.Join(",", LstreadVoData.ToArray()));
                                sw.WriteLine("Pd");
                                sw.WriteLine(string.Join(",", LstreadPdData.ToArray()));
                                sw.WriteLine("Mpd");
                                sw.WriteLine(string.Join(",", LstreadRearPdData.ToArray()));
                            }
                        }
                        catch
                        { }
                    }).Start();

                }
                else
                {
                    CurrentData.Clear();
                    VoltData.Clear();
                    PdData.Clear();
                    MpdData.Clear();
                    EACurData.Clear();
                    CurrentData = LstreadCurData;
                    VoltData = LstreadVoData;
                    PdData = LstreadPdData;
                    MpdData = LstreadRearPdData;
                    for (int k = 0; k < MpdData.Count; k++)
                        EACurData.Add(0);
                }
                PdData[0] = 0;
                MpdData[0] = 0;
            }
            catch (Exception e)
            {
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                DicSMU[Session2].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                DicSMU[Session3].Write(sbStrs.ToString());
            }

            //多次扫描延时
            int delayTime = (int)(StructConfig.StepOffset * 1000);
            Thread.Sleep(delayTime);
            
            #endregion

        }

        private double[] ConvertStringArrayToDoubleArray(string[] stringArray)
        {
            return stringArray
                .Select(s => double.TryParse(s, out double result) ? result : 0.0) // 转换失败时使用默认值 0.0
                .ToArray();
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

        public void StartPulseSweepSingle(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            throw new NotImplementedException();
        }

        public double LMTReverseVolt(string resourceName, double startV, double stepV, double rev_Bias_Max, double limitI, double rangeV, double vr_dc_lim, int delay,ref List<string>rawCurrent,ref List<string> rawVoltage)
        {
            double reverseVolt = 0;
            rawCurrent = new List<string>();
            rawVoltage = new List<string>();
            try
            {
                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        string node = smu.Channel;

                        StringBuilder sb = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    sb.Append("Reverse_Volt = script.newautorun(\"\t");
                                    //2-wire
                                    //sb.Append("smua.reset()\t");
                                    sb.Append($"local startV={startV}\t");
                                    sb.Append($"local revbiasmax={rev_Bias_Max}\t");
                                    sb.Append($"local stepV={stepV}\t");
                                    sb.Append($"local vrdcLim={vr_dc_lim}\t");
                                    sb.Append("local reversevolt=startV \t");
                                    sb.Append("smua.source.func=smua.OUTPUT_DCVOLTS\t");
                                    sb.Append($"smua.source.rangev={rangeV}\t");
                                    sb.Append($"smua.measure.rangev={rangeV}\t");
                                    sb.Append($"smua.source.limiti={limitI / 1000}\t");
                                    sb.Append($"smua.measure.rangei={limitI / 1000}\t");
                                    sb.Append("smua.measure.nplc=0.001\t");

                                    sb.Append("smua.nvbuffer1.clear()\t");//首次清空
                                    sb.Append("smua.nvbuffer2.clear()\t");
                                    sb.Append("smua.nvbuffer1.appendmode=1\t");//设置buffer可持续追加数据
                                    sb.Append("smua.nvbuffer2.appendmode=1\t");

                                    if (rev_Bias_Max<0)
                                    {
                                        sb.Append("while startV >= revbiasmax do\t");//跳出循环条件3：加电目标值大于rev_Bias_Max 退出循环

                                    }
                                    else
                                    {
                                        sb.Append("while startV <= revbiasmax do\t");//跳出循环条件3：加电目标值大于rev_Bias_Max 退出循环
                                    }


                                    sb.Append("smua.source.levelv=startV\t");
                                    sb.Append("smua.source.output=smua.OUTPUT_ON\t");
                                    double time = (double)delay / 1000;
                                    sb.Append($"delay({time})\t");
                                    sb.Append("local ir, vbias = smua.measure.iv(smua.nvbuffer1, smua.nvbuffer2)\t");

                                    sb.Append("reversevolt=math.abs(vbias) \t");
                                    //跳出循环条件1：如果( DUT加电V值-DUT测量V值 )的绝对值大于0.5V 退出循环
                                    sb.Append("local result=startV - vbias\t");
                                    sb.Append("local resultabs=math.abs(result)\t");
                                    sb.Append("if resultabs > 0.5 then\t");
                                    sb.Append("break\t");
                                    sb.Append("end\t");
                                    //跳出循环条件2：回读电压绝对值小于Vr_dc_lim 退出循环
                                    sb.Append("local readabs=math.abs(vbias)\t");
                                    sb.Append("if readabs < vrdcLim then\t");
                                    sb.Append("break\t");
                                    sb.Append("end\t");

                                    sb.Append("startV=startV+stepV\t");
                                    sb.Append("end\t");
                                    sb.Append("smua.source.output = smua.OUTPUT_OFF\t");

                                    sb.Append("printbuffer(1,smua.nvbuffer1.n, smua.nvbuffer1.readings,smua.nvbuffer2.readings)\")\t");

                                    //sb.Append("print(reversevolt)\")\t");
                                    string source = sb.ToString();
                                    string str_read = DicSMU[session].Query(source).TrimEnd('\n'); ;

                                    var array = str_read.Split(',');
                                    rawCurrent = array.Where((x, i) => i % 2 == 0).ToList();
                                    rawVoltage = array.Where((x, i) => i % 2 == 1).ToList();

                                    reverseVolt = Math.Abs(rawVoltage.Last() == "" ? 0 : Convert.ToDouble(rawVoltage.Last()));

                                    break;
                                }
                        }
                    }
                }
            }
            catch
            { }
            return reverseVolt;
        }

        public void LMTConnectivity(string resourceName, double currentLevel, double voltLimit, double voltRange, double currentRange, int waitTime, ref double realCurrent, ref double realVolt)
        {
            try
            {
                realCurrent = 0;
                realVolt = 0;

                var smu = SMUConfig.SMU.Find(e => e.DeviceName == resourceName);
                if (smu != null)
                {
                    if (DicSMU.ContainsKey(smu.IpString))
                    {
                        var session = smu.IpString;
                        string node = smu.Channel;

                        StringBuilder sb = new StringBuilder();
                        switch (resourceName)
                        {
                            case "Dev1":
                            case "Dev4":
                                {
                                    //sb.Append("smua.reset()\t");

                                    sb.Append("node[1].smua.source.func=node[1].smua.OUTPUT_DCAMPS\n");
                                    DicSMU[session].Write(sb.ToString());
                                    sb = new StringBuilder();
                                    sb.Append($"node[1].smua.source.rangei= {currentRange / 1000}\n");//rangei
                                    DicSMU[session].Write(sb.ToString());
                                    sb = new StringBuilder();
                                    sb.Append($"node[1].smua.source.limitv= {voltLimit}\n");
                                    DicSMU[session].Write(sb.ToString());
                                    sb = new StringBuilder();
                                    sb.Append($"node[1].smua.measure.rangev= {voltRange}\n");
                                    DicSMU[session].Write(sb.ToString());

                                    sb = new StringBuilder();
                                    sb.Append($"node[1].smua.measure.delay = 0 \n");
                                    sb.Append($"node[1].smua.measure.nplc = 1 \n");

                                    DicSMU[session].Write(sb.ToString());

                                    sb = new StringBuilder();
                                    sb.Append($"node[1].smua.source.leveli={currentLevel / 1000}\n");
                                    DicSMU[session].Write(sb.ToString());
                                    sb = new StringBuilder();
                                    sb.Append("node[1].smua.source.output=node[1].smua.OUTPUT_ON\n");
                                    DicSMU[session].Write(sb.ToString());
                                    sb = new StringBuilder();

                                    Thread.Sleep(waitTime);
                                    sb = new StringBuilder();
                                    sb.Append("node[1].smua.nvbuffer1.clear()\n");
                                    sb.Append("node[1].smua.nvbuffer2.clear()\n");
                                    sb.Append("node[1].smua.measure.iv(node[1].smua.nvbuffer1, node[1].smua.nvbuffer2)\n");
                                    sb.Append("node[1].smua.source.output = node[1].smua.OUTPUT_OFF\n");
                                    DicSMU[session].Write(sb.ToString());

                                    sb = new StringBuilder();
                                    sb.Append("printbuffer(1, node[1].smua.nvbuffer1.n, node[1].smua.nvbuffer1.readings)\n");
                                    string[] readi = DicSMU[session].Query(sb.ToString()).Split(',');
                                    sb = new StringBuilder();
                                    sb.Append("printbuffer(1, node[1].smua.nvbuffer2.n, node[1].smua.nvbuffer2.readings)\n");
                                    string[] readv = DicSMU[session].Query(sb.ToString()).Split(',');
                                    if (readi.Length > 0)
                                    {
                                        realCurrent = Convert.ToDouble(readi[0]) * 1000;
                                    }
                                    if (readv.Length > 0)
                                    {
                                        realVolt = Convert.ToDouble(readv[0]);
                                    }
                                    break;
                                }
                        }
                    }
                }
            }
            catch
            { }
        }

        public string DownLoadScript(double startV, double stepV, double rev_Bias_Max, double limitI, double rangeV, double vr_dc_lim, int delay)
        {

            StringBuilder sb = new StringBuilder();
            sb.Append("Reverse_Volt = script.new(\"\t");
            //2-wire
            sb.Append("smua.reset()\t");
            sb.Append($"local startV={startV}\t");
            sb.Append($"local revbiasmax={rev_Bias_Max}\t");
            sb.Append($"local stepV={stepV}\t");
            sb.Append($"local vrdcLim={vr_dc_lim}\t");
            sb.Append("local reversevolt=startV \t");
            sb.Append("smua.source.func=smua.OUTPUT_DCVOLTS\t");
            sb.Append($"smua.source.rangev={rangeV}\t");
            sb.Append($"smua.measure.rangev={rangeV}\t");
            sb.Append($"smua.source.limiti={limitI / 1000}\t");
            sb.Append($"smua.measure.rangei={limitI / 1000}\t");
            sb.Append("smua.measure.nplc=0.001\t");
            sb.Append("while startV >= revbiasmax do\t");//跳出循环条件3：加电目标值大于rev_Bias_Max 退出循环
            sb.Append("smua.source.levelv=startV\t");
            sb.Append("smua.source.output=smua.OUTPUT_ON\t");
            double time = (double)delay / 1000;
            sb.Append($"delay({time})\t");
            sb.Append("smua.nvbuffer1.clear()\t");
            sb.Append("smua.nvbuffer2.clear()\t");
            sb.Append("local ir, vbias = smua.measure.iv(smua.nvbuffer1, smua.nvbuffer2)\t");
            sb.Append("reversevolt=math.abs(vbias) \t");
            //跳出循环条件1：如果( DUT加电V值-DUT测量V值 )的绝对值大于0.5V 退出循环
            sb.Append("local result=startV - vbias\t");
            sb.Append("local resultabs=math.abs(result)\t");
            sb.Append("if resultabs > 0.5 then\t");
            sb.Append("break\t");
            sb.Append("end\t");
            //跳出循环条件2：回读电压绝对值小于Vr_dc_lim 退出循环
            sb.Append("local readabs=math.abs(vbias)\t");
            sb.Append("if readabs < vrdcLim then\t");
            sb.Append("break\t");
            sb.Append("end\t");

            sb.Append("startV=startV+stepV\t");
            sb.Append("end\t");
            sb.Append("smua.source.output = smua.OUTPUT_OFF\t");
            sb.Append("smua.sense=smua.SENSE_REMOTE \t");
            sb.Append("print(reversevolt)\",\"ReverseVolt\")\t");

            string source= sb.ToString();

            var smu1 = SMUConfig.SMU.Find(e => e.DeviceName == "Dev1");
            var smu2 = SMUConfig.SMU.Find(e => e.DeviceName == "Dev4");

            if (smu1 != null)
            {
                if (DicSMU.ContainsKey(smu1.IpString))
                {
                    var session = smu1.IpString;
                    string node = smu1.Channel;
                    DicSMU[session].Write(source);
                }
            }
            if (smu2 != null)
            {
                if (DicSMU.ContainsKey(smu2.IpString))
                {
                    var session = smu2.IpString;
                    string node = smu2.Channel;
                    DicSMU[session].Write(source);
                }
            }

            return source;
        }

        public object Get3022F()
        {
            return DicSMU3022F;
        }

        public void Set3022F(object value)
        {
            throw new NotImplementedException();
        }
    }
}
