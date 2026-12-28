using IStelightSMU;
using Ivi.Driver;
using NationalInstruments.VisaNS;
using StdSMUApi;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SMUController
{
    public class cSMU2600x2_Trig3022 : ISMU, IDisposable
    {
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

        public int SweepTimeOut_s = 40;

        Dictionary<string, MessageBasedSession> DicSMU = new Dictionary<string, MessageBasedSession>();
        Dictionary<string, StdSMUApi.SMUApi> DicSMU3022F = new Dictionary<string, StdSMUApi.SMUApi>();
        IStelightSMU.SMUConfigCollection SMU3022FConfig = new SMUConfigCollection();

        public void InitialSMU()
        {
            if (IsInitial == true) return;
            DicSMU.Clear();
            SMUConfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(SmuConfigPath + "\\SMUConfig_2.xml", SMUConfig.GetType());
            for (int i = 0; i < SMUConfig.SMU.Count; i++)
            {
                if (DicSMU.ContainsKey(SMUConfig.SMU[i].IpString) == false)
                {
                    try
                    {
                        var resourceName = SMUConfig.SMU[i].IpString;

                        var drive = new MessageBasedSession(resourceName);
                        drive.Timeout = 10000;
                        drive.DefaultBufferSize = 100000;
                        // Tsp init 
                        StringBuilder sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        drive.Write(sbStrs.ToString());
                        System.Threading.Thread.Sleep(2000);

                        drive.Write("reset(true)");
                        System.Threading.Thread.Sleep(2000);
                        DicSMU.Add(SMUConfig.SMU[i].IpString, drive);
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }

            DicSMU3022F.Clear();
            SMU3022FConfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(SmuConfigPath + "\\SMU3022FConfig.xml", typeof(SMUConfigCollection));
            for (int i = 0; i < SMU3022FConfig.SMU.Count; i++)
            {
                //if (DicSMU3022F.ContainsKey(SMU3022FConfig.SMU[i].IpString) == false)
                //{
                //    try
                //    {
                //        SMUApi tmp = new SMUApi(SMU3022FConfig.SMU[i].IpString);
                //        string IDN1 = tmp.Identification();
                //        tmp.ConfigOutputRelay(1, RelayPattern.OOPen);
                //        tmp.ConfigOutputRelay(2, RelayPattern.OOPen);
                //        DicSMU3022F.Add(SMU3022FConfig.SMU[i].IpString, tmp);
                //    }
                //    catch (Exception exp)
                //    {
                //        string msg = $"SMU connection failed, please check.Error msg:[{exp.Message}]";
                //        MessageBox.Show(msg);
                //        IsInitial = false;

                //    }
                //}
            }

            IsInitial = true;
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
            string resourceName = "", session = "", node = "";
            try
            {
                for (int i = 0; i < SMUConfig.SMU.Count; i++)
                {
                    resourceName = SMUConfig.SMU[i].DeviceName;
                    session = SMUConfig.SMU[i].IpString;
                    node = SMUConfig.SMU[i].Channel;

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
                                sbStrs.Append(string.Format("node[{0}].smua.source.highc = 0 \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());

                                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { node });
                                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { node });

                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].reset() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].clear() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].mode = 6 \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
                                sbStrs.Append(string.Format("node[{0}].tsplink.trigger[1].stimulus = {1} \n", new object[] { node, ArmTrigger }));

                                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { node }));

                                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
                                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { node, SMU1DioTrig1 }));
                                DicSMU[session].Write(sbStrs.ToString());

                                break;
                            }
                        case "Dev7":
                        case "Dev8":
                        case "Dev9":
                        case "Dev10":
                            {
                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].smua.sense = node[{0}].smua.SENSE_REMOTE \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 2 \n", new object[] { node }));//by yxg20251211默认high-z模式
                                sbStrs.Append(string.Format("node[{0}].smua.source.autorangev = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.source.autorangei = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.measure.autorangev = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].smua.measure.autorangei = node[{0}].smua.AUTORANGE_OFF \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.measure.autozero = 0 \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].smua.source.highc = 0 \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());

                                // string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { node });
                                sbStrs = new StringBuilder();

                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].reset() \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].clear() \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].mode = 6 \n", new object[] { node }));
                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].pulsewidth = {1} \n", new object[] { node, 10e-6 }));
                                //sbStrs.Append(string.Format("node[{0}].tsplink.trigger[2].stimulus = {1} \n", new object[] { node, ArmTrigger }));

                                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].reset() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].clear() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].digio.trigger[1].mode = 6 \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());
                                break;
                            }

                        case "Dev2":
                        case "Dev5":
                            {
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
                                sbStrs.Append(string.Format("node[{0}].trigger.digout[1].pulsewidth = 10e-6 \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.digout[1].stimulus = {1}\n", new object[] { node, DMM1Trigger2 }));

                                DicSMU[session].Write(sbStrs.ToString());

                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].digio.line[2].mode = node[{0}].digio.MODE_TRIGGER_IN \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());
                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].trigger.digin[2].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());

                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].tsplink.line[1].reset() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].tsplink.line[1].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[1].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { node }));

                                sbStrs.Append(string.Format("node[{0}].tsplink.line[2].reset() \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].tsplink.line[2].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { node }));
                                sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[2].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { node }));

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

                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].digio.line[2].mode = node[{0}].digio.MODE_TRIGGER_IN \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());
                                sbStrs = new StringBuilder();
                                sbStrs.Append(string.Format("node[{0}].trigger.digin[2].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { node }));
                                DicSMU[session].Write(sbStrs.ToString());

                                break;
                            }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show($"resourceName:{resourceName},session:{session},node:{node}" + e.Message);
                IsInitial = false;
            }

        }

        private void DMM1ConfigDigit(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture, double measDelay, double periodTime)
        {
            double DMM1DelayBase = 8e-6;
            double DMM1ReadOffset = 0e-6;
            double SMUSourOffset = 0;
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine1 = string.Format("node[{0}].trigger.EVENT_TSPLINK1", new object[] { subNode1 });
            string DMM1Trigger1 = string.Format("node[{0}].trigger.EVENT_TIMER1", new object[] { subNode1 });
            string DMM1Trigger3 = string.Format("node[{0}].trigger.EVENT_TIMER3", new object[] { subNode1 });
            string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_DIGIO2", new object[] { subNode1 });

            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;

            StringBuilder sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            string DMM = rangeDMM.ToString();
            if (rangeDMM <= 0.0001) DMM = "0.0001";
            else if (rangeDMM <= 0.001) DMM = "0.001";
            else if (rangeDMM <= 0.01) DMM = "0.01";
            else DMM = "0.1";
            sbStrs = new StringBuilder();

            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, DMM }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();

            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();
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
            /* trigger.model.setblock(7, trigger.BLOCK_DELAY_CONSTANT, 30e-3) */
            double DEL = measDelay;
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_DELAY_CONSTANT,{1}) \n", new object[] { subNode1, DEL }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_COUNTER,{1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(6, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));

            DicSMU[Session.IpString].Write(sbStrs.ToString());
        }
        private void DMM1ConfigDigit_EX(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture, double measDelay, double periodTime, int bufferIndex)
        {
            double DMM1DelayBase = 8e-6;
            double DMM1ReadOffset = 1e-6;
            double SMUSourOffset = 0;
            int subNode1 = Convert.ToInt32(Session.Channel);
            string DMM1TspTriggerLine1 = string.Format("node[{0}].trigger.EVENT_TSPLINK1", new object[] { subNode1 });
            string DMM1Trigger1 = string.Format("node[{0}].trigger.EVENT_TIMER1", new object[] { subNode1 });
            string DMM1Trigger3 = string.Format("node[{0}].trigger.EVENT_TIMER3", new object[] { subNode1 });

            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;
            if (bufferIndex < 1)
            {
                bufferIndex = 1;
            }
            string bufferI = $"defbuffer{bufferIndex}";
            StringBuilder sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}]." + bufferI + ".clear() \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}]." + bufferI + ".fillmode = node[{0}].buffer.FILL_ONCE \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}]." + bufferI + ".clear() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));
            string DMM = rangeDMM.ToString();
            if (rangeDMM <= 0.0001) DMM = "0.0001";
            else if (rangeDMM <= 0.001) DMM = "0.001";
            else if (rangeDMM <= 0.01) DMM = "0.01";
            else DMM = "0.1";

            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, DMM }));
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
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, " + bufferI + ") \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1Trigger3 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, " + bufferI + ",1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER,{1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
        }

        private void DMM2ConfigDigit(SingleSMUNConfig Session, int Points, double rangeDMM, double measAperture)
        {
            int subNode1 = Convert.ToInt32(Session.Channel);
            //string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_TSPLINK3", new object[] { subNode1 });
            string DMM1TspTriggerLine3 = string.Format("node[{0}].trigger.EVENT_DIGIO2", new object[] { subNode1 });

            double sampleRate = Math.Round(1 / measAperture);
            if (sampleRate > 1e6) sampleRate = 1e6;
            if (sampleRate < 1e3) sampleRate = 1e3;
            StringBuilder sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].defbuffer1.clear() \n", new object[] { subNode1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].dmm.digitize.func =  node[{0}].dmm.FUNC_DIGITIZE_CURRENT \n", new object[] { subNode1 }));

            string DMM = rangeDMM.ToString();
            if (rangeDMM <= 0.0001) DMM = "0.0001";
            else if (rangeDMM <= 0.001) DMM = "0.001";
            else if (rangeDMM <= 0.01) DMM = "0.01";
            else DMM = "0.1";

            sbStrs.Append(string.Format("node[{0}].dmm.digitize.range = {1} \n", new object[] { subNode1, DMM }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.samplerate = {1} \n", new object[] { subNode1, sampleRate }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.aperture = node[{0}].dmm.APERTURE_AUTO \n", new object[] { subNode1, measAperture }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].dmm.digitize.count = {1} \n", new object[] { subNode1, 1 }));
            DicSMU[Session.IpString].Write(sbStrs.ToString());
            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            //sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,{1}) \n", new object[] { subNode1, 1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_BRANCH_COUNTER, {1},2) \n", new object[] { subNode1, Points }));
            //sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));

            sbStrs = new StringBuilder();
            sbStrs.Append(string.Format("node[{0}].trigger.model.load({1}) \n", new object[] { subNode1, "\"EMPTY\"" }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(1, node[{0}].trigger.BLOCK_BUFFER_CLEAR, defbuffer1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(2, node[{0}].trigger.BLOCK_WAIT, {1}, node[{0}].trigger.CLEAR_ENTER) \n", new object[] { subNode1, DMM1TspTriggerLine3 }));
            double DEL = 2e-6;
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(3, node[{0}].trigger.BLOCK_DELAY_CONSTANT,{1}) \n", new object[] { subNode1, DEL }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(4, node[{0}].trigger.BLOCK_MEASURE_DIGITIZE, defbuffer1,1) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(5, node[{0}].trigger.BLOCK_BRANCH_COUNTER,{1},2) \n", new object[] { subNode1, Points }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.setblock(6, node[{0}].trigger.BLOCK_BRANCH_ALWAYS, 0) \n", new object[] { subNode1 }));
            sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));

            DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].reset() \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].tsplink.line[3].mode = node[{0}].tsplink.MODE_TRIGGER_OPEN_DRAIN \n", new object[] { subNode1 }));
            //sbStrs.Append(string.Format("node[{0}].trigger.tsplinkin[3].edge = node[{0}].trigger.EDGE_RISING \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());

            //sbStrs = new StringBuilder();
            //sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
            //DicSMU[Session.IpString].Write(sbStrs.ToString());

        }

        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
    ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            try
            {
                DFBVoltCamp_V = StructConfig.DFBLimitV;
                EACurCamp_mA = StructConfig.EALimitI * 1000;
                SOAVoltCamp_V = StructConfig.SOALimitV;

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

                double OffsetCur = 0;// 800e-6;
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

        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
         ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            try
            {
                DFBVoltCamp_V = StructConfig.DFBLimitV;
                EACurCamp_mA = StructConfig.EALimitI * 1000;
                SOAVoltCamp_V = StructConfig.SOALimitV;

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

                double offsetI = 0;//800e-6;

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
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            try
            {
                Stopwatch _sw = new Stopwatch();
                _sw.Restart();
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

                double sourceRangeV = VoltOutRange(StructConfig.MasterSensRange);
                double measRangeV = VoltOutRange(StructConfig.MasterSensRange);
                double sourceRangeI = CurOutRange(LDCur);
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double EAsourceRangeV = VoltOutRange(StructConfig.MasterSensRange);

                double sourceLimitV = DFBVoltCamp_V;

                double EAmeasRangeI = CurOutRange(StructConfig.MasterCurrentRange);
                double sourceLimitIEA = EACurCamp_mA / 1000;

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
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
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
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region SMU EA

                var thirdSession3022 = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                int thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                string SMU1DioTrig2 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { thirdChannel });
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { thirdChannel, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { thirdChannel, EAmeasRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { thirdChannel, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { thirdChannel, EAmeasRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { thirdChannel, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { thirdChannel, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { thirdChannel, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { thirdChannel, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { thirdChannel, startVolt, endVolt, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { thirdChannel, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { thirdChannel }));
                DicSMU[Session1].Write(sbStrs.ToString());
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】下发指令耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                System.Threading.Thread.Sleep(500);
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 4)));
                while (true)
                {
                    try
                    {
                        System.Threading.Thread.Sleep(5);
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

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));

                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        return;
                    }

                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】扫描耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 2 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                DicSMU[Session1].Write(sbStrs.ToString());

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;

                    //sbStrs = new StringBuilder();
                    //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    //string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { thirdChannel }));
                    string[] readEACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            VoltData.Add(sequence[i]);
                            CurrentData.Add(Math.Round(Convert.ToDouble(readEACurData[i].TrimEnd()) * 1000, 6));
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

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】数据处理耗时:{_sw.ElapsedMilliseconds}ms");
            }
            catch (Exception e)
            {

            }
        }

        public void EASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            try
            {
                Stopwatch _sw = new Stopwatch();
                _sw.Restart();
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

                double sourceRangeV = VoltOutRange(StructConfig.MasterSensRange);
                double measRangeV = VoltOutRange(StructConfig.MasterSensRange);
                double sourceRangeI = CurOutRange(LDCur);
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double EAsourceRangeV = VoltOutRange(StructConfig.MasterSensRange);

                double sourceLimitV = DFBVoltCamp_V;
                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EAmeasRangeI = CurOutRange(StructConfig.MasterCurrentRange);
                double EAmeasRangeV = VoltOutRange(StructConfig.MasterSensRange);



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

                #region SMU EA

                var thirdSession3022 = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                int thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                string SMU1DioTrig2 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { thirdChannel });
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { thirdChannel, EAmeasRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { thirdChannel, EAmeasRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { thirdChannel, EAmeasRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { thirdChannel, EAmeasRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { thirdChannel, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { thirdChannel, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { thirdChannel, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { thirdChannel, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { thirdChannel, startVolt, endVolt, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { thirdChannel, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】下发指令耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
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

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));

                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】扫描耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                //等待结束
                sbStrs = new StringBuilder();

                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));

                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 2 \n", new object[] { masterNode }));

                DicSMU[Session1].Write(sbStrs.ToString());

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;
                    //sbStrs = new StringBuilder();
                    //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    //string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { thirdChannel }));
                    string[] readEACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    //sbStrs = new StringBuilder();
                    //sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { thirdChannel }));
                    //string[] readEACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            VoltData.Add(sequence[i]);
                            CurrentData.Add(Math.Round(Convert.ToDouble(readEACurData[i].TrimEnd()) * 1000, 6));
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

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】数据处理耗时:{_sw.ElapsedMilliseconds}ms");
            }
            catch (Exception e)
            {
            }
        }

        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
         ref List<double> MpdData, ref List<double> EACurData, ref List<double> EAVolData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            try
            {
                Stopwatch _sw = new Stopwatch();
                _sw.Start();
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
                double EAVoltRange = VoltOutRange(EAVolt);
                double EACurRange = CurOutRange(EACurCamp_mA);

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

                double OffsetCur = 0;// 800e-6;
                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1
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

                #region SMU EA
                int thirdChannel = 0;
                if (EAEnable)
                {
                    var thirdSession3022 = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    string SMU1DioTrig2 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { thirdChannel });
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { thirdChannel, sourceRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { thirdChannel, sourceRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { thirdChannel, measRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { thirdChannel, measRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { thirdChannel, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { thirdChannel, measNplc2602 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { thirdChannel, 1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { thirdChannel, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { thirdChannel, EAVolt, EAVolt, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { thirdChannel, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                if (EAEnable)
                {
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { thirdChannel }));
                }
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】下发指令耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));

                while (true)
                {
                    try
                    {
                        System.Threading.Thread.Sleep(5);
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

                        if (EAEnable)
                        {
                            sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                        }

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        return;
                    }

                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】扫描耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 2 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                if (EAEnable)
                {
                    System.Threading.Thread.Sleep(20);
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                    DicSMU[Session1].Write(sbStrs.ToString());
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

                    string[] readEACurData = null;
                    string[] readEAVolData = null;

                    if (EAEnable)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { thirdChannel }));
                        readEACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { thirdChannel }));
                        readEAVolData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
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
                                EACurData.Add(Math.Round(Convert.ToDouble(readEACurData[i].TrimEnd()) * 1000, 6));
                                EAVolData.Add(Math.Round(Convert.ToDouble(readEAVolData[i].TrimEnd()) * 1000, 6));
                            }
                            else
                            {
                                EACurData.Add(0);
                                EAVolData.Add(0);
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
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));

                    if (EAEnable)
                    {
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    }

                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】数据处理耗时:{_sw.ElapsedMilliseconds}ms");
            }
            catch (Exception e)
            {
            }

        }

        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
    ref List<double> MpdData, ref List<double> EACurData, ref List<double> EAVolData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true, bool Pulse3026pEnable = false)
        {

        }

        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,ref List<double> MpdData, ref List<double> EACurData,
            ref List<double> CurrentData_5Times, ref List<double> VoltData_5Times, ref List<double> PdData_5Times, ref List<double> MpdData_5Times,
            double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0)
        {
            //如果CW最大电流大于3A则使用双源表模式
            double maxCurr = Math.Max(StructConfig.StartCureent, StructConfig.StopCurrent) / 1000;
            int testCount = StructConfig.TestCount;
            int delayTime = (int)(StructConfig.StepOffset * 1000);
            List<double> MultiCurrentData = new List<double>();
            List<double> MultiVoltData = new List<double>();
            List<double> MultiPdData = new List<double>();
            List<double> MultiMpdData = new List<double>();
            for (int i = 0; i < testCount; i++)
            {
                List<double> SingleCurrentData = new List<double>();
                List<double> SingleVoltData = new List<double>();
                List<double> SinglePdData = new List<double>();
                List<double> SingleMpdData = new List<double>();
                EACurData = new List<double>();
                if (maxCurr > 3)
                {
                    LIVSweepWithEA_SMU2x(StructConfig, ref SingleCurrentData, ref SingleVoltData, ref SinglePdData, ref SingleMpdData, ref EACurData, EAVolt, PdVolt, MpdVolt);
                }
                else
                {
                    LIVSweepWithEA_SMU1x(StructConfig, ref SingleCurrentData, ref SingleVoltData, ref SinglePdData, ref SingleMpdData, ref EACurData, EAVolt, PdVolt, MpdVolt);
                }
                if (testCount != 1)
                {
                    Thread.Sleep(delayTime);
                }
                MultiCurrentData.AddRange(SingleCurrentData);
                MultiVoltData.AddRange(SingleVoltData);
                MultiPdData.AddRange(SinglePdData);
                MultiMpdData.AddRange(SingleMpdData);
            }
            CurrentData_5Times = MultiCurrentData;
            VoltData_5Times = MultiVoltData;
            PdData_5Times = MultiPdData;
            MpdData_5Times = MultiMpdData;  

            //计算平均值
            CurrentData = AverageByPosition(MultiCurrentData, MultiCurrentData.Count / testCount);
            VoltData = AverageByPosition(MultiVoltData, MultiVoltData.Count / testCount);
            PdData = AverageByPosition(MultiPdData, MultiPdData.Count / testCount);
            MpdData = AverageByPosition(MultiMpdData, MultiMpdData.Count / testCount);
        }

        private void LIVSweepWithEA_SMU2x(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            int thirdChannel = 0;
            try
            {
                thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                Thread.Sleep(200);

                var LD1Session = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var LD2Session = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                var PDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var MPDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);

                if (LD1Session == null || LD2Session == null || PDSession == null || MPDSession == null)
                    return;
                var LD1IP = LD1Session.IpString;
                var LD2IP = LD2Session.IpString;

                int LD1Node = Convert.ToInt32(LD1Session.Channel);
                int LD2Node = Convert.ToInt32(LD2Session.Channel);
                int PDNode = Convert.ToInt32(PDSession.Channel);
                int MPDNode = Convert.ToInt32(MPDSession.Channel);

                var MPDBiasSession = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                int MPDBiasChannel = 0;
                MPDBiasChannel = Convert.ToInt16(MPDBiasSession.Channel);
                DicSMU3022F[MPDBiasSession.IpString].ConfigSourceOutputFunction(MPDBiasChannel, 1);

                #region Parameter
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
                                sequence.Add(Convert.ToDouble(readData[i]) / 2);//两台2601b分流
                            }
                        }
                        catch
                        { }
                        Points = sequence.Count;
                    }
                }

                double startCur = StructConfig.StartCureent / 1000 / 2;//两台2601b分流
                double endCur = StructConfig.StopCurrent / 1000 / 2;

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

                double EAVoltRange = VoltOutRange(EAVolt);
                double EACurRange = CurOutRange(EACurCamp_mA);

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                if (measDelay < 50e-6)
                {
                    measDelay = 50e-6;
                }
                double periodTime = measDelay + measAperture + 50e-6;

                bool isBackward = StructConfig.IsBackward;
                double ldK = isBackward ? -1 : 1;//只涉及到LD的电流电压

                #endregion

                //double OffsetCur = 800e-6;
                double biasLevel = StructConfig.LDBiasCurrent / 1000;
                StringBuilder sbStrs = new StringBuilder();
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { LD1Node });

                #region smu2源表关断设置为normal模式
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 0 \n", new object[] { LD2Node }));
                DicSMU[LD2IP].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(200);
                #endregion

                #region 双smu模式——加电前初始化配置
                //double offsetI =  800e-6;
                double offsetLmitI = 1e-3;
                sbStrs = new StringBuilder();
                double smuRange = 10;
                double ld1LimitV = 6;
                double ld2LimitV = ld1LimitV * 0.9;
                double ld1TriggerLimitV = 20;
                double ld2TriggerLimitV = ld1TriggerLimitV * 0.9;
                //smu-1-configuration
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));//先禁用，配置完后再使能
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { LD1Node, smuRange }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, biasLevel * ldK }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { LD1Node, ld1LimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD1Node, ld1TriggerLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = node[{0}].smua.OUTPUT_NORMAL \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offfunc = node[{0}].smua.OUTPUT_DCVOLTS \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offlimitv = 20 \n", new object[] { LD1Node }));
                //DicSMU[LD1IP].Write(sbStrs.ToString());

                ////smu-2-configuration
                //sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD2Node }));//先禁用，配置完后再使能
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { LD2Node, smuRange }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD2Node, biasLevel*ldK }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { LD2Node, ld2LimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD2Node, ld2TriggerLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = node[{0}].smua.OUTPUT_NORMAL \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offfunc = node[{0}].smua.OUTPUT_DCVOLTS \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offlimiti= {1} \n", new object[] { LD2Node, offsetLmitI }));//限制输出关闭时两个表之间出现环流
                DicSMU[LD1IP].Write(sbStrs.ToString());

                #endregion

                #region 双smu模式——设定扫描参数
                //ld1扫描
                string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { LD1Node });
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { LD1Node, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { LD1Node, SMUSourceTrigger }));
                DicSMU[LD1IP].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { LD1Node, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { LD1Node, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { LD1Node, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, biasLevel*ldK }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { LD1Node, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { LD1Node, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { LD1Node, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { LD1Node, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { LD1Node, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { LD1Node, 1 }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                if (StructConfig.IsList)
                {
                    ListAdd(LD1IP, LD1Node, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD1Node, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD1Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD1Node, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD1Node, SMU1DioTrig1 }));
                    DicSMU[LD1IP].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD1Node, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD1Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD1Node, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { LD1Node, startCur /*+ OffsetCur*/, endCur /*+ OffsetCur*/, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD1Node, SMU1DioTrig1 }));
                    DicSMU[LD1IP].Write(sbStrs.ToString());
                }
                //ld2扫描
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { LD2Node, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { LD2Node, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { LD2Node, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD2Node, biasLevel*ldK }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { LD2Node, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { LD2Node, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { LD2Node, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { LD2Node, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { LD2Node, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { LD2Node, 1 }));
                DicSMU[LD2IP].Write(sbStrs.ToString());
                if (StructConfig.IsList)
                {
                    ListAdd(LD2IP, LD2Node, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD2Node, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD2Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD2Node, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD2Node, SMU1DioTrig1 }));
                    DicSMU[LD2IP].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD2Node, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD2Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD2Node, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { LD2Node, startCur * ldK /*+ OffsetCur*/, endCur * ldK /*+ OffsetCur*/, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD2Node, SMU1DioTrig1 }));
                    DicSMU[LD2IP].Write(sbStrs.ToString());
                }

                #endregion

                DMM1ConfigDigit(PDSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(MPDSession, Points, rangeDMM2, measAperture);

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { LD1Node }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                //System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));

                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[LD1IP].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { PDNode }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD2Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { LD2Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD2Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD2Node, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[LD1IP].Write(sbStrs.ToString());

                        return;
                    }
                    System.Threading.Thread.Sleep(2);
                }
                #region smu2源表关断设置为High-z模式
                sbStrs = new StringBuilder();
                string channel = "smua";
                sbStrs.Append(string.Format("node[{0}].{1}.abort() \n", new object[] { LD2Node, channel }));
                sbStrs.Append(string.Format("node[{0}].{1}.abort() \n", new object[] { LD1Node, channel }));
                DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].{1}.trigger.source.pulsewidth= 0 \n", new object[] { LD2Node, channel }));
                sbStrs.Append(string.Format("node[{0}].{1}.trigger.source.pulsewidth= 0 \n", new object[] { LD1Node, channel }));
                DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].{1}.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD2Node, channel }));
                sbStrs.Append(string.Format("node[{0}].{1}.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node, channel }));
                DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].{1}.source.leveli= 0 \n", new object[] { LD2Node, channel }));
                //sbStrs.Append(string.Format("node[{0}].{1}.source.leveli= 0 \n", new object[] { LD1Node, channel }));
                //DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].{1}.source.levelv= 0 \n", new object[] { LD1Node, channel }));
                //sbStrs.Append(string.Format("node[{0}].{1}.source.levelv= 0 \n", new object[] { LD2Node, channel }));
                //DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();

                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 1 \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 1 \n", new object[] { LD1Node }));
                DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();

                sbStrs.Append($"node[{LD2Node}].smua.source.output = {0} \n");
                DicSMU[LD2IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append($"node[{LD1Node}].smua.source.output = {0} \n");

                //sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                DicSMU[LD2IP].Write(sbStrs.ToString());
                #endregion
                //Thread.Sleep(500);
                //等待结束
                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, 0 }));
                //DicSMU[LD1IP].Write(sbStrs.ToString());
                //System.Threading.Thread.Sleep(20);
                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD2Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD2Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD2Node, 0 }));
                //DicSMU[LD1IP].Write(sbStrs.ToString());
                //Thread.Sleep(2000);
                try
                {
                    //sma_1数据获取
                    int count = Convert.ToInt32(DicSMU[LD1IP].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { LD1Node })));
                    if (count <= 0) return;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { LD1Node }));
                    string[] readLd1VoltData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { LD1Node }));
                    string[] readLd1CurrentData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');

                    //sma_2数据获取
                    int count2 = Convert.ToInt32(DicSMU[LD1IP].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { LD2Node })));

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { LD2Node }));
                    string[] readLd2VoltData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { LD2Node }));
                    string[] readLd2CurrentData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');

                    //pd_数据获取
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { PDNode }));
                    string[] readPdData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');

                    //mpd_数据获取
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { MPDNode }));
                    string[] readRearPdData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');


                    for (int i = 0; i < readLd1VoltData.Length; i++)
                    {
                        try
                        {
                            try
                            {
                                double ld1current = Math.Round(Convert.ToDouble(readLd1CurrentData[i].TrimEnd()) * 1000*ldK, 6);
                                double ld2current = Math.Round(Convert.ToDouble(readLd2CurrentData[i].TrimEnd()) * 1000*ldK, 6);

                                CurrentData.Add(ld1current + ld2current);
                            }
                            catch (Exception)
                            {
                                double ld1current = Math.Round(Convert.ToDouble(readLd1CurrentData[i].TrimEnd()) * 1000*ldK, 6);

                                CurrentData.Add(ld1current * 2);
                            }

                            VoltData.Add(Math.Round(Convert.ToDouble(readLd1VoltData[i].TrimEnd()) * 1000* ldK, 6));

                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            EACurData.Add(0);
                        }
                        catch (Exception e)
                        {
                        }
                    }

                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD2Node, 0 }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[LD1IP].Write(sbStrs.ToString());
                }


                //DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

            }
            catch (Exception e)
            {
            }
            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

        }

        private void LIVSweepWithEA_SMU1x(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            int thirdChannel = 0;
            try
            {
                thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                Thread.Sleep(200);

                Stopwatch _sw = new Stopwatch();
                _sw.Start();
                var LD1Session = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                //var LD2Session = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                var PDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var MPDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (LD1Session == null || MPDSession == null)
                    return;
                var LD1IP = LD1Session.IpString;
                //var LD2IP = LD2Session.IpString;

                int LD1Node = Convert.ToInt32(LD1Session.Channel);
                //int LD2Node = Convert.ToInt32(LD2Session.Channel);
                int PDNode = Convert.ToInt32(PDSession.Channel);
                int MPDNode = Convert.ToInt32(MPDSession.Channel);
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
                double EAVoltRange = VoltOutRange(EAVolt);
                double EACurRange = CurOutRange(EACurCamp_mA);

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;

                if (measDelay < 50e-6)
                {
                    measDelay = 50e-6;
                }

                double periodTime = measDelay + measAperture + 50e-6;

                //double OffsetCur = 0;// 800e-6;
                double biasLevel = StructConfig.LDBiasCurrent / 1000;

                StringBuilder sbStrs = new StringBuilder();
                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { LD1Node });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { LD1Node });

                bool isBackward = StructConfig.IsBackward;
                double ldK = isBackward ? -1 : 1;//只涉及到LD的电流电压

                #region ld1

                string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { LD1Node });
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { LD1Node, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { LD1Node, SMUSourceTrigger }));
                DicSMU[LD1IP].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { LD1Node, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { LD1Node, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { LD1Node, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, biasLevel*ldK }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { LD1Node, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { LD1Node, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { LD1Node, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { LD1Node, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { LD1Node, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { LD1Node, 1 }));
                DicSMU[LD1IP].Write(sbStrs.ToString());

                if (StructConfig.IsList)
                {
                    ListAdd(LD1IP, LD1Node, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD1Node, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD1Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD1Node, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD1Node, SMU1DioTrig1 }));
                    DicSMU[LD1IP].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD1Node, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD1Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD1Node, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { LD1Node, startCur * ldK /*+ OffsetCur*/, endCur * ldK /*+ OffsetCur*/, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD1Node, SMU1DioTrig1 }));
                    DicSMU[LD1IP].Write(sbStrs.ToString());
                }
                #endregion

                DMM1ConfigDigit(PDSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(MPDSession, Points, rangeDMM2, measAperture);

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { LD1Node }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】下发指令耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));

                while (true)
                {
                    try
                    {
                        System.Threading.Thread.Sleep(5);
                        string IsComplete = DicSMU[LD1IP].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { PDNode }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[LD1IP].Write(sbStrs.ToString());
                        return;
                    }

                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】扫描耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                DicSMU[LD1IP].Write(sbStrs.ToString());

                try
                {
                    //数据获取
                    int count = Convert.ToInt32(DicSMU[LD1IP].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { LD1Node })));
                    if (count <= 0) return;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { LD1Node }));
                    string[] readVoltData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { LD1Node }));
                    string[] readCurrentData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { PDNode }));
                    string[] readPdData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { MPDNode }));
                    string[] readRearPdData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');




                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            double ldcurrent = Math.Round(Convert.ToDouble(readCurrentData[i].TrimEnd()) * 1000*ldK, 6);
                            CurrentData.Add(ldcurrent);
                            //CurrentData.Add(sequence[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000 * ldK, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            EACurData.Add(0);

                        }
                        catch (Exception e)
                        {
                        }
                    }
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, 0 }));

                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[LD1IP].Write(sbStrs.ToString());
                }
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】数据处理耗时:{_sw.ElapsedMilliseconds}ms");
            }
            catch (Exception e)
            {
            }
            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

        }
        private List<double> AverageByPosition(
    List<double> source,
    int groupLength)
        {
            if (source == null || source.Count == 0)
                return new List<double>();

            double[] sums = new double[groupLength];
            int[] counts = new int[groupLength];

            for (int i = 0; i < source.Count; i++)
            {
                int index = i % groupLength;

                sums[index] += source[i];
                counts[index]++;
            }

            List<double> result = new List<double>(groupLength);

            for (int i = 0; i < groupLength; i++)
            {
                result.Add(
                    counts[i] > 0
                        ? sums[i] / counts[i]
                        : 0);
            }

            return result;
        }
        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
         ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = false, bool SOAEnable = false, double SOACur_mA = 0)
        {
            //如果脉冲最大电流大于10A则使用双源表模式
            double maxCurr = Math.Max(StructConfig.StartCureent, StructConfig.StopCurrent) / 1000;
            int testCount = StructConfig.TestCount;
            int delayTime = (int)(StructConfig.StepOffset * 1000);
            List<double> MultiCurrentData = new List<double>();
            List<double> MultiVoltData = new List<double>();
            List<double> MultiPdData = new List<double>();
            List<double> MultiMpdData = new List<double>();

            for (int i = 0; i < testCount; i++)
            {
                List<double> SingleCurrentData = new List<double>();
                List<double> SingleVoltData = new List<double>();
                List<double> SinglePdData = new List<double>();
                List<double> SingleMpdData = new List<double>();
                EACurData = new List<double>();
                if (maxCurr > 10)
                {
                    LIVSweepPulse_SMU2x(StructConfig, ref SingleCurrentData, ref SingleVoltData, ref SinglePdData, ref SingleMpdData, ref EACurData, EAVolt, PdVolt, MpdVolt);
                }
                else
                {
                    LIVSweepPulse_SMU1x(StructConfig, ref SingleCurrentData, ref SingleVoltData, ref SinglePdData, ref SingleMpdData, ref EACurData, EAVolt, PdVolt, MpdVolt);
                }
                if (testCount!=1)
                {
                    Thread.Sleep(delayTime);
                }
                MultiCurrentData.AddRange(SingleCurrentData);
                MultiVoltData.AddRange(SingleVoltData);
                MultiPdData.AddRange(SinglePdData);
                MultiMpdData.AddRange(SingleMpdData);
            }
            //计算平均值
            CurrentData= AverageByPosition(MultiCurrentData, MultiCurrentData.Count / testCount);
            VoltData = AverageByPosition(MultiVoltData, MultiVoltData.Count / testCount);
            PdData = AverageByPosition(MultiPdData, MultiPdData.Count / testCount);
            MpdData = AverageByPosition(MultiMpdData, MultiMpdData.Count / testCount);

        }

        private void LIVSweepPulse_SMU2x(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
         ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            Stopwatch _sw = new Stopwatch();
            _sw.Start();
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            int thirdChannel = 0;
            try
            {

                thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                Thread.Sleep(200);

                var LD1Session = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var LD2Session = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                var PDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var MPDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);

                if (LD1Session == null || MPDSession == null || LD2Session == null || PDSession == null)
                    return;
                var LD1IP = LD1Session.IpString;
                var LD2IP = LD2Session.IpString;

                int LD1Node = Convert.ToInt32(LD1Session.Channel);
                int LD2Node = Convert.ToInt16(LD2Session.Channel);
                int PDNode = Convert.ToInt32(PDSession.Channel);
                int MPDNode = Convert.ToInt32(MPDSession.Channel);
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
                double startCur = StructConfig.StartCureent / 1000 / 2;
                double endCur = StructConfig.StopCurrent / 1000 / 2;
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

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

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


                bool isBackward = StructConfig.IsBackward;
                double ldK = isBackward ? -1 : 1;//只涉及到LD的电流电压


                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { LD1Node });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { LD1Node });

                #region 2台smu并联输出

                #region smu2源表关断设置为normal模式
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 0 \n", new object[] { LD2Node }));
                DicSMU[LD2IP].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(200);
                #endregion

                //double offsetI = 0;//800e-6;
                double biasLevel = StructConfig.LDBiasCurrent / 1000;

                double offsetLmitI = 1e-3;
                sbStrs = new StringBuilder();
                double smuRange = 10;
                double ld1LimitV = 40;
                double ld2LimitV = ld1LimitV * 0.9;
                double ld1TriggerLimitV = 40;
                double ld2TriggerLimitV = ld1TriggerLimitV * 0.9;

                #region 加电前初始化配置

                //smu-1-configuration

                string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { LD1Node });
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { LD1Node, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { LD1Node, SMUSourceTrigger }));
                DicSMU[LD1IP].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));//先禁用，配置完后再使能
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { LD1Node }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { LD1Node, smuRange }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, biasLevel * ldK }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { LD1Node, ld1LimitV }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD1Node, ld1TriggerLimitV }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = node[{0}].smua.OUTPUT_NORMAL \n", new object[] { LD1Node }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.offfunc = node[{0}].smua.OUTPUT_DCVOLTS \n", new object[] { LD1Node }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.offlimitv = 20 \n", new object[] { LD1Node }));
                DicSMU[LD1IP].Write(sbStrs.ToString());

                //smu-2-configuration
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD2Node }));//先禁用，配置完后再使能
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { LD2Node, smuRange }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD2Node, biasLevel * ldK }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { LD2Node, ld2LimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD2Node, ld2TriggerLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = node[{0}].smua.OUTPUT_NORMAL \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offfunc = node[{0}].smua.OUTPUT_DCVOLTS \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offlimiti= {1} \n", new object[] { LD2Node, offsetLmitI }));
                DicSMU[LD1IP].Write(sbStrs.ToString());

                #endregion

                #region 设定扫描参数

                //ld1扫描
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { LD1Node, 10 }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { LD1Node, 20 }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { LD1Node, 40 }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { LD1Node, 20 }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { LD1Node, measDelay }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { LD1Node, measAperture }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                if (StructConfig.IsList)
                {
                    ListAdd(LD1IP, LD1Node, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD1Node, pulseWidth }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD1Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD1Node, SMU1DioTrig1 }));
                    DicSMU[LD1IP].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD1Node, pulseWidth }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD1Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { LD1Node, startCur * ldK, endCur * ldK, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD1Node, SMU1DioTrig1 }));
                    DicSMU[LD1IP].Write(sbStrs.ToString());
                }

                //ld2扫描
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { LD2Node, 10 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { LD2Node, 20 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { LD2Node, 40 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { LD2Node, 20 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { LD2Node, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { LD2Node, measAperture }));
                DicSMU[LD2IP].Write(sbStrs.ToString());
                if (StructConfig.IsList)
                {
                    ListAdd(LD2IP, LD2Node, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD2Node, pulseWidth }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD2Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD2Node, SMU1DioTrig1 }));
                    DicSMU[LD2IP].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD2Node, pulseWidth }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD2Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { LD2Node, startCur * ldK, endCur * ldK, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD2Node, SMU1DioTrig1 }));
                    DicSMU[LD2IP].Write(sbStrs.ToString());
                }

                #endregion

                #endregion

                DMM1ConfigDigit(PDSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(MPDSession, Points, rangeDMM2, measAperture);

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { LD1Node }));
                DicSMU[LD1IP].Write(sbStrs.ToString());
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】下发指令耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[LD1IP].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { PDNode }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD2Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD2Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { LD2Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD2Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD2Node, 0 }));

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli = {1} \n", new object[] { LD1Node, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[LD1IP].Write(sbStrs.ToString());

                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】扫描耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                //等待结束
                sbStrs = new StringBuilder();
                string channel = "smua";
                sbStrs.Append(string.Format("node[{0}].{1}.abort() \n", new object[] { LD2Node, channel }));
                sbStrs.Append(string.Format("node[{0}].{1}.abort() \n", new object[] { LD1Node, channel }));
                DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].{1}.trigger.source.pulsewidth= 0 \n", new object[] { LD2Node, channel }));
                sbStrs.Append(string.Format("node[{0}].{1}.trigger.source.pulsewidth= 0 \n", new object[] { LD1Node, channel }));
                DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].{1}.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD2Node, channel }));
                //sbStrs.Append(string.Format("node[{0}].{1}.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node, channel }));
                //DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();

                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 1 \n", new object[] { LD2Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 1 \n", new object[] { LD1Node }));
                DicSMU[LD2IP].Write(sbStrs.ToString()); sbStrs = new StringBuilder();

                sbStrs.Append($"node[{LD2Node}].smua.source.output = {0} \n");
                DicSMU[LD2IP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append($"node[{LD1Node}].smua.source.output = {0} \n");
               DicSMU[LD2IP].Write(sbStrs.ToString());




                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));

                //sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { LD1Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.leveli = {1} \n", new object[] { LD1Node, 0 }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.output = 2 \n", new object[] { LD1Node }));

                //sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD2Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { LD2Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD2Node }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD2Node, 0 }));
                //sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD2Node }));

                DicSMU[LD1IP].Write(sbStrs.ToString());
                try
                {
                    int count = Convert.ToInt32(DicSMU[LD1IP].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { LD1Node })));
                    if (count <= 0) return;
                    //sma_1数据获取
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { LD1Node }));
                    string[] readLd1VoltData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { LD1Node }));
                    string[] readLd1CurrentData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');

                    //sma_2数据获取
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { LD2Node }));
                    string[] readLd2VoltData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { LD2Node }));
                    string[] readLd2CurrentData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');

                    //pd_数据获取
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { PDNode }));
                    string[] readPdData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');

                    //mpd_数据获取
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { MPDNode }));
                    string[] readRearPdData = DicSMU[LD1IP].Query(sbStrs.ToString()).Split(',');


                    bool isread = readLd1CurrentData.Length == readLd2CurrentData.Length ? true : false;//是否使用回读电流
                    for (int i = 0; i < readLd1VoltData.Length; i++)
                    {
                        try
                        {
                            if (isread)
                            {
                                double ld1current = Math.Round(Convert.ToDouble(readLd1CurrentData[i].TrimEnd()) * 1000 * ldK, 6);
                                double ld2current = Math.Round(Convert.ToDouble(readLd2CurrentData[i].TrimEnd()) * 1000 * ldK, 6);

                                CurrentData.Add(ld1current + ld2current);
                            }
                            else
                            {
                                CurrentData.Add(sequence[i]);
                            }
                            VoltData.Add(Math.Round(Convert.ToDouble(readLd1VoltData[i].TrimEnd()) * 1000 * ldK, 6));

                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            EACurData.Add(0);
                        }
                        catch (Exception e)
                        {
                        }
                    }



                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD2Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD2Node, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, 0 }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[LD1IP].Write(sbStrs.ToString());

                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】数据处理耗时:{_sw.ElapsedMilliseconds}ms");

                #region smu2源表关断设置为High-z模式
                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 0 \n", new object[] { LD2Node }));
                //DicSMU[LD2IP].Write(sbStrs.ToString());
                //System.Threading.Thread.Sleep(100);
                //sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD2Node }));
                //DicSMU[LD2IP].Write(sbStrs.ToString());
                #endregion
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

            }
            catch (Exception e)
            {
            }
            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

        }

        private void LIVSweepPulse_SMU1x(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
    ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt)
        {
            Stopwatch _sw = new Stopwatch();
            _sw.Start();
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            var thirdSession3022 = SMU3022FConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
            int thirdChannel = 0;
            try
            {

                thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 1);
                Thread.Sleep(200);
                var LD1Session = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                //var LD2Session = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                var PDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var MPDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                if (LD1Session == null || MPDSession == null)
                    return;
                var LDIP = LD1Session.IpString;
                //var LD2IP = LD2Session.IpString;

                int LD1Node = Convert.ToInt32(LD1Session.Channel);
                //int LD2Node = Convert.ToInt32(LD2Session.Channel);
                int PDNode = Convert.ToInt32(PDSession.Channel);
                int MPDNode = Convert.ToInt32(MPDSession.Channel);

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

                double sourceDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double measureDelay = StructConfig.Pd1SourceDelay / 1000;

                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;


                double sourceLimitV = DFBVoltCamp_V;

                double sourceLimitIEA = EACurCamp_mA / 1000;
                double EAVoltRange = VoltOutRange3022F(EAVolt);
                double EACurRange = CurOutRange3022F(EACurCamp_mA);

                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                double PulseRangeV = 5;
                double PulseRangeI = 1;
                double protectVsrc = 40;
                double protectVsns = 20;
                double pulseWidth = StructConfig.PulseOnTime / 1000;

                double pulsePeriod = (StructConfig.PulseOnTime + StructConfig.PulseOffTime) / 1000;

                bool isBackward = StructConfig.IsBackward;
                double ldK = isBackward ? -1 : 1;//只涉及到LD的电流电压

                if (sourceDelay < 2e-6)
                {
                    sourceDelay = 2e-6;
                }
                if (measAperture < 1e-6)
                {
                    measAperture = 1e-6;
                }

                if (pulseWidth < (sourceDelay + measAperture))
                {
                    pulseWidth = sourceDelay + measAperture;
                }

                if (pulseWidth < 10e-6)
                {
                    pulseWidth = 10e-6;
                }

                double periodTime = sourceDelay + measAperture;

                if (periodTime < pulsePeriod)
                {
                    periodTime = pulsePeriod;
                }



                StringBuilder sbStrs = new StringBuilder();
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { LD1Node });

                #region ld1
                string SMUSourceTrigger = string.Format("node[{0}].smua.trigger.SOURCE_COMPLETE_EVENT_ID", new object[] { LD1Node });
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { LD1Node, 10e-6 }));
                sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { LD1Node, SMUSourceTrigger }));
                DicSMU[LDIP].Write(sbStrs.ToString());

                //double offsetI = 800e-6;
                double biasLevel = StructConfig.LDBiasCurrent / 1000;

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { LD1Node, 6 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { LD1Node, 3 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { LD1Node, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { LD1Node, 6 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { LD1Node, 10 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { LD1Node, SampCount }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, biasLevel * ldK }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { LD1Node, 0 }));
                DicSMU[LDIP].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.ENABLE \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { LD1Node, 10 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { LD1Node, 6 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { LD1Node, 40 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { LD1Node, 20 }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = {1} \n", new object[] { LD1Node, sourceDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = {1} \n", new object[] { LD1Node, measAperture }));
                DicSMU[LDIP].Write(sbStrs.ToString());


                if (StructConfig.IsList)
                {
                    ListAdd(LDIP, LD1Node, sequence.Select(x => x / 1000).ToList());
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD1Node, pulseWidth }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD1Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD1Node, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD1Node, SMU1DioTrig1 }));
                    DicSMU[LDIP].Write(sbStrs.ToString());
                }
                else
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { LD1Node, pulseWidth }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { LD1Node, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { LD1Node, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { LD1Node, startCur * ldK, endCur * ldK, Points }));

                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { LD1Node, SMU1DioTrig1 }));
                    DicSMU[LDIP].Write(sbStrs.ToString());
                }

                #endregion


                DMM1ConfigDigit(PDSession, Points, rangeDMM1, measAperture, measureDelay, periodTime);
                DMM2ConfigDigit(MPDSession, Points, rangeDMM2, measAperture);

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { LD1Node }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { LD1Node }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】下发指令耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));
                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[LDIP].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { PDNode }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli = {1} \n", new object[] { LD1Node, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[LDIP].Write(sbStrs.ToString());
                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】扫描耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();
                //等待结束
                sbStrs = new StringBuilder();

                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = 0 \n", new object[] { LD1Node }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                //sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                //DicSMU[LDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();


                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 1 \n", new object[] { LD1Node }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();

                sbStrs.Append(string.Format("node[{0}].smua.source.offmode = 1 \n", new object[] { LD1Node }));
                DicSMU[LDIP].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();

                //sbStrs.Append(string.Format("node[{0}].smua.source.leveli = {1} \n", new object[] { LD1Node, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { LD1Node }));
                DicSMU[LDIP].Write(sbStrs.ToString());

                try
                {
                    int count = Convert.ToInt32(DicSMU[LDIP].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { LD1Node })));
                    if (count <= 0) return;

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { LD1Node }));
                    string[] readVoltData = DicSMU[LDIP].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { LD1Node }));
                    string[] readCurrentData = DicSMU[LDIP].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { PDNode }));
                    string[] readPdData = DicSMU[LDIP].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { MPDNode }));
                    string[] readRearPdData = DicSMU[LDIP].Query(sbStrs.ToString()).Split(',');

                    string[] readEACurData = null;
                    string[] readEAVolData = null;


                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            double ldcurrent = Math.Round(Convert.ToDouble(readCurrentData[i].TrimEnd()) * 1000 * ldK, 6);
                            CurrentData.Add(ldcurrent);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000 * ldK, 6));

                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            EACurData.Add(0);
                        }
                        catch (Exception e)
                        {
                        }
                    }
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { PDNode }));
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { MPDNode }));

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { LD1Node }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { LD1Node, 0 }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[LDIP].Write(sbStrs.ToString());

                }
                //DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】数据处理耗时:{_sw.ElapsedMilliseconds}ms");
            }
            catch (Exception e)
            {
            }
            DicSMU3022F[thirdSession3022.IpString].ConfigSourceOutputFunction(thirdChannel, 0);

        }

        public void EASweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData,
            ref List<double> MpdData, ref List<double> LDCurData, ref List<double> SOACurData, double LDCur, double PdVolt, double MpdVolt, bool SOAEnable = false, double SOACur_mA = 0)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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

                double sourceRangeV = VoltOutRange(StructConfig.MasterSensRange);
                double measRangeV = VoltOutRange(StructConfig.MasterSensRange);
                double sourceRangeI = CurOutRange(LDCur);
                double measRangeI = StructConfig.MasterCurrentRange / 1000;

                double EAsourceRangeV = VoltOutRange(StructConfig.MasterSensRange);

                double sourceLimitV = DFBVoltCamp_V;

                double EAmeasRangeI = CurOutRange(StructConfig.MasterCurrentRange);
                double sourceLimitIEA = EAmeasRangeI;

                double SOAsourceRangeV = 6;
                double SOAmeasRangeV = 6;
                double SOAsourceRangeI = 0.1;
                double SOAmeasRangeI = 0.1;
                double SOALimitI = 0.1;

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
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { masterNode, sourceRangeI }));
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
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                #endregion

                #region SMU EA

                var thirdSession3022 = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                int thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { thirdChannel, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { thirdChannel, EAmeasRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { thirdChannel, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { thirdChannel, EAmeasRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { thirdChannel, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { thirdChannel, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { thirdChannel, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { thirdChannel, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { thirdChannel, startVolt, endVolt, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { thirdChannel, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                #region SMU SOA

                var SOASession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);
                int SOAChannel = Convert.ToInt16(SOASession.Channel);

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func= 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { SOAChannel, SOAsourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { SOAChannel, SOAsourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { SOAChannel, SOALimitI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { SOAChannel, SOAmeasRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { SOAChannel, SOAmeasRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { SOAChannel, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { SOAChannel, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { SOAChannel, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { SOAChannel, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { SOAChannel, SOALimitI }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { SOAChannel, SOACur_mA, SOACur_mA, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { SOAChannel, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion
                //Trigger 初始化
                sbStrs = new StringBuilder();

                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { SOAChannel }));

                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(500);
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 4)));
                while (true)
                {
                    try
                    {
                        System.Threading.Thread.Sleep(20);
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

                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SOAChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { SOAChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { SOAChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, 0 }));

                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));

                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        return;
                    }

                }

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SOAChannel }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 2 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                DicSMU[Session1].Write(sbStrs.ToString());

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;

                    //sbStrs = new StringBuilder();
                    //sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    //string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { thirdChannel }));
                    string[] readEACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { SOAChannel }));
                    string[] readSOACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            VoltData.Add(sequence[i]);
                            CurrentData.Add(Math.Round(Convert.ToDouble(readEACurData[i].TrimEnd()) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
                            //LDCurData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            LDCurData.Add(0);
                            SOACurData.Add(Math.Round(Convert.ToDouble(readSOACurData[i].TrimEnd()) * 1000, 6));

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

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));

                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SOAChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { SOAChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { SOAChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, 0 }));

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                }
            }
            catch (Exception e)
            {

            }
        }

        public void EASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt, bool SOAEnable = false, double SOACur_mA = 0)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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

        public void LIVSweepWithSOAByVolt(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, ref List<double> EAVoltData, ref List<double> SOACurData, ref List<double> SOAVoltData, double EAVolt, double SOAVolt, double PdVolt, double MpdVolt, bool IsEAEnable = false, bool Pulse3026pEnable = false)
        {
            try
            {
                DFBVoltCamp_V = StructConfig.DFBLimitV;
                EACurCamp_mA = StructConfig.EALimitI * 1000;
                SOAVoltCamp_V = StructConfig.SOALimitV;

                bool EAEnable = IsEAEnable;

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

                double EAVoltRange = VoltOutRange(EAVolt);
                double EACurRange = CurOutRange(EACurCamp_mA);


                double SOAsourceRangeV = 6;
                double SOAmeasRangeV = 6;
                double SOAsourceRangeI = 0.1;
                double SOAmeasRangeI = 0.1;
                double SOALimitI = 0.1;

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

                double OffsetCur = 0;//800e-6;
                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1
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

                #region SMU EA
                int thirdChannel = 0;
                if (EAEnable)
                {
                    var thirdSession3022 = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { thirdChannel, sourceRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { thirdChannel, sourceRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { thirdChannel, measRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { thirdChannel, measRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { thirdChannel, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { thirdChannel, measNplc2602 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { thirdChannel, 1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { thirdChannel, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { thirdChannel, EAVolt, EAVolt, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { thirdChannel, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                #endregion

                #region SMU SOA

                var SOASession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);
                int SOAChannel = Convert.ToInt16(SOASession.Channel);

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func= 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { SOAChannel, SOAsourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { SOAChannel, SOAsourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { SOAChannel, SOALimitI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { SOAChannel, SOAmeasRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { SOAChannel, SOAmeasRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { SOAChannel, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { SOAChannel, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { SOAChannel, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { SOAChannel, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { SOAChannel, SOALimitI }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { SOAChannel, SOAVolt, SOAVolt, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { SOAChannel, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));


                if (EAEnable)
                {
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { thirdChannel }));
                }

                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { SOAChannel }));

                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));

                while (true)
                {
                    try
                    {
                        System.Threading.Thread.Sleep(5);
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

                        if (EAEnable)
                        {
                            sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                        }

                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SOAChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { SOAChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { SOAChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, 0 }));

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        return;
                    }

                }

                //等待结束

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SOAChannel }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 2 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                if (EAEnable)
                {
                    System.Threading.Thread.Sleep(20);
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                    DicSMU[Session1].Write(sbStrs.ToString());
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
                    string[] readEACurData = null;
                    string[] readEAVolData = null;
                    if (EAEnable)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { thirdChannel }));
                        readEACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
                        //----ea电压
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { thirdChannel }));
                        readEAVolData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
                    }

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { SOAChannel }));
                    string[] readSOACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
                    //----soa电压
                    sbStrs = new StringBuilder(); //Write("printbuffer(1, defbuffer1.n, defbuffer1.sourcevalues)");
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { SOAChannel }));
                    string[] readSOAVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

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
                                EACurData.Add(Math.Round(Convert.ToDouble(readEACurData[i].TrimEnd()) * 1000, 6));
                                EAVoltData.Add(Math.Round(Convert.ToDouble(readEAVolData[i].TrimEnd()) * 1000, 6));
                            }
                            else
                            {
                                EACurData.Add(0);
                                EAVoltData.Add(0);
                            }
                            SOACurData.Add(Math.Round(Convert.ToDouble(readSOACurData[i].TrimEnd()) * 1000, 6));
                            SOAVoltData.Add(Math.Round(Convert.ToDouble(readSOAVoltData[i].TrimEnd()) * 1000, 6));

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
                    //        sw.WriteLine(string.Join(",", readVoltData));
                    //        sw.WriteLine(string.Join(",", readPdData));
                    //        sw.WriteLine(string.Join(",", readRearPdData));
                    //        sw.WriteLine(string.Join(",", readSOACurData));

                    //        if (EAEnable)
                    //            sw.WriteLine(string.Join(",", readEACurData));
                    //        //for (int i = 0; i < CurrentData.Count; i++)
                    //        //{
                    //        //    sw.Write(string.Format("{0},{1},{2},{3} \r\n", new object[] { CurrentData[i], PdData[i], RearPd[i], VoltData[i] }));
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
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { SOAChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { SOAChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SOAChannel }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    if (EAEnable)
                    {
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    }

                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
            }
            catch (Exception e)
            {
            }
        }

        public void LIVSweepWithSOAByCurr(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, ref List<double> EAVoltData, ref List<double> SOACurData, ref List<double> SOAVoltData, double EAVolt, double SOACurr, double PdVolt, double MpdVolt, bool IsEAEnable = false, bool Pulse3026pEnable = false)
        {
            try
            {
                bool EAEnable = IsEAEnable;
                DFBVoltCamp_V = StructConfig.DFBLimitV;
                EACurCamp_mA = StructConfig.EALimitI * 1000;
                SOAVoltCamp_V = StructConfig.SOALimitV;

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

                double EAVoltRange = VoltOutRange(EAVolt);
                double EACurRange = CurOutRange(EACurCamp_mA);


                double SOAsourceRangeV = 6;
                double SOAmeasRangeV = 6;
                double SOAsourceRangeI = 0.1;
                double SOAmeasRangeI = 0.1;
                double SOALimitI = 0.1;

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

                double OffsetCur = 0;//800e-6;
                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

                #region SMU1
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

                #region SMU EA
                int thirdChannel = 0;
                if (EAEnable)
                {
                    var thirdSession3022 = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { thirdChannel, sourceRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { thirdChannel, sourceRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { thirdChannel, measRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { thirdChannel, measRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { thirdChannel, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { thirdChannel, measNplc2602 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { thirdChannel, 1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { thirdChannel, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { thirdChannel, EAVolt, EAVolt, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { thirdChannel, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                #endregion

                #region SMU SOA

                var SOASession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);
                int SOAChannel = Convert.ToInt16(SOASession.Channel);

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func= 0 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { SOAChannel, SOAsourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { SOAChannel, SOAsourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { SOAChannel, SOAVoltCamp_V }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, OffsetCur }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { SOAChannel, SOAmeasRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { SOAChannel, SOAmeasRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { SOAChannel, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { SOAChannel, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { SOAChannel, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { SOAChannel, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { SOAChannel, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { SOAChannel, SOACurr / 1000 + OffsetCur, SOACurr / 1000 + OffsetCur, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { SOAChannel, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));


                if (EAEnable)
                {
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { thirdChannel }));
                }

                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { SOAChannel }));

                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());
                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));

                while (true)
                {
                    try
                    {
                        System.Threading.Thread.Sleep(5);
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

                        if (EAEnable)
                        {
                            sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                        }

                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SOAChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { SOAChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { SOAChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, 0 }));

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        return;
                    }

                }

                //等待结束

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { SOAChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SOAChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SOAChannel }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 2 \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                if (EAEnable)
                {
                    System.Threading.Thread.Sleep(20);
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                    DicSMU[Session1].Write(sbStrs.ToString());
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
                    string[] readEACurData = null;
                    string[] readEAVolData = null;

                    if (EAEnable)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { thirdChannel }));
                        readEACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
                        //----ea电压
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { thirdChannel }));
                        readEAVolData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
                    }

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { SOAChannel }));
                    string[] readSOACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
                    //----soa电压
                    sbStrs = new StringBuilder(); //Write("printbuffer(1, defbuffer1.n, defbuffer1.sourcevalues)");
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { SOAChannel }));
                    string[] readSOAVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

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
                                EACurData.Add(Math.Round(Convert.ToDouble(readEACurData[i].TrimEnd()) * 1000, 6));
                                EAVoltData.Add(Math.Round(Convert.ToDouble(readEAVolData[i].TrimEnd()) * 1000, 6));

                            }
                            else
                            {
                                EACurData.Add(0);
                                EAVoltData.Add(0);
                            }
                            SOACurData.Add(Math.Round(Convert.ToDouble(readSOACurData[i].TrimEnd()) * 1000, 6));
                            SOAVoltData.Add(Math.Round(Convert.ToDouble(readSOAVoltData[i].TrimEnd()) * 1000, 6));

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
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { SOAChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { SOAChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SOAChannel }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    if (EAEnable)
                    {
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    }

                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
            }
            catch (Exception e)
            {
            }
        }

        public void StartDCSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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

                double OffsetCur = 0;// 800e-6;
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

                ////Trigger 初始化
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

                    if (DateTime.Now.Subtract(time).TotalSeconds > 10)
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
    ref List<double> RearPd, bool Pulse3026pEnable = false)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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

                double offsetI = 0;// 800e-6;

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

                    if (DateTime.Now.Subtract(time).TotalSeconds > 10)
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
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            try
            {
                Stopwatch _sw = new Stopwatch();
                _sw.Restart();

                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                var SecSlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);

                if (MasterSession == null || SlaveSession == null)
                    return;
                var Session1 = MasterSession.IpString;
                var Session2 = SlaveSession.IpString;


                int masterNode = Convert.ToInt32(MasterSession.Channel);
                int subNode1 = Convert.ToInt32(SlaveSession.Channel);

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
                double sourceRangeIEA = StructConfig.ThirdSlaverSensRange / 1000;
                double measRangeIEA = StructConfig.ThirdSlaverSensRange / 1000;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;


                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                double periodTime = measDelay + measAperture + 50e-6;

                DMM1ConfigDigit(SlaveSession, Points, rangeDMM1, measAperture, measDelay, periodTime);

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
                sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { masterNode, sourceRangeI }));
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
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { masterNode, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { masterNode, NoSweepDev == "LD" ? 0 : startCur, NoSweepDev == "LD" ? 0 : endCur, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());


                #endregion

                #region SMU EA

                int thirdChannel = 0;
                var thirdSession3022 = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                if (thirdSession3022 != null)
                {
                    thirdChannel = Convert.ToInt16(thirdSession3022.Channel);
                    string SMU1DioTrig2 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { thirdChannel });
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { thirdChannel, sourceRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { thirdChannel, measRangeIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { thirdChannel, measRangeIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { thirdChannel, measRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { thirdChannel, measRangeIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { thirdChannel, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { thirdChannel, measNplc2602 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { thirdChannel, 1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { thirdChannel, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { thirdChannel, measRangeIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { thirdChannel, NoSweepDev == "EA" ? 0 : startCur, NoSweepDev == "EA" ? 0 : endCur, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { thirdChannel, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】下发指令耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();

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
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】扫描耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));

                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                try
                {
                    //数据获取
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer1.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { masterNode }));
                    string[] readCurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { thirdChannel }));
                    string[] readEACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    for (int i = 0; i < readCurData.Length; i++)
                    {
                        try
                        {
                            LDCurrentData.Add(Math.Round(Convert.ToDouble(readCurData[i].TrimEnd()) * 1000, 6));
                            EACurrentData.Add(Math.Round(Convert.ToDouble(readEACurData[i].TrimEnd()) * 1000, 6));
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
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));

                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】数据处理耗时:{_sw.ElapsedMilliseconds}ms");
            }
            catch (Exception e)
            {
            }
        }
        public void MutilChannelVoltSweepEx(SweepCurrentStruct StructConfig, ref List<double> LDCurrentData, ref List<double> LDVoltData, ref List<double> EACurrentData, ref List<double> EAVoltData, ref List<double> SOACurrentData, ref List<double> SOAVoltData, string SweepDev)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            try
            {
                Stopwatch _sw = new Stopwatch();
                _sw.Restart();
                var LDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);//LD
                var PDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);//PD
                var EASession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);//EA
                var MPDSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);//MPD
                var SOASession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);//SOA

                if (LDSession == null || PDSession == null)
                    return;
                var Session1 = LDSession.IpString;

                int ldNode = Convert.ToInt32(LDSession.Channel);
                int pdNode1 = Convert.ToInt32(PDSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                string AllChannels = SweepDev.Split('|')[0];
                string SourceChannels = SweepDev.Split('|')[1];
                bool useSOA = AllChannels.Contains("SOA");

                bool isSourceLD = SourceChannels.Contains("LD");
                bool isSourceEA = SourceChannels.Contains("EA");
                bool isSourceSOA = SourceChannels.Contains("SOA");

                for (int i = 0; i < Points; i++)
                {
                    if (isSourceLD)
                        LDVoltData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                    else
                        LDVoltData.Add(0);

                    if (isSourceEA)
                        EAVoltData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                    else
                        EAVoltData.Add(0);

                    if (isSourceSOA)
                        SOAVoltData.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
                    else
                        SOAVoltData.Add(0);

                    LDCurrentData.Add(0);
                    EACurrentData.Add(0);
                    SOACurrentData.Add(0);
                }

                double startCur = StructConfig.StartCureent;
                double endCur = StructConfig.StopCurrent;

                double sourceRangeVLD = StructConfig.MasterSensRange;
                double measRangeVLD = StructConfig.MasterSensRange;
                double sourceRangeILD = StructConfig.MasterCurrentRange / 1000;
                double measRangeILD = StructConfig.MasterCurrentRange / 1000;
                double sourceRangeIEA = StructConfig.ThirdSlaverSensRange / 1000;
                double measRangeIEA = StructConfig.ThirdSlaverSensRange / 1000;
                double sourceRangeISOA = StructConfig.FrontPdRange / 1000;
                double measRangeISOA = StructConfig.FrontPdRange / 1000;

                double measDelay = StructConfig.SourceDelay / 1000;
                double measAperture = StructConfig.SourceNPLC / 1000;
                double rangeDMM1 = StructConfig.FrontPdRange / 1000;
                double rangeDMM2 = StructConfig.RearPdRange / 1000;


                double measNplc2602 = Math.Round(StructConfig.SourceNPLC / 20, 3);
                if (measNplc2602 < 0.001) measNplc2602 = 0.001;

                double periodTime = measDelay + measAperture + 50e-6;

                DMM1ConfigDigit(PDSession, Points, rangeDMM1, measAperture, measDelay, periodTime);

                StringBuilder sbStrs = new StringBuilder();

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { ldNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { ldNode });

                #region SMU1

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { ldNode, sourceRangeVLD }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { ldNode, sourceRangeILD }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { ldNode, sourceRangeILD }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { ldNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { ldNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { ldNode, measRangeVLD }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { ldNode, measRangeILD }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { ldNode, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { ldNode, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { ldNode, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { ldNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { ldNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { ldNode, measRangeILD }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { ldNode, isSourceLD ? startCur : 0, isSourceLD ? endCur : 0, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { ldNode, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());


                #endregion

                #region SMU EA
                int eaNode = 0;
                if (EASession != null)
                {
                    eaNode = Convert.ToInt16(EASession.Channel);
                    string SMU1DioTrig2 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { eaNode });
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { eaNode, sourceRangeVLD }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { eaNode, measRangeIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { eaNode, EACurCamp_mA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { eaNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { eaNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { eaNode, measRangeVLD }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { eaNode, measRangeIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { eaNode, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { eaNode, measNplc2602 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { eaNode, 1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { eaNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { eaNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { eaNode, EACurCamp_mA }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { eaNode, isSourceEA ? startCur : 0, isSourceEA ? endCur : 0, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { eaNode, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                #endregion

                #region SMU SOA

                int soaNode = 0;
                if (SOASession != null && useSOA)
                {
                    soaNode = Convert.ToInt16(SOASession.Channel);
                    string SMU1DioTrig2 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { soaNode });
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { soaNode, sourceRangeVLD }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { soaNode, measRangeISOA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { soaNode, measRangeISOA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { soaNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { soaNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { soaNode, measRangeVLD }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { soaNode, measRangeISOA }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { soaNode, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { soaNode, measNplc2602 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { soaNode, 1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { soaNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { soaNode, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { soaNode, measRangeISOA }));
                    //double soaEndVolt = Math.Min(SOAVoltCamp_V, endCur);
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { soaNode, isSourceSOA ? startCur : 0, isSourceSOA ? endCur : 0, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { soaNode, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }

                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { pdNode1 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { eaNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { eaNode }));
                if (useSOA)
                {
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { soaNode }));
                }
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { ldNode }));

                DicSMU[Session1].Write(sbStrs.ToString());

                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】下发指令耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();

                DateTime time = DateTime.Now;
                System.Threading.Thread.Sleep(Convert.ToInt32(Math.Round(periodTime * Points * 1000 / 3)));

                while (true)
                {
                    try
                    {
                        string IsComplete = DicSMU[Session1].Query(string.Format("print(node[{0}].trigger.model.state()) \n", new object[] { pdNode1 }));
                        if (IsComplete.Contains("STATE_IDLE"))
                            break;
                    }
                    catch (Exception e)
                    {
                    }

                    if (DateTime.Now.Subtract(time).TotalSeconds > SweepTimeOut_s)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { pdNode1 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { eaNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { eaNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { eaNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { eaNode, 0 }));
                        if (useSOA)
                        {
                            sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { soaNode }));
                            sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { soaNode }));
                            sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { soaNode }));
                            sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { soaNode }));
                            sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { soaNode, 0 }));
                        }
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { ldNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { ldNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { ldNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { ldNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { ldNode, 0 }));
                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】扫描耗时:{_sw.ElapsedMilliseconds}ms");
                _sw = new Stopwatch();
                _sw.Start();

                //等待结束
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { ldNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { ldNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());
                System.Threading.Thread.Sleep(20);

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { eaNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { eaNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { eaNode, 0 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                if (useSOA)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { soaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { soaNode, 0 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                try
                {
                    //数据获取
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer1.n)\n", new object[] { ldNode })));
                    if (count <= 0) return;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { ldNode }));
                    string[] readCurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { eaNode }));
                    string[] readEACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    if (useSOA)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer1.n, node[{0}].smua.nvbuffer1.readings)\n", new object[] { soaNode }));
                        string[] readSOACurData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');
                        SOACurrentData = new List<double>();
                        for (int i = 0; i < readSOACurData.Length; i++)
                        {
                            try
                            {
                                SOACurrentData.Add(Math.Round(Convert.ToDouble(readSOACurData[i].TrimEnd()) * 1000, 6));
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                    LDCurrentData = new List<double>();
                    EACurrentData = new List<double>();
                    for (int i = 0; i < readCurData.Length; i++)
                    {
                        try
                        {
                            LDCurrentData.Add(Math.Round(Convert.ToDouble(readCurData[i].TrimEnd()) * 1000, 6));
                            EACurrentData.Add(Math.Round(Convert.ToDouble(readEACurData[i].TrimEnd()) * 1000, 6));
                        }
                        catch (Exception e)
                        {
                        }
                    }
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { pdNode1 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { ldNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { ldNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { ldNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { ldNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { ldNode, 0 }));

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { eaNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { eaNode, 0 }));

                    if (useSOA)
                    {
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { soaNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { soaNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { soaNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { soaNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { soaNode, 0 }));
                    }

                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                _sw.Stop();
                Log3026P("", $"【统计时间】-【{MethodBase.GetCurrentMethod().Name}】数据处理耗时:{_sw.ElapsedMilliseconds}ms");
            }
            catch (Exception e)
            {
            }
        }
        public void MultichannelCurSweep(SweepCurrentStruct StructConfig, ref List<double> LDCurrentData, ref List<double> LDVoltData,
            ref List<double> EACurrentData, ref List<double> EAVoltData, bool IsEANeed)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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
                List<double> sequence = new List<double>();

                for (int i = 0; i < Points; i++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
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

                double OffsetCur = 0;//800e-6;
                StringBuilder sbStrs = new StringBuilder();

                #region SMU1

                string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { masterNode });
                string SMU1DioTrig1 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { masterNode });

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

                #region EA

                if (IsEANeed)
                {
                    string SMU1DioTrig2 = string.Format("node[{0}].digio.trigger[1].EVENT_ID", new object[] { subNode2 });
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { subNode2, sourceRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { subNode2, sourceRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { subNode2, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { subNode2, OffsetCur }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { subNode2, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { subNode2, measRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { subNode2, measRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { subNode2, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { subNode2, measNplc2602 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { subNode2, 1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { subNode2, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { subNode2, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { subNode2, sourceLimitV }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { subNode2, startCur + OffsetCur, endCur + OffsetCur, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { subNode2, SMU1DioTrig2 }));

                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                #endregion

                ////Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));
                if (IsEANeed)
                {
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { subNode2 }));
                }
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

                    if (DateTime.Now.Subtract(time).TotalSeconds > 10)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        if (IsEANeed)
                        {
                            sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { subNode2 }));
                            sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { subNode2 }));
                            sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { subNode2 }));
                            sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { subNode2, 0 }));
                        }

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
                if (IsEANeed)
                {
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { subNode2 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { subNode2, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { subNode2 }));
                }
                DicSMU[Session1].Write(sbStrs.ToString());

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { masterNode })));
                    if (count <= 0) return;
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                    string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            LDCurrentData.Add(sequence[i]);
                            LDVoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                        }
                        catch (Exception e)
                        {
                        }
                    }

                    if (IsEANeed)
                    {
                        sbStrs = new StringBuilder();
                        sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { masterNode }));
                        string[] readEAVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                        for (int i = 0; i < readVoltData.Length; i++)
                        {
                            try
                            {
                                EACurrentData.Add(sequence[i]);
                                EAVoltData.Add(Math.Round(Convert.ToDouble(readEAVoltData[i].TrimEnd()) * 1000, 6));
                            }
                            catch (Exception e)
                            {
                            }
                        }
                    }
                    else
                    {
                        EAVoltData.Clear();
                        EACurrentData.Clear();
                        for (int i = 0; i < LDVoltData.Count; i++)
                        {
                            EAVoltData.Add(0);
                            EACurrentData.Add(0);
                        }
                    }
                }
                catch (Exception e)
                {
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].trigger.model.abort() \n", new object[] { subNode1 }));
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    if (IsEANeed)
                    {
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { subNode2 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { subNode2, 0 }));
                    }
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
            }
            catch (Exception e)
            {
            }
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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
                                {
                                    sbStrs.Append(string.Format("node[{0}].{1}.abort() \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.trigger.source.pulsewidth= 0 \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { node, channel }));
                                    sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.output = 0 \n", new object[] { node, channel }));
                                    break;
                                }
                        }
                        DicSMU[session].Write(sbStrs.ToString());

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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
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
            double PulseOffTime, int TimesCount = 10000, bool Pulse3026pEnable = false)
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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
                                {
                                    string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { node });
                                    string Trigger1 = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { node });

                                    sbStrs = new StringBuilder();

                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { node, 10 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { node, 5 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { node, 20 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { node, 10 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = 3e-6 \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = 2e-6 \n", new object[] { node }));

                                    DicSMU[session].Write(sbStrs.ToString());

                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count = {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { node, pulsePeriod }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].passthrough = true \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].stimulus = {1} \n", new object[] { node, ArmTrigger }));
                                    DicSMU[session].Write(sbStrs.ToString());

                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{1}].smua.ENABLE \n", new object[] { node, node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = {1}\n", new object[] { node, pulseWidth }));
                                    sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { node, 1 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{1}, 1) \n", new object[] { node, CurrentLev / 1000 }));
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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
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
            }
            catch
            { }
        }

        public double MeasureVolt(string resourceName, string ChannelName, double CurrentLev, double VoltLimit,
            double CurrentRange = 0.1, double VoltRange = 6, int WaitTime = 0, double Nplc = 1)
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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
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

            }
            catch
            { }
            return volt;

        }

        public double MeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit,
            double VoltRange = 6, double CurrentRange = 1000, int WaitTime = 0, double Nplc = 1)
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
                            case "Dev7":
                            case "Dev8":
                            case "Dev9":
                            case "Dev10":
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
            }
            catch
            { }
            return cur;
        }

        public double ChangeVolteageMeasureCurrent(string resourceName, string ChannelName, double VoltLev, double CurrentLimit,
            double VoltRange = 6, double CurrentRange = 0.1, int WaitTime = 0, double Nplc = 1)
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
            return 20;
        }

        public double CurOutRange(double CurFix)
        {
            double Cur = Math.Abs(CurFix);
            if (Cur <= 10)
                return 0.01;
            if (Cur <= 100)
                return 0.1;
            if (Cur <= 1000)
                return 1;

            return 3;
        }

        public double VoltOutRange3022F(double VoltRange)
        {
            double volt = Math.Abs(VoltRange);
            if (volt <= 6)
                return 6;
            return 20;
        }

        public double CurOutRange3022F(double CurFix)
        {
            double Cur = Math.Abs(CurFix);
            if (Cur <= 10)
                return 0.01;
            if (Cur <= 100)
                return 0.1;
            return 1;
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
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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

        }

        public void StartDCStepSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
            ref List<double> RearPd, double SlaveRevseVoltage)
        {

        }
        public void StartDCSweepSingle(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData,
            ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            try
            {
                var MasterSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                //  var SlaveSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                //LD
                // var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);

                if (MasterSession == null)
                    return;
                var Session1 = MasterSession.IpString;

                int masterNode = Convert.ToInt32(MasterSession.Channel);
                //  int subNode1 = Convert.ToInt32(SlaveSession.Channel);

                int Points = (int)Math.Abs(Math.Round((StructConfig.StartCureent - StructConfig.StopCurrent) / StructConfig.StepCurrent)) + 1;
                List<double> sequence = new List<double>();

                for (int i = 0; i < Points; i++)
                {
                    sequence.Add(StructConfig.StartCureent + StructConfig.StepCurrent * i);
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

                // DMM1ConfigDigit(SlaveSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                //  DMM2ConfigDigit(SecSlaveSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                #region SMU1

                double OffsetCur = 0;//800e-6;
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
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { masterNode, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { masterNode, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { masterNode, startCur + OffsetCur, endCur + OffsetCur, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.endpulse.action = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.endpulse.stimulus = 0 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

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

                    for (int i = 0; i < readVoltData.Length; i++)
                    {
                        try
                        {
                            CurrentData.Add(sequence[i]);
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            PdData.Add(0);
                            RearPd.Add(0);
                        }
                        catch (Exception e)
                        {
                        }
                    }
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
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;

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
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
            try
            {
                //SOA
                var firstSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.MasterSessionName);
                //LD
                var secondSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SlaverSessionName);
                //PD
                var thirdSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.SecondSlaverSessionName);
                //MPD
                var fifthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.FourthSlaverSessionName);

                if (firstSession == null || secondSession == null)
                    return;

                double startCur = StructConfig.StartCureent;
                double endCur = StructConfig.StopCurrent;
                double stepCur = StructConfig.StepCurrent;
                int Points = (int)Math.Abs(Math.Round((startCur - endCur) / stepCur)) + 1;
                for (int ii = 0; ii < Points; ii++)
                {
                    CurrentData.Add(startCur + stepCur * ii);
                }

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

                DMM1ConfigDigit(thirdSession, Points, rangeDMM1, measAperture, measDelay, periodTime);
                DMM2ConfigDigit(fifthSession, Points, rangeDMM2, measAperture);

                StringBuilder sbStrs = new StringBuilder();

                int masterNode = Convert.ToInt32(secondSession.Channel);
                int SecondChannel = Convert.ToInt32(firstSession.Channel);


                int subNode1 = Convert.ToInt32(thirdSession.Channel);
                int subNode2 = Convert.ToInt32(fifthSession.Channel);

                var Session1 = firstSession.IpString;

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

                #region SMU EA

                int thirdChannel = 0;
                if (IsEAEnable)
                {      //EA
                    var fourthSession = SMUConfig.SMU.Find(e => e.DeviceName == StructConfig.ThirdSlaverSessionName);
                    thirdChannel = Convert.ToInt32(fourthSession.Channel);
                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.func = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { thirdChannel, sourceRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { thirdChannel, sourceRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { thirdChannel, measRangeV }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { thirdChannel, measRangeI }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { thirdChannel, measDelay }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { thirdChannel, measNplc2602 }));
                    sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { thirdChannel, 1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { thirdChannel, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limiti= {1} \n", new object[] { thirdChannel, sourceLimitIEA }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.linearv({1},{2},{3})\n", new object[] { thirdChannel, EAVolt, EAVolt, Points }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { thirdChannel, SMU1DioTrig1 }));
                    DicSMU[Session1].Write(sbStrs.ToString());
                }
                #endregion

                #region SMU SOA

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { SecondChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer1.clear() \n", new object[] { SecondChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.nvbuffer2.clear() \n", new object[] { SecondChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.func = 0 \n", new object[] { SecondChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangev= {1} \n", new object[] { SecondChannel, sourceRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.rangei= {1} \n", new object[] { SecondChannel, sourceRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.source.limitv= {1} \n", new object[] { SecondChannel, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SecondChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { SecondChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangev= {1} \n", new object[] { SecondChannel, measRangeV }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.rangei= {1} \n", new object[] { SecondChannel, measRangeI }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.delay = {1} \n", new object[] { SecondChannel, measDelay }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.nplc = {1} \n", new object[] { SecondChannel, measNplc2602 }));
                sbStrs.Append(string.Format("node[{0}].smua.measure.count = {1} \n", new object[] { SecondChannel, 1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= {1} \n", new object[] { SecondChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.count = {1}\n", new object[] { SecondChannel, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.limitv= {1} \n", new object[] { SecondChannel, sourceLimitV }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{2},{3})\n", new object[] { SecondChannel, startCur / 1000, endCur / 1000, Points }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.iv(node[{0}].smua.nvbuffer1,node[{0}].smua.nvbuffer2)\n", new object[] { SecondChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.action = 1 \n", new object[] { SecondChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.measure.action = 1 \n", new object[] { SecondChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.source.stimulus = {1} \n", new object[] { SecondChannel, SMU1DioTrig1 }));
                DicSMU[Session1].Write(sbStrs.ToString());

                #endregion

                //Trigger 初始化
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].trigger.model.initiate() \n", new object[] { subNode1 }));

                if (IsEAEnable)
                {
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { thirdChannel }));
                }

                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { SecondChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { SecondChannel }));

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
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));

                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { SecondChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { SecondChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { SecondChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { SecondChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SecondChannel, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SecondChannel }));

                        if (IsEAEnable)
                        {
                            sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.source.output = node[{0}].smua.OUTPUT_OFF \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth= 0 \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[{0}].smua.DISABLE \n", new object[] { thirdChannel }));
                            sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                            sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                        }

                        sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                        DicSMU[Session1].Write(sbStrs.ToString());

                        return;
                    }
                    System.Threading.Thread.Sleep(10);
                }

                //等待结束
                sbStrs = new StringBuilder();
                if (IsEAEnable)
                {
                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                }

                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { SecondChannel }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { SecondChannel, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { SecondChannel }));

                sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));

                DicSMU[Session1].Write(sbStrs.ToString());

                try
                {
                    int count = Convert.ToInt32(DicSMU[Session1].Query(string.Format("print(node[{0}].smua.nvbuffer2.n)\n", new object[] { SecondChannel })));
                    if (count <= 0) return;

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].smua.nvbuffer2.n, node[{0}].smua.nvbuffer2.readings)\n", new object[] { SecondChannel }));
                    string[] readVoltData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode1 }));
                    string[] readPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    sbStrs = new StringBuilder();
                    sbStrs.Append(string.Format("printbuffer(1, node[{0}].defbuffer1.n, node[{0}].defbuffer1.readings)\n", new object[] { subNode2 }));
                    string[] readRearPdData = DicSMU[Session1].Query(sbStrs.ToString()).Split(',');

                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
                            PdData.Add(Math.Round(Convert.ToDouble(readPdData[i].TrimEnd()) * 1000, 6));
                            MpdData.Add(Math.Round(Convert.ToDouble(readRearPdData[i].TrimEnd()) * 1000, 6));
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

                    if (IsEAEnable)
                    {
                        sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { thirdChannel }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { thirdChannel, 0 }));
                        sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { thirdChannel }));
                    }

                    sbStrs.Append(string.Format("node[{0}].smua.abort() \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { masterNode, 0 }));
                    sbStrs.Append(string.Format("node[{0}].smua.source.output = 0 \n", new object[] { masterNode }));
                    sbStrs.Append(string.Format("tsplink.initialize() \n", new object[] { }));
                    DicSMU[Session1].Write(sbStrs.ToString());

                }
            }
            catch (Exception e)
            {

            }
        }

        public void SOASweepWithLDPulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, double LDCur, double EAVolt, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }

        public void StartFFPSweepDC(SweepCurrentStruct StructConfig, double FixValue, int SweepPoint)
        {
            Thread.Sleep(1000);
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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


                DMM1ConfigDigit_EX(SlaveSession, SweepPoint, rangeDMM1, measAperture, measDelay, periodTime, StructConfig.BufferIndex);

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

        public void StartFFPSweepPulse(SweepCurrentStruct StructConfig, double FixValue, int SweepPoint)
        {
            DFBVoltCamp_V = StructConfig.DFBLimitV;
            EACurCamp_mA = StructConfig.EALimitI * 1000;
            SOAVoltCamp_V = StructConfig.SOALimitV;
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

                double PulseRangeV = 10;
                double PulseRangeI = 10;
                double protectVsrc = 40;
                double protectVsns = 20;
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

                DMM1ConfigDigit_EX(SlaveSession, SweepPoint, rangeDMM1, measAperture, measDelay, periodTime, StructConfig.BufferIndex);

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
                DicSMU[Session1].Write(sbStrs.ToString());
                sbStrs = new StringBuilder();
                sbStrs.Append(string.Format("node[{0}].smua.source.output = 1 \n", new object[] { masterNode }));
                sbStrs.Append(string.Format("node[{0}].smua.trigger.initiate() \n", new object[] { masterNode }));
                DicSMU[Session1].Write(sbStrs.ToString());

            }
            catch (Exception e)
            {
            }
        }

        public void FetchFFPData(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, int SweepPoint)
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

                    if (DateTime.Now.Subtract(time).TotalSeconds > 10)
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
                        //CurrentData.Add(Math.Round(Convert.ToDouble(readCurData[i].TrimEnd()) * 1000, 6));
                        //VoltData.Add(Math.Round(Convert.ToDouble(readVoltData[i].TrimEnd()) * 1000, 6));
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

        public void StartCurPulseWithTrig(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double PulseOnTime, double PulseOffTime, int TrigCount = 5000)
        {
            try
            {
                double pulseWidth = PulseOnTime / 1000;
                double pulsePeriod = (PulseOnTime + PulseOffTime) / 1000;

                if (SMUConfig.SMU.Find(e => e.DeviceName == resourceName) != null)
                {
                    if (DicSMU.ContainsKey(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString))
                    {
                        var session = SMUConfig.SMU.Find(e => e.DeviceName == resourceName).IpString;
                        int node = Convert.ToInt16(SMUConfig.SMU.Find(e => e.DeviceName == resourceName).Channel);
                        string channel = "smua";
                        StringBuilder sbStrs = new StringBuilder();
                        switch (node)
                        {
                            case 1:
                                {
                                    string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { node });
                                    string Trigger1 = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { node });

                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { node, 1 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { node, 5 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { node, 40 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { node, 10 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = 3e-6 \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = 2e-6 \n", new object[] { node }));

                                    DicSMU[session].Write(sbStrs.ToString());

                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].reset() \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].count = {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].delay = {1} \n", new object[] { node, pulsePeriod }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].passthrough = true \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].trigger.timer[1].stimulus = {1} \n", new object[] { node, ArmTrigger }));
                                    DicSMU[session].Write(sbStrs.ToString());

                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].digio.trigger[2].reset() \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].digio.trigger[2].clear() \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].digio.trigger[2].mode = 8 \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].digio.trigger[2].pulsewidth = {1} \n", new object[] { node, 20e-6 }));
                                    sbStrs.Append(string.Format("node[{0}].digio.trigger[2].stimulus = {1} \n", new object[] { node, Trigger1 }));
                                    DicSMU[session].Write(sbStrs.ToString());

                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.enable = node[1].smua.ENABLE \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.pulsewidth = {1}\n", new object[] { node, pulseWidth }));
                                    sbStrs.Append(string.Format("node[{0}].smua.measure.count= {1} \n", new object[] { node, 1 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.count= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{1}, 1) \n", new object[] { node, CurrentLev / 1000 }));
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
            }
            catch (Exception e)
            {
            }
        }

        public void HeaterIVSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDVoltData, double LDCur, double PdVolt, double MpdVolt)
        {
            throw new NotImplementedException();
        }
        private void Log3026P(string IpString, string msg)
        {
            try
            {
                string path = "C:\\PulseTestLog\\";
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(path + IpString + DateTime.Now.ToString("MM-dd") + "Log.txt", true))
                {
                    sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss ==》") + msg);
                }
            }
            catch (Exception e)
            {
            }
        }

        public void StartPulseSweep(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd)
        {
            throw new NotImplementedException();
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


        public void EASweepWithLD(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> LDCurData, double LDCur, double PdVolt, double MpdVolt, bool SOAEnable = false, double SOACur_mA = 0)
        {
            throw new NotImplementedException();
        }

        public void LIVSweepWithEA(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true)
        {
            throw new NotImplementedException();
        }

        public void LIVSweepWithEA_Pulse(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, double EAVolt, double PdVolt, double MpdVolt, bool EAEnable = true)
        {
            throw new NotImplementedException();
        }

        public void StartPluseLd(string resourceName, string ChannelName, double CurrentLev, double VoltLimit, double PulseOnTime, double PulseOffTime, int TimesCount = 10000)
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
                                    string ArmTrigger = string.Format("node[{0}].smua.trigger.ARMED_EVENT_ID", new object[] { node });
                                    string Trigger1 = string.Format("node[{0}].trigger.timer[1].EVENT_ID", new object[] { node });

                                    sbStrs = new StringBuilder();

                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.rangei = {1} \n", new object[] { node, 10 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.rangev = {1} \n", new object[] { node, 10 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sourcev = {1} \n", new object[] { node, 40 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.protect.sensev = {1} \n", new object[] { node, 20 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.source.leveli= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.source.levelv= {1} \n", new object[] { node, 0 }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.delay = 3e-6 \n", new object[] { node }));
                                    sbStrs.Append(string.Format("node[{0}].smua.pulser.measure.aperture = 2e-6 \n", new object[] { node }));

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
                                    sbStrs.Append(string.Format("node[{0}].smua.trigger.source.lineari({1},{1}, 1) \n", new object[] { node, CurrentLev / 1000 }));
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
            //throw new NotImplementedException();
        }

        public double SetLevVoltLev(string resourceName, string ChannelName, double VoltLev, int WaitTime)
        {
            throw new NotImplementedException();
        }

        public void StartPulseSweepSingle(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> PdData, ref List<double> VoltData, ref List<double> RearPd, double SlaveRevseVoltage, double initialCurrent = 0, double FinalCurrent = 0)
        {
            throw new NotImplementedException();
        }

        public void LIVSweepWithSOAByVolt(SweepCurrentStruct StructConfig, ref List<double> CurrentData, ref List<double> VoltData, ref List<double> PdData, ref List<double> MpdData, ref List<double> EACurData, ref List<double> SOACurData, double EAVolt, double SOAVolt, double PdVolt, double MpdVolt, bool IsEAEnable = false)
        {
            throw new NotImplementedException();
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
                var a = DicSMU[Session1].Query(string.Format("print(node[{0}].smua." + bufferV + ".n)\n", new object[] { masterNode }));
                int count = Convert.ToInt32(Convert.ToDouble(a));
                if (count <= 0) return;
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

        public double LMTReverseVolt(string resourceName, double startV, double stepV, double rev_Bias_Max, double limitI, double rangeV, double vr_dc_lim, int delay, ref List<string> rawCurrent, ref List<string> rawVoltage)
        {
            double reverseVolt = 0;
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
                                    sb.Append("while startV >= revbiasmax do\t");//跳出循环条件3：加电目标值大于rev_Bias_Max 退出循环
                                    sb.Append("smua.source.levelv=startV\t");
                                    sb.Append("smua.source.output=smua.OUTPUT_ON\t");
                                    double time = (double)delay / 1000;
                                    sb.Append($"delay({time})\t");
                                    sb.Append("local ir, vbias = smua.measure.iv()\t");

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
                                    sb.Append("print(reversevolt)\")\t");
                                    string source = sb.ToString();
                                    string res = DicSMU[session].Query(source);

                                    double.TryParse(res, out reverseVolt);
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
                                    /*sbStrs.Append(string.Format("node[{0}].{1}.source.rangev= {2} \n", new object[] { node, channel, VoltRange }));

                                    DicSMU[session].Write(sbStrs.ToString());
                                    sbStrs = new StringBuilder();
                                    sbStrs.Append(string.Format("node[{0}].{1}.source.rangei= {2} \n", new object[] { node, channel, CurrentRange / 1000 }));*/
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
                                    DicSMU[session].Write(sb.ToString());
                                    sb = new StringBuilder();
                                    sb.Append($"node[1].smua.measure.nplc = 1 \n");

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

        }
    }
}
