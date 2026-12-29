using System;
using System.Collections.Generic;

namespace Smart_Die_Test.Hardware.Composition
{
    internal enum UnloadStagePhase
    {
        Empty,
        Reserved,
        PlacementPending,
        SlotUpdatePending,
        PostCapturePending,
        FixtureServicePending,
        CommitPending,
        Halted
    }

    internal enum UnloadStageResult
    {
        Completed,
        EmptyQueue,
        HeadMismatch,
        NoSlot,
        PrepareFailed,
        ResidualDetected,
        PostCaptureFailed,
        FixtureServiceFailed,
        UnsafeToRetry
    }

    /// <summary>Executes one unload against the real FIFO; hardware is supplied by the caller.</summary>
    internal sealed class UnloadStageDecision<TItem, TSlot> where TItem : class where TSlot : class
    {
        private TItem item;
        private TSlot slot;
        private int itemIndex;
        public UnloadStagePhase Phase { get; private set; }

        private void Begin(TItem head, int index, TSlot selected)
        {
            item = head;
            itemIndex = index;
            slot = selected;
            Phase = UnloadStagePhase.Reserved;
        }

        private bool IsSameHead(Queue<TItem> queue, Func<TItem, int> getIndex)
        {
            return queue.Count != 0 && ReferenceEquals(queue.Peek(), item) && getIndex(item) == itemIndex;
        }

        // The station serializes calls. Reversible preparation can retry on the same slot;
        // once the release/commit callbacks have started, an exception is ambiguous and must not replay.
        public UnloadStageResult Advance(Queue<TItem> queue, Func<TItem, int> getIndex,
            Func<TItem, TSlot> selectSlot, Func<TItem, TSlot, bool> prepare,
            Func<TSlot, bool> releaseAndCheckResidual, Func<TItem, TSlot, bool> postCapture,
            Action<TSlot> markOccupied, Func<TSlot, bool> serviceFixture, Action<TItem, TSlot> commit)
        {
            if (Phase == UnloadStagePhase.Halted || Phase == UnloadStagePhase.PlacementPending ||
                Phase == UnloadStagePhase.SlotUpdatePending || Phase == UnloadStagePhase.CommitPending)
                return UnloadStageResult.UnsafeToRetry;

            if (Phase == UnloadStagePhase.Empty)
            {
                if (queue.Count == 0) return UnloadStageResult.EmptyQueue;
                TItem head = queue.Peek();
                int index = getIndex(head);
                TSlot selected = selectSlot(head);
                if (selected == null) return UnloadStageResult.NoSlot;
                Begin(head, index, selected);
            }

            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;

            if (Phase == UnloadStagePhase.Reserved)
            {
                if (!prepare(item, slot)) return UnloadStageResult.PrepareFailed;
                if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
                Phase = UnloadStagePhase.PlacementPending;
                if (releaseAndCheckResidual(slot))
                {
                    Phase = UnloadStagePhase.Halted;
                    return UnloadStageResult.ResidualDetected;
                }
                if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
                Phase = UnloadStagePhase.SlotUpdatePending;
                markOccupied(slot);
                Phase = UnloadStagePhase.PostCapturePending;
            }

            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            if (Phase == UnloadStagePhase.PostCapturePending)
            {
                if (!postCapture(item, slot)) return UnloadStageResult.PostCaptureFailed;
                Phase = UnloadStagePhase.FixtureServicePending;
            }

            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            if (!serviceFixture(slot)) return UnloadStageResult.FixtureServiceFailed;
            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;

            Phase = UnloadStagePhase.CommitPending;
            commit(item, slot);
            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            queue.Dequeue();
            item = null;
            slot = null;
            Phase = UnloadStagePhase.Empty;
            return UnloadStageResult.Completed;
        }
    }
}
