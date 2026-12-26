@echo off
rem compile.cmd
rem
rem This file is part of a program that implements a Software-Defined Radio.
rem
rem This code/file can be found on GitHub : https://github.com/ramdor/Thetis
rem
rem Copyright (C) 2026 Richard Samphire MW0LGE
rem
rem This program is free software; you can redistribute it and/or
rem modify it under the terms of the GNU General Public License
rem as published by the Free Software Foundation; either version 2
rem of the License, or (at your option) any later version.
rem
rem This program is distributed in the hope that it will be useful,
rem but WITHOUT ANY WARRANTY; without even the implied warranty of
rem MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
rem GNU General Public License for more details.
rem
rem You should have received a copy of the GNU General Public License
rem along with this program; if not, write to the Free Software
rem Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.
rem
rem The author can be reached by email at
rem
rem mw0lge@grange-lane.co.uk
rem
rem Dual-Licensing Statement (Applies Only to Author's Contributions, Richard Samphire MW0LGE)
rem For any code originally written by Richard Samphire MW0LGE, or for any modifications
rem made by him, the copyright holder for those portions (Richard Samphire) reserves the
rem right to use, license, and distribute such code under different terms, including
rem closed-source and proprietary licences, in addition to the GNU General Public License
rem granted above. Nothing in this statement restricts any rights granted to recipients under
rem the GNU GPL. Code contributed by others (not Richard Samphire) remains licensed under
rem its original terms and is not affected by this dual-licensing statement in any way.
rem Richard Samphire can be reached by email at :  mw0lge@grange-lane.co.uk

rem MW0LGE(ai) Rebuild the embedded shaders with the Windows SDK's fxc.exe.
setlocal
pushd "%~dp0"
rem MW0LGE(ai) Include the two DPX peak shaders.
rem MW0LGE(ai) Optional container layers.
for %%s in (meterVS meterPS) do call :compile Meter %%s || goto failed
for %%s in (spectrumVS spectrumPS dpxLinePS) do call :compile Spectrum %%s || goto failed
for %%s in (waterfallVS waterfallPS clearPS) do call :compile Waterfall %%s || goto failed
for %%s in (dpxVS dpxPS dpxFadePS dpxColourPS dpxPeakPS) do call :compile Density %%s || goto failed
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
