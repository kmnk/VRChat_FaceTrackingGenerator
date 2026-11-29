#!/usr/bin/env bash
# Runs the skill's tool on macOS: compiles tool/*.cs with the generator files in tool/sources.txt, using the mono and
# csc that come with the project's Unity, and runs it on the project this package is in.
#
# Usage: ftg.sh [--unity <Unity.app/Contents folder>] <command> [args...]
#   Commands: settings [--create <name>] | avatars | shapes <prefab> | parts <avatar table> | thresholds <avatar table>
#             | write <avatar table> <input.json>
#   --unity  where Unity is, when it is not in Unity Hub's default place for the project's Unity version
set -eu
here=$(cd "$(dirname "$0")" && pwd)
package=$(cd "$here/../../.." && pwd)
project=$(cd "$package/../.." && pwd)

app=
if [ "${1:-}" = "--unity" ]; then
  app=$2
  shift 2
fi
if [ $# -lt 1 ]; then
  awk 'NR > 1 && /^#/ { sub(/^# ?/, ""); print; next } NR > 1 { exit }' "$0" >&2
  exit 2
fi

version=$(awk '/^m_EditorVersion:/ { print $2 }' "$project/ProjectSettings/ProjectVersion.txt" 2>/dev/null || true)
if [ -z "$app" ]; then
  app="/Applications/Unity/Hub/Editor/$version/Unity.app/Contents"
fi
mono="$app/MonoBleedingEdge/bin/mono"
csc="$app/MonoBleedingEdge/lib/mono/4.5/csc.exe"
if [ ! -x "$mono" ] || [ ! -f "$csc" ]; then
  echo "{\"error\": \"Unity $version not found at $app (pass its Unity.app/Contents folder with --unity)\"}"
  exit 2
fi

newtonsoft=$(ls "$project"/Library/PackageCache/com.unity.nuget.newtonsoft-json@*/Runtime/Newtonsoft.Json.dll 2>/dev/null | head -1)
sdk="$project/Packages/com.vrchat.avatars/Runtime/VRCSDK/Plugins/VRCSDK3A.dll"
sdkbase="$project/Packages/com.vrchat.base/Runtime/VRCSDK/Plugins/VRCSDKBase.dll"
if [ -z "$newtonsoft" ] || [ ! -f "$sdk" ] || [ ! -f "$sdkbase" ]; then
  echo "{\"error\": \"the project's packages are not ready (open the project in Unity once): Newtonsoft.Json or the VRChat SDK was not found\"}"
  exit 2
fi
refs=("$newtonsoft" "$sdk" "$sdkbase" "$app/Managed/UnityEngine/UnityEngine.CoreModule.dll" "$app/Managed/UnityEngine/UnityEditor.CoreModule.dll")
for f in "${refs[@]}"; do
  if [ ! -f "$f" ]; then
    echo "{\"error\": \"$(basename "$f") was not found in Unity or the project\"}"
    exit 2
  fi
done

sources=("$here"/tool/*.cs)
while read -r f; do
  case $f in ""|"#"*) continue ;; esac
  sources+=("$package/Editor/$f.cs")
done < "$here/tool/sources.txt"
for f in "${sources[@]}"; do
  if [ ! -f "$f" ]; then
    echo "{\"error\": \"$f is missing: the skill does not match this package\"}"
    exit 2
  fi
done

# Compile again only when a source or the Unity version changed.
stamp=$( { echo "$app"; for f in "${sources[@]}" "${refs[@]}"; do cksum < "$f"; done; } | cksum | awk '{ print $1 }')
out="${TMPDIR:-/tmp}/face-tracking-setup-$stamp"
if [ ! -f "$out/tool.exe" ]; then
  mkdir -p "$out"
  cp "${refs[@]}" "$out/"
  r=()
  for f in "${refs[@]}"; do r+=("-r:$out/$(basename "$f")"); done
  if ! "$mono" "$csc" -nologo -langversion:9.0 -nowarn:1701,1702 -out:"$out/tool.exe" \
    -r:"$app/MonoBleedingEdge/lib/mono/4.5/Facades/netstandard.dll" "${r[@]}" "${sources[@]}" >&2; then
    rm -f "$out/tool.exe"
    echo "{\"error\": \"the tool did not compile with this Unity and package (the compiler's messages are above)\"}"
    exit 2
  fi
fi
exec "$mono" "$out/tool.exe" "$project" "$@"
