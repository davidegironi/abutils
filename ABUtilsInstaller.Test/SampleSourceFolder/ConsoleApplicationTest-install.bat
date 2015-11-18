@echo off

rem Sample installer
rem Copyright (c) AvioBrain, 2015

rem source folder
set SOURCEFOLDER=.
rem destination folder
set DESTINATIONFOLDER=..\SampleInstallFolder

echo ===========================
echo Installation is starting...
echo ---------------------------

rem wait a few seconds
ping -n 5 127.0.0.1 >nul

rem sync source and destination folder
robocopy.exe "%SOURCEFOLDER%" "%DESTINATIONFOLDER%" /MIR /DST /FFT /Z

echo ---------------------------
echo Installation completed.
echo ===========================
