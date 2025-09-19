@echo off
echo ========================================
echo Running MultiDbApi Web API
echo ========================================
echo.
echo Current Database Provider Configuration:
echo ----------------------------------------
findstr /C:"Provider" MultiDbApi.WebApi\appsettings.json
echo.
echo Starting API...
echo.
cd MultiDbApi.WebApi
dotnet run
cd ..