// ManualGuards.py adds the production members to these partial classes in a temporary build.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Smart_Die_Test.Hardware.Composition;

namespace Smart_Die_Test
{
    enum eFishBoneFunType { Load, UnLoad }
    enum TransportStationStatus { 手动去放料 }
    enum DATAStation { LeftStage }
    enum MachineRunStatu { Stop, Running, EStop }
    enum SheetName { GLPAK }
    enum RankName { NoUsed }
    enum UnLoadLoactionType { Waffle_Pack, Fishbone }
    enum AxisNameType { UnLoad_X, UnLoad_Y, UnLoad_θ, UnLoad_Z, Carry_X3, Tool_C_Z, Load_X, Load_Y, Material_Z, BlueTape_θ, Tool_C_θ, Carry_X1, Tool_A_Z }
    enum LightControllerName { 上料相机点光源 = 1, 蓝魔条形光源, 下料相机点光源, 收纳光源 }
    enum OutPutNameType { 右平台除尘电磁阀, 左平台除尘电磁阀, Tool_A_Vaccuum, Tool_B_Vaccuum, Materiel_A_Vaccuum_1 }
    enum InPutNameType
    {
        上料锁螺丝右电机1BUSY, 上料锁螺丝左电机2BUSY, 下料锁螺丝右电机3BUSY, 下料锁螺丝左电机4BUSY,
        上料锁螺丝右电机1OK, 上料锁螺丝左电机2OK, 下料锁螺丝右电机3OK, 下料锁螺丝左电机4OK,
        Tool_C_Sensor, 下料锁螺丝气缸上位, 下料锁螺丝气缸下位, Tool_A_Sensor, Tool_B_Sensor, 右平台载台流量表
    }
    enum CTAnalysisStep
    {
        LoadStageMoveToScaneBarcodePos1, LoadStageMoveToScaneBarcodePos2, LoadStageMoveToScaneBarcodePos3, LoadStageMoveToScaneBarcodePos4,
        UnLoadStageMoveToScaneBarcode1, UnLoadStageMoveToScaneBarcode2, UnLoadStageMoveToScaneBarcode3, UnLoadStageMoveToScaneBarcode4,
        LoadStageScrewTight1, LoadStageScrewTight2, LoadStageScrewTight3, LoadStageScrewTight4,
        UnLoadStageScrewTight1, UnLoadStageScrewTight2, UnLoadStageScrewTight3, UnLoadStageScrewTight4,
        LoadStageMoveToScrewPos1, LoadStageMoveToScrewPos2, LoadStageMoveToScrewPos3, LoadStageMoveToScrewPos4,
        UnLoadStageMoveToScrewPos1, UnLoadStageMoveToScrewPos2, UnLoadStageMoveToScrewPos3, UnLoadStageMoveToScrewPos4,
        LoadStageMoveToTestHeight1, LoadStageMoveToTestHeight2, LoadStageMoveToTestHeight3, LoadStageMoveToTestHeight4,
        UnLoadStageMoveToTestHeight1, UnLoadStageMoveToTestHeight2, UnLoadStageMoveToTestHeight3, UnLoadStageMoveToTestHeight4
    }
    enum DialogResult { Yes, No }
    enum MessageBoxButtons { YesNo }
    class Control
    {
        private object selectedItem;
        public event EventHandler SelectedIndexChanged;
        public object SelectedItem
        {
            get { return selectedItem; }
            set
            {
                if (Equals(value, selectedItem)) return;
                selectedItem = value;
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        int value = 1;
        public event EventHandler ValueChanged;
        public int Value { get { return value; } set { if (this.value != value) { this.value = value; ValueChanged?.Invoke(this, EventArgs.Empty); } } }
        public bool Checked, Enabled = true;
        public string Text = "previous";
        public Color ForeColor;
        public void Clear() { Text = ""; }
    }
    static class MyMessageBox
    {
        public static int RejectAt, Prompts;
        public static Action AfterPrompt;
        public static string LastMessage;
        public static DialogResult Show(string message, string title = "", MessageBoxButtons buttons = MessageBoxButtons.YesNo)
        { LastMessage = message; AfterPrompt?.Invoke(); return ++Prompts == RejectAt ? DialogResult.No : DialogResult.Yes; }
    }
    static class Application { public static void DoEvents() { } }
    class Stopwatch
    {
        public static Stopwatch StartNew() { return new Stopwatch(); }
        long elapsed;
        public long ElapsedMilliseconds { get { return elapsed += 1000; } }
    }
    static class Thread
    {
        public static void Sleep(int ms) { if (ms == 1000) Rig.Calls.Add("delay"); }
    }
    sealed class CancellationTokenSource : IDisposable
    {
        readonly System.Threading.CancellationTokenSource source = new System.Threading.CancellationTokenSource();
        public CancellationToken Token { get { return source.Token; } }
        public bool IsCancellationRequested { get { return source.IsCancellationRequested; } }
        public void Cancel() { source.Cancel(); }
        public void CancelAfter(TimeSpan duration)
        {
            if (duration != TimeSpan.FromSeconds(60)) throw new InvalidOperationException("Unexpected clear timeout");
            if (Rig.Fail == "timeout-still-running") source.CancelAfter(30);
        }
        public void Dispose() { source.Dispose(); }
    }
    sealed class cPartInformation
    {
        public string SN = "part-SN";
        public int Index = 12, SlotNo = 5;
    }
    sealed class Station { public bool IsInCurrentStation = true; }
    class FixtureDieInfor
    {
        public string HightMeasure1, HightMeasure2;
        public int RowIndex = 0, ColIndex = 0;
        public int SlotNum = 1;
        public bool NeedTest = true;
        public double DiePosX = 1, DiePosY = 2, DiePosθ = 3, HieghtZ = 40;
    }
    class Pack
    {
        public bool FixtureEnableUse = true;
        public readonly List<FixtureDieInfor> fixtureDieInfors;
        public Pack(int height) { fixtureDieInfors = new List<FixtureDieInfor> { new FixtureDieInfor { HieghtZ = height } }; }
    }
    partial class UcFinshBone
    {
        static int timeGetTime() { return 0; }
        public int FishBoneIndex = 0;
        public eFishBoneFunType FishBoneFunType;
        public Pack FishBoneInfor = new Pack(40);
        public eScrewType ScrewType;
        public string FishBoneBarcode = "fixture";
        public double FishBoneHeight_L = 0, FishBoneHeight_R = 0;
        readonly Control groupBox1 = new Control();
        void Refresh() { }
    }
    class FrmFixtureInfo
    {
        public static FrmFixtureInfo Instance;
        public List<UcFinshBone> LoadFishBoneInfor = new List<UcFinshBone> { new UcFinshBone() };
        public List<UcFinshBone> UnLoadFishBoneInfor = new List<UcFinshBone> { new UcFinshBone { FishBoneFunType = eFishBoneFunType.UnLoad } };
        public List<Pack> UnLoadWafflePackInfor = new List<Pack> { new Pack(50) }, UnLoadWafflePack_NG = new List<Pack> { new Pack(60) };
    }
    class Honywell
    {
        public string StartRead(string command)
        {
            Rig.Calls.Add(command);
            switch (Rig.Fail)
            {
                case "start": throw new Exception();
                case "null": return null;
                case "empty": return "\r\n";
                case "noRead": return "NoRead\r\n";
                default: return "123456";
            }
        }
        public void StopRead() { Rig.Calls.Add("stop"); if (Rig.Fail == "stop") throw new Exception(); }
    }
    class ScrewDriver_CH100
    {
        readonly int number;
        public ScrewDriver_CH100(int number) { this.number = number; }
        public bool SwitchTask(int task) { Rig.Calls.Add("switch" + number); return Rig.Fail != "switch" + number; }
        public bool Tighten() { Rig.Calls.Add("tighten" + number); return Rig.Fail != "tighten" + number; }
    }
    class HLG2
    {
        public bool Enable = true, PreUnscrewEnable = true, UnscrewEnable = true, TightEnable = true;
        public double MeasureHigh()
        {
            Rig.Calls.Add("measure");
            if (Rig.Fail == "laser-throw") throw new InvalidOperationException();
            return Rig.Fail == "laser-sentinel" ? -9999 : 1;
        }
    }
    class Di
    {
        public InPutNameType DiName;
        public int CardNo = 0, CanNode = 0, InPutNo;
    }
    static class CanIO
    {
        public static short nmc_read_inbit(ushort card, ushort node, ushort input, ref ushort value) { throw new NotSupportedException(); }
        public static short dmc_read_inbit_append(ushort card, ushort input) { throw new NotSupportedException(); }
        public static short nmc_read_outbit(ushort card, ushort node, ushort output, ref ushort value) { throw new NotSupportedException(); }
        public static short dmc_read_outbit_append(ushort card, ushort output) { throw new NotSupportedException(); }
    }
    partial class Rig : ILightController, ILightControllerConnection
    {
        public static string Fail;
        public static readonly List<string> Calls = new List<string>();
        public readonly HashSet<int> Lamps = new HashSet<int>();
        public ILightController ChannelController { get { return this; } }
        public bool Open(string address) { return true; }
        public void Close() { }
        public bool ReadChannel(int channel, ref double value) { return false; }
        public bool OpenChannel(int channel, int value)
        {
            if (Fail == "lamp" && channel % 2 == 0) return false;
            Calls.Add("borrow");
            return Lamps.Add(channel);
        }
        public bool CloseChannel(int channel) { Calls.Add("release"); return Lamps.Remove(channel); }
        public void LogInfor(string zh, string en, Color color) { }
        public void UpdateWorkTime(CTAnalysisStep step, string a, string b) { }
        public bool MoveRel(int id, double offset, double speed, bool wait)
        {
            Calls.Add("offset:" + (AxisNameType)id);
            if (Fail != "offset:" + (AxisNameType)id) Position[id] += offset;
            return Fail != "offset:" + (AxisNameType)id;
        }
        readonly double[] Position = new double[13];
        public readonly HLG2 HLG_LoadSensor = new HLG2(), HLG_UnloadSensor = new HLG2();
        public readonly List<Di> InPutList = Enum.GetValues(typeof(InPutNameType)).Cast<InPutNameType>().Select(i => new Di { DiName = i, InPutNo = (int)i }).ToList();
        readonly Dictionary<int, int> reads = new Dictionary<int, int>();
        public bool GetIOValue(int card, int input, ref bool state)
        {
            if (WorkFlow.RealMode)
            {
                var sensor = (InPutNameType)input;
                state = sensor == InPutNameType.下料锁螺丝气缸上位 || (sensor == InPutNameType.Tool_C_Sensor && WorkFlow.TestHeldPart) ||
                    Fail == "busy:" + sensor || Fail == "unknown:" + sensor;
                return Fail != "fault:" + sensor;
            }
            var name = ((InPutNameType)input).ToString();
            if (!reads.ContainsKey(input)) reads[input] = 0;
            int count = ++reads[input];
            Calls.Add(name);
            if (Fail == "lost-input" || Fail == "lost:" + name && count == 3) return false;
            if (name.EndsWith("BUSY")) state = count == 2 && Fail != "never-start:" + name || count >= 2 && Fail == name;
            else state = Fail == "stale:" + name || (count >= 2 && Fail != name);
            return true;
        }
        public bool ConfirmPosition(double x, double y, double angle)
        {
            return Fail != "positionRead" && Position[(int)AxisNameType.UnLoad_X] == x &&
                Position[(int)AxisNameType.UnLoad_Y] == y && Position[(int)AxisNameType.UnLoad_θ] == angle;
        }
        public bool MoveAbs(int id, double pos, double speed, bool wait, double start = 0)
        {
            var axis = (AxisNameType)id;
            Calls.Add(axis == AxisNameType.Tool_C_Z ? "z:" + pos : "move:" + axis);
            if (Fail == "moveException") throw new Exception();
            if (Fail != "actual-no-z-move" || axis != AxisNameType.Tool_C_Z) Position[id] = pos;
            return Fail != "move:" + axis && Fail != "move";
        }
        public bool MotionReady(int id, ref bool done) { done = Fail != "notReady"; return Fail != "readAxis"; }
        public bool GetCurrentPos(int id, ref double value) { value = Position[id]; return Fail != "positionRead"; }
        public bool GetOutStatusValue(int card, int output) => true;
        public double SevroAllowLosPulse = 0.001, ToolCPlaceHight = 50;
        public readonly List<Do> OutPutList = Enum.GetValues(typeof(OutPutNameType)).Cast<OutPutNameType>().Select(name => new Do { DoName = name }).ToList();
        public RankConfiguration SheetAreaCollectIni => GlobalTool.SheetAreaCollectIni;
        public bool IsVisionReslut, IsRecvieData, EnableScanFun = true;
        public bool EnableSrcew = true;
        public int LoadSrewCount, UnLoadSrewCount;
        public double OffSetX = 1, OffSetY = 2, ToolCPlaceOffset = 3, CarryZ3SafePostition = 4, CarryZ1SafePostition = 4;
        public double OffSetAngle = 0, DownCameraAnlgeSpecLower = -1, DownCameraAnlgeSpecUpper = 1;
        public int DownCameraViewPartExpValue = 500;
        public bool IsDownCameraByPass = true;
        public void Write(string command) { Rig.Calls.Add("parameter:" + command); }
        public double Soft_Landing_Dis = 2, Soft_LandingFullSpeed = 2, Soft_LandingStartSpeed = 1;
        public Rig ToolCSoftLanding { get { return this; } }
        public int FixtureSlotCount = 5, FixtureLoadSpacing = 1, FixtureUnLoadSpacing = 1;
        public int LoadθScanBarcodePos = 1, LoadXScanBarcodePos = 2, LoadYScanBarcodePos = 3, LoadZScanBarcodePos = 4;
        public int UnLoadθScanBarcodePos = 5, UnLoadXScanBarcodePos = 6, UnLoadYScanBarcodePos = 7, UnLoadZScanBarcodePos = 8;
        public UnLoadLoactionType unLoadLoactionType = UnLoadLoactionType.Fishbone;
    }
    class FrmMain
    {
        public static FrmMain Instance = new FrmMain();
        internal Func<Delegate, object> UiDispatch;
        public bool IsHandleCreated => true;
        public bool IsDisposed => false;
        public bool InvokeRequired => UiDispatch != null && System.Threading.Thread.CurrentThread.ManagedThreadId != 1;
        public object Invoke(Delegate action) => UiDispatch(action);
        public Rig ucCTAnalysis1 { get { return GlobalTool.AxisContorl; } }
        public void WorkFlow_TriggerPause(string zh, string en) { }
    }
    partial class 单元操作
    {
        readonly Control comboBox1 = new Control();
        event EventHandler FormClosing;
        void InitializeComponent() { }
        bool IsDisposed { get { return false; } }
        internal Task Attempt(string rank)
        {
            Select(rank);
            return button3_Click(new Control(), null);
        }
        internal void Select(string rank)
        {
            comboBox1.SelectedItem = rank;
        }
        internal void WatchTestLease(UnloadControlLease lease)
        {
            unitUnloadLease = lease;
            unitSelectionRevision = lease.UnitTarget.SelectionRevision;
        }
    }
    class RankBin { public string _RankName, BinCode; }
    class cSingleAearSetting { public string AearName = "tray"; public int RowMaxCount = 1, ColMaxCount = 1; }
    class StorageRoute { public string AreaName = "tray", SheetName = "GLPAK", RankName = "Rank A"; }
    class Do { public OutPutNameType DoName; public int CardNo = 0, CanNode = 0, OutPutNo = 0; }
    class RankConfiguration
    {
        public List<RankBin> LstRankBinBingInfor = new List<RankBin>();
        public List<StorageRoute> StotageSetting = new List<StorageRoute> { new StorageRoute() };
        public List<cSingleAearSetting> SheetAearSettingCollection_Unload = new List<cSingleAearSetting> { new cSingleAearSetting() };
    }
    static partial class WorkFlow
    {
        public static string GetAutomaticUnloadAdmissionBlock(bool requiresPickup = true) => null; // Qualified fixture for route/ownership scenarios only.
        public static string GetManualUnloadAdmissionBlock() => null;
        public static Task<string> TryBeginUnloadAccountingOnly() => null; // Independently covered by ManualGuards.
        internal static bool RealMode, TestHeldPart;
        private static UnloadControl UnloadOwner;
        private static AsyncLocal<UnloadControlLease> ManualClearOwner;
        private static UnloadStageDecision<cPartInformation, QueuedUnloadSlot> CurrentUnloadStage;
        private static readonly Queue<cPartInformation> QueuedUnloadParts = new Queue<cPartInformation>();
        private static readonly Dictionary<cPartInformation, UnloadControlLease> QueuedUnloadOperations = new Dictionary<cPartInformation, UnloadControlLease>();
        private static System.Threading.Thread unloadActionThread = null;
        private static bool ManualClearIsQuiescent() => !GlobalTool.IsAutoRun;
        private static bool UnloadMayContinue() => GlobalTool.RunStatus != MachineRunStatu.EStop;
        internal static void ExerciseProductionSelection(Action<bool, string> check, bool betweenSteps, bool timeout = false)
        {
            RealMode = true;
            UnloadOwner = new UnloadControl();
            ManualClearOwner = new AsyncLocal<UnloadControlLease>();
            CurrentUnloadStage = new UnloadStageDecision<cPartInformation, QueuedUnloadSlot>();
            QueuedUnloadParts.Clear();
            QueuedUnloadOperations.Clear();
            LeftATestInfor.Clear();
            GlobalTool.ProductIni.unLoadLoactionType = UnLoadLoactionType.Waffle_Pack;
            GlobalTool.SheetAreaCollectIni = new RankConfiguration();
            GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor.Add(new RankBin { _RankName = "upper", BinCode = "Rank A" });
            GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor.Add(new RankBin { _RankName = "lower", BinCode = "Rank A" });
            var original = new cPartInformation();
            LeftATestInfor.Enqueue(original);
            var selection = new UnitUnloadTarget("Rank A", "upper", "lower", -1, -1, -1, -1, 7, true);
            try
            {
                if (!betweenSteps && !timeout)
                {
                    var tray = FrmFixtureInfo.Instance.UnLoadWafflePackInfor[0];
                    var extra = new FixtureDieInfor { SlotNum = 2 };
                    tray.fixtureDieInfors.Add(extra);
                    check(!RealBind(selection, out _, out _, out _) && ReferenceEquals(original, LeftATestInfor.Peek()),
                        "real bind refuses ambiguous eligible tray slots without assigning the part");
                    tray.fixtureDieInfors.Remove(extra);
                    var invalid = new UnitUnloadTarget("Rank A", "upper", "absent", -1, -1, -1, -1, 7, true);
                    check(!RealBind(invalid, out _, out _, out _) && ReferenceEquals(original, LeftATestInfor.Peek()),
                        "real bind refuses a missing lower-rank mapping");
                }
                if (!RealBind(selection, out var part, out var lease, out var reason)) throw new Exception(reason);
                check(ReferenceEquals(original, part) && lease.UnitTarget.UpperRank == "upper" && lease.UnitTarget.LowerRank == "lower" &&
                    lease.UnitTarget.UnLoadSlotNo == 1 && !lease.UseClearNgTarget, "real bind pins the original part and resolves both ranks to one GLPAK slot");
                var slot = (QueuedUnloadSlot)lease.BoundDestination;
                var form = new 单元操作();
                form.WatchTestLease(lease);
                var uiQueue = new System.Collections.Concurrent.BlockingCollection<Tuple<Delegate, TaskCompletionSource<object>>>();
                using (uiQueue)
                using (var captured = new ManualResetEventSlim())
                using (var proceed = new ManualResetEventSlim())
                {
                    bool pauseAfterUiSnapshot = false;
                    FrmMain.Instance.UiDispatch = action =>
                    {
                        var response = new TaskCompletionSource<object>(TaskCreationOptions.RunContinuationsAsynchronously);
                        uiQueue.Add(Tuple.Create(action, response));
                        if (!response.Task.Wait(3000)) throw new TimeoutException("UI snapshot did not return");
                        if (pauseAfterUiSnapshot)
                        {
                            pauseAfterUiSnapshot = false;
                            captured.Set();
                            if (!proceed.Wait(3000)) throw new TimeoutException("snapshot was never released");
                        }
                        return response.Task.Result;
                    };
                    void PumpUntil(Task task, bool stopAtSnapshot)
                    {
                        var deadline = System.Diagnostics.Stopwatch.StartNew();
                        while (!task.IsCompleted && !(stopAtSnapshot && captured.IsSet) && deadline.ElapsedMilliseconds < 3000)
                        {
                            if (!uiQueue.TryTake(out var work, 10)) continue;
                            try { work.Item2.SetResult(work.Item1.DynamicInvoke()); }
                            catch (Exception ex) { work.Item2.SetException(ex); }
                        }
                    }
                    try
                    {
                        // Actual upstream WorkFlow performs two UI snapshots and checks held identity under the owner gate.
                        var upstream = Task.Run(() => RealUpstreamCheck(lease, out _, out _));
                        PumpUntil(upstream, false);
                        check(upstream.IsCompleted && upstream.GetAwaiter().GetResult(), "production background candidate/upstream recheck exits through UI dispatch");
                        if (!betweenSteps && !timeout)
                        {
                            var inputs = new[] { InPutNameType.Tool_A_Sensor, InPutNameType.Tool_B_Sensor, InPutNameType.右平台载台流量表 };
                            var tracked = new[] { GlobalTool.RightLoadToolAStatus, GlobalTool.MidLoadToolBStatus, GlobalTool.RightRoationFront };
                            for (int i = 0; i < inputs.Length; i++)
                            foreach (var state in new[] { "busy", "unknown", "fault" })
                            {
                                Rig.Fail = state + ":" + inputs[i];
                                tracked[i].IsInCurrentStation = state == "busy";
                                bool ok = RealUpstreamCheck(lease, out var sample, out _);
                                tracked[i].IsInCurrentStation = false;
                                Rig.Fail = "";
                                check(!ok && sample.State == (state == "busy" ? UpstreamIdleState.Busy : UpstreamIdleState.Unknown) &&
                                    ReferenceEquals(LeftATestInfor.Peek(), part) && QueuedUnloadParts.Count == 0,
                                    "real feedback precheck refuses " + state + " at " + inputs[i]);
                            }
                        }
                        if (!UnloadOwner.TryStart(lease, () => true)) throw new Exception("test lease cannot start");
                        LeftATestInfor.Dequeue();
                        QueuedUnloadParts.Enqueue(part);
                        QueuedUnloadOperations.Add(part, lease);
                        lease.PickStarted = true;
                        slot.ExecutionLease = lease;
                        TestHeldPart = true;
                        slot.Approach = new UnloadMotionTarget(slot.ReservationId, slot.FixtureRef, slot.Die, 1, 7, 1, 2, 3, 0, 6, UnloadDescent.Approach, 0);
                        slot.Deposit = new UnloadMotionTarget(slot.ReservationId, slot.FixtureRef, slot.Die, 1, 7, 1, 2, 3, 0, 8, UnloadDescent.Deposit, 6);
                        Rig.Calls.Clear();
                        var worker = Task.Run(() => CurrentUnloadStage.Advance(QueuedUnloadParts, p => p.Index, _ => slot,
                            (p, s) => UnloadEvidence.Confirmed,
                            s =>
                            {
                                if (betweenSteps && !TryIssueUnloadStep(lease, s.Approach, UnloadMotionStep.Approach, out var error))
                                    throw new InvalidOperationException(error);
                                if (timeout)
                                {
                                    Rig.Fail = "actual-no-z-move";
                                    if (TryIssueUnloadStep(lease, s.Approach, UnloadMotionStep.Approach, out var timeoutReason) ||
                                        !timeoutReason.Contains("timed out") ||
                                        TryIssueUnloadStep(lease, s.Approach, UnloadMotionStep.Approach, out _))
                                        throw new InvalidOperationException("timed-out step was reused or treated as complete");
                                    return true;
                                }
                                pauseAfterUiSnapshot = true;
                                bool issued = TryIssueUnloadStep(lease, betweenSteps ? s.Deposit : s.Approach,
                                    betweenSteps ? UnloadMotionStep.DepositZ : UnloadMotionStep.Approach, out _);
                                if (issued) throw new Exception("revoked step was issued");
                                return true;
                            }, (p, s) => UnloadEvidence.Confirmed, _ => { }, _ => false, _ => UnloadEvidence.Confirmed,
                            (p, s) => UnloadEvidence.Confirmed, phaseChanged: phase => lease.Stage = phase));
                        if (timeout)
                        {
                            PumpUntil(worker, false);
                            check(worker.IsCompleted && worker.GetAwaiter().GetResult() == UnloadStageResult.ResidualDetected &&
                                Rig.Calls.Count(call => call.StartsWith("z:")) == 1, "real WorkFlow waits for actual Z and does not reissue a timed-out command");
                            return;
                        }
                        PumpUntil(worker, true);
                        check(captured.IsSet, "production dispatch captured the frozen target before UI reselection");
                        form.Select("Rank B");
                        form.Select("Rank A");
                        check(lease.SelectionInvalidated, "production synchronous invalidation latches before deferred UI updates");
                        proceed.Set();
                        PumpUntil(worker, false);
                        check(worker.IsCompleted && worker.GetAwaiter().GetResult() == UnloadStageResult.ResidualDetected &&
                            Rig.Calls.Count(call => call.StartsWith("z:")) == (betweenSteps ? 1 : 0),
                            "real WorkFlow issue exits without post-reselection Z command, betweenSteps=" + betweenSteps);
                    }
                    finally { proceed.Set(); FrmMain.Instance.UiDispatch = null; }
                }

                if (!betweenSteps && !timeout)
                {
                    // Recreate just the pre-pick lease and pause a real candidate recheck at its UI request.
                    UnloadOwner = new UnloadControl();
                    CurrentUnloadStage = new UnloadStageDecision<cPartInformation, QueuedUnloadSlot>();
                    QueuedUnloadParts.Clear();
                    QueuedUnloadOperations.Clear();
                    LeftATestInfor.Enqueue(original);
                    TestHeldPart = false;
                    if (!RealBind(selection, out _, out var fresh, out var error)) throw new InvalidOperationException(error);
                    form.WatchTestLease(fresh);
                    using (var request = new ManualResetEventSlim())
                    {
                        var response = new TaskCompletionSource<object>(TaskCreationOptions.RunContinuationsAsynchronously);
                        Delegate snapshotAction = null;
                        FrmMain.Instance.UiDispatch = action =>
                        {
                            snapshotAction = action;
                            request.Set();
                            if (!response.Task.Wait(3000)) throw new TimeoutException("candidate snapshot response");
                            return response.Task.Result;
                        };
                        try
                        {
                            Rig.Calls.Clear();
                            var recheck = Task.Run(() => RealUpstreamCheck(fresh, out _, out _));
                            if (!request.Wait(3000)) throw new TimeoutException("candidate snapshot request");
                            object staleSnapshot = snapshotAction.DynamicInvoke();
                            form.Select("Rank B");
                            form.Select("Rank A");
                            response.SetResult(staleSnapshot);
                            check(recheck.Wait(3000) && !recheck.Result && fresh.SelectionInvalidated && Rig.Calls.Count == 0 &&
                                ReferenceEquals(LeftATestInfor.Peek(), original),
                                "real candidate snapshot cannot deadlock UI revocation or admit stale pre-pick work");
                        }
                        finally { response.TrySetCanceled(); FrmMain.Instance.UiDispatch = null; }
                    }
                }
            }
            finally { TestHeldPart = false; RealMode = false; Rig.Fail = ""; }
        }
        public static double UnLoadStageX, UnLoadStageY, UnLoadStageH;
        public static int CurrentLoadRowIndex, CurrentLoadColIndex, CurrentLoadNo;
        public static bool GoToNgBox = true;
        public static readonly Queue<cPartInformation> LeftATestInfor = new Queue<cPartInformation>();
        public static readonly Queue<cPartInformation> Queue = new Queue<cPartInformation>();
        public static cPartInformation GetManualClearCandidate() { return Queue.Count == 0 ? null : Queue.Peek(); }
        public static cPartInformation GetManualClearLeftCandidate() { return LeftATestInfor.Count == 1 ? LeftATestInfor.Peek() : null; }
        public static UnloadControlLease Lease;
        public static int Acquisitions;
        public static Action BeforeRun;
        public static TaskCompletionSource<bool> Running;
        public static TaskCompletionSource<bool> CanExit;
        public static bool TryAcquireManualClear(cPartInformation part, out UnloadControlLease lease, out string error)
        {
            Acquisitions++;
            lease = null;
            error = "refused";
            if (Rig.Fail == "acquire") return false;
            Lease = lease = new UnloadControlLease { CanPick = false, ReservationId = Guid.NewGuid() };
            if (part != null)
            {
                lease.Bind(part, part.Index, part.SN, part.SlotNo);
                lease.Stage = Rig.Fail == "wrong-stage" ? UnloadStagePhase.Empty : UnloadStagePhase.Reserved;
            }
            return TryCheckUpstreamIdleForManualClear(lease, out _, out error);
        }
        public static bool TryBindManualClearCandidate(UnitUnloadTarget unit, out cPartInformation part, out UnloadControlLease lease, out string error)
        {
            if (RealMode) return RealBind(unit, out part, out lease, out error);
            Acquisitions++;
            lease = null;
            part = GetManualClearLeftCandidate();
            error = "candidate refused";
            if (part == null || Rig.Fail == "acquire" || Rig.Fail == "candidate-replaced") return false;
            if (unit != null && !UnloadDestinationPolicy.RanksResolveToBin(unit,
                GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor.Select(r => new KeyValuePair<string,string>(r._RankName, r.BinCode)))) return false;
            Lease = lease = new UnloadControlLease { CanPick = true, ReservationId = Guid.NewGuid(), UnitTarget = unit?.Resolve(0, 0, 0, 1) };
            lease.Bind(part, part.Index, part.SN, part.SlotNo);
            return TryCheckUpstreamIdleForManualClear(lease, out _, out error);
        }
        public static bool InvalidateUnitUnloadSelection(UnloadControlLease lease, long revision)
        {
            if (RealMode) return RealInvalidate(lease, revision);
            Rig.Calls.Add("invalidate:" + revision);
            return lease.TryInvalidateSelection(lease.OperationId, lease.ReservationId, lease.UnitTarget.SelectionRevision, revision);
        }
        public static bool TryAcquireUnitUnload(cPartInformation part, UnitUnloadTarget target, out UnloadControlLease lease, out string error)
        {
            lease = null; error = "unit target unavailable";
            if (part == null || target == null || !target.SelectionValid) return false;
            lease = new UnloadControlLease { UnitTarget = target.Resolve(0, 0, 0, 1), ReservationId = Guid.NewGuid() };
            lease.Bind(part, part.Index, part.SN, part.SlotNo);
            Lease = lease;
            return true;
        }
        public static bool TryCheckUpstreamIdleForManualClear(UnloadControlLease lease, out UpstreamIdleCheck check, out string error)
        {
            if (RealMode) return RealUpstreamCheck(lease, out check, out error);
            UpstreamIdleReading Read(string point)
            {
                bool busy = Rig.Fail == "busy:" + point;
                return UpstreamIdleCheck.Read("fake sensor", point, () =>
                {
                    if (Rig.Fail == "fault:" + point) throw new InvalidOperationException("read failed");
                    return busy;
                }, busy, () => Rig.Fail != "unknown:" + point);
            }
            check = new UpstreamIdleCheck(Read("Mouth A"), Read("Mouth B"), Read("Right carrier"));
            error = check.State == UpstreamIdleState.Idle ? null : check.ReadPosition + ": " + check.Reason;
            return lease != null && error == null;
        }
        public static bool TryReleaseManualClear(UnloadControlLease lease)
        {
            if (lease.Running) throw new InvalidOperationException("Released during unload");
            Rig.Calls.Add("lease-release");
            return Rig.Fail != "unconfirmed-stop";
        }
        public static void CarrierGoTestPos(DATAStation station) { Rig.Calls.Add("stage-test"); }
        public static bool LeftLastLocation() { Rig.Calls.Add("locate"); return Rig.Fail != "clear-locate"; }
        public static void CarrierBackToLoadPosOnlyY(DATAStation station) { Rig.Calls.Add("stage-load"); }
        public static bool TryPickManualClear(UnloadControlLease lease, cPartInformation expected)
        {
            Rig.Calls.Add("pick");
            if (Rig.Fail == "pick" || !ReferenceEquals(LeftATestInfor.Peek(), expected)) return false;
            lease.Bind(expected, expected.Index, expected.SN, expected.SlotNo);
            Queue.Enqueue(LeftATestInfor.Dequeue());
            return true;
        }
        public static async Task<UnloadOutcome> RunClearUnloadAsync(cPartInformation part, CancellationToken stop)
        {
            Rig.Calls.Add("unload");
            var lease = Lease;
            if (!ReferenceEquals(part, Queue.Peek())) throw new InvalidOperationException("Wrong part requested");
            lease.Running = true;
            try
            {
                BeforeRun?.Invoke();
                if (CanExit != null)
                {
                    using (stop.Register(lease.RequestStop))
                    {
                        Running.TrySetResult(true);
                        await CanExit.Task;
                    }
                }
                if (Rig.Fail == "incomplete") return new UnloadOutcome(lease, UnloadOutcomeStatus.Failed, "incomplete");
                if (Rig.Fail == "old-receipt")
                {
                    var other = new UnloadControlLease { Stage = UnloadStagePhase.Completed };
                    other.Bind(part, part.Index, part.SN, part.SlotNo);
                    return new UnloadOutcome(other, UnloadOutcomeStatus.Completed, null);
                }
                if (Rig.Fail == "wrong-part") part.Index++;
                lease.Stage = UnloadStagePhase.Completed;
                return new UnloadOutcome(lease, UnloadOutcomeStatus.Completed, null);
            }
            finally { lease.Running = false; }
        }
        public static void LeftTransportGantryRun() { Rig.Calls.Add("z:" + UnLoadStageH); }
        public static void UnloadToRotateSafe(double pos) { }
        public static void LoadToRotateSafe(double pos) { }
        public static double GetUnLoadNoolzeXOffset() { return 1; }
        public static bool SetUnLoadCamera(bool ok) { Rig.Calls.Add("camera:" + ok); return Rig.Fail != "light"; }
    }
    static class GlobalTool
    {
        public static string GetUnloadVisionBlock(bool requiresVision = true) => null; // This harness exercises unit routing after vision admission.
        public static string LotNo = "lot", Wafer = "wafer", TypeString = "type", SystemFileStarTime = "start", DataSavePathString = "root", DataSavePathString2 = "subdir";
        public static object CurrentTestPlanParameter = new object();
        internal static readonly Station LeftUnLoadToolCStatus = new Station { IsInCurrentStation = false }, RightLoadToolAStatus = new Station { IsInCurrentStation = false },
            MidLoadToolBStatus = new Station { IsInCurrentStation = false }, RightRoationFront = new Station { IsInCurrentStation = false }, RightRoationRear = new Station { IsInCurrentStation = false };
        public static readonly List<string> StotageName = new List<string> { "Rank A", "Rank B", "NG" };
        public static RankConfiguration SheetAreaCollectIni = new RankConfiguration();
        public static bool IsLoadProductConfig = true, IsOffLine = false;
        public static bool IsAutoRun, IsDryRunMode;
        public static MachineRunStatu RunStatus;
        public static readonly Station LeftRoationFront = new Station();
        public static TransportStationStatus UnLoadLeftGantryStatus;
        public static Action OnInspect;
        public static Rig AxisContorl, ProductIni, LogView, EquipSetting, UnLoadCameraInformation, LoadFishBoneParam, UnLoadFishBoneParam, SysIni;
        public static Rig DownCameraInformation, ParmeterSever;
        public static Honywell LoadHonyWellHandler, UnLoadHonyWellHandler;
        public static ScrewDriver_CH100 LoadScrewHandler, UnLoadScrewHandler, LoadScrewHandler2, UnLoadScrewHandler2;
        public static Rig HardWareCount;
        public static LightSceneManager LightScenes;
        public static int GetAxisIdByAxisName(AxisNameType axis) { return (int)axis; }
        public static bool EQGoToSafePostion() { Rig.Calls.Add("safe"); return Rig.Fail != "safe"; }
        public static bool GetEQAxisSafe() { return Rig.Fail != "unsafe"; }
        public static bool LoadScrewHandlerUp() { Rig.Calls.Add("up"); return Rig.Fail != "screw"; }
        public static bool UnLoadScrewHandlerUp() { Rig.Calls.Add("up"); return Rig.Fail != "up"; }
        public static bool LoadScrewHandlerDown() { return UnLoadScrewHandlerDown(); }
        public static bool UnLoadScrewHandlerDown() { Rig.Calls.Add("down"); return Rig.Fail != "down"; }
        public static void SetOutPut(OutPutNameType output, bool state) { Rig.Calls.Add("dust:" + state); }
        public static bool WaitInputDone(InPutNameType input)
        { Rig.Calls.Add(input.ToString()); return Rig.Fail != input.ToString(); }
        public static bool ReadInPutStatus(InPutNameType input)
        { Rig.Calls.Add(input.ToString()); return Rig.Fail != input.ToString(); }
        public static UnloadVisionGate Vision;
        public static UnloadVisionGate DownVision;
        public static UnloadVisionStart BeginDownVision(string operation, int timeout, Func<bool> prepare)
        {
            var peer = new object();
            DownVision.Connected(peer);
            return DownVision.Begin(UnloadVisionKind.Locate, Rig.Fail == "wrong-operation" ? "different" : operation, timeout, (generation, start) =>
            {
                Rig.Calls.Add("down-inspect");
                if (Rig.Fail == "trigger") return UnloadVisionSend.NotSent;
                if (!ReferenceEquals(generation, peer) || !start()) return UnloadVisionSend.NotSent;
                OnInspect?.Invoke();
                if (Rig.Fail != "timeout" && Rig.Fail != "cancel-pending")
                    DownVision.Receive(Rig.Fail == "wrong-peer" ? new object() : peer,
                        Rig.Fail == "vision" ? "CNO" : "CYES,1_2_0.25");
                return UnloadVisionSend.Sent;
            }, prepare: prepare, target: Rig.Fail == "wrong-target" ? "other" : "DownCamera");
        }
        public static UnloadVisionStart BeginUnloadVision(UnloadVisionKind kind, UnLoadLoactionType destination, string operation, int timeout, Func<bool> prepare)
        {
            var peer = new object();
            Vision.Connected(peer);
            return Vision.Begin(kind, Rig.Fail == "wrong-operation" ? "different" : operation, timeout, (generation, start) =>
            {
                Rig.Calls.Add("inspect:" + destination);
                if (Rig.Fail == "trigger") return UnloadVisionSend.NotSent;
                if (!ReferenceEquals(generation, peer) || !start()) return UnloadVisionSend.NotSent;
                OnInspect?.Invoke();
                if (Rig.Fail == "exception") throw new Exception();
                if (Rig.Fail != "timeout" && Rig.Fail != "cancel-pending")
                    Vision.Receive(Rig.Fail == "wrong-peer" ? new object() : peer, Rig.Fail == "vision" ? "CNO" :
                        Rig.Fail == "nonfinite" ? "CYES,NaN_2_0" : "CYES,1_2_0");
                return UnloadVisionSend.Sent;
            }, prepare: prepare, target: Rig.Fail == "wrong-target" ? "other" : destination.ToString());
        }
    }

