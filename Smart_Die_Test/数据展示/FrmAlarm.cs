using Aspose.Cells;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class FrmAlarm : Form, IDisposable
    {
        public FrmAlarm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            this.UpdateStyles();
        }

        //private List<AlarmDetialInfor> LstAlarmInfor = new List<AlarmDetialInfor>();
        //private BindingSource Bs = new BindingSource();
        private string CurrentAlarmMsg = string.Empty;
        public void UpdateAlarmInfor(string _UpdateAlarmInfor)
        {
            try
            {
                CurrentAlarmMsg = _UpdateAlarmInfor.Split(',')[1];
                var alarmInf = AlarmInfoList.Find(t => t.Info_en .Contains( CurrentAlarmMsg));
                if (alarmInf == null)
                {
                    alarmInf = new AlarmInfoModel()
                    {
                        Code = "0000",
                        Type = "NONE",
                        Info_ch = CurrentAlarmMsg,
                        Info_en = CurrentAlarmMsg,
                        Info_ja = CurrentAlarmMsg,
                        Suggestions = "",
                    };
                }
                if (GlobalTool.productionService != null)
                {
                    if (GlobalTool.EquipSetting.EnableAAVS)
                    {
                        GlobalTool.CurrentAlarmInfo.ErrorCode = alarmInf.Code;
                        GlobalTool.CurrentAlarmInfo.ErrorDescription = alarmInf.Info_en;
                        GlobalTool.productionService.AddAlarm(GlobalTool.CurrentAlarmInfo);
                    }
                }
                this.Invoke(new Action(() =>
                {
                    txtAlarmCode.Text = $"{alarmInf.Code}-{alarmInf.Type}";
                    txtAlarmTime.Text = $" {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}";
                    txtAlarmInf_ch.Text = $"{alarmInf.Info_ch}";
                    txtAlarmInf_en.Text = $"{alarmInf.Info_en}";
                    txtAlarmInf_ja.Text = $"{alarmInf.Info_ja}";
                    if (txtAlarmInf_en.Text.Contains("PickUp error[Right Nozzle]"))
                    {
                        txtAlarmInf_en.BackColor = Color.Red;
                        txtAlarmInf_en.ForeColor= Color.LightCyan;//YXG 20250807
                    }
                    else
                    {
                        txtAlarmInf_en.ForeColor = Color.Red;
                        txtAlarmInf_en.BackColor = Color.LightCyan;
                    }
                    textBox1.Text = $"{alarmInf.Suggestions}";

                    string la = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
                    int selectIndex = 0;
                    switch (la)
                    {
                        case "en": selectIndex = 0; break;
                        case "ch": selectIndex = 1; break;
                        case "ja": selectIndex = 2; break;
                    }

                    tabControl1.SelectedIndex = selectIndex;


                }));
                GlobalTool.UpdateTreeView(CurrentAlarmMsg);

            }
            catch
            { }
        }
        private void RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            
        }
        private static string TroubleShotFilePath = "C:\\LIV\\Config\\CT-ErrorCodeList-V2.0.xlsx";
        public static List<AlarmInfoModel> AlarmInfoList = new List<AlarmInfoModel>();
        private static FrmAlarm _instance;
        public static FrmAlarm Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                {
                    AlarmInfoList.Clear();
                    try
                    {
                        if (File.Exists(TroubleShotFilePath))
                        {
                            Workbook MappingWk = new Workbook(TroubleShotFilePath);
                            Cells Mappingcells = MappingWk.Worksheets[0].Cells;

                            for (int i = 1; i < Mappingcells.MaxRow + 1; i++)
                            {
                                if (Mappingcells[i, 0].Value == null) break;
                                if (string.IsNullOrEmpty(Mappingcells[i, 0].Value.ToString())) break;
                                AlarmInfoList.Add(new AlarmInfoModel()
                                {
                                    Code = Mappingcells[i, 0].Value == null ? "" : Mappingcells[i, 0].Value.ToString(),
                                    Type = Mappingcells[i, 1].Value == null ? "" : Mappingcells[i, 1].Value.ToString(),
                                    Info_ch = Mappingcells[i, 2].Value == null ? "" : Mappingcells[i, 2].Value.ToString(),
                                    Info_en = Mappingcells[i, 3].Value == null ? "" : Mappingcells[i, 3].Value.ToString(),
                                    Info_ja = Mappingcells[i, 4].Value == null ? "" : Mappingcells[i, 4].Value.ToString(),
                                    Suggestions = Mappingcells[i, 5].Value == null ? "" : Mappingcells[i, 5].Value.ToString(),

                                });
                            }
                        }

                        // UpdateAlarmInfor(AlarmInfoList[0].Info_en);
                    }
                    catch (Exception exp)
                    {
                        //MessageBox.Show("ErrorCodeList:" + exp.Message);
                    }
                    _instance = new FrmAlarm();
                }

                return _instance;
            }
        }

        object obj = new object();
        public int OldCount = 0;
        private void FrmAlarm_Load(object sender, EventArgs e)
        {
        }

        private void FrmAlarm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            GlobalTool.IsAlarmUsed = false;
            if (GlobalTool.SysIni.IsAlarmMusic)
            {
                GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
            }

            //if (CurrentAlarmMsg.Contains("蓝膜物料查找完成！人工确认！") || CurrentAlarmMsg.Contains("物料已全部取完,请确认"))
            //{
            //    蓝膜报警提示 frm = new 蓝膜报警提示();
            //    frm.Show();
            //}
            if (CurrentAlarmMsg.Contains("The supply area is empty") || CurrentAlarmMsg.Contains("物料已全部取完,请确认"))
            {
                if (GlobalTool.ProductIni.IsNeetContinuousProctuction)
                {
                    蓝膜报警提示 frm = new 蓝膜报警提示();
                    frm.Show();
                }
            }
            //All materials have been collected, please confirm!
            if (CurrentAlarmMsg.Contains("No StorageArea available") || CurrentAlarmMsg.Contains("下料区没有可用的区域！"))
            {
                if (GlobalTool.ProductIni.IsNeetContinuousProctuction)
                {
                    收纳区报警提示 frm = new 收纳区报警提示();
                    frm.Show();
                }
            }
            if (CurrentAlarmMsg.Contains("满环"))
            {
                FrmSheetOver frm = new FrmSheetOver(CurrentAlarmMsg);
                frm.Show();
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // CreatRankSettingTable(@"D:\【Project】\【联讯】\【ChipTest】\【源杰】\Mdb\TestData - 副本.mdb", "RankSetting");

            //  CreatLogTable("d:\\dd.mdb");

        }

        private void button4_Click(object sender, EventArgs e)
        {
            GlobalTool.IsAlarmUsed = false;
            if (GlobalTool.SysIni.IsAlarmMusic)
            {
                GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
            }
        }
    }
    public class AlarmInfoModel
    {
        public string Code { get; set; }
        public string Type { get; set; }
        public string Info_ch { get; set; }
        public string Info_en { get; set; }

        public string Info_ja { get; set; }

        public string Suggestions { get; set; }

    }
    public class AlarmDetialInfor
    {
        [DisplayName("报警时间")]
        public string AlarmStartTime { set; get; }
        [DisplayName("报警信息")]
        public string AlarmMsg { set; get; }
        [DisplayName("历史报警次数")]
        public int AlarmCount { set; get; }
        [DisplayName("报警时长")]
        public string AlarmTimeSpan
        {
            get
            {
                DateTime dt = DateTime.ParseExact(AlarmStartTime, "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
                TimeSpan ts = new TimeSpan(0, 0, Convert.ToInt32(DateTime.Now.Subtract(dt).TotalSeconds));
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
                return str;
            }
        }

    }
}
