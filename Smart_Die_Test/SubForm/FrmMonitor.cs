using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test.SubForm
{
    public partial class FrmMonitor : WeifenLuo.WinFormsUI.Docking.DockContent
    {
        public FrmMonitor()
        {
            InitializeComponent();
        }
        private static FrmMonitor _instance;
        public static FrmMonitor Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new FrmMonitor();
                return _instance;
            }
        }
        private void button5_Click_1(object sender, EventArgs e)
        {
            GlobalTool.NGCountContiuns = 0;
            //lbAllTestReslutContuineNG.Text = "0";
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            GlobalTool.RightANGCountContiuns = 0;
            //  lbAllTestReslutRightAContuineNG.Text = "0";
        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            GlobalTool.LeftANGCountContiuns = 0;
        }
        private void ConverDateFormat(double ValueSec, Label lb)
        {
            TimeSpan ts = new TimeSpan(0, 0, Convert.ToInt32(ValueSec));
            string str = "";
            if (ts.Hours > 0)
            {
                str = String.Format("{0:00}", ts.Hours) + ":" + String.Format("{0:00}", ts.Minutes) + ":" + String.Format("{0:00}", ts.Seconds);
            }
            if (ts.Hours == 0 && ts.Minutes > 0)
            {
                str = "00:" + String.Format("{0:00}", ts.Minutes) + ":" + String.Format("{0:00}", ts.Seconds);
            }
            if (ts.Hours == 0 && ts.Minutes == 0)
            {
                str = "00:00:" + String.Format("{0:00}", ts.Seconds);
            }
            lb.Text = str;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.Tool1CurrentCount = 0;
            nud_ToolACurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.Tool1CurrentCount, lbTool1Time);


        }

        private void button7_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.Tool2CurrentCount = 0;
            nud_ToolBCurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.Tool2CurrentCount, lbTool2Time);

        }

        private void button9_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.Tool3CurrentCount = 0;
            nud_ToolCCurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.Tool3CurrentCount, lbTool3Time);

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.BluePinCurrentCount = 0;
            nud_BluePinCurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.BluePinCurrentCount, lbBlueTime);

        }

        private void button11_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.PinACurrentCount = 0;
            nud_PinACurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.PinACurrentCount, lbPinATime);

        }

        private void button12_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.PinBCurrentCount = 0;
            nud_PinBCurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.PinBCurrentCount, lbPinBTime);

        }

        private void button13_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.RightRotationCurrentCount = 0;
            nud_RRCurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.RightRotationCurrentCount, lbRRTime);

        }

        private void button14_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.LeftRotationCurrentCount = 0;
            nud_LRCurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.LeftRotationCurrentCount, lbLRTime);

        }

        private void button15_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.StageCount = 0;
            numericUpDown9.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.StageCount, lbStageTime);
        }
        [DllImport("USER32.dll")]
        public static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);

        [DllImport("USER32.dll")]
        public static extern int GetSystemMenu(int hWnd, int bRevert);

        const int MF_REMOVE = 0x1000;
        const int SC_CLOSE = 0xF060;

        private void FrmMonitor_Load(object sender, EventArgs e)
        {
            int hMenu = GetSystemMenu(this.Handle.ToInt32(), 0);
            RemoveMenu(hMenu, SC_CLOSE, MF_REMOVE);
            this.CloseButton = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.LoadSrewCount = 0;
            nud_LoadScrewCurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.LoadSrewCount, lbLoadScrewTime);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GlobalTool.HardWareCount.UnLoadSrewCount = 0;
            nud_UnLoadScrewCurrentCount.Value = 0;
            ConverDateFormat(GlobalTool.HardWareCount.UnLoadSrewCount, lbUnLoadScrewTime);
        }

        private void ucSplitLine_H1_Load(object sender, EventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }
    }
}
