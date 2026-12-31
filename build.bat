@echo off
rem Builds DescenderCool.dll against YOUR game files, using the compiler that ships with Windows.
rem Usage: build.bat ["path to Descenders folder"]
setlocal
set "GAME=%~1"
if "%GAME%"=="" set "GAME=C:\Program Files (x86)\Steam\steamapps\common\Descenders"
set "M=%GAME%\Descenders_Data\Managed"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%M%\UnityEngine.CoreModule.dll" (echo Game not found at "%GAME%" & pause & exit /b 1)
if not exist "%GAME%\MelonLoader\MelonLoader.dll" (echo MelonLoader 0.5.7 is not installed in that game folder & pause & exit /b 1)
if not exist "%GAME%\Mods" mkdir "%GAME%\Mods"
"%CSC%" /nologo /target:library /optimize+ /out:"%GAME%\Mods\DescenderCool.dll" ^
 /r:"%GAME%\MelonLoader\MelonLoader.dll" ^
 /r:"%M%\UnityEngine.CoreModule.dll" /r:"%M%\UnityEngine.PhysicsModule.dll" ^
 /r:"%M%\UnityEngine.IMGUIModule.dll" /r:"%M%\UnityEngine.TextRenderingModule.dll" ^
 "%~dp0src\*.cs"
if errorlevel 1 (echo BUILD FAILED - copy the errors above & pause & exit /b 1)
echo Done. DescenderCool.dll is in your Mods folder.
pause
