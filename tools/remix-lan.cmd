@echo off
setlocal
cd /d "%~dp0"
echo Starting the co-op server on UDP 8788.
echo Keep this window open during play. Use Ctrl+C to stop the server.
ac_server.exe --v3 --udp-port=8788
if errorlevel 1 (
    echo Server failed. Check whether another server is using UDP 8788.
    pause
    exit /b 1
)
endlocal