    partial class 手动操作
    {
        bool IssTOP, _isActive;
        readonly Control button197 = new Control(), radioButtonOK = new Control { Checked = true }, radioButtonNG = new Control();
        readonly Control nud_UnLoadTypeNo = new Control(), nud_UnLoadCol = new Control(), nud_UnLoadRow = new Control();
        readonly Control nud_FixtureNo = new Control(), nud_FixtureCol = new Control(), nud_FixtureRow = new Control();
        readonly Control textBox43 = new Control(), textBox39 = new Control(), move = new Control(), read = new Control();
        static int checks;
        bool Enabled = true;
        bool IsDisposed { get { return false; } }
        static bool ConfirmManualUnloadPosition(double x, double y, double angle)
        {
            return Rig.Fail == "unverified-production" ? ProductionFeedbackWithoutVerifiedConfiguration(x, y, angle) :
                GlobalTool.AxisContorl.ConfirmPosition(x, y, angle);
        }
        static bool ConfirmManualDownCameraPose()
        {
            return Rig.Fail != "unverified-down-pose" || ProductionDownPoseWithoutVerifiedConfiguration();
        }
        手动操作() { nud_UnLoadCol.ValueChanged += delegate { InvalidateManualUnloadLocation(); }; }
        static void Check(bool pass, string scenario)
        {
            if (!pass) throw new Exception(scenario + ": " + string.Join(", ", Rig.Calls));
            checks++;
            Console.WriteLine("PASS " + scenario);
        }
        static 手动操作 Reset(string failure = "")
        {
            Rig.Calls.Clear();
            Rig.Fail = failure;
            MyMessageBox.Prompts = MyMessageBox.RejectAt = 0;
            MyMessageBox.AfterPrompt = GlobalTool.OnInspect = null;
            long now = 0;
            GlobalTool.Vision = new UnloadVisionGate(() => now += Rig.Fail == "timeout" ? 30001 : 0);
            long downNow = 0;
            GlobalTool.DownVision = new UnloadVisionGate(() => downNow += Rig.Fail == "timeout" ? 10001 : 0);
            GlobalTool.IsAutoRun = GlobalTool.IsDryRunMode = false;
            GlobalTool.RunStatus = MachineRunStatu.Stop;
            Volatile.Write(ref manualClearInProgress, 0);
            WorkFlow.LeftATestInfor.Clear();
            WorkFlow.Queue.Clear();
            WorkFlow.Acquisitions = 0;
            WorkFlow.BeforeRun = null;
            WorkFlow.Running = WorkFlow.CanExit = null;
            GlobalTool.LeftRoationFront.IsInCurrentStation = true;
            FrmFixtureInfo.Instance = new FrmFixtureInfo();
            var rig = new Rig { IsRecvieData = true, IsVisionReslut = true };
            GlobalTool.AxisContorl = GlobalTool.ProductIni = GlobalTool.LogView = GlobalTool.EquipSetting = rig;
            Rig.Fail = "";
            SetTestPosition(FrmFixtureInfo.Instance.UnLoadFishBoneInfor[0].FishBoneInfor.fixtureDieInfors[0]);
            Rig.Fail = failure;
            Rig.Calls.Clear();
            GlobalTool.UnLoadCameraInformation = GlobalTool.LoadFishBoneParam = GlobalTool.UnLoadFishBoneParam = GlobalTool.SysIni = rig;
            GlobalTool.ParmeterSever = rig;
            GlobalTool.DownCameraInformation = new Rig { OffSetX = 999, OffSetY = 888, OffSetAngle = 777, IsRecvieData = true, IsVisionReslut = true };
            GlobalTool.LoadHonyWellHandler = GlobalTool.UnLoadHonyWellHandler = new Honywell();
            GlobalTool.LoadScrewHandler = GlobalTool.UnLoadScrewHandler = new ScrewDriver_CH100(1);
            GlobalTool.LoadScrewHandler2 = GlobalTool.UnLoadScrewHandler2 = new ScrewDriver_CH100(2);
            GlobalTool.HardWareCount = rig;
            GlobalTool.LightScenes = new LightSceneManager(definition => rig);
            GlobalTool.LightScenes.Initialize(new[] { new LightControllerDefinition { Name = "fake", Address = "fake" } },
                Enum.GetValues(typeof(LightControllerName)).Cast<LightControllerName>().Select(value =>
                    new LightChannelMapping { ControllerName = "fake", CameraName = value.ToString(), Channel = (int)value }), false);
            return new 手动操作();
        }
        static void SetTestPosition(FixtureDieInfor slot)
        {
            GlobalTool.AxisContorl.MoveAbs((int)AxisNameType.UnLoad_X, slot.DiePosX, 1, true);
            GlobalTool.AxisContorl.MoveAbs((int)AxisNameType.UnLoad_Y, slot.DiePosY, 1, true);
            GlobalTool.AxisContorl.MoveAbs((int)AxisNameType.UnLoad_θ, slot.DiePosθ, 1, true);
        }
        static void Locate()
        {
            foreach (var failure in new[] { "light", "trigger", "timeout", "vision", "exception", "offset:UnLoad_X", "offset:UnLoad_Y",
                "wrong-operation", "wrong-target", "wrong-peer", "nonfinite", "cancel-pending", "unverified-production" })
            {
                var form = Reset(failure);
                if (failure == "cancel-pending") GlobalTool.OnInspect = () => form.InvalidateManualUnloadLocation();
                form.button130_Click(null, null).GetAwaiter().GetResult();
                Check(!form.button197.Enabled, "130 revokes previous permission on " + failure);
                form = Reset(failure);
                if (failure == "cancel-pending") GlobalTool.OnInspect = () => form.InvalidateManualUnloadLocation();
                form.button134_Click(null, null).GetAwaiter().GetResult();
                Check(!form.button197.Enabled && !Rig.Calls.Any(c => c.StartsWith("z:") || c == "move:Carry_X3"), "134 stops on " + failure);
            }
            foreach (var failure in new[] { "move:UnLoad_X", "move:Carry_X3", "cancel" })
            {
                var form = Reset(failure);
                if (failure == "cancel") MyMessageBox.RejectAt = 2;
                form.button134_Click(null, null).GetAwaiter().GetResult();
                Check(!Rig.Calls.Any(c => c.StartsWith("z:")), "134 no descent on " + failure);
            }
            foreach (int height in new[] { 40, 50, 60 })
            {
                var form = Reset();
                GlobalTool.ProductIni.unLoadLoactionType = height == 50 ? UnLoadLoactionType.Waffle_Pack : UnLoadLoactionType.Fishbone;
                form.radioButtonOK.Checked = WorkFlow.GoToNgBox = height != 60;
                form.radioButtonNG.Checked = height == 60;
                form.button134_Click(null, null).GetAwaiter().GetResult();
                Check(Rig.Calls.Contains(height == 40 ? "inspect:Fishbone" : "inspect:Waffle_Pack") &&
                    Rig.Calls.Contains("camera:" + (height != 60)) && Rig.Calls.Contains("z:" + height) && WorkFlow.GoToNgBox == (height != 60),
                    "134 current destination and height, not previous NG: " + height);
            }
            foreach (var change in new[] { "A-to-B", "A-to-B-to-A", "during-inspect", "slot-replaced", "axis-moved", "aborted", "position-read-failed" })
            {
                var form = Reset();
                var slots = FrmFixtureInfo.Instance.UnLoadFishBoneInfor[0].FishBoneInfor.fixtureDieInfors;
                slots.Add(new FixtureDieInfor { ColIndex = 1, DiePosX = 99, HieghtZ = 49 });
                if (change == "during-inspect") GlobalTool.OnInspect = () => { form.nud_UnLoadCol.Value = 2; form.nud_UnLoadCol.Value = 1; };
                form.button130_Click(null, null).GetAwaiter().GetResult();
                if (change != "during-inspect") Check(form.button197.Enabled, "130 confirms original slot before " + change);
                switch (change)
                {
                    case "A-to-B": form.nud_UnLoadCol.Value = 2; break;
                    case "A-to-B-to-A": form.nud_UnLoadCol.Value = 2; form.nud_UnLoadCol.Value = 1; break;
                    case "slot-replaced": slots[0] = new FixtureDieInfor(); break;
                    case "axis-moved": GlobalTool.AxisContorl.MoveAbs((int)AxisNameType.UnLoad_Y, 42, 1, true); break;
                    case "aborted": form.button50_Click(null, null); break;
                    case "position-read-failed": Rig.Fail = "positionRead"; break;
                }
                form.button149_Click(null, null);
                form.button197_Click(null, null);
                Check(!Rig.Calls.Any(c => c.StartsWith("z:")), "149/197 descend zero times on " + change);
                GlobalTool.OnInspect = null;
                Rig.Fail = "";
                GlobalTool.Vision = new UnloadVisionGate(() => 0);
                SetTestPosition(slots[form.nud_UnLoadCol.Value - 1]);
                form.button130_Click(null, null).GetAwaiter().GetResult();
                form.button149_Click(null, null);
                form.button197_Click(null, null);
                Check(!Rig.Calls.Any(c => c.StartsWith("z:")), "149/197 cannot use diagnostic vision as a motion lease after " + change);
            }
            var combined = Reset();
            MyMessageBox.AfterPrompt = () => { if (MyMessageBox.Prompts == 1) { combined.nud_UnLoadCol.Value = 2; combined.nud_UnLoadCol.Value = 1; } };
            combined.button134_Click(null, null).GetAwaiter().GetResult();
            Check(!Rig.Calls.Any(c => c.StartsWith("z:")), "134 selection change during confirmation descends zero times");
            var notMoved = Reset();
            var targets = FrmFixtureInfo.Instance.UnLoadFishBoneInfor[0].FishBoneInfor.fixtureDieInfors;
            targets.Add(new FixtureDieInfor { ColIndex = 1, DiePosX = 99 });
            notMoved.nud_UnLoadCol.Value = 2;
            notMoved.button130_Click(null, null).GetAwaiter().GetResult();
            notMoved.button149_Click(null, null);
            Check(!Rig.Calls.Any(c => c.StartsWith("inspect:") || c.StartsWith("move:") || c.StartsWith("z:")), "130 selected B while physically at A: no preparation, shot, motion or descent");
            SetTestPosition(targets[1]);
            notMoved.button130_Click(null, null).GetAwaiter().GetResult();
            Check(notMoved.button197.Enabled && Rig.Calls.Contains("inspect:Fishbone"), "130 verified B permits fresh location");
        }
        void Position(bool load)
        {
            if (load) button161_Click(move, null); else button203_Click(move, null);
        }
        void Read(bool load)
        {
            if (load) button196_Click(read, null); else button198_Click(read, null);
        }
        bool Released { get { return move.Enabled && read.Enabled && GlobalTool.AxisContorl.Lamps.Count == 0; } }
        static void Barcode(bool load)
        {
            string command = load ? "LX_LOAD" : "LX_UNLOAD";
            foreach (var failure in new[] { "safe", "unsafe", "disabled", "lamp", "move", "moveException", "notReady", "readAxis" })
            {
                var form = Reset(failure);
                if (failure == "disabled") GlobalTool.EquipSetting.EnableScanFun = false;
                form.Position(load);
                form.Read(load);
                Check(form.Released && !Rig.Calls.Contains(command), command + " blocks read after " + failure);
            }
            foreach (var failure in new[] { "start", "stop", "empty", "noRead", "null" })
            {
                var form = Reset(failure);
                form.Position(load);
                form.Read(load);
                Check(form.Released && Rig.Calls.Count(c => c == "stop") == 1 && Rig.Calls.IndexOf("stop") < Rig.Calls.IndexOf("release")
                    && (load ? form.textBox43 : form.textBox39).Text == "" && !Rig.Calls.Contains("up"), command + " cleanup on " + failure);
            }
            foreach (var cancel in new[] { "stop", "leave", "selection", "wrongSide", "fixtureDisabled" })
            {
                var form = Reset();
                form.Position(load);
                switch (cancel)
                {
                    case "stop": form.button50_Click(null, null); break;
                    case "leave": form.手动操作_Deactivate(null, null); break;
                    case "selection": form.nud_UnLoadTypeNo_ValueChanged(null, null); break;
                    case "wrongSide": form.Read(!load); break;
                    case "fixtureDisabled": form.pendingScanFixture.FishBoneInfor.FixtureEnableUse = false; break;
                }
                form.Read(load);
                Check(form.Released && !Rig.Calls.Contains(command) && (cancel != "stop" || form.IssTOP)
                    && (cancel != "leave" || !form._isActive), command + " cancel " + cancel);
            }
            var ok = Reset();
            ok.Position(load);
            ok.Position(load);
            Check(ok.move.Enabled && GlobalTool.AxisContorl.Lamps.Count == 2 && !Rig.Calls.Contains(command), command + " re-position holds only one scene, no early read");
            Rig.Calls.Clear();
            ok.Read(load);
            Check(ok.Released && (load ? ok.textBox43 : ok.textBox39).Text == "123456" &&
                string.Join(",", Rig.Calls) == command + ",delay,stop,release,release" + (load ? ",safe,up" : ""), command + " read then stop, release and recover");
        }
        static void Main()
        {
            Locate();
            DownCamera();
            DirectZ();
            Barcode(true);
            Barcode(false);
            Tightening();
            FixtureFailures();
            ManualHeightDisplay();
            Clear();
            UnboundEntryPoints();
            UnitSelection();
            UnitFrozenStepRevocation();
            foreach (bool betweenSteps in new[] { false, true })
            {
                Reset();
                WorkFlow.ExerciseProductionSelection(Check, betweenSteps);
            }
            Reset();
            WorkFlow.ExerciseProductionSelection(Check, false, timeout: true);
            Console.WriteLine("Manual guards passed: " + checks);
        }

