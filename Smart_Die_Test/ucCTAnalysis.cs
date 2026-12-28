using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Smart_Die_Test
{
    public enum CTAnalysisStep
    {
        //LoadStage
        LoadStageMoveToScrewPos1,//OK
        LoadStageMoveToScrewPos2,//OK
        LoadStageMoveToScrewPos3,//OK
        LoadStageMoveToScrewPos4,//OK

        LoadStageScrewLoss1,//OK
        LoadStageScrewLoss2,//OK
        LoadStageScrewLoss3,//OK
        LoadStageScrewLoss4,//OK

        LoadStageScrewTight1,//OK
        LoadStageScrewTight2,//OK
        LoadStageScrewTight3,//OK
        LoadStageScrewTight4,//OK

        LoadStageMoveToScaneBarcodePos1,//OK
        LoadStageMoveToScaneBarcodePos2,//OK
        LoadStageMoveToScaneBarcodePos3,//OK
        LoadStageMoveToScaneBarcodePos4,//OK

        LoadStageScaneBarcode1,//OK
        LoadStageScaneBarcode2,//OK
        LoadStageScaneBarcode3,//OK
        LoadStageScaneBarcode4,//OK

        LoadStageMoveToTestHeight1,//OK
        LoadStageMoveToTestHeight2,//OK
        LoadStageMoveToTestHeight3,//OK
        LoadStageMoveToTestHeight4,//OK

        LoadStageMoveToSnapPos,//OK
        LoadCameraInspection,//OK
        //LoadGantry
        LoadGantryToPickPos,//OK
        LoadGantryDownToPickHeight,//OK
        LoadGantryPickPart,//OK
        LoadGantryGoToSafeHeightInPick,//OK
        LoadGantryMoveToPutPos,//OK
        LoadGantryDownToPutHeight,//OK
        LoadGantryPutPart,//OK
        LoadGantryGoToSafeHeightInPut,//OK
        //RightStage
        RightStationGoToCapturePos,//OK
        RightStationInspection,//OK
        RightStationPinGoToWorkPos,//OK
        RightStationPinGoToSafePos,//OK
        RightStationTestReverseVoltTime,//OK
        RightStationTestConnectivityTime,//OK
        RightStationTestLIVSetParameterTime,//OK
        RightStationTestLIVReadBackDataTime,//OK
        RightStationTestLIVCalItemTime,//OK
        RightStationTestLIVTime,//OK

        RightStationTestOSATime,//OK

        RightStationTestOSASetParameterTime1,//OK
        RightStationTestOSAReadBackTime1,//OK
        RightStationTestOSASweepTime1,//OK

        RightStationTestOSASetParameterTime2,//OK
        RightStationTestOSAReadBackTime2,//OK
        RightStationTestOSASweepTime2,//OK

        RightStationTestOSASetParameterTime3,//OK
        RightStationTestOSAReadBackTime3,//OK
        RightStationTestOSASweepTime3,//OK

        RightStationTestOSASetParameterTime4,//OK
        RightStationTestOSAReadBackTime4,//OK
        RightStationTestOSASweepTime4,//OK


        RightStationTestOSASetParameterTime5,//OK
        RightStationTestOSAReadBackTime5,//OK
        RightStationTestOSASweepTime5,//OK


        RightStationTestFFVSetParameterTime,//OK
        RightStationTestFFVReadBackTime,
        RightStationTestFFVTime,//OK
        RightStationTestFFHSetParameterTime,//OK
        RightStationTestFFHTime,//OK
        RightStationTestFFHReadBackTime,
        RightStationMoveToOSAPosTime,
        RightStationMoveToSafePosTime,
        RightStationGoToUnLoadPos,
        //MidGantry
        MidGantryToPickPos,
        MidGantryToPickHeight,
        MidGantryToPickPart,
        MidGantryToSafeHeightInPick,
        MidGantryToPutPos,
        MidGantryToPutHeight,
        MidGantryToPutPart,
        MidGantryToSafeHeightInPut,

        //LeftStage
        LeftStationGoToLoadPos,
        LeftStationGoToCapturePos,
        LeftStationInspection,
        LeftStationPinGoToWorkPos,
        LeftStationPinGoToSafePos,
        LeftStationPinIdleTime,
        LeftStationTestReverseVoltTime,
        LeftStationTestConnectivityTime,
        LeftStationTestLIVSetParameterTime,//OK
        LeftStationTestLIVReadBackDataTime,//OK
        LeftStationTestLIVTime,//OK
        LeftStationTestLIVCalItemTime,//OK

        LeftStationTestOSATime,//OK
        LeftStationTestOSASetParameterTime1,//OK
        LeftStationTestOSAReadBackTime1,//OK
        LeftStationTestOSASweepTime1,//OK
      

        LeftStationTestOSASetParameterTime2,//OK
        LeftStationTestOSAReadBackTime2,//OK
        LeftStationTestOSASweepTime2,//OK

        LeftStationTestOSASetParameterTime3,//OK
        LeftStationTestOSAReadBackTime3,//OK
        LeftStationTestOSASweepTime3,//OK

        LeftStationTestOSASetParameterTime4,//OK
        LeftStationTestOSAReadBackTime4,//OK
        LeftStationTestOSASweepTime4,//OK


        LeftStationTestOSASetParameterTime5,//OK
        LeftStationTestOSAReadBackTime5,//OK
        LeftStationTestOSASweepTime5,//OK

        LeftStationTestFFVSetParameterTime,//OK
        LeftStationTestFFVReadBackTime,
        LeftStationTestFFVTime,//OK
        LeftStationTestFFHSetParameterTime,//OK
        LeftStationTestFFHTime,//OK
        LeftStationTestFFHReadBackTime,
        LeftStationMoveToOSAPosTime,//OK
        LeftStationMoveToSafePosTime,//OK
        LeftStationGoToUnLoadPos,//OK
        //Left Gantry
        LeftGantryToPickPos,//OK
        LeftGantryToPickHeight,//OK
        LeftGantryToPickPart,//OK
        LeftGantryToSafeHeightInPick,//OK
        LeftGantryToDownCameraSnapPos,
        LeftGantryToDownCameraInspection,
        LeftGantryToPutPart,//OK
        //LoadStage
        UnLoadStageMoveToScrewPos1,//OK
        UnLoadStageMoveToScrewPos2,//OK
        UnLoadStageMoveToScrewPos3,//OK
        UnLoadStageMoveToScrewPos4,//OK

        UnLoadStageScrewLoss1,//OK
        UnLoadStageScrewLoss2,//OK
        UnLoadStageScrewLoss3,//OK
        UnLoadStageScrewLoss4,//OK

        UnLoadStageScrewTight1,//OK
        UnLoadStageScrewTight2,//OK
        UnLoadStageScrewTight3,//OK
        UnLoadStageScrewTight4,//OK


        UnLoadStageScaneBarcodePos1,//OK
        UnLoadStageScaneBarcodePos2,//OK
        UnLoadStageScaneBarcodePos3,//OK
        UnLoadStageScaneBarcodePos4,//OK

        UnLoadStageMoveToScaneBarcode1,//OK
        UnLoadStageMoveToScaneBarcode2,//OK
        UnLoadStageMoveToScaneBarcode3,//OK
        UnLoadStageMoveToScaneBarcode4,//OK

        UnLoadStageMoveToTestHeight1,//OK
        UnLoadStageMoveToTestHeight2,//OK
        UnLoadStageMoveToTestHeight3,//OK
        UnLoadStageMoveToTestHeight4,//OK
        UnLoadStageMoveToSnapPos,
        UnLoadCameraInspection,
    }
  
    public partial class ucCTAnalysis : UserControl
    {
        [DllImport("winmm")]
        static extern uint timeGetTime(); // 单位：ms
        public Dictionary<string, List<CTCTAnalysis>> DicCTAnalysis = new Dictionary<string, List<CTCTAnalysis>>();
        public ucCTAnalysis()
        {
            InitializeComponent();
            InitialDgv();
        }
        public void InitialDgv()
        {
            for (int i = 0; i < Enum.GetNames(typeof(CTAnalysisStep)).Length; i++)
            {
                string ColName = Enum.GetNames(typeof(CTAnalysisStep))[i];
                DicCTAnalysis.Add(ColName, new List<CTCTAnalysis>());
            }
            for (int i=0;i<Enum.GetNames(typeof(CTAnalysisStep)).Length;i++)
            {
                string ColName = Enum.GetNames(typeof(CTAnalysisStep))[i];
                DataGridViewTextBoxColumn column1 = new DataGridViewTextBoxColumn();
                column1.Name = "ColName";
                column1.HeaderText = "ColName";
                dataGridView1.Columns.Add(column1);
            }
            for (int i = 0; i < 20; i++)
            {
                dataGridView1.Rows.Add();
            }
        }
        public void UpdateWorkTime(CTAnalysisStep cTAnalysisStep,string StartTime,string EndTime)
        {
            try
            {
                if (DicCTAnalysis[cTAnalysisStep.ToString()].Count > 20)
                    DicCTAnalysis[cTAnalysisStep.ToString()].RemoveAt(0);
                DicCTAnalysis[cTAnalysisStep.ToString()].Add(new CTCTAnalysis()
                {
                    InsertTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    LoTName = GlobalTool.LotNo,
                    WaferID = GlobalTool.Wafer,
                    PN = GlobalTool.Pn,
                    WO = GlobalTool.TypeString,
                    Name = cTAnalysisStep.ToString(),
                    StartTime = StartTime,
                    EndTime = EndTime,
                    EscapTime = (Convert.ToInt64(EndTime) - Convert.ToInt64(StartTime)).ToString()
                });
                new Task(new Action(() =>
                {
                    try
                    {
                        string filepath = $"{GlobalTool. SemightTestDir}\\cTAnalysis\\{DateTime.Now.ToString("yyyy-MM-dd")}\\";
                        System.IO.Directory.CreateDirectory(filepath);
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter($"{filepath}cTAnalysis.log", true))
                        {
                            sw.WriteLine(DicCTAnalysis[cTAnalysisStep.ToString()][DicCTAnalysis[cTAnalysisStep.ToString()].Count - 1].ToString());
                        }
                    }
                    catch
                    { }
                })).Start();
            }
            catch
            { }
           
        }
    }
    public class CTCTAnalysis
    {
        public string InsertTime { set; get; }
        public string LoTName { set; get; }
        public string WaferID { set; get; }
        public string PN { set; get; }
        public string WO { set; get; }
        public string Name { set; get; }
        public string StartTime { set; get; }
        public string EndTime { set; get; }
        public string EscapTime { set; get; }
        public override string ToString()
        {
            return $"{InsertTime},{LoTName},{PN},{WO},{Name},{StartTime},{EndTime},{EscapTime}";
        }
    }
}
