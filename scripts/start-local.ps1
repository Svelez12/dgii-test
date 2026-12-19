$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$postgres = Join-Path $env:LOCALAPPDATA 'DGII\postgres17'
$control = Join-Path $postgres 'node_modules\@embedded-postgres\windows-x64\native\bin\pg_ctl.exe'
$data = Join-Path $postgres 'data'
if ((Test-Path -LiteralPath $control) -and (Test-Path -LiteralPath "$data\PG_VERSION")) {
    & $control -D $data status | Out-Null
    if ($LASTEXITCODE -eq 3) {
        & $control -D $data -l "$postgres\server.log" -o '-h 127.0.0.1 -p 55437' start
    }
    if ($LASTEXITCODE -ne 0) { throw 'No se pudo iniciar el clúster local de PostgreSQL.' }
}
$hostDir = Join-Path $root 'src\Aspire.AppHost'
dotnet build "$hostDir\Aspire.AppHost.csproj"
if ($LASTEXITCODE -ne 0) { throw 'No se pudo compilar Aspire.AppHost.' }

# Usar el perfil local sin repetir la solicitud de confianza de la CLI de Aspire.
$profileConfig = (Get-Content "$hostDir\Properties\launchSettings.json" -Raw | ConvertFrom-Json).profiles.https
$start = New-Object System.Diagnostics.ProcessStartInfo
$start.FileName = Join-Path $hostDir 'bin\Debug\net10.0\Aspire.AppHost.exe'
$start.WorkingDirectory = $hostDir
$start.UseShellExecute = $false
$start.EnvironmentVariables['ASPNETCORE_URLS'] = $profileConfig.applicationUrl
$start.EnvironmentVariables['DOTNET_LAUNCH_PROFILE'] = 'https'
foreach ($setting in $profileConfig.environmentVariables.PSObject.Properties) {
    $start.EnvironmentVariables[$setting.Name] = $setting.Value
}
$app = [System.Diagnostics.Process]::Start($start)
$app.WaitForExit()
exit $app.ExitCode