        static void UnitFrozenStepRevocation()
        {
            foreach (bool betweenSteps in new[] { false, true })
            {
                var part = new cPartInformation();
                var choice = new UnitUnloadTarget("Rank A", "A", "A", 0, 0, 0, 1, 7, true);
                var lease = new UnloadControlLease { UnitTarget = choice, ReservationId = Guid.NewGuid(), Stage = UnloadStagePhase.PlacementPending };
                lease.Bind(part, part.Index, part.SN, part.SlotNo);
                var fixture = new object();
                var slot = new object();
                var approach = new UnloadMotionTarget(lease.ReservationId, fixture, slot, 1, 7, 1, 2, 3, 4, 6, UnloadDescent.Approach, 5);
                var deposit = new UnloadMotionTarget(lease.ReservationId, fixture, slot, 1, 7, 1, 2, 3, 4, 8, UnloadDescent.Deposit, 6);
                var motion = new UnloadDescentGuard();
                var captured = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                var proceed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                var uiNotification = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                int approaches = 0, deposits = 0;
                bool Authorized() => lease.CanExecute(part, part.Index, part.SN, part.SlotNo, UnloadStagePhase.PlacementPending, lease.ReservationId, choice);
                bool Approach() => motion.TryIssue(approach, approach, Authorized, () => { approaches++; return true; });
                var worker = Task.Run(async () =>
                {
                    var frozenDeposit = deposit;
                    if (betweenSteps && (!Approach() || !motion.Confirm(approach, () =>
                        UnloadDescentGuard.ActualAt(true, true, 6, 6, 0.1)))) throw new InvalidOperationException("approach not confirmed");
                    captured.TrySetResult(true);
                    await proceed.Task;
                    for (int attempt = 0; attempt < 3; attempt++)
                    {
                        if (!betweenSteps) Approach();
                        motion.TryIssue(frozenDeposit, deposit, () => Authorized() && motion.Completed(UnloadDescent.Approach),
                            () => { deposits++; return true; });
                    }
                });
                try
                {
                    if (!captured.Task.Wait(3000)) throw new TimeoutException("frozen target not captured");
                    Check(lease.TryInvalidateSelection(lease.OperationId, lease.ReservationId, 7, 8) &&
                        !lease.TryInvalidateSelection(lease.OperationId, lease.ReservationId, 7, 9),
                        "production lease latches synchronous invalidation despite returning to A");
                }
                finally { proceed.TrySetResult(true); }
                try
                {
                    if (!worker.Wait(3000)) throw new TimeoutException("frozen target worker did not exit");
                    Check(!uiNotification.Task.IsCompleted && approaches == (betweenSteps ? 1 : 0) && deposits == 0,
                        "production guard rejects repeated frozen commands before async notification " + (betweenSteps ? "between steps" : "before first step"));
                }
                finally { uiNotification.TrySetResult(true); }
            }
        }

