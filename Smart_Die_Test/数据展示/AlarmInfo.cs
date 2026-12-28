using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    //public enum ErrorTypeEnum
    //{
    //    Unknow,
    //    Maintenance,
    //    TestFlow,
    //    Device,
    //    DataFlow,
    //    CamerInspection,
    //    Axis,
    //}

    //public class AlarmInfo
    //{
    //    public ErrorCodeEnum ErrorCode { get; set; }

    //    public ErrorTypeEnum ErrorType { get; set; }

    //    public string Description_En { get; set; }

    //    public string Description_Ch { get; set; }

    //    public string Reason { get; set; }

    //    public string Solution { get; set; }

    //    public AlarmInfo() : this(ErrorCodeEnum.Unknow, ErrorTypeEnum.Unknow, "Please call semight engineer!", "Unknow", "Please reset software and then try again!") { }

    //    public AlarmInfo(ErrorCodeEnum errorCode, ErrorTypeEnum errorType, string description_En, string reason, string solution)
    //    {
    //        ErrorCode = errorCode;
    //        ErrorType = errorType;
    //        Description_En = description_En;
    //        Reason = reason;
    //        Solution = solution;
    //    }
    //    public AlarmInfo(ErrorCodeEnum errorCode, ErrorTypeEnum errorType, string description_Ch, string description_En, string reason, string solution)
    //    {
    //        ErrorCode = errorCode;
    //        ErrorType = errorType;
    //        Description_En = description_En;
    //        Reason = reason;
    //        Solution = solution;
    //    }
    //}

    //public enum ErrorCodeEnum
    //{
    //    Unknow,
    //    T0041,
    //}

    //public class AlarmLibrary
    //{
    //    private static AlarmLibrary _instance;
    //    private static readonly object _instanceLock = new object();

    //    //定义公有静态属性，提供一个全局访问点
    //    public static AlarmLibrary Instance
    //    {
    //        get
    //        {
    //            if (_instance == null)
    //            {
    //                lock (_instanceLock)
    //                {
    //                    if (_instance == null)
    //                    {
    //                        _instance = new AlarmLibrary();
    //                    }
    //                }
    //            }
    //            return _instance;
    //        }
    //        set { _instance = value; }
    //    }

    //    public AlarmInfo GetAlarmInfo(ErrorCodeEnum errorCode)
    //    {
    //        if (_dicAlarmInfo.ContainsKey(errorCode)) return _dicAlarmInfo[errorCode];

    //        return new AlarmInfo();
    //    }

    //    private Dictionary<ErrorCodeEnum, AlarmInfo> _dicAlarmInfo = new Dictionary<ErrorCodeEnum, AlarmInfo>();

    //    private AlarmLibrary()
    //    {
    //        _dicAlarmInfo.Add(ErrorCodeEnum.T0041, new AlarmInfo(ErrorCodeEnum.T0041, ErrorTypeEnum.TestFlow, "物料已全部取完,请确认！", "All materials have been collected, please confirm!", "", ""));
    //    }
    //}
}
