
using Aspose.Cells;
using MathNet.Numerics.Statistics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml;
using System.Xml.Serialization;

namespace Smart_Die_Test.测试条件设定
{
    public partial class 测试条件设定界面 : Form
    {
        List<Spectrum> RightListSpectrum = new List<Spectrum>();
        List<Spectrum> LeftListSpectrum = new List<Spectrum>();

        public bool IsTestPlanEditEnable = true;

        public string MDBFilePath = "";
        public 测试条件设定界面()
        {
            InitializeComponent();
            //GlobalTool.SysIni.IsDivergeLAxisEnable = true;
            //GlobalTool.SysIni.IsTestPlanEditEnable = true;

            if (!GlobalTool.SysIni.IsDivergeLAxisEnable)//by_yxg_20250601:开放左工为测试
            {
                measurentChose2.cbx_FFVEnable.Enabled = false;
                measurentChose2.cbx_FFHEnable.Enabled = false;
                measurentChose2.cbx_SkipTestEnable.Text = "ON";//Brain 20241119
                measurentChose2.cbx_SkipTestEnable.Enabled = false;//Brain 20241119
            }

            RightListSpectrum.Add(spectrum1);
            RightListSpectrum.Add(spectrum2);
            RightListSpectrum.Add(spectrum3);
            RightListSpectrum.Add(spectrum4);
            RightListSpectrum.Add(spectrum10);
            LeftListSpectrum.Add(spectrum5);
            LeftListSpectrum.Add(spectrum6);
            LeftListSpectrum.Add(spectrum7);
            LeftListSpectrum.Add(spectrum8);
            LeftListSpectrum.Add(spectrum9);

        }