        static void UnitSelection()
        {
            Reset();
            GlobalTool.ProductIni.unLoadLoactionType = UnLoadLoactionType.Waffle_Pack;
            GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor.Clear();
            GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor.Add(new RankBin { _RankName = "A", BinCode = "Rank A" });
            GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor.Add(new RankBin { _RankName = "B", BinCode = "Rank B" });
            var part = new cPartInformation();
            WorkFlow.LeftATestInfor.Enqueue(part);
            WorkFlow.CanExit = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            WorkFlow.Running = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var form = new 单元操作();
            var run = form.Attempt("Rank A");
            try
            {
                if (!WorkFlow.Running.Task.Wait(3000)) throw new TimeoutException("unit dispatch");
                var lease = WorkFlow.Lease;
                long revision = lease.UnitTarget.SelectionRevision;
                Check(lease.UnitTarget.UpperRank == "A" && lease.UnitTarget.LowerRank == "A" && ReferenceEquals(part, lease.ExpectedRef),
                    "unit selected Bin resolves both ranks without replacing the part");
                form.Select("Rank B");
                form.Select("Rank A");
                Check(lease.StopRequested && Rig.Calls.Where(c => c.StartsWith("invalidate:")).SequenceEqual(new[]
                    { "invalidate:" + (revision + 1), "invalidate:" + (revision + 2) }),
                    "A to B to A sends both new revisions with the original lease");
            }
            finally { WorkFlow.CanExit.TrySetResult(true); }
            if (!run.Wait(3000)) throw new TimeoutException("unit exit");
            Check(MyMessageBox.LastMessage.Contains("未完成"), "late unit completion after reselection is not reported as success");

            Reset();
            GlobalTool.ProductIni.unLoadLoactionType = UnLoadLoactionType.Waffle_Pack;
            GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor.Add(new RankBin { _RankName = "another A", BinCode = "Rank A" });
            new 单元操作().Attempt("Rank A").GetAwaiter().GetResult();
            Check(WorkFlow.Acquisitions == 0 && Rig.Calls.Count == 0, "ambiguous unit Bin cannot acquire or move");
        }

