using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public static class MySqlHelper
    {
        private const string connectionString = "server=localhost;user=root;password=123456;database=lmt";
        private const string tableNameTestData = "testdata";

        public static bool Connect()
        {
            bool ret = true;
            // 连接字符串
            
            /*定义数据库连接语句，server为数据库路径，localhost表示本地，port默认3306，database表示数据库名，user表示安装数据库的时候设置的数据库用户名，password为密码*/
            MySqlConnection conn = new MySqlConnection(connectionString);//新建数据库连接
                                                                         
            using (MySqlConnection connection = new MySqlConnection(connectionString)) // 创建连接对象
            {
                try
                {
                    // 打开连接
                    connection.Open();
                }
                catch (Exception ex)
                {
                    ret = false;
                }
                finally
                {
                    // 关闭连接
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <returns>DataTable</returns>
        public static DataTable ExecuteQuery(string query)
        {
            DataTable dataTable = new DataTable();
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connectionString))
            {
                adapter.SelectCommand.CommandTimeout = 30;
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        public static int ExecuteNonQuery(string query)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                MySqlCommand command = new MySqlCommand(query, connection);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        #region TestData

        /// <summary>
        /// 查询所有
        /// </summary>
        /// <returns>DataTable</returns>
        public static DataTable QueryTestData()
        {
            string query = $"SELECT * FROM {tableNameTestData}";
            DataTable dataTable = new DataTable();
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connectionString))
            {
                adapter.SelectCommand.CommandTimeout = 30;
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        public static bool InsertTestData(List<TestData1> dbDatas, out long id)
        {
            id = 0;
            if (dbDatas?.Count < 1) return false;

            // 插入项名称
            List<string> fields = new List<string>
            {
                "Thrsh_dc", "Eff_dc", "Lin_dc","Iop1_at pdc(1)", "Iop2_at pdc(2)", "Iop_dc",  "Vop1@Iop1", "Vop2@Iop2", "Vop_dc","V_f_dc",
                "Reverse_Voltage",  "Res_dc", "PCE1@Iop1", "PCE2@Iop2", "PCE_dc", "P@fixed", "P@fixed2", "P@fixed3", "P@fixed4", "MPDI_400MA",
                "MPDI_1000MA", "MPDI_1600MA", "MPD_RESP_400MA", "MPD_RESP_1000MA", "MPD_RESP_1600MA", "Kinkpwr", "Kinkcur", "Purg_pk_p", "Purg_pk_i", "PeakWL_at_Iop1",
                "PeakWL_at_Iop2", "PeakWL_at_Iop3", "PeakWL_at_Iop4", "SMSR_at_Iop1", "SMSR_at_Iop2", "SMSR_at_Iop3", "SMSR_at_Iop4", "Amp_at_PKWL_Iop1", "Amp_at_PKWL_Iop2", "Amp_at_PKWL_Iop3",
                "Amp_at_PKWL_Iop4", "Fh", "Fv", "dFh", "dFv", "AR",
            };

            string tmpFields = string.Empty;
            fields.ForEach(x => tmpFields += $"`{x}`,");
            tmpFields = tmpFields.Remove(tmpFields.Length - 1);

            // 插入项数据
            string tmpDatas = string.Empty;
            foreach (var dbData in dbDatas)
            {
                tmpDatas += "(";
                tmpDatas += $"{dbData.Thrsh_dc}, {dbData.Eff_dc}, {dbData.Lin_dc}, {dbData.Iop1_atpdc1}, {dbData.Iop2_atpdc2}, {dbData.Iop_dc}, {dbData.Vop1atIop1}, {dbData.Vop2atIop2}, {dbData.Vop_dc}, {dbData.V_f_dc},";
                tmpDatas += $"{dbData.Reverse_Voltage}, {dbData.Res_dc}, {dbData.PCE1atIop1}, {dbData.PCE2atIop2}, {dbData.PCE_dc}, {dbData.Patfixed}, {dbData.Patfixed2}, {dbData.Patfixed3}, {dbData.Patfixed4}, {dbData.MPDI_400MA},";
                tmpDatas += $"{dbData.MPDI_1000MA}, {dbData.MPDI_1600MA}, {dbData.MPD_RESP_400MA}, {dbData.MPD_RESP_1000MA}, {dbData.MPD_RESP_1600MA}, {dbData.Kinkpwr}, {dbData.Kinkcur}, {dbData.Purg_pk_p}, {dbData.Purg_pk_i}, {dbData.PeakWL_at_Iop1},";
                tmpDatas += $"{dbData.PeakWL_at_Iop2}, {dbData.PeakWL_at_Iop3}, {dbData.PeakWL_at_Iop4}, {dbData.SMSR_at_Iop1}, {dbData.SMSR_at_Iop2}, {dbData.SMSR_at_Iop3}, {dbData.SMSR_at_Iop4}, {dbData.Amp_at_PKWL_Iop1}, {dbData.Amp_at_PKWL_Iop2}, {dbData.Amp_at_PKWL_Iop3},";
                tmpDatas += $"{dbData.Amp_at_PKWL_Iop4}, {dbData.Fh}, {dbData.Fv}, {dbData.dFh}, {dbData.dFv}, {dbData.AR}";
                tmpDatas += "),";
            }

            tmpDatas = tmpDatas.Remove(tmpDatas.Length - 1);

            // 插入数据库的SQL语句
            string query = $"INSERT INTO {tableNameTestData} ({string.Join(",", tmpFields)}) VALUES {tmpDatas};";
            //query = "INSERT INTO `lmt_table` (`SerialNumber`, `TestLevel`, `Elnum`, `TesterID`, `SpecDocNo`, `ProgRev`, `ProgDate`, `OperatorID`, `PartNumber`, `ProductFamily`, `TestRecipeName`, `TestRecipeRev`, `SpecRev`, `AssemblyLot`, `WaferID`, `DiscDate`, `DiscTime`, `Fixt_temp`, `MWRID`, `CHIPID`, `Thrsh_dc`, `Eff_dc`, `Lin_dc`, `Vop1@Iop1`, `Vop2@Iop2`, `Vop_dc`, `V_f_dc`, `Reverse_Voltage`, `Res_dc`, `PCE1@Iop1`, `PCE2@Iop2`, `PCE_dc`, `Iop1_at pdc(1)`, `Iop2_at pdc(2)`, `Iop_dc`, `Idc_int`, `P@fixed`, `P@fixed2`, `P@fixed3`, `P@fixed4`, `MPDI_400MA`, `MPDI_1000MA`, `MPDI_1600MA`, `MPD_RESP_400MA`, `MPD_RESP_1000MA`, `MPD_RESP_1600MA`, `Kinkpwr`, `Kinkcur`, `Purg_pk_p`, `Purg_pk_i`, `PeakWL_at_Iop1`, `PeakWL_at_Iop2`, `PeakWL_at_Iop3`, `PeakWL_at_Iop4`, `SidePeakWL_at_Iop`, `Amp_at_PKWL_Iop1`, `Amp_at_PKWL_Iop2`, `Amp_at_PKWL_Iop3`, `Amp_at_PKWL_Iop4`, `Amp_at_SidePKWL_Iop`, `MeanWL`, `Sigma(Spec_width)`, `SMSR_at_Iop1`, `SMSR_at_Iop2`, `SMSR_at_Iop3`, `SMSR_at_Iop4`, `Power_1(mW)`, `Current_1(mA)`, `SMSR_1(dB)`, `PKWL_1(nm)`, `SidePKWL_1(nm)`, `Amp_at_PKWL_1(dBm)`, `Amp_at_SidePKWL_1(dBm)`, `sigma(Spec_width)_1(nm)`, `WL_Range`, `Par_width_Iop`, `Par_width_Iop1`, `Par_width_Iop2`, `Par_steer`, `Par_cent_Iop`, `Par_cent_Iop1`, `Par_cent_Iop2`, `Perp_width_Iop`, `Perp_cent_Iop`, `Par_rpl_Iop`, `Par_rpl_Iop1`, `Par_rpl_Iop2`, `Perp_rpl_Iop`, `Vector1`, `Vector2`, `Vector3`, `Vector4`, `I_lkg_dc_1`, `I_lkg_dc_2`, `Delta Ith_MA`, `Delta Ith_PCT`, `Delta PWL_NM`, `Delta Iop_PCT`, `Fishbone_Load`, `Fishbone_Unlock`, `CoS_Locate`, `CoS_OCR`, `CoS_Load`, `CoS_Move2Test`, `CoS_Repositioning`, `CoS_ProbeContact`, `CoS_ContactCheck`, `CoS_LIV`, `CoS_TestHeadsSwitch`, `CoS_Spectrum_x.xW`, `CoS_Spectrum_x.xA`, `CoS_FF`, `CoS_Unload`, `Fishbone Lock`, `Fishbone_Unload`, `Fh`, `Fv`, `dFh`, `dFv`, `AR`) VALUES ('a', 'a', '1', 'a', 'a', 'a', '9999-12-31 23:59:59', 'a', 'a', 'a', 'a', 'a', 'a', 'a', 'a', '9999-12-31 23:59:59', '9999-12-31 23:59:59', '1', 'a', 'a', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1');";

            // 创建数据库连接
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                // 创建数据库命令
                MySqlCommand cmd = new MySqlCommand(query, conn);
                //for (int i = 0; i < fields.Count; i++)
                //{
                //    cmd.Parameters.AddWithValue($"@{fields[i]}", datas[i]); // 将用户名参数传入
                //}

                try
                {
                    conn.Open(); // 打开连接
                    cmd.ExecuteNonQuery(); // 执行插入操作
                    id = cmd.LastInsertedId;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool InsertTestData(List<string> fields, List<object> datas)
        {
            if (fields?.Count < 1 || datas?.Count < 1 || datas?.Count != fields?.Count) return false;

            string tmpFields = string.Empty;
            fields.ForEach(x => tmpFields += $"`{x}`,");
            tmpFields = tmpFields.Remove(tmpFields.Length - 1);

            string tmpDatas = string.Empty;
            datas.ForEach(x => tmpDatas += $"{x},");
            tmpDatas = tmpDatas.Remove(tmpDatas.Length - 1);

            // 插入数据库的SQL语句
            string query = $"INSERT INTO {tableNameTestData} ({string.Join(",", tmpFields)}) VALUES ({tmpDatas})";
            //query = "INSERT INTO `lmt_table` (`SerialNumber`, `TestLevel`, `Elnum`, `TesterID`, `SpecDocNo`, `ProgRev`, `ProgDate`, `OperatorID`, `PartNumber`, `ProductFamily`, `TestRecipeName`, `TestRecipeRev`, `SpecRev`, `AssemblyLot`, `WaferID`, `DiscDate`, `DiscTime`, `Fixt_temp`, `MWRID`, `CHIPID`, `Thrsh_dc`, `Eff_dc`, `Lin_dc`, `Vop1@Iop1`, `Vop2@Iop2`, `Vop_dc`, `V_f_dc`, `Reverse_Voltage`, `Res_dc`, `PCE1@Iop1`, `PCE2@Iop2`, `PCE_dc`, `Iop1_at pdc(1)`, `Iop2_at pdc(2)`, `Iop_dc`, `Idc_int`, `P@fixed`, `P@fixed2`, `P@fixed3`, `P@fixed4`, `MPDI_400MA`, `MPDI_1000MA`, `MPDI_1600MA`, `MPD_RESP_400MA`, `MPD_RESP_1000MA`, `MPD_RESP_1600MA`, `Kinkpwr`, `Kinkcur`, `Purg_pk_p`, `Purg_pk_i`, `PeakWL_at_Iop1`, `PeakWL_at_Iop2`, `PeakWL_at_Iop3`, `PeakWL_at_Iop4`, `SidePeakWL_at_Iop`, `Amp_at_PKWL_Iop1`, `Amp_at_PKWL_Iop2`, `Amp_at_PKWL_Iop3`, `Amp_at_PKWL_Iop4`, `Amp_at_SidePKWL_Iop`, `MeanWL`, `Sigma(Spec_width)`, `SMSR_at_Iop1`, `SMSR_at_Iop2`, `SMSR_at_Iop3`, `SMSR_at_Iop4`, `Power_1(mW)`, `Current_1(mA)`, `SMSR_1(dB)`, `PKWL_1(nm)`, `SidePKWL_1(nm)`, `Amp_at_PKWL_1(dBm)`, `Amp_at_SidePKWL_1(dBm)`, `sigma(Spec_width)_1(nm)`, `WL_Range`, `Par_width_Iop`, `Par_width_Iop1`, `Par_width_Iop2`, `Par_steer`, `Par_cent_Iop`, `Par_cent_Iop1`, `Par_cent_Iop2`, `Perp_width_Iop`, `Perp_cent_Iop`, `Par_rpl_Iop`, `Par_rpl_Iop1`, `Par_rpl_Iop2`, `Perp_rpl_Iop`, `Vector1`, `Vector2`, `Vector3`, `Vector4`, `I_lkg_dc_1`, `I_lkg_dc_2`, `Delta Ith_MA`, `Delta Ith_PCT`, `Delta PWL_NM`, `Delta Iop_PCT`, `Fishbone_Load`, `Fishbone_Unlock`, `CoS_Locate`, `CoS_OCR`, `CoS_Load`, `CoS_Move2Test`, `CoS_Repositioning`, `CoS_ProbeContact`, `CoS_ContactCheck`, `CoS_LIV`, `CoS_TestHeadsSwitch`, `CoS_Spectrum_x.xW`, `CoS_Spectrum_x.xA`, `CoS_FF`, `CoS_Unload`, `Fishbone Lock`, `Fishbone_Unload`, `Fh`, `Fv`, `dFh`, `dFv`, `AR`) VALUES ('a', 'a', '1', 'a', 'a', 'a', '9999-12-31 23:59:59', 'a', 'a', 'a', 'a', 'a', 'a', 'a', 'a', '9999-12-31 23:59:59', '9999-12-31 23:59:59', '1', 'a', 'a', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1');";

            // 创建数据库连接
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                // 创建数据库命令
                MySqlCommand cmd = new MySqlCommand(query, conn);
                //for (int i = 0; i < fields.Count; i++)
                //{
                //    cmd.Parameters.AddWithValue($"@{fields[i]}", datas[i]); // 将用户名参数传入
                //}

                try
                {
                    conn.Open(); // 打开连接
                    cmd.ExecuteNonQuery(); // 执行插入操作
                }
                catch (Exception ex)
                {
                }
            }

            return true;
        }

        #endregion


        #region UnloadFishBoneInfo

        /// <summary>
        /// 查询所有
        /// </summary>
        /// <returns>DataTable</returns>
        public static DataTable QueryUnloadFishBoneInfo()
        {
            string query = $"SELECT * FROM {tableNameTestData}";
            DataTable dataTable = new DataTable();
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connectionString))
            {
                adapter.SelectCommand.CommandTimeout = 30;
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        /// <summary>
        /// 查询所有
        /// </summary>
        /// <returns>DataTable</returns>
        public static List<BaseInfo> QueryBaseInfo()
        {
            List<BaseInfo> baseInfos = new List<BaseInfo>();
            try
            {
                string strColumns = "ID, Operation, Barcoede, SN, Slot, LoadFixtureIndex, LoadFixtureRow, LoadFixtureColumn, LoadType, UnloadType, UnloadFixtureIndex, UnloadFixtureRow, UnloadFixtureColumn, StartTime, EndTime";
                string query = $"SELECT {strColumns} FROM {tableNameTestData} where Operation='PreTest';";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var command = new MySqlCommand(query, conn))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                baseInfos.Add(new BaseInfo
                                {
                                    ID = Convert.ToInt64(reader["ID"]),
                                    Operation = reader["Operation"].ToString(),
                                    Barcoede = reader["Barcoede"].ToString(),
                                    SN = reader["SN"].ToString(),
                                    Slot = Convert.ToInt32(reader["Slot"]),
                                    LoadFixtureIndex = Convert.ToInt32(reader["LoadFixtureIndex"]),
                                    LoadFixtureRow = Convert.ToInt32(reader["LoadFixtureRow"]),
                                    LoadFixtureColumn = Convert.ToInt32(reader["LoadFixtureColumn"]),
                                    LoadType = reader["LoadType"].ToString(),
                                    UnloadType = reader["UnloadType"].ToString(),
                                    UnloadFixtureIndex = Convert.ToInt32(reader["UnloadFixtureIndex"]),
                                    UnloadFixtureRow = Convert.ToInt32(reader["UnloadFixtureRow"]),
                                    UnloadFixtureColumn = Convert.ToInt32(reader["UnloadFixtureColumn"]),
                                    StartTime = Convert.ToDateTime(reader["StartTime"]),
                                    EndTime = Convert.ToDateTime(reader["EndTime"]),
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            
            return baseInfos;
        }

        public static List<long> QueryPostChipOcr(string ocr, int LoadFixturRow, int LoadFixturCol)
        {
            List<long> idList = new List<long>();
            try
            {
                string strColumns = "ID";
                string query = $"SELECT {strColumns} FROM {tableNameTestData} where Operation='PreTest' and UnloadFixtureRow = {LoadFixturRow} and UnloadFixtureColumn = {LoadFixturCol};";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var command = new MySqlCommand(query, conn))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                idList.Add(Convert.ToInt64(reader["ID"]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return idList;
        }

        public static List<TestDataDto> QueryTestData(long id)
        {
            List<TestDataDto> testDatas = new List<TestDataDto>();
            try
            {
                string query = $"SELECT * FROM {tableNameTestData} where ID={id};";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var command = new MySqlCommand(query, conn))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                testDatas.Add(new TestDataDto
                                {
                                    ID = Convert.ToInt64(reader["ID"]),
                                    Operation = reader["Operation"].ToString(),
                                    Barcoede = reader["Barcoede"].ToString(),
                                    SN = reader["SN"].ToString(),
                                    Slot = Convert.ToInt32(reader["Slot"]),
                                    LoadFixtureIndex = Convert.ToInt32(reader["LoadFixtureIndex"]),
                                    LoadFixtureRow = Convert.ToInt32(reader["LoadFixtureRow"]),
                                    LoadFixtureColumn = Convert.ToInt32(reader["LoadFixtureColumn"]),
                                    LoadType = reader["LoadType"].ToString(),
                                    UnloadType = reader["UnloadType"].ToString(),
                                    UnloadFixtureIndex = Convert.ToInt32(reader["UnloadFixtureIndex"]),
                                    UnloadFixtureRow = Convert.ToInt32(reader["UnloadFixtureRow"]),
                                    UnloadFixtureColumn = Convert.ToInt32(reader["UnloadFixtureColumn"]),
                                    StartTime = Convert.ToDateTime(reader["StartTime"]),
                                    EndTime = Convert.ToDateTime(reader["EndTime"]),
                                    StaffID = reader["StaffID"].ToString(),
                                    LotSN = reader["LotSN"].ToString(),
                                    WaferSN = reader["WaferSN"].ToString(),
                                    TypeSN = reader["TypeSN"].ToString(),
                                    EquipmentNo = reader["EquipmentNo"].ToString(),
                                    TestPlanFile = reader["TestPlanFile"].ToString(),
                                    SiteNo = reader["SiteNo"].ToString(),
                                    RightStartTime = Convert.ToDateTime(reader["RightStartTime"]),
                                    RightEndTime = Convert.ToDateTime(reader["RightEndTime"]),
                                    PartInformation = JsonConvert.DeserializeObject<cPartInformation>(reader["PartInformation"].ToString()),
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return testDatas;
        }

        public static List<TestDataDto> QueryTestData(string barcode)
        {
            List<TestDataDto> testDatas = new List<TestDataDto>();
            try
            {
                string query = $"SELECT * FROM {tableNameTestData} where Barcoede='{barcode}' and  Operation='PreTest';";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var command = new MySqlCommand(query, conn))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                testDatas.Add(new TestDataDto
                                {
                                    ID = Convert.ToInt64(reader["ID"]),
                                    Operation = reader["Operation"].ToString(),
                                    Barcoede = reader["Barcoede"].ToString(),
                                    SN = reader["SN"].ToString(),
                                    Slot = Convert.ToInt32(reader["Slot"]),
                                    LoadFixtureIndex = Convert.ToInt32(reader["LoadFixtureIndex"]),
                                    LoadFixtureRow = Convert.ToInt32(reader["LoadFixtureRow"]),
                                    LoadFixtureColumn = Convert.ToInt32(reader["LoadFixtureColumn"]),
                                    LoadType = reader["LoadType"].ToString(),
                                    UnloadType = reader["UnloadType"].ToString(),
                                    UnloadFixtureIndex = Convert.ToInt32(reader["UnloadFixtureIndex"]),
                                    UnloadFixtureRow = Convert.ToInt32(reader["UnloadFixtureRow"]),
                                    UnloadFixtureColumn = Convert.ToInt32(reader["UnloadFixtureColumn"]),
                                    StartTime = Convert.ToDateTime(reader["StartTime"]),
                                    EndTime = Convert.ToDateTime(reader["EndTime"]),
                                    StaffID = reader["StaffID"].ToString(),
                                    LotSN = reader["LotSN"].ToString(),
                                    WaferSN = reader["WaferSN"].ToString(),
                                    TypeSN = reader["TypeSN"].ToString(),
                                    EquipmentNo = reader["EquipmentNo"].ToString(),
                                    TestPlanFile = reader["TestPlanFile"].ToString(),
                                    SiteNo = reader["SiteNo"].ToString(),
                                    RightStartTime = Convert.ToDateTime(reader["RightStartTime"]),
                                    RightEndTime = Convert.ToDateTime(reader["RightEndTime"]),
                                    PartInformation = JsonConvert.DeserializeObject<cPartInformation>(reader["PartInformation"].ToString()),
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return testDatas;
        }

        public static bool InsertUnloadFishBoneInfo(List<TestData> dbDatas)
        {
            if (dbDatas?.Count < 1) return false;

            // 插入项名称
            List<string> fields = new List<string>
            {
                "Operation", "StaffID","LotSN", "WaferSN", "TypeSN",  "EquipmentNo", "TestPlanFile", "Barcoede","SN","SiteNo",
                "Slot",  "LoadFixtureIndex", "LoadFixtureRow", "LoadFixtureColumn", "LoadType",  "UnloadType", "UnloadFixtureIndex", "UnloadFixtureRow", "UnloadFixtureColumn", "PartInformation",
                "RightStartTime", "RightEndTime", "StartTime", "EndTime",
            };

            string tmpFields = string.Empty;
            fields.ForEach(x => tmpFields += $"`{x}`,");
            tmpFields = tmpFields.Remove(tmpFields.Length - 1);

            // 插入项数据
            string tmpDatas = string.Empty;
            foreach (var dbData in dbDatas)
            {
                tmpDatas += "(";
                tmpDatas += $"'{dbData.Operation}', '{dbData.StaffID}', '{dbData.LotSN}', '{dbData.WaferSN}', '{dbData.TypeSN}', '{dbData.EquipmentNo}', '{dbData.TestPlanFile}', '{dbData.Barcoede}', '{dbData.SN}','{dbData.SiteNo}', ";
                tmpDatas += $"{dbData.Slot}, {dbData.LoadFixtureIndex}, {dbData.LoadFixtureRow}, {dbData.LoadFixtureColumn}, '{dbData.LoadType}', '{dbData.UnloadType}', {dbData.UnloadFixtureIndex}, {dbData.UnloadFixtureRow}, {dbData.UnloadFixtureColumn}, '{dbData.PartInformation}', "; //
                tmpDatas += $"'{dbData.RightStartTime.ToString("yyyy-MM-dd HH:mm:ss")}', '{dbData.RightEndTime.ToString("yyyy-MM-dd HH:mm:ss")}', '{dbData.StartTime.ToString("yyyy-MM-dd HH:mm:ss")}', '{dbData.EndTime.ToString("yyyy-MM-dd HH:mm:ss")}'"; //
                tmpDatas += "),";
            }

            tmpDatas = tmpDatas.Remove(tmpDatas.Length - 1);

            // 插入数据库的SQL语句
            string query = $"INSERT INTO {tableNameTestData} ({string.Join(",", tmpFields)}) VALUES {tmpDatas};";
            //query = "INSERT INTO `lmt_table` (`SerialNumber`, `TestLevel`, `Elnum`, `TesterID`, `SpecDocNo`, `ProgRev`, `ProgDate`, `OperatorID`, `PartNumber`, `ProductFamily`, `TestRecipeName`, `TestRecipeRev`, `SpecRev`, `AssemblyLot`, `WaferID`, `DiscDate`, `DiscTime`, `Fixt_temp`, `MWRID`, `CHIPID`, `Thrsh_dc`, `Eff_dc`, `Lin_dc`, `Vop1@Iop1`, `Vop2@Iop2`, `Vop_dc`, `V_f_dc`, `Reverse_Voltage`, `Res_dc`, `PCE1@Iop1`, `PCE2@Iop2`, `PCE_dc`, `Iop1_at pdc(1)`, `Iop2_at pdc(2)`, `Iop_dc`, `Idc_int`, `P@fixed`, `P@fixed2`, `P@fixed3`, `P@fixed4`, `MPDI_400MA`, `MPDI_1000MA`, `MPDI_1600MA`, `MPD_RESP_400MA`, `MPD_RESP_1000MA`, `MPD_RESP_1600MA`, `Kinkpwr`, `Kinkcur`, `Purg_pk_p`, `Purg_pk_i`, `PeakWL_at_Iop1`, `PeakWL_at_Iop2`, `PeakWL_at_Iop3`, `PeakWL_at_Iop4`, `SidePeakWL_at_Iop`, `Amp_at_PKWL_Iop1`, `Amp_at_PKWL_Iop2`, `Amp_at_PKWL_Iop3`, `Amp_at_PKWL_Iop4`, `Amp_at_SidePKWL_Iop`, `MeanWL`, `Sigma(Spec_width)`, `SMSR_at_Iop1`, `SMSR_at_Iop2`, `SMSR_at_Iop3`, `SMSR_at_Iop4`, `Power_1(mW)`, `Current_1(mA)`, `SMSR_1(dB)`, `PKWL_1(nm)`, `SidePKWL_1(nm)`, `Amp_at_PKWL_1(dBm)`, `Amp_at_SidePKWL_1(dBm)`, `sigma(Spec_width)_1(nm)`, `WL_Range`, `Par_width_Iop`, `Par_width_Iop1`, `Par_width_Iop2`, `Par_steer`, `Par_cent_Iop`, `Par_cent_Iop1`, `Par_cent_Iop2`, `Perp_width_Iop`, `Perp_cent_Iop`, `Par_rpl_Iop`, `Par_rpl_Iop1`, `Par_rpl_Iop2`, `Perp_rpl_Iop`, `Vector1`, `Vector2`, `Vector3`, `Vector4`, `I_lkg_dc_1`, `I_lkg_dc_2`, `Delta Ith_MA`, `Delta Ith_PCT`, `Delta PWL_NM`, `Delta Iop_PCT`, `Fishbone_Load`, `Fishbone_Unlock`, `CoS_Locate`, `CoS_OCR`, `CoS_Load`, `CoS_Move2Test`, `CoS_Repositioning`, `CoS_ProbeContact`, `CoS_ContactCheck`, `CoS_LIV`, `CoS_TestHeadsSwitch`, `CoS_Spectrum_x.xW`, `CoS_Spectrum_x.xA`, `CoS_FF`, `CoS_Unload`, `Fishbone Lock`, `Fishbone_Unload`, `Fh`, `Fv`, `dFh`, `dFv`, `AR`) VALUES ('a', 'a', '1', 'a', 'a', 'a', '9999-12-31 23:59:59', 'a', 'a', 'a', 'a', 'a', 'a', 'a', 'a', '9999-12-31 23:59:59', '9999-12-31 23:59:59', '1', 'a', 'a', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1');";

            // 创建数据库连接
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                // 创建数据库命令
                MySqlCommand cmd = new MySqlCommand(query, conn);
                //for (int i = 0; i < fields.Count; i++)
                //{
                //    cmd.Parameters.AddWithValue($"@{fields[i]}", datas[i]); // 将用户名参数传入
                //}

                try
                {
                    conn.Open(); // 打开连接
                    cmd.ExecuteNonQuery(); // 执行插入操作
                }
                catch (Exception ex)
                {
                }
            }

            return true;
        }

        public static bool InsertUnloadFishBoneInfo(List<string> fields, List<object> datas)
        {
            if (fields?.Count < 1 || datas?.Count < 1 || datas?.Count != fields?.Count) return false;

            string tmpFields = string.Empty;
            fields.ForEach(x => tmpFields += $"`{x}`,");
            tmpFields = tmpFields.Remove(tmpFields.Length - 1);

            string tmpDatas = string.Empty;
            datas.ForEach(x => tmpDatas += $"{x},");
            tmpDatas = tmpDatas.Remove(tmpDatas.Length - 1);

            // 插入数据库的SQL语句
            string query = $"INSERT INTO {tableNameTestData} ({string.Join(",", tmpFields)}) VALUES ({tmpDatas})";
            //query = "INSERT INTO `lmt_table` (`SerialNumber`, `TestLevel`, `Elnum`, `TesterID`, `SpecDocNo`, `ProgRev`, `ProgDate`, `OperatorID`, `PartNumber`, `ProductFamily`, `TestRecipeName`, `TestRecipeRev`, `SpecRev`, `AssemblyLot`, `WaferID`, `DiscDate`, `DiscTime`, `Fixt_temp`, `MWRID`, `CHIPID`, `Thrsh_dc`, `Eff_dc`, `Lin_dc`, `Vop1@Iop1`, `Vop2@Iop2`, `Vop_dc`, `V_f_dc`, `Reverse_Voltage`, `Res_dc`, `PCE1@Iop1`, `PCE2@Iop2`, `PCE_dc`, `Iop1_at pdc(1)`, `Iop2_at pdc(2)`, `Iop_dc`, `Idc_int`, `P@fixed`, `P@fixed2`, `P@fixed3`, `P@fixed4`, `MPDI_400MA`, `MPDI_1000MA`, `MPDI_1600MA`, `MPD_RESP_400MA`, `MPD_RESP_1000MA`, `MPD_RESP_1600MA`, `Kinkpwr`, `Kinkcur`, `Purg_pk_p`, `Purg_pk_i`, `PeakWL_at_Iop1`, `PeakWL_at_Iop2`, `PeakWL_at_Iop3`, `PeakWL_at_Iop4`, `SidePeakWL_at_Iop`, `Amp_at_PKWL_Iop1`, `Amp_at_PKWL_Iop2`, `Amp_at_PKWL_Iop3`, `Amp_at_PKWL_Iop4`, `Amp_at_SidePKWL_Iop`, `MeanWL`, `Sigma(Spec_width)`, `SMSR_at_Iop1`, `SMSR_at_Iop2`, `SMSR_at_Iop3`, `SMSR_at_Iop4`, `Power_1(mW)`, `Current_1(mA)`, `SMSR_1(dB)`, `PKWL_1(nm)`, `SidePKWL_1(nm)`, `Amp_at_PKWL_1(dBm)`, `Amp_at_SidePKWL_1(dBm)`, `sigma(Spec_width)_1(nm)`, `WL_Range`, `Par_width_Iop`, `Par_width_Iop1`, `Par_width_Iop2`, `Par_steer`, `Par_cent_Iop`, `Par_cent_Iop1`, `Par_cent_Iop2`, `Perp_width_Iop`, `Perp_cent_Iop`, `Par_rpl_Iop`, `Par_rpl_Iop1`, `Par_rpl_Iop2`, `Perp_rpl_Iop`, `Vector1`, `Vector2`, `Vector3`, `Vector4`, `I_lkg_dc_1`, `I_lkg_dc_2`, `Delta Ith_MA`, `Delta Ith_PCT`, `Delta PWL_NM`, `Delta Iop_PCT`, `Fishbone_Load`, `Fishbone_Unlock`, `CoS_Locate`, `CoS_OCR`, `CoS_Load`, `CoS_Move2Test`, `CoS_Repositioning`, `CoS_ProbeContact`, `CoS_ContactCheck`, `CoS_LIV`, `CoS_TestHeadsSwitch`, `CoS_Spectrum_x.xW`, `CoS_Spectrum_x.xA`, `CoS_FF`, `CoS_Unload`, `Fishbone Lock`, `Fishbone_Unload`, `Fh`, `Fv`, `dFh`, `dFv`, `AR`) VALUES ('a', 'a', '1', 'a', 'a', 'a', '9999-12-31 23:59:59', 'a', 'a', 'a', 'a', 'a', 'a', 'a', 'a', '9999-12-31 23:59:59', '9999-12-31 23:59:59', '1', 'a', 'a', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1', '1');";

            // 创建数据库连接
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                // 创建数据库命令
                MySqlCommand cmd = new MySqlCommand(query, conn);
                //for (int i = 0; i < fields.Count; i++)
                //{
                //    cmd.Parameters.AddWithValue($"@{fields[i]}", datas[i]); // 将用户名参数传入
                //}

                try
                {
                    conn.Open(); // 打开连接
                    cmd.ExecuteNonQuery(); // 执行插入操作
                }
                catch (Exception ex)
                {
                }
            }

            return true;
        }

        #endregion
    }
}
