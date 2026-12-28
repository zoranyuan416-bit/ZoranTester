using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    [Serializable]
    public class TestData : BaseInfo
    {
        public string StaffID { get; set; }
        public string LotSN { get; set; }
        public string WaferSN { get; set; }
        public string TypeSN { get; set; }
        public string EquipmentNo { get; set; }
        public string TestPlanFile { get; set; }

        public string SiteNo { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        public DateTime RightStartTime { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        public DateTime RightEndTime { get; set; }

        public string PartInformation { get; set; }
    }

    [Serializable]
    public class TestDataDto : BaseInfo
    {
        public string StaffID { get; set; }
        public string LotSN { get; set; }
        public string WaferSN { get; set; }
        public string TypeSN { get; set; }
        public string EquipmentNo { get; set; }
        public string TestPlanFile { get; set; }

        public string SiteNo { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        public DateTime RightStartTime { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        public DateTime RightEndTime { get; set; }

        public cPartInformation PartInformation { get; set; }
    }

    [Serializable]
    public class BaseInfo
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// PreTest / Post
        /// </summary>
        public string Operation { get; set; }

        /// <summary>
        /// 二维码
        /// </summary>
        public string Barcoede { get; set; }

        /// <summary>
        /// OCR
        /// </summary>
        public string SN { get; set; }

        /// <summary>
        /// 下料槽号
        /// </summary>
        public int Slot { get; set; }

        /// <summary>
        /// 鱼骨夹具索引号
        /// </summary>
        public int LoadFixtureIndex { get; set; }

        /// <summary>
        /// 鱼骨夹具行号
        /// </summary>
        public int LoadFixtureRow { get; set; }

        /// <summary>
        /// 鱼骨夹具列号
        /// </summary>
        public int LoadFixtureColumn { get; set; }

        public string LoadType { get; set; }
        public string UnloadType { get; set; }

        /// <summary>
        /// 鱼骨夹具索引号
        /// </summary>
        public int UnloadFixtureIndex { get; set; }

        /// <summary>
        /// 鱼骨夹具行号
        /// </summary>
        public int UnloadFixtureRow { get; set; }

        /// <summary>
        /// 鱼骨夹具列号
        /// </summary>
        public int UnloadFixtureColumn { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        public DateTime EndTime { get; set; }

    }
}
