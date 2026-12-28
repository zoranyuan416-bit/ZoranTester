using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public interface IShaftCard
    {
        bool IsReadPosReal { set; get; }
        bool WaitCmdCompelte();
        string Open(string PortName, string PortNum, string bandrate);
        bool SetMotorSpeed(int addr, string motorNum, int speed);
        bool SetMotorSpeedStart(int addr, string motorNum, int speed);

        bool SetMotorSpeedStop(int addr, string motorNum, int speed);
        bool SetMotorSpeedHome(int addr, string motorNum, int speed);

        bool SetMotorSpeedAdd(int addr, string motorNum, int speed);

        bool MotorHome(int addr, string motorNum);

        bool MotorHomeByNLimit(int addr, string motorNum);

        string ReadMotoHomeStatus(int addr, string motorNum);

        bool SetMotorPostion(int addr, string motorNum, long steps);

        string ReadMotorPostion(int addr, string motorNum);

        double ReadMotorPostion(int addr, string motorNum, int step);

        string ReadMotoRunStatus(int addr, string motorNum);

        string MotorMoveTo(int addr, string motorNum, long steps);
        string MotorMoveTo(int addr, string motorNum, long steps, bool IsWait);

        string MotorSave(int addr);

        string MotorRun(int addr, string motorNum, long steps);
        string MotorRun(int addr, string motorNum, long steps, bool IsWait);

        void Dispose();
        Hashtable CardAxisStatus(int addr, string motorNum);

    }
}
