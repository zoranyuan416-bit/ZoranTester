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
    public partial class ucNGSheetSetting : UserControl
    {
        public ucNGSheetSetting()
        {
            InitializeComponent();
            comboBox1.Items.Clear();
            for (int i = 0; i < Enum.GetNames(typeof(eAreaNameType_En)).Length; i++)
            {
                comboBox1.Items.Add(Enum.GetNames(typeof(eAreaNameType_En))[i]);
                comboBox1.Items.Remove(eAreaNameType_En.NoUsed.ToString());
            }
        }

        /// <summary>
        /// 初始角度下开始X位置(mm):
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), ref Pos);
            nd_InitX.Value = (decimal)Pos;
        }

        /// <summary>
        /// 初始角度下开始Y位置(mm):
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref Pos);
            nd_InitY.Value = (decimal)Pos;
        }

        /// <summary>
        /// 旋转角度下开始X位置(mm):
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), ref Pos);
            nd_RotateX.Value = (decimal)Pos;
        }

        /// <summary>
        /// 旋转角度下开始Y位置(mm):
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref Pos);
            nd_RotateY.Value = (decimal)Pos;
        }

        /// <summary>
        /// 放料高度
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos);
            nd_Z.Value = (decimal)Pos;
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

            tmp.StartColPos = (double)nd_InitX.Value;
            tmp.StartRowPos = (double)nd_InitY.Value;
            tmp.StartColPos_Rotate = (double)nd_RotateX.Value;
            tmp.StartRowPos_Rotate = (double)nd_RotateY.Value;
            tmp.RowPitch = (double)nd_RowPitch.Value;
            tmp.ColPith = (double)nd_ColPitch.Value;
            tmp.ColMaxCount = (int)nd_RowNum.Value;
            tmp.RowMaxCount = (int)nd_ColNum.Value;
            tmp.HeightZ = (double)nd_Z.Value;
            return tmp;
        }

        public void SetParameter(cSingleAearSetting tmp)
        {
            //comboBox1.Text = tmp.AearName;
            eAreaNameType eAreaName;
            if ( Enum.TryParse(tmp.AearName, out eAreaName))
            {
                comboBox1.Text = ConvertAreaName_En(eAreaName);
            }

            nd_InitX.Value = (decimal)tmp.StartColPos;
            nd_InitY.Value = (decimal)tmp.StartRowPos;
            nd_RotateX.Value = (decimal)tmp.StartColPos_Rotate;
            nd_RotateY.Value = (decimal)tmp.StartRowPos_Rotate;
            nd_RowPitch.Value = (decimal)tmp.RowPitch;
            nd_ColPitch.Value = (decimal)tmp.ColPith;
            nd_RowNum.Value = (decimal)tmp.ColMaxCount;
            nd_ColNum.Value = (decimal)tmp.RowMaxCount;
            nd_Z.Value = (decimal)tmp.HeightZ;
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
