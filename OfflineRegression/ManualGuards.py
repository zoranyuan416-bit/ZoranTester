"""Run with `python OfflineRegression/ManualGuards.py` (Windows, VS Roslyn).

Compile the actual event handlers and their helpers, without constructing a form,
loading the machine application, or linking any device DLLs.
"""
import os
from pathlib import Path
import re
import subprocess
import sys
import tempfile


tests = Path(__file__).resolve().parent
app = tests.parent / 'Smart_Die_Test'
manual = (app / 'ManualForm/手动操作.cs').read_text(encoding='utf-8-sig')
fixture = (app / 'UCContorls/UcFinshBone.cs').read_text(encoding='utf-8-sig')
unit = (app / 'ManualForm/单元操作.cs').read_text(encoding='utf-8-sig')
main = (app / 'SubForm/FrmMain.cs').read_text(encoding='utf-8-sig')
global_tool = (app / 'GlobalTool.cs').read_text(encoding='utf-8-sig')
workflow = (app / 'WorkFlow.cs').read_text(encoding='utf-8-sig')
designer = (app / 'ManualForm/手动操作.Designer.cs').read_text(encoding='utf-8-sig')
if 'this.btn_Left_NozzleToPutZPos.Click += new System.EventHandler(this.btn_Left_NozzleToPutZPos_Click);' not in designer:
    raise ValueError('Update the regression to extract the Designer-bound standalone Z handler')
