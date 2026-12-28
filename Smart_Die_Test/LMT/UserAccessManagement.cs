using Mysqlx.Expr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class UserAccessManagement
    {
        private static DateTime startRecordTime = DateTime.Now;
        private static string Power = "Operator";
        public static Action ActionCloseSMU = null;

        public static void RecordUserInfor()
        {
            if (STD_IFrameWork.cFrameWork.UserInforData.power==null)
            {
                return;
            }
            var currentPower = STD_IFrameWork.cFrameWork.UserInforData.power;
            if (currentPower != Power)
            {
                startRecordTime = DateTime.Now;
                Power = currentPower;
            }
            if (Power != "Operator")
            {
                //计算权限的持续时间
                TimeSpan duration = DateTime.Now - startRecordTime;
                TimeSpan time = TimeSpan.FromMinutes(GlobalTool.EquipSetting.LogoutTime);
                if (duration >= time)
                {
                    STD_IFrameWork.cFrameWork.UserInforData.power = "Operator";
                    STD_IFrameWork.cFrameWork.UserInforData.User = "Operator";
                    Power = "Operator";
                    GlobalTool.LogView.LogInfor("User Change to Operator!", "User Change to Operator!", System.Drawing.Color.Black);
                    GlobalTool.SetDoorStatus(true);
                    try
                    {
                        if (手动操作.Instance.IsHandleCreated)
                        {
                            if (手动操作.Instance.IsDisposed == false)
                            {
                                手动操作.Instance.Dispose();
                            }
                        }
                    }
                    catch
                    { }
                    try
                    {
                        UserAccessManagement.ActionCloseSMU?.Invoke();
                    }
                    catch (Exception)
                    {

                    }
                    try
                    {
                        if (单元操作.Instance.IsHandleCreated)
                        {
                            if (单元操作.Instance.IsDisposed == false)
                            {
                                单元操作.Instance.Dispose();
                            }
                        }
                    }
                    catch
                    { }

                    try
                    {
                        if (MatrixSwitchConfig.Instance.IsHandleCreated)
                        {
                            if (MatrixSwitchConfig.Instance.IsDisposed == false)
                            {
                                MatrixSwitchConfig.Instance.Dispose();
                            }
                        }
                    }
                    catch
                    { }
                }
            }
        }
    }
}