        static void ManualHeightDisplay()
        {
            foreach (bool load in new[] { true, false })
            {
                foreach (string failure in new[] { "laser-throw", "laser-sentinel", "moveException", "unsafe", "disabled" })
                {
                    var form = Reset();
                    var fixture = load ? FrmFixtureInfo.Instance.LoadFishBoneInfor[0] : FrmFixtureInfo.Instance.UnLoadFishBoneInfor[0];
                    Action measure = load ? (Action)(() => form.button_ExecuteLoadLaser_Click(null, null)) :
                        () => form.button_ExecuteUnLoadLaser_Click(null, null);
                    measure();
                    Check(MyMessageBox.LastMessage == "L:0  R:0" && !double.IsNaN(fixture.FishBoneHeight_L), "manual height displays fresh result: " + load);
                    Rig.Fail = failure;
                    if (failure == "disabled") (load ? GlobalTool.EquipSetting.HLG_LoadSensor : GlobalTool.EquipSetting.HLG_UnloadSensor).Enable = false;
                    measure();
                    Check(MyMessageBox.LastMessage == "本次测高无效，未显示历史高度。" && double.IsNaN(fixture.FishBoneHeight_L) &&
                        double.IsNaN(fixture.FishBoneHeight_R), "manual height invalidates both cached values on " + failure + ": " + load);
                }
            }
        }

