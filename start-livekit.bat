@echo off
REM Starts the local LiveKit media server for testing meetings. Keep this window open; close it to stop.
cd /d "%~dp0"
REM stop an old copy first so the ports are free
taskkill /F /IM livekit-server.exe >nul 2>&1
echo Starting LiveKit on ws://localhost:7880 ...
livekit\livekit-server.exe --config livekit\livekit.yaml
pause
