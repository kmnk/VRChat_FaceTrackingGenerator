#!/usr/bin/env bash
# Tests of the skill tool's rules outside Unity (Rules.Decide: what `write` does with the avatar table's prefab and mesh).
#
# Usage:
#   scripts/test-skill.sh <project>
#
#   <project>  Unity project with the generator (its .agents/skills/face-tracking-setup/tool/Rules.cs is compiled)
#
# Compiles Rules.cs and tests/skill/*.cs with the mono and csc that come with Unity and runs the cases.
# Success: exit 0 and "skill: cases=<n> failed=0".
#
# Environment: UNITY_APP (default: Unity 2022.3.22f1 from Unity Hub on macOS).
set -eu
if [ $# -lt 1 ]; then
  awk 'NR > 1 && /^#/ { sub(/^# ?/, ""); print; next } NR > 1 { exit }' "$0"
  exit 2
fi
project=$1
here=$(cd "$(dirname "$0")/.." && pwd)
app=${UNITY_APP:-/Applications/Unity/Hub/Editor/2022.3.22f1/Unity.app/Contents}
mono="$app/MonoBleedingEdge/bin/mono"
csc="$app/MonoBleedingEdge/lib/mono/4.5/csc.exe"
out=${TMPDIR:-/tmp}/ftg-skill
mkdir -p "$out"
"$mono" "$csc" -nologo -langversion:9.0 -nowarn:1701,1702 -out:"$out/skill.exe" \
  -r:"$app/MonoBleedingEdge/lib/mono/4.5/Facades/netstandard.dll" \
  "$project/Packages/dev.kmnk.face-tracking-generator/.agents/skills/face-tracking-setup/tool/Rules.cs" "$here"/tests/skill/*.cs
"$mono" "$out/skill.exe"
