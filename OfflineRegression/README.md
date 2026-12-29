# Light scene offline regression

This executable reuses `LightSceneManager` and `ILightController` with a recording fake connection; it never opens a serial port. From the repository root, run:

```powershell
dotnet run --project OfflineRegression\LightSceneOfflineRegression.csproj --configuration Release
```

The checks cover sequential multi-channel scenes, shot gating and rollback, shared-controller isolation, same-channel conflicts and lock timeout, missing mappings, one-port initialization, idempotent cleanup, measured readback, offline behavior, production capture gate zero-trigger failure, post-write stabilization ordering, prior-brightness restoration, unavailable failed-rollback state with explicit fresh-write recovery, both same-value lease release orders, repeated persistent prelight without hold leaks, shutdown-vs-in-progress capture serialization, and the production unload-stage reserve/account/place/post-capture decision path (48 checks plus 19 shared-light fault checks).

The contention tests block a fake read on a different channel of the same physical port. With production code at `3b84646`, both capture outcomes left scanning at `ChannelConflict` after unlock, and both partial-release cases left channel 3 on until another `Dispose` erroneously closed the new channel 1 owner. The tests now require automatic cleanup on unlock, exactly one close of channel 3, and no change to the new same-name or foreign owner. Additional checks cover a queued stale generation, an explicitly consumed hold in the same generation, the surviving capture reservation, driver close failure with `LastCleanupFailure` and `Unknown` ownership, and shutdown while a port is contended.

Barcode regressions verify that an idle persistent light may be dimmed to zero, cancellation restores its prior brightness and owner without a close, and a duplicate release leaves it alone. Restoration failure retains `Unknown` ownership and an observable failure; port contention defers restoration until unlock without a second `Dispose`. Active capture remains ineligible for dimming.
