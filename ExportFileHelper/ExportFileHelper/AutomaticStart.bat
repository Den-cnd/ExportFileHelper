@echo off
REM Pfad zur EXE (Release-Ordner)
set EXE_PATH="C:\Users\proje\Desktop\Projektarbeit\ExportFileHelper\ExportFileHelper\bin\Release\ExportFileHelper.exe"

REM Arbeitsverzeichnis auf EXE-Ordner setzen (damit AppContext.BaseDirectory stimmt)
cd /d "C:\Users\proje\Desktop\Projektarbeit\ExportFileHelper\ExportFileHelper\bin\Release"

echo Starte automatischen Export...
"%EXE_PATH%" automate
echo Fertig.
pause