        private void 测试条件设定界面_Load(object sender, EventArgs e)
        {
            
            try
            {
                if (false)//左工位是否启用
                {
                    tabControl1.TabPages.Remove(tabPage17);//Brain 20241119
                    tabControl1.TabPages.Remove(tabPage3);//Brain 20241119
                    tabControl1.TabPages.Remove(tabPage5);//Brain 20241119
                    tabControl1.TabPages.Remove(tabPage20);//Brain 20241119
                }
                tabControl1.TabPages.Remove(tabPage12); // zxf 20241206
                tabControl1.TabPages.Remove(tabPage18);//Brain 20241119
                tabControl1.TabPages.Remove(tabPage19);//Brain 20241119
                tabControl1.TabPages.Remove(tabPage8);//Brain 20241119
                tabControl1.TabPages.Remove(tabPage10);//Brain 20241119
                tabControl1.TabPages.Remove(tabPage15);//Brain 20241119
                tabControl1.TabPages.Remove(tabPage14);//Brain 20241119

                button3.Visible = GlobalTool.SysIni.IsTestPlanEditEnable;
                button4.Visible = GlobalTool.SysIni.IsTestPlanEditEnable;
                button5.Visible = GlobalTool.SysIni.IsTestPlanEditEnable;
                button6.Visible = GlobalTool.SysIni.IsTestPlanEditEnable;
                button9.Visible = GlobalTool.SysIni.IsTestPlanEditEnable;
                groupBox2.Visible = GlobalTool.SysIni.IsTestPlanEditEnable;

                //label2.Visible = GlobalTool.SysIni.TOModeEnable;
                //label11.Visible = GlobalTool.SysIni.TOModeEnable;
                //nudToATec.Visible = GlobalTool.SysIni.TOModeEnable;
                //nudToBTec.Visible = GlobalTool.SysIni.TOModeEnable;

                //wstProbeBinding1.Visible = false;// GlobalTool.EquipSetting.IsRightMatSwitchEnable;
                //wstProbeBinding2.Visible = false;// GlobalTool.EquipSetting.IsLeftMatSwitchEnable;
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }




            dgv_Rank.Dock = DockStyle.Fill;
            dataGridView1.Visible = false;
            dgv_Rank.Visible = true;
            button2.Enabled = false;
            openFileDialog1.InitialDirectory = GlobalTool.MainTestPlanDir.FullName;
            openFileDialog2.InitialDirectory = GlobalTool.MainTestPlanDir.FullName;
            this.saveFileDialog1.InitialDirectory = GlobalTool.MainTestPlanDir.FullName;
            this.SaveFile.InitialDirectory = GlobalTool.MainTestPlanDir.FullName;

            Type dgvType = this.dataGridView1.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(this.dataGridView1, true, null);
            pi.SetValue(this.dgv_Rank, true, null);

            pi.SetValue(this.dataGridView2, true, null);
            pi.SetValue(this.dataGridView11, true, null);

            dataGridView1.Controls.Add(comboBox1);
            dgv_Rank.Controls.Add(comboBox3);

            //if (收纳配置.Instance.IsHandleCreated) // zxf 20241206
            //{
            //    if (收纳配置.Instance.IsDisposed == false)
            //    {
            //        收纳配置.Instance.Dispose();
            //    }
            //}

            //收纳配置.Instance.TopLevel = false;
            //收纳配置.Instance.FormBorderStyle = FormBorderStyle.None;
            //收纳配置.Instance.Dock = DockStyle.Fill;
            //tabPage12.Controls.Add((Control)收纳配置.Instance);
            //收纳配置.Instance.Show();
            //收纳配置.Instance.Initial();

            splitContainer5.Panel1Collapsed = false;
            splitContainer5.Panel2Collapsed = true;

            dgv_Rank.Rows.Clear();
            dgv_Rank.Columns.Clear();
            dgv_Rank.AllowUserToAddRows = false;
            DataGridViewColumn Column11 = new DataGridViewColumn();
            Column11.Name = "ID";
            Column11.HeaderText = "ID";
            Column11.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column11.CellTemplate = new DataGridViewTextBoxCell();
            dgv_Rank.Columns.Add(Column11);
            DataGridViewColumn Column1 = new DataGridViewColumn();
            Column1.Name = "锁定";
            Column1.HeaderText = MultiLanguage.DefaultLanguage != "en" ? "锁定" : "Lock"; 
            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column1.CellTemplate = new DataGridViewCheckBoxCell();
            dgv_Rank.Columns.Add(Column1);
            for (int i = 0; i < Enum.GetNames(typeof(RankName)).Length; i++)
            {
                if (Enum.GetNames(typeof(RankName))[i] == RankName.NG.ToString()) continue;
                if (Enum.GetNames(typeof(RankName))[i] == RankName.NoUsed.ToString()) continue;
                DataGridViewColumn Column = new DataGridViewColumn();
                Column.Name = "项目" + (i + 1).ToString();
                Column.HeaderText = (MultiLanguage.DefaultLanguage != "en" ? "项目" : "Item")+ (i + 1).ToString();
                Column.CellTemplate = new DataGridViewTextBoxCell();
                Column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                Column.ReadOnly = true;
                dgv_Rank.Columns.Add(Column);
                DataGridViewColumn Column2 = new DataGridViewColumn();
                Column2.Name = "判定" + (i + 1).ToString();
                Column2.HeaderText = (MultiLanguage.DefaultLanguage != "en" ? "判定" : "Judge") + (i + 1).ToString(); 
                Column2.CellTemplate = new DataGridViewCheckBoxCell();
                Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dgv_Rank.Columns.Add(Column2);
                DataGridViewColumn Column3 = new DataGridViewColumn();
                Column3.Name = Enum.GetNames(typeof(RankName))[i] + "_下限";
                Column3.HeaderText = Enum.GetNames(typeof(RankName))[i] + (MultiLanguage.DefaultLanguage != "en" ? "_下限" : "_LoLimit"); 
                Column3.CellTemplate = new DataGridViewTextBoxCell();
                dgv_Rank.Columns.Add(Column3);
                DataGridViewColumn Column4 = new DataGridViewColumn();
                Column4.Name = Enum.GetNames(typeof(RankName))[i] + "_上限";
                Column4.HeaderText = Enum.GetNames(typeof(RankName))[i] + (MultiLanguage.DefaultLanguage != "en" ? "_上限" : "_UpLimit");
                Column4.CellTemplate = new DataGridViewTextBoxCell();
                dgv_Rank.Columns.Add(Column4);
            }
            for (int i = 0; i < dgv_Rank.ColumnCount; i++)
            {
                dgv_Rank.Columns[i].SortMode = DataGridViewColumnSortMode.Programmatic;
            }


            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
            dataGridView1.AllowUserToAddRows = false;
            DataGridViewColumn Column12 = new DataGridViewColumn();
            Column12.Name = "ID";
            Column12.HeaderText = "ID";
            Column12.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column12.CellTemplate = new DataGridViewTextBoxCell();
            dataGridView1.Columns.Add(Column12);
            DataGridViewColumn Column13 = new DataGridViewColumn();
            Column13.Name = "锁定";
            Column13.HeaderText = MultiLanguage.DefaultLanguage != "en" ? "锁定" : "Lock";
            Column13.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column13.CellTemplate = new DataGridViewCheckBoxCell();
            dataGridView1.Columns.Add(Column13);

            for (int i = 0; i < Enum.GetNames(typeof(RankName)).Length; i++)
            {
                if (Enum.GetNames(typeof(RankName))[i] == RankName.NG.ToString()) continue;
                if (Enum.GetNames(typeof(RankName))[i] == RankName.NoUsed.ToString()) continue;
                DataGridViewColumn Column = new DataGridViewColumn();
                Column.Name = "项目" + (i + 1).ToString();
                Column.HeaderText = (MultiLanguage.DefaultLanguage != "en" ? "项目" : "Item") + (i + 1).ToString();
                Column.CellTemplate = new DataGridViewTextBoxCell();
                Column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                Column.ReadOnly = true;
                dataGridView1.Columns.Add(Column);
                DataGridViewColumn Column2 = new DataGridViewColumn();
                Column2.Name = "判定" + (i + 1).ToString();
                Column2.HeaderText = (MultiLanguage.DefaultLanguage != "en" ? "判定" : "Judge");
                Column2.CellTemplate = new DataGridViewCheckBoxCell();
                Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dataGridView1.Columns.Add(Column2);
                DataGridViewColumn Column3 = new DataGridViewColumn();
                Column3.Name = Enum.GetNames(typeof(RankName))[i] + "_下限";
                Column3.HeaderText = Enum.GetNames(typeof(RankName))[i] + (MultiLanguage.DefaultLanguage != "en" ? "_下限" : "_LoLimit");
                Column3.CellTemplate = new DataGridViewTextBoxCell();
                dataGridView1.Columns.Add(Column3);
                DataGridViewColumn Column4 = new DataGridViewColumn();
                Column4.Name = Enum.GetNames(typeof(RankName))[i] + "_上限";
                Column4.HeaderText = Enum.GetNames(typeof(RankName))[i] + (MultiLanguage.DefaultLanguage != "en" ? "_上限" : "_UpLimit");
                Column4.CellTemplate = new DataGridViewTextBoxCell();
                dataGridView1.Columns.Add(Column4);
            }
            for (int i = 0; i < dataGridView1.ColumnCount; i++)
            {
                dataGridView1.Columns[i].SortMode = DataGridViewColumnSortMode.Programmatic;
            }

            if (MDBFilePath != "")
            {
                try
                {
                    DataSet dss = new DataSet();
                    using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + MDBFilePath))
                    {
                        conn.Open();
                        OleDbCommand com = conn.CreateCommand();
                        string sql = "select  * from  Others ";
                        OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                        od.Fill(dss);
                        conn.Close();
                    }
                    byte[] tmp = (byte[])dss.Tables[0].Rows[0][4];
                    string testPlanPath = GlobalTool.GetLocalFile(tmp, "TestPlan-Temp");
                    if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref CURRENTPARAMETER, testPlanPath))
                    {
                        byte[] tmp1 = (byte[])dss.Tables[0].Rows[0][2];
                        CURRENTPARAMETER.TestItemCorrraltionFile = GlobalTool.GetLocalFile(tmp1, "relative-Temp", ".semight");
                        label3.Text = testPlanPath;
                        UpdateConfigToUI();
                    }
                }
                catch (Exception exception)
                {
                    MyMessageBox.Show(exception.Message);
                }
            }
        }





        TestPlanParmeter CURRENTPARAMETER = new TestPlanParmeter();
        public void LoadXml(string xmlfile)
        {

            this.label1.Text = xmlfile;
            try
            {
                if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref CURRENTPARAMETER, xmlfile))
                {
                    button2.Enabled = true;
                    label3.Text = xmlfile;

                    UpdateConfigToUI();


                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.label1.Text = openFileDialog1.FileName;

                if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref CURRENTPARAMETER, openFileDialog1.FileName))
                {
                    label3.Text = openFileDialog1.FileName;

                    UpdateConfigToUI();

                    button2.Enabled = true;

                }
            }
        }

        public void UpdateConfigToUI()
        {
            checkBox2.Checked = CURRENTPARAMETER.IsNeedForceOCRManualCheck;
            checkBox1.Checked = CURRENTPARAMETER.IsNeedtoQueryCoSID;
            ckIsOnlyForWafferToWafferCanCalDelta.Checked = CURRENTPARAMETER . IsOnlyForWafferToWafferCanCalDelta;//Brain  20250411
            ckOCRByDataBase.Checked = CURRENTPARAMETER.OCRByDataBase;
            lmtVrLD1.SetParamter(CURRENTPARAMETER.RightLMTVrLDParamter);
            lmtVrLD2.SetParamter(CURRENTPARAMETER.LeftLMTVrLDParamter);

            Right_Mpdiv1.SetParamter(CURRENTPARAMETER.RightLMTMPDForwardIV);
            Right_Mpdiv2.SetParamter(CURRENTPARAMETER.RightLMTMPDBackwardIV);
            Left_Mpdiv1.SetParamter(CURRENTPARAMETER.LeftLMTMPDForwardIV);
            Left_Mpdiv2.SetParamter(CURRENTPARAMETER.LeftLMTMPDBackwardIV);

            volt_Sweep1.SetParamter(CURRENTPARAMETER.RightVfParameter);
            volt_Sweep2.SetParamter(CURRENTPARAMETER.LeftVfParameter);


            //wstProbeBinding1.SetParamter(CURRENTPARAMETER.RightProbeBinding);
            //wstProbeBinding2.SetParamter(CURRENTPARAMETER.LeftProbeBinding);

            //IpdrEA1.SetParamter(CURRENTPARAMETER.RightIpdrEA);
            //IpdrEA3.SetParamter(CURRENTPARAMETER.RightIpdr2EA);
            //RsEA1.SetParamter(CURRENTPARAMETER.RightRsEA);
            //RsSOA1.SetParamter(CURRENTPARAMETER.RightRsSOA);
            //RightEARO1.SetParamter(CURRENTPARAMETER.RightRoFixEA);
            //RightEARO2.SetParamter(CURRENTPARAMETER.RightRo2FixEA);
            SvfLD1.SetParamter(CURRENTPARAMETER.RightSvfLD);
            //IpdrEA2.SetParamter(CURRENTPARAMETER.LeftIpdrEA);
            //IpdrEA4.SetParamter(CURRENTPARAMETER.LeftIpdr2EA);
            //RsEA2.SetParamter(CURRENTPARAMETER.LeftRsEA);
            //RsSOA2.SetParamter(CURRENTPARAMETER.LeftRsSOA);
            //LeftEARO1.SetParamter(CURRENTPARAMETER.LeftRoFixEA);
            //LeftEARO2.SetParamter(CURRENTPARAMETER.LeftRo2FixEA);
            SvfLD2.SetParamter(CURRENTPARAMETER.LeftSvfLD);

            measurentChose1.SetParamter(CURRENTPARAMETER.RightStageMeasSequence);
            //CURRENTPARAMETER.LeftStageMeasSequence.SkipTestEnable = "ON";
            measurentChose2.SetParamter(CURRENTPARAMETER.LeftStageMeasSequence);

            RightifSweep1.SetParamter(CURRENTPARAMETER.RightLIVSweep);
            RightLIVSweepFine.SetParamter(CURRENTPARAMETER.RightLIVSweepFine);
            RightifSweep2.SetParamter(CURRENTPARAMETER.RightLIVSweep2);
            RightifSweep3.SetParamter(CURRENTPARAMETER.RightLIVSweep3);
            RightifSweep4.SetParamter(CURRENTPARAMETER.RightLIVSweep4);

            LeftifSweep1.SetParamter(CURRENTPARAMETER.LeftLIVSweep);
            LeftLIVSweepFine.SetParamter(CURRENTPARAMETER.LeftLIVSweepFine);
            LeftifSweep2.SetParamter(CURRENTPARAMETER.LeftLIVSweep2);
            LeftifSweep3.SetParamter(CURRENTPARAMETER.LeftLIVSweep3);
            LeftifSweep4.SetParamter(CURRENTPARAMETER.LeftLIVSweep4);

            //IrLD1.SetParamter(CURRENTPARAMETER.RightIrLD);
            //IrLD2.SetParamter(CURRENTPARAMETER.LeftIrLD);
            //VrLD1.SetParamter(CURRENTPARAMETER.RightVfLD);
            //VrLD2.SetParamter(CURRENTPARAMETER.LeftVfLD);
            //spectrumWideSpan1.SetParameter(CURRENTPARAMETER.RightSpectrumWidSpan);
            //spectrumWideSpan2.SetParameter(CURRENTPARAMETER.LeftSpectrumWidSpan);
            RightIfSweepSoomth.SetParamter(CURRENTPARAMETER.RightSoomthParameter);
            LeftIfSweepSoomth.SetParamter(CURRENTPARAMETER.LeftSoomthParameter);

            //  checkBox1.Checked = CURRENTPARAMETER.IsAutoMidfiyPdSeed;
            //  checkBox2.Checked = CURRENTPARAMETER.IsUpdatePffb;

            RighteaSweep1.SetParamter(CURRENTPARAMETER.RightEA);
            LefteaSweep1.SetParamter(CURRENTPARAMETER.LeftEA);
            RightsoaSweep1.SetParamter(CURRENTPARAMETER.RightSOA);
            LeftsoaSweep1.SetParamter(CURRENTPARAMETER.LeftSOA);

            RighteaSweep2.SetParamter(CURRENTPARAMETER.RightEA2);
            LefteaSweep2.SetParamter(CURRENTPARAMETER.LeftEA2);
            RightsoaSweep2.SetParamter(CURRENTPARAMETER.RightSOA2);
            LeftsoaSweep2.SetParamter(CURRENTPARAMETER.LeftSOA2);

            RighteaSweep3.SetParamter(CURRENTPARAMETER.RightEA3);
            LefteaSweep3.SetParamter(CURRENTPARAMETER.LeftEA3);
            RightsoaSweep3.SetParamter(CURRENTPARAMETER.RightSOA3);
            LeftsoaSweep3.SetParamter(CURRENTPARAMETER.LeftSOA3);

            RightEASweepSoomth.SetParamter(CURRENTPARAMETER.RightEASmoothParas);
            LeftEASweepSoomth.SetParamter(CURRENTPARAMETER.LeftEASmoothParas);

            RightEASweepSoomth2.SetParamter(CURRENTPARAMETER.RightEASmoothParas2);
            LeftEASweepSoomth2.SetParamter(CURRENTPARAMETER.LeftEASmoothParas2);

            RightEASweepSoomth3.SetParamter(CURRENTPARAMETER.RightEASmoothParas3);
            LeftEASweepSoomth3.SetParamter(CURRENTPARAMETER.LeftEASmoothParas3);

            RightSOASweepSoomth.SetParamter(CURRENTPARAMETER.RightSOASmoothParas);
            LeftSOASweepSoomth.SetParamter(CURRENTPARAMETER.LeftSOASmoothParas);

            RightSOASweepSoomth2.SetParamter(CURRENTPARAMETER.RightSOASmoothParas2);
            LeftSOASweepSoomth2.SetParamter(CURRENTPARAMETER.LeftSOASmoothParas2);

            RightSOASweepSoomth3.SetParamter(CURRENTPARAMETER.RightSOASmoothParas3);
            LeftSOASweepSoomth3.SetParamter(CURRENTPARAMETER.LeftSOASmoothParas3);

            RightIfSweepSoomth2.SetParamter(CURRENTPARAMETER.RightIfSmoothParas2);
            LeftIfSweepSoomth2.SetParamter(CURRENTPARAMETER.LeftIfSmoothParas2);

            RightIfSweepSoomth3.SetParamter(CURRENTPARAMETER.RightIfSmoothParas3);
            LeftIfSweepSoomth3.SetParamter(CURRENTPARAMETER.LeftIfSmoothParas3);

            RightIfSweepSoomth4.SetParamter(CURRENTPARAMETER.RightIfSmoothParas4);
            LeftIfSweepSoomth4.SetParamter(CURRENTPARAMETER.LeftIfSmoothParas4);

            fftSweep1.SetParameter(CURRENTPARAMETER.FFP_V);
            fftSweep2.SetParameter(CURRENTPARAMETER.FFP_H);
            ffpv_LS.SetParameter(CURRENTPARAMETER.Left_FFP_V);
            ffph_LS.SetParameter(CURRENTPARAMETER.Left_FFP_H);

            RightIfSweepGraph.SetParamter(CURRENTPARAMETER.RightIfSweepGraph);
            LeftIfSweepGraph.SetParamter(CURRENTPARAMETER.LeftIfSweepGraph);

            RightIfSweepGraph2.SetParamter(CURRENTPARAMETER.RightIfSweepGraph2);
            LeftIfSweepGraph2.SetParamter(CURRENTPARAMETER.LeftIfSweepGraph2);

            RightIfSweepGraph3.SetParamter(CURRENTPARAMETER.RightIfSweepGraph3);
            LeftIfSweepGraph3.SetParamter(CURRENTPARAMETER.LeftIfSweepGraph3);

            RightIfSweepGraph4.SetParamter(CURRENTPARAMETER.RightIfSweepGraph4);
            LeftIfSweepGraph4.SetParamter(CURRENTPARAMETER.LeftIfSweepGraph4);

            RightEASweepGraph.SetParamter(CURRENTPARAMETER.RightEASweepGraph);
            LeftEASweepGraph.SetParamter(CURRENTPARAMETER.LeftEASweepGraph);

            RightEASweepGraph2.SetParamter(CURRENTPARAMETER.RightEASweepGraph2);
            LeftEASweepGraph2.SetParamter(CURRENTPARAMETER.LeftEASweepGraph2);

            RightEASweepGraph3.SetParamter(CURRENTPARAMETER.RightEASweepGraph3);
            LeftEASweepGraph3.SetParamter(CURRENTPARAMETER.LeftEASweepGraph3);

            RightSOASweepGraph.SetParamter(CURRENTPARAMETER.RightSOASweepGraph);
            LeftSOASweepGraph.SetParamter(CURRENTPARAMETER.LeftSOASweepGraph);

            RightSOASweepGraph2.SetParamter(CURRENTPARAMETER.RightSOASweepGraph2);
            LeftSOASweepGraph2.SetParamter(CURRENTPARAMETER.LeftSOASweepGraph2);

            RightSOASweepGraph3.SetParamter(CURRENTPARAMETER.RightSOASweepGraph3);
            LeftSOASweepGraph3.SetParamter(CURRENTPARAMETER.LeftSOASweepGraph3);

            try
            {
                checkBox4.Checked = CURRENTPARAMETER.IsAutoChangeLayOut;
                label12.Text = CURRENTPARAMETER.LayoutFilePath;

                txt_TestRecipeRev.Text= CURRENTPARAMETER.TestRecipeRev ;
                txt_SpecRev.Text= CURRENTPARAMETER.SpecRev  ;
                txt_SpecRevDate.Text= CURRENTPARAMETER.SpecRevDate ;
            }
            catch
            { }

            for (int i = 0; i < CURRENTPARAMETER.RightSpectrumParameter.Count; i++)
            {
                try
                {
                    RightListSpectrum[i].SetParameter(CURRENTPARAMETER.RightSpectrumParameter[i]);
                }
                catch
                { }
            }
            for (int i = 0; i < CURRENTPARAMETER.LeftSpectrumParameter.Count; i++)
            {
                try
                {
                    LeftListSpectrum[i].SetParameter(CURRENTPARAMETER.LeftSpectrumParameter[i]);
                }
                catch
                { }
            }
            try
            {
                numericUpDown1.Value = (decimal)CURRENTPARAMETER.RightStationAWL;
                numericUpDown3.Value = (decimal)CURRENTPARAMETER.LeftStationAWL;



                double value1 = CURRENTPARAMETER.PoLimitRWstA;
                double value2 = CURRENTPARAMETER.PoLimitRWstB;

                if (CURRENTPARAMETER.OpticsSetR.Contains("50"))
                {
                    numericUpDown5.Value = Convert.ToDecimal(value1 * 2);
                }
                else if (CURRENTPARAMETER.OpticsSetR.Contains("10"))
                {
                    numericUpDown5.Value = Convert.ToDecimal(value1 * 10);
                }
                else
                {
                    numericUpDown5.Value = Convert.ToDecimal(value1);
                }

                comboBox4.Text = CURRENTPARAMETER.OpticsSetR;

                double value3 = CURRENTPARAMETER.PoLimitLWstA;
                double value4 = CURRENTPARAMETER.PoLimitLWstB;

                if (CURRENTPARAMETER.OpticsSetL.Contains("50"))
                {
                    numericUpDown7.Value = Convert.ToDecimal(value3 * 2);
                }
                else if (CURRENTPARAMETER.OpticsSetL.Contains("10"))
                {
                    numericUpDown7.Value = Convert.ToDecimal(value3 * 10);
                }
                else
                {
                    numericUpDown7.Value = Convert.ToDecimal(value3);
                }

                comboBox5.Text = CURRENTPARAMETER.OpticsSetL;

            }
            catch (Exception ex)
            { }

            try
            {
                numericUpDown_LeftATec.Value = (decimal)CURRENTPARAMETER.TecTemperature_LeftA;
                numericUpDown_RightATec.Value = (decimal)CURRENTPARAMETER.TecTemperature_RightA;

                nud_LeftNominalTec.Value = (decimal)CURRENTPARAMETER.Nominal_TecTemperature_LeftA;
                nud_RightNominalTec.Value = (decimal)CURRENTPARAMETER.Nominal_TecTemperature_RightA;


                checkBox3.Checked = CURRENTPARAMETER.IsAutoSwitchTemptrue;
                cbx_Classify.Checked = CURRENTPARAMETER.IsEnableJudg;
                cbx_ForceInput.Checked = CURRENTPARAMETER.ForceInputOCR;
            }
            catch (Exception e)
            {

            }

            try
            {

                textBox_PartNumber.Text = CURRENTPARAMETER.PartNumber;

                label8.Text = CURRENTPARAMETER.TestItemCorrraltionFile;

                RelativeCorrelationCfg correlationTemp = new RelativeCorrelationCfg();
                if (!IAutomationDevice.mGlobal.ToTryLoad<RelativeCorrelationCfg>(ref correlationTemp, CURRENTPARAMETER.TestItemCorrraltionFile))
                {
                    if (MyMessageBox.Show("测试项目校准文件获取失败，是否创建新文件？", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        IAutomationDevice.mGlobal.TryToSave<RelativeCorrelationCfg>(correlationTemp, CURRENTPARAMETER.TestItemCorrraltionFile);
                    }
                }

                CURRENTPARAMETER.RelativeCorrelation = correlationTemp;

                if (CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation == null || CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.Count <= 0)
                {
                    for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
                    {
                        CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.Add(new TestItemCorrelation() { TestItemName = Enum.GetNames(typeof(TestItemName))[i] });
                    }
                    for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
                    {
                        CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.Add(new TestItemCorrelation() { TestItemName = Enum.GetNames(typeof(TestItemName))[i] + "_2" });
                    }
                }

                if (CURRENTPARAMETER.RelativeCorrelation.PdSetting == null || CURRENTPARAMETER.RelativeCorrelation.PdSetting.Count <= 0)
                {
                    CURRENTPARAMETER.RelativeCorrelation.PdSetting = new List<PdSeedBindStation>()
                    {
                        new PdSeedBindStation(){Station = DATAStationAB.RightStageA},
                        new PdSeedBindStation(){Station = DATAStationAB.LeftStageA},
                    };
                }

                dataGridView4.DataSource = CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation;
                dataGridView3.DataSource = CURRENTPARAMETER.RelativeCorrelation.PdSetting;
            }
            catch (Exception exp)
            { }


            //try // zxf 20241206
            //{
            //    if (CURRENTPARAMETER.SheetAreaCollectIni == null)
            //        收纳配置.Instance._SheetAreaCollectIni = new cAearSettingCollection();
            //    else
            //        收纳配置.Instance._SheetAreaCollectIni = CURRENTPARAMETER.SheetAreaCollectIni;
            //    收纳配置.Instance.UpDateConfigToUI();
            //}
            //catch
            //{ }


            UpdateTestItemToUI();
            UpdateRankSpecToUI();

            //nudToATec.Value = (decimal)CURRENTPARAMETER.ToATemperature;
            //nudToBTec.Value = (decimal)CURRENTPARAMETER.ToBTemperature;

            cbx_Polarity.SelectedIndex = (int)CURRENTPARAMETER.Polarity;

            txtCurrentTestStep.Text = CURRENTPARAMETER.TestStep.ToString();
            txtCurrentTestStep_L.Text = CURRENTPARAMETER.TestStep_L.ToString();
            txt_QuerySNOperationInTDS.Text = CURRENTPARAMETER.QueryOperation;
            txt_QueryDataOperationInTDS.Text = CURRENTPARAMETER.QueryEachCOCDataOperation;
            chEnableQuerData.Checked = CURRENTPARAMETER.EnableQueryEachCOCData;

            txt_CheckOCROperationName.Text = CURRENTPARAMETER.CheckSNOperationName;
            cbx_EnableCheckSNList.Checked=CURRENTPARAMETER.IsCheckSNList;
            txt_ProductionFamilyName.Text = CURRENTPARAMETER.ProductionFamilyName;
            txt_OperationName_RS.Text = CURRENTPARAMETER.OperationName_RS;
            txt_OperationName_LS.Text = CURRENTPARAMETER.OperationName_LS;
            cbx_EnableGetFailureTable_RS.Checked = CURRENTPARAMETER.EnableFalureCode_RS;
            cbx_EnableGetFailureTable_LS.Checked = CURRENTPARAMETER.EnableFalureCode_LS;

            //InitialVectorView();

            if (CURRENTPARAMETER.FailureCode_R != null)
                dgv_FailureTable_R.DataSource = CURRENTPARAMETER.FailureCode_R.OutputList;
            if (CURRENTPARAMETER.FailureCode_L != null)
                dgv_FailureTable_L.DataSource = CURRENTPARAMETER.FailureCode_L.OutputList;
        }
        public void UpdateUIToConfig()
        {
            try
            {
                CURRENTPARAMETER.IsOnlyForWafferToWafferCanCalDelta = ckIsOnlyForWafferToWafferCanCalDelta.Checked;//Brain  20250411
                CURRENTPARAMETER.IsNeedForceOCRManualCheck = checkBox2.Checked;
                CURRENTPARAMETER.IsNeedtoQueryCoSID = checkBox1.Checked;
                CURRENTPARAMETER.TestStep = txtCurrentTestStep.Text;
                CURRENTPARAMETER.TestStep_L = txtCurrentTestStep_L.Text;
                CURRENTPARAMETER.QueryOperation = txt_QuerySNOperationInTDS.Text;
                CURRENTPARAMETER.CheckSNOperationName = txt_CheckOCROperationName.Text;
                CURRENTPARAMETER.RightLMTVrLDParamter = lmtVrLD1.GetParamter();
                CURRENTPARAMETER.LeftLMTVrLDParamter = lmtVrLD2.GetParamter();

                CURRENTPARAMETER.RightLMTMPDForwardIV= Right_Mpdiv1.GetParamter();
                CURRENTPARAMETER.RightLMTMPDBackwardIV= Right_Mpdiv2.GetParamter();
                CURRENTPARAMETER.LeftLMTMPDForwardIV = Left_Mpdiv1.GetParamter();
                CURRENTPARAMETER.LeftLMTMPDBackwardIV= Left_Mpdiv2.GetParamter();

                CURRENTPARAMETER.RightVfParameter = volt_Sweep1.GetParamter();
                CURRENTPARAMETER.LeftVfParameter = volt_Sweep2.GetParamter();

                CURRENTPARAMETER.QueryEachCOCDataOperation= txt_QueryDataOperationInTDS.Text  ;
                CURRENTPARAMETER.EnableQueryEachCOCData= chEnableQuerData.Checked  ;

                CURRENTPARAMETER.ProductionFamilyName = txt_ProductionFamilyName.Text;
                CURRENTPARAMETER.OperationName_RS = txt_OperationName_RS.Text;
                CURRENTPARAMETER.OperationName_LS = txt_OperationName_LS.Text;
                CURRENTPARAMETER.EnableFalureCode_RS = cbx_EnableGetFailureTable_RS.Checked;
                CURRENTPARAMETER.EnableFalureCode_LS = cbx_EnableGetFailureTable_LS.Checked;
                CURRENTPARAMETER.IsCheckSNList = cbx_EnableCheckSNList.Checked;

            }
            catch
            { }
            CURRENTPARAMETER.OCRByDataBase = ckOCRByDataBase.Checked;
            //CURRENTPARAMETER.RightProbeBinding = wstProbeBinding1.GetParamter();
            //CURRENTPARAMETER.LeftProbeBinding = wstProbeBinding2.GetParamter();

            //CURRENTPARAMETER.RightIpdrEA = IpdrEA1.GetParamter();
            //CURRENTPARAMETER.RightIpdr2EA = IpdrEA3.GetParamter();
            //CURRENTPARAMETER.RightRsEA = RsEA1.GetParamter();
            //CURRENTPARAMETER.RightRsSOA = RsSOA1.GetParamter();
            //CURRENTPARAMETER.RightRoFixEA = RightEARO1.GetParamter();
            //CURRENTPARAMETER.RightRo2FixEA = RightEARO2.GetParamter();
            CURRENTPARAMETER.RightSvfLD = SvfLD1.GetParamter();

            //CURRENTPARAMETER.LeftIpdrEA = IpdrEA2.GetParamter();
            //CURRENTPARAMETER.LeftIpdr2EA = IpdrEA4.GetParamter();
            //CURRENTPARAMETER.LeftRsEA = RsEA2.GetParamter();
            //CURRENTPARAMETER.LeftRsSOA = RsSOA2.GetParamter();
            //CURRENTPARAMETER.LeftRoFixEA = LeftEARO1.GetParamter();
            //CURRENTPARAMETER.LeftRo2FixEA = LeftEARO2.GetParamter();
            CURRENTPARAMETER.LeftSvfLD = SvfLD2.GetParamter();


            CURRENTPARAMETER.RightStageMeasSequence = measurentChose1.GetParamter();
            CURRENTPARAMETER.LeftStageMeasSequence = measurentChose2.GetParamter();
            CURRENTPARAMETER.RightLIVSweep = RightifSweep1.GetParamter();
            CURRENTPARAMETER.RightLIVSweepFine = RightLIVSweepFine.GetParamter();

            CURRENTPARAMETER.LeftLIVSweep = LeftifSweep1.GetParamter();
            CURRENTPARAMETER.LeftLIVSweepFine = LeftLIVSweepFine.GetParamter();

            CURRENTPARAMETER.RightLIVSweep2 = RightifSweep2.GetParamter();
            CURRENTPARAMETER.LeftLIVSweep2 = LeftifSweep2.GetParamter();

            CURRENTPARAMETER.RightLIVSweep3 = RightifSweep3.GetParamter();
            CURRENTPARAMETER.LeftLIVSweep3 = LeftifSweep3.GetParamter();

            CURRENTPARAMETER.RightLIVSweep4 = RightifSweep4.GetParamter();
            CURRENTPARAMETER.LeftLIVSweep4 = LeftifSweep4.GetParamter();

            try
            {
                CURRENTPARAMETER.RightStationAWL = (double)numericUpDown1.Value;
                CURRENTPARAMETER.LeftStationAWL = (double)numericUpDown3.Value;
            }
            catch
            { }

            try
            {
                CURRENTPARAMETER.OpticsSetR = comboBox4.Text;
                CURRENTPARAMETER.OpticsSetL = comboBox5.Text;

                if (string.IsNullOrEmpty(comboBox4.Text))
                {
                    CURRENTPARAMETER.OpticsSetR = "None";
                }

                if (string.IsNullOrEmpty(comboBox5.Text))
                {
                    CURRENTPARAMETER.OpticsSetL = "None";
                }

                CURRENTPARAMETER.PoLimitRWstA = (double)numericUpDown5.Value;
                CURRENTPARAMETER.PoLimitLWstA = (double)numericUpDown7.Value;

                switch (CURRENTPARAMETER.OpticsSetR)
                {
                    case "10Percent":
                        CURRENTPARAMETER.PoLimitRWstA = (double)numericUpDown5.Value / 10;
                        break;
                    case "50Percent":
                        CURRENTPARAMETER.PoLimitRWstA = (double)numericUpDown5.Value / 2;
                        break;
                }

                switch (CURRENTPARAMETER.OpticsSetL)
                {
                    case "10Percent":
                        CURRENTPARAMETER.PoLimitLWstA = (double)numericUpDown7.Value / 10;
                        break;
                    case "50Percent":
                        CURRENTPARAMETER.PoLimitLWstA = (double)numericUpDown7.Value / 2;
                        break;
                }
            }
            catch (Exception e)
            {

            }

            //CURRENTPARAMETER.RightIrLD = IrLD1.GetParamter();
            //CURRENTPARAMETER.LeftIrLD = IrLD2.GetParamter();
            //CURRENTPARAMETER.RightVfLD = VrLD1.GetParamter();
            //CURRENTPARAMETER.LeftVfLD = VrLD2.GetParamter();
            //CURRENTPARAMETER.RightSpectrumWidSpan = spectrumWideSpan1.GetParameter();
            //CURRENTPARAMETER.LeftSpectrumWidSpan = spectrumWideSpan2.GetParameter();
            CURRENTPARAMETER.RightSoomthParameter = RightIfSweepSoomth.GetParamter();
            CURRENTPARAMETER.LeftSoomthParameter = LeftIfSweepSoomth.GetParamter();
            CURRENTPARAMETER.RightSpectrumParameter.Clear();
            CURRENTPARAMETER.LeftSpectrumParameter.Clear();

            CURRENTPARAMETER.IsAutoMidfiyPdSeed = false;
            CURRENTPARAMETER.IsUpdatePffb = false;

            CURRENTPARAMETER.RightEA = RighteaSweep1.GetParamter();
            CURRENTPARAMETER.LeftEA = LefteaSweep1.GetParamter();
            CURRENTPARAMETER.RightSOA = RightsoaSweep1.GetParamter();
            CURRENTPARAMETER.LeftSOA = LeftsoaSweep1.GetParamter();

            CURRENTPARAMETER.RightEA2 = RighteaSweep2.GetParamter();
            CURRENTPARAMETER.LeftEA2 = LefteaSweep2.GetParamter();
            CURRENTPARAMETER.RightSOA2 = RightsoaSweep2.GetParamter();
            CURRENTPARAMETER.LeftSOA2 = LeftsoaSweep2.GetParamter();

            CURRENTPARAMETER.RightEA3 = RighteaSweep3.GetParamter();
            CURRENTPARAMETER.LeftEA3 = LefteaSweep3.GetParamter();
            CURRENTPARAMETER.RightSOA3 = RightsoaSweep3.GetParamter();
            CURRENTPARAMETER.LeftSOA3 = LeftsoaSweep3.GetParamter();

            CURRENTPARAMETER.RightEASmoothParas = RightEASweepSoomth.GetParamter();
            CURRENTPARAMETER.LeftEASmoothParas = LeftEASweepSoomth.GetParamter();

            CURRENTPARAMETER.RightEASmoothParas2 = RightEASweepSoomth2.GetParamter();
            CURRENTPARAMETER.LeftEASmoothParas2 = LeftEASweepSoomth2.GetParamter();

            CURRENTPARAMETER.RightEASmoothParas3 = RightEASweepSoomth3.GetParamter();
            CURRENTPARAMETER.LeftEASmoothParas3 = LeftEASweepSoomth3.GetParamter();

            CURRENTPARAMETER.RightSOASmoothParas = RightSOASweepSoomth.GetParamter();
            CURRENTPARAMETER.LeftSOASmoothParas = LeftSOASweepSoomth.GetParamter();

            CURRENTPARAMETER.RightSOASmoothParas2 = RightSOASweepSoomth2.GetParamter();
            CURRENTPARAMETER.LeftSOASmoothParas2 = LeftSOASweepSoomth2.GetParamter();

            CURRENTPARAMETER.RightSOASmoothParas3 = RightSOASweepSoomth3.GetParamter();
            CURRENTPARAMETER.LeftSOASmoothParas3 = LeftSOASweepSoomth3.GetParamter();

            CURRENTPARAMETER.RightIfSmoothParas2 = RightIfSweepSoomth2.GetParamter();
            CURRENTPARAMETER.LeftIfSmoothParas2 = LeftIfSweepSoomth2.GetParamter();

            CURRENTPARAMETER.RightIfSmoothParas3 = RightIfSweepSoomth3.GetParamter();
            CURRENTPARAMETER.LeftIfSmoothParas3 = LeftIfSweepSoomth3.GetParamter();

            CURRENTPARAMETER.RightIfSmoothParas4 = RightIfSweepSoomth4.GetParamter();
            CURRENTPARAMETER.LeftIfSmoothParas4 = LeftIfSweepSoomth4.GetParamter();

            CURRENTPARAMETER.FFP_V = fftSweep1.GetParameter();
            CURRENTPARAMETER.FFP_H = fftSweep2.GetParameter();
            CURRENTPARAMETER.Left_FFP_V = ffpv_LS.GetParameter();
            CURRENTPARAMETER.Left_FFP_H = ffph_LS.GetParameter();

            CURRENTPARAMETER.RightIfSweepGraph = RightIfSweepGraph.GetParamter();
            CURRENTPARAMETER.LeftIfSweepGraph = LeftIfSweepGraph.GetParamter();

            CURRENTPARAMETER.RightIfSweepGraph2 = RightIfSweepGraph2.GetParamter();
            CURRENTPARAMETER.LeftIfSweepGraph2 = LeftIfSweepGraph2.GetParamter();

            CURRENTPARAMETER.RightIfSweepGraph3 = RightIfSweepGraph3.GetParamter();
            CURRENTPARAMETER.LeftIfSweepGraph3 = LeftIfSweepGraph3.GetParamter();

            CURRENTPARAMETER.RightIfSweepGraph4 = RightIfSweepGraph4.GetParamter();
            CURRENTPARAMETER.LeftIfSweepGraph4 = LeftIfSweepGraph4.GetParamter();

            CURRENTPARAMETER.RightEASweepGraph = RightEASweepGraph.GetParamter();
            CURRENTPARAMETER.LeftEASweepGraph = LeftEASweepGraph.GetParamter();

            CURRENTPARAMETER.RightEASweepGraph2 = RightEASweepGraph2.GetParamter();
            CURRENTPARAMETER.LeftEASweepGraph2 = LeftEASweepGraph2.GetParamter();

            CURRENTPARAMETER.RightEASweepGraph3 = RightEASweepGraph3.GetParamter();
            CURRENTPARAMETER.LeftEASweepGraph3 = LeftEASweepGraph3.GetParamter();

            CURRENTPARAMETER.RightSOASweepGraph = RightSOASweepGraph.GetParamter();
            CURRENTPARAMETER.LeftSOASweepGraph = LeftSOASweepGraph.GetParamter();

            CURRENTPARAMETER.RightSOASweepGraph2 = RightSOASweepGraph2.GetParamter();
            CURRENTPARAMETER.LeftSOASweepGraph2 = LeftSOASweepGraph2.GetParamter();

            CURRENTPARAMETER.RightSOASweepGraph3 = RightSOASweepGraph3.GetParamter();
            CURRENTPARAMETER.LeftSOASweepGraph3 = LeftSOASweepGraph3.GetParamter();

            try
            {
                CURRENTPARAMETER.IsAutoChangeLayOut = checkBox4.Checked;
                CURRENTPARAMETER.LayoutFilePath = label12.Text;

                CURRENTPARAMETER.TestRecipeRev = txt_TestRecipeRev.Text;
                CURRENTPARAMETER.SpecRev = txt_SpecRev.Text;
                CURRENTPARAMETER.SpecRevDate = txt_SpecRevDate.Text;
            }
            catch
            { }



            for (int i = 0; i < RightListSpectrum.Count; i++)
            {
                try
                {
                    CURRENTPARAMETER.RightSpectrumParameter.Add(RightListSpectrum[i].GetParameter());
                }
                catch (Exception EXP)
                { }
            }
            for (int i = 0; i < LeftListSpectrum.Count; i++)
            {
                try
                {
                    CURRENTPARAMETER.LeftSpectrumParameter.Add(LeftListSpectrum[i].GetParameter());
                }
                catch
                { }
            }
            CURRENTPARAMETER.TestItemCorrraltionFile = label8.Text;
            try
            {
                CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation = (List<TestItemCorrelation>)dataGridView4.DataSource;
            }
            catch
            { }

            CURRENTPARAMETER.TecTemperature_LeftA = (Double)numericUpDown_LeftATec.Value;
            CURRENTPARAMETER.TecTemperature_RightA = (Double)numericUpDown_RightATec.Value;

            CURRENTPARAMETER.Nominal_TecTemperature_LeftA= (double)nud_LeftNominalTec.Value ;
            CURRENTPARAMETER.Nominal_TecTemperature_RightA= (double)nud_RightNominalTec.Value;


            CURRENTPARAMETER.IsAutoSwitchTemptrue = checkBox3.Checked;
            CURRENTPARAMETER.IsEnableJudg = cbx_Classify.Checked;
            CURRENTPARAMETER.ForceInputOCR = cbx_ForceInput.Checked;
            //收纳配置.Instance.UpDateUIToConfig(); // zxf 20241206
            //CURRENTPARAMETER.SheetAreaCollectIni = 收纳配置.Instance._SheetAreaCollectIni;

            CURRENTPARAMETER.PartNumber = textBox_PartNumber.Text;

            CURRENTPARAMETER.RightTestItemList.Clear();
            for (int i = 0; i < dataGridView11.RowCount; i++)
            {
                string infor = string.Empty;
                for (int j = 0; j < dataGridView11.ColumnCount; j++)
                {
                    if (dataGridView11.Rows[i].Cells[j].Value != null)
                    {
                        infor += dataGridView11.Rows[i].Cells[j].Value + ",";
                    }
                }
                CURRENTPARAMETER.RightTestItemList.Add(infor);
            }
            CURRENTPARAMETER.LeftTestItemList.Clear();
            for (int i = 0; i < dataGridView2.RowCount; i++)
            {
                string infor = string.Empty;
                for (int j = 0; j < dataGridView2.ColumnCount; j++)
                {
                    if (dataGridView2.Rows[i].Cells[j].Value != null)
                    {
                        infor += dataGridView2.Rows[i].Cells[j].Value + ",";
                    }
                }
                CURRENTPARAMETER.LeftTestItemList.Add(infor);
            }
            CURRENTPARAMETER.TestItemList.Clear();
            CURRENTPARAMETER.TestItemList.AddRange(CURRENTPARAMETER.RightTestItemList);
           if(CURRENTPARAMETER.LeftStageMeasSequence.SkipTestEnable=="OFF")
                CURRENTPARAMETER.TestItemList.AddRange(CURRENTPARAMETER.LeftTestItemList);  


            UpdateUIToRankSpec();

            //CURRENTPARAMETER.ToATemperature = (double)nudToATec.Value;
            //CURRENTPARAMETER.ToBTemperature = (double)nudToBTec.Value;


            CURRENTPARAMETER.Polarity= (Polarity)cbx_Polarity.SelectedIndex;

        }

        private void UpdateTestItemToUI()
        {
            #region 右平台更新
            try
            {
                dataGridView11.Rows.Clear();
                if (CURRENTPARAMETER.RightTestItemList != null && CURRENTPARAMETER.RightTestItemList.Count > 0)
                {
                    string[] readLine = CURRENTPARAMETER.RightTestItemList.ToArray();

                    for (int i = 0; i < readLine.Length; i++)
                    {
                        string[] infor = readLine[i].Split(',');
                        if (infor.Length > 1)
                        {
                            dataGridView11.Rows.Add(infor);
                        }
                        else
                        {
                            dataGridView11.Rows.Add(new object[] { i, infor[0] });
                        }
                    }

                    for (int i = 0; i < dataGridView11.ColumnCount; i++)
                    {
                        dataGridView11.Columns[i].ReadOnly = true;
                        dataGridView11.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                        dataGridView11.Columns[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 244, 244, 244);
                    }

                    for (int i = 0; i < dataGridView11.RowCount; i++)
                    {
                        var row = dataGridView11.Rows[i];
                        if (!string.IsNullOrEmpty(row.Cells[6].Value.ToString()))
                        {
                            row.Cells[7].ReadOnly = false;
                            row.Cells[7].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[8].Value.ToString()))
                        {
                            row.Cells[9].ReadOnly = false;
                            row.Cells[9].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[10].Value.ToString()))
                        {
                            row.Cells[11].ReadOnly = false;
                            row.Cells[11].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[12].Value.ToString()))
                        {
                            row.Cells[13].ReadOnly = false;
                            row.Cells[13].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[14].Value.ToString()))
                        {
                            row.Cells[15].ReadOnly = false;
                            row.Cells[15].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[16].Value.ToString()))
                        {
                            row.Cells[17].ReadOnly = false;
                            row.Cells[17].Style.BackColor = Color.White;
                        }
                    }
                }

            }
            catch (Exception e)
            {
                MyMessageBox.Show(e.Message);
            }

            #endregion

            #region 左平台更新
            try
            {
                dataGridView2.Rows.Clear();
                if (CURRENTPARAMETER.LeftTestItemList != null && CURRENTPARAMETER.LeftTestItemList.Count > 0)
                {
                    string[] readLine = CURRENTPARAMETER.LeftTestItemList.ToArray();

                    for (int i = 0; i < readLine.Length; i++)
                    {
                        string[] infor = readLine[i].Split(',');
                        if (infor.Length > 1)
                        {
                            dataGridView2.Rows.Add(infor);
                        }
                        else
                        {
                            dataGridView2.Rows.Add(new object[] { i, infor[0] });
                        }
                    }

                    for (int i = 0; i < dataGridView2.ColumnCount; i++)
                    {
                        dataGridView2.Columns[i].ReadOnly = true;
                        dataGridView2.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                        dataGridView2.Columns[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 244, 244, 244);
                    }

                    for (int i = 0; i < dataGridView2.RowCount; i++)
                    {
                        var row = dataGridView2.Rows[i];
                        if (!string.IsNullOrEmpty(row.Cells[6].Value.ToString()))
                        {
                            row.Cells[7].ReadOnly = false;
                            row.Cells[7].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[8].Value.ToString()))
                        {
                            row.Cells[9].ReadOnly = false;
                            row.Cells[9].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[10].Value.ToString()))
                        {
                            row.Cells[11].ReadOnly = false;
                            row.Cells[11].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[12].Value.ToString()))
                        {
                            row.Cells[13].ReadOnly = false;
                            row.Cells[13].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[14].Value.ToString()))
                        {
                            row.Cells[15].ReadOnly = false;
                            row.Cells[15].Style.BackColor = Color.White;
                        }
                        if (!string.IsNullOrEmpty(row.Cells[16].Value.ToString()))
                        {
                            row.Cells[17].ReadOnly = false;
                            row.Cells[17].Style.BackColor = Color.White;
                        }
                    }
                }

            }
            catch (Exception e)
            {
                MyMessageBox.Show(e.Message);
            }

            #endregion

            try
            {
                CURRENTPARAMETER.TestItemList.Clear();
                CURRENTPARAMETER.TestItemList.AddRange(CURRENTPARAMETER.RightTestItemList);
                CURRENTPARAMETER.TestItemList.AddRange(CURRENTPARAMETER.LeftTestItemList);

                GlobalTool.CalculationItemUserDefName.Clear();
                string[] readdata = CURRENTPARAMETER.TestItemList.ToArray();
                for (int i = 0; i < readdata.Length; i++)
                {
                    string[] infor = readdata[i].Split(',');

                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(infor[2]) == false)
                    {
                        GlobalTool.CalculationItemUserDefName.Add(infor[2], infor[1]);
                    }
                }

            }
            catch (Exception e)
            {
                MyMessageBox.Show(e.Message);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (SaveFile.ShowDialog() == DialogResult.OK)
            {
                UpdateUIToConfig();
                //判断收纳OK数
                try
                {
                    if (string.IsNullOrEmpty(comboBox2.Text))
                    {
                        MyMessageBox.Show("请先选择判定种类！");
                        return;
                    }
                    List<string> BinList1 = new List<string>();
                    for (int i = 0; i < CURRENTPARAMETER.SheetAreaCollectIni.StotageSetting.Count; i++)
                    {
                        var setting = CURRENTPARAMETER.SheetAreaCollectIni.StotageSetting[i];
                        if (setting.RankName.Contains("NG")) continue;
                        if (setting.RankName.Contains("NoUsed")) continue;
                        if (BinList1.Find(t => t == setting.RankName) == null)
                        {
                            BinList1.Add(setting.RankName);
                        }
                    }
                    List<string> BinList2 = new List<string>();
                    for (int i = 1; i <= Convert.ToInt32(comboBox2.Text); i++)
                    {
                        string Bin = CURRENTPARAMETER.RankTypeTable.Rows[0][i].ToString();
                        if (string.IsNullOrEmpty(Bin)) continue;
                        if (BinList2.Find(t => t == Bin) == null)
                        {
                            BinList2.Add(Bin);
                        }
                    }

                    if (BinList1.Count != BinList2.Count)
                    {
                        MyMessageBox.Show("收纳条件的OK数量不等于分类数量！");
                        return;
                    }
                }
                catch (Exception exception)
                {
                    MyMessageBox.Show(exception.Message);
                    return;
                }

                label1.Text = SaveFile.FileName;
                if (System.IO.File.Exists(SaveFile.FileName))
                    System.IO.File.Delete(SaveFile.FileName);
                CURRENTPARAMETER.LeftStageMeasSequence.SkipTestEnable = "OFF";//Brain 20241124
                var a = IAutomationDevice.mGlobal.TryToSave<TestPlanParmeter>(CURRENTPARAMETER, label1.Text);
                MyMessageBox.Show("数据保存完成！");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                string InputPath = openFileDialog2.FileName;
                if (string.IsNullOrEmpty(InputPath))
                {
                    int a;
                    return;
                }
                CURRENTPARAMETER.RightTestItemList = System.IO.File.ReadAllLines(InputPath, Encoding.GetEncoding(936)).ToList();
                UpdateTestItemToUI();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (System.IO.File.Exists(saveFileDialog1.FileName))
                    System.IO.File.Delete(saveFileDialog1.FileName);
                for (int i = 0; i < dataGridView11.RowCount; i++)
                {
                    string infor = string.Empty;
                    for (int j = 0; j < dataGridView11.ColumnCount; j++)
                    {
                        if (dataGridView11.Rows[i].Cells[j].Value != null)
                        {
                            infor += dataGridView11.Rows[i].Cells[j].Value + ",";
                        }
                    }
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saveFileDialog1.FileName, true, Encoding.GetEncoding(936)))
                    {
                        sw.WriteLine(infor);
                    }
                }
                MyMessageBox.Show("数据保存完成！");
            }

        }


        private void dataGridView8_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dataGridView8.SelectedRows[0].Index != -1)
                {
                    for (int i = 0; i < CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.Count; i++)
                    {
                        if (CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i].TestItemName == dataGridView8.Rows[i].Cells[0].Value.ToString())
                        {
                            try
                            {
                                CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i].ACorrelationK = Convert.ToDouble(dataGridView8.Rows[i].Cells[3].Value.ToString());
                                CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i].ACorrelationB = Convert.ToDouble(dataGridView8.Rows[i].Cells[4].Value.ToString());
                                CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i].BCorrelationK = Convert.ToDouble(dataGridView8.Rows[i].Cells[5].Value.ToString());
                                CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i].BCorrelationB = Convert.ToDouble(dataGridView8.Rows[i].Cells[6].Value.ToString());
                            }
                            catch
                            { }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void button26_Click(object sender, EventArgs e)
        {
            splitContainer5.Panel1Collapsed = false;
            splitContainer5.Panel2Collapsed = true;
            List<TestItemCorrelation> testCorr = new List<TestItemCorrelation>();

            for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
            {
                try
                {
                    string name = Enum.GetNames(typeof(TestItemName))[i];
                    //if (name == "DeltaIth_MA")
                    //{
                    //}
                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(Enum.GetNames(typeof(TestItemName))[i]) == false) continue;
                    testCorr.Add(new TestItemCorrelation()
                    {
                        TestItemName = GlobalTool.CalculationItemUserDefName[Enum.GetNames(typeof(TestItemName))[i]],
                        ACorrelationK = 1,
                        BCorrelationK = 1
                    });
                }
                catch
                { }
            }
            for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
            {
                try
                {
                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(Enum.GetNames(typeof(TestItemName))[i] + "_2") == false) continue;
                    testCorr.Add(new TestItemCorrelation()
                    {
                        TestItemName = GlobalTool.CalculationItemUserDefName[Enum.GetNames(typeof(TestItemName))[i] + "_2"],
                        ACorrelationK = 1,
                        BCorrelationK = 1
                    });
                }
                catch
                { }
            }
            //将现有的参数进行更新
            foreach (var item in testCorr)
            {
                var _item = CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.FirstOrDefault(corr => corr.TestItemName == item.TestItemName);
                if (_item != null)
                {
                    item.ACorrelationK = _item.ACorrelationK;
                    item.BCorrelationK = _item.BCorrelationK;
                    item.ACorrelationB = _item.ACorrelationB;
                    item.BCorrelationB = _item.BCorrelationB;
                }
                else
                {

                }
            }
            CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation = testCorr;
            dataGridView4.DataSource = null;
            dataGridView4.DataSource = CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation;
            dataGridView4.Refresh();
        }

        private void button27_Click(object sender, EventArgs e)
        {
            splitContainer5.Panel1Collapsed = true;
            splitContainer5.Panel2Collapsed = false;
            List<TestItemCorrelation> tmp = new List<TestItemCorrelation>();
            for (int i = 0; i < CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.Count; i++)
            {
                if (CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i].BCorrelationK != 1 || CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i].ACorrelationK != 1 || CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i].ACorrelationB != 0 || CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i].BCorrelationB != 0)
                {
                    tmp.Add(CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation[i]);
                }
            }
            dataGridView8.DataSource = null;
            dataGridView8.DataSource = tmp;
        }


        private void button9_Click(object sender, EventArgs e)
        {
            CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.Clear();
            for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
            {
                try
                {
                    string name = Enum.GetNames(typeof(TestItemName))[i];
                    //if (name == "DeltaIth_MA")
                    //{
                    //}
                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(Enum.GetNames(typeof(TestItemName))[i]) == false) continue;
                    CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.Add(new TestItemCorrelation()
                    {
                        TestItemName = GlobalTool.CalculationItemUserDefName[Enum.GetNames(typeof(TestItemName))[i]],
                        ACorrelationK = 1,
                        BCorrelationK = 1
                    });
                }
                catch
                { }
            }
            for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
            {
                try
                {
                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(Enum.GetNames(typeof(TestItemName))[i] + "_2") == false) continue;
                    CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.Add(new TestItemCorrelation()
                    {
                        TestItemName = GlobalTool.CalculationItemUserDefName[Enum.GetNames(typeof(TestItemName))[i] + "_2"],
                        ACorrelationK = 1,
                        BCorrelationK = 1
                    });
                }
                catch
                { }
            }
            dataGridView4.DataSource = null;
            dataGridView4.DataSource = CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation;
            dataGridView4.Refresh();

            splitContainer5.Panel1Collapsed = false;
            splitContainer5.Panel2Collapsed = true;
        }


        private void RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //System.Windows.Forms.DataGridView dgv = (System.Windows.Forms.DataGridView)sender;
            ////隔行换色
            //dgv.RowsDefaultCellStyle.BackColor = Color.White;//设置背景为白色
            //dgv.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(242)))), (((int)(((byte)242)))));//青色
        }

        private void button14_Click(object sender, EventArgs e)
        {
            dataGridView4.EndEdit();
            dataGridView8.EndEdit();

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                System.IO.Directory.CreateDirectory("C:\\LIV\\Config\\TestPlan\\CoefficientFile\\");  // 校准系数文件
                saveFileDialog.Filter = "semight files(*.semight)|*.semight|All files(*.*)|*.*";
                saveFileDialog.FilterIndex = 0;
                saveFileDialog.RestoreDirectory = true;
                saveFileDialog.CreatePrompt = true;
                saveFileDialog.FileName = null;
                saveFileDialog.Title = "保存";
                saveFileDialog.InitialDirectory = "C:\\LIV\\Config\\TestPlan\\CoefficientFile\\"; // 校准系数文件
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    RelativeCorrelationCfg tmp = new RelativeCorrelationCfg();
                    tmp.TotalItemCorrelation = new List<TestItemCorrelation>();
                    tmp.PdSetting = new List<PdSeedBindStation>();
                    tmp.TotalItemCorrelation.AddRange((List<TestItemCorrelation>)dataGridView4.DataSource);
                    tmp.PdSetting.Clear();
                    tmp.PdSetting = (List<PdSeedBindStation>)dataGridView3.DataSource;
                    for (int i = 0; i < tmp.PdSetting.Count; i++)
                        tmp.PdSetting[i].CenterWl = "1310";
                    IAutomationDevice.mGlobal.TryToSave<RelativeCorrelationCfg>(tmp, saveFileDialog.FileName);
                    label8.Text = saveFileDialog.FileName;
                    MyMessageBox.Show("系数文件保存成功！");

                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            try
            {
                LoadCalFile();
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }
        }
        private bool LoadCalFile()
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "semight files(*.semight)|*.semight|All files(*.*)|*.*";
            System.IO.Directory.CreateDirectory("C:\\LIV\\Config\\TestPlan\\CoefficientFile\\"); // 校准系数文件
            op.InitialDirectory = "C:\\LIV\\Config\\TestPlan\\CoefficientFile\\"; // 校准系数文件
            if (op.ShowDialog() == DialogResult.OK)
            {
                RelativeCorrelationCfg tmp = new RelativeCorrelationCfg();
                if (IAutomationDevice.mGlobal.ToTryLoad<RelativeCorrelationCfg>(ref tmp, op.FileName))
                {
                    label8.Text = op.FileName;
                    CURRENTPARAMETER.RelativeCorrelation = tmp;
                    //  CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation.AddRange(tmp);
                    dataGridView4.DataSource = null;
                    dataGridView4.DataSource = CURRENTPARAMETER.RelativeCorrelation.TotalItemCorrelation;
                    dataGridView4.Invalidate();
                    return true;
                }
            }
            else
            {
                MyMessageBox.Show("系数文件载入失败！");
                return false;
            }
            return false;
        }


        private static DataTable GetDgvToTable(DataGridView dgv)
        {
            DataTable dt = new DataTable();

            // 列强制转换
            for (int count = 0; count < dgv.Columns.Count; count++)
            {
                System.Data.DataColumn dc = new System.Data.DataColumn(dgv.Columns[count].Name.ToString());
                dt.Columns.Add(dc);
            }

            // 循环行
            for (int count = 0; count < dgv.Rows.Count; count++)
            {
                DataRow dr = dt.NewRow();
                for (int countsub = 0; countsub < dgv.Columns.Count; countsub++)
                {
                    dr[countsub] = dgv.Rows[count].Cells[countsub].Value;
                }
                dt.Rows.Add(dr);
            }
            return dt;
        }
        public static bool ExportExcelWithAspose(System.Data.DataTable data, string filepath, DataGridView dataview, string TypeCount)
        {
            try
            {
                if (data == null)
                {
                    MyMessageBox.Show("数据为空");
                    return false;
                }


                Workbook book = new Workbook(); //创建工作簿
                book.Worksheets.Clear();
                book.Worksheets.Add();
                book.Worksheets.Add();
                Worksheet sheet = book.Worksheets[0]; //创建工作表
                Cells cells = sheet.Cells; //单元格
                                           //创建样式
                Aspose.Cells.Style style = book.Styles[book.Styles.Add()];
                style.Borders[Aspose.Cells.BorderType.LeftBorder].LineStyle = Aspose.Cells.CellBorderType.Thin; //应用边界线 左边界线 
                style.Borders[Aspose.Cells.BorderType.RightBorder].LineStyle = Aspose.Cells.CellBorderType.Thin; //应用边界线 右边界线 
                style.Borders[Aspose.Cells.BorderType.TopBorder].LineStyle = Aspose.Cells.CellBorderType.Thin; //应用边界线 上边界线 
                style.Borders[Aspose.Cells.BorderType.BottomBorder].LineStyle = Aspose.Cells.CellBorderType.Thin; //应用边界线 下边界线 
                style.HorizontalAlignment = TextAlignmentType.Center; //单元格内容的水平对齐方式文字居中
                style.Font.Name = "宋体"; //字体
                                        //style1.Font.IsBold = true; //设置粗体
                style.Font.Size = 11; //设置字体大小
                                      //style.ForegroundColor = System.Drawing.Color.FromArgb(153, 204, 0); //背景色
                                      //style.Pattern = Aspose.Cells.BackgroundType.Solid; 

                int Colnum = data.Columns.Count;//表格列数 
                int Rownum = data.Rows.Count;//表格行数 
                                             //生成行 列名行 
                for (int i = 0; i < Colnum; i++)
                {
                    cells[0, i].PutValue(data.Columns[i].ColumnName); //添加表头
                    cells[0, i].SetStyle(style); //添加样式
                }
                //生成数据行 
                for (int i = 0; i < Rownum; i++)
                {
                    for (int k = 0; k < Colnum; k++)
                    {
                        cells[1 + i, k].PutValue(data.Rows[i][k]); //添加数据
                        cells[1 + i, k].SetStyle(style); //添加样式
                    }
                }
                sheet.AutoFitColumns(); //自适应宽


                try
                {

                    Worksheet sheet1 = book.Worksheets[1]; //创建工作表
                    Cells cells1 = sheet1.Cells; //单元格
                                                 //创建样式


                    int Colnum1 = dataview.Columns.Count;//表格列数                   
                    int StartIndex = 0;
                    cells1[0, StartIndex].PutValue("种类"); //添加表头
                    cells1[0, StartIndex].SetStyle(style); //添加样式
                    StartIndex++;
                    for (int i = 0; i < Colnum1; i++)
                    {
                        if (data.Columns[i].ColumnName.Contains("项目"))
                        {
                            cells1[0, StartIndex].PutValue(dataview.Columns[i].Name); //添加表头
                            cells1[0, StartIndex].SetStyle(style); //添加样式
                            StartIndex++;
                        }
                    }
                    StartIndex = 0;
                    cells1[1, StartIndex].PutValue(TypeCount); //添加表头
                    cells1[1, StartIndex].SetStyle(style); //添加样式
                    StartIndex++;
                    //生成数据行 
                    for (int i = 0; i < Colnum1; i++)
                    {

                        if (dataview.Columns[i].Name.Contains("项目"))
                        {
                            try
                            {
                                cells1[1, StartIndex].PutValue(dataview.Columns[i].HeaderText.Split('-')[1]); //添加表头
                            }
                            catch
                            { cells1[1, StartIndex].PutValue(""); }
                            cells1[1, StartIndex].SetStyle(style); //添加样式
                            StartIndex++;
                        }
                    }
                    sheet.AutoFitColumns(); //自适应宽
                }
                catch (Exception exp)
                { }
                book.Save(filepath); //保存
                                     // MyMessageBox.Show("Excel成功保存到D盘！！！");
                GC.Collect();
            }
            catch (Exception e)
            {
                return false;
            }

            return true;
        }
        private void dgv_Rank_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            try
            {

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                System.IO.Directory.CreateDirectory("C:\\LIV\\Config\\TestPlan\\ProjectJudgment\\"); // 项目判定文件
                saveFileDialog.Filter = "Xls files(*.xls)|*.xls|All files(*.*)|*.*";
                saveFileDialog.FilterIndex = 0;
                saveFileDialog.RestoreDirectory = true;
                saveFileDialog.CreatePrompt = true;
                saveFileDialog.FileName = null;
                saveFileDialog.Title = "Save";
                saveFileDialog.InitialDirectory = "C:\\LIV\\Config\\TestPlan\\ProjectJudgment\\"; // 项目判定文件

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.Delete(saveFileDialog.FileName);

                    for (int ii = 0; ii < dgv_Rank.Rows.Count; ii++)
                    {
                        if (Convert.ToBoolean(dgv_Rank.Rows[ii].Cells[1].Value) == true)
                        {
                            for (int i = 1; i < dgv_Rank.Columns.Count; i++)
                            {
                                if (dgv_Rank.Columns[i].Name.Contains("判定"))
                                {
                                    if (Convert.ToInt16(dgv_Rank.Columns[i].Name.Substring(2, dgv_Rank.Columns[i].Name.Length - 2)) > Convert.ToInt16(comboBox2.Text))
                                        break;
                                }
                                double maxvalue = Convert.ToDouble(dgv_Rank.Rows[ii].Cells["A_上限"].Value);
                                double minvalue = Convert.ToDouble(dgv_Rank.Rows[ii].Cells["A_下限"].Value);
                                if (dgv_Rank.Columns[i].Name.Contains("判定"))
                                    dgv_Rank.Rows[ii].Cells[i].Value = true;
                                if (dgv_Rank.Columns[i].Name.Contains("上限") && dgv_Rank.Columns[i].Name != "A_上限")
                                {
                                    dgv_Rank.Rows[ii].Cells[i].Value = maxvalue;
                                }
                                if (dgv_Rank.Columns[i].Name.Contains("下限") && dgv_Rank.Columns[i].Name != "A_下限")
                                {
                                    dgv_Rank.Rows[ii].Cells[i].Value = minvalue;
                                }
                            }
                        }
                    }
                    ExportExcelWithAspose(GetDgvToTable(dgv_Rank), saveFileDialog.FileName, dgv_Rank, comboBox2.Text == null ? "" : comboBox2.Text);
                    MyMessageBox.Show("区间判定文件保存成功！");
                }
            }
            catch (Exception exception)
            {
                MyMessageBox.Show(exception.Message);
            }
        }


        List<List<object>> RankLst = new List<List<object>>();
        private void button16_Click(object sender, EventArgs e)
        {
            dgv_Rank.Dock = DockStyle.Top;
            dataGridView1.Visible = false;
            dgv_Rank.Visible = true;
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "Xls files(*.xls)|*.xls|All files(*.*)|*.*";
            System.IO.Directory.CreateDirectory("C:\\LIV\\Config\\TestPlan\\ProjectJudgment\\"); // 项目判定文件
            op.InitialDirectory = "C:\\LIV\\Config\\TestPlan\\ProjectJudgment\\"; // 项目判定文件
            if (op.ShowDialog() == DialogResult.OK)
            {
                Workbook book = new Workbook(op.FileName);

                Worksheet sheet = book.Worksheets[0];
                Cells cells = sheet.Cells;
                CURRENTPARAMETER.RankSpecTable = cells.ExportDataTable(0, 0, cells.MaxDataRow + 1, cells.MaxDataColumn + 1, true);

                Worksheet sheet1 = book.Worksheets[1];
                Cells cells1 = sheet1.Cells;
                CURRENTPARAMETER.RankTypeTable = cells1.ExportDataTable(0, 0, cells1.MaxDataRow + 1, cells1.MaxDataColumn + 1, true);

                UpdateRankSpecToUI();

                MyMessageBox.Show("项目判定区间载入成功！");
            }
        }



        public void UpdateRankSpecToUI()
        {
            try
            {
                dgv_Rank.Dock = DockStyle.Top;
                dataGridView1.Visible = false;
                dgv_Rank.Visible = true;

                dgv_Rank.Rows.Clear();
                dataGridView1.Rows.Clear();
                RankLst.Clear();

                try
                {

                    if (CURRENTPARAMETER.RankTypeTable != null)
                    {
                        comboBox2.Text = CURRENTPARAMETER.RankTypeTable.Rows[0].ItemArray[0].ToString();
                    }
                }
                catch
                { }

                try
                {
                    if (CURRENTPARAMETER.RankTypeTable != null)
                    {
                        for (int i = 1; i < CURRENTPARAMETER.RankTypeTable.Rows[0].ItemArray.Length; i++)
                        {
                            if (CURRENTPARAMETER.RankTypeTable.Rows[0].ItemArray[i].ToString() != "")
                            {
                                //dgv_Rank.Columns["项目" + i].HeaderText = dgv_Rank.Columns["项目" + i].Name + "-" + CURRENTPARAMETER.RankTypeTable.Rows[0].ItemArray[i].ToString();
                                dgv_Rank.Columns["项目" + i].HeaderText = (MultiLanguage.DefaultLanguage == "en" ? dgv_Rank.Columns["项目" + i].Name.Replace("项目", "Item") : dgv_Rank.Columns["项目" + i].Name) + "-" + CURRENTPARAMETER.RankTypeTable.Rows[0].ItemArray[i].ToString();
                            }
                            else
                            {
                                dgv_Rank.Columns["项目" + i].HeaderText = MultiLanguage.DefaultLanguage == "en" ? dgv_Rank.Columns["项目" + i].Name.Replace("项目", "Item") : dgv_Rank.Columns["项目" + i].Name; //  dgv_Rank.Columns["项目" + i].Name;
                            }
                        }
                    }
                }
                catch
                { }
                try
                {
                    if (CURRENTPARAMETER.RankSpecTable != null)
                    {
                        for (int i = 0; i < CURRENTPARAMETER.RankSpecTable.Columns.Count; i++)
                        {
                            var col = CURRENTPARAMETER.RankSpecTable.Columns[i];
                            if (col.ColumnName.Contains("判定"))
                            {
                                string nn = col.ColumnName.Substring(2, col.ColumnName.Length - 2);
                                if (Convert.ToInt32(nn) > Convert.ToInt32(comboBox2.Text))
                                {
                                    for (int j = 0; j < CURRENTPARAMETER.RankSpecTable.Rows.Count; j++)
                                    {
                                        CURRENTPARAMETER.RankSpecTable.Rows[j][i] = false;
                                        CURRENTPARAMETER.RankSpecTable.Rows[j][i + 1] = 0;
                                        CURRENTPARAMETER.RankSpecTable.Rows[j][i + 2] = 0;
                                    }
                                }
                            }
                        }

                        foreach (DataRow tmp in CURRENTPARAMETER.RankSpecTable.Rows)
                        {
                            dgv_Rank.Rows.Add(tmp.ItemArray.ToArray());
                            RankLst.Add(tmp.ItemArray.ToList());
                        }
                    }
                }
                catch
                { }

                try
                {
                    for (int i = 0; i < dgv_Rank.ColumnCount; i++)
                    {
                        if (dgv_Rank.Columns[i].Name.Contains("判定"))
                        {
                            string nn = dgv_Rank.Columns[i].Name.Substring(2, dgv_Rank.Columns[i].Name.Length - 2);
                            if (Convert.ToInt32(nn) > Convert.ToInt32(comboBox2.Text))
                            {
                                dgv_Rank.Columns[i].HeaderText = dgv_Rank.Columns[i].HeaderText.Split('-')[0];

                                dgv_Rank.Columns[i - 1].DefaultCellStyle.ForeColor = Color.Red;
                                dgv_Rank.Columns[i].DefaultCellStyle.ForeColor = Color.Red;
                                dgv_Rank.Columns[i + 1].DefaultCellStyle.ForeColor = Color.Red;
                                dgv_Rank.Columns[i + 2].DefaultCellStyle.ForeColor = Color.Red;

                                dgv_Rank.Columns[i].ReadOnly = true;
                                dgv_Rank.Columns[i + 1].ReadOnly = true;
                                dgv_Rank.Columns[i + 2].ReadOnly = true;
                                dgv_Rank.Columns[i + 2].HeaderCell.Style.BackColor = Color.Red;
                            }
                            else
                            {
                                dgv_Rank.Columns[i - 1].DefaultCellStyle.ForeColor = Color.Black;
                                dgv_Rank.Columns[i].DefaultCellStyle.ForeColor = Color.Black;
                                dgv_Rank.Columns[i + 1].DefaultCellStyle.ForeColor = Color.Black;
                                dgv_Rank.Columns[i + 2].DefaultCellStyle.ForeColor = Color.Black;

                                dgv_Rank.Columns[i].ReadOnly = false;
                                dgv_Rank.Columns[i + 1].ReadOnly = false;
                                dgv_Rank.Columns[i + 2].ReadOnly = false;
                                dgv_Rank.Columns[i + 2].HeaderCell.Style.BackColor = Color.White;
                            }
                        }
                    }
                }
                catch
                { }

                try
                {
                    if (CURRENTPARAMETER.RankSpecTable != null)
                    {
                        for (int i = 1; i < CURRENTPARAMETER.RankTypeTable.Rows[0].ItemArray.Length; i++)
                        {
                            if (CURRENTPARAMETER.RankTypeTable.Rows[0].ItemArray[i].ToString() != "")
                            {
                                dataGridView1.Columns["项目" + i].HeaderText = dataGridView1.Columns["项目" + i].Name + "-" + CURRENTPARAMETER.RankTypeTable.Rows[0].ItemArray[i].ToString();
                            }
                            else
                            {
                                dataGridView1.Columns["项目" + i].HeaderText = dataGridView1.Columns["项目" + i].Name;
                            }
                        }
                    }
                }
                catch
                { }

                try
                {
                    for (int i = 0; i < dataGridView1.ColumnCount; i++)
                    {
                        if (dataGridView1.Columns[i].Name.Contains("判定"))
                        {

                            string nn = dataGridView1.Columns[i].Name.Substring(2, dataGridView1.Columns[i].Name.Length - 2);
                            if (Convert.ToInt32(nn) > Convert.ToInt32(comboBox2.Text))
                            {
                                dataGridView1.Columns[i].HeaderText = dataGridView1.Columns[i].HeaderText.Split('-')[0];
                                for (int j = 0; j < dataGridView1.RowCount; j++)
                                {
                                    dataGridView1.Rows[j].Cells[i].Value = false;
                                    dataGridView1.Rows[j].Cells[i + 1].Value = 0;
                                    dataGridView1.Rows[j].Cells[i + 2].Value = 0;

                                    dataGridView1.Rows[j].Cells[i - 1].Style.ForeColor = Color.Red;
                                    dataGridView1.Rows[j].Cells[i].Style.ForeColor = Color.Red;
                                    dataGridView1.Rows[j].Cells[i + 1].Style.ForeColor = Color.Red;
                                    dataGridView1.Rows[j].Cells[i + 2].Style.ForeColor = Color.Red;

                                }
                                dataGridView1.Columns[i].ReadOnly = true;
                                dataGridView1.Columns[i + 1].ReadOnly = true;
                                dataGridView1.Columns[i + 2].ReadOnly = true;
                                dataGridView1.Columns[i + 2].HeaderCell.Style.BackColor = Color.Red;
                            }
                            else
                            {
                                for (int j = 0; j < dataGridView1.RowCount; j++)
                                {
                                    dataGridView1.Rows[j].Cells[i - 1].Style.ForeColor = Color.Black;
                                    dataGridView1.Rows[j].Cells[i].Style.ForeColor = Color.Black;
                                    dataGridView1.Rows[j].Cells[i + 1].Style.ForeColor = Color.Black;
                                    dataGridView1.Rows[j].Cells[i + 2].Style.ForeColor = Color.Black;
                                }

                                dataGridView1.Columns[i].ReadOnly = false;
                                dataGridView1.Columns[i + 1].ReadOnly = false;
                                dataGridView1.Columns[i + 2].ReadOnly = false;
                                dataGridView1.Columns[i + 2].HeaderCell.Style.BackColor = Color.White;
                            }
                        }
                    }
                }
                catch
                { }

                RefreshDgv(dgv_Rank);
            }
            catch (Exception e)
            {
                MyMessageBox.Show(e.Message);
            }
        }

        public void UpdateUIToRankSpec()
        {
            try
            {
                dgv_Rank.EndEdit();

                for (int ii = 0; ii < dgv_Rank.Rows.Count; ii++)
                {
                    if (Convert.ToBoolean(dgv_Rank.Rows[ii].Cells[1].Value) == true)
                    {
                        for (int i = 1; i < dgv_Rank.Columns.Count; i++)
                        {
                            if (dgv_Rank.Columns[i].Name.Contains("判定"))
                            {
                                if (Convert.ToInt16(dgv_Rank.Columns[i].Name.Substring(2, dgv_Rank.Columns[i].Name.Length - 2)) > Convert.ToInt16(comboBox2.Text))
                                    break;
                            }
                            double maxvalue = Convert.ToDouble(dgv_Rank.Rows[ii].Cells["A_上限"].Value);
                            double minvalue = Convert.ToDouble(dgv_Rank.Rows[ii].Cells["A_下限"].Value);
                            if (dgv_Rank.Columns[i].Name.Contains("判定"))
                                dgv_Rank.Rows[ii].Cells[i].Value = true;
                            if (dgv_Rank.Columns[i].Name.Contains("上限") && dgv_Rank.Columns[i].Name != "A_上限")
                            {
                                dgv_Rank.Rows[ii].Cells[i].Value = maxvalue;
                            }
                            if (dgv_Rank.Columns[i].Name.Contains("下限") && dgv_Rank.Columns[i].Name != "A_下限")
                            {
                                dgv_Rank.Rows[ii].Cells[i].Value = minvalue;
                            }
                        }
                    }
                }

                CURRENTPARAMETER.RankSpecTable = GetDgvToTable(dgv_Rank);
                CURRENTPARAMETER.RankTypeTable = new DataTable();
                CURRENTPARAMETER.RankTypeTable.Columns.Add("种类");
                List<string> RankTypeList = new List<string>();
                RankTypeList.Add(comboBox2.Text);
                for (int i = 0; i < CURRENTPARAMETER.RankSpecTable.Columns.Count; i++)
                {
                    if (CURRENTPARAMETER.RankSpecTable.Columns[i].ColumnName.Contains("项目"))
                    {
                        CURRENTPARAMETER.RankTypeTable.Columns.Add(dgv_Rank.Columns[i].Name);
                        try
                        {
                            RankTypeList.Add(dgv_Rank.Columns[i].HeaderText.Split('-')[1]);
                        }
                        catch
                        {
                            RankTypeList.Add("");
                        }
                    }
                }

                CURRENTPARAMETER.RankTypeTable.Rows.Add(RankTypeList.ToArray());
                CURRENTPARAMETER.RankSpecTable.TableName = "RankSpecTable";
                CURRENTPARAMETER.RankTypeTable.TableName = "RankTypeTableStr";

            }
            catch (Exception e)
            {
                MyMessageBox.Show(e.Message);
            }
        }


        private void button12_Click_1(object sender, EventArgs e)
        {
            dataGridView1.Dock = DockStyle.None;
            dgv_Rank.Dock = DockStyle.Fill;
            dataGridView1.Visible = false;
            dgv_Rank.Visible = true;

            RefreshDgv(dgv_Rank);
        }

        private void button13_Click_1(object sender, EventArgs e)
        {
            dataGridView1.Dock = DockStyle.Fill;
            dgv_Rank.Visible = false;
            dataGridView1.Visible = true;
            dataGridView1.Rows.Clear();
            foreach (List<object> tmp in RankLst)
            {
                if (tmp.Contains("True") || tmp.Contains(true))
                    dataGridView1.Rows.Add(tmp.ToArray());
            }
            try
            {
                for (int i = 0; i < dataGridView1.ColumnCount; i++)
                {
                    if (dataGridView1.Columns[i].Name.Contains("判定"))
                    {
                        string nn = dataGridView1.Columns[i].Name.Substring(2, dataGridView1.Columns[i].Name.Length - 2);
                        if (Convert.ToInt32(nn) > Convert.ToInt32(comboBox2.Text))
                        {
                            dataGridView1.Columns[i].HeaderText = dataGridView1.Columns[i].HeaderText.Split('-')[0];

                            for (int j = 0; j < dataGridView1.RowCount; j++)
                            {
                                dataGridView1.Rows[j].Cells[i].Value = false;
                                dataGridView1.Rows[j].Cells[i + 1].Value = 0;
                                dataGridView1.Rows[j].Cells[i + 2].Value = 0;
                            }

                            dataGridView1.Columns[i - 1].DefaultCellStyle.ForeColor = Color.Red;
                            dataGridView1.Columns[i].DefaultCellStyle.ForeColor = Color.Red;
                            dataGridView1.Columns[i + 1].DefaultCellStyle.ForeColor = Color.Red;
                            dataGridView1.Columns[i + 2].DefaultCellStyle.ForeColor = Color.Red;

                            dataGridView1.Columns[i].ReadOnly = true;
                            dataGridView1.Columns[i + 1].ReadOnly = true;
                            dataGridView1.Columns[i + 2].ReadOnly = true;
                            dataGridView1.Columns[i + 2].HeaderCell.Style.BackColor = Color.Red;
                        }
                        else
                        {
                            for (int j = 0; j < dataGridView1.RowCount; j++)
                            {
                                dataGridView1.Rows[j].Cells[i - 1].Style.ForeColor = Color.Black;
                                dataGridView1.Rows[j].Cells[i].Style.ForeColor = Color.Black;
                                dataGridView1.Rows[j].Cells[i + 1].Style.ForeColor = Color.Black;
                                dataGridView1.Rows[j].Cells[i + 2].Style.ForeColor = Color.Black;
                            }

                            dataGridView1.Columns[i - 1].DefaultCellStyle.ForeColor = Color.Black;
                            dataGridView1.Columns[i].DefaultCellStyle.ForeColor = Color.Black;
                            dataGridView1.Columns[i + 1].DefaultCellStyle.ForeColor = Color.Black;
                            dataGridView1.Columns[i + 2].DefaultCellStyle.ForeColor = Color.Black;

                            dataGridView1.Columns[i].ReadOnly = false;
                            dataGridView1.Columns[i + 1].ReadOnly = false;
                            dataGridView1.Columns[i + 2].ReadOnly = false;
                            dataGridView1.Columns[i + 2].HeaderCell.Style.BackColor = Color.White;
                        }
                    }
                }
            }
            catch
            { }

            RefreshDgv(dataGridView1);
        }

        private void dgv_Rank_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                System.Windows.Forms.DataGridView dgv = (System.Windows.Forms.DataGridView)sender;
                int RowIndex = e.RowIndex;
                int ColIndex = e.ColumnIndex;

                if (RowIndex != -1)
                {
                    if (dgv.Columns[ColIndex].Name.Contains("限"))
                    {
                        double a = 0;
                        bool doubleStr = double.TryParse(dgv.Rows[RowIndex].Cells[ColIndex].Value.ToString(), out a);
                        if (!doubleStr)
                        {
                            dgv.Rows[RowIndex].Cells[ColIndex].Value = 0;
                            MyMessageBox.Show("数值输入异常！" + dgv.Rows[RowIndex].Cells[ColIndex].Value);
                            return;
                        }
                    }

                    for (int i = 0; i < RankLst.Count; i++)
                    {
                        if (RankLst[i][2].ToString() == dgv.Rows[RowIndex].Cells[2].Value.ToString())
                        {
                            RankLst[i].Clear();
                            for (int n = 0; n < dgv.Columns.Count; n++)
                            {
                                RankLst[i].Add(dgv.Rows[RowIndex].Cells[n].Value);
                            }
                            break;
                        }
                    }
                }


                if (ColIndex == 1)
                {
                    if (Convert.ToBoolean(dgv.Rows[RowIndex].Cells[1].Value) == true)
                    {
                        for (int i = 1; i < dgv.Columns.Count; i++)
                        {
                            if (dgv.Columns[i].Name.Contains("判定"))
                            {
                                if (Convert.ToInt16(dgv.Columns[i].Name.Substring(2, dgv.Columns[i].Name.Length - 2)) > Convert.ToInt16(comboBox2.Text))
                                    break;
                            }
                            double maxvalue = Convert.ToDouble(dgv.Rows[RowIndex].Cells["A_上限"].Value);
                            double minvalue = Convert.ToDouble(dgv.Rows[RowIndex].Cells["A_下限"].Value);
                            if (dgv.Columns[i].Name.Contains("判定"))
                            {
                                dgv.Rows[RowIndex].Cells[i].Value = true;
                                dgv.Rows[RowIndex].Cells[i].ReadOnly = true;
                            }
                            if (dgv.Columns[i].Name.Contains("上限") && dgv.Columns[i].Name != "A_上限")
                            {
                                dgv.Rows[RowIndex].Cells[i].Value = maxvalue;
                                dgv.Rows[RowIndex].Cells[i].Style.BackColor = Color.Gray;
                                dgv.Rows[RowIndex].Cells[i].ReadOnly = true;
                            }
                            if (dgv.Columns[i].Name.Contains("下限") && dgv.Columns[i].Name != "A_下限")
                            {
                                dgv.Rows[RowIndex].Cells[i].Value = minvalue;
                                dgv.Rows[RowIndex].Cells[i].Style.BackColor = Color.Gray;
                                dgv.Rows[RowIndex].Cells[i].ReadOnly = true;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 1; i < dgv.Columns.Count; i++)
                        {
                            if (dgv.Columns[i].Name.Contains("判定"))
                            {
                                if (Convert.ToInt16(dgv.Columns[i].Name.Substring(2, dgv.Columns[i].Name.Length - 2)) > Convert.ToInt16(comboBox2.Text))
                                    break;
                            }
                            if (dgv.Columns[i].Name.Contains("判定"))
                            {
                                dgv.Rows[RowIndex].Cells[i].ReadOnly = false;
                            }
                            if (dgv.Columns[i].Name.Contains("上限") && dgv.Columns[i].Name != "A_上限")
                            {
                                dgv.Rows[RowIndex].Cells[i].Style.BackColor = Color.White;
                                dgv.Rows[RowIndex].Cells[i].ReadOnly = false;
                            }
                            if (dgv.Columns[i].Name.Contains("下限") && dgv.Columns[i].Name != "A_下限")
                            {
                                dgv.Rows[RowIndex].Cells[i].Style.BackColor = Color.White;
                                dgv.Rows[RowIndex].Cells[i].ReadOnly = false;
                            }
                        }
                    }
                }

                try
                {
                    //Brain 20250321
                    if (dgv == dgv_Rank)
                    {
                        txt_SpecRevDate.Text = DateTime.Now.ToString("yyyyMMddHHmmss");
                    }
                }
                catch
                { }
                if (dgv == dataGridView1)
                {
                    for (int i = 0; i < dgv_Rank.Rows.Count; i++)
                    {
                        if (dgv_Rank.Rows[i].Cells[2].Value.ToString() == dgv.Rows[RowIndex].Cells[2].Value.ToString())
                        {
                            for (int n = 0; n < dgv_Rank.Columns.Count; n++)
                            {
                                dgv_Rank.Rows[i].Cells[n].Value = dgv.Rows[RowIndex].Cells[n].Value;
                            }
                            break;
                        }
                    }
                }
            }
            catch
            { }
        }

        private void RefreshDgv(DataGridView dgv)
        {
            for (int RowIndex = 0; RowIndex < dgv.RowCount; RowIndex++)
            {
                if (Convert.ToBoolean(dgv.Rows[RowIndex].Cells[1].Value) == true)
                {
                    for (int i = 1; i < dgv.Columns.Count; i++)
                    {
                        if (dgv.Columns[i].Name.Contains("判定"))
                        {
                            if (Convert.ToInt16(dgv.Columns[i].Name.Substring(2, dgv.Columns[i].Name.Length - 2)) > Convert.ToInt16(comboBox2.Text))
                                break;
                        }
                        double maxvalue = Convert.ToDouble(dgv.Rows[RowIndex].Cells["A_上限"].Value);
                        double minvalue = Convert.ToDouble(dgv.Rows[RowIndex].Cells["A_下限"].Value);
                        if (dgv.Columns[i].Name.Contains("判定"))
                        {
                            dgv.Rows[RowIndex].Cells[i].Value = true;
                            dgv.Rows[RowIndex].Cells[i].ReadOnly = true;
                        }
                        if (dgv.Columns[i].Name.Contains("上限") && dgv.Columns[i].Name != "A_上限")
                        {
                            dgv.Rows[RowIndex].Cells[i].Value = maxvalue;
                            dgv.Rows[RowIndex].Cells[i].Style.BackColor = Color.Gray;
                            dgv.Rows[RowIndex].Cells[i].ReadOnly = true;
                        }
                        if (dgv.Columns[i].Name.Contains("下限") && dgv.Columns[i].Name != "A_下限")
                        {
                            dgv.Rows[RowIndex].Cells[i].Value = minvalue;
                            dgv.Rows[RowIndex].Cells[i].Style.BackColor = Color.Gray;
                            dgv.Rows[RowIndex].Cells[i].ReadOnly = true;
                        }
                    }
                }
                else
                {
                    for (int i = 1; i < dgv.Columns.Count; i++)
                    {
                        if (dgv.Columns[i].Name.Contains("判定"))
                        {
                            if (Convert.ToInt16(dgv.Columns[i].Name.Substring(2, dgv.Columns[i].Name.Length - 2)) > Convert.ToInt16(comboBox2.Text))
                                break;
                        }
                        if (dgv.Columns[i].Name.Contains("判定"))
                        {
                            // dgv.Rows[RowIndex].Cells[i].Value = true;
                            dgv.Rows[RowIndex].Cells[i].ReadOnly = false;
                        }
                        if (dgv.Columns[i].Name.Contains("上限") && dgv.Columns[i].Name != "A_上限")
                        {
                            dgv.Rows[RowIndex].Cells[i].Style.BackColor = Color.White;
                            dgv.Rows[RowIndex].Cells[i].ReadOnly = false;
                        }
                        if (dgv.Columns[i].Name.Contains("下限") && dgv.Columns[i].Name != "A_下限")
                        {
                            dgv.Rows[RowIndex].Cells[i].Style.BackColor = Color.White;
                            dgv.Rows[RowIndex].Cells[i].ReadOnly = false;
                        }
                    }
                }
            }
        }
        private void button18_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "config files(*.xls)|*.config|All files(*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.label12.Text = openFileDialog1.FileName;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            dgv_Rank.Rows.Clear();

            List<object> ItemList = new List<object>();
            for (int n = 0; n < GlobalTool.CalculationItemUserDefName.Keys.ToArray().Length; n++)
            {
                ItemList.Clear();
                ItemList.Add(n + 1);
                ItemList.Add(false);
                for (int i = 0; i < Enum.GetNames(typeof(RankName)).Length; i++)
                {
                    if (Enum.GetNames(typeof(RankName))[i] == RankName.NG.ToString()) continue;
                    if (Enum.GetNames(typeof(RankName))[i] == RankName.NoUsed.ToString()) continue;
                    ItemList.Add(GlobalTool.CalculationItemUserDefName[GlobalTool.CalculationItemUserDefName.Keys.ToArray()[n]]);
                    ItemList.Add(false);
                    ItemList.Add("0");
                    ItemList.Add("0");
                }
                dgv_Rank.Rows.Add(ItemList.ToArray());
            }
        }

        private void dataGridView11_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex > dataGridView11.Rows.Count - 1)
            {
                return;
            }
            DataGridViewRow dr = (sender as DataGridView).Rows[e.RowIndex];
            for (int i = 5; i < dr.Cells.Count; i++)
            {
                if (dr.Cells[i].Value != null)
                {
                    if (dr.Cells[i].Value.ToString().ToUpper().Contains("ITH"))
                        dr.Cells[i].ReadOnly = true;

                }
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown nud = (NumericUpDown)sender;

            if (GlobalTool.EquipSetting == null) return;

            try
            {
                switch (nud.Tag.ToString())
                {
                    case "1":
                        {
                            Dictionary<string, double> RightFrontTmp = new Dictionary<string, double>();
                            for (int i = 0; i < GlobalTool.EquipSetting.RightStationFrontPdSeed.Count; i++)
                            {
                                try
                                {
                                    RightFrontTmp.Add(GlobalTool.EquipSetting.RightStationFrontPdSeed[i].CenterWl.ToString(), GlobalTool.EquipSetting.RightStationFrontPdSeed[i].PdSeed);
                                }
                                catch
                                { }
                            }
                            Dictionary<string, double> RightRearTmp = new Dictionary<string, double>();
                            for (int i = 0; i < GlobalTool.EquipSetting.RightStationRearPdSeed.Count; i++)
                            {
                                try
                                {
                                    RightRearTmp.Add(GlobalTool.EquipSetting.RightStationRearPdSeed[i].CenterWl.ToString(), GlobalTool.EquipSetting.RightStationRearPdSeed[i].PdSeed);
                                }
                                catch
                                { }
                            }
                            double RearCenterWL = WorkFlow.FindNearNumber(RightRearTmp, Convert.ToDouble(nud.Value));
                            double FrontCenterWL = WorkFlow.FindNearNumber(RightFrontTmp, Convert.ToDouble(nud.Value));
                            if (GlobalTool.EquipSetting.RightStationFrontPdSeed.Find(t => t.CenterWl.ToString() == Math.Round(nud.Value, 0).ToString()) == null)
                            {
                                double FPD = 0;
                                double RFPD = 0;
                                GlobalTool.FindNearNumber(DATAStation.RightStage, Convert.ToDouble(nud.Value), ref FPD, ref RFPD);
                                label19.Text = FPD.ToString("0.000");
                                label26.Text = RFPD.ToString("0.000");
                            }
                            else
                            {
                                EQPdSetting TT = GlobalTool.EquipSetting.RightStationFrontPdSeed.Find(t => t.CenterWl.ToString() == FrontCenterWL.ToString());
                                label19.Text = TT.PdSeed.ToString("0.000");
                                EQPdSetting TT1 = GlobalTool.EquipSetting.RightStationRearPdSeed.Find(t => t.CenterWl.ToString() == RearCenterWL.ToString());
                                label26.Text = TT1.PdSeed.ToString("0.000");
                            }


                            break;

                        }
                   
                    case "3":
                        {
                            Dictionary<string, double> LeftFrontTmp = new Dictionary<string, double>();
                            for (int i = 0; i < GlobalTool.EquipSetting.LeftStationFrontPdSeed.Count; i++)
                            {
                                try
                                {
                                    LeftFrontTmp.Add(GlobalTool.EquipSetting.LeftStationFrontPdSeed[i].CenterWl.ToString(), GlobalTool.EquipSetting.LeftStationFrontPdSeed[i].PdSeed);
                                }
                                catch { }
                            }
                            Dictionary<string, double> LeftRearTmp = new Dictionary<string, double>();
                            for (int i = 0; i < GlobalTool.EquipSetting.LeftStationRearPdSeed.Count; i++)
                            {
                                try
                                {
                                    LeftRearTmp.Add(GlobalTool.EquipSetting.LeftStationRearPdSeed[i].CenterWl.ToString(), GlobalTool.EquipSetting.LeftStationRearPdSeed[i].PdSeed);
                                }
                                catch
                                { }
                            }
                            double RearCenterWL = WorkFlow.FindNearNumber(LeftRearTmp, Convert.ToDouble(nud.Value));
                            double FrontCenterWL = WorkFlow.FindNearNumber(LeftFrontTmp, Convert.ToDouble(nud.Value));
                            if (GlobalTool.EquipSetting.LeftStationFrontPdSeed.Find(t => t.CenterWl.ToString() == Math.Round(nud.Value, 0).ToString()) == null)
                            {
                                double FPD = 0;
                                double RFPD = 0;
                                GlobalTool.FindNearNumber(DATAStation.LeftStage, Convert.ToDouble(nud.Value), ref FPD, ref RFPD);
                                label21.Text = FPD.ToString("0.000");
                                label24.Text = RFPD.ToString("0.000");
                            }
                            else
                            {
                                EQPdSetting TT = GlobalTool.EquipSetting.LeftStationFrontPdSeed.Find(t => t.CenterWl.ToString() == FrontCenterWL.ToString());
                                label21.Text = TT.PdSeed.ToString("0.000");
                                EQPdSetting TT1 = GlobalTool.EquipSetting.LeftStationRearPdSeed.Find(t => t.CenterWl.ToString() == RearCenterWL.ToString());
                                label24.Text = TT1.PdSeed.ToString("0.000");
                            }
                            break;

                        }
                
                }

            }
            catch (Exception exp)
            {
                MyMessageBox.Show("获取波长PD系数异常！" + exp.Message);
            }
        }


        string CurrentColumName = "";
        string CurrentColumName1 = "";


        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (CurrentColumName == "") return;
                if (!dgv_Rank.Visible) return;
                if (dgv_Rank.ColumnCount > 0)
                {
                    if (Convert.ToInt32(CurrentColumName.Substring(2, CurrentColumName.Length - 2)) > Convert.ToInt32(comboBox2.Text))
                    {
                        comboBox3.Visible = false;
                        return;
                    }
                    dgv_Rank.Columns[CurrentColumName].HeaderText = dgv_Rank.Columns[CurrentColumName].Name + "-" + ((ComboBox)sender).Text;
                    dataGridView1.Columns[CurrentColumName].HeaderText = dgv_Rank.Columns[CurrentColumName].Name + "-" + ((ComboBox)sender).Text;
                    dgv_Rank.EndEdit();
                    dataGridView1.EndEdit();
                    comboBox3.Visible = false;
                }
            }
            catch (Exception ex)
            { }
        }

        private void dgv_Rank_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgv_Rank.Columns[e.ColumnIndex].Name.Contains("项目"))
            {
                if (Convert.ToInt32(dgv_Rank.Columns[e.ColumnIndex].Name.Substring(2, dgv_Rank.Columns[e.ColumnIndex].Name.Length - 2)) > Convert.ToInt32(comboBox2.Text)) return;
                Rectangle rect = dgv_Rank.GetColumnDisplayRectangle(e.ColumnIndex, false);
                comboBox3.Left = rect.Left;
                comboBox3.Top = rect.Top;
                comboBox3.Width = rect.Width;
                comboBox3.Height = rect.Height;
                var sexValue = dgv_Rank.Columns[e.ColumnIndex].HeaderText == null ? "" : dgv_Rank.Columns[e.ColumnIndex].HeaderText;
                this.comboBox3.SelectedIndexChanged -= new System.EventHandler(this.comboBox3_SelectedIndexChanged);
                comboBox3.DataSource = null;
                comboBox3.DataSource = 收纳配置.Instance.StorgaeNameLst;
                this.comboBox3.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged);
                comboBox3.Visible = true;
                CurrentColumName = dgv_Rank.Columns[e.ColumnIndex].Name;
                try
                {
                    comboBox3.Text = sexValue.Split('-')[1].Trim();
                }
                catch
                { }

            }
        }

        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name.Contains("项目"))
            {
                if (Convert.ToInt32(dataGridView1.Columns[e.ColumnIndex].Name.Substring(2, dataGridView1.Columns[e.ColumnIndex].Name.Length - 2)) > Convert.ToInt32(comboBox2.Text)) return;

                Rectangle rect = dataGridView1.GetColumnDisplayRectangle(e.ColumnIndex, false);
                comboBox1.Left = rect.Left;
                comboBox1.Top = rect.Top;
                comboBox1.Width = rect.Width;
                comboBox1.Height = rect.Height;
                this.comboBox1.SelectedIndexChanged -= new System.EventHandler(this.comboBox1_SelectedIndexChanged);
                var sexValue = dataGridView1.Columns[e.ColumnIndex].HeaderText == null ? "" : dataGridView1.Columns[e.ColumnIndex].HeaderText;
                comboBox1.DataSource = null;
                comboBox1.DataSource = 收纳配置.Instance.StorgaeNameLst;
                this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
                comboBox1.Visible = true;

                try
                {
                    comboBox1.Text = sexValue.Split('-')[1].Trim();
                }
                catch
                { }
                CurrentColumName1 = dataGridView1.Columns[e.ColumnIndex].Name;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (CurrentColumName1 == "") return;
                if (!dataGridView1.Visible) return;
                if (dataGridView1.ColumnCount > 0)
                {
                    if (Convert.ToInt32(CurrentColumName1.Substring(2, CurrentColumName1.Length - 2)) > Convert.ToInt32(comboBox2.Text))
                    {
                        comboBox1.Visible = false;
                        return;
                    }
                    dataGridView1.Columns[CurrentColumName1].HeaderText = dataGridView1.Columns[CurrentColumName1].Name + "-" + ((ComboBox)sender).Text;
                    dgv_Rank.Columns[CurrentColumName1].HeaderText = dataGridView1.Columns[CurrentColumName1].Name + "-" + ((ComboBox)sender).Text;
                    dgv_Rank.EndEdit();
                    dataGridView1.EndEdit();
                    comboBox1.Visible = false;
                }
            }
            catch (Exception ex)
            { }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            UpdateUIToRankSpec();
            UpdateRankSpecToUI();
        }


        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                double value1 = CURRENTPARAMETER.PoLimitRWstA;
                if (comboBox4.Text.Contains("50"))
                {
                    numericUpDown5.Value = Convert.ToDecimal(value1 * 2);
                }
                else if (comboBox4.Text.Contains("10"))
                {
                    numericUpDown5.Value = Convert.ToDecimal(value1 * 10);
                }
                else
                {
                    numericUpDown5.Value = Convert.ToDecimal(value1);
                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                double value1 = CURRENTPARAMETER.PoLimitLWstA;
                if (comboBox5.Text.Contains("50"))
                {
                    numericUpDown7.Value = Convert.ToDecimal(value1 * 2);
                }
                else if (comboBox5.Text.Contains("10"))
                {
                    numericUpDown7.Value = Convert.ToDecimal(value1 * 10);
                }
                else
                {
                    numericUpDown7.Value = Convert.ToDecimal(value1);
                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                string InputPath = openFileDialog2.FileName;
                if (string.IsNullOrEmpty(InputPath))
                {
                    return;
                }
                int a = 0;
                CURRENTPARAMETER.LeftTestItemList = System.IO.File.ReadAllLines(InputPath, Encoding.GetEncoding(936)).ToList();
                UpdateTestItemToUI();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (System.IO.File.Exists(saveFileDialog1.FileName))
                    System.IO.File.Delete(saveFileDialog1.FileName);
                for (int i = 0; i < dataGridView2.RowCount; i++)
                {
                    string infor = string.Empty;
                    for (int j = 0; j < dataGridView2.ColumnCount; j++)
                    {
                        if (dataGridView2.Rows[i].Cells[j].Value != null)
                        {
                            infor += dataGridView2.Rows[i].Cells[j].Value + ",";
                        }
                    }
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saveFileDialog1.FileName, true, Encoding.GetEncoding(936)))
                    {
                        sw.WriteLine(infor);
                    }
                }
                MyMessageBox.Show("数据保存完成！");
            }
        }

        string[] RIpdItem = new[] { "Ipd1", "Ipd2", "Ipd3", "Ipd4" };
        string[] DCERItem = new[] { "Po1", "Po2", "Po3", "Po4", "Pos", "TRUE", "FALSE" };


        DataGridViewCell CurrentCell = null;

        private void dataGridView11_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                DataGridView dgv = sender as DataGridView;
                {
                    CurrentCell = dgv.CurrentCell;
                    DataGridViewTextBoxEditingControl temp = e.Control as DataGridViewTextBoxEditingControl;
                    {
                        Panel p = (Panel)temp.Parent;
                        p.Controls.Clear();
                        if (cmbCalItemList.Visible) cmbCalItemList.Visible = false;
                        string itemName = dgv.Rows[CurrentCell.RowIndex].Cells[1].Value.ToString();
                        if (itemName.Contains("Rext"))
                        {
                            p.Controls.Add(cmbCalItemList);
                            cmbCalItemList.Dock = DockStyle.Fill;
                            cmbCalItemList.SelectedIndexChanged -= cmbItem_SelectedIndexChanged;
                            cmbCalItemList.DataSource = DCERItem;
                            cmbCalItemList.Text = CurrentCell.Value.ToString();
                            cmbCalItemList.Visible = true;
                            cmbCalItemList.SelectedIndexChanged += cmbItem_SelectedIndexChanged;

                        }
                        else if (itemName.Contains("RIpd"))
                        {
                            p.Controls.Add(cmbCalItemList);
                            cmbCalItemList.Dock = DockStyle.Fill;
                            cmbCalItemList.SelectedIndexChanged -= cmbItem_SelectedIndexChanged;
                            cmbCalItemList.DataSource = RIpdItem;
                            cmbCalItemList.Text = CurrentCell.Value.ToString();
                            cmbCalItemList.Visible = true;
                            cmbCalItemList.SelectedIndexChanged += cmbItem_SelectedIndexChanged;

                        }
                        else
                        {
                            p.Controls.Add(e.Control);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (CurrentCell != null)
                {
                    if (cmbCalItemList.Text != null)
                    {
                        CurrentCell.Value = cmbCalItemList.Text;
                    }
                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }

        }
        private void cmbCalItemList_Leave(object sender, EventArgs e)
        {
            ComboBox combox = sender as ComboBox;
            combox.SelectedIndexChanged -= new EventHandler(cmbItem_SelectedIndexChanged);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_SpecRevDate.Text) || string.IsNullOrWhiteSpace(txt_TestRecipeRev.Text))
            {
                MessageBox.Show("Pls Update Rev");
                return;
            }
            if (label3.Text == "label3" || label3.Text == "") return;
            if (MyMessageBox.Show("请确认是否【保存】当前测试计划？", "Tips", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                UpdateUIToConfig();
                //判断收纳OK数
                try
                {
                    if (string.IsNullOrEmpty(comboBox2.Text))
                    {
                        MyMessageBox.Show("请先选择判定种类！");
                        return;
                    }
                    //List<string> BinList1 = new List<string>();
                    //for (int i = 0; i < CURRENTPARAMETER.SheetAreaCollectIni.StotageSetting.Count; i++)
                    //{
                    //    var setting = CURRENTPARAMETER.SheetAreaCollectIni.StotageSetting[i];
                    //    if (setting.RankName.Contains("NG")) continue;
                    //    if (setting.RankName.Contains("NoUsed")) continue;
                    //    if (BinList1.Find(t => t == setting.RankName) == null)
                    //    {
                    //        BinList1.Add(setting.RankName);
                    //    }
                    //}
                    //List<string> BinList2 = new List<string>();
                    //for (int i = 1; i <= Convert.ToInt32(comboBox2.Text); i++)
                    //{
                    //    string Bin = CURRENTPARAMETER.RankTypeTable.Rows[0][i].ToString();
                    //    if (string.IsNullOrEmpty(Bin)) continue;
                    //    if (BinList2.Find(t => t == Bin) == null)
                    //    {
                    //        BinList2.Add(Bin);
                    //    }
                    //}

                    //if (BinList1.Count != BinList2.Count)
                    //{
                    //    MyMessageBox.Show("收纳条件的OK数量不等于分类数量！");
                    //    return;
                    //}
                }
                catch (Exception exception)
                {
                    MyMessageBox.Show(exception.Message);
                    return;
                }

                label1.Text = label3.Text;
                if (System.IO.File.Exists(label3.Text))
                    System.IO.File.Delete(label3.Text);
                //GetVectorParameter();

                //CURRENTPARAMETER.LeftStageMeasSequence.SkipTestEnable = "ON";//Brain 20241124
                var a = IAutomationDevice.mGlobal.TryToSave<TestPlanParmeter>(CURRENTPARAMETER, label1.Text);
                
                MyMessageBox.Show("数据保存完成！");
                if (MDBFilePath!="")
                {
                    try
                    {
                        if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref GlobalTool.CurrentTestPlanParameter, label1.Text)==false)
                        {

                        }
                    }
                    catch (Exception exception)
                    {
                        MyMessageBox.Show(exception.Message);
                    }
                }
            }
        }

        #region Vector
  
        public void InitialVectorView()
        {
            //dgv_Vector.Rows.Clear();
           
            //dgv_Vector.AllowUserToAddRows = false;           
            //for (int i = 0; i < 16; i++)
            //{
              
            //    dgv_Vector.Rows.Add(new object[] { "Bit" + i.ToString() });
                
            //}
            ////dgv_Vector.Rows[0].ReadOnly = true;
            //if (CURRENTPARAMETER.VectorParamneters == null)
            //{
            //    CURRENTPARAMETER.VectorParamneters = new List<VectorParamneter>();
            //    for (int i = 0; i < 4; i++)
            //    {
            //        CURRENTPARAMETER.VectorParamneters.Add(
            //            new VectorParamneter() { VectorName = "Vector" + (i + 1).ToString(),
            //            BitLinkLst = new List<VectorBitLink>() });
            //    }
            //    for (int i = 0; i < CURRENTPARAMETER.VectorParamneters.Count; i++)
            //    {
            //        for (int j = 0; j < 16; j++)
            //        {
            //            CURRENTPARAMETER.VectorParamneters[i].BitLinkLst.Add(new VectorBitLink() { BitNo = j, BitDec = "NULL" });
            //        }
            //    }
            //}
            //if (CURRENTPARAMETER.VectorParamneters.Count == 0)
            //{
            //    CURRENTPARAMETER.VectorParamneters = new List<VectorParamneter>();
            //    for (int i = 0; i < 4; i++)
            //    {
            //        CURRENTPARAMETER.VectorParamneters.Add(
            //            new VectorParamneter()
            //            {
            //                VectorName = "Vector" + (i + 1).ToString(),
            //                BitLinkLst = new List<VectorBitLink>()
            //            });
            //    }
            //    for (int i = 0; i < CURRENTPARAMETER.VectorParamneters.Count; i++)
            //    {
            //        for (int j = 0; j < 16; j++)
            //        {
            //            CURRENTPARAMETER.VectorParamneters[i].BitLinkLst.Add(new VectorBitLink() { BitNo = j, BitDec = "NULL" });
            //        }
            //    }
            //}
            //for (int i = 0; i < CURRENTPARAMETER.VectorParamneters.Count; i++)
            //{
            //    var tmp = CURRENTPARAMETER.VectorParamneters[i];
            //    bool IsExit = false;
            //    for (int j = 1; j < dgv_Vector.ColumnCount; j++)
            //    {
            //        if (dgv_Vector.Columns[j].HeaderText == tmp.VectorName)
            //        {
            //            IsExit = true;
            //            break;                        
            //        }
            //    }
            //    if(IsExit==false)
            //        dgv_Vector.Columns.Add(tmp.VectorName, tmp.VectorName);
            //    dgv_Vector.Columns[dgv_Vector.Columns.Count - 1].SortMode = DataGridViewColumnSortMode.NotSortable;
            //    for (int j = 0; j < tmp.BitLinkLst.Count; j++)
            //    {
            //        dgv_Vector.Rows[j].Cells[i + 1].Value = tmp.BitLinkLst[j].BitDec;
            //    }
            //}
        }
        public void GetVectorParameter()
        {
            //CURRENTPARAMETER.VectorParamneters.Clear();
            //for (int i = 1; i < dgv_Vector.ColumnCount; i++)
            //{
            //    CURRENTPARAMETER.VectorParamneters.Add(new VectorParamneter() { VectorName = dgv_Vector.Columns[i].HeaderText, BitLinkLst = new List<VectorBitLink>() });
            //    for (int n = 0; n < dgv_Vector.RowCount; n++)
            //    {
            //        CURRENTPARAMETER.VectorParamneters[CURRENTPARAMETER.VectorParamneters.Count - 1].BitLinkLst.Add(
            //            new VectorBitLink()
            //            { BitNo = n, BitDec = dgv_Vector .Rows[n].Cells[i].Value.ToString()}
            //            );
            //    }
            //}
        }

        #endregion

        private void btn_GetFailureTable_RS_Click(object sender, EventArgs e)
        {

            var failureTable = GlobalTool.GetFailureCode(txt_ProductionFamilyName.Text, txt_OperationName_RS.Text);
            CURRENTPARAMETER.FailureCode_R = failureTable;
            dgv_FailureTable_R.DataSource = CURRENTPARAMETER.FailureCode_R.OutputList;
            string path = @"C:\LIV\Config\FailureCode_R.xml";
            if (failureTable != null)
                FailureCodeXmlHelper.SerializeToXmlFile(path, CURRENTPARAMETER.FailureCode_R);

            return;

            // var q = CURRENTPARAMETER.VectorParamneters;

            //bool isValid = CURRENTPARAMETER.FailureCode_R.IsValid();

            //string ngInfo = "Kinkpwr";
            //string mode = "";
            //string code = "";
            //string description = "";
            //CURRENTPARAMETER.FailureCode_R.CalVector(ngInfo, ref mode, ref code, ref description);

            //int vector1 = 1;
            //int vector2 = 1;
            //int vector3 = 1;
            //int vector4 = 1;

            //CURRENTPARAMETER.FailureCode_R.CalVector(ngInfo, ref vector1, ref vector2, ref vector3, ref vector4);
        }

        private void btn_GetFailureTable_LS_Click(object sender, EventArgs e)
        {
            var failureTable = GlobalTool.GetFailureCode(txt_ProductionFamilyName.Text, txt_OperationName_LS.Text);
            CURRENTPARAMETER.FailureCode_L = failureTable;
            dgv_FailureTable_L.DataSource = CURRENTPARAMETER.FailureCode_L.OutputList;
            string path = @"C:\LIV\Config\FailureCode_L.xml";
            if (failureTable != null)
                FailureCodeXmlHelper.SerializeToXmlFile(path, CURRENTPARAMETER.FailureCode_L);
            return;
        }

        private void btn_GetSNList_Click(object sender, EventArgs e)
        {
            List<string> snList = cLMTWebApi.GetSNList_New(txt_Lotsn.Text, txt_CheckOCROperationName.Text);
            string snMsg=string.Join(",", snList);
            MessageBox.Show("SN List：" + snMsg);
        }
    }
}
