using IStelightSMU;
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

namespace Smart_Die_Test
{
    public partial class LIVForRaman : Form
    {
        public double liv_pdrange1 { get { return (double)nud_1_LIV_PDRange.Value; } }
        public double liv_on1 { get { return (double)nud_1_LIV_ON.Value; } }
        public double liv_off1 { get { return (double)nud_1_LIV_OFF.Value; } }
        public double liv_delay1 { get { return (double)nud_1_LIV_SDelay.Value; } }
        public double liv_aperture1 { get { return (double)nud_1_LIV_Aperture.Value; } }
        public double liv_digi_delay1 { get { return (double)nud_1_DIGI_SDelay.Value; } }
        public double liv_digi_aperture1 { get { return (double)nud_1_DIGI_Aperture.Value; } }
        public double liv_segment1 { get { return (double)nud_1_Segment.Value; } }
        public int liv_ccom1 { get { return cbx_1_CCOM.SelectedIndex + 1; } }
        public int liv_rcom1 { get { return cbx_1_RCOM.SelectedIndex + 1; } }
        public double liv_volt1 { get { return (double)nud_1_Voltage.Value; } }

        public double liv_pdrange2 { get { return (double)nud_2_LIV_PDRange.Value; } }
        public double liv_on2 { get { return (double)nud_2_LIV_ON.Value; } }
        public double liv_off2 { get { return (double)nud_2_LIV_OFF.Value; } }
        public double liv_delay2 { get { return (double)nud_2_LIV_SDelay.Value; } }
        public double liv_aperture2 { get { return (double)nud_2_LIV_Aperture.Value; } }
        public double liv_digi_delay2 { get { return (double)nud_2_DIGI_SDelay.Value; } }
        public double liv_digi_aperture2 { get { return (double)nud_2_DIGI_Aperture.Value; } }
        public double liv_segment2 { get { return (double)nud_2_Segment.Value; } }
        public int liv_ccom2 { get { return cbx_2_CCOM.SelectedIndex + 1; } }
        public int liv_rcom2 { get { return cbx_2_RCOM.SelectedIndex + 1; } }
        public double liv_volt2 { get { return (double)nud_2_Voltage.Value; } }

        public double liv_pdrange3 { get { return (double)nud_3_LIV_PDRange.Value; } }
        public double liv_on3 { get { return (double)nud_3_LIV_ON.Value; } }
        public double liv_off3 { get { return (double)nud_3_LIV_OFF.Value; } }
        public double liv_delay3 { get { return (double)nud_3_LIV_SDelay.Value; } }
        public double liv_aperture3 { get { return (double)nud_3_LIV_Aperture.Value; } }
        public double liv_digi_delay3 { get { return (double)nud_3_DIGI_SDelay.Value; } }
        public double liv_digi_aperture3 { get { return (double)nud_3_DIGI_Aperture.Value; } }
        public int liv_ccom3 { get { return cbx_3_CCOM.SelectedIndex + 1; } }
        public int liv_rcom3 { get { return cbx_3_RCOM.SelectedIndex + 1; } }
        public string rampMode1 { get { return cbx_1_RampMode.Text; } }
        public string rampMode2 { get { return cbx_2_RampMode.Text; } }
        public string rampMode3 { get { return cbx_3_RampMode.Text; } }
        public double liv_volt3 { get { return (double)nud_3_Voltage.Value; } }

        public int liv_backpoints { get { return (int)nud_BackPoint.Value; } }
        public string liv_splicingType { get { return cbx_SplicingType.Text; } }
        public bool liv_enableCorr { get { return cbb_enableCorr.Checked; } }