        static void FixtureFailures()
        {
            foreach (string failure in new[] { "move:UnLoad_X", "moveException", "notReady", "readAxis" })
            {
                Reset(failure);
                Check(!FrmFixtureInfo.Instance.UnLoadFishBoneInfor[0].GoToScrewWorkPos() &&
                    (failure != "move:UnLoad_X" || !Rig.Calls.Contains("move:UnLoad_Y")), "fixture position fails closed on " + failure);
            }
            foreach (string failure in new[] { "laser-throw", "laser-sentinel", "move:UnLoad_X" })
            {
                Reset(failure);
                Check(!FrmFixtureInfo.Instance.UnLoadFishBoneInfor[0].ExecuteLaser(UcFinshBone.eMeasFishBoneHeightType.TightScrewMeas) &&
                    Rig.Calls.Count(c => c == "move:UnLoad_X") == 1 && Rig.Calls.Count(c => c == "measure") <= 1,
                    "fixture height failure never moves to the next measurement: " + failure);
            }
            Reset();
            Check(FrmFixtureInfo.Instance.UnLoadFishBoneInfor[0].ExecuteLaser(UcFinshBone.eMeasFishBoneHeightType.TightScrewMeas) &&
                Rig.Calls.Count(c => c == "measure") == 6, "fixture height accepts valid left, right and reference readings");
        }

