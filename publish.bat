@echo off
chcp 65001 >nul
set "VER=v1.0.3"
set "APP_VER=%VER:v=%"

git add .
git commit -m "Release %VER%"
git push origin main || goto :error
git tag -a %VER% -m "Release %VER%" || goto :error
git push origin %VER% || goto :error

powershell -ExecutionPolicy Bypass -File "%~dp0publish.ps1" -Version %APP_VER% || goto :error
echo.
echo [완료] %VER% 배포 및 로컬 빌드 완료!
pause
exit /b 0

:error
echo.
echo [오류] 작업 중 문제가 발생했습니다. 위 메시지를 확인해 주세요.
pause
exit /b 1
