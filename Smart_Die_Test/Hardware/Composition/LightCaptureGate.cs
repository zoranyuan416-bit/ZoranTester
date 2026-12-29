using System;
using System.Collections.Generic;

namespace Smart_Die_Test.Hardware.Composition
{
    /// <summary>
    /// Opens the complete light scene before a camera command is sent.  A
    /// successful command intentionally keeps the scene on; the caller owns
    /// the exposure lifetime and may close it after the real completion event.
    /// </summary>
    public sealed class LightCaptureGate
    {
        private readonly LightSceneManager _sceneManager;

        public LightCaptureGate(LightSceneManager sceneManager)
        {
            if (sceneManager == null) throw new ArgumentNullException("sceneManager");
            _sceneManager = sceneManager;
        }

        public bool TryTrigger(string sceneName, IEnumerable<LightSceneRequest> requests, Action trigger, out LightSceneStatus status)
        {
            if (trigger == null)
            {
                status = LightSceneStatus.InvalidRequest;
                return false;
            }

            LightSceneOperation operation = _sceneManager.TryOpenScene(sceneName, requests);
            status = operation.Status;
            if (!operation.Succeeded)
                return false;

            try
            {
                trigger();
                return true;
            }
            catch
            {
                // The camera was not accepted by the caller; release only
                // channels this operation newly opened.
                if (operation.Lease != null)
                    operation.Lease.Dispose();
                status = LightSceneStatus.OperationFailed;
                return false;
            }
        }
    }
}
