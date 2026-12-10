<#
.SYNOPSIS
    Builds Fit Check for other people: a zip holding a self-contained FitCheck.exe (no .NET install needed).

.DESCRIPTION
    Runs the tests, publishes src/FitCheckApp.Web for win-x64 and zips the result to
    artifacts/FitCheck-<version>-win-x64.zip. Share the zip; see "Getting started" in README.md.

    If artifacts/starter-data.db exists it goes in the zip too: on a PC that has no Fit Check data yet,
    the app starts from it (a one-time copy). Use -NoStarterData to ship an empty app.

.EXAMPLE
    ./publish.ps1
    ./publish.ps1 -SkipTests
    ./publish.ps1 -NoStarterData
#>
param(
    [string]$Runtime = 'win-x64',
    [switch]$SkipTests,
    [switch]$NoStarterData
)

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

if (-not $SkipTests) {
    dotnet test --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { throw 'Tests failed; nothing was published.' }
}

$project = 'src/FitCheckApp.Web/FitCheckApp.Web.csproj'
$version = (Select-Xml -Path $project -XPath '//Version').Node.InnerText
$out = "artifacts/publish/$Runtime"
$zip = "artifacts/FitCheck-$version-$Runtime.zip"

if (Test-Path $out) { Remove-Item $out -Recurse -Force }
dotnet publish $project -c Release -r $Runtime -o $out --nologo -p:DebugType=none
if ($LASTEXITCODE -ne 0) { throw 'Publish failed.' }

# Developer-only settings, debug symbols and the IIS config don't belong in the package.
Remove-Item "$out/appsettings.Development.json", "$out/web.config", "$out/*.pdb" -ErrorAction SilentlyContinue

$starter = 'artifacts/starter-data.db'
if (-not $NoStarterData -and (Test-Path $starter)) {
    Copy-Item $starter "$out/starter-data.db"
    Write-Host "Included $starter (first-run data)."
}

if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path "$out/*" -DestinationPath $zip

$size = '{0:N0} MB' -f ((Get-Item $zip).Length / 1MB)
Write-Host "`nCreated $zip ($size)." -ForegroundColor Green
Write-Host 'Unzip it and double-click FitCheck.exe to run.'
