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
    public partial class ucAutoDeltectHeight : UserControl
    {
        public List<NumericUpDown> nudX = new List<NumericUpDown>();
        public List<NumericUpDown> nudY = new List<NumericUpDown>();
        public List<CheckBox> Ck = new List<CheckBox>();
        public ucAutoDeltectHeight()
        {
            InitializeComponent();
            nudX.Add(nud_P1_X);
            nudY.Add(nud_P1_Y);
            Ck.Add(ck1);
            nudX.Add(nud_P2_X);
            nudY.Add(nud_P2_Y);
            Ck.Add(ck2);
            nudX.Add(nud_P3_X);
            nudY.Add(nud_P3_Y);
            Ck.Add(ck3);
            nudX.Add(nud_P4_X);
            nudY.Add(nud_P4_Y);
            Ck.Add(ck4);
            nudX.Add(nud_P5_X);
            nudY.Add(nud_P5_Y);
            Ck.Add(ck5);
            nudX.Add(nud_P6_X);
            nudY.Add(nud_P6_Y);
            Ck.Add(ck6);
            nudX.Add(nud_P7_X);
            nudY.Add(nud_P7_Y);
            Ck.Add(ck7);
            nudX.Add(nud_P8_X);
            nudY.Add(nud_P8_Y);
            Ck.Add(ck8);
            nudX.Add(nud_P9_X);
            nudY.Add(nud_P9_Y);
            Ck.Add(ck9);
        }
        private cAutoDetectHightParameter AutoDetectParameter = new cAutoDetectHightParameter();
        public string UcName
        {
            get { return label12.Text; }
            set {
                try
                {
                  
                    label12.Text = value;
                }
                catch
                { }
            }
        }
        public cAutoDetectHightParameter GetDetectParameter()
        {
            AutoDetectParameter.AutoDetectZStep =(double) nud_AutoZStep.Value;
            AutoDetectParameter.AutoEndDetectZHeight = (double)nud_AutoEndZ.Value;
            AutoDetectParameter.AutoStartDetectZHeight = (double)nud_AutoStartZ.Value;
            AutoDetectParameter.AutoDetectPos.Clear();
            AutoDetectParameter.SheetName = label12.Text;
            for (int i = 0; i < Ck.Count; i++)
            {
                cAutoDetectPoints tmp = new cAutoDetectPoints();
                tmp.XPos = (double)nudX[i].Value;
                tmp.YPos = (double)nudY[i].Value;
                tmp.IsNeedDetect = Ck[i].Checked;
                AutoDetectParameter.AutoDetectPos.Add(tmp);
            }
            return AutoDetectParameter;
        }
        
        public void SetDetectParameter(cAutoDetectHightParameter tmp)
        {
            if (tmp == null) return;
            nud_AutoEndZ.Value = (decimal)tmp.AutoEndDetectZHeight;
            nud_AutoStartZ.Value = (decimal)tmp.AutoStartDetectZHeight;
            nud_AutoZStep.Value = (decimal)tmp.AutoDetectZStep;
            for (int i = 0; i < tmp.AutoDetectPos.Count; i++)
            {
                nudX[i].Value = (decimal)tmp.AutoDetectPos[i].XPos;
                nudY[i].Value = (decimal)tmp.AutoDetectPos[i].YPos;
                Ck[i].Checked = tmp.AutoDetectPos[i].IsNeedDetect;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            double Pos1 = 0;
            double Pos2 = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos1);
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref Pos2);
            nudX[Convert.ToInt16(btn.Tag) - 1].Value = (decimal)Pos1;
            nudY[Convert.ToInt16(btn.Tag) - 1].Value = (decimal)Pos2;

        }

        private void ucAutoDeltectHeight_Load(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            double Pos2 = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos2);
            nud_AutoStartZ.Value = (decimal)Pos2;

        }

        private void button10_Click(object sender, EventArgs e)
        {
            double Pos2 = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos2);
           nud_AutoEndZ.Value = (decimal)Pos2;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < Ck.Count; i++)
            {
                Ck[i].Checked = checkBox1.Checked;
            }
        }
        public bool GetIsNeedCkAutoDetectHeight()
        {
            return checkBox1.Checked;
        }
    }

    [Serializable]
    public class cAutoDetectHightParameter
    {
        public bool IsAutoDetectHeight { set; get; }
        public string SheetName { set; get; }
        public double AutoStartDetectZHeight { set; get; }
        public double AutoEndDetectZHeight { set; get; }
        public double AutoDetectZStep { set; get; }
        private List<cAutoDetectPoints> _AutoDetectPos = new List<cAutoDetectPoints>();
        public List<cAutoDetectPoints> AutoDetectPos { set { _AutoDetectPos = value; } get { return _AutoDetectPos; } }
    }
    [Serializable]
    public class cAutoDetectPoints
    {
        public double XPos { set; get; }
        public double YPos { set; get; }
        public bool IsNeedDetect { set; get; }
        
    }
}
