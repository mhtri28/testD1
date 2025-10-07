param (
    [string]$flag
)

cls

function Write-Info($msg) {
    Write-Host "[INFO] " -ForegroundColor Cyan -NoNewline
    Write-Host $msg
}

function Write-Success($msg) {
    Write-Host "[OK]   " -ForegroundColor Green -NoNewline
    Write-Host $msg
}

function Write-WarningMsg($msg) {
    Write-Host "[WARN] " -ForegroundColor Yellow -NoNewline
    Write-Host $msg
}

function Write-ErrorMsg($msg) {
    Write-Host "[ERR]  " -ForegroundColor Red -NoNewline
    Write-Host $msg
}

function Exec($cmd) {
    Write-Host "`n> $cmd" -ForegroundColor DarkGray
    Invoke-Expression $cmd
    if ($LASTEXITCODE -ne 0) {
        Write-ErrorMsg "Command failed: $cmd"
        exit $LASTEXITCODE
    }
}

function Show-Help {
    Write-Host ""
    Write-Host "Usage: ./dev.ps1 <flag>" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Available flags:" -ForegroundColor Cyan
    Write-Host "  build       - Build the solution"
    Write-Host "  migrate     - Remove old migrations (if any) and create InitialCreate"
    Write-Host "  initdb      - Apply latest migrations to the database"
    Write-Host "  drop        - Drop the existing database"
    Write-Host "  seed        - Run seeders to populate database"
    Write-Host "  reset       - Drop + Initdb + Seed (reset database)"
    Write-Host "  run         - Run API in watch mode with HTTPS profile"
    Write-Host "  help        - Show this help menu"
    Write-Host ""
}

function Ensure-DotnetEf {
    Write-Info "Checking dotnet-ef installation..."
    $efInstalled = dotnet tool list -g | Select-String "dotnet-ef"
    if (-not $efInstalled) {
        Write-WarningMsg "dotnet-ef not found. Installing..."
        Exec "dotnet tool install --global dotnet-ef"
    } else {
        Write-Success "dotnet-ef is already installed."
    }
}

switch ($flag) {
    "build" {
        Write-Info "Building solution..."
        Exec "dotnet build"
    }

    "migrate" {
        Ensure-DotnetEf

        $migrationsPath = "SM.Infrastructure/Migrations"
        if (Test-Path $migrationsPath) {
            Write-WarningMsg "Removing old migrations..."
            Remove-Item -Recurse -Force $migrationsPath
        }

        Write-Info "Creating new migration: InitialCreate"
        Exec "dotnet ef migrations add InitialCreate -p SM.Infrastructure -s SM.API -o Migrations"
    }

    "initdb" {
        Ensure-DotnetEf
        Write-Info "Applying migrations to database..."
        Exec "dotnet ef database update -p SM.Infrastructure -s SM.API"
    }

    "drop" {
        Ensure-DotnetEf
        Write-WarningMsg "Dropping database..."
        Exec "dotnet ef database drop --force -p SM.Infrastructure -s SM.API"
    }

    "seed" {
        Write-Info "Running database seeder..."
        Exec "dotnet run --project SM.API --seed"
    }

    "reset" {
        Ensure-DotnetEf
        Write-WarningMsg "Resetting database..."
        Exec "dotnet ef database drop --force -p SM.Infrastructure -s SM.API"
        Exec "dotnet ef database update -p SM.Infrastructure -s SM.API"
        Exec "dotnet run --project SM.API --seed"
    }

    "run" {
        Write-Info "Starting API with hot reload (HTTPS)..."
        Exec "dotnet watch run --launch-profile https --project SM.API"
    }

    "help" {
        Show-Help
    }

    Default {
        Write-ErrorMsg "Invalid or missing flag: '$flag'"
        Write-Host "Run './dev.ps1 help' for available options." -ForegroundColor Yellow
    }
}
