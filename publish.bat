@echo off
git add .
git commit -m "feat: add REST API & WebSocket tester and app icon"
git push origin main
git tag -a v1.0.2 -m "Release v1.0.2"
git push origin v1.0.2

powershell -ExecutionPolicy Bypass -File "%~dp0publish.ps1"
pause