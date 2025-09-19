@echo off
echo ========================================
echo Creating Database Migrations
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
echo Creating SQL Server migration...
cd MultiDbApi.DataAccess.SqlServer
set /p migrationName="Enter migration name: "
dotnet ef migrations add %migrationName% --context SqlServerDbContext
if %errorlevel% neq 0 (
    echo Migration creation failed!
) else (
    echo SQL Server migration created successfully!
)
cd ..
goto end

:mysql
echo.
echo Creating MySQL migration...
cd MultiDbApi.DataAccess.MySql
set /p migrationName="Enter migration name: "
dotnet ef migrations add %migrationName% --context MySqlDbContext
if %errorlevel% neq 0 (
    echo Migration creation failed!
) else (
    echo MySQL migration created successfully!
)
cd ..
goto end

:both
echo.
set /p migrationName="Enter migration name: "
echo.
echo Creating SQL Server migration...
cd MultiDbApi.DataAccess.SqlServer
dotnet ef migrations add %migrationName% --context SqlServerDbContext
if %errorlevel% neq 0 (
    echo SQL Server migration creation failed!
) else (
    echo SQL Server migration created successfully!
)
cd ..
echo.
echo Creating MySQL migration...
cd MultiDbApi.DataAccess.MySql
dotnet ef migrations add %migrationName% --context MySqlDbContext
if %errorlevel% neq 0 (
    echo MySQL migration creation failed!
) else (
    echo MySQL migration created successfully!
)
cd ..

:end
echo.
echo ========================================
echo Migration creation process completed!
echo ========================================
pause