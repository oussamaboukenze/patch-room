#!/bin/bash
# Joue toute la formation Linux (solutions des 6 modules + examen) sans Unity : tout doit être validé.
# Lancer depuis la racine du dépôt : bash Tools/tests/run_training_test.sh
set -e
S=Assets/_Project/Scripts/Terminal
OUT=$(mktemp -d)
CSC=$(ls /usr/lib/dotnet/sdk/*/Roslyn/bincore/csc.dll | head -1)
RT=$(dirname $(find /usr/lib/dotnet/shared/Microsoft.NETCore.App -name System.Private.CoreLib.dll | head -1))
dotnet $CSC -nologo -nostdlib -langversion:9 -out:$OUT/t.dll $(ls $RT/System.Private.CoreLib.dll $RT/System.Runtime.dll $RT/System.Linq.dll $RT/System.Collections.dll $RT/System.Console.dll | sed 's/^/-r:/') \
  Tools/tests/TrainingTest.cs $S/LinuxTraining.cs $S/LinuxTrainingCourse.cs $S/IConsoleSession.cs | grep -v warning || true
printf '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' $(basename $RT) > $OUT/t.runtimeconfig.json
dotnet exec $OUT/t.dll
