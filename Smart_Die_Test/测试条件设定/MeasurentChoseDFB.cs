using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test.测试条件设定
{
    public partial class MeasurentChoseDFB : UserControl
    {
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public MeasurentChoseDFB()
        {
            InitializeComponent();
            //try
            //{
            //    comboBox2.DataBindings.Add("Enabled", GlobalTool.SysIni, "MutilSweepMode");
            //    comboBox3.DataBindings.Add("Enabled", GlobalTool.SysIni, "MutilSweepMode");
            //    comboBox26.DataBindings.Add("Enabled", GlobalTool.SysIni, "MutilSweepMode");

            //    comboBox5.DataBindings.Add("Enabled", GlobalTool.SysIni, "MutilSweepMode");
            //    comboBox6.DataBindings.Add("Enabled", GlobalTool.SysIni, "MutilSweepMode");

            //    comboBox8.DataBindings.Add("Enabled", GlobalTool.SysIni, "MutilSweepMode");
            //    comboBox9.DataBindings.Add("Enabled", GlobalTool.SysIni, "MutilSweepMode");
            //}
            //catch
            //{ }
        }
        public MeasSequenceParameter GetParamter()
        {
            try
            {
                MeasSequenceParameter tmp = new MeasSequenceParameter
                {
                    IfSweepEnable = comboBox1.Text,
                    IfSweepEnable2 = "OFF",
                    IfSweepEnable3 = "OFF",
                    IfSweepEnable4 = "OFF",

                    SpectrumWideEnable = comboBox12.Text,
                    Spectrum1Enable = comboBox13.Text,
                    Spectrum2Enable = comboBox14.Text,
                    Spectrum3Enable = comboBox15.Text,
                    Spectrum4Enable = comboBox16.Text,
                    Spectrum5Enable = comboBox17.Text,
                    EMLEnale = "OFF",
                    EMLEnale2 = "OFF",
                    EMLEnale3 = "OFF",
                    SOAEnale = "OFF",
                    SOAEnale2 = "OFF",
                    SOAEnale3 = "OFF",
                    FFP_V = "OFF",
                    FFP_H = "OFF",
                    SkipTestEnable = this.comboBox20.Text,

                    IpdrEAEnable = "OFF",
                    Ipdr2EAEnable = "OFF",
                    RSEAEnable = "OFF",
                    ROEAEnable = "OFF",
                    RO2EAEnable = "OFF",
                    SVfLDEnable = comboBox24.Text,

                    VfLDEnable = comboBox10.Text,
                    IrLDEnable = comboBox11.Text,

                };
                return tmp;
            }
            catch
            { }
            return new MeasSequenceParameter();
        }
        public void SetParamter(MeasSequenceParameter tmp)
        {
            try
            {
                comboBox1.Text = tmp.IfSweepEnable;
                comboBox12.Text = tmp.SpectrumWideEnable;
                comboBox13.Text = tmp.Spectrum1Enable;
                comboBox14.Text = tmp.Spectrum2Enable;
                comboBox15.Text = tmp.Spectrum3Enable;
                comboBox16.Text = tmp.Spectrum4Enable;
                comboBox17.Text = tmp.Spectrum5Enable;
                comboBox20.Text = tmp.SkipTestEnable;
                comboBox10.Text = tmp.VfLDEnable;
                comboBox11.Text = tmp.IrLDEnable;
                comboBox24.Text = tmp.SVfLDEnable;
            }
            catch
            { }
        }
    }
}
