using System;

namespace Smart_Die_Test.Hardware.Composition
{
    public enum UnloadStagePhase
    {
        Empty,
        Reserved,
        Accounted,
        PlacementPending,
        Placed,
        PostCapturePending,
        Completed,
        Halted
    }

    /// <summary>
    /// Small production stage guard for one in-flight item. It deliberately
    /// does not infer a physical placement signal; callers must confirm it.
    /// </summary>
    public sealed class UnloadStageDecision
    {
        public int ItemIndex { get; private set; } = -1;
        public int FixtureIndex { get; private set; } = -1;
        public int Row { get; private set; } = -1;
        public int Column { get; private set; } = -1;
        public UnloadStagePhase Phase { get; private set; }

        public bool Begin(int itemIndex, int fixtureIndex, int row, int column)
        {
            if (Phase == UnloadStagePhase.Halted)
                return false;
            if (Phase != UnloadStagePhase.Empty && ItemIndex != itemIndex)
                return false;
            if (Phase == UnloadStagePhase.Empty)
            {
                ItemIndex = itemIndex;
                FixtureIndex = fixtureIndex;
                Row = row;
                Column = column;
                Phase = UnloadStagePhase.Reserved;
            }
            return true;
        }

        public bool MarkAccounted()
        {
            if (Phase != UnloadStagePhase.Reserved) return false;
            Phase = UnloadStagePhase.Accounted;
            return true;
        }

        public bool BeginPlacement()
        {
            if (Phase != UnloadStagePhase.Accounted) return false;
            Phase = UnloadStagePhase.PlacementPending;
            return true;
        }

        public bool ConfirmPhysicalPlacement(bool residualDetected)
        {
            if (Phase != UnloadStagePhase.PlacementPending) return false;
            if (residualDetected)
            {
                Phase = UnloadStagePhase.Halted;
                return false;
            }
            Phase = UnloadStagePhase.Placed;
            return true;
        }

        public bool CanDequeue { get { return Phase == UnloadStagePhase.Placed; } }

        public bool BeginPostCapture()
        {
            if (Phase != UnloadStagePhase.Placed) return false;
            Phase = UnloadStagePhase.PostCapturePending;
            return true;
        }

        public bool CompletePostCapture()
        {
            if (Phase != UnloadStagePhase.PostCapturePending) return false;
            Phase = UnloadStagePhase.Completed;
            return true;
        }

        public void Fail()
        {
            if (Phase != UnloadStagePhase.Completed)
                Phase = UnloadStagePhase.Halted;
        }

        public void Reset()
        {
            ItemIndex = -1;
            FixtureIndex = -1;
            Row = -1;
            Column = -1;
            Phase = UnloadStagePhase.Empty;
        }
    }
}
