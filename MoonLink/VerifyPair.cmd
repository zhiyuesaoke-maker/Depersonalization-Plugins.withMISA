@echo off
setlocal
cd /d "%~dp0"
if "%~1"=="" exit /b 2
dotnet build MoonLink.csproj -c Release "-p:GameRoot=%~f1" -p:PairBuild=true "-p:ReferenceReport=%CD%\resolved-pair-local.txt"
if errorlevel 1 exit /b 1
dotnet run --project Tests -- "%~f1\UnityEngine.ImageConversionModule.dll" "bin\Pair\Release\netstandard2.1"