if sys.argv[1:] not in ([], ['--direct-z'], ['--vision-preflight'], ['--feedback-preflight'], ['--accounting-only']):
    raise SystemExit('Usage: python OfflineRegression/ManualGuards.py [--direct-z | --vision-preflight | --feedback-preflight | --accounting-only]')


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
        'btn_Left_NozzleToPutZPos_Click', 'ReportUnloadVisionBlock',
        'button_ExecuteLoadLaser_Click', 'button_ExecuteUnLoadLaser_Click', 'ShowManualFixtureHeight',
        'GetManualUnloadLocation', 'GetManualUnloadSlot', 'button197_Click',
        'button203_Click', 'button198_Click', 'button50_Click', '手动操作_Deactivate',
        'nud_UnLoadTypeNo_ValueChanged')),
    section(manual, 'private sealed class ManualUnloadLocation', 'private static bool ConfirmManualUnloadPosition('),
    method(manual, 'ConfirmManualUnloadPosition').replace('ConfirmManualUnloadPosition', 'ProductionFeedbackWithoutVerifiedConfiguration'),
    method(manual, 'ConfirmManualDownCameraPose').replace('ConfirmManualDownCameraPose', 'ProductionDownPoseWithoutVerifiedConfiguration'),
    method(manual, 'button17_Click').split('            if (GlobalTool.IsLoadProductConfig', 1)[0]
        + '            Rig.Calls.Add("legacy-unload-body");\n        }',
    method(manual, 'button18_Click').split('            button18.Enabled = false;', 1)[0]
        + '            Rig.Calls.Add("semi-auto-body");\n        }',
    method(manual, 'button149_Click').split('            return;\n', 1)[0] + '        }',
    section(manual, 'private UcFinshBone pendingScanFixture;', 'private void button172_Click('),
    section(manual, 'private static int manualClearInProgress;', '#endregion'),
    '} partial class FrmMain {',
    method(main, 'btnStart_Click').split('            new Task(', 1)[0]
        .replace('async void', 'void') + '            Rig.Calls.Add("start-button-body");\n        }',
    '} static partial class GlobalTool {',
    section(global_tool, 'internal static string GetUnloadVisionBlock(', 'public static Hardware.Composition.UnloadVisionStart BeginUnloadVision(')
        .replace('GetUnloadVisionBlock(', 'ProductionUnloadVisionBlock('),
    section(global_tool, 'public static Hardware.Composition.UnloadVisionStart BeginUnloadVision(', '    var locationType =')
        .replace('BeginUnloadVision(', 'ProbeBeginUnloadVision(')
        + '            prepare?.Invoke();\n            Rig.Calls.Add("unload-send-boundary");\n            return new UnloadVisionStart(UnloadVisionStatus.Success);\n        }',
    section(global_tool, 'public static Hardware.Composition.UnloadVisionStart BeginDownVision(', '    // The existing down-camera trigger')
        .replace('BeginDownVision(', 'ProbeBeginDownVision(')
        + '            prepare?.Invoke();\n            Rig.Calls.Add("down-send-boundary");\n            return new UnloadVisionStart(UnloadVisionStatus.Success);\n        }',
    '} static partial class WorkFlow {',
    section(workflow, 'internal static string GetAutomaticUnloadAdmissionBlock(', 'private static string ReadUnloadFeedbackBlock(')
        .replace('GetAutomaticUnloadAdmissionBlock(', 'ProbeAutomaticUnloadAdmissionBlock('),
    *(method(workflow, name) for name in ('ReadUnloadFeedbackBlock', 'HasStrictUnloadInputReadback', 'HasStrictUnloadOutputReadback', 'ReadQueuedUnloadInput')),
    method(workflow, 'CanApproachUnloadPickup').replace('private static bool CanApproachUnloadPickup', 'internal static bool ProbeCanApproachUnloadPickup'),
    method(workflow, 'TryBeginUnloadAccountingOnly'),
    method(workflow, 'EndAccountingLease'),
    section(workflow, 'private static bool AccountingMachineStopped()', 'private static void EndAccountingLease('),
    section(workflow, 'private sealed class UnloadAccountingContext', 'private static List<FixtureDieInfor> GetQueuedUnloadSlots(')
        .replace('private sealed class UnloadAccountingContext', 'internal sealed class UnloadAccountingContext'),
    '} partial class 单元操作 {', method(unit, 'button3_Click'),
    '} partial class UcFinshBone {',
    section(fixture, 'private IDisposable _barcodeLightLease;', 'public bool ScanFishBoneBarcode('),
    *(method(fixture, name) for name in ('GetFishBoneEnable', 'SetFishBoneStatus', 'ScrewWorkTighten', 'WaitForTightening',
        'WaitForScrewIdle', 'ReadScrewInput', 'GoToScrewWorkPos', 'MoveLaserToBase', 'MoveLaserToLeft', 'MoveLaserToRight', 'ExecuteLaser', 'IsValidHeight')),
    re.search(r'^        public enum eScrewType\n        \{.*?^        \}', fixture, re.M | re.S)[0],
    re.search(r'^        public enum eMeasFishBoneHeightType\n        \{.*?^        \}', fixture, re.M | re.S)[0],
    '} partial class Rig { internal double ' + ','.join(sorted(set(re.findall(r'\bGlobalTool\.(?:Load|UnLoad)FishBoneParam\.(Laser\w+|\w+ScrewPos)\b', fixture)))) + '; } }'
]

vs = Path(os.environ['ProgramFiles']) / 'Microsoft Visual Studio'
compiler = next(vs.glob('*/*/MSBuild/Current/Bin/Roslyn/csc.exe'))
temp = Path(tempfile.gettempdir())
with tempfile.TemporaryDirectory(dir=temp / 'opencode' if (temp / 'opencode').is_dir() else temp) as tmp:
    root = Path(tmp)
    (root / 'Production.cs').write_text('\n'.join(parts), encoding='utf-8-sig')
    subprocess.run([
        compiler, '/nologo', '/langversion:7.3', '/codepage:65001', '/out:ManualGuards.exe',
        '/r:System.Drawing.dll', 'Production.cs', tests / 'ManualGuards.cs',
        app / 'Hardware/Composition/UnloadStageDecision.cs', app / 'Hardware/Composition/UnloadVisionGate.cs',
        app / '其他仪表通讯/ILightController.cs', app / 'Hardware/Composition/LightSceneManager.cs',
    ], cwd=root, env=dict(os.environ, LIB=''), check=True)
    subprocess.run([root / 'ManualGuards.exe', *sys.argv[1:]], cwd=root, timeout=30, check=True)
