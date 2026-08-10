@echo off
REM 1. First run SSNEmployeeRequestPortal from Visual Studio.
REM 2. Confirm local URL below. Change port if Visual Studio uses a different port.
REM 3. Keep this window open while employees use the portal.

cd /d C:\cloudflared
cloudflared tunnel --protocol http2 --url https://localhost:7222 --no-tls-verify
pause
