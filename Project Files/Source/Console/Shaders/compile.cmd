@echo off
rem MW0LGE(ai) Rebuild the embedded shaders with the Windows SDK's fxc.exe.
setlocal
pushd "%~dp0"
for %%s in (spectrumVS spectrumPS) do call :compile Spectrum %%s || goto failed
for %%s in (waterfallVS waterfallPS clearPS) do call :compile Waterfall %%s || goto failed
popd
exit /b 0
:compile
set "entry=%2"
set "profile=ps"
if "%entry:~-2%"=="VS" set "profile=vs"
fxc.exe /nologo /O3 /WX /T %profile%_4_0 /E %entry% /Fo %entry%.cso %1.hlsl
exit /b %errorlevel%
:failed
popd
exit /b 1
