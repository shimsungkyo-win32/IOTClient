@echo off
$ver = "v1.0.3"
git add .
git commit -m "Release $ver"
git push origin main; git tag -a $ver -m "Release $ver"; git push origin $ver

powershell -ExecutionPolicy Bypass -File "%~dp0publish.ps1"
pause