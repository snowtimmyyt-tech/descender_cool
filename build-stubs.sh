#!/bin/sh
# Linux/CI build against the API stubs.
set -e
cd "$(dirname "$0")"
o=$(mktemp -d); mkdir -p dist
# Compile against the old mscorlib so anything the game cannot load fails here instead.
NET="-nostdlib -r:/usr/lib/mono/2.0-api/mscorlib.dll"
lib() { n=$1; shift; mcs $NET -nologo -warn:0 -target:library -out:"$o/$n.dll" "$@"; }
lib UnityEngine.CoreModule stubs/Unity.cs
r="-r:$o/UnityEngine.CoreModule.dll"
lib UnityEngine.PhysicsModule $r stubs/Physics.cs
lib UnityEngine.AudioModule $r stubs/Audio.cs
lib UnityEngine.UIModule $r stubs/UI.cs
lib UnityEngine.TerrainModule $r stubs/Terrain.cs
lib UnityEngine.TextRenderingModule stubs/Text.cs
lib UnityEngine.IMGUIModule $r -r:"$o/UnityEngine.TextRenderingModule.dll" stubs/IMGUI.cs
if [ -n "$MELON" ]; then cp "$MELON" "$o/MelonLoader.dll"; else lib MelonLoader stubs/MelonLoader.cs; fi
mcs $NET -nologo -langversion:5 -optimize+ -target:library -out:dist/DescenderCool.dll \
  -r:"$o/UnityEngine.CoreModule.dll" -r:"$o/UnityEngine.PhysicsModule.dll" -r:"$o/UnityEngine.AudioModule.dll" -r:"$o/UnityEngine.UIModule.dll" -r:"$o/UnityEngine.TerrainModule.dll" \
  -r:"$o/UnityEngine.TextRenderingModule.dll" -r:"$o/UnityEngine.IMGUIModule.dll" -r:"$o/MelonLoader.dll" src/*.cs
rm -rf "$o"
