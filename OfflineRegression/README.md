# Light scene offline regression

This executable reuses `LightSceneManager` and `ILightController` with a recording fake connection; it never opens a serial port. From the repository root, run:

```powershell
dotnet run --project OfflineRegression\LightSceneOfflineRegression.csproj --configuration Release
```

The checks cover sequential multi-channel scenes, shot gating and rollback, shared-controller isolation, same-channel conflicts and lock timeout, missing mappings, one-port initialization, idempotent cleanup, measured readback, offline behavior, and the production capture gate's zero-trigger failure path (26 checks).
