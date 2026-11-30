@echo off
setlocal
cd /d "%~dp0"
echo Final Day - prueba automatica del recorrido.
echo Se usara un perfil de diagnostico separado de tu partida.
echo No uses los controles mientras termina la prueba.
start "" /wait "%~dp0Final Day.exe" --qa-journey -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -logFile "%~dp0QA-Player.log"
set "journeyExit=%ERRORLEVEL%"
echo.
if "%journeyExit%"=="0" (echo La prueba termino correctamente.) else (echo La prueba no paso. Conserva QA-Player.log para revisar.)
echo El resultado detallado esta en Diagnosticos dentro de los datos locales del juego.
pause
exit /b %journeyExit%
