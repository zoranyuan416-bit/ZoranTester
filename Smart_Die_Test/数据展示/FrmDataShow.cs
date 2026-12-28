using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;

namespace Smart_Die_Test
{
    public partial class FrmDataShow : BaseFrom
    {
        public FrmDataShow()
        {
            InitializeComponent();
        }
        private static FrmDataShow _instance;
        public static FrmDataShow Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new FrmDataShow();
                return _instance;
            }
        }
        protected override void OnShown(EventArgs e)
        {
            Screen[] sc = Screen.AllScreens;
            if (sc.Count() == 2)
            {
                for (int i = 0; i < Screen.AllScreens.Length; i++)
                {
                    if (sc[i].Primary == false)
                    {
                        //this.Left = sc[i].Bounds.Left + i!=0?((sc[i-1].Bounds.Width - this.Width) / 2):0;
                        //this.Top = (sc[i].Bounds.Height - this.Height) / 2;
                    }
                }
                //我的显示器sc[0]是第二块屏幕，
            }
            base.OnShown(e);
        }
        public List<object> ChartFrm = new List<object>();
        public List<object> FolatFrm = new List<object>();




        private void EnableVSRenderer(VisualStudioToolStripExtender.VsVersion version, ThemeBase theme)
        {
            //visualStudioToolStripExtender1.SetStyle(null, version, theme);
            //visualStudioToolStripExtender1.SetStyle(toolBar, version, theme);
            //visualStudioToolStripExtender1.SetStyle(statusBar, version, theme);
        }

        private void FrmDataShow_Load(object sender, EventArgs e)
        {
            this.EnableVSRenderer(VisualStudioToolStripExtender.VsVersion.Vs2015, this.dockPanel1.Theme);
            this.Text = "Version:" + Application.ProductVersion;
            lbDevice.Text = STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo;

            //      UpdateLayOut("DCOK.INI");

            m_deserializeDockContent = new DeserializeDockContent(GetContentFromPersistString);

        }

        public string GraphPath = "C:\\LIV\\Config\\UI_Layout";

        private void button1_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(GraphPath);
            System.Windows.Forms.SaveFileDialog SaveFile = new SaveFileDialog();
            SaveFile.Filter = "config files(*.config)|*.config|All files(*.*)|*.*";
            SaveFile.InitialDirectory = GraphPath;
            if (SaveFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (System.IO.File.Exists(SaveFile.FileName))
                        System.IO.File.Delete(SaveFile.FileName);
                    string configFile = SaveFile.FileName;
                    dockPanel1.SaveAsXml(configFile);
                    MessageBox.Show("Save Successfully");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Save failed：" + ex.Message);
                }
            }
        }

        private DeserializeDockContent m_deserializeDockContent;
        private string CurrentLayOutFile = string.Empty;

        public MeasSequenceParameter RightTestQueue = new MeasSequenceParameter();
        public MeasSequenceParameter LeftTestQueue = new MeasSequenceParameter();

        public void UpdateLayOut(string LayOutFile)
        {
            if (System.IO.File.Exists(LayOutFile) == false)
            {
                List<object> frmTemp = new List<object>();
                for (int i = 0; i < ChartFrm.Count; i++)
                {
                    var frm = (Form)ChartFrm[i];
                    if (frm.Text == GlobalTool.SumData
                        || frm.Text == GlobalTool.TotalRank
                        || frm.Text == GlobalTool.RightRank
                        || frm.Text == GlobalTool.LeftRank) frmTemp.Add(ChartFrm[i]);
                }
                ChartFrm.Clear();
                ChartFrm.AddRange(frmTemp);

                UpdateForms();
                CloseAllDocuments();
                foreach (var window in dockPanel1.FloatWindows.ToList())
                    window.Dispose();
                this.panel2.Controls.Clear();

                dockPanel1 = new DockPanel();
                this.dockPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
                this.dockPanel1.DockBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(57)))), ((int)(((byte)(85)))));
                this.dockPanel1.Location = new System.Drawing.Point(0, 0);
                this.dockPanel1.Name = "dockPanel1";
                this.dockPanel1.Padding = new System.Windows.Forms.Padding(6);
                this.dockPanel1.ShowAutoHideContentOnHover = false;
                this.dockPanel1.TabIndex = 0;
                this.dockPanel1.Theme = this.vS2015BlueTheme1;
                this.panel2.Controls.Add(this.dockPanel1);
                for (int i = 0; i < ChartFrm.Count; i++)
                {
                    if (((Form)ChartFrm[i]).Text == GlobalTool.SumData)
                    {
                        ((WeifenLuo.WinFormsUI.Docking.DockContent)ChartFrm[i]).Show(this.dockPanel1, DockState.DockBottom);
                    }
                    else if (((Form)ChartFrm[i]).Text == GlobalTool.TotalRank)
                    {
                        ((WeifenLuo.WinFormsUI.Docking.DockContent)ChartFrm[i]).Show(this.dockPanel1, DockState.DockRight);
                    }
                    else if (((Form)ChartFrm[i]).Text == GlobalTool.RightRank || ((Form)ChartFrm[i]).Text == GlobalTool.LeftRank)
                    {
                        ((WeifenLuo.WinFormsUI.Docking.DockContent)ChartFrm[i]).Show(this.dockPanel1, DockState.DockRightAutoHide);
                    }
                    else
                    {
                        ((WeifenLuo.WinFormsUI.Docking.DockContent)ChartFrm[i]).Show(this.dockPanel1, DockState.Document);
                    }
                }
            }
            else
            {
                for (int i = 0; i < ChartFrm.Count; i++)
                {
                    ((WeifenLuo.WinFormsUI.Docking.DockContent)ChartFrm[i]).DockStateChanged -= FrmDataShow_DockStateChanged;
                }

                UpdateForms();

                this.panel2.Controls.Clear();
                dockPanel1 = new DockPanel();
                this.dockPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
                this.dockPanel1.DockBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(57)))), ((int)(((byte)(85)))));
                this.dockPanel1.Location = new System.Drawing.Point(0, 0);
                this.dockPanel1.Name = "dockPanel1";
                this.dockPanel1.Padding = new System.Windows.Forms.Padding(6);
                this.dockPanel1.ShowAutoHideContentOnHover = false;
                this.dockPanel1.TabIndex = 0;
                this.dockPanel1.Theme = this.vS2015BlueTheme1;
                this.panel2.Controls.Add(this.dockPanel1);
                dockPanel1.LoadFromXml(LayOutFile, m_deserializeDockContent);
            }

            CurrentLayOutFile = LayOutFile;

            FolatFrm.Clear();
            for (int i = 0; i < ChartFrm.Count; i++)
            {
                ((WeifenLuo.WinFormsUI.Docking.DockContent)ChartFrm[i]).DockStateChanged += FrmDataShow_DockStateChanged;
                ((WeifenLuo.WinFormsUI.Docking.DockContent)ChartFrm[i]).CloseButton = false;

                if (((WeifenLuo.WinFormsUI.Docking.DockContent)ChartFrm[i]).DockState == DockState.Float)
                {
                    FolatFrm.Add(ChartFrm[i]);
                }
            }
        }

        public void UpdateForms()
        {
            try
            {
                if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.TotalRank)) == null)
                    ChartFrm.Add(new FrmDataShowTotoalDgv(GlobalTool.TotalRank));
                if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.RightRank)) == null)
                    ChartFrm.Add(new FrmRightTestDgv(GlobalTool.RightRank));
                if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.LeftRank)) == null)
                    ChartFrm.Add(new FrmLeftTestDgv(GlobalTool.LeftRank));
                if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.SumData)) == null)
                    ChartFrm.Add(new FrmAllDataDgv(GlobalTool.SumData));

                #region 右平台
                if (RightTestQueue.SkipTestEnable != "ON")
                {
                    #region LIV
                    if (RightTestQueue.IfSweepEnable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_IfSweep)) == null)
                        {
                            ChartFrm.Add(new FrmLIV_Right(GlobalTool.R_IfSweep));
                            ChartFrm.Add(new FrmLIVBIL_Right(GlobalTool.R_BackIfSweep));
                        }
                    }
                    if (RightTestQueue.IfSweepEnable2 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_VmStep1)) == null)
                        {
                            ChartFrm.Add(new FrmLIV_Right2(GlobalTool.R_VmStep1));
                            ChartFrm.Add(new FrmLIVBIL_Right2(GlobalTool.R_VmStep1_Back));
                        }

                    }
                    if (RightTestQueue.IfSweepEnable3 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_VmStep2)) == null)
                        {
                            ChartFrm.Add(new FrmLIV_Right3(GlobalTool.R_VmStep2));
                            ChartFrm.Add(new FrmLIVBIL_Right3(GlobalTool.R_VmStep2_Back));
                        }

                    }
                    if (RightTestQueue.IfSweepEnable4 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_VmStep3)) == null)
                        {
                            ChartFrm.Add(new FrmLIV_Right4(GlobalTool.R_VmStep3));
                            ChartFrm.Add(new FrmLIVBIL_Right4(GlobalTool.R_VmStep3_Back));
                        }

                    }
                    #endregion

                    #region EML

                    if (RightTestQueue.EMLEnale == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_VmSweep1)) == null)
                            ChartFrm.Add(new FrmEA_Right(GlobalTool.R_VmSweep1));
                    }
                    if (RightTestQueue.EMLEnale2 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_VmSweep2)) == null)
                            ChartFrm.Add(new FrmEA_Right2(GlobalTool.R_VmSweep2));
                    }
                    if (RightTestQueue.EMLEnale3 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_VmSweep3)) == null)
                            ChartFrm.Add(new FrmEA_Right3(GlobalTool.R_VmSweep3));
                    }

                    #endregion

                    #region SOA

                    if (RightTestQueue.SOAEnale == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_SOASweep1)) == null)
                            ChartFrm.Add(new FrmSOA_Right(GlobalTool.R_SOASweep1));
                    }

                    if (RightTestQueue.SOAEnale2 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_SOASweep2)) == null)
                            ChartFrm.Add(new FrmSOA_Right2(GlobalTool.R_SOASweep2));
                    }
                    if (RightTestQueue.SOAEnale3 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_SOASweep3)) == null)
                            ChartFrm.Add(new FrmSOA_Right3(GlobalTool.R_SOASweep3));
                    }

                    #endregion

                    #region Spectrum

                    if (RightTestQueue.Spectrum1Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_OSA1)) == null)
                            ChartFrm.Add(new FrmOSA_Right1(GlobalTool.R_OSA1));
                    }
                    if (RightTestQueue.Spectrum2Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_OSA2)) == null)
                            ChartFrm.Add(new FrmOSA_Right2(GlobalTool.R_OSA2));
                    }
                    if (RightTestQueue.Spectrum3Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_OSA3)) == null)
                            ChartFrm.Add(new FrmOSA_Right3(GlobalTool.R_OSA3));
                    }
                    if (RightTestQueue.Spectrum4Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_OSA4)) == null)
                            ChartFrm.Add(new FrmOSA_Right4(GlobalTool.R_OSA4));
                    }
                    if (RightTestQueue.Spectrum5Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.R_OSA5)) == null)
                            ChartFrm.Add(new FrmOSA_Right5(GlobalTool.R_OSA5));
                    }

                    #endregion

                    #region FFP

                    if (RightTestQueue.FFP_H == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.FFH)) == null)
                            ChartFrm.Add(new FrmFFH(GlobalTool.FFH));
                    }

                    if (RightTestQueue.FFP_V == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.FFV)) == null)
                            ChartFrm.Add(new FrmFFV(GlobalTool.FFV));
                    }

                    #endregion
                }


                #endregion

                if (LeftTestQueue.SkipTestEnable != "ON")
                {
                    #region LIV

                    if (LeftTestQueue.IfSweepEnable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_IfSweep)) == null)
                        {
                            ChartFrm.Add(new FrmLIV_Left(GlobalTool.L_IfSweep));
                            ChartFrm.Add(new FrmLIVBIL_Left(GlobalTool.L_BackIfSweep));
                        }
                    }
                    if (LeftTestQueue.IfSweepEnable2 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_VmStep1)) == null)
                        {
                            ChartFrm.Add(new FrmLIV_Left2(GlobalTool.L_VmStep1));
                            ChartFrm.Add(new FrmLIVBIL_Left2(GlobalTool.L_VmStep1_Back));
                        }
                    }
                    if (LeftTestQueue.IfSweepEnable3 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_VmStep2)) == null)
                        {
                            ChartFrm.Add(new FrmLIV_Left3(GlobalTool.L_VmStep2));
                            ChartFrm.Add(new FrmLIVBIL_Left3(GlobalTool.L_VmStep2_Back));
                        }

                    }
                    if (LeftTestQueue.IfSweepEnable4 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_VmStep3)) == null)
                        {
                            ChartFrm.Add(new FrmLIV_Left4(GlobalTool.L_VmStep3));
                            ChartFrm.Add(new FrmLIVBIL_Left4(GlobalTool.L_VmStep3_Back));
                        }

                    }

                    #endregion

                    #region EML

                    if (LeftTestQueue.EMLEnale == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_VmSweep1)) == null)
                            ChartFrm.Add(new FrmEA_Left(GlobalTool.L_VmSweep1));
                    }
                    if (LeftTestQueue.EMLEnale2 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_VmSweep2)) == null)
                            ChartFrm.Add(new FrmEA_Left2(GlobalTool.L_VmSweep2));
                    }
                    if (LeftTestQueue.EMLEnale3 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_VmSweep3)) == null)
                            ChartFrm.Add(new FrmEA_Left3(GlobalTool.L_VmSweep3));
                    }

                    #endregion

                    #region SOA

                    if (LeftTestQueue.SOAEnale == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_SOASweep1)) == null)
                            ChartFrm.Add(new FrmSOA_Left(GlobalTool.L_SOASweep1));
                    }

                    if (LeftTestQueue.SOAEnale2 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_SOASweep2)) == null)
                            ChartFrm.Add(new FrmSOA_Left2(GlobalTool.L_SOASweep2));
                    }
                    if (LeftTestQueue.SOAEnale3 == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_SOASweep3)) == null)
                            ChartFrm.Add(new FrmSOA_Left3(GlobalTool.L_SOASweep3));
                    }

                    #endregion

                    #region Spectrum

                    if (LeftTestQueue.Spectrum1Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_OSA1)) == null)
                            ChartFrm.Add(new FrmOSA_Left1(GlobalTool.L_OSA1));
                    }
                    if (LeftTestQueue.Spectrum2Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_OSA2)) == null)
                            ChartFrm.Add(new FrmOSA_Left2(GlobalTool.L_OSA2));
                    }
                    if (LeftTestQueue.Spectrum3Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_OSA3)) == null)
                            ChartFrm.Add(new FrmOSA_Left3(GlobalTool.L_OSA3));
                    }
                    if (LeftTestQueue.Spectrum4Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_OSA4)) == null)
                            ChartFrm.Add(new FrmOSA_Left4(GlobalTool.L_OSA4));
                    }
                    if (LeftTestQueue.Spectrum5Enable == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_OSA5)) == null)
                            ChartFrm.Add(new FrmOSA_Left5(GlobalTool.L_OSA5));
                    }

                    #endregion

                    #region FFP

                    if (LeftTestQueue.FFP_H == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_FFH)) == null)
                            ChartFrm.Add(new FrmFFH_Left(GlobalTool.L_FFH));
                    }

                    if (LeftTestQueue.FFP_V == "ON")
                    {
                        if (ChartFrm.Find(e => ((Form)e).Text == (GlobalTool.L_FFV)) == null)
                            ChartFrm.Add(new FrmFFV_Left(GlobalTool.L_FFV));
                    }

                    #endregion
                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }
        }

        private void FrmDataShow_DockStateChanged(object sender, EventArgs e)
        {
            if (((WeifenLuo.WinFormsUI.Docking.DockContent)sender).DockState != DockState.Float)
            {
                for (int i = 0; i < FolatFrm.Count; i++)
                {
                    if (((WeifenLuo.WinFormsUI.Docking.DockContent)FolatFrm[i]) != ((WeifenLuo.WinFormsUI.Docking.DockContent)sender))
                    {
                        if (((WeifenLuo.WinFormsUI.Docking.DockContent)FolatFrm[i]).DockState == DockState.Float)
                            ((WeifenLuo.WinFormsUI.Docking.DockContent)FolatFrm[i]).DockState = ((WeifenLuo.WinFormsUI.Docking.DockContent)sender).DockState;
                    }
                }
            }
            else
            {
                for (int i = 0; i < FolatFrm.Count; i++)
                {
                    try
                    {
                        // if (((WeifenLuo.WinFormsUI.Docking.DockContent)FolatFrm[i]).DockState == DockState.Hidden)
                        ((WeifenLuo.WinFormsUI.Docking.DockContent)FolatFrm[i]).DockState = DockState.Float;
                    }
                    catch
                    { }
                }

            }
        }

        private void CloseAllDocuments()
        {
            if (dockPanel1.DocumentStyle == DocumentStyle.SystemMdi)
            {
                foreach (Form form in MdiChildren)
                    form.Close();
            }
            else
            {
                foreach (IDockContent document in
                    dockPanel1.DocumentsToArray())
                {
                    // IMPORANT: dispose all panes.
                    document.DockHandler.DockPanel = null;
                    document.DockHandler.Close();
                }
            }
        }
        private IDockContent GetContentFromPersistString(string persistString)
        {
            if (persistString == typeof(FrmFFH_Left).ToString())
                return ((FrmFFH_Left)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_FFH));
            if (persistString == typeof(FrmFFV_Left).ToString())
                return ((FrmFFV_Left)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_FFV));

            if (persistString == typeof(FrmFFH).ToString())
                return ((FrmFFH)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.FFH));
            if (persistString == typeof(FrmFFV).ToString())
                return ((FrmFFV)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.FFV));
            if (persistString == typeof(FrmLIV_Right).ToString())
                return ((FrmLIV_Right)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_IfSweep));
            else if (persistString == typeof(FrmLIV_Right2).ToString())
                return ((FrmLIV_Right2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_VmStep1));
            else if (persistString == typeof(FrmLIV_Right3).ToString())
                return ((FrmLIV_Right3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_VmStep2));
            else if (persistString == typeof(FrmLIV_Left).ToString())
                return ((FrmLIV_Left)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_IfSweep));
            else if (persistString == typeof(FrmLIV_Left2).ToString())
                return ((FrmLIV_Left2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_VmStep1));
            else if (persistString == typeof(FrmLIV_Left3).ToString())
                return ((FrmLIV_Left3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_VmStep2));
            else if (persistString == typeof(FrmEA_Right).ToString())
                return ((FrmEA_Right)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_VmSweep1));
            else if (persistString == typeof(FrmEA_Right2).ToString())
                return ((FrmEA_Right2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_VmSweep2));
            else if (persistString == typeof(FrmEA_Right3).ToString())
                return ((FrmEA_Right3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_VmSweep3));
            else if (persistString == typeof(FrmEA_Left).ToString())
                return ((FrmEA_Left)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_VmSweep1));
            else if (persistString == typeof(FrmEA_Left2).ToString())
                return ((FrmEA_Left2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_VmSweep2));
            else if (persistString == typeof(FrmEA_Left3).ToString())
                return ((FrmEA_Left3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_VmSweep3));
            else if (persistString == typeof(FrmSOA_Right).ToString())
                return ((FrmSOA_Right)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_SOASweep1));
            else if (persistString == typeof(FrmSOA_Right2).ToString())
                return ((FrmSOA_Right2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_SOASweep2));
            else if (persistString == typeof(FrmSOA_Right3).ToString())
                return ((FrmSOA_Right3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_SOASweep3));
            else if (persistString == typeof(FrmSOA_Left).ToString())
                return ((FrmSOA_Left)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_SOASweep1));
            else if (persistString == typeof(FrmSOA_Left2).ToString())
                return ((FrmSOA_Left2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_SOASweep2));
            else if (persistString == typeof(FrmSOA_Left3).ToString())
                return ((FrmSOA_Left3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_SOASweep3));
            else if (persistString == typeof(FrmOSA_Right1).ToString())
                return ((FrmOSA_Right1)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA1));
            else if (persistString == typeof(FrmOSA_Right2).ToString())
                return ((FrmOSA_Right2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA2));
            else if (persistString == typeof(FrmOSA_Right3).ToString())
                return ((FrmOSA_Right3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA3));
            else if (persistString == typeof(FrmOSA_Right4).ToString())
                return ((FrmOSA_Right4)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA4));
            else if (persistString == typeof(FrmOSA_Right5).ToString())
                return ((FrmOSA_Right5)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA5));
            else if (persistString == typeof(FrmOSA_Left1).ToString())
                return ((FrmOSA_Left1)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA1));
            else if (persistString == typeof(FrmOSA_Left2).ToString())
                return ((FrmOSA_Left2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA2));
            else if (persistString == typeof(FrmOSA_Left3).ToString())
                return ((FrmOSA_Left3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA3));
            else if (persistString == typeof(FrmOSA_Left4).ToString())
                return ((FrmOSA_Left4)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA4));
            else if (persistString == typeof(FrmOSA_Left5).ToString())
                return ((FrmOSA_Left5)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA5));
            else if (persistString == typeof(FrmDataShowTotoalDgv).ToString())
                return ((FrmDataShowTotoalDgv)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.TotalRank));
            else if (persistString == typeof(FrmRightTestDgv).ToString())
                return ((FrmRightTestDgv)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.RightRank));
            else if (persistString == typeof(FrmLeftTestDgv).ToString())
                return ((FrmLeftTestDgv)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.LeftRank));
            else if (persistString == typeof(FrmAllDataDgv).ToString())
                return ((FrmAllDataDgv)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.SumData));
            else if (persistString == typeof(FrmLIVBIL_Right).ToString())
                return ((FrmLIVBIL_Right)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_BackIfSweep));
            else if (persistString == typeof(FrmLIVBIL_Right2).ToString())
                return ((FrmLIVBIL_Right2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_VmStep1_Back));
            else if (persistString == typeof(FrmLIVBIL_Right3).ToString())
                return ((FrmLIVBIL_Right3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_VmStep2_Back));
            else if (persistString == typeof(FrmLIVBIL_Left).ToString())
                return ((FrmLIVBIL_Left)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_BackIfSweep));
            else if (persistString == typeof(FrmLIVBIL_Left2).ToString())
                return ((FrmLIVBIL_Left2)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_VmStep1_Back));
            else if (persistString == typeof(FrmLIVBIL_Left3).ToString())
                return ((FrmLIVBIL_Left3)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_VmStep2_Back));
            else if (persistString == typeof(FrmLIVBIL_Right4).ToString())
                return ((FrmLIVBIL_Right4)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_VmStep3_Back));
            else if (persistString == typeof(FrmLIVBIL_Left4).ToString())
                return ((FrmLIVBIL_Left4)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_VmStep3_Back));
            else if (persistString == typeof(FrmLIV_Right4).ToString())
                return ((FrmLIV_Right4)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_VmStep3));
            else if (persistString == typeof(FrmLIV_Left4).ToString())
                return ((FrmLIV_Left4)ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_VmStep3));

            else
            {
                return null;
            }
        }

        private void FrmDataShow_FormClosed(object sender, FormClosedEventArgs e)
        {
            CloseAllDocuments();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (CurrentLayOutFile != string.Empty)
                    UpdateLayOut(CurrentLayOutFile);
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (MyMessageBox.Show("即将【清空】所有界面内容，并恢复默认状态，是否继续执行？", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    UpdateLayOut("");
                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }
        }
    }
}
