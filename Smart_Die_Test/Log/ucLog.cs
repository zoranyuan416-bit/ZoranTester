using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Reflection;
using System.IO;

namespace Smart_Die_Test
{
    public delegate void OnAlarmMsg(string Msg,string EnMsg);
    public partial class ucLog : UserControl
    {

        public event OnAlarmMsg AlarmMsg;//报警事件
        public ucLog()
        {
            InitializeComponent();
        }
        private object DataLogObj = new object();
        public void InsertDataInfor(string Msg)
        {
            lock (DataLogObj)
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(STD_IFrameWork.cFrameWork.ApplicationLog + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "_DataFlow.Alrmlog", true))
                {
                    sw.Write(DateTime.Now.ToString() + ">>" + Msg + Environment.NewLine);
                    sw.Close();
                }
            }
        }
        private object AlarmObj = new object();
        public void InsertAlarmInfor(string Msg)
        {
            lock (AlarmObj)
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(STD_IFrameWork.cFrameWork.ApplicationLog + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "_Alarm.Alrmlog", true))
                {
                    sw.Write(DateTime.Now.ToString() + ">>" + Msg + Environment.NewLine);
                    sw.Close();
                }
            }
        }
        object obj = new object();
        public void LogInfor(string Msg, string EnMsg, Color SetColor)
        {
            StackFrame frame = new StackFrame(1);       //偏移一个函数位,也即是获取当前函数的前一个调用函数
            MethodBase method = frame.GetMethod();
            Msg = Msg.Trim();
            if (method.Name.Contains("UpdateReslutToView>b__0") && Msg.Contains("ystem.ArgumentOutOfRangeException"))
            {
            }
            if (!this.IsHandleCreated && !this.listView1.Created)
            {
                //lock (obj)
                //{
                //    string OldMsg = Msg;
                //    string LogFile = STD_IFrameWork.cFrameWork.ApplicationLog + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + ".log";
                //    if (System.IO.File.Exists(LogFile) == false)
                //    {
                //        using (System.IO.StreamWriter sw = new StreamWriter(LogFile, true))
                //        {
                //            sw.WriteLine("LogTime,信息类型,函数名称,信息");
                //            sw.Close();
                //        }
                //    }
                //    using (System.IO.StreamWriter sw = new StreamWriter(LogFile, true))
                //    {
                //        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "," + (SetColor == Color.Red ? "Alrm" : "Tips") + "," + method.Name + "," + OldMsg.Trim());
                //        sw.Close();
                //    }
                //}
                return;
            }

            this.Invoke(new Action(() =>
            {
                try
                {
                    lock (obj)
                    {
                        string OldMsg = Properties.Settings.Default.DefaultLanguage == "en" ? EnMsg : Msg;
                        listView1.Columns[1].Width = listView1.Width - listView1.Columns[0].Width - 10;
                        ListViewItem item = new ListViewItem();
                        item.Text = DateTime.Now.ToString("HH:mm:ss");
                        try
                        {
                            Msg = (method.Name + ">>" + Msg);
                        }
                        catch
                        { }
                        item.SubItems.Add(OldMsg);
                        item.ForeColor = SetColor;
                        if (SetColor == Color.Red)
                        {
                            if (AlarmMsg != null)
                            {
                                AlarmMsg(Msg, EnMsg);
                            }
                        }
                        string LogFile = STD_IFrameWork.cFrameWork.ApplicationLog + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + ".log";
                        if (System.IO.File.Exists(LogFile) == false)
                        {
                            using (System.IO.StreamWriter sw = new StreamWriter(LogFile, true))
                            {
                                if (Properties.Settings.Default.DefaultLanguage == "en")
                                { sw.WriteLine("LogTime,MsgTpe,FunName,Msg"); }
                                else
                                {
                                    sw.WriteLine("LogTime,信息类型,函数名称,信息");
                                }
                                sw.Close();
                            }
                        }
                        using (System.IO.StreamWriter sw = new StreamWriter(LogFile, true))
                        {
                            sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ms") + "," + (SetColor == Color.Red ? "Alrm" : "Tips") + "," + method.Name + "," + OldMsg.Trim());
                            sw.Close();
                        }

                        listView1.Items.Insert(0, item);
                        if (listView1.Items.Count > 100)
                            listView1.Items.Clear();
                        Application.DoEvents();
                    }
                }
                catch (Exception ex)
                {
                }
            }));
        }
    }
}
