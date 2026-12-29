# Light scene offline regression

This executable reuses `LightSceneManager` and `ILightController` with a recording fake connection; it never opens a serial port. From the repository root, run:

```powershell
dotnet run --project OfflineRegression\LightSceneOfflineRegression.csproj --configuration Release
```

The checks cover sequential multi-channel scenes, shot gating and rollback, shared-controller isolation, same-channel conflicts and lock timeout, missing mappings, one-port initialization, idempotent cleanup, measured readback, offline behavior, production capture gate zero-trigger failure, post-write stabilization ordering, prior-brightness restoration, unavailable failed-rollback state with explicit fresh-write recovery, both same-value lease release orders, repeated persistent prelight without hold leaks, shutdown-vs-in-progress capture serialization, the production unload-stage reserve/account/place/post-capture decision path, and exception interleaving with a second active capture holder (48 checks plus 7 shared-light fault checks).
