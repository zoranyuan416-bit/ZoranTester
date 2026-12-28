using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Smart_Die_Test.测试条件设定;

namespace Smart_Die_Test
{

    public class TempData
    {
        public WorkStation Station
        { get; set; }
        public double Temp2
        { get; set; }
        public string ReadTime
        { get; set; }
    }
    static class Program
    {

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Process instance = RunningInstance();

            if (instance == null)
            {
                //没有实例在运行
                //Application.Run(new DataShow());
                //return;
                //Application.Run(new RecalculateTool());
                //return;

                SystemConfiguration systemConfiguration = new SystemConfiguration();

                Properties.Settings.Default.DefaultLanguage = "en";
                //if (IAutomationDevice.mGlobal.ToTryLoad<SystemConfiguration>(ref systemConfiguration, GlobalTool.Path_System_Setting))
                //{
                //    Properties.Settings.Default.DefaultLanguage = systemConfiguration.SystemLang == "EN" ? "en" : "";
                //}

                Thread.CurrentThread.CurrentUICulture = new CultureInfo(Properties.Settings.Default.DefaultLanguage);

                #region 语言设置（英语-en 中文-zh 日语-ja）

                Task.Run(() =>
                {
                    // 语言设置（英语-en 中文-zh） // zxf 20241203
                    if (!MultiLanguageHelper.Instance.ReadXMLText(AppDomain.CurrentDomain.BaseDirectory + @"Language\MultiLanguage.xml"))
                    {
                        MyMessageBox.Show("Multi Language file read failed!");
                        return;
                    }

                    MultiLanguageHelper.Instance.SetLanguage(Properties.Settings.Default.DefaultLanguage == "en" ? LanguageType.English : LanguageType.Chinese);
                    MultiLanguangeButtonText.Instance.SetLanguangeType(Properties.Settings.Default.DefaultLanguage == "en" ? LanguageType.English : LanguageType.Chinese);
                });
                //Application.Run(new DataShow());
                //return;
                #endregion

                #region 离线配置recipe
                //Smart_Die_Test.测试条件设定.测试条件设定界面 frm = new 测试条件设定.测试条件设定界面();
                //frm.ShowDialog(); return;
                #endregion

                Application.Run(new Form1());
                string exeName = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
                string[] exeArray = exeName.Split('\\');
                RunCmd("taskkill /im " + exeArray[exeArray.Length - 1] + " /f ");
            }
            else
            {
                //已经有一个实例在运行
                HandleRunningInstance(instance);
            }

        }

        #region  确保程序只运行一个实例
        private static Process RunningInstance()
        {
            Process current = Process.GetCurrentProcess();
            Process[] processes = Process.GetProcessesByName(current.ProcessName);
            //遍历与当前进程名称相同的进程列表  
            foreach (Process process in processes)
            {
                //如果实例已经存在则忽略当前进程  
                if (process.Id != current.Id)
                {
                    //保证要打开的进程同已经存在的进程来自同一文件路径
                    //if (Assembly.GetExecutingAssembly().Location.Replace("/", "\\") == current.MainModule.FileName)
                    //{
                    //返回已经存在的进程
                    return process;

                    //}
                }
            }
            return null;
        }
        /// <summary>    
        /// 运行DOS命令    
        /// DOS关闭进程命令(ntsd -c q -p PID )PID为进程的ID    
        /// </summary>    
        /// <param name="command"></param>    
        /// <returns></returns>    
        public static string RunCmd(string command)
        {
            System.Diagnostics.Process p = new System.Diagnostics.Process();
            p.StartInfo.FileName = "cmd.exe";
            p.StartInfo.Arguments = "/c " + command;
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.RedirectStandardInput = true;
            p.StartInfo.RedirectStandardOutput = true;
            p.StartInfo.RedirectStandardError = true;
            p.StartInfo.CreateNoWindow = true;

            p.Start();
            return p.StandardOutput.ReadToEnd();

        }
        private static void HandleRunningInstance(Process instance)
        {
            MessageBox.Show("Software is already running！", "Tips:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ShowWindowAsync(instance.MainWindowHandle, 1);  //调用api函数，正常显示窗口
            SetForegroundWindow(instance.MainWindowHandle); //将窗口放置最前端
        }
        [DllImport("User32.dll")]
        private static extern bool ShowWindowAsync(System.IntPtr hWnd, int cmdShow);
        [DllImport("User32.dll")]
        private static extern bool SetForegroundWindow(System.IntPtr hWnd);
        #endregion

    }
}
