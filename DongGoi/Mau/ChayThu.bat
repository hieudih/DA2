@echo off
chcp 65001 >nul
if not exist "%~dp0App\ChayThu.ps1" (
  echo Hay giai nen toan bo tep zip truoc, sau do chay lai ChayThu.bat.
  pause
  exit /b 1
)
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0App\ChayThu.ps1"
