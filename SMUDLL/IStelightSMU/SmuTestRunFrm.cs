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
using ZedGraph;

namespace IStelightSMU
{
    public partial class SmuTestRunFrm : Form
    {
        public SmuTestRunFrm(ISMU _Fun1, ISMU _Fun2)
        {
            RightSmu = _Fun1;
            LeftSmu = _Fun2;
            InitializeComponent();
        }

        public Dictionary<string, string> DevName = new Dictionary<string, string>();
        private GraphPane myPane;
        private cCurrentSourceSetting CurrentSourceSetting = new cCurrentSourceSetting();
        private cVoltSourceSetting VoltSourceSetting = new cVoltSourceSetting();
        private System.Threading.Thread ContinueReadCurrent;
        private System.Threading.Thread COntinueReadVolt;
        private bool IsStopThread = false;
        ISMU RightSmu;
        ISMU LeftSmu;

        private bool CycleTest = false;
        private void Form1_Load(object sender, EventArgs e)
        {
            DevName.Add("Dev1", "Right LD");
            DevName.Add("Dev2", "Right PD");
            DevName.Add("Dev3", "Right MPD");
            DevName.Add("Dev4", "Left LD");
            DevName.Add("Dev5", "Left PD");
            DevName.Add("Dev6", "Left MPD");
            DevName.Add("Dev7", "Right EA");
            DevName.Add("Dev8", "Left EA");
            DevName.Add("Dev9", "Right SOA");
            DevName.Add("Dev10", "Left SOA");

            myPane = this.zedGraphControl1.GraphPane;
            RightSmu?.InitialSMU();
            LeftSmu?.InitialSMU();

            ConfigCurrentSourceConfig();
            ConfigVolttSourceConfig();
            zedGraphControl1.GraphPane.CurveList.Clear();
            zedGraphControl1.GraphPane.Y2AxisList.Add("背向Power");
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;
            zedGraphControl1.GraphPane.Y2AxisList[1].IsVisible = true;
            zedGraphControl1.GraphPane.XAxis.Title.Text = "Current(mA)";

            zedGraphControl1.GraphPane.YAxis.Title.Text = "Voltage(V)";
            zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;

            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "正向Power(mW)";
            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.MinAuto = true;
            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.MaxAuto = true;


            zedGraphControl2.GraphPane.CurveList.Clear();
            zedGraphControl2.GraphPane.Y2AxisList.Add("背向Power");
            zedGraphControl2.GraphPane.Y2Axis.IsVisible = true;
            zedGraphControl2.GraphPane.Y2AxisList[1].IsVisible = true;
            zedGraphControl2.GraphPane.XAxis.Title.Text = "Voltage(V)";

            zedGraphControl2.GraphPane.YAxis.Title.Text = "Current(mA)";
            zedGraphControl2.GraphPane.YAxis.Scale.Min = 0;

            zedGraphControl2.GraphPane.Y2AxisList[0].Title.Text = "正向Power(mW)";
            zedGraphControl2.GraphPane.Y2AxisList[0].Scale.MinAuto = true;
            zedGraphControl2.GraphPane.Y2AxisList[0].Scale.MaxAuto = true;



            zedGraphControl3.GraphPane.CurveList.Clear();

            zedGraphControl3.GraphPane.XAxis.Title.Text = "Voltage(V)";

            zedGraphControl3.GraphPane.YAxis.Title.Text = "LDCurrent(mA)";
            zedGraphControl3.GraphPane.YAxis.Scale.Min = 0;

            zedGraphControl3.GraphPane.Y2AxisList[0].Title.Text = "EACurrent(mA)";
            zedGraphControl3.GraphPane.Y2AxisList[0].Scale.MinAuto = true;
            zedGraphControl3.GraphPane.Y2AxisList[0].Scale.MaxAuto = true;

            for (int i = 0; i < 10; i++)
            {
                resourceNameComboBox.Items.Add("Dev" + (i + 1).ToString());
                comboBox3.Items.Add("Dev" + (i + 1).ToString());
                comboBox4.Items.Add("Dev" + (i + 1).ToString());
                comboBox5.Items.Add("Dev" + (i + 1).ToString());
                comboBox7.Items.Add("Dev" + (i + 1).ToString());
                comboBox1.Items.Add("Dev" + (i + 1).ToString());
                comboBox6.Items.Add("Dev" + (i + 1).ToString());

            }
            comboBox1.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            comboBox4.SelectedIndex = 0;
            comboBox5.SelectedIndex = 0;
            comboBox7.SelectedIndex = 0;
            resourceNameComboBox.SelectedIndex = 0;
            RightSmu?.SMUCommonSetting();
            LeftSmu?.SMUCommonSetting();
        }
        public void Update_EAChart(string index, double[] Array_Current, double[] Array_Power, double[] Array_Voltage, double[] Array_RearPower)
        {
            try
            {
                this.Invoke(new MethodInvoker(() =>
                {
                    try
                    {
                        zedGraphControl2.GraphPane.CurveList.Clear();

                        zedGraphControl2.GraphPane.Title.Text = "EA- " + (index);
                        zedGraphControl2.GraphPane.AddCurve("Current", Array_Voltage, Array_Current, Color.DarkRed, ZedGraph.SymbolType.None);
                        zedGraphControl2.GraphPane.AddCurve("Power", Array_Voltage, Array_Power, Color.Yellow, ZedGraph.SymbolType.None);
                        zedGraphControl2.GraphPane.AddCurve("背向Power", Array_Voltage, Array_RearPower, Color.Black, ZedGraph.SymbolType.None);

                        zedGraphControl2.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl2.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl2.GraphPane.CurveList[2].YAxisIndex = 1; ;
                        zedGraphControl2.AxisChange();
                        zedGraphControl2.Invalidate();
                    }
                    catch (Exception ex)
                    {

                        throw new Exception("Show LIV Chart error_" + ex.Message);
                    }

                }));
            }
            catch (Exception ex)
            {

                throw new Exception("Show LIV Chart error_" + ex.Message);
            }


        }

