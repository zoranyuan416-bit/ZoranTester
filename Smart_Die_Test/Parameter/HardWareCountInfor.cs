using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public delegate void PropertyChangedEventHandler(string Msg, double NewValue);

    public class HardWareCountInfor
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private double _Tool1CurrentCount = 0;
        private double _Tool2CurrentCount = 0;
        private double _Tool3CurrentCount = 0;
        private double _PinACurrentCount = 0;
        private double _PinBCurrentCount = 0;
        private double _BluePinCurrentCount = 0;
        private double _RightRotationCurrentCount = 0;
        private double _LeftRotationCurrentCount = 0;
        private double _stageCount = 0;
        private double _LoadSrewCount = 0;
        private double _UnLoadSrewCount = 0;
        private int _CleanRCurCount = 0;
        private int _CleanLCurCount = 0;
        public double Tool1CurrentCount { set { _Tool1CurrentCount = value; OnPropertyChanged("ToolA", value); } get { return _Tool1CurrentCount; } }
        public double Tool2CurrentCount { set { _Tool2CurrentCount = value; OnPropertyChanged("ToolB", value); } get { return _Tool2CurrentCount; } }
        public double Tool3CurrentCount { set { _Tool3CurrentCount = value; OnPropertyChanged("ToolC", value); } get { return _Tool3CurrentCount; } }
        public double PinACurrentCount { set { _PinACurrentCount = value; OnPropertyChanged("PinA", value); } get { return _PinACurrentCount; } }
        public double PinBCurrentCount { set { _PinBCurrentCount = value; OnPropertyChanged("PinB", value); } get { return _PinBCurrentCount; } }
        public double BluePinCurrentCount { set { _BluePinCurrentCount = value; OnPropertyChanged("BluePin", value); } get { return _BluePinCurrentCount; } }
        public double RightRotationCurrentCount { set { _RightRotationCurrentCount = value; OnPropertyChanged("RR", value); } get { return _RightRotationCurrentCount; } }
        public double LeftRotationCurrentCount { set { _LeftRotationCurrentCount = value; OnPropertyChanged("LR", value); } get { return _LeftRotationCurrentCount; } }
        public double StageCount { set { _stageCount = value; OnPropertyChanged("Stage", value); } get { return _stageCount; } }

        public double LoadSrewCount { set { _LoadSrewCount = value; OnPropertyChanged("LoadSrewCount", value); } get { return _LoadSrewCount; } }
        public double UnLoadSrewCount { set { _UnLoadSrewCount = value; OnPropertyChanged("UnLoadSrewCount", value); } get { return _UnLoadSrewCount; } }

        public int RCleanCount { set { _CleanRCurCount = value; OnPropertyChanged("RClean", value); } get { return _CleanRCurCount; } }
        public int LCleanCount { set { _CleanLCurCount = value; OnPropertyChanged("LClean", value); } get { return _CleanLCurCount; } }
        private void OnPropertyChanged(string Msg, double NewValue)
        {

            if (this.PropertyChanged != null)//判断事件是否有处理函数
            {
                this.PropertyChanged(Msg, NewValue);
            }
        }
    }
}
