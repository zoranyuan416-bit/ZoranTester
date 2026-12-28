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
    public partial class Volt_Sweep : UserControl
    {
        public Volt_Sweep()
        {
            InitializeComponent();
        }

        public VfSweepParameter GetParamter()
        {
            VfSweepParameter tmp = new VfSweepParameter();
            tmp.VfStart = Convert.ToDouble(txt_VfStart.Text);
            tmp.VfEnd = Convert.ToDouble(txt_VfEnd.Text);
            tmp.VfStep = Convert.ToDouble(txt_VfStep.Text);
            tmp.VfRange = Convert.ToDouble(cbx_VfRange.Text);
            tmp.IfRange = Convert.ToDouble(cbx_IfRange.Text);
            tmp.SourceDelay = Convert.ToDouble(txt_SDelay.Text);
            tmp.NPLC = Convert.ToDouble(txt_NPLC.Text);
            tmp.SweepMode = cbx_SweepModel.Text;
            tmp.PulseOnTime = Convert.ToDouble(txt_PulseOn.Text);
            tmp.PulseOffTime = Convert.ToDouble(txt_PulseOff.Text);
            tmp.CoolingDelay = Convert.ToDouble(txt_CoolingTime.Text);
            tmp.TestCount = Convert.ToInt32(txt_TestCount.Text);
            tmp.PdRange = Convert.ToDouble(cbx_PdRange.Text);
            tmp.MpdRange = Convert.ToDouble(cbx_MpdRange.Text);
            tmp.MpdBias = Convert.ToDouble(txt_MPDBias.Text);
            tmp.IfLimit=Convert.ToDouble(txt_IfLimit.Text);
            return tmp;
        }
        public void SetParamter(VfSweepParameter tmp)
        {
            txt_VfStart.Text = tmp.VfStart.ToString();
            txt_VfEnd.Text = tmp.VfEnd.ToString();
            txt_VfStep.Text = tmp.VfStep.ToString();
            cbx_VfRange.Text = tmp.VfRange.ToString();
            cbx_IfRange.Text = tmp.IfRange.ToString();
            txt_SDelay.Text = tmp.SourceDelay.ToString();
            txt_NPLC.Text = tmp.NPLC.ToString();
            cbx_SweepModel.Text = tmp.SweepMode;
            txt_PulseOn.Text = tmp.PulseOnTime.ToString();
            txt_PulseOff.Text = tmp.PulseOffTime.ToString();
            txt_CoolingTime.Text = tmp.CoolingDelay.ToString();
            txt_TestCount.Text = tmp.TestCount.ToString();
            cbx_PdRange.Text = tmp.PdRange.ToString();
            cbx_MpdRange.Text = tmp.MpdRange.ToString();
            txt_MPDBias.Text = tmp.MpdBias.ToString();
            txt_IfLimit.Text = tmp.IfLimit.ToString();
        }
    }
}
