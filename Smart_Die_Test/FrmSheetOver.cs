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
    public partial class FrmSheetOver : Form
    {
        private string SheetAlramMsg = "";
        public FrmSheetOver(string _AlramMsg)
        {
            InitializeComponent();
            SheetAlramMsg = _AlramMsg;
            label1.Text = SheetAlramMsg;
            _sheetName = _AlramMsg.Split(' ')[0];

            switch (_sheetName)
            {
                case ("Sheet1"):GlobalTool.SetOutPut(OutPutNameType.收纳1真空, false);break;
                case ("Sheet2"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, false); break;
                case ("Sheet3"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, false); break;
                case ("Sheet4"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, false); break;
            }
        }
        string _sheetName = "Sheet1";
        private void FrmSheetOver_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (button2.Text == "蓝膜真空关")
            {
                switch (_sheetName)
                {
                    case ("Sheet1"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, false); break;
                    case ("Sheet2"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, false); break;
                    case ("Sheet3"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, false); break;
                    case ("Sheet4"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, false); break;
                }
                button2.Text = "蓝膜真空开";
            }
            else
            {
                if (button2.Text == "蓝膜真空关")
                {
                    switch (_sheetName)
                    {
                        case ("Sheet1"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, true); break;
                        case ("Sheet2"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, true); break;
                        case ("Sheet3"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, true); break;
                        case ("Sheet4"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, true); break;
                    }
                    button2.Text = "蓝膜真空关";
                }

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            switch (_sheetName)
            {
                case ("Sheet1"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, true); break;
                case ("Sheet2"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, true); break;
                case ("Sheet3"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, true); break;
                case ("Sheet4"): GlobalTool.SetOutPut(OutPutNameType.收纳1真空, true); break;
            }
            bool issetok = false;
            issetok = false;
            if (GlobalTool.SysIni.IsUseBlueVacCheck == true)
            {
                System.Threading.Thread.Sleep(50);
                DateTime StartTime = DateTime.Now;
                while (true)
                {
                    if (DateTime.Now.Subtract(StartTime).TotalMilliseconds > 500)
                    {
                        issetok = false;
                        break;
                    }
                    if (GlobalTool. ReadInPutStatus(InPutNameType.收纳真空))
                    {
                        issetok = true;
                        break;
                    }
                }
                if (issetok == false)
                {
                    MyMessageBox.Show("蓝膜未放好，请重新确认！");
                    return;
                }
            }
            this.Close();
          
        }
    }
}
