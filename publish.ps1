# Builds a single portable IoTClient.exe (no .NET runtime required)
param(
    [string]$Version
)

$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $publishArgs = @(
        'publish', '-c', 'Release', '-r', 'win-x64',
        '--self-contained', 'true',
        '-p:PublishSingleFile=true',
        '-p:IncludeNativeLibrariesForSelfExtract=true',
        '-p:EnableCompressionInSingleFile=true',
        '-p:DebugType=none',
        '-o', 'publish'
    )

    if (-not [string]::IsNullOrWhiteSpace($Version)) {
        $publishArgs += "-p:Version=$Version"
        if ($Version -match '^\d+\.\d+\.\d+$') {
            $publishArgs += "-p:AssemblyVersion=$Version.0"
            $publishArgs += "-p:FileVersion=$Version.0"
        }
    }

    & dotnet @publishArgs
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish failed with exit code $LASTEXITCODE"
    }

    $exePath = Join-Path $PSScriptRoot 'publish\IoTClient.exe'
    $fileVer = (Get-Item $exePath).VersionInfo.ProductVersion.Split('+')[0]
    Write-Host ""
    Write-Host "Ready: $exePath (v$fileVer)" -ForegroundColor Green
}
finally { Pop-Location }
