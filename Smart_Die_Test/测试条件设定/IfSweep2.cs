using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test.测试条件设定
{
    public partial class IfSweep2 : UserControl
    {
        public IfSweep2()
        {
            InitializeComponent();
            cbx_CurrentRange.SelectedIndex = 0;
            cbx_VoltRange.SelectedIndex = 0;
            cbx_PoRange.SelectedIndex = 0;
            cbx_MPoRange.SelectedIndex = 0;
            cbx_Enable.SelectedIndex = 0;
        }

        public IfSweepParmater2 GetParamter()
        {
            try
            {
                IfSweepParmater2 tmp = new IfSweepParmater2();
                tmp.Enable = cbx_Enable.Text == "True" ? true: false;
                tmp.IfRange = Convert.ToDouble(cbx_CurrentRange.Text);
                tmp.VfRange = Convert.ToDouble(cbx_VoltRange.Text);
                tmp.SourceDelay = Convert.ToDouble(tbx_SDelay.Text);
                tmp.NPLC = Convert.ToDouble(tbx_NPLC.Text);
                tmp.SweepRange = Convert.ToDouble(tbx_SweepRange.Text);
                tmp.Step = Convert.ToDouble(tbx_Step.Text);
                tmp.PulseOnTime = Convert.ToDouble(tbx_PulseOn.Text);
                tmp.PulseOffTime = Convert.ToDouble(tbx_PulseOff.Text);
                tmp.PoRange = Convert.ToDouble(cbx_PoRange.Text);
                tmp.RPoRange = Convert.ToDouble(cbx_MPoRange.Text);
                tmp.CoolingDelay = Convert.ToDouble(tbx_DelayTime.Text) / 1000;
                tmp.TestCount = Convert.ToInt32(tbx_TestCount.Text);
                return tmp;
            }
            catch(Exception ex)
            {
                string msg = ex.Message;
                GlobalTool.LogView.LogInfor(msg, msg, Color.Red);
            }
            return new IfSweepParmater2();
        }
        public void SetParamter(IfSweepParmater2 tmp)
        {
            try
            {
                if (tmp == null)
                    tmp = new IfSweepParmater2();
                cbx_Enable.Text = tmp.Enable ? "True" : "False";
                cbx_CurrentRange.Text = tmp.IfRange.ToString();
                cbx_VoltRange.Text = tmp.VfRange.ToString();
                tbx_SDelay.Text = tmp.SourceDelay.ToString();
                tbx_NPLC.Text = tmp.NPLC.ToString();
                tbx_SweepRange.Text = tmp.SweepRange.ToString();
                tbx_Step.Text = tmp.Step.ToString();
                tbx_PulseOn.Text = tmp.PulseOnTime.ToString();
                tbx_PulseOff.Text = tmp.PulseOffTime.ToString();
                cbx_PoRange.Text = tmp.PoRange.ToString();
                cbx_MPoRange.Text = tmp.RPoRange.ToString();
                tbx_DelayTime.Text = (tmp.CoolingDelay * 1000).ToString();
                tbx_TestCount.Text = tmp.TestCount.ToString();
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                GlobalTool.LogView.LogInfor(msg, msg, Color.Red);
            }

        }

    }
}
