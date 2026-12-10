@echo off
title Bojongsoang Story - Ren'Py Launcher
set RENPY_EXE=C:\Users\User\Downloads\renpy-8.6.2-sdk\renpy.exe
if exist "%RENPY_EXE%" (
    start "" "%RENPY_EXE%" "%~dp0."
) else (
    echo Ren'Py SDK tidak ditemukan di %RENPY_EXE%.
    echo Silakan buka folder proyek ini melalui Ren'Py Launcher.
    pause
)
