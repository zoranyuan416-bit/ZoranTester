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
    public enum TempratureType
    {
        TimeOut,
        AutoRun,
        Ilde,
    }
    public enum TecWatchType 
    { 
        All,
        Left,
        Right
    }

    public partial class TemperatureDisplay : Form
    {
        [System.Runtime.InteropServices.DllImport("User32.dll")]
        public static extern int GetSystemMenu(int hWnd, int bRevert);
        [System.Runtime.InteropServices.DllImport("User32.dll")]
        public static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto, ExactSpelling = true)]
        public static extern IntPtr GetForegroundWindow(); //获得本窗体的句柄
        [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);//设置此窗体为活动窗体
                                                                   //定义变量,句柄类型
        const int MF_REMOVE = 0x1000;
        const int SC_CLOSE = 0xF060;
        public IntPtr Handle1;
        private static TemperatureDisplay _instance;
        public static TemperatureDisplay Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new TemperatureDisplay();
                return _instance;
            }
        }

        public TemperatureDisplay()
        {
            InitializeComponent();
        }
        //public WorkStation StationWatch = WorkStation.RightStageA;
        bool enableLeftStation = false;
        bool enableRightStation = false;

        public double TagertValue_RS = 50;
        public double TagertValue_LS = 50;

        public double Range = 0.5;
        public int TimeOut = 3 * 1000 * 60;

        private int TimeAutoKill = -1;
        public bool IsAutoWatch = true;
        private DateTime LastShowTime = DateTime.Now;
        public static TempratureType IsCanAutoRun = TempratureType.Ilde;
        private void tmrKill_Tick(object sender, EventArgs e)
        {
            tmrKill.Stop();
            if(IsAutoWatch==false) this.Close(); ;
            textBox1.Text = TimeAutoKill.ToString();
            bool RSInRange = true;
            bool LSInRange = true;

            //右工位
            if (enableRightStation)
            {
                textBox_CurrentTemp.Text = GlobalTool.TcmTempture[WorkStation.RightStageA].ToString();
                double CurrentTemp_RS = GlobalTool.TcmTempture[WorkStation.RightStageA];
                RSInRange = (CurrentTemp_RS > TagertValue_RS - Range) && (CurrentTemp_RS < TagertValue_RS + Range);
            }

            if (enableLeftStation)
            {
                //左工位
                textBox_CurrentTemp_LS.Text = GlobalTool.TcmTempture[WorkStation.LeftStageA].ToString();
                double CurrentTemp_LS = GlobalTool.TcmTempture[WorkStation.LeftStageA];
                LSInRange = (CurrentTemp_LS > TagertValue_LS - Range) && (CurrentTemp_LS < TagertValue_LS + Range);
            }


            if (RSInRange&& LSInRange)
            {
                IsCanAutoRun = TempratureType.AutoRun;
                //this.Close();
                tmrKill.Stop();
                this.Close();
                return;
            }
            if (TimeAutoKill <= 0)
            {
                IsCanAutoRun = TempratureType.TimeOut;
                STD_IFrameWork.cFrameWork.SetTitleInfo("Temprature Contro; TimeOut ", STD_IFrameWork.eTitleType.AlrmError);
                WorkFlow.ActionTriggerPause("温度控制器控温异常，请检查温度控制器！", "Control Temp TimeOut,Pls Check Temperature Controller!!!");
                tmrKill.Stop();
                this.Close();
                return;
            }
            if (DateTime.Now.Subtract(LastShowTime).TotalSeconds > 1)
            {
                if (Handle1 != GetForegroundWindow()) //持续使该窗体置为最前,屏蔽该行则单次置顶
                {
                    SetForegroundWindow(Handle1);
                    LastShowTime = DateTime.Now;
                }
            }
            TimeAutoKill = TimeOut - tmrKill.Interval;
            TimeOut = TimeAutoKill;

            tmrKill.Start();
        }
        private void TemperatureDisplay_Load(object sender, EventArgs e)
        {
            int hMenu = GetSystemMenu(this.Handle.ToInt32(), 0);
            RemoveMenu(hMenu, SC_CLOSE, MF_REMOVE);
            textBox_TargetTempMin.Text = (TagertValue_RS - Range).ToString();
            textBox_TargetTempMax.Text = (TagertValue_RS + Range).ToString();
            if (enableLeftStation)
            {
                textBox_TargetTempMin_LS.Text = (TagertValue_LS - Range).ToString();
                textBox_TargetTempMax_LS.Text = (TagertValue_LS + Range).ToString();
            }
            //tmrKill.Enabled = true;
        }
        public void ShowTempratureTip(double _TagertValue, double _Range, int _TimeOut,bool _IsAutoWatch=true, TecWatchType _WatchType= TecWatchType.Right, double _TagertValueLS=0, double _RangeLS=0)
        {
            IsCanAutoRun = TempratureType.Ilde;
            TagertValue_RS = _TagertValue;
            TagertValue_LS = _TagertValueLS;

            switch (_WatchType)
            {
                case TecWatchType.All:
                    enableLeftStation = true;
                    enableRightStation = true;
                    break;
                case TecWatchType.Left:
                    enableLeftStation = true;
                    enableRightStation = false;
                    break;
                case TecWatchType.Right:
                    enableLeftStation = false;
                    enableRightStation = true;
                    break;
            }

            Range = _Range;
            label6.Visible = enableLeftStation;
            label7.Visible = enableLeftStation;
            label8.Visible = enableLeftStation;

            textBox_CurrentTemp_LS.Visible = enableLeftStation;
            textBox_TargetTempMax_LS.Visible= enableLeftStation;
            textBox_TargetTempMin_LS.Visible = enableLeftStation;

            label1.Visible = enableRightStation;
            label2.Visible = enableRightStation;
            label3.Visible = enableRightStation;

            textBox_CurrentTemp.Visible = enableRightStation;
            textBox_TargetTempMax.Visible = enableRightStation;
            textBox_TargetTempMin.Visible = enableRightStation;



            TimeOut = _TimeOut;
            tmrKill.Enabled = true;
            TimeAutoKill = TimeOut;
            IsAutoWatch = _IsAutoWatch;
            _instance.Show();
            tmrKill.Start();


        }
    }
}
