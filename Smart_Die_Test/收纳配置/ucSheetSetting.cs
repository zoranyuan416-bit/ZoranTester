using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class ucSheetSetting : UserControl
    {
        /// <summary>
        /// 是否上料模块
        /// </summary>
        public bool IsLoad { get; set; } = false;

        public ucSheetSetting()
        {
            InitializeComponent();
            comboBox1.Items.Clear();
            for (int i = 0; i < Enum.GetNames(typeof(eAreaNameType_En)).Length; i++)
            {
                comboBox1.Items.Add(Enum.GetNames(typeof(eAreaNameType_En))[i]);
                comboBox1.Items.Remove(eAreaNameType_En.NoUsed.ToString());
            }
        }

        public void EnaleContorller(bool Falg)
        {
            comboBox1.Enabled = Falg;
            button1.Enabled = Falg;
            button2.Enabled = Falg;
            numericUpDown1.Enabled = Falg;
            numericUpDown2.Enabled = Falg;
        }
        public void SetDefult(string AreaNAame, double StartXPos, double StartYPos, double XPitch, double YPitch, double XCount, double YCount)
        {
            if (AreaNAame == eAreaNameType.NoUsed.ToString())
            {
                AreaNAame = eAreaNameType.区域8.ToString();
            }
            try
            {
                comboBox1.Text = AreaNAame;
                numericUpDown1.Value = (decimal)StartXPos;
                numericUpDown2.Value = (decimal)StartYPos;
                numericUpDown4.Value = (decimal)XPitch;
                numericUpDown3.Value = (decimal)YPitch;
                numericUpDown5.Value = (decimal)YCount;
                numericUpDown6.Value = (decimal)XCount;
            }
            catch { }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(IsLoad ? AxisNameType.Load_X : AxisNameType.UnLoad_X), ref Pos);
            numericUpDown1.Value = (decimal)Pos;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(IsLoad ? AxisNameType.Load_Y : AxisNameType.UnLoad_Y), ref Pos);
            numericUpDown2.Value = (decimal)Pos;
        }
        public cSingleAearSetting GetParameter()
        {
            cSingleAearSetting tmp = new cSingleAearSetting();
            if (comboBox1.Text == eAreaNameType.NoUsed.ToString())
            {
                comboBox1.Text = eAreaNameType.区域8.ToString();
            }
            //tmp.AearName = comboBox1.Text;
            eAreaNameType_En eAreaName;
            if (Enum.TryParse(comboBox1.Text, out eAreaName))
            {
                tmp.AearName = ConvertAreaName_Zh(eAreaName);
            }

            tmp.StartColPos = (double)numericUpDown1.Value;
            tmp.StartRowPos = (double)numericUpDown2.Value;
            tmp.RowPitch = (double)numericUpDown3.Value;
            tmp.ColPith = (double)numericUpDown4.Value;
            tmp.ColMaxCount = (int)numericUpDown5.Value;
            tmp.RowMaxCount = (int)numericUpDown6.Value;
            tmp.HeightZ = (double)numericUpDown7.Value;
            return tmp;
        }
        public void SetParameter(cSingleAearSetting tmp)
        {
            //comboBox1.Text = tmp.AearName;
            eAreaNameType eAreaName;
            if (Enum.TryParse(tmp.AearName, out eAreaName))
            {
                comboBox1.Text = ConvertAreaName_En(eAreaName);
            }

            numericUpDown1.Value = (decimal)tmp.StartColPos;
            numericUpDown2.Value = (decimal)tmp.StartRowPos;
            numericUpDown3.Value = (decimal)tmp.RowPitch;
            numericUpDown4.Value = (decimal)tmp.ColPith;
            numericUpDown5.Value = (decimal)tmp.ColMaxCount;
            numericUpDown6.Value = (decimal)tmp.RowMaxCount;
            numericUpDown7.Value = (decimal)tmp.HeightZ;
        }

        /// <summary>
        /// 放料高度
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(IsLoad ? AxisNameType.Tool_A_Z : AxisNameType.Tool_C_Z), ref Pos);
            numericUpDown7.Value = (decimal)Pos;
        }

        private string ConvertAreaName_Zh(eAreaNameType_En eAreaNameType_En)
        {
            switch (eAreaNameType_En)
            {
                case eAreaNameType_En.Area1:
                    return eAreaNameType.区域1.ToString();
                case eAreaNameType_En.Area2:
                    return eAreaNameType.区域2.ToString();
                case eAreaNameType_En.Area3:
                    return eAreaNameType.区域3.ToString();
                case eAreaNameType_En.Area4:
                    return eAreaNameType.区域4.ToString();
                case eAreaNameType_En.Area5:
                    return eAreaNameType.区域5.ToString();
                case eAreaNameType_En.Area6:
                    return eAreaNameType.区域6.ToString();
                case eAreaNameType_En.Area7:
                    return eAreaNameType.区域7.ToString();
                case eAreaNameType_En.Area8:
                    return eAreaNameType.区域8.ToString();
                default:
                    return eAreaNameType.NoUsed.ToString();
            }

            return string.Empty;
        }

        private string ConvertAreaName_En(eAreaNameType eAreaNameType)
        {
            switch (eAreaNameType)
            {
                case eAreaNameType.区域1:
                    return eAreaNameType_En.Area1.ToString();
                case eAreaNameType.区域2:
                    return eAreaNameType_En.Area2.ToString();
                case eAreaNameType.区域3:
                    return eAreaNameType_En.Area3.ToString();
                case eAreaNameType.区域4:
                    return eAreaNameType_En.Area4.ToString();
                case eAreaNameType.区域5:
                    return eAreaNameType_En.Area5.ToString();
                case eAreaNameType.区域6:
                    return eAreaNameType_En.Area6.ToString();
                case eAreaNameType.区域7:
                    return eAreaNameType_En.Area7.ToString();
                case eAreaNameType.区域8:
                    return eAreaNameType_En.Area8.ToString();
                default:
                    return eAreaNameType_En.NoUsed.ToString();
            }

            return string.Empty;
        }

    }
}
