@echo off
rem Menjalankan StokASP di IIS Express -> http://localhost:8092
rem Tutup jendela ini (atau Ctrl+C) untuk menghentikan.
start "" http://localhost:8092
"%ProgramFiles%\IIS Express\iisexpress.exe" /path:"%~dp0." /port:8092 /clr:v4.0
