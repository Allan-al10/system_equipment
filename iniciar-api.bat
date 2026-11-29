@echo off
chcp 65001 >nul
echo ========================================
echo  TecPrint - Iniciando API automaticamente
echo ========================================
echo.

:: Ajuste o caminho abaixo caso o projeto esteja em outra pasta
set "PROJETO=%~dp0TecPrint.Api"

:: Verifica se o dotnet está instalado
where dotnet >nul 2>&1
if %errorlevel% neq 0 (
    echo ERRO: O .NET SDK nao esta instalado ou nao esta no PATH.
    pause
    exit /b 1
)

echo Iniciando a API em http://0.0.0.0:5000 ...
echo Pressione Ctrl+C para encerrar.
echo.

cd /d "%PROJETO%"
dotnet run