        static void UnboundEntryPoints()
        {
            var part = new cPartInformation();
            foreach (string point in new[] { "Mouth A", "Mouth B", "Right carrier" })
            foreach (string state in new[] { "busy", "unknown", "fault" })
            {
                var form = Reset(state + ":" + point);
                WorkFlow.LeftATestInfor.Enqueue(part);
                var button = new Control();
                form.button217_Click(button, null);
                Check(Rig.Calls.SequenceEqual(new[] { "lease-release" }) && button.Enabled && WorkFlow.Queue.Count == 0 &&
                    WorkFlow.LeftATestInfor.Count == 1 && ReferenceEquals(part, WorkFlow.LeftATestInfor.Peek()) &&
                    MyMessageBox.LastMessage.Contains(point) && MyMessageBox.LastMessage.Contains("未完成"),
                    point + " " + state + ": no preparation, movement, pickup or record replacement");
            }
            var refused = Reset("candidate-replaced");
            WorkFlow.LeftATestInfor.Enqueue(part);
            refused.button217_Click(new Control(), null);
            Check(Rig.Calls.Count == 0 && ReferenceEquals(part, WorkFlow.LeftATestInfor.Peek()) && WorkFlow.Queue.Count == 0 &&
                MyMessageBox.LastMessage.Contains("未完成"), "candidate mismatch stops before any preparation or record replacement");
            foreach (string rank in new[] { "Rank A", "Rank B" })
            {
                Reset();
                WorkFlow.LeftATestInfor.Enqueue(part);
                WorkFlow.Queue.Enqueue(part);
                new 单元操作().Attempt(rank).GetAwaiter().GetResult();
                Check(Rig.Calls.Count == 0 && WorkFlow.LeftATestInfor.Count == 1 && WorkFlow.Queue.Count == 1 &&
                    ReferenceEquals(WorkFlow.Queue.Peek(), part) && MyMessageBox.LastMessage.Contains("未执行"),
                    "unbound unit " + rank + " keeps selection and records with zero movement");
            }
        }

