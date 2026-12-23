@echo off
setlocal
cd /d "%~dp0"
dotnet run --project Tests
if errorlevel 1 exit /b 1
if "%~1"=="" exit /b 0
dotnet build MoonLink.csproj -c Release "-p:GameRoot=%~f1" "-p:ReferenceReport=%CD%\resolved-local.txt"
if errorlevel 1 exit /b 1
dotnet run --project Tests -- "%~f1\UnityEngine.ImageConversionModule.dll" "bin\Release\netstandard2.1"
