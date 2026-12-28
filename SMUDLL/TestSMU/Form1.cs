using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Smart_Die_Test;


namespace TestSMU
{

    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        TestPlanParmeter CurrentTestPlanParameter = null;

        IStelightSMU.ISMU Smu = new SMUController.cSMU2600_Trig3022();

        private void Form1_Load(object sender, EventArgs e)
        {
            Smu.InitialSMU();
            //IStelightSMU.SmuTestRunFrm frm = new IStelightSMU.SmuTestRunFrm(Smu, Smu);
            //frm.ShowDialog();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Smu.CloseSMU();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.InitialDirectory = @"C:\LIV\Config\TestPlanEML\8391046201";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    this.label3.Text = openFileDialog1.FileName;

                    if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref CurrentTestPlanParameter, openFileDialog1.FileName))
                    {
                        label3.Text = openFileDialog1.FileName;
                        MessageBox.Show("载入成功！");
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }

        }

        private bool stop = true;
        private void startButton_Click(object sender, EventArgs e)
        {
            if (CurrentTestPlanParameter == null)
            {
                MessageBox.Show("测试计划为空！");
                return;
            }
            try
            {
                startButton.Enabled = false;
                Task.Run(() =>
                {
                    this.Invoke(new Action(() =>
                               {
                                   string LDDev = "Dev1";
                                   string PdDev = "Dev2";
                                   stop = false;
                                   txtLog.AppendText(string.Format("测试开始 \r\n", new object[] { }));
                                   int Count = Convert.ToInt32(channelNameTextBox.Text);
                                   for (int k = 0; k < Count; k++)
                                   {
                                       if (stop) break;
                                       txtLog.Clear();
                                       Application.DoEvents();
                                       txtLog.AppendText(string.Format("【第{0}次循环】 \r\n", new object[] { k + 1 }));
                                       txtLog.AppendText(string.Format("【单点加电】开始 \r\n", new object[] { }));
                                       Smu.StartLd(LDDev, "", CurrentTestPlanParameter.RightEA.LDCurrent, 3, 1000);
                                       Thread.Sleep(50);
                                       double ReadCur = Smu.ReadNormalCurrent(LDDev) * 1000;
                                       txtLog.AppendText(string.Format("【单点加电】电流值：{0} mA  读取值：{1}mA  \r\n", new object[] { CurrentTestPlanParameter.RightEA.LDCurrent, ReadCur }));
                                       Thread.Sleep(300);
                                       Smu.SetOutputStatus(LDDev, 0);
                                       txtLog.AppendText(string.Format("【第一次扫描】开始 \r\n", new object[] { }));
                                       var LIVPara = CurrentTestPlanParameter.RightKink_ConTrastLIVSweep;
                                       IStelightSMU.SweepCurrentStruct TmpStruct = new IStelightSMU.SweepCurrentStruct
                                       {
                                           Pd1NPLC = LIVPara.NPLC,
                                           Pd2NPLC = LIVPara.NPLC,
                                           SourceNPLC = LIVPara.NPLC,
                                           SourceDelay = LIVPara.SourceDelay,
                                           Pd2SourceDelay = LIVPara.SourceDelay,
                                           Pd1SourceDelay = LIVPara.SourceDelay,
                                           PulseOffTime = LIVPara.PulseOffTime,
                                           PulseOnTime = LIVPara.PulseOnTime,
                                           MasterSessionName = LDDev,
                                           SlaverSessionName = PdDev,
                                           StartCureent = LIVPara.IfStart,
                                           StepCurrent = LIVPara.IfStep,
                                           StopCurrent = LIVPara.IfStop,
                                           FrontPdRange = LIVPara.PoRange,
                                           RearPdRange = LIVPara.RPoRange,
                                           MasterCurrentRange = LIVPara.IfRange,
                                           MasterSensRange = 10,
                                           IsList = LIVPara.IsList,
                                           ListPath = LIVPara.ListFilePath
                                       };
                                       List<double> Currentlst = new List<double>();
                                       List<double> Powerlst = new List<double>();
                                       List<double> Voltlst = new List<double>();
                                       List<double> RearPowerlst = new List<double>();
                                       Smu.StartDCSweepSingle(TmpStruct, ref Currentlst, ref Powerlst, ref Voltlst, ref RearPowerlst, LIVPara.PdRevseVotage);

                                       Smu.SetOutputStatus(LDDev, 0);
                                       Smu.SetOutputStatus(PdDev, 0);
                                       if (Currentlst.Count > 0)
                                       {
                                           txtLog.AppendText(string.Format("【第一次扫描】开始，电流区间【{0}，{1}】 \r\n", new object[] { Currentlst.Min(), Currentlst.Max() }));
                                       }
                                       txtLog.AppendText(string.Format("【第二次扫描】开始 \r\n", new object[] { }));
                                       Currentlst = new List<double>();
                                       Powerlst = new List<double>();
                                       Voltlst = new List<double>();
                                       RearPowerlst = new List<double>();
                                       LIVPara = CurrentTestPlanParameter.RightLIVSweep;
                                       TmpStruct = new IStelightSMU.SweepCurrentStruct
                                       {
                                           Pd1NPLC = LIVPara.NPLC,
                                           Pd2NPLC = LIVPara.NPLC,
                                           SourceNPLC = LIVPara.NPLC,
                                           SourceDelay = LIVPara.SourceDelay,
                                           Pd2SourceDelay = LIVPara.SourceDelay,
                                           Pd1SourceDelay = LIVPara.SourceDelay,
                                           PulseOffTime = LIVPara.PulseOffTime,
                                           PulseOnTime = LIVPara.PulseOnTime,
                                           MasterSessionName = LDDev,
                                           SlaverSessionName = PdDev,
                                           StartCureent = LIVPara.IfStart,
                                           StepCurrent = LIVPara.IfStep,
                                           StopCurrent = LIVPara.IfStop,
                                           FrontPdRange = LIVPara.PoRange,
                                           RearPdRange = LIVPara.RPoRange,
                                           MasterCurrentRange = LIVPara.IfRange,
                                           MasterSensRange = 10,
                                           IsList = LIVPara.IsList,
                                           ListPath = LIVPara.ListFilePath
                                       };

                                       Smu.IsDryRun = false;
                                       Smu.StartDCSweepSingle(TmpStruct, ref Currentlst, ref Powerlst, ref Voltlst, ref RearPowerlst, LIVPara.PdRevseVotage);
                                       if (Currentlst.Count > 0)
                                       {
                                           txtLog.AppendText(string.Format("【第二次扫描】结束，电流区间【{0}，{1}】 \r\n", new object[] { Currentlst.Min(), Currentlst.Max() }));
                                       }

                                       Smu.SetOutputStatus(LDDev, 0);
                                       Smu.SetOutputStatus(PdDev, 0);
                                       txtLog.AppendText(string.Format("【光谱 】开始 \r\n", new object[] { }));
                                       List<SpectrumParameter> TmpSpectrumParameter = CurrentTestPlanParameter.RightSpectrumParameter;
                                       MeasSequenceParameter TmpMeasSequence = CurrentTestPlanParameter.RightStageMeasSequence;
                                       List<bool> IsSpectrumEnable = new List<bool>();
                                       for (int i = 0; i < TmpSpectrumParameter.Count; i++)
                                       {
                                           string SpectrumEnable = "OFF";
                                           switch (i)
                                           {
                                               case 0:
                                                   {
                                                       SpectrumEnable = TmpMeasSequence.Spectrum1Enable;
                                                       break;
                                                   }
                                               case 1:
                                                   {
                                                       SpectrumEnable = TmpMeasSequence.Spectrum2Enable;
                                                       break;
                                                   }
                                               case 2:
                                                   {
                                                       SpectrumEnable = TmpMeasSequence.Spectrum3Enable;
                                                       break;
                                                   }
                                               case 3:
                                                   {
                                                       SpectrumEnable = TmpMeasSequence.Spectrum4Enable;
                                                       break;
                                                   }
                                               case 4:
                                                   {
                                                       SpectrumEnable = TmpMeasSequence.Spectrum5Enable;
                                                       break;
                                                   }
                                               case 5:
                                                   {
                                                       SpectrumEnable = TmpMeasSequence.Spectrum6Enable;
                                                       break;
                                                   }
                                               case 6:
                                                   {
                                                       SpectrumEnable = TmpMeasSequence.Spectrum7Enable;
                                                       break;
                                                   }
                                               case 7:
                                                   {
                                                       SpectrumEnable = TmpMeasSequence.Spectrum8Enable;
                                                       break;
                                                   }
                                           }
                                           IsSpectrumEnable.Add(SpectrumEnable == "ON" ? true : false);
                                           if (SpectrumEnable.ToUpper() == "ON")
                                           {
                                               double BaisCurrent = TmpSpectrumParameter[i].IthBValue;
                                               Smu.StartLd(LDDev, "", BaisCurrent, 3, 1000);
                                               Thread.Sleep(50);
                                               double ReadCur1 = Smu.ReadNormalCurrent(LDDev) * 1000;
                                               txtLog.AppendText(string.Format("【单点加电】电流值：{0} mA  读取值：{1}mA \r\n", new object[] { BaisCurrent, ReadCur1 }));
                                               Thread.Sleep(500);
                                           }
                                       }
                                       Smu.EndLd(LDDev);
                                   }
                                   txtLog.AppendText(string.Format("测试完成 \r\n", new object[] { }));
                                   startButton.Enabled = true;

                               }));
                });
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            stop = true;
        }
    }
}
