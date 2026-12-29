@echo off
rem Fedia Morge — https://github.com/Sanvirtus/FediaMorge
rem Copyright (C) 2026 Sanvirtus
rem SPDX-License-Identifier: MIT
rem
rem Double-click or run from cmd: builds publish\FediaMorge.exe. Arguments go to build.ps1,
rem for example "build.cmd -Architecture all -SkipTests".
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build.ps1" %*
set EXIT_CODE=%ERRORLEVEL%
if "%~1"=="" pause
exit /b %EXIT_CODE%
