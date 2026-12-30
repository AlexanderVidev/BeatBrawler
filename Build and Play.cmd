@echo off
setlocal
cd /d "%~dp0"
if exist "Runtime\python.exe" (
    "Runtime\python.exe" "Tools\build_windows.py" --play %*
    goto done
)
py -3 -c "import sys; sys.exit(sys.version_info < (3,11))" >nul 2>&1
if not errorlevel 1 (
    py -3 "Tools\build_windows.py" --play %*
    goto done
)
python -c "import sys; sys.exit(sys.version_info < (3,11))" >nul 2>&1
if not errorlevel 1 (
    python "Tools\build_windows.py" --play %*
    goto done
)
echo Cannot find Runtime\python.exe or Python 3.11 or newer. Install Python 3.11 or newer to build the source ZIP.
if "%~1"=="" pause
exit /b 1

:done
set "result=%errorlevel%"
if not "%result%"=="0" echo Build stopped. See the error above.
if "%~1"=="" pause
exit /b %result%
