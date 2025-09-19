@echo off
echo ========================================
echo Update Database with Migrations
echo ========================================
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
echo Updating SQL Server database...
echo Connection: Server=DESKTOP-KUI58ED;Database=MultiDbApiDB
echo.
cd MultiDbApi.DataAccess.SqlServer
dotnet ef database update --context SqlServerDbContext
if %errorlevel% neq 0 (
    echo Database update failed!
    echo Please check:
    echo - SQL Server is running
    echo - Connection string is correct
    echo - You have necessary permissions
) else (
    echo SQL Server database updated successfully!
)
cd ..
goto end

:mysql
echo.
echo Updating MySQL database...
echo Connection: Server=localhost;Port=3306;Database=MultiDbApiDB
echo.
cd MultiDbApi.DataAccess.MySql
dotnet ef database update --context MySqlDbContext
if %errorlevel% neq 0 (
    echo Database update failed!
    echo Please check:
    echo - MySQL Server is running
    echo - Connection string is correct
    echo - User credentials are valid
) else (
    echo MySQL database updated successfully!
)
cd ..

:end
echo.
echo ========================================
echo Database update process completed!
echo ========================================
pause