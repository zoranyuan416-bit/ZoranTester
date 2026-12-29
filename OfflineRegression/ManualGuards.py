"""Run with `python OfflineRegression/ManualGuards.py` (Windows, VS Roslyn).

Compile the actual event handlers and their helpers, without constructing a form,
loading the machine application, or linking any device DLLs.
"""
import os
from pathlib import Path
import re
import subprocess
import tempfile


tests = Path(__file__).resolve().parent
app = tests.parent / 'Smart_Die_Test'
manual = (app / 'ManualForm/手动操作.cs').read_text(encoding='utf-8-sig')
fixture = (app / 'UCContorls/UcFinshBone.cs').read_text(encoding='utf-8-sig')
unit = (app / 'ManualForm/单元操作.cs').read_text(encoding='utf-8-sig')
unload_revision = 'f455ea9915a93e05c3cc6642a72ea2f9595ee58d'


def production(path):
    return subprocess.check_output(['git', 'show', f'{unload_revision}:Smart_Die_Test/{path}'], cwd=tests.parent)


workflow = production('WorkFlow.cs').decode('utf-8-sig').replace('\r\n', '\n')


def method(source, name):
    # A member starts and ends at indentation 8 in these two partial classes.
    hits = re.findall(r'^        (?:public|internal|private) [^\n]*?\b' + re.escape(name) +
                      r'\([^\n]*\)\n        \{\n.*?^        \}', source, re.M | re.S)
    if len(hits) != 1:
        raise ValueError('Expected one production method: ' + name)
    return hits[0]


def section(source, start, stop):
    begin = source.index('        ' + start)
    return source[begin:source.index('        ' + stop, begin)]


parts = [
    'using System; using System.Collections.Generic; using System.Drawing; using System.Linq; using System.Threading; using System.Threading.Tasks; using Smart_Die_Test.Hardware.Composition;',
    'namespace Smart_Die_Test { partial class 手动操作 {',
    *(method(manual, name).replace('async void', 'async Task') for name in (
        'button130_Click', 'TryLocateManualUnload', 'button134_Click', 'MoveManualUnloadStage',
        'MayLocateManualUnload', 'IsFiniteManualUnloadPosition',
        'button97_Click', 'MayReadManualDownVision', 'ReadManualDownVision', 'btn_Left_NozzleToPutXPos_Click',
        'btn_Left_NozzleToPutZPos_Click',
        'button_ExecuteLoadLaser_Click', 'button_ExecuteUnLoadLaser_Click', 'ShowManualFixtureHeight',
        'GetManualUnloadLocation', 'GetManualUnloadSlot', 'button197_Click',
        'button203_Click', 'button198_Click', 'button50_Click', '手动操作_Deactivate',
        'nud_UnLoadTypeNo_ValueChanged')),
    section(manual, 'private sealed class ManualUnloadLocation', 'private static bool ConfirmManualUnloadPosition('),
    method(manual, 'ConfirmManualUnloadPosition').replace('ConfirmManualUnloadPosition', 'ProductionFeedbackWithoutVerifiedConfiguration'),
    method(manual, 'ConfirmManualDownCameraPose').replace('ConfirmManualDownCameraPose', 'ProductionDownPoseWithoutVerifiedConfiguration'),
    method(manual, 'button149_Click').split('            return;\n', 1)[0] + '        }',
    section(manual, 'private UcFinshBone pendingScanFixture;', 'private void button172_Click('),
    section(manual, 'private static int manualClearInProgress;', '#endregion'),
    '} partial class 单元操作 {', section(unit, 'public 单元操作()', 'private static 单元操作 _instance;'),
    section(unit, 'private long unitSelectionRevision', '/// <summary>').replace('async void button3_Click', 'async Task button3_Click'),
    '} partial class UcFinshBone {',
    section(fixture, 'private IDisposable _barcodeLightLease;', 'public bool ScanFishBoneBarcode('),
    *(method(fixture, name) for name in ('GetFishBoneEnable', 'SetFishBoneStatus', 'ScrewWorkTighten', 'WaitForTightening',
        'WaitForScrewIdle', 'ReadScrewInput', 'GoToScrewWorkPos', 'MoveLaserToBase', 'MoveLaserToLeft', 'MoveLaserToRight', 'ExecuteLaser', 'IsValidHeight')),
    re.search(r'^        public enum eScrewType\n        \{.*?^        \}', fixture, re.M | re.S)[0],
    re.search(r'^        public enum eMeasFishBoneHeightType\n        \{.*?^        \}', fixture, re.M | re.S)[0],
    '} partial class Rig { internal double ' + ','.join(sorted(set(re.findall(r'\bGlobalTool\.(?:Load|UnLoad)FishBoneParam\.(Laser\w+|\w+ScrewPos)\b', fixture)))) + '; }',
    'static partial class WorkFlow {',
    section(workflow, 'private sealed class QueuedUnloadSlot', 'private static bool UnloadMayContinue()'),
    section(workflow, 'internal static bool TryBindManualClearCandidate(', 'internal static bool TryAcquireUnitUnload(').replace('TryBindManualClearCandidate', 'RealBind'),
    method(workflow, 'InvalidateUnitUnloadSelection').replace('InvalidateUnitUnloadSelection', 'RealInvalidate'),
    section(workflow, 'private static QueuedUnloadSlot SelectFirstUnloadSlot(', 'private static bool WaitForUnloadMotion('),
    section(workflow, 'private static bool ValidateUnloadMotionIdentity(', 'private static string UnloadVisionOperation('),
    section(workflow, 'private static QueuedUnloadSlot FindExecutionSlot(', 'private static bool ReadQueuedUnloadNozzleSensor()'),
    section(workflow, 'private static bool ReadQueuedUnloadNozzleSensor()', 'private static bool WriteVerifiedUnloadOutput('),
    section(workflow, 'internal static bool TryCheckUpstreamIdleForManualClear(', 'internal static bool TryAcquireStartupUnloadClear(').replace('TryCheckUpstreamIdleForManualClear', 'RealUpstreamCheck'),
    method(workflow, 'ReadQueuedUnloadInput'),
    '} }',
]

vs = Path(os.environ['ProgramFiles']) / 'Microsoft Visual Studio'
compiler = next(vs.glob('*/*/MSBuild/Current/Bin/Roslyn/csc.exe'))
temp = Path(tempfile.gettempdir())
with tempfile.TemporaryDirectory(dir=temp / 'opencode' if (temp / 'opencode').is_dir() else temp) as tmp:
    root = Path(tmp)
    (root / 'Production.cs').write_text('\n'.join(parts), encoding='utf-8-sig')
    (root / 'UnloadStageDecision.cs').write_bytes(production('Hardware/Composition/UnloadStageDecision.cs'))
    (root / 'UnloadVisionGate.cs').write_bytes(subprocess.check_output([
        'git', 'show', '0382200b63ec700c69d2604368a8f6ca2004a5b2:Smart_Die_Test/Hardware/Composition/UnloadVisionGate.cs',
    ], cwd=tests.parent))
    subprocess.run([
        compiler, '/nologo', '/langversion:7.3', '/codepage:65001', '/out:ManualGuards.exe',
        '/r:System.Drawing.dll', 'Production.cs', 'UnloadStageDecision.cs', 'UnloadVisionGate.cs', tests / 'ManualGuards.cs',
        app / '其他仪表通讯/ILightController.cs', app / 'Hardware/Composition/LightSceneManager.cs',
    ], cwd=root, env=dict(os.environ, LIB=''), check=True)
    subprocess.run([root / 'ManualGuards.exe'], cwd=root, timeout=30, check=True)
