using IStelightSMU;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class Spectrum : UserControl
    {
        public Spectrum()
        {
            InitializeComponent();
            // label1.Text = this.Tag.ToString();
            label1.Text = lbText;
            comboBox1.SelectedIndex = 0;
            comboBox6.SelectedIndex = 0;
            comboBox7.SelectedIndex = 0;
        }
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public SpectrumParameter GetParameter()
        {
            try
            {
                SpectrumParameter tmp = new SpectrumParameter();
                tmp.LDDriveSel = comboBox1.Text;
                tmp.FixPower = Convert.ToDouble(textBox1.Text);
                tmp.IthKValue = Convert.ToDouble(textBox2.Text);
                tmp.IthBValue = Convert.ToDouble(textBox3.Text);
                tmp.LDDriverMode = comboBox5.Text;
                tmp.PulseOnTime = Convert.ToDouble(textBox5.Text);
                tmp.PulseOffTime = Convert.ToDouble(textBox6.Text);
                tmp.CenterWL = Convert.ToDouble(textBox7.Text);
                tmp.Span = Convert.ToDouble(textBox8.Text);
                tmp.RefLevel = Convert.ToDouble(textBox9.Text);
                tmp.Resolution = Convert.ToDouble(textBox10.Text);
                tmp.Sensitivity = comboBox7.Text;
                tmp.SweepPoints = Convert.ToDouble(textBox12.Text);
                tmp.AverageTimes = (textBox13.Text);
                tmp.SweepSpeed = textBox14.Text;


                //tmp.ModeDiff = Convert.ToDouble(textBox21.Text);
                tmp.SMSRMode = comboBox6.Text;
                //tmp.SMSRMask = Convert.ToDouble(textBox23.Text);

                tmp.EAEnable = comboBox4.Text;
                tmp.EAVoltage = Convert.ToDouble(textBox26.Text);
                tmp.FPMode = comboBox_FPMode.Text;

                tmp.SOACurrent = Convert.ToDouble(textBox28.Text);
                tmp.SOAEnable = comboBox3.Text;
                tmp.SOASourceType = comboBox2.Text;
                tmp.SMSRMask = Convert.ToDouble(textBox_SmsrMask.Text);

                tmp.NeedCalRang = comboBox8.Text;

                tmp.DelayTime = Convert.ToInt32(textBox_DelayTime.Text);
                tmp.DelayTime2 = Convert.ToInt32(textBox_DelayTime2.Text);
                //tmp.SMSRMDiff = Convert.ToDouble(textBox24.Text);
                //tmp.Env_Mode = textBox15.Text;
                //tmp.RMS_Mode = textBox16.Text;
                //tmp.Threshold_Mode = textBox17.Text;

                //tmp.ThreshValue = Convert.ToDouble(textBox19.Text);
                //tmp.ModeFit = textBox18.Text;
                tmp.IsForRaman = cbxForRaman.Checked;
                tmp.Raman = _raman;
                return tmp;
            }
            catch
            {
            }
            return new SpectrumParameter();
        }
        private RamanOSAParameter _raman = new RamanOSAParameter();

        public void SetParameter(SpectrumParameter tmp)
        {
            try
            {
                comboBox1.Text = tmp.LDDriveSel;
                textBox1.Text = tmp.FixPower.ToString();
                textBox2.Text = tmp.IthKValue.ToString();
                textBox3.Text = tmp.IthBValue.ToString();
                comboBox5.Text = tmp.LDDriverMode.ToString();
                textBox5.Text = tmp.PulseOnTime.ToString();
                textBox6.Text = tmp.PulseOffTime.ToString();
                textBox7.Text = tmp.CenterWL.ToString();
                textBox8.Text = tmp.Span.ToString();
                textBox9.Text = tmp.RefLevel.ToString();
                textBox10.Text = tmp.Resolution.ToString();
                comboBox7.Text = tmp.Sensitivity.ToString();
                textBox12.Text = tmp.SweepPoints.ToString();
                textBox13.Text = tmp.AverageTimes.ToString();
                textBox14.Text = tmp.SweepSpeed.ToString();

                //textBox21.Text = tmp.ModeDiff.ToString();
                comboBox6.Text = tmp.SMSRMode.ToString();
                //textBox23.Text = tmp.SMSRMask.ToString();

                comboBox4.Text = tmp.EAEnable;
                textBox26.Text = tmp.EAVoltage.ToString();
                comboBox_FPMode.Text = tmp.FPMode;

                textBox28.Text = tmp.SOACurrent.ToString();
                comboBox3.Text = tmp.SOAEnable;
                comboBox2.Text = tmp.SOASourceType;
                textBox_SmsrMask.Text = tmp.SMSRMask.ToString();

                textBox_DelayTime.Text = tmp.DelayTime.ToString();
                textBox_DelayTime2.Text = tmp.DelayTime2.ToString();

                //textBox24.Text = tmp.SMSRMDiff.ToString();
                //textBox15.Text = tmp.Env_Mode;
                //textBox16.Text = tmp.RMS_Mode;
                //textBox17.Text = tmp.Threshold_Mode;
                //textBox18.Text= tmp.ModeFit  ;
                //textBox19.Text = tmp.ThreshValue.ToString();

                comboBox8.Text = tmp.NeedCalRang;
                cbxForRaman.Checked = tmp.IsForRaman;
                _raman = tmp.Raman;

            }
            catch
            {
            }

        }

        private void doubleCheck_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                double value = 0;
                TextBox txt = sender as TextBox;
                if (!double.TryParse(txt.Text, out value))
                {
                    MyMessageBox.Show(string.Format("数值输入异常 【{0}】，请重新输入！", new object[] { txt.Text }));
                    e.Cancel = true;
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnSettingForRaman_Click(object sender, EventArgs e)
        {
            OSAForRaman.Instance.SetParam(_raman);
            OSAForRaman.Instance.ShowDialog();
            _raman = OSAForRaman.Instance.GetParam();
        }
    }
}
