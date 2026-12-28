using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class LoadMultipleBar
    {
        [Serializable]
        public class MultipleBarModel
        {
            [DisplayName("编号")]
            public int Index { get; set; }

            [DisplayName("是否完成")]
            public bool IsFinished { get; set; }

            [DisplayName("已获取数")]
            public int FinishCount { get; set; }

            [DisplayName("起始X(mm)")]
            public double StartPosX { get; set; }

            [DisplayName("起始Y(mm)")]
            public double StartPosY { get; set; }

            [DisplayName("结束X(mm)")]
            public double StopPosX { get; set; }

            [DisplayName("结束Y(mm)")]
            public double StopPosY { get; set; }

            [DisplayName("搜索间距(mm)")]
            public double SearchStep { get; set; }


        }

    }
}
