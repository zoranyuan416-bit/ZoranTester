using System;
using System.Collections.Generic;

namespace Smart_Die_Test.Hardware.Composition
{
    public interface ILightCaptureClock
    {
        void Delay(int milliseconds);
    }

    internal sealed class ThreadLightCaptureClock : ILightCaptureClock
    {
        public void Delay(int milliseconds)
        {
            System.Threading.Thread.Sleep(milliseconds);
        }
    }

    /// <summary>
    /// Opens the complete light scene before a camera command is sent.  A
    /// successful command intentionally keeps the scene on; the caller owns
    /// the exposure lifetime and may close it after the real completion event.
    /// </summary>
    public sealed class LightCaptureGate
    {
        private readonly LightSceneManager _sceneManager;
        private readonly int _stabilizationMilliseconds;
        private readonly ILightCaptureClock _clock;

        public LightCaptureGate(LightSceneManager sceneManager, int stabilizationMilliseconds = 20, ILightCaptureClock clock = null)
        {
            if (sceneManager == null) throw new ArgumentNullException("sceneManager");
            _sceneManager = sceneManager;
            _stabilizationMilliseconds = stabilizationMilliseconds < 0 ? 0 : stabilizationMilliseconds;
            _clock = clock ?? new ThreadLightCaptureClock();
        }

        public bool TryTrigger(string sceneName, IEnumerable<LightSceneRequest> requests, Action trigger, out LightSceneStatus status)
        {
            if (trigger == null)
            {
                status = LightSceneStatus.InvalidRequest;
                return false;
            }

            if (!_sceneManager.TryBeginCapture())
            {
                status = LightSceneStatus.OperationFailed;
                return false;
            }

            LightSceneOperation operation = null;
            bool leaseReleased = false;
            try
            {
                operation = _sceneManager.TryOpenCaptureScene(sceneName, requests);
                status = operation.Status;
                if (!operation.Succeeded)
                    return false;
                if (_stabilizationMilliseconds > 0)
                    _clock.Delay(_stabilizationMilliseconds);
                trigger();
                if (operation.Lease != null)
                    operation.Lease.PromotePersistent();
                return true;
            }
            catch
            {
                // The camera was not accepted by the caller; release only
                // channels this operation newly opened.
                if (operation != null && operation.Lease != null)
                {
                    operation.Lease.Dispose();
                    leaseReleased = true;
                }
                status = LightSceneStatus.OperationFailed;
                return false;
            }
            finally
            {
                if (operation != null && operation.Succeeded && !leaseReleased)
                    _sceneManager.ClearCaptureActive(operation.Lease);
                _sceneManager.EndCapture();
            }
        }
    }
}
