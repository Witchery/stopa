[CmdletBinding()]
param(
    [string] $BuildDirectory,
    [string] $OutputDirectory,
    [string] $OutputZip
)

$ErrorActionPreference = 'Stop'

if ([string]::IsNullOrWhiteSpace($BuildDirectory)) { $BuildDirectory = Join-Path $PSScriptRoot '..\..\Builds\WebGL' }
if ([string]::IsNullOrWhiteSpace($OutputDirectory)) { $OutputDirectory = Join-Path $PSScriptRoot '..\..\Builds\STOPA-WebGL-Portable' }
if ([string]::IsNullOrWhiteSpace($OutputZip)) { $OutputZip = Join-Path $PSScriptRoot '..\..\Builds\STOPA-WebGL-Portable.zip' }

$build = (Resolve-Path -LiteralPath $BuildDirectory).ProviderPath
if (!(Test-Path -LiteralPath (Join-Path $build 'index.html') -PathType Leaf)) {
    throw "Missing WebGL build index.html in $build. Run STOPA > Build WebGL in Unity first."
}

$csc = Get-ChildItem "C:\Windows\Microsoft.NET\Framework64\v4.*\csc.exe" |
    Sort-Object FullName -Descending |
    Select-Object -First 1 -ExpandProperty FullName
if (!$csc) {
    throw "Cannot find .NET Framework 4 csc.exe to compile the portable WebGL launcher."
}

$launcherSource = Join-Path $PSScriptRoot 'StopaWebLauncher.cs'
$outDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
$zipPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputZip)

if (Test-Path -LiteralPath $outDir) { Remove-Item -LiteralPath $outDir -Recurse -Force }
if (Test-Path -LiteralPath $zipPath) { Remove-Item -LiteralPath $zipPath -Force }

$gameDir = Join-Path $outDir 'game'
New-Item -ItemType Directory -Path $gameDir -Force | Out-Null

# Copy WebGL build
Get-ChildItem -LiteralPath $build -Force | Copy-Item -Destination $gameDir -Recurse -Force

# Copy licenses
$licenses = Join-Path $PSScriptRoot '..\..\Grafika-zdroje\LICENSES.md'
if (Test-Path -LiteralPath $licenses -PathType Leaf) {
    Copy-Item -LiteralPath $licenses -Destination (Join-Path $outDir 'LICENSES.md') -Force
}

# Compile standalone zero-dependency Windows launcher (.exe)
$exePath = Join-Path $outDir 'Spustit-STOPA.exe'
& $csc /nologo /target:exe /optimize+ /platform:anycpu /out:$exePath $launcherSource
if ($LASTEXITCODE -ne 0) { throw "Failed to compile Spustit-STOPA.exe." }

# Write simple Slovak quickstart note
$readme = @"
STOPA - prenosna WebGL verzia
=============================

Ako spustit hru na lubovolnom Windows PC (bez Unity, bez Pythonu, bez instalacie):
1. Rozbal cely ZIP archiv do lubovolneho priecinka (nespustaj priamo z vnutra ZIPu).
2. Dvojklikni na Spustit-STOPA.exe.
3. Hra sa automaticky otvori v prehliadaci na lokalnej adrese http://127.0.0.1:...
4. Cierne konzolove okno nechaj otvorene pocas hrania. Po skonceni ho zavri.
"@
Set-Content -LiteralPath (Join-Path $outDir 'AKO-SPUSTIT.txt') -Value $readme -Encoding UTF8

# Create ZIP archive
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($outDir, $zipPath, [IO.Compression.CompressionLevel]::Fastest, $true)

$zipInfo = Get-Item -LiteralPath $zipPath
Write-Output ("PORTABLE_DIR=" + $outDir)
Write-Output ("PORTABLE_ZIP=" + $zipPath)
Write-Output ("ZIP_SIZE_MB=" + [math]::Round($zipInfo.Length / 1MB, 1))
