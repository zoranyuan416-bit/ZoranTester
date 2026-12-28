﻿using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using Smart_Die_Test.SubForm;
using STD_IFrameWork;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Smart_Die_Test
{
    public class Root
    {
        public List<WebApiOutputData> OutputList { get; set; }
        public int TotalCount { get; set; }
    }
    public class RootObject
    {

        public List<SingleCOSInfor> OutputList { get; set; }


        public int OutTotalPage { get; set; }


        public string OutMessage { get; set; }
    }

    public class WebApiOutputData
    {
        public string SERIALNUMBER { get; set; }
        public string PARTNUMBER { get; set; }
        public string LOTNUMBER { get; set; }
        public string OPERATIONNAME { get; set; }
        public DateTime STARTTIME { get; set; }
        public string TESTSTATION { get; set; }
        public string UNLOADFIXTURESN { get; set; }
        public string UNLOADSLOT { get; set; }

        public override string ToString()
        {

            return $"LOTNUMBER={LOTNUMBER} OPERATIONNAME={OPERATIONNAME} TESTSTATION={TESTSTATION} UNLOADFIXTURESN={UNLOADFIXTURESN.ToString().Replace("\r", "").Replace("\r\n", "")}" +
                $" UNLOADSLOT={UNLOADSLOT} SERIALNUMBER={SERIALNUMBER}";
        }
    }
    public class SingleCOSInfor
    {
        [JsonProperty("SERIALNUMBER")]
        public string SerialNumber { get; set; }
        [JsonProperty("OPERATIONNAME")]
        public string OperationName { get; set; }
        [JsonProperty("LOTNUMBER")]
        public string AssemblyLot { get; set; }
        [JsonProperty("THRSH_DC")]
        public double ThreshDc { get; set; }
        [JsonProperty("PEAKWL_AT_IOP")]
        public double PeakWlAtIop { get; set; }
        [JsonProperty("MPDI_1600MA")]
        public double Mpdi1600Ma { get; set; }
        [JsonProperty("IOP_DC")]
        public double IopDc { get; set; }
        [JsonProperty("LOADFIXTURESN")]
        public string LOADFIXTURESN { get; set; }
        [JsonProperty("LOADSLOT")]
        public int LOADSLOT { get; set; }
        [JsonProperty("UNLOADFIXTURESN")]
        public string UnloadFixtureSN { get; set; }
        [JsonProperty("UNLOADSLOT")]
        public int UNLOADSLOT { get; set; }
        [JsonProperty("TESTNEST")]
        public string TESTNEST { get; set; }

        public override string ToString()
        {
            return $" SerialNumber={SerialNumber}  LOTNUMBER={AssemblyLot} OPERATIONNAME={OperationName}  UNLOADFIXTURESN={UnloadFixtureSN.ToString().Replace("\r", "").Replace("\r\n", "")}" +
              $" IOP_DC={IopDc} Mpdi1600Ma={Mpdi1600Ma} ThreshDc={ThreshDc} PeakWlAtIop={PeakWlAtIop}";
        }
    }
    public class FailureCodeInfo
    {
        public int FAILURECODEID { get; set; }
        public string PRODUCTFAMILYNAME { get; set; }
        public int VERSION { get; set; }
        public string OPERATIONNAME { get; set; }
        public int OPERATIONID { get; set; }
        public string PARAMETERNAME { get; set; }
        public string FAILURECODE { get; set; }
        public string FAILURECODEDESCRIPTION { get; set; }
        public int PRIORITY { get; set; }
        public int STATUS { get; set; }
        public int VECTOR { get; set; }
        public int BIT { get; set; }
    }

    public class FailureCodeResponse
    {
        public List<FailureCodeInfo> OutputList { get; set; }
        public int OutTotalPage { get; set; }
        public string OutMessage { get; set; }
        public bool GetVectors(ref List<VectorParamneter> vectors)
        {
            vectors = new List<VectorParamneter>();
            if (OutputList == null)
                return false;
            var groupByVector = OutputList.GroupBy(x => x.VECTOR).OrderBy(g => g.Key);
            foreach (var vectorGroup in groupByVector)
            {
                VectorParamneter vp = new VectorParamneter
                {
                    VectorName = "Vector" + vectorGroup.Key.ToString(),
                    BitLinkLst = vectorGroup
                        .OrderBy(x => x.BIT) // 按 bit 排序（可选）
                        .Select(x => new VectorBitLink
                        {
                            BitNo = x.BIT,
                            BitDec = x.PARAMETERNAME,
                            FailureCode = x.FAILURECODE,
                            FailureCodeDescription = x.FAILURECODEDESCRIPTION
                        })
                        .ToList()
                };
                vectors.Add(vp);
            }
            return true;

        }
        public bool IsValid()
        {
            if (OutputList == null)
                return false;

            //1.检查项目“priority”, “vector” 是否都大于0
            foreach (var item in OutputList)
            {
                if (item.PRIORITY <= 0 || item.VECTOR <= 0)
                    return false;
            }
            //2.检查Bit是否重复并且范围是否满足1-16
            foreach (var item in OutputList)
            {
                if (item.BIT <= 0 || item.BIT > 16)
                    return false;
            }
            //3.检查同一个vector下的bit是否重复
            foreach (var item in OutputList)
            {
                var sameVectorItems = OutputList.Where(x => x.VECTOR == item.VECTOR);
                var bitGroups = sameVectorItems.GroupBy(x => x.BIT);
                foreach (var bitGroup in bitGroups)
                {
                    if (bitGroup.Count() > 1)
                        return false; // 存在重复的 bit
                }
            }
            //4.检查“failure description” and “failure code”必须具有有效的字符串值，不允许为空值。
            foreach (var item in OutputList)
            {
                if (string.IsNullOrWhiteSpace(item.FAILURECODE) || string.IsNullOrWhiteSpace(item.FAILURECODEDESCRIPTION))
                    return false;
            }
            return true;
        }
        public bool CalVector(string NgInfo, ref string FAILUREMODE, ref string FailureCode, ref string FailureDesc)
        {
            FAILUREMODE = string.Empty;
            FailureCode = string.Empty;
            FailureDesc = string.Empty;
            if (OutputList == null || OutputList.Count == 0)
                return false;

            if (string.IsNullOrWhiteSpace(NgInfo))
                return true;
            try
            {
                string[] ngArray = NgInfo.Split(';')
                                  .Select(x => x.Trim())
                                  .Where(x => !string.IsNullOrEmpty(x))
                                  .ToArray();

                var matchedItems = OutputList
                    .Where(item => ngArray.Any(
                        ng => item.PARAMETERNAME.Equals(ng, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (matchedItems.Count == 0)
                    return true; // 没找到匹配项

                // 选 PRIORITY 最小的项
                var best = matchedItems.OrderBy(x => x.PRIORITY).First();

                FailureCode = best.FAILURECODE;
                FailureDesc = best.FAILURECODEDESCRIPTION;
                FAILUREMODE = $"{FailureCode} {FailureDesc}";
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
                return false;
            }
            return true;
        }
        public bool CalVector(string NgInfo, ref int vector1, ref int vector2, ref int vector3, ref int vector4)
        {
            vector1 = 1;
            vector2 = 1;
            vector3 = 1;
            vector4 = 1;
            List<FailureCodeInfo> lst_Vector1 = new List<FailureCodeInfo>();
            List<FailureCodeInfo> lst_Vector2 = new List<FailureCodeInfo>();
            List<FailureCodeInfo> lst_Vector3 = new List<FailureCodeInfo>();
            List<FailureCodeInfo> lst_Vector4 = new List<FailureCodeInfo>();


            if (OutputList == null || OutputList.Count == 0)
                return true;
            if (string.IsNullOrWhiteSpace(NgInfo))
                return true;

            string[] ngArray = NgInfo.Split(';')
                                     .Select(x => x.Trim())
                                     .Where(x => !string.IsNullOrEmpty(x))
                                     .ToArray();

            foreach (var item in OutputList)
            {
                if (ngArray.Any(
                    ng => item.PARAMETERNAME.Equals(ng, StringComparison.OrdinalIgnoreCase)))
                {
                    switch (item.VECTOR)
                    {
                        case 1:
                            lst_Vector1.Add(item);
                            break;
                        case 2:
                            lst_Vector2.Add(item);
                            break;
                        case 3:
                            lst_Vector3.Add(item);
                            break;
                        case 4:
                            lst_Vector4.Add(item);
                            break;
                        default:
                            break;
                    }
                }
            }
            vector1 = CalValue(lst_Vector1);
            vector2 = CalValue(lst_Vector2);
            vector3 = CalValue(lst_Vector3);
            vector4 = CalValue(lst_Vector4);

            //返回测试结果
            if (vector1 == 1 && vector2 == 1 && vector3 == 1 && vector4 == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private int CalValue(List<FailureCodeInfo> lstVectors)
        {
            if (lstVectors.Count < 1)
            {
                return 1;
            }
            int[] bits = new int[16];
            bits[0] = 1;
            foreach (var item in lstVectors)
            {
                if (item == null) continue;
                int bit = item.BIT;
                if (bit >= 1 && bit <= 16)
                {
                    bits[bit] = 1;
                }
            }
            var newbit = bits.Reverse();
            int Vector = Convert.ToInt32(string.Join("", newbit.ToArray()), 2);

            return Vector;

        }
        public string GetFailureTableVersion()
        {
            if (OutputList == null || OutputList.Count == 0)
                return string.Empty;
            var version = OutputList[0].VERSION;
            return version.ToString();
        }

    }

    public class FailureCodeParamter
    {
        public string ApiConnName { get; set; } = "KaizenTDS";
        public string ProductFamilyName { get; set; } = "1310";
        public string OperationName { get; set; } = "ALL";
        public string[] ParameterNames { get; set; } = new string[] { "string" };
        public string Format { get; set; } = "string";
    }
    public class LotResponse
    {
        public LotResponse()
        {
            Status = string.Empty;
            Data = new LotData();
        }
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("data")]
        public LotData Data { get; set; }
    }

    public class LotData
    {
        public LotData()
        {
            LotId = string.Empty;
            WaferId = string.Empty;
            Product = string.Empty;
            Operation = string.Empty;
            Recipe = new Recipe();
            Message = string.Empty;
        }
        [JsonProperty("lotId")]
        public string LotId { get; set; }
        [JsonProperty("waferId")]
        public string WaferId { get; set; }

        [JsonProperty("product")]
        public string Product { get; set; }

        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("recipe")]
        public Recipe Recipe { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class Recipe
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }
    public static class cLMTWebApi
    {

        public static List<WebApiOutputData> PreTestPartCOSSNInfors = new List<WebApiOutputData>();
        public static List<SingleCOSInfor> PreTestPartCOSDataInfors = new List<SingleCOSInfor>();
        //static string Token = "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJVc2VyTmFtZSI6IkhSU0NPQzAxIiwiR1VJRCI6ImMwMTdmOWM1LTk2N2UtNDcwZC04MzY5LTdjNWQyOTFiN2MxMSJ9.v-vA_IZWHMpIxyl7D-py6_jOi_2sabgNmwAqt4Mnkj4hR4VwROkjG8RjfwACJeehsVVKkPiWQUqcAM_zPCE2bQ";

        public static void GetPreTestPartInforsByFixtureIDAndLotNo(string FixtureID, string LotNo)
        {
            try
            {
                HttpClient client = new HttpClient();
                List<string> SNs = new List<string>();
                GlobalTool.LogView.LogInfor($"Start FixtureID={FixtureID} LotNo={LotNo} Get Pre TestData", $"Start FixtureID={FixtureID} LotNo={LotNo} Get Pre TestData", System.Drawing.Color.Black);
                string TestName = GlobalTool.CurrentTestPlanParameter.QueryOperation;
                string url = $"{GlobalTool.EquipSetting.Api_TDS}GetCOCTestDataByFixtureSNAsync?Unloadfixturesn={FixtureID}&Assemblylot={LotNo}&OperationName={TestName}";
                GlobalTool.LogView.LogInfor(url, url, System.Drawing.Color.Black);
                //string Token = "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJVc2VyTmFtZSI6IkhSU0NPQzAxIiwiR1VJRCI6ImMwMTdmOWM1LTk2N2UtNDcwZC04MzY5LTdjNWQyOTFiN2MxMSJ9.v-vA_IZWHMpIxyl7D-py6_jOi_2sabgNmwAqt4Mnkj4hR4VwROkjG8RjfwACJeehsVVKkPiWQUqcAM_zPCE2bQ";
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GlobalTool.EquipSetting.Token_TDS);
                string response1 = client.GetStringAsync(url).GetAwaiter().GetResult();
                Root root = JsonConvert.DeserializeObject<Root>(response1);
                GlobalTool.LogView.LogInfor($"GetPreTestPartInforsByFixtureIDAndLotNoAsync Count:{root.TotalCount}", $"GetPreTestPartInforsByFixtureIDAndLotNoAsync Count:{root.TotalCount}", System.Drawing.Color.Black);
                var Tmp = root.OutputList
                .OrderBy(x => int.Parse(x.UNLOADSLOT)) // 升序排序
                .ToList();
                for (int i = 0; i < Tmp.Count; i++)
                {
                    GlobalTool.LogView.LogInfor(Tmp[i].ToString(), Tmp[i].ToString(), System.Drawing.Color.Black);
                    PreTestPartCOSSNInfors.Add(Tmp[i]);
                    SNs.Add($"{Tmp[i].SERIALNUMBER}");
                }
                string SnsString = string.Join(",", SNs.ToArray());
                GlobalTool.LogView.LogInfor($"SnsString={SnsString}", $"SnsString={SnsString}", System.Drawing.Color.Black);
                if (GlobalTool.CurrentTestPlanParameter.EnableQueryEachCOCData == false)
                    return;
                //New Ap1
                string operations = $"{GlobalTool.CurrentTestPlanParameter.QueryEachCOCDataOperation}";//                { GlobalTool.CurrentTestPlanParameter.QueryOperation},
                url = $"{GlobalTool.EquipSetting.Api_TDS}GetMultipleCOCTestDataAsync";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                GlobalTool.LogView.LogInfor($"url={url}", $"url={url}", System.Drawing.Color.Black);


                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Headers.Add("Authorization", $"Bearer {GlobalTool.EquipSetting.Token_TDS}");
                GlobalTool.LogView.LogInfor($"Token={GlobalTool.EquipSetting.Token_TDS}", $"Token={GlobalTool.EquipSetting.Token_TDS}", System.Drawing.Color.Black);

                string json = $"{{\"SerialNumber\":\"{SnsString}\",\"OperationName\":\"{operations}\"}}";
                GlobalTool.LogView.LogInfor($"json={json}", $"json={json}", System.Drawing.Color.Black);

                byte[] byteData = Encoding.UTF8.GetBytes(json);
                request.ContentLength = byteData.Length;
                using (Stream requestBody = request.GetRequestStream())
                {
                    requestBody.Write(byteData, 0, byteData.Length);
                }
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        using (StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8))
                        {
                            string responseData = streamReader.ReadToEnd();
                            RootObject _rootObject = JsonConvert.DeserializeObject<RootObject>(responseData);
                            GlobalTool.LogView.LogInfor($"responseData={responseData}", $"responseData={responseData}", System.Drawing.Color.Black);
                            GlobalTool.LogView.LogInfor($"GetPreTestPartInforsByFixtureIDAndLotNoAsync2 Count:{root.TotalCount}", $"GetPreTestPartInforsByFixtureIDAndLotNoAsync2 Count:{root.TotalCount}", System.Drawing.Color.Black);
                            var Tmp1 = _rootObject.OutputList;
                            for (int i = 0; i < Tmp1.Count; i++)
                            {
                                GlobalTool.LogView.LogInfor(Tmp1[i].ToString(), Tmp1[i].ToString(), System.Drawing.Color.Black);
                                PreTestPartCOSDataInfors.Add(Tmp1[i]);

                            }
                        }
                    }
                }
            }
            catch (Exception exp)
            { GlobalTool.LogView.LogInfor("GetPreTestPartInforsByFixtureIDAndLotNo " + exp.ToString(), "GetPreTestPartInforsByFixtureIDAndLotNo " + exp.ToString(), System.Drawing.Color.Black); }

        }

        public static void GetTargetValue(string serial, string operation, string targetField, ref string OutData)
        {
            try
            {
                HttpClient client = new HttpClient();
                //New Api
                string url = $"{GlobalTool.EquipSetting.Api_TDS}GetSingleCOCTestDataAsync?SerialNumber={serial}&OperationName={operation}";
                //string Token = "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJVc2VyTmFtZSI6IkhSU0NPQzAxIiwiR1VJRCI6ImMwMTdmOWM1LTk2N2UtNDcwZC04MzY5LTdjNWQyOTFiN2MxMSJ9.v-vA_IZWHMpIxyl7D-py6_jOi_2sabgNmwAqt4Mnkj4hR4VwROkjG8RjfwACJeehsVVKkPiWQUqcAM_zPCE2bQ";
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GlobalTool.EquipSetting.Token_TDS);
                GlobalTool.LogView.LogInfor(url, url, System.Drawing.Color.Black);
                string response = client.GetStringAsync(url).GetAwaiter().GetResult();
                JObject rootAll = JObject.Parse(response);
                JToken firstItem = rootAll["OutputList"][0];
                // 动态提取值（支持字段名变化）
                string value = string.Empty;
                if (firstItem[targetField] != null)
                {
                    value = firstItem[targetField].ToString();
                }
                // 输出结果
                GlobalTool.LogView.LogInfor($"{targetField}: {value}", $"{targetField}: {value}", Color.Black);
                OutData = value;
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor($"{targetField} GetTargetValue {exp}", $"{targetField} GetTargetValue {exp}", Color.Red);
                //Brain 20250408 明天不更新
                string Eng = $"The {targetField} obtained from the database is incorrect. Please check the network cable or contact the IT department! ";
                WorkFlow.ActionTriggerPause(Eng, Eng);
                OutData = "9999";

            }
            // 输出结果

        }

        public static bool GetFailureCodeInfos(string ProductFamilyName, string OperationName, ref FailureCodeResponse FailureCode)
        {
            try
            {
                HttpClient client = new HttpClient();
                FailureCode = null;

                FailureCodeParamter _FailureCodeParamter = new FailureCodeParamter()
                {
                    ApiConnName = "KaizenTDS",
                    ProductFamilyName = ProductFamilyName,
                    OperationName = OperationName,
                    ParameterNames = new string[] { "string" },
                    Format = "string",
                };

                string json = JsonConvert.SerializeObject(_FailureCodeParamter);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                string debugJson = content.ReadAsStringAsync().Result;

                GlobalTool.LogView.LogInfor($"GetFailureCodeInfos json={debugJson}", $"GetFailureCodeInfos json={debugJson}", System.Drawing.Color.Black);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GlobalTool.EquipSetting.Token_FailureCode);

                var response = client.PostAsync(GlobalTool.EquipSetting.Api_FailureCode, content).GetAwaiter().GetResult();
                // 确保成功，否则抛异常
                response.EnsureSuccessStatusCode();

                // 获取返回字符串（同步）
                string result = response.Content.ReadAsStringAsync().Result;
                GlobalTool.LogView.LogInfor($"GetFailureCodeInfos result={result}", $"GetFailureCodeInfos result={result}", System.Drawing.Color.Black);
                FailureCode = JsonConvert.DeserializeObject<FailureCodeResponse>(result);
                return true;
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor("GetFailureCodeInfos " + exp.ToString(), "GetFailureCodeInfos " + exp.ToString(), System.Drawing.Color.Black);
                return false;
            }
        }

        public static LotResponse GetLotInfo(string lotSn)
        {
            try
            {
                HttpClient client = new HttpClient();
                //string url = $"http://patqddev1:1310/api/lot?lotId={lotSn}";
                string url = $"{GlobalTool.EquipSetting.Api_Lot}lot?lotId={lotSn}";

                //string Token = "KvFBprCqq0cuLzipm44SB3pJjPRymmICjviZqAmLV7Y";
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GlobalTool.EquipSetting.Token_Lot);
                string response = client.GetStringAsync(url).GetAwaiter().GetResult();
                var result = JsonConvert.DeserializeObject<LotResponse>(response);
                return result;
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor("GetLotInfo " + exp.ToString(), "GetLotInfo " + exp.ToString(), System.Drawing.Color.Black);

                return new LotResponse();
            }
        }

        static List<string> GetSerialNumbers(string json, string operationName)
        {
            List<string> result = new List<string>();

            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                JsonElement outputList;

                if (!doc.RootElement.TryGetProperty("OutputList", out outputList))
                {
                    return result;
                }

                if (outputList.ValueKind != JsonValueKind.Array)
                {
                    return result;
                }

                foreach (JsonElement item in outputList.EnumerateArray())
                {
                    JsonElement op;
                    if (!item.TryGetProperty("OPERATIONNAME", out op))
                    {
                        continue;
                    }

                    if (op.ValueKind != JsonValueKind.String ||
                        op.GetString() != operationName)
                    {
                        continue;
                    }

                    JsonElement sn;
                    if (!item.TryGetProperty("SERIALNUMBER", out sn))
                    {
                        continue;
                    }

                    if (sn.ValueKind != JsonValueKind.String)
                    {
                        continue;
                    }

                    string serialNumber = sn.GetString();

                    if (!string.IsNullOrWhiteSpace(serialNumber))
                    {
                        result.Add(serialNumber);
                    }
                }
            }
            return result;
        }
        public static List<string> GetSNList_New(string SubLotNumber, string operation)
        {
            List<string> snList = new List<string>();
            string testStation = string.Empty;
            string url = GlobalTool.EquipSetting.Api_SnList;
            string token = GlobalTool.EquipSetting.Token_SnList;

            GlobalTool.LogView.LogInfor(
                $"GetSNList_New url={url} Token={token} lotSn={SubLotNumber} operation={operation}",
                $"GetSNList_New url={url} Token={token} lotSn={SubLotNumber} operation={operation}",
                Color.Black);

            try
            {
                try
                {
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

                    request.Timeout = 5000;
                    request.ReadWriteTimeout = 5000;

                    request.Method = "POST";
                    request.ContentType = "application/json";
                    request.Accept = "application/json";
                    request.Headers["Authorization"] = $"Bearer {token}";

                    string MainLot = SubLotNumber;

                    if (SubLotNumber.Contains("-"))
                    {
                        MainLot = SubLotNumber.Split('-')[0];
                    }
                    if (operation == "DieAttached")
                    {
                        SubLotNumber = "";
                    }
                    var obj = new
                    {
                        TESTHEADERID = 0,
                        SERIALNUMBER = "",
                        OPERATIONNAME = operation,
                        PRODUCTFAMILYNAME = "string",
                        PARTNUMBER = "string",
                        WAFERID = "string",
                        LOTNUMBER = MainLot,
                        BATCHNUMBER = "string",
                        UNLOADFIXTURESN = "string",
                        UNLOADSLOT = "string",
                        TESTSTATION = "string",
                        STARTTIME = "string",
                        ENDTIME = "string",
                        RESULT = "string",
                        FORMAT = "string"
                    };

                    string json = System.Text.Json.JsonSerializer.Serialize(obj);

                    byte[] byteData = Encoding.UTF8.GetBytes(json);

                    request.ContentLength = byteData.Length;

                    using (Stream requestBody = request.GetRequestStream())
                    {
                        requestBody.Write(byteData, 0, byteData.Length);
                    }

                    using (WebResponse response = request.GetResponse())
                    using (Stream responseStream = response.GetResponseStream())
                    using (StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8))
                    {
                        string responseData = streamReader.ReadToEnd();

                        if (string.IsNullOrWhiteSpace(responseData))
                        {
                            GlobalTool.LogView.LogInfor(
                                $"GetSNList_New Retry={1} Response Empty",
                                $"GetSNList_New Retry={1} Response Empty",
                                Color.Red);

                            Thread.Sleep(200);
                        }

                        GlobalTool.LogView.LogInfor(
                            $"GetSNList_New responseData={responseData}",
                            $"GetSNList_New responseData={responseData}",
                            Color.Black);

                        snList = GetSerialNumbers(responseData, operation);

                        if (snList == null || snList.Count == 0)
                        {
                            GlobalTool.LogView.LogInfor(
                                $"GetSNList_New Retry={1} Parse Failed Or Empty",
                                $"GetSNList_New Retry={1} Parse Failed Or Empty",
                                Color.Red);

                            Thread.Sleep(200);
                        }

                        return snList;
                    }
                }
                catch (WebException ex)
                {
                    GlobalTool.LogView.LogInfor(
                        $"GetSNList_New WebException Retry={1} {ex}",
                        $"GetSNList_New WebException Retry={1} {ex}",
                        Color.Red);
                }
                catch (Exception ex)
                {
                    GlobalTool.LogView.LogInfor(
                        $"GetSNList_New Exception Retry={1} {ex}",
                        $"GetSNList_New Exception Retry={1} {ex}",
                        Color.Red);
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(
                    $"GetSNList_New Exception {ex}",
                    $"GetSNList_New Exception {ex}",
                    Color.Red);
            }
            return snList;
        }


    }
}
