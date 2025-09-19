@echo off
echo ========================================
echo List Database Migrations
echo ========================================
echo.
echo Select database provider:
echo 1. SQL Server
echo 2. MySQL
echo 3. Both
set /p choice="Enter choice (1, 2, or 3): "

if %choice%==1 goto sqlserver
if %choice%==2 goto mysql
if %choice%==3 goto both
echo Invalid choice!
goto end

:sqlserver
echo.
echo SQL Server Migrations:
echo ----------------------
cd MultiDbApi.DataAccess.SqlServer
dotnet ef migrations list --context SqlServerDbContext
cd ..
goto end

:mysql
echo.
echo MySQL Migrations:
echo -----------------
cd MultiDbApi.DataAccess.MySql
dotnet ef migrations list --context MySqlDbContext
cd ..
goto end

:both
echo.
echo SQL Server Migrations:
echo ----------------------
cd MultiDbApi.DataAccess.SqlServer
dotnet ef migrations list --context SqlServerDbContext
cd ..
echo.
echo MySQL Migrations:
echo -----------------
cd MultiDbApi.DataAccess.MySql
dotnet ef migrations list --context MySqlDbContext
cd ..

:end
echo.
pause