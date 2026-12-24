param(
    [string]$Configuration = 'Release',
    [string]$Runtime = 'win-x64',
    [switch]$SkipPublish
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot 'MauiTodoApp.csproj'
$publishDir = Join-Path $repoRoot "artifacts\publish\$Runtime"
$outFile = Join-Path $PSScriptRoot 'MauiTodoApp-Setup.exe'
$nsiFile = Join-Path $PSScriptRoot 'MauiTodoApp.nsi'

if (-not $SkipPublish) {
    if (Test-Path $publishDir) {
        Remove-Item -Recurse -Force $publishDir
    }

    Write-Host "Publishing self-contained Windows build..."
    dotnet publish $project `
        -f net11.0-windows10.0.19041.0 `
        -c $Configuration `
        -r $Runtime `
        --self-contained true `
        -p:WindowsPackageType=None `
        -p:WindowsAppSDKSelfContained=true `
        -p:DebugType=None `
        -p:DebugSymbols=false `
        -o $publishDir `
        -v:m
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish failed with exit code $LASTEXITCODE"
    }
}

$makensis = (Get-Command makensis -ErrorAction SilentlyContinue).Source
if (-not $makensis) {
    $candidates = @(
        'D:\w64devkit\bin\makensis.exe',
        'C:\Program Files (x86)\NSIS\makensis.exe',
        'C:\Program Files\NSIS\makensis.exe'
    )
    $makensis = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
}
if (-not $makensis) {
    throw 'makensis.exe not found. Install NSIS and add it to PATH.'
}

Write-Host "Building installer..."
& $makensis "/DPUBLISH_DIR=$publishDir" "/DOUTFILE=$outFile" $nsiFile
if ($LASTEXITCODE -ne 0) {
    throw "makensis failed with exit code $LASTEXITCODE"
}

Get-Item $outFile | Select-Object FullName, @{ Name = 'SizeMB'; Expression = { [math]::Round($_.Length / 1MB, 1) } }, LastWriteTime
