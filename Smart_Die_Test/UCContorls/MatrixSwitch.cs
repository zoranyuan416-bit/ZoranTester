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
    public partial class ucMatrixSwitch : UserControl
    {
        public string lbText { set { if (value != null) groupBox35.Text = value; } get { return groupBox35.Text; } }

        public Dictionary<int, Control> MatSWDicUI = new Dictionary<int, Control>();

        public ucMatrixSwitch()
        {
            InitializeComponent();

            MatSWDicUI.Clear();
            for (int i = 0; i < groupBox35.Controls.Count; i++)
            {
                if (groupBox35.Controls[i].Text.Contains("SW"))
                {
                    int Index = Convert.ToInt32(groupBox35.Controls[i].Text.Replace("SW", ""));
                    MatSWDicUI[Index] = groupBox35.Controls[i];
                }
            }
        }

        private void ucMatrixSwitch_Load(object sender, EventArgs e)
        {
        }

        public void UpdateMatSWStatus(Dictionary<int, bool> ReadSwitchDic)
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    var keyArray = ReadSwitchDic.Keys.ToArray();
                    for (int i = 0; i < keyArray.Length; i++)
                    {
                        if (MatSWDicUI.ContainsKey(keyArray[i]))
                            MatSWDicUI[keyArray[i]].BackColor = ReadSwitchDic[keyArray[i]] ? Color.GreenYellow : Color.Transparent;
                        System.Threading.Thread.Sleep(5);
                    }
                }));
            }
            catch
            { }
        }
    }
}
