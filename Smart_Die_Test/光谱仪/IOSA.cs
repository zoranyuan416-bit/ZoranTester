using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public interface IOSA
    {
        bool IsOSAExist { get; }
        void SetCommand(string cmd);
        double GetCenterWaveLength();
        string GetRawData();
        string GetRawTitle();
        double GetResolution();
        double GetStartWaveLength();
        double GetStopWaveLength();
        string GetSweepResult();
        bool QueryCmdComplete();
        void ResetDevice();
        void SetCenterWavelenth(double data);
        void SetReapetSweep();
        void SetRefLvf(double data);
        void SetResolution(double data);
        void SetSamplingPoints(string Sampling);
        void SetSmooth(string smooth);
        void SetSpan(double data);
        void SetStartWaveLength(double data);
        void SetStopWavelength(double data);
        void SetSweepMode(string mode);
        void SetSweepMode2(string mode, double cw);
        void SingleSweep();
        string GetResult(string cmd);

        string GetSweepResultWithNDW();

        double ReadSPwidth(string db);
    }
}