        public void Update_Chart_1(string index, double[] Array_LDCurrentr, double[] Array_Voltage, double[] Array_EACurrent)
        {
            try
            {
                this.Invoke(new MethodInvoker(() =>
                {

                    try
                    {
                        zedGraphControl3.GraphPane.CurveList.Clear();

                        zedGraphControl3.GraphPane.Title.Text = "- " + (index);
                        zedGraphControl3.GraphPane.AddCurve("LDCurrent", Array_Voltage, Array_LDCurrentr, Color.DarkRed, ZedGraph.SymbolType.None);
                        zedGraphControl3.GraphPane.AddCurve("EACurrent", Array_Voltage, Array_EACurrent, Color.Yellow, ZedGraph.SymbolType.None);

                        zedGraphControl3.GraphPane.CurveList[1].IsY2Axis = true;

                        zedGraphControl3.AxisChange();
                        zedGraphControl3.Invalidate();
                    }
                    catch (Exception ex)
                    {

                        throw new Exception("Show LIV Chart error_" + ex.Message);
                    }

                }));
            }
            catch (Exception ex)
            {

                throw new Exception("Show LIV Chart error_" + ex.Message);
            }


        }


        public void Update_Chart(string index, double[] Array_Current, double[] Array_Power, double[] Array_Voltage, double[] Array_RearPower)
        {
            try
            {
                this.Invoke(new MethodInvoker(() =>
                {

                    try
                    {
                        zedGraphControl1.GraphPane.CurveList.Clear();

                        zedGraphControl1.GraphPane.Title.Text = "LIV- " + (index);
                        zedGraphControl1.GraphPane.AddCurve("Voltage", Array_Current, Array_Voltage, Color.Green, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("Power", Array_Current, Array_Power, Color.Red, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("背向Power", Array_Current, Array_RearPower, Color.Black, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 1; ;
                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                    }
                    catch (Exception ex)
                    {

                        throw new Exception("Show LIV Chart error_" + ex.Message);
                    }

                }));
            }
            catch (Exception ex)
            {

                throw new Exception("Show LIV Chart error_" + ex.Message);
            }


        }
        private void ConfigCurrentSourceConfig()
        {
            CurrentSourceSetting.SourceDelay = (double)sourceDelayNumeric.Value;
            CurrentSourceSetting.CurrentLev = (double)currentLevelNumeric.Value;
            CurrentSourceSetting.CurrentLevelRange = (double)currentLimitRangeNumeric.Value;
            CurrentSourceSetting.VoltLimit = (double)voltageLimitNumeric.Value;
            CurrentSourceSetting.VoltLimitRange = (double)voltageLimitRangeNumeric.Value;
        }
        private void ConfigVolttSourceConfig()
        {
            VoltSourceSetting.SourceDelay = (double)numericUpDown1.Value;
            VoltSourceSetting.VoltLev = (double)voltageLevelNumeric.Value;
            VoltSourceSetting.VoltLevelRange = (double)voltageLevelRangeNumeric.Value;
            VoltSourceSetting.CurrentLimit = (double)currentLimitNumeric.Value;
            VoltSourceSetting.CurrentLimitRange = (double)currentLimitRangeNumeric.Value;
        }



        void DisplayMeasurements(double voltage, double current, bool inCompliance)
        {
            voltageMeasurementsTextBox.Invoke(new Action(() => { this.voltageMeasurementsTextBox.Text = voltage.ToString("E"); }));
            currentMeasurementsTextBox.Invoke(new Action(() => { this.currentMeasurementsTextBox.Text = current.ToString("E"); }));
            inComplianceButtonLed.Invoke(new Action(() => { this.inComplianceButtonLed.BackColor = inCompliance ? Color.Red : SystemColors.Control; }));
        }
        void DisplayVoltMeasurements(double voltage, double current, bool inCompliance)
        {
            textBox2.Invoke(new Action(() => { this.textBox2.Text = voltage.ToString("E"); }));
            textBox3.Invoke(new Action(() => { this.textBox3.Text = current.ToString("E"); }));
            button2.Invoke(new Action(() => { this.button2.BackColor = inCompliance ? Color.Red : SystemColors.Control; }));

        }
        bool IsRightSMU(string ResourceName)
        {
            if (ResourceName.ToUpper() == "DEV1" ||
                ResourceName.ToUpper() == "DEV2" ||
                ResourceName.ToUpper() == "DEV3" ||
                ResourceName.ToUpper() == "DEV7" ||
                ResourceName.ToUpper() == "DEV9")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void startButton_Click(object sender, EventArgs e)
        {
            string resourcename = resourceNameComboBox.Text;
            var fun1 = IsRightSMU(resourcename) ? RightSmu : LeftSmu;
            try
            {
                double LevCurrent = (double)currentLevelNumeric.Value;
                double CurrentRange = (double)currentLevelRangeNumeric.Value;
                double VoltLimt = (double)voltageLimitNumeric.Value;
                double VoltRange = (double)voltageLimitRangeNumeric.Value;
                voltageMeasurementsTextBox.Text = fun1.MeasureVolt(resourcename, "0", LevCurrent, VoltLimt, CurrentRange, VoltRange).ToString();
                currentMeasurementsTextBox.Text = fun1.ReadNormalCurrent(resourcename).ToString();
            }
            catch (Exception ex)
            {
                //  ShowError(ex);
            }
            finally
            {
                fun1.SetOutputStatus(resourcename, 0);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string resourcename = resourceNameComboBox.Text;
            var fun1 = IsRightSMU(resourcename) ? RightSmu : LeftSmu;
            double LevCurrent = (double)currentLevelNumeric.Value;
            double CurrentRange = (double)currentLevelRangeNumeric.Value;
            double VoltLimt = (double)voltageLimitNumeric.Value;
            double VoltRange = (double)voltageLimitRangeNumeric.Value;
            try
            {

                voltageMeasurementsTextBox.Text = fun1.MeasureVolt(resourcename, "0", LevCurrent, VoltLimt, CurrentRange, VoltRange).ToString();
                currentMeasurementsTextBox.Text = fun1.ReadNormalCurrent(resourcename).ToString();
            }
            catch (Exception ex)
            {
                //  ShowError(ex);
            }
            finally
            {

            }
            COntinueReadVolt = new System.Threading.Thread(new System.Threading.ThreadStart(new Action(() =>
            {
                while (true)
                {
                    try
                    {
                        if (!IsStopThread) return;
                        Application.DoEvents();
                        System.Threading.Thread.Sleep(100);
                        this.Invoke(new Action(() =>
                        {
                            voltageMeasurementsTextBox.Text = fun1.ReadNormalVoltage(resourcename).ToString();
                            currentMeasurementsTextBox.Text = fun1.ReadNormalCurrent(resourcename).ToString();
                        }));

                    }
                    catch (Exception exception)
                    {
                        break;
                    }
                }
            })));
            IsStopThread = true;
            COntinueReadVolt.Start();
            button4.Enabled = false;
            button6.Enabled = true;

        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                COntinueReadVolt.Abort();
            }
            catch
            { }
            System.Threading.Thread.Sleep(500);
            var fun1 = IsRightSMU(resourceNameComboBox.Text) ? RightSmu : LeftSmu;
            fun1.SetOutputStatus(resourceNameComboBox.Text, 0);
            button6.Enabled = false;
            button4.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string resourcename = comboBox1.Text;
                var fun1 = IsRightSMU(resourcename) ? RightSmu : LeftSmu;
                double LevVolt = (double)voltageLevelNumeric.Value;
                double VoltRange = (double)voltageLevelRangeNumeric.Value;
                double CurrentLimt = (double)currentLimitNumeric.Value;
                double CurrentRange = (double)currentLimitRangeNumeric.Value;
                textBox3.Text = fun1.MeasureCurrent(resourcename, "0", LevVolt, CurrentLimt, VoltRange, CurrentRange).ToString();
                textBox2.Text = fun1.ReadNormalVoltage(resourcename).ToString();
            }
            catch (Exception ex)
            {
                //  ShowError(ex);
            }
            finally
            {

            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string resourcename = comboBox1.Text;
            var fun1 = IsRightSMU(resourcename) ? RightSmu : LeftSmu;
            double LevVolt = (double)voltageLevelNumeric.Value;
            double VoltRange = (double)voltageLevelRangeNumeric.Value;
            double CurrentLimt = (double)currentLimitNumeric.Value;
            double CurrentRange = (double)currentLimitRangeNumeric.Value;

            try
            {
                textBox3.Text = fun1.MeasureCurrent(resourcename, "0", LevVolt, CurrentLimt, VoltRange, CurrentRange).ToString();
                // textBox2.Text = fun1.MeasureCurrent(resourcename, "0", LevVolt, CurrentLimt, VoltRange).ToString();
                textBox2.Text = fun1.ReadNormalCurrent(resourcename).ToString();
            }
            catch (Exception ex)
            {
                //  ShowError(ex);
            }
            finally
            {

            }

            ContinueReadCurrent = new System.Threading.Thread(new System.Threading.ThreadStart(new Action(() =>
            {
                while (true)
                {
                    try
                    {
                        if (!IsStopThread) return;
                        Application.DoEvents();
                        System.Threading.Thread.Sleep(100);
                        this.Invoke(new Action(() =>
                        {
                            textBox2.Text = fun1.ReadNormalVoltage(resourcename).ToString();
                            textBox3.Text = fun1.ReadNormalCurrent(resourcename).ToString();
                        }));
                    }
                    catch (Exception exception)
                    {
                        break;
                    }
                }
            })));
            IsStopThread = true;
            ContinueReadCurrent.Start();
            button3.Enabled = false;
            button5.Enabled = true;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                ContinueReadCurrent.Abort();
            }
            catch
            { }
            System.Threading.Thread.Sleep(500);
            var fun1 = IsRightSMU(comboBox1.Text) ? RightSmu : LeftSmu;
            fun1.SetOutputStatus(comboBox1.Text, 0);
            button5.Enabled = false;
            button3.Enabled = true;
        }

        private void currentLevelNumeric_ValueChanged(object sender, EventArgs e)
        {

        }


        private bool isPulseTestR = false;
        List<double> RightPowerlst = new List<double>();
        List<double> RightCurrentlst = new List<double>();
        private void button7_Click(object sender, EventArgs e)
        {

            //if (isPulseTestR) return;

            //isPulseTestR = true;
            //button7.Enabled = false;
            //Task.Run(() =>
            //{
            //    while (isPulseTestR)
            //    {
            //        Thread.Sleep(3000);
            //        RightCurrentlst.Clear();
            //        RightPowerlst.Clear();
            //        // PulseStart3026P(address2, ref RightCurrentlst, ref RightPowerlst);
            //        SweepCurrentStruct tmp1 = new SweepCurrentStruct();
            //        fun1.StartPulseSweep(tmp1, ref RightCurrentlst, ref RightPowerlst, ref RightCurrentlst, ref RightCurrentlst);

            //    }
            //});

            //return;
            var fun1 = IsRightSMU(comboBox3.Text) ? RightSmu : LeftSmu;

            SweepCurrentStruct tmp = new SweepCurrentStruct();
            List<double> CurrentData = new List<double>();
            List<double> PdData = new List<double>();
            List<double> RearPdData = new List<double>();
            List<double> VoltData = new List<double>();
            List<double> EAData = new List<double>();
            double startCurrent = Convert.ToDouble(txtStartCurrent.Text);
            double EndCurrent = Convert.ToDouble(txtStopCurrent.Text);
            double StepCurrnt = Convert.ToDouble(txtStepCurrent.Text);
            tmp.MasterSessionName = comboBox3.Text;
            tmp.SlaverSessionName = comboBox4.Text;
            tmp.SecondSlaverSessionName = comboBox5.Text;
            tmp.ThirdSlaverSessionName = comboBox5.Text;


            tmp.StartCureent = startCurrent;
            tmp.StepCurrent = StepCurrnt;
            tmp.StopCurrent = EndCurrent;
            tmp.SourceDelay = (double)numericUpDown7.Value;
            tmp.SourceNPLC = (double)numericUpDown8.Value;
            tmp.MasterCurrentRange = (double)numericUpDown9.Value;
            tmp.MasterSensRange = (double)numericUpDown10.Value;

            tmp.Pd1SourceDelay = tmp.SourceDelay;
            tmp.Pd1NPLC = tmp.SourceNPLC;
            tmp.FrontPdRange = (double)numericUpDown11.Value;

            tmp.Pd2SourceDelay = tmp.SourceDelay;
            tmp.Pd2NPLC = tmp.SourceNPLC;
            tmp.RearPdRange = (double)numericUpDown12.Value;
            tmp.CurLimit = Convert.ToDouble(Convert.ToInt32(numericUpDown14.Value) * 1.0 / 1000);

            tmp.PulseOnTime = (double)numericUpDown20.Value;
            tmp.PulseOffTime = (double)numericUpDown19.Value;
            tmp.IsList = false;
            tmp.IsLMT = true;

            fun1.IsDryRun = false;
            List<double> CurrentData1 = new List<double>();
            List<double> CurrentData2 = new List<double>();


            tmp.TestCount = 25;
            tmp.OCR = "";
            fun1.LIVSweepWithEA_Pulse(tmp, ref CurrentData, ref PdData, ref VoltData, ref RearPdData, ref EAData, 0, 0, 0, true, true, 0);


            return;
            if (comboBox2.Text == "CW")
            {
                fun1.StartDCSweep(tmp, ref CurrentData, ref PdData, ref VoltData, ref RearPdData, 0, (double)numericUpDown13.Value);
                VoltData = VoltData.ToArray().Select(x => (x / 1000)).ToList();
            }
            else
            {
                if (comboBox2.Text != "Step")
                {
                    fun1.StartPulseSweep(tmp, ref CurrentData, ref PdData, ref VoltData, ref RearPdData);
                    VoltData = VoltData.ToArray().Select(x => (x / 1000)).ToList();
                }
                else
                {
                    fun1.StartDCStepSweep(tmp, ref CurrentData, ref PdData, ref VoltData, ref RearPdData, 0);
                    VoltData = VoltData.ToArray().Select(x => (x / 1000)).ToList();

                }
            }
            fun1.SetOutputStatus(comboBox3.Text, 0);
            fun1.SetOutputStatus(comboBox4.Text, 0);
            fun1.SetOutputStatus(comboBox5.Text, 0);

            double pdseed = Convert.ToDouble(textBox4.Text);
            PdData.ToArray().Select(x => (x / pdseed + 0)).ToList();
            Update_Chart("", CurrentData.ToArray(), PdData.ToArray(), VoltData.ToArray(), RearPdData.ToArray());

        }

        private void button8_Click(object sender, EventArgs e)
        {
            var fun1 = IsRightSMU(comboBox6.Text) ? RightSmu : LeftSmu;

            fun1.StartPluseLd(comboBox6.Text, "0", (double)numericUpDown3.Value, 3, (double)numericUpDown6.Value, (double)numericUpDown5.Value, (int)numericUpDown4.Value);
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            var fun1 = IsRightSMU(comboBox6.Text) ? RightSmu : LeftSmu;

            fun1.EndPulseLd(comboBox6.Text);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            button7.Enabled = true;
            isPulseTestR = false;
            var fun1 = IsRightSMU(comboBox6.Text) ? RightSmu : LeftSmu;


            FrmSMUConfiguration frm = new FrmSMUConfiguration(fun1);
            frm.ShowDialog();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            CycleTest = false;
        }

        private void SmuTestRunFrm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                var fun1 = IsRightSMU(resourceNameComboBox.Text) ? RightSmu : LeftSmu;

                button6.PerformClick();
                button5.PerformClick();
                IsStopThread = false;
                if (ContinueReadCurrent != null)
                    ContinueReadCurrent.Abort();
                if (COntinueReadVolt != null)
                    COntinueReadVolt.Abort();
                fun1.SetOutputStatus(resourceNameComboBox.Text, 0);
                fun1.SetOutputStatus(comboBox1.Text, 0);
            }
            catch (Exception exception)
            {

            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            button6.PerformClick();
            System.Threading.Thread.Sleep(300);
            var offset = decimal.Parse(textBox_offset.Text);
            currentLevelNumeric.Value = currentLevelNumeric.Value + offset;
            Application.DoEvents();
            button4.PerformClick();
        }

        private void resourceNameComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                label33.Text = DevName[resourceNameComboBox.Text];
            }
            catch
            { }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                label32.Text = DevName[comboBox1.Text];
            }
            catch
            { }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                label37.Text = DevName[comboBox3.Text];
            }
            catch
            { }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                label38.Text = DevName[comboBox4.Text];
            }
            catch
            { }
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                label39.Text = DevName[comboBox5.Text];
            }
            catch
            { }
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                label40.Text = DevName[comboBox6.Text];
            }
            catch
            { }
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            var fun1 = IsRightSMU(comboBox3.Text) ? RightSmu : LeftSmu;

            SweepCurrentStruct tmp = new SweepCurrentStruct();
            List<double> CurrentData = new List<double>();
            List<double> PdData = new List<double>();
            List<double> RearPdData = new List<double>();
            List<double> VoltData = new List<double>();
            double startCurrent = Convert.ToDouble(txtStartCurrent.Text);
            double EndCurrent = Convert.ToDouble(txtStopCurrent.Text);
            double StepCurrnt = Convert.ToDouble(txtStepCurrent.Text);
            tmp.MasterSessionName = comboBox3.Text;
            tmp.SlaverSessionName = comboBox4.Text;
            tmp.SecondSlaverSessionName = comboBox5.Text;

            tmp.StartCureent = startCurrent;
            tmp.StepCurrent = StepCurrnt;
            tmp.StopCurrent = EndCurrent;
            tmp.SourceDelay = (double)numericUpDown7.Value;
            tmp.SourceNPLC = (double)numericUpDown8.Value;
            tmp.MasterCurrentRange = (double)numericUpDown9.Value;
            tmp.MasterSensRange = (double)numericUpDown10.Value;

            tmp.Pd1SourceDelay = tmp.SourceDelay;
            tmp.Pd1NPLC = tmp.SourceNPLC;
            tmp.FrontPdRange = (double)numericUpDown11.Value;

            tmp.Pd2SourceDelay = tmp.SourceDelay;
            tmp.Pd2NPLC = tmp.SourceNPLC;
            tmp.RearPdRange = (double)numericUpDown12.Value;


            tmp.PulseOnTime = (double)numericUpDown20.Value; ;
            tmp.PulseOffTime = (double)numericUpDown19.Value; ;

            fun1.IsDryRun = false;
            fun1.EASweepWithMpd(tmp, ref CurrentData, ref VoltData, ref PdData, ref RearPdData, 0);


            fun1.SetOutputStatus(comboBox3.Text, 0);
            fun1.SetOutputStatus(comboBox4.Text, 0);
            fun1.SetOutputStatus(comboBox5.Text, 0);

            double pdseed = Convert.ToDouble(textBox4.Text);
            PdData.ToArray().Select(x => (x / pdseed + 0)).ToList();
            Update_EAChart("", CurrentData.ToArray(), PdData.ToArray(), VoltData.ToArray(), RearPdData.ToArray());

        }

        private void button13_Click(object sender, EventArgs e)
        {
            var fun1 = IsRightSMU(comboBox3.Text) ? RightSmu : LeftSmu;

            SweepCurrentStruct tmp = new SweepCurrentStruct();
            List<double> CurrentData = new List<double>();
            List<double> PdData = new List<double>();
            List<double> RearPdData = new List<double>();
            List<double> VoltData = new List<double>();
            double startCurrent = Convert.ToDouble(txtStartCurrent.Text);
            double EndCurrent = Convert.ToDouble(txtStopCurrent.Text);
            double StepCurrnt = Convert.ToDouble(txtStepCurrent.Text);
            tmp.MasterSessionName = comboBox3.Text;
            tmp.SlaverSessionName = comboBox4.Text;
            tmp.SecondSlaverSessionName = comboBox5.Text;

            tmp.StartCureent = startCurrent;
            tmp.StepCurrent = StepCurrnt;
            tmp.StopCurrent = EndCurrent;
            tmp.SourceDelay = (double)numericUpDown7.Value;
            tmp.SourceNPLC = (double)numericUpDown8.Value;
            tmp.MasterCurrentRange = (double)numericUpDown9.Value;
            tmp.MasterSensRange = (double)numericUpDown10.Value;

            tmp.Pd1SourceDelay = tmp.SourceDelay;
            tmp.Pd1NPLC = tmp.SourceNPLC;
            tmp.FrontPdRange = (double)numericUpDown11.Value;
            tmp.ThirdSlaverSensRange = 1;
            tmp.Pd2SourceDelay = tmp.SourceDelay;
            tmp.Pd2NPLC = tmp.SourceNPLC;
            tmp.RearPdRange = (double)numericUpDown12.Value;


            tmp.PulseOnTime = (double)numericUpDown20.Value; ;
            tmp.PulseOffTime = (double)numericUpDown19.Value; ;

            fun1.IsDryRun = false;
            List<double> LDVoltData = new List<double>();
            List<double> LDCurrenttData = new List<double>();
            List<double> EAVoltData = new List<double>();
            List<double> EACurrenttData = new List<double>();
            fun1.MutilChannelVoltSweep(tmp, ref LDCurrenttData, ref LDVoltData, ref EACurrenttData, ref EAVoltData, "");
            Update_Chart_1("", LDCurrenttData.ToArray(), LDVoltData.ToArray(), EACurrenttData.ToArray());
        }

        private void button14_Click(object sender, EventArgs e)
        {
            var fun1 = IsRightSMU(comboBox3.Text) ? RightSmu : LeftSmu;

            SweepCurrentStruct tmp = new SweepCurrentStruct();
            List<double> CurrentData = new List<double>();
            List<double> PdData = new List<double>();
            List<double> RearPdData = new List<double>();
            List<double> VoltData = new List<double>();
            double startCurrent = Convert.ToDouble(txtStartCurrent.Text);
            double EndCurrent = Convert.ToDouble(txtStopCurrent.Text);
            double StepCurrnt = Convert.ToDouble(txtStepCurrent.Text);
            tmp.MasterSessionName = comboBox3.Text;
            tmp.SlaverSessionName = comboBox4.Text;
            tmp.SecondSlaverSessionName = comboBox5.Text;
            tmp.ThirdSlaverSessionName = comboBox5.Text;


            tmp.StartCureent = startCurrent;
            tmp.StepCurrent = StepCurrnt;
            tmp.StopCurrent = EndCurrent;
            tmp.SourceDelay = (double)numericUpDown7.Value;
            tmp.SourceNPLC = (double)numericUpDown8.Value;
            tmp.MasterCurrentRange = (double)numericUpDown9.Value;
            tmp.MasterSensRange = (double)numericUpDown10.Value;

            tmp.Pd1SourceDelay = tmp.SourceDelay;
            tmp.Pd1NPLC = tmp.SourceNPLC;
            tmp.FrontPdRange = (double)numericUpDown11.Value;

            tmp.Pd2SourceDelay = tmp.SourceDelay;
            tmp.Pd2NPLC = tmp.SourceNPLC;
            tmp.RearPdRange = (double)numericUpDown12.Value;


            tmp.PulseOnTime = (double)numericUpDown20.Value;
            tmp.PulseOffTime = (double)numericUpDown19.Value;
            tmp.CurLimit = Convert.ToDouble(Convert.ToInt32(numericUpDown14.Value) * 1.0 / 1000);
            fun1.IsDryRun = false;
            List<double> CurrentData1 = new List<double>();
            List<double> CurrentData2 = new List<double>();
            List<double> CurrentData3 = new List<double>();


            if (comboBox2.Text == "CW")
            {
                fun1.LIVSweepWithCurLimit(tmp, ref CurrentData, ref VoltData, ref PdData, ref RearPdData, ref CurrentData3, 0, 0, 0);

                VoltData = VoltData.ToArray().Select(x => (x / 1000)).ToList();
                fun1.SetOutputStatus(comboBox3.Text, 0);
                fun1.SetOutputStatus(comboBox4.Text, 0);
                fun1.SetOutputStatus(comboBox5.Text, 0);

                double pdseed = Convert.ToDouble(textBox4.Text);
                PdData.ToArray().Select(x => (x / pdseed + 0)).ToList();
                Update_Chart("", CurrentData.ToArray(), PdData.ToArray(), VoltData.ToArray(), RearPdData.ToArray());
            }

            else if (comboBox2.Text == "Puls")
            {
                fun1.LIVSweepWithCurLimit_Pulse(tmp, ref CurrentData, ref VoltData, ref PdData, ref RearPdData, ref CurrentData3, 0, 0, 0);
                VoltData = VoltData.ToArray().Select(x => (x / 1000)).ToList();
                fun1.SetOutputStatus(comboBox3.Text, 0);
                fun1.SetOutputStatus(comboBox4.Text, 0);
                fun1.SetOutputStatus(comboBox5.Text, 0);

                double pdseed = Convert.ToDouble(textBox4.Text);
                PdData.ToArray().Select(x => (x / pdseed + 0)).ToList();
                Update_Chart("", CurrentData.ToArray(), PdData.ToArray(), VoltData.ToArray(), RearPdData.ToArray());
            }


        }

        private void button15_Click(object sender, EventArgs e)
        {
            var fun1 = IsRightSMU(comboBox3.Text) ? RightSmu : LeftSmu;

            SweepCurrentStruct tmp = new SweepCurrentStruct();
            List<double> CurrentData = new List<double>();
            List<double> PdData = new List<double>();
            List<double> RearPdData = new List<double>();
            List<double> VoltData = new List<double>();
            double startCurrent = Convert.ToDouble(txtStartCurrent.Text);
            double EndCurrent = Convert.ToDouble(txtStopCurrent.Text);
            double StepCurrnt = Convert.ToDouble(txtStepCurrent.Text);
            tmp.MasterSessionName = comboBox3.Text;
            tmp.SlaverSessionName = comboBox4.Text;
            tmp.SecondSlaverSessionName = comboBox5.Text;
            tmp.ThirdSlaverSessionName = comboBox7.Text;

            tmp.StartCureent = startCurrent;
            tmp.StepCurrent = StepCurrnt;
            tmp.StopCurrent = EndCurrent;
            tmp.SourceDelay = (double)numericUpDown7.Value;
            tmp.SourceNPLC = (double)numericUpDown8.Value;
            tmp.MasterCurrentRange = (double)numericUpDown9.Value;
            tmp.MasterSensRange = (double)numericUpDown10.Value;

            tmp.Pd1SourceDelay = tmp.SourceDelay;
            tmp.Pd1NPLC = tmp.SourceNPLC;
            tmp.FrontPdRange = (double)numericUpDown11.Value;

            tmp.Pd2SourceDelay = tmp.SourceDelay;
            tmp.Pd2NPLC = tmp.SourceNPLC;
            tmp.RearPdRange = (double)numericUpDown12.Value;

            tmp.PulseOnTime = (double)numericUpDown20.Value; ;
            tmp.PulseOffTime = (double)numericUpDown19.Value; ;
            double LDCur = (double)currentLevelNumeric.Value;
            fun1.IsDryRun = false;
            List<double> LDCurData = new List<double>();
            fun1.EASweepWithLD(tmp, ref CurrentData, ref VoltData, ref PdData, ref RearPdData, ref LDCurData, LDCur, 0, 0);


            fun1.SetOutputStatus(comboBox3.Text, 0);
            fun1.SetOutputStatus(comboBox4.Text, 0);
            fun1.SetOutputStatus(comboBox5.Text, 0);

            double pdseed = Convert.ToDouble(textBox4.Text);
            PdData.ToArray().Select(x => (x / pdseed + 0)).ToList();
            Update_EAChart("", CurrentData.ToArray(), PdData.ToArray(), VoltData.ToArray(), RearPdData.ToArray());
        }

        private void button16_Click(object sender, EventArgs e)
        {
            var fun1 = IsRightSMU(comboBox3.Text) ? RightSmu : LeftSmu;

            SweepCurrentStruct tmp = new SweepCurrentStruct();
            List<double> CurrentData = new List<double>();
            List<double> PdData = new List<double>();
            List<double> RearPdData = new List<double>();
            List<double> VoltData = new List<double>();
            double startCurrent = Convert.ToDouble(txtStartCurrent.Text);
            double EndCurrent = Convert.ToDouble(txtStopCurrent.Text);
            double StepCurrnt = Convert.ToDouble(txtStepCurrent.Text);
            tmp.MasterSessionName = comboBox3.Text;
            tmp.SlaverSessionName = comboBox4.Text;
            tmp.SecondSlaverSessionName = comboBox5.Text;
            tmp.ThirdSlaverSessionName = comboBox7.Text;

            tmp.StartCureent = startCurrent;
            tmp.StepCurrent = StepCurrnt;
            tmp.StopCurrent = EndCurrent;
            tmp.SourceDelay = (double)numericUpDown7.Value;
            tmp.SourceNPLC = (double)numericUpDown8.Value;
            tmp.MasterCurrentRange = (double)numericUpDown9.Value;
            tmp.MasterSensRange = (double)numericUpDown10.Value;

            tmp.Pd1SourceDelay = tmp.SourceDelay;
            tmp.Pd1NPLC = tmp.SourceNPLC;
            tmp.FrontPdRange = (double)numericUpDown11.Value;

            tmp.Pd2SourceDelay = tmp.SourceDelay;
            tmp.Pd2NPLC = tmp.SourceNPLC;
            tmp.RearPdRange = (double)numericUpDown12.Value;

            tmp.PulseOnTime = (double)numericUpDown20.Value;
            tmp.PulseOffTime = (double)numericUpDown19.Value;
            double LDCur = (double)currentLevelNumeric.Value;
            fun1.IsDryRun = false;
            List<double> LDCurData = new List<double>();
            List<double> MCurData = new List<double>();
            fun1.SOASweepWithAll(tmp, ref CurrentData, ref VoltData, ref PdData, ref RearPdData, LDCur, 0, 0, 0);


            fun1.SetOutputStatus(comboBox3.Text, 0);
            fun1.SetOutputStatus(comboBox4.Text, 0);
            fun1.SetOutputStatus(comboBox5.Text, 0);

            double pdseed = Convert.ToDouble(textBox4.Text);
            PdData.ToArray().Select(x => (x / pdseed + 0)).ToList();
            Update_EAChart("", CurrentData.ToArray(), PdData.ToArray(), VoltData.ToArray(), RearPdData.ToArray());
        }
    }
}
