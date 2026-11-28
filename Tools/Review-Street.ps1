param([Parameter(Mandatory)][ValidateRange(1,7)][int]$Step)
$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$version = ((Get-Content "$project/ProjectSettings/ProjectVersion.txt")[0] -split ' ')[1]
$unity = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Unity.exe"
$arguments = @('-batchmode','-quit','-force-d3d11','-projectPath', ('"' + $project + '"'),
    '-executeMethod','PatchRoom.EditorTools.StreetReview.BuildAndCapture',
    '-reviewName',"step-$Step",'-logFile',('"' + "$project/Logs/step-$Step.log" + '"'))
$process = Start-Process $unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
$process.WaitForExit()
exit $process.ExitCode
