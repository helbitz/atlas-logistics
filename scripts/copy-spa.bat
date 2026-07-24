@echo off
REM Copies the built Angular SPA into the API's wwwroot so `dotnet run` can serve it.
REM Program.cs only serves wwwroot/index.html when it exists, so this is opt-in.
REM
REM Usage:  scripts\copy-spa.bat
REM Prereq: build the frontend first, e.g.  cd frontend && npm run build
setlocal
set "ROOT=%~dp0.."
set "SRC=%ROOT%\frontend\dist\atlas-frontend\browser"
set "DST=%ROOT%\backend\src\API\wwwroot"

if not exist "%SRC%" (
  echo ERROR: Angular build output not found at %SRC%
  echo Run 'npm run build' in .\frontend first.
  exit /b 1
)

if not exist "%DST%" mkdir "%DST%"
del /q "%DST%\*" >nul 2>&1
xcopy /s /e /y "%SRC%\*" "%DST%\" >nul
echo Copied SPA -^> %DST%
endlocal