        static void DirectZ()
        {
            var form = Reset();
            form.button130_Click(null, null).GetAwaiter().GetResult();
            Check(form.button197.Enabled, "diagnostic selection alone is not an execution lease");
            WorkFlow.UnLoadStageH = 123;
            Rig.Calls.Clear();
            form.btn_Left_NozzleToPutZPos_Click(null, null);
            form.btn_Left_NozzleToPutZPos_Click(null, null);
            Check(!form.button197.Enabled && Rig.Calls.Count == 0 && MyMessageBox.LastMessage.Contains("逐次执行授权"),
                "standalone Z never consumes cached height or repeats unauthorized descent");
        }

        static void DownCamera()
        {
            foreach (string failure in new[] { "trigger", "vision", "timeout", "wrong-operation", "wrong-target", "wrong-peer", "cancel-pending", "unverified-down-pose" })
            {
                foreach (bool diagnostic in new[] { true, false })
                {
                    var form = Reset(failure);
                    if (failure == "cancel-pending") GlobalTool.OnInspect = () => form.InvalidateManualUnloadLocation();
                    (diagnostic ? form.button97_Click(null, null) : form.btn_Left_NozzleToPutXPos_Click(null, null)).GetAwaiter().GetResult();
                    Check(!Rig.Calls.Any(c => c.StartsWith("move:") || c.StartsWith("offset:") || c.StartsWith("z:") || c == "safe") &&
                        GlobalTool.DownCameraInformation.OffSetX == 999 && (failure != "unverified-down-pose" || !Rig.Calls.Contains("down-inspect")),
                        (diagnostic ? "97" : "X position") + " ignores stored Down offsets and performs no motion on " + failure);
                }
            }
            var good = Reset();
            good.button97_Click(null, null).GetAwaiter().GetResult();
            Check(MyMessageBox.LastMessage.Contains("X:1,Y:2") && Rig.Calls.Contains("offset:Tool_C_θ"), "97 displays and uses only fresh Down reply");
            good = Reset();
            good.btn_Left_NozzleToPutXPos_Click(null, null).GetAwaiter().GetResult();
            Check(Rig.Calls.IndexOf("down-inspect") < Rig.Calls.IndexOf("safe") && Rig.Calls.Contains("offset:Carry_X3") &&
                Rig.Calls.Contains("offset:UnLoad_Y") && GlobalTool.DownCameraInformation.OffSetX == 999, "X position waits for fresh Down reply before moving");
            good = Reset();
            GlobalTool.SysIni.IsDownCameraByPass = false;
            good.btn_Left_NozzleToPutXPos_Click(null, null).GetAwaiter().GetResult();
            Check(Rig.Calls.Contains("move:Carry_X3") && !Rig.Calls.Any(c => c.StartsWith("offset:") || c == "down-inspect"), "X bypass retains nominal move without consuming stale offsets");
        }

        static void Clear()
        {
            foreach (var failure in new[] { "acquire", "wrong-stage", "unknown-item", "clear-locate", "pick", "old-receipt", "wrong-part", "incomplete", "unconfirmed-stop", "new", "resume" })
            {
                var form = Reset(failure);
                var button = new Control();
                var item = new cPartInformation();
                bool resume = failure == "wrong-stage" || failure == "resume";
                if (failure != "unknown-item")
                {
                    if (resume) WorkFlow.Queue.Enqueue(item);
                    else WorkFlow.LeftATestInfor.Enqueue(item);
                }
                form.button217_Click(button, null);
                if (!SpinWait.SpinUntil(() => form.manualClearStop == null && MyMessageBox.Prompts != 0, 3000)) throw new TimeoutException(failure);
                if (failure == "acquire" || failure == "wrong-stage" || failure == "unknown-item")
                    Check(!Rig.Calls.Contains("safe") && !Rig.Calls.Contains("pick") && !Rig.Calls.Contains("unload"), "clear refuses before motion: " + failure);
                if (failure == "clear-locate" || failure == "pick")
                    Check(!Rig.Calls.Contains("unload"), "clear won't continue after " + failure);
                if (failure == "unconfirmed-stop")
                {
                    form.button217_Click(button, null);
                    Check(!form.Enabled && !button.Enabled && WorkFlow.Acquisitions == 1, "clear stays blocked when lease release is unconfirmed");
                }
                if (failure == "new" || failure == "resume")
                    Check(Rig.Calls.Contains("pick") == !resume && Rig.Calls.Count(call => call == "unload") == 1 && button.Enabled,
                        "clear runs real " + failure + " item exactly once");
                if (failure == "old-receipt" || failure == "wrong-part" || failure == "incomplete")
                    Check(MyMessageBox.LastMessage.Contains("结果未确认"), "clear rejects " + failure);
            }

            foreach (var stop in new[] { "timeout-still-running", "cancel-still-running" })
            {
                var form = Reset(stop);
                WorkFlow.LeftATestInfor.Enqueue(new cPartInformation());
                WorkFlow.CanExit = new TaskCompletionSource<bool>();
                WorkFlow.Running = new TaskCompletionSource<bool>();
                var button = new Control();
                form.button217_Click(button, null);
                if (!WorkFlow.Running.Task.Wait(3000)) throw new TimeoutException(stop);
                if (stop == "cancel-still-running") form.manualClearStop.Cancel();
                if (!SpinWait.SpinUntil(() => WorkFlow.Lease.StopRequested, 3000)) throw new TimeoutException(stop);
                var anotherForm = new 手动操作();
                anotherForm.button217_Click(new Control(), null);
                Check(WorkFlow.Acquisitions == 1 && !Rig.Calls.Contains("lease-release") && !button.Enabled &&
                    Rig.Calls.Count(call => call == "pick") == 1 && WorkFlow.Queue.Count == 1,
                    stop + " blocks reentry across forms with old task still running");
                WorkFlow.CanExit.SetResult(true); // Even a late Completed receipt is not success.
                if (!SpinWait.SpinUntil(() => form.manualClearStop == null && MyMessageBox.Prompts != 0, 3000)) throw new TimeoutException(stop);
                Check(button.Enabled && Rig.Calls.Contains("lease-release") && MyMessageBox.LastMessage.Contains("超时或取消"),
                    stop + " only releases after exit, no false success");
            }
        }

        static void Tightening()
        {
            foreach (var fail in new[] { "down", "switch2", "tighten1", "下料锁螺丝右电机3BUSY", "下料锁螺丝左电机4BUSY", "下料锁螺丝左电机4OK", "up",
                "never-start:下料锁螺丝右电机3BUSY", "never-start:下料锁螺丝左电机4BUSY", "stale:下料锁螺丝右电机3OK", "stale:下料锁螺丝左电机4OK",
                "lost:下料锁螺丝右电机3BUSY", "lost:下料锁螺丝左电机4BUSY", "lost-input" })
            {
                Reset(fail);
                var fixture = FrmFixtureInfo.Instance.UnLoadFishBoneInfor[0];
                Check(!fixture.ScrewWorkTighten() && !fixture.GetFishBoneEnable() && Rig.Calls.Contains("up") &&
                    (fail != "down" || !Rig.Calls.Contains("tighten1")) &&
                    (!fail.EndsWith("BUSY") || (Rig.Calls.Contains("下料锁螺丝右电机3OK") && Rig.Calls.Contains("下料锁螺丝左电机4OK"))),
                    "last slot unconfirmed on " + fail);
                Rig.Calls.Clear();
                Rig.Fail = "";
                Check(!fixture.ScrewWorkTighten() && Rig.Calls.Count == 0, "last slot does not replay or report success after " + fail);
            }
            Reset();
            var ok = FrmFixtureInfo.Instance.UnLoadFishBoneInfor[0];
            Check(ok.ScrewWorkTighten() && ok.ScrewType == UcFinshBone.eScrewType.TightenOK && GlobalTool.HardWareCount.UnLoadSrewCount == 1 &&
                string.Join(",", Rig.Calls.Where(c => !c.EndsWith("BUSY") && !c.EndsWith("OK"))) == "dust:False,down,switch1,switch2,tighten1,tighten2,dust:True,up",
                "last slot confirmed without reordering output, motors, waits or cylinder");
        }
    }
}
