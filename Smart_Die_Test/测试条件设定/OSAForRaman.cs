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
    public partial class OSAForRaman : Form
    {
        public OSAForRaman()
        {
            InitializeComponent();
        }
        private static OSAForRaman _instance;
        public static OSAForRaman Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new OSAForRaman();

                }
                return _instance;
            }
        }


        public bool EnableRough { get { return cbb_EnableRoughScan.Checked; } }
        public double RoughSpan { get { return (double)nud_Span.Value; } }
        public double RoughResolution { get { return (double)nud_Resolution.Value; } }
        public double RoughSweepSpeed { get { return (double)nud_Speed.Value; } }
        public string RoughSensitivity { get { return cobx_Sensitivity.Text; } }

        private RamanOSAParameter _parameter = new RamanOSAParameter();
        public void SetParam(RamanOSAParameter parameter)
        {
            _parameter = parameter;
            cbb_EnableRoughScan.Checked = _parameter.EnableRoughScan;
            nud_Span.Value = (decimal)_parameter.RoughSpan;
            nud_Resolution.Value = (decimal)_parameter.Resolution;
            nud_Speed.Value = (decimal)_parameter.SweepSpeed;
            cobx_Sensitivity.Text = _parameter.Sensitivity;

        }

        public RamanOSAParameter GetParam()
        {
          
            _parameter.EnableRoughScan = cbb_EnableRoughScan.Checked;
            _parameter.RoughSpan = (double)nud_Span.Value;
            _parameter.Resolution = (double)nud_Resolution.Value;
            _parameter.SweepSpeed = (double)nud_Speed.Value;
            _parameter.Sensitivity = cobx_Sensitivity.Text;

            return _parameter;
        }

        private void cbb_EnableRoughScan_Click(object sender, EventArgs e)
        {
            groupBox2.Enabled = EnableRough;
        }

        private void OSAForRaman_Shown(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                groupBox2.Enabled = EnableRough;
            }
        }
    }
}
