@ECHO OFF
ECHO FPTCS - TOOL
SET mypath=%cd%

CALL:CYAN "1. Generate database context"
dotnet ef dbcontext scaffold ^
  "Server=10.1.2.170;Database=cp-sales;Uid=sa;Password=jrmEXVbSeJaAh6Uy;TrustServerCertificate=True;MultipleActiveResultSets=True" ^
  Microsoft.EntityFrameworkCore.SqlServer ^
  -o "..\CP.Warehouse.Domain\Entities" ^
  -c BaseDbContext ^
  --context-dir "Data" ^
  -p "CP.Warehouse.Persistence/CP.Warehouse.Persistence.csproj" ^
  -s "CP.Warehouse.Presentation/CP.Warehouse.Presentation.csproj" ^
  --no-build ^
    --no-onconfiguring ^
  --use-database-names ^
  -f

CALL:GREEN "Build succeeded"

PAUSE

:GREEN
%Windir%\System32\WindowsPowerShell\v1.0\Powershell.exe write-host -foregroundcolor Green %1
goto:eof

:CYAN
%Windir%\System32\WindowsPowerShell\v1.0\Powershell.exe write-host -foregroundcolor Cyan %1
goto:eof