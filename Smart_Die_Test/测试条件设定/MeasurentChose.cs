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
    public partial class MeasurentChose : UserControl
    {
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public MeasurentChose()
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
                    IfSweepEnable = cbx_IfSweepEnable.Text,
                    IfSweepEnable2 = comboBox2.Text,
                    IfSweepEnable3 = comboBox3.Text,
                    IfSweepEnable4 = comboBox26.Text,

                    VfSweepEnable = cbx_VfSweepEnable.Text,

                    SpectrumWideEnable = comboBox12.Text,
                    Spectrum1Enable = cbx_OSA1Enable.Text,
                    Spectrum2Enable = cbx_OSA2Enable.Text,
                    Spectrum3Enable = cbx_OSA3Enable.Text,
                    Spectrum4Enable = cbx_OSA4Enable.Text,
                    Spectrum5Enable = cbx_OSA5Enable.Text,
                    LMTVrEnable = cbx_ConnectivityEnable.Text,
                    EMLEnale = comboBox4.Text,
                    EMLEnale2 = comboBox5.Text,
                    EMLEnale3 = comboBox6.Text,
                    SOAEnale = this.comboBox7.Text,
                    SOAEnale2 = this.comboBox8.Text,
                    SOAEnale3 = this.comboBox9.Text,
                    FFP_V = this.cbx_FFVEnable.Text,
                    FFP_H = this.cbx_FFHEnable.Text,
                    SkipTestEnable = this.cbx_SkipTestEnable.Text,

                    IpdrEAEnable = comboBox21.Text,
                    Ipdr2EAEnable = comboBox25.Text,
                    RSEAEnable = comboBox22.Text,

                    ROEAEnable = comboBox23.Text,
                    RO2EAEnable = comboBox27.Text,
                    SVfLDEnable = comboBox24.Text,

                    VfLDEnable = comboBox10.Text,
                    IrLDEnable = comboBox11.Text,

                    RSSOAEnable = comboBox28.Text,
                    LMTReverseVoltEnable = cbx_ReverseVoltEnable.Text,//Brain 20241124

                    LMTMPDForwardVIEnable = cbx_MPDForward.Text,
                    LMTMPDBackwardVIEnable=cbx_MPDBackward.Text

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
                cbx_IfSweepEnable.Text = tmp.IfSweepEnable;
                comboBox2.Text = tmp.IfSweepEnable2;
                comboBox3.Text = tmp.IfSweepEnable3;
                comboBox26.Text = tmp.IfSweepEnable4;
                cbx_VfSweepEnable.Text = tmp.VfSweepEnable;

                comboBox12.Text = tmp.SpectrumWideEnable;
                cbx_OSA1Enable.Text = tmp.Spectrum1Enable;
                cbx_OSA2Enable.Text = tmp.Spectrum2Enable;
                cbx_OSA3Enable.Text = tmp.Spectrum3Enable;
                cbx_OSA4Enable.Text = tmp.Spectrum4Enable;
                cbx_OSA5Enable.Text = tmp.Spectrum5Enable;
                comboBox4.Text = tmp.EMLEnale;
                comboBox7.Text = tmp.SOAEnale;
                comboBox5.Text = tmp.EMLEnale2;
                comboBox8.Text = tmp.SOAEnale2;
                comboBox6.Text = tmp.EMLEnale3;
                comboBox9.Text = tmp.SOAEnale3;
                cbx_FFVEnable.Text = tmp.FFP_V;
                cbx_FFHEnable.Text = tmp.FFP_H;
                cbx_SkipTestEnable.Text = tmp.SkipTestEnable;
                cbx_ConnectivityEnable.Text = tmp.LMTVrEnable;
                comboBox10.Text = tmp.VfLDEnable;
                comboBox11.Text = tmp.IrLDEnable;

                comboBox21.Text = tmp.IpdrEAEnable;
                comboBox22.Text = tmp.RSEAEnable;
                comboBox23.Text = tmp.ROEAEnable;
                comboBox27.Text = tmp.RO2EAEnable;
                comboBox24.Text = tmp.SVfLDEnable;
                comboBox25.Text = tmp.Ipdr2EAEnable;

                comboBox28.Text = tmp.RSSOAEnable;
                cbx_ReverseVoltEnable.Text = tmp.LMTReverseVoltEnable;//Brain 20241124
                cbx_MPDForward.Text = tmp.LMTMPDForwardVIEnable;//Brain 20241124
                cbx_MPDBackward.Text = tmp.LMTMPDBackwardVIEnable;//Brain 20241124
            }
            catch
            { }

        }

    }
}
