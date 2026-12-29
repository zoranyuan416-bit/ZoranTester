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
    enum MachineRunStatu { Stop, Running, Pause, Alarm, EStop }
    enum UnLoadLoactionType { Waffle_Pack, Fishbone }
    enum AxisNameType { UnLoad_X, UnLoad_Y, UnLoad_θ, UnLoad_Z, Carry_X3, Tool_C_Z, Load_X, Load_Y, Material_Z, BlueTape_θ, Tool_C_θ, Carry_X1, Tool_A_Z,
        Chip_B_X1, Chip_B_Y1, Chip_B_θ1 }
    enum LightControllerName { 上料相机点光源 = 1, 蓝魔条形光源, 下料相机点光源, 收纳光源 }
    enum OutPutNameType { 右平台除尘电磁阀, 左平台除尘电磁阀, Tool_C_Vaccuum, Tool_C_Air, Materiel_B_Vaccuum_1, Meteriel_B_Air_1 }
    enum InPutNameType
    {
        上料锁螺丝右电机1BUSY, 上料锁螺丝左电机2BUSY, 下料锁螺丝右电机3BUSY, 下料锁螺丝左电机4BUSY,
        上料锁螺丝右电机1OK, 上料锁螺丝左电机2OK, 下料锁螺丝右电机3OK, 下料锁螺丝左电机4OK, Tool_C_Sensor, 左平台载台流量表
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
    class Do
    {
        public OutPutNameType DoName;
        public int CardNo = 0, CanNode = 1, OutPutNo = 0;
    }
    static class CanIO
    {
        public static short nmc_read_inbit(ushort card, ushort node, ushort input, ref ushort value) { throw new NotSupportedException(); }
        public static short dmc_read_inbit_append(ushort card, ushort input) { throw new NotSupportedException(); }
        public static short nmc_read_outbit(ushort card, ushort node, ushort output, ref ushort value)
        {
            Rig.FeedbackReads++;
            value = (ushort)(Rig.Fail == "invalid-output-feedback" ? 2 : 0);
            return (short)(Rig.Fail == "lost-output-feedback" ? -1 : 0);
        }
        public static short dmc_read_outbit_append(ushort card, ushort output)
        {
            Rig.FeedbackReads++;
            return (short)(Rig.Fail == "lost-output-feedback" ? -1 : 0);
        }
    }
    partial class Rig : ILightController, ILightControllerConnection
    {
        public static string Fail;
        public static bool UseFeedbackProbe;
        public static int FeedbackReads;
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
        readonly double[] Position = new double[Enum.GetValues(typeof(AxisNameType)).Length];
        public double SevroAllowLosPulse = 0.25;
        public readonly List<Do> OutPutList = Enum.GetValues(typeof(OutPutNameType)).Cast<OutPutNameType>().Select(o => new Do { DoName = o }).ToList();
        public bool GetCurrentPos(int id, ref double actual)
        {
            FeedbackReads++;
            actual = Fail == "nonfinite-feedback" ? Double.NaN : Position[id];
            return Fail != "lost-axis-feedback";
        }
        public readonly HLG2 HLG_LoadSensor = new HLG2(), HLG_UnloadSensor = new HLG2();
        public readonly List<Di> InPutList = Enum.GetValues(typeof(InPutNameType)).Cast<InPutNameType>().Select(i => new Di { DiName = i, InPutNo = (int)i }).ToList();
        readonly Dictionary<int, int> reads = new Dictionary<int, int>();
        public bool GetIOValue(int card, int input, ref bool state)
        {
            if (input == (int)InPutNameType.Tool_C_Sensor || input == (int)InPutNameType.左平台载台流量表)
            {
                FeedbackReads++;
                state = false; // Empty but readable is a valid capability sample.
                return Fail != "lost-input-feedback";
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
            Position[id] = pos;
            return Fail != "move:" + axis && Fail != "move";
        }
        public bool MotionReady(int id, ref bool done) { done = Fail != "notReady"; return Fail != "readAxis"; }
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
    sealed class MultiLanguangeButtonText
    {
        public static readonly MultiLanguangeButtonText Instance = new MultiLanguangeButtonText();
        public const string MBT_Start = nameof(MBT_Start), MBT_Resume = nameof(MBT_Resume), MBT_Pause = nameof(MBT_Pause);
        public string GetBtnText(string label) => label;
    }
    partial class FrmMain
    {
        readonly Control btnStart = new Control();
        public static FrmMain Instance = new FrmMain();
        public Rig ucCTAnalysis1 { get { return GlobalTool.AxisContorl; } }
        public void WorkFlow_TriggerPause(string zh, string en) { }
        internal void PressStartButton(string label)
        {
            btnStart.Text = label;
            btnStart_Click(null, null);
            if (btnStart.Text != label || !btnStart.Enabled) throw new InvalidOperationException("Preflight changed start button state");
        }
    }
    partial class 单元操作
    {
        readonly Control comboBox1 = new Control();
        internal void Attempt(string rank)
        {
            comboBox1.Text = rank;
            button3_Click(null, null);
            if (comboBox1.Text != rank) throw new InvalidOperationException("Changed selected rank on refusal");
        }
    }
    static partial class WorkFlow
    {
        internal sealed class QueuedUnloadSlot
        {
            internal readonly cPartInformation Part;
            internal readonly Guid ReservationId = Guid.NewGuid();
            internal bool DryRun = false, SlotStillOccupied = true;
            internal DateTime PlacedAt = DateTime.Now;
            private readonly int index, slotNo;
            private readonly string sn;
            internal UnloadAccountingContext AccountingContext;
            internal QueuedUnloadSlot(cPartInformation part, Guid operation)
            { Part = part; index = part.Index; slotNo = part.SlotNo; sn = part.SN; AccountingContext = new UnloadAccountingContext(operation); }
            internal bool Matches(cPartInformation part) => ReferenceEquals(part, Part) && part.Index == index && part.SlotNo == slotNo && part.SN == sn;
        }
        static UnloadControl UnloadOwner = new UnloadControl();
        static UnloadStageDecision<cPartInformation, QueuedUnloadSlot> CurrentUnloadStage = new UnloadStageDecision<cPartInformation, QueuedUnloadSlot>();
        static readonly Dictionary<cPartInformation, UnloadControlLease> QueuedUnloadOperations = new Dictionary<cPartInformation, UnloadControlLease>();
        static Queue<cPartInformation> QueuedUnloadParts => Queue;
        static bool unloadPickupUnconfirmed = false;
        internal static UnloadEvidence AccountingEvidence;
        internal static Action AccountingWhileWriting;
        internal static UnloadStagePhase AccountingPhase => CurrentUnloadStage.Phase;
        static T OnUnloadSelectionUi<T>(Func<T> action) => action();
        static bool IsCurrentUnloadSlot(QueuedUnloadSlot slot, bool available) => slot.SlotStillOccupied && !available;
        static UnloadEvidence PersistQueuedUnload(cPartInformation part, QueuedUnloadSlot slot, bool notifyAlarm, Func<bool> accountingStillMatches)
        {
            if (notifyAlarm || !slot.Matches(part)) throw new InvalidOperationException("Unsafe accounting callback");
            if (!accountingStillMatches()) return UnloadEvidence.Unknown;
            Rig.Calls.Add("accounting-write");
            AccountingWhileWriting?.Invoke();
            return AccountingEvidence;
        }
        internal static void ResetAccounting()
        {
            UnloadOwner = new UnloadControl();
            CurrentUnloadStage = new UnloadStageDecision<cPartInformation, QueuedUnloadSlot>();
            QueuedUnloadOperations.Clear();
            AccountingEvidence = UnloadEvidence.Confirmed;
            AccountingWhileWriting = null;
            GlobalTool.LotNo = "simulated-lot";
        }
        internal static void OccupyAccountingOwner() { if (!UnloadOwner.TryEnterAutomatic()) throw new InvalidOperationException(); }
        internal static void LeaveAccountingDispatcherRegistered()
        {
            if (!UnloadOwner.TryEnableDispatch(() => true) || !UnloadOwner.TryRegisterDispatcher(new object())) throw new InvalidOperationException();
            UnloadOwner.PauseDispatch();
        }
        internal static QueuedUnloadSlot StageAccounting(cPartInformation part)
        {
            Queue.Enqueue(part);
            var original = new UnloadControlLease();
            original.Bind(part, part.Index, part.SN, part.SlotNo);
            var destination = new QueuedUnloadSlot(part, original.OperationId);
            original.ReservationId = destination.ReservationId;
            QueuedUnloadOperations.Add(part, original);
            var result = CurrentUnloadStage.Advance(Queue, x => x.Index, _ => destination, (_, __) => UnloadEvidence.Confirmed,
                _ => false, (_, __) => UnloadEvidence.Confirmed, _ => { }, _ => false, _ => UnloadEvidence.Confirmed,
                (_, __) => throw new InvalidOperationException("Setup must stop before any accounting"),
                () => CurrentUnloadStage.Phase == UnloadStagePhase.ReadyToCommit, phase => original.Stage = phase);
            if (result != UnloadStageResult.Stopped || !CurrentUnloadStage.CanCommitOnly) throw new InvalidOperationException("Accounting setup failed");
            return destination;
        }
        public static double UnLoadStageX, UnLoadStageY, UnLoadStageH;
        public static int CurrentLoadRowIndex, CurrentLoadColIndex, CurrentLoadNo;
        public static bool GoToNgBox = true;
        public static readonly Queue<cPartInformation> LeftATestInfor = new Queue<cPartInformation>();
        public static readonly Queue<cPartInformation> Queue = new Queue<cPartInformation>();
        public static cPartInformation GetManualClearCandidate() { return Queue.Count == 0 ? null : Queue.Peek(); }
        public static string GetAutomaticUnloadAdmissionBlock(bool requiresPickup = true) => Rig.UseFeedbackProbe
            ? ProbeAutomaticUnloadAdmissionBlock(requiresPickup) : GlobalTool.GetUnloadVisionBlock(requiresPickup);
        public static string GetManualUnloadAdmissionBlock() => GetAutomaticUnloadAdmissionBlock();
        public static string PickupAlarm;
        private static void PauseQueuedUnload(string reason, string english) { PickupAlarm = reason; }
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
        public static bool TryBindManualClearCandidate(cPartInformation part, UnitUnloadTarget unit, out UnloadControlLease lease, out string error)
        {
            Acquisitions++;
            lease = null;
            error = "candidate refused";
            if (Rig.Fail == "acquire" || Rig.Fail == "candidate-replaced" || !ReferenceEquals(part, LeftATestInfor.Peek())) return false;
            if (unit != null) throw new InvalidOperationException("Clear must use the NG policy, not UnitUnloadTarget");
            Lease = lease = new UnloadControlLease { CanPick = true, ReservationId = Guid.NewGuid() };
            lease.Bind(part, part.Index, part.SN, part.SlotNo);
            return TryCheckUpstreamIdleForManualClear(lease, out _, out error);
        }
        public static bool TryCheckUpstreamIdleForManualClear(UnloadControlLease lease, out UpstreamIdleCheck check, out string error)
        {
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
    static partial class GlobalTool
    {
        public static string LotNo = "simulated-lot", Wafer = "simulated-wafer", TypeString = "simulated-type", SystemFileStarTime = "simulated-start",
            DataSavePathString = "simulated-root", DataSavePathString2 = "simulated-subdir";
        public static readonly object CurrentTestPlanParameter = new object();
        // Existing positive handler cases intentionally simulate qualified inputs.
        // The preflight cases use the real policy and production admission prologues.
        public static string GetUnloadVisionBlock(bool requiresVision = true) =>
            Rig.Fail == "live-vision-unverified" ? ProductionUnloadVisionBlock(requiresVision) : null;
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
        public static long VisionMilliseconds;
        public static UnloadVisionStart BeginDownVision(string operation, int timeout, Func<bool> prepare)
        {
            var peer = new object();
            DownVision.Connected(peer);
            return DownVision.Begin(UnloadVisionKind.Locate, Rig.Fail == "wrong-operation" ? "different" : operation, timeout, (socket, arm) =>
            {
                if (Rig.Fail == "trigger") return UnloadVisionSend.NotSent;
                if (!ReferenceEquals(socket, peer) || !arm()) return UnloadVisionSend.NotSent;
                Rig.Calls.Add("down-inspect");
                OnInspect?.Invoke();
                if (Rig.Fail != "timeout" && Rig.Fail != "cancel-pending")
                    DownVision.Receive(Rig.Fail == "wrong-peer" ? new object() : socket,
                        Rig.Fail == "vision" ? "CNO" : "CYES,1_2_0.25");
                if (Rig.Fail == "timeout" || Rig.Fail == "wrong-peer") VisionMilliseconds += timeout + 1;
                return UnloadVisionSend.Sent;
            }, prepare: prepare, target: Rig.Fail == "wrong-target" ? "other" : "DownCamera");
        }
        public static UnloadVisionStart BeginUnloadVision(UnloadVisionKind kind, UnLoadLoactionType destination, string operation, int timeout, Func<bool> prepare)
        {
            var peer = new object();
            Vision.Connected(peer);
            return Vision.Begin(kind, Rig.Fail == "wrong-operation" ? "different" : operation, timeout, (socket, arm) =>
            {
                if (Rig.Fail == "trigger") return UnloadVisionSend.NotSent;
                if (!ReferenceEquals(socket, peer) || !arm()) return UnloadVisionSend.NotSent;
                Rig.Calls.Add("inspect:" + destination);
                OnInspect?.Invoke();
                if (Rig.Fail == "exception") throw new Exception();
                if (Rig.Fail != "timeout" && Rig.Fail != "cancel-pending")
                    Vision.Receive(Rig.Fail == "wrong-peer" ? new object() : socket, Rig.Fail == "vision" ? "CNO" :
                        Rig.Fail == "nonfinite" ? "CYES,NaN_2_0" : "CYES,1_2_0");
                if (Rig.Fail == "timeout" || Rig.Fail == "wrong-peer") VisionMilliseconds += timeout + 1;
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
            Rig.UseFeedbackProbe = false;
            Rig.FeedbackReads = 0;
            WorkFlow.PickupAlarm = null;
            Rig.Fail = failure;
            MyMessageBox.Prompts = MyMessageBox.RejectAt = 0;
            MyMessageBox.AfterPrompt = GlobalTool.OnInspect = null;
            GlobalTool.VisionMilliseconds = 0;
            GlobalTool.Vision = new UnloadVisionGate(() => GlobalTool.VisionMilliseconds);
            GlobalTool.DownVision = new UnloadVisionGate(() => GlobalTool.VisionMilliseconds);
            GlobalTool.IsAutoRun = GlobalTool.IsDryRunMode = false;
            GlobalTool.RunStatus = MachineRunStatu.Stop;
            Volatile.Write(ref manualClearInProgress, 0);
            WorkFlow.LeftATestInfor.Clear();
            WorkFlow.Queue.Clear();
            WorkFlow.ResetAccounting();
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
                Check(Rig.Calls.Count(c => c.StartsWith("z:")) == 1 && Rig.Calls.Contains(change == "A-to-B" ? "z:49" : "z:40"),
                    "149/197 allow only fresh correct slot once after " + change);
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
        static void Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--accounting-only")
            {
                AccountingOnly();
                Console.WriteLine("Accounting-only checks passed: " + checks);
                return;
            }
            if (args.Length == 1 && args[0] == "--feedback-preflight")
            {
                FeedbackPreflight();
                Console.WriteLine("Feedback preflight checks passed: " + checks);
                return;
            }
            if (args.Length == 1 && args[0] == "--vision-preflight")
            {
                VisionPreflight();
                Console.WriteLine("Vision preflight checks passed: " + checks);
                return;
            }
            if (args.Length == 1 && args[0] == "--direct-z")
            {
                DirectZ();
                Console.WriteLine("Standalone Z checks passed: " + checks);
                return;
            }
            Locate();
            DownCamera();
            VisionPreflight();
            FeedbackPreflight();
            AccountingOnly();
            DirectZ();
            Barcode(true);
            Barcode(false);
            Tightening();
            FixtureFailures();
            ManualHeightDisplay();
            Clear();
            UnboundEntryPoints();
            Console.WriteLine("Manual guards passed: " + checks);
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
                new 单元操作().Attempt(rank);
                Check(Rig.Calls.Count == 0 && WorkFlow.LeftATestInfor.Count == 1 && WorkFlow.Queue.Count == 1 &&
                    ReferenceEquals(WorkFlow.Queue.Peek(), part) && MyMessageBox.LastMessage.Contains(rank) && MyMessageBox.LastMessage.Contains("未执行"),
                    "unbound unit " + rank + " keeps selection and records with zero movement");
            }
        }

        static void VisionPreflight()
        {
            var form = Reset();
            form.button130_Click(null, null).GetAwaiter().GetResult();
            Check(form.manualUnloadLocation != null && form.button197.Enabled, "simulated prior positioning exists");
            var location = form.manualUnloadLocation;
            var queued = new cPartInformation();
            WorkFlow.Queue.Enqueue(queued);
            Rig.Fail = "live-vision-unverified";
            foreach (Func<Task> action in new Func<Task>[] {
                () => form.button97_Click(null, null), () => form.button130_Click(null, null),
                () => form.button134_Click(null, null), () => form.btn_Left_NozzleToPutXPos_Click(null, null),
                () => { form.button197_Click(null, null); return Task.CompletedTask; },
                () => { form.button17_Click(null, null); return Task.CompletedTask; },
                () => { form.button18_Click(null, null); return Task.CompletedTask; } })
            {
                Rig.Calls.Clear();
                action().GetAwaiter().GetResult();
                Check(Rig.Calls.Count == 0 && ReferenceEquals(form.manualUnloadLocation, location) && form.button197.Enabled &&
                    MyMessageBox.LastMessage == UnloadVisionPreflight.MissingAssociation, "manual preflight does not move, send, or mutate the selection");
            }
            var clear = new Control();
            form.button217_Click(clear, null);
            Check(Rig.Calls.Count == 0 && clear.Enabled && WorkFlow.Acquisitions == 0 && WorkFlow.Queue.Count == 1 &&
                ReferenceEquals(WorkFlow.Queue.Peek(), queued), "clear preflight preserves the queue and never acquires a pickup lease");

            // Also cover the newly bound left-carrier pickup path with no queue head.
            form = Reset("live-vision-unverified");
            var left = new cPartInformation();
            WorkFlow.LeftATestInfor.Enqueue(left);
            form.button217_Click(clear, null);
            Check(Rig.Calls.Count == 0 && clear.Enabled && WorkFlow.Acquisitions == 0 && WorkFlow.Queue.Count == 0 &&
                WorkFlow.LeftATestInfor.Count == 1 && ReferenceEquals(WorkFlow.LeftATestInfor.Peek(), left) &&
                GlobalTool.LeftRoationFront.IsInCurrentStation, "preflight keeps the source object on the left carrier without binding or pickup");
            var bound = new UnloadControlLease { CanPick = true, ReservationId = Guid.NewGuid() };
            bound.Bind(left, left.Index, left.SN, left.SlotNo);
            Check(PrepareAndPickManualClear(bound, left, default(CancellationToken)) == UnloadVisionPreflight.MissingAssociation &&
                Rig.Calls.Count == 0 && WorkFlow.Queue.Count == 0 && ReferenceEquals(WorkFlow.LeftATestInfor.Peek(), left),
                "already-bound clear worker still preflights before approach, pickup or enqueue");
            WorkFlow.Queue.Enqueue(queued);

            foreach (string label in new[] { MultiLanguangeButtonText.MBT_Start, MultiLanguangeButtonText.MBT_Resume })
            {
                FrmMain.Instance.PressStartButton(label);
                Check(Rig.Calls.Count == 0 && WorkFlow.Queue.Count == 1 && MyMessageBox.LastMessage == UnloadVisionPreflight.MissingAssociation,
                    "production " + label + " preflight stops before start body");
            }
            Func<bool> prepare = () => { Rig.Calls.Add("prepare"); return true; };
            Check(GlobalTool.ProbeBeginDownVision(prepare: prepare).Status == UnloadVisionStatus.NotSent &&
                GlobalTool.ProbeBeginUnloadVision(UnloadVisionKind.Locate, prepare: prepare).Status == UnloadVisionStatus.NotSent &&
                GlobalTool.ProbeBeginUnloadVision(UnloadVisionKind.PostCapture, prepare: prepare).Status == UnloadVisionStatus.NotSent &&
                Rig.Calls.Count == 0, "both production start prologues refuse before prepare and wire boundaries");

            FrmMain.Instance.PressStartButton(MultiLanguangeButtonText.MBT_Pause);
            Check(Rig.Calls.SequenceEqual(new[] { "start-button-body" }), "pause is not an admission action");
            Rig.Calls.Clear();
            GlobalTool.SysIni.IsDownCameraByPass = false;
            form.btn_Left_NozzleToPutXPos_Click(null, null).GetAwaiter().GetResult();
            Check(Rig.Calls.Contains("move:Carry_X3") && !Rig.Calls.Contains("down-inspect"), "nominal X move without Down remains available");
            Rig.Calls.Clear();
            GlobalTool.IsDryRunMode = true;
            FrmMain.Instance.PressStartButton(MultiLanguangeButtonText.MBT_Start);
            Check(Rig.Calls.SequenceEqual(new[] { "start-button-body" }), "dry-run startup retains its normal admission path");
            GlobalTool.IsDryRunMode = false;
        }

        static void FeedbackPreflight()
        {
            foreach (string failure in new[] { "lost-axis-feedback", "nonfinite-feedback", "lost-input-feedback",
                "missing-source-input", "ambiguous-input", "missing-output", "ambiguous-output", "local-bool-output",
                "lost-output-feedback", "invalid-output-feedback", "invalid-tolerance" })
            {
                var form = Reset(failure);
                // Simulate the remote prerequisite independently of the hardware samples.
                Rig.UseFeedbackProbe = true;
                var hardware = GlobalTool.EquipSetting;
                if (failure == "missing-source-input") hardware.InPutList.RemoveAll(entry => entry.DiName == InPutNameType.左平台载台流量表);
                if (failure == "ambiguous-input") hardware.InPutList.Add(new Di { DiName = InPutNameType.Tool_C_Sensor });
                if (failure == "missing-output") hardware.OutPutList.RemoveAll(entry => entry.DoName == OutPutNameType.Meteriel_B_Air_1);
                if (failure == "ambiguous-output") hardware.OutPutList.Add(new Do { DoName = OutPutNameType.Tool_C_Air });
                if (failure == "local-bool-output") hardware.OutPutList.Find(entry => entry.DoName == OutPutNameType.Tool_C_Vaccuum).CanNode = 0;
                if (failure == "invalid-tolerance") GlobalTool.SysIni.SevroAllowLosPulse = Double.PositiveInfinity;
                var part = new cPartInformation();
                WorkFlow.LeftATestInfor.Enqueue(part);
                var bound = new UnloadControlLease { CanPick = true, ReservationId = Guid.NewGuid() };
                bound.Bind(part, part.Index, part.SN, part.SlotNo);

                string blocked = WorkFlow.ProbeAutomaticUnloadAdmissionBlock();
                Check(blocked != null, "read-only feedback rejects " + failure);
                FrmMain.Instance.PressStartButton(MultiLanguangeButtonText.MBT_Start);
                FrmMain.Instance.PressStartButton(MultiLanguangeButtonText.MBT_Resume);
                var clear = new Control();
                form.button217_Click(clear, null);
                Check(PrepareAndPickManualClear(bound, part, default(CancellationToken)) == blocked &&
                    !WorkFlow.ProbeCanApproachUnloadPickup() && WorkFlow.PickupAlarm == blocked && MyMessageBox.LastMessage == blocked &&
                    Rig.Calls.Count == 0 && clear.Enabled && WorkFlow.Acquisitions == 0 && WorkFlow.Queue.Count == 0 &&
                    ReferenceEquals(WorkFlow.LeftATestInfor.Peek(), part) && GlobalTool.LeftRoationFront.IsInCurrentStation &&
                    bound.Matches(part, part.Index, part.SN, part.SlotNo) && !bound.PickStarted,
                    "no start, output, approach, bind or transfer when feedback is insufficient: " + failure);
            }

            Reset("live-vision-unverified");
            Rig.UseFeedbackProbe = true;
            Check(WorkFlow.ProbeAutomaticUnloadAdmissionBlock() == UnloadVisionPreflight.MissingAssociation && Rig.FeedbackReads == 0,
                "missing remote evidence rejects without probing feedback");

            var nominal = Reset("lost-axis-feedback");
            Rig.UseFeedbackProbe = true;
            FrmMain.Instance.PressStartButton(MultiLanguangeButtonText.MBT_Pause);
            Check(Rig.Calls.SequenceEqual(new[] { "start-button-body" }) && Rig.FeedbackReads == 0,
                "pause does not depend on pickup feedback");
            Rig.Calls.Clear();
            GlobalTool.SysIni.IsDownCameraByPass = false;
            nominal.btn_Left_NozzleToPutXPos_Click(null, null).GetAwaiter().GetResult();
            Check(Rig.Calls.Contains("move:Carry_X3") && Rig.FeedbackReads == 0, "nominal X without Down does not use pickup feedback");
            Rig.Calls.Clear();
            GlobalTool.IsDryRunMode = true;
            FrmMain.Instance.PressStartButton(MultiLanguangeButtonText.MBT_Start);
            Check(Rig.Calls.Count == 0 && Rig.FeedbackReads > 0, "dry-run with physical pickup does not bypass feedback");

            Reset();
            Rig.UseFeedbackProbe = true;
            var extended = GlobalTool.EquipSetting.OutPutList.Find(entry => entry.DoName == OutPutNameType.Tool_C_Air);
            extended.CanNode = 0;
            extended.OutPutNo = 16;
            Check(WorkFlow.ProbeAutomaticUnloadAdmissionBlock() == null && WorkFlow.ProbeCanApproachUnloadPickup() &&
                Rig.FeedbackReads > 0 && Rig.Calls.Count == 0, "readable empty nozzle and OFF outputs prove capability without commanding anything");
        }

        static void AccountingOnly()
        {
            var form = Reset("live-vision-unverified");
            var placed = new cPartInformation();
            WorkFlow.StageAccounting(placed);
            var next = new cPartInformation();
            WorkFlow.Queue.Enqueue(next);
            form.button217_Click(new Control(), null);
            Check(SpinWait.SpinUntil(() => form.manualClearStop == null && Volatile.Read(ref manualClearInProgress) == 0, 3000) &&
                Rig.Calls.SequenceEqual(new[] { "accounting-write" }) && WorkFlow.Queue.Count == 1 &&
                ReferenceEquals(WorkFlow.Queue.Peek(), next) && MyMessageBox.LastMessage.Contains("首次记账完成"),
                "operator accounting-only path commits exactly the placed head; no motion, IO, lease pickup or following item");
            Check(WorkFlow.TryBeginUnloadAccountingOnly() == null && Rig.Calls.Count == 1, "completed accounting cannot be repeated against the next head");

            foreach (var failure in new[] { "missing evidence", "wrong operation", "wrong SN", "wrong index", "changed slot", "changed batch", "owner busy", "dispatcher not exited" })
            {
                form = Reset("live-vision-unverified");
                placed = new cPartInformation();
                var slot = WorkFlow.StageAccounting(placed);
                if (failure == "missing evidence") slot.AccountingContext = null;
                if (failure == "wrong operation") slot.AccountingContext = new WorkFlow.UnloadAccountingContext(Guid.NewGuid());
                if (failure == "wrong SN") placed.SN += "-changed";
                if (failure == "wrong index") placed.Index++;
                if (failure == "changed slot") slot.SlotStillOccupied = false;
                if (failure == "changed batch") GlobalTool.LotNo += "-changed";
                if (failure == "owner busy") WorkFlow.OccupyAccountingOwner();
                if (failure == "dispatcher not exited") WorkFlow.LeaveAccountingDispatcherRegistered();
                form.button217_Click(new Control(), null);
                Check(SpinWait.SpinUntil(() => Volatile.Read(ref manualClearInProgress) == 0, 3000) && Rig.Calls.Count == 0 &&
                    WorkFlow.Queue.Count == 1 && ReferenceEquals(WorkFlow.Queue.Peek(), placed) &&
                    MyMessageBox.LastMessage.Contains("勿重试"), "operator retains without motion or write: " + failure);
            }

            foreach (var failure in new[] { "partial or unknown", "definite refusal", "exception", "identity changed during receipt", "concurrent entry" })
            {
                Reset("live-vision-unverified");
                placed = new cPartInformation();
                WorkFlow.StageAccounting(placed);
                WorkFlow.AccountingEvidence = failure == "definite refusal" ? UnloadEvidence.Refused : UnloadEvidence.Unknown;
                if (failure == "exception") WorkFlow.AccountingWhileWriting = () => throw new InvalidOperationException("provider error");
                if (failure == "identity changed during receipt")
                {
                    WorkFlow.AccountingEvidence = UnloadEvidence.Confirmed;
                    WorkFlow.AccountingWhileWriting = () => placed.SN += "-changed";
                }
                if (failure == "concurrent entry") WorkFlow.AccountingWhileWriting = () => WorkFlow.TryBeginUnloadAccountingOnly().GetAwaiter().GetResult();
                var result = WorkFlow.TryBeginUnloadAccountingOnly().GetAwaiter().GetResult();
                Check(result.Contains("勿重试") && WorkFlow.AccountingPhase == UnloadStagePhase.CommitPending &&
                    Rig.Calls.SequenceEqual(new[] { "accounting-write" }) && WorkFlow.Queue.Count == 1 && ReferenceEquals(WorkFlow.Queue.Peek(), placed),
                    "unconfirmed accounting retains the part and latches the first attempt: " + failure);
                WorkFlow.TryBeginUnloadAccountingOnly().GetAwaiter().GetResult();
                Check(Rig.Calls.Count == 1 && WorkFlow.Queue.Count == 1, "no second write or dequeue: " + failure);
            }
        }

        static void DirectZ()
        {
            var failures = new System.Collections.Generic.List<string>();
            foreach (var scenario in new[] { "no reply", "cached height", "unverified pose", "repeat", "prior diagnostic only" })
            {
                var form = Reset(scenario == "unverified pose" ? "unverified-down-pose" : "");
                if (scenario == "unverified pose")
                    Check(!ProductionDownPoseWithoutVerifiedConfiguration(), "production Down pose is unverified");
                if (scenario == "prior diagnostic only")
                {
                    form.button130_Click(null, null).GetAwaiter().GetResult();
                    Check(form.button197.Enabled, "diagnostic selection alone is not an execution lease");
                }
                WorkFlow.UnLoadStageH = scenario == "cached height" || scenario == "prior diagnostic only" ? 123 : 40;
                Rig.Calls.Clear();
                int promptsBefore = MyMessageBox.Prompts;
                int clicks = scenario == "repeat" ? 2 : 1;
                for (int i = 0; i < clicks; i++) form.btn_Left_NozzleToPutZPos_Click(null, null);
                string description = "standalone Z / " + scenario + " / calls=" + Rig.Calls.Count + " [" + string.Join(", ", Rig.Calls) + "]";
                if (!form.button197.Enabled && Rig.Calls.Count == 0 && MyMessageBox.Prompts == promptsBefore + clicks &&
                    MyMessageBox.LastMessage.Contains("逐次执行授权")) Check(true, description);
                else failures.Add(description);
            }
            Check(failures.Count == 0, string.Join(Environment.NewLine, failures));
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