        public double liv_DCP_offset { get { return (double)nud_DCP_Offset.Value; } }
        public bool liv_enableDCP { get { return cbb_enableDCP.Checked; } }
        private LIVForRaman()
        {
            InitializeComponent();
        }
        private static LIVForRaman _instance;
        public static LIVForRaman Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new LIVForRaman();

                }
                return _instance;
            }
        }
        private RamanParameter _parameter = new RamanParameter();

        public void SetParam(RamanParameter parameter)
        {
            _parameter = parameter;
            nud_1_LIV_PDRange.Value = (decimal)_parameter.LIV_pdrange1;
            nud_2_LIV_PDRange.Value = (decimal)_parameter.LIV_pdrange2;
            nud_3_LIV_PDRange.Value = (decimal)_parameter.LIV_pdrange3;
            nud_1_LIV_ON.Value = (decimal)_parameter.LIV_on1;
            nud_2_LIV_ON.Value = (decimal)_parameter.LIV_on2;
            nud_3_LIV_ON.Value = (decimal)_parameter.LIV_on3;
            nud_1_LIV_OFF.Value = (decimal)_parameter.LIV_off1;
            nud_2_LIV_OFF.Value = (decimal)_parameter.LIV_off2;
            nud_3_LIV_OFF.Value = (decimal)_parameter.LIV_off3;
            nud_1_LIV_SDelay.Value = (decimal)_parameter.LIV_delay1;
            nud_2_LIV_SDelay.Value = (decimal)_parameter.LIV_delay2;
            nud_3_LIV_SDelay.Value = (decimal)_parameter.LIV_delay3;
            nud_1_LIV_Aperture.Value = (decimal)_parameter.LIV_aperture1;
            nud_2_LIV_Aperture.Value = (decimal)_parameter.LIV_aperture2;
            nud_3_LIV_Aperture.Value = (decimal)_parameter.LIV_aperture3;
            nud_1_DIGI_SDelay.Value = (decimal)_parameter.LIV_digi_delay1;
            nud_2_DIGI_SDelay.Value = (decimal)_parameter.LIV_digi_delay2;
            nud_3_DIGI_SDelay.Value = (decimal)_parameter.LIV_digi_delay3;
            nud_1_DIGI_Aperture.Value = (decimal)_parameter.LIV_digi_aperture1;
            nud_2_DIGI_Aperture.Value = (decimal)_parameter.LIV_digi_aperture2;
            nud_3_DIGI_Aperture.Value = (decimal)_parameter.LIV_digi_aperture3;
            cbx_1_CCOM.SelectedIndex = _parameter.LIV_CCOM1 - 1;
            cbx_2_CCOM.SelectedIndex = _parameter.LIV_CCOM2 - 1;
            cbx_3_CCOM.SelectedIndex = _parameter.LIV_CCOM3 - 1;
            cbx_1_RCOM.SelectedIndex = _parameter.LIV_RCOM1 - 1;
            cbx_2_RCOM.SelectedIndex = _parameter.LIV_RCOM2 - 1;
            cbx_3_RCOM.SelectedIndex = _parameter.LIV_RCOM3 - 1;
            nud_1_Segment.Value = (decimal)_parameter.LIV_segment1;
            nud_2_Segment.Value = (decimal)_parameter.LIV_segment2;
            cbx_1_RampMode.Text = _parameter.LIV_RampMode;
            cbx_2_RampMode.Text = _parameter.LIV_RampMode2;
            cbx_3_RampMode.Text = _parameter.LIV_RampMode3;

            nud_1_Voltage.Value = (decimal)_parameter.LIV_COMP_Volt1;
            nud_2_Voltage.Value = (decimal)_parameter.LIV_COMP_Volt2;
            nud_3_Voltage.Value = (decimal)_parameter.LIV_COMP_Volt3;

            cbb_enableCorr.Checked = _parameter.LIV_EnableCorr;
            nud_BackPoint.Value = _parameter.LIV_BackPoint;
            cbx_SplicingType.Text = _parameter.LIV_SplicingType;
            cbb_enableDCP.Checked = _parameter.LIV_enableDCP;
            nud_DCP_Offset.Value = (decimal)_parameter.LIV_dcp_offset;

        }

        public RamanParameter GetParam()
        {
            _parameter.LIV_pdrange1 = liv_pdrange1;
            _parameter.LIV_on1 = liv_on1;
            _parameter.LIV_off1 = liv_off1;
            _parameter.LIV_delay1 = liv_delay1;
            _parameter.LIV_aperture1 = liv_aperture1;
            _parameter.LIV_digi_delay1 = liv_digi_delay1;
            _parameter.LIV_digi_aperture1 = liv_digi_aperture1;
            _parameter.LIV_segment1 = liv_segment1;
            _parameter.LIV_CCOM1 = liv_ccom1;
            _parameter.LIV_RCOM1 = liv_rcom1;
            _parameter.LIV_COMP_Volt1 = liv_volt1;

            _parameter.LIV_pdrange2 = liv_pdrange2;
            _parameter.LIV_on2 = liv_on2;
            _parameter.LIV_off2 = liv_off2;
            _parameter.LIV_delay2 = liv_delay2;
            _parameter.LIV_aperture2 = liv_aperture2;
            _parameter.LIV_digi_delay2 = liv_digi_delay2;
            _parameter.LIV_digi_aperture2 = liv_digi_aperture2;
            _parameter.LIV_CCOM2 = liv_ccom2;
            _parameter.LIV_RCOM2 = liv_rcom2;
            _parameter.LIV_segment2 = liv_segment2;
            _parameter.LIV_COMP_Volt2 = liv_volt2;

            _parameter.LIV_pdrange3 = liv_pdrange3;
            _parameter.LIV_on3 = liv_on3;
            _parameter.LIV_off3 = liv_off3;
            _parameter.LIV_delay3 = liv_delay3;
            _parameter.LIV_aperture3 = liv_aperture3;
            _parameter.LIV_digi_delay3 = liv_digi_delay3;
            _parameter.LIV_digi_aperture3 = liv_digi_aperture3;
            _parameter.LIV_CCOM3 = liv_ccom3;
            _parameter.LIV_RCOM3 = liv_rcom3;
            _parameter.LIV_RampMode = rampMode1;
            _parameter.LIV_RampMode2 = rampMode2;
            _parameter.LIV_RampMode3 = rampMode3;
            _parameter.LIV_COMP_Volt3 = liv_volt3;

            _parameter.LIV_EnableCorr = liv_enableCorr;
            _parameter.LIV_BackPoint = liv_backpoints;
            cbx_SplicingType.Text = liv_splicingType;

            _parameter.LIV_enableDCP = liv_enableDCP;
            _parameter.LIV_dcp_offset = liv_DCP_offset;
            return _parameter;
        }


        private void LIVForRaman_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
        }

    }
}
