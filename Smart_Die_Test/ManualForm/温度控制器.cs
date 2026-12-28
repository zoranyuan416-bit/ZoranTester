using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{

    public partial class 温度控制器 : Form
    {
        BindingList<TempData> myRecord;
        public 温度控制器()
        {
            InitializeComponent();

        }
        private WorkStation CurrentWorkStation = WorkStation.RightStageA;
        private void BtnSatrt_Click(object sender, EventArgs e)
        {
            TargetTemp = Convert.ToDouble(textBox4.Text);
            ContorlTemp = new System.Threading.Thread(new ParameterizedThreadStart(Start));
            ContorlTemp.IsBackground = true;
            ContorlTemp.Start(new object[] { (WorkStation)Enum.Parse(typeof(WorkStation), comboBox1.Text), TargetTemp, 500 });  
        }
        Thread ContorlTemp = null;
        private void Start(object Obj)
        {
            object[] obj = (object[])Obj;
            WorkStation value1 = (WorkStation)obj[0];
            double Value2 = (double)obj[1];
            int Value3 = (int)obj[2];
            switch (value1)
            {
                case WorkStation.RightStageA:
                    {
                        GlobalTool.StartHighTestATeperature(Value2, 5, true);
                        break;
                    }
                case WorkStation.LeftStageA:
                    {
                        GlobalTool.StartLowTestATeperature(Value2, 5, true);
                        break;
                    }
            }
        }
        private void btnStop_Click(object sender, EventArgs e)
        {
            if (ContorlTemp != null)
                ContorlTemp.Abort();
            GlobalTool.Tcm1031[CurrentWorkStation].TCM_OutputStatus_SET(0);
             switch ( (WorkStation)Enum.Parse(typeof(WorkStation), comboBox1.Text))
            {
                case WorkStation.RightStageA:
                    {
                        GlobalTool.TecBusy[0] = false;
                        break;
                    }
                case WorkStation.LeftStageA:
                    {
                        GlobalTool.TecBusy[2] = false;
                        break;
                    }
                case WorkStation.RightStageB:
                    {
                        GlobalTool.TecBusy[1] = false;
                        break;
                    }
                case WorkStation.LeftStageB:
                    {
                        GlobalTool.TecBusy[3] = false;
                        break;
                    }
            }
            
        }
        System.Threading.Thread ReadThread = null;
        private double TECTargetTemp;
        private double TargetTemp;
        private void 宇电控制器_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(Enum.GetNames(typeof(WorkStation)));
            comboBox1.SelectedIndex = 0;
            myRecord = new BindingList<TempData>();
            TECTargetTemp=Convert.ToDouble(textBox4.Text);
            if (GlobalTool.Tcm1031.Keys.Count == 0) return;          
            comboBox2.Items.AddRange(Enum.GetNames(typeof(eOutPutMode)));
            ReadThread = new Thread(() => {
                while (true)
                {
                    try
                    {
                        lock (RecordObj)
                        {
                            System.Threading.Thread.Sleep(500);
                            if (myRecord.Count > 10000000)
                            {
                                myRecord.Clear();
                            }
                            TempData td = new TempData();
                            td.Station = CurrentWorkStation;
                            td.ReadTime = DateTime.Now.ToLongTimeString();
                            chart1.Invoke(new Action(() =>
                            {
                                if (GlobalTool.Tcm1031.Keys.Contains(CurrentWorkStation) == true)
                                {
                                    td.Temp2 = (GlobalTool.TcmTempture[CurrentWorkStation]);
                                    myRecord.Add(td);
                                    chart1.Series[0].Points.DataBindXY(myRecord, "ReadTime", myRecord, "Temp2");
                                    chart1.Series[0].Color = Color.Red;
                                    chart1.ChartAreas[0].AxisY.Maximum = chart1.Series[0].Points.FindMaxByValue().YValues[0] + 5;
                                    chart1.ChartAreas[0].AxisY.Minimum = chart1.Series[0].Points.FindMinByValue().YValues[0] - 5;
                                    chart1.Update();
                                }
                            }));
                        }
                    }
                    catch
                    { }
                }
            });
            ReadThread.IsBackground = true;
            ReadThread.Start();
        }
        private object RecordObj = new object();
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentWorkStation = (WorkStation)Enum.Parse(typeof(WorkStation), comboBox1.Text);
          
        }

        private void 宇电控制器_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ReadThread != null)
                ReadThread.Abort();
        }
       

        private void button1_Click(object sender, EventArgs e)
        {
            GlobalTool.Tcm1031[(WorkStation)Enum.Parse(typeof(WorkStation), comboBox1.Text)].TargetTemp_SET(Convert.ToDouble(textBox1.Text));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.Tcm1031[(WorkStation)Enum.Parse(typeof(WorkStation), comboBox1.Text)].TCM_OutPutMode_SET((int)(eOutPutMode)Enum.Parse(typeof(eOutPutMode), comboBox2.Text));
                GlobalTool.Tcm1031[(WorkStation)Enum.Parse(typeof(WorkStation), comboBox1.Text)].TCM_PID_SET(Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox3.Text), Convert.ToDouble(textBox5.Text));
            }
            catch
            { }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
           
            timer1.Start();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsUsePunp)
                GlobalTool.Punp.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
      
    }
}
