#!/bin/bash
# Joue toute la formation Linux (solutions des 6 modules + examen) sans Unity : tout doit être validé.
# Lancer depuis la racine du dépôt : bash Tools/tests/run_training_test.sh
set -eu
out=$(mktemp -d)
trap 'rm -r -- "$out"' EXIT
terminal=Assets/_Project/Scripts/Terminal
cp Tools/tests/TrainingTest.cs "$terminal/LinuxTraining.cs" "$terminal/LinuxTrainingCourse.cs" "$terminal/IConsoleSession.cs" "$out/"
cp "$terminal/TerminalShell.cs" "$terminal/VirtualMachine.cs" Assets/_Project/Scripts/Missions/{Mission,MissionData,MissionGenerator,MissionGuide}.cs "$out/"
cat > "$out/TrainingTest.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
  </PropertyGroup>
</Project>
EOF
dotnet run --project "$out/TrainingTest.csproj"
