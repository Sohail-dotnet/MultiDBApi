@echo off
echo ========================================
echo Remove Last Migration
echo ========================================
echo.
echo WARNING: This will remove the last migration file.
echo Make sure the migration has NOT been applied to the database!
echo.
echo Select database provider:
echo 1. SQL Server
echo 2. MySQL
set /p choice="Enter choice (1 or 2): "

if %choice%==1 goto sqlserver
if %choice%==2 goto mysql
echo Invalid choice!
goto end

:sqlserver
echo.
echo Removing last SQL Server migration...
cd MultiDbApi.DataAccess.SqlServer
dotnet ef migrations remove --context SqlServerDbContext
if %errorlevel% neq 0 (
    echo Failed to remove migration!
    echo The migration may have been applied to the database.
    echo Use 'update-database.bat' to revert the database first.
) else (
    echo SQL Server migration removed successfully!
)
cd ..
goto end

:mysql
echo.
echo Removing last MySQL migration...
cd MultiDbApi.DataAccess.MySql
dotnet ef migrations remove --context MySqlDbContext
if %errorlevel% neq 0 (
    echo Failed to remove migration!
    echo The migration may have been applied to the database.
    echo Use 'update-database.bat' to revert the database first.
) else (
    echo MySQL migration removed successfully!
)
cd ..

:end
echo.
pause