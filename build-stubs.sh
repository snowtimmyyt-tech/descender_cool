#!/bin/sh
# Linux/CI build against the API stubs.
set -e
cd "$(dirname "$0")"
o=$(mktemp -d); mkdir -p dist
lib() { n=$1; shift; mcs -nologo -warn:0 -target:library -out:"$o/$n.dll" "$@"; }
lib UnityEngine.CoreModule stubs/Unity.cs
r="-r:$o/UnityEngine.CoreModule.dll"
lib UnityEngine.PhysicsModule $r stubs/Physics.cs
lib UnityEngine.AudioModule $r stubs/Audio.cs
lib UnityEngine.TextRenderingModule stubs/Text.cs
lib UnityEngine.IMGUIModule $r -r:"$o/UnityEngine.TextRenderingModule.dll" stubs/IMGUI.cs
if [ -n "$MELON" ]; then cp "$MELON" "$o/MelonLoader.dll"; else lib MelonLoader stubs/MelonLoader.cs; fi
mcs -nologo -langversion:5 -optimize+ -target:library -out:dist/DescenderCool.dll \
  -r:"$o/UnityEngine.CoreModule.dll" -r:"$o/UnityEngine.PhysicsModule.dll" -r:"$o/UnityEngine.AudioModule.dll" \
  -r:"$o/UnityEngine.TextRenderingModule.dll" -r:"$o/UnityEngine.IMGUIModule.dll" -r:"$o/MelonLoader.dll" src/*.cs
rm -rf "$o"
