[CmdletBinding(DefaultParameterSetName = 'Signed')]
param(
    [Parameter(Mandatory)]
    [string] $BuildDirectory,

    [Parameter(Mandatory)]
    [string] $OutputZip,

    [Parameter(ParameterSetName = 'Signed')]
    [ValidatePattern('^[A-Fa-f0-9]{40}$')]
    [string] $SigningThumbprint,

    [Parameter(Mandatory, ParameterSetName = 'Preview')]
    [switch] $UnsignedPreview
)

$ErrorActionPreference = 'Stop'
$build = (Resolve-Path -LiteralPath $BuildDirectory).ProviderPath
$zip = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputZip)
if (Test-Path -LiteralPath $zip) { throw "Output already exists: $zip" }
$outputDirectory = [IO.Path]::GetDirectoryName($zip)
if (!(Test-Path -LiteralPath $outputDirectory -PathType Container)) {
    throw "Output directory does not exist: $outputDirectory"
}
$archive = Join-Path $outputDirectory ('stopa-' + [guid]::NewGuid() + '.tmp')

foreach ($required in 'STOPA.exe', 'UnityPlayer.dll', 'STOPA_Data/globalgamemanagers') {
    if (!(Test-Path -LiteralPath (Join-Path $build $required) -PathType Leaf)) {
        throw "Missing Windows build file: $required"
    }
}

$sdkBin = Get-ChildItem "${env:ProgramFiles(x86)}/Windows Kits/10/bin/*/x64/mt.exe" |
    Sort-Object { [version] $_.Directory.Parent.Name } -Descending |
    Select-Object -First 1 -ExpandProperty DirectoryName
if (!$sdkBin) { throw 'Install Windows SDK tools (mt.exe and SignTool).' }

$temp = Join-Path ([IO.Path]::GetTempPath()) ('stopa-package-' + [guid]::NewGuid())
$stage = Join-Path $temp 'player'
New-Item -ItemType Directory -Path $stage -Force | Out-Null
try {
    Get-ChildItem -LiteralPath $build -Force | Copy-Item -Destination $stage -Recurse -Force
    $licenses = Join-Path $PSScriptRoot '../../Grafika-zdroje/LICENSES.md'
    Copy-Item -LiteralPath $licenses -Destination (Join-Path $stage 'LICENSES.md') -Force
    $exe = Join-Path $stage 'STOPA.exe'
    $manifest = Join-Path $temp 'player.manifest'
    & (Join-Path $sdkBin 'mt.exe') '-nologo' "-inputresource:$exe;#1" "-out:$manifest"
    if ($LASTEXITCODE -ne 0) { throw 'Cannot read the embedded player manifest.' }
    [xml] $xml = Get-Content -Raw -LiteralPath $manifest
    $level = $xml.SelectSingleNode("//*[local-name()='requestedExecutionLevel']")
    if ($null -eq $level -or $level.level -ne 'asInvoker' -or $level.uiAccess -ne 'false') {
        throw 'STOPA.exe must request asInvoker with uiAccess=false.'
    }

    if (!$UnsignedPreview) {
        $signTool = Join-Path $sdkBin 'signtool.exe'
        if ($SigningThumbprint) {
            & $signTool sign /sha1 $SigningThumbprint /fd SHA256 /tr https://timestamp.digicert.com /td SHA256 $exe
            if ($LASTEXITCODE -ne 0) { throw 'STOPA.exe signing failed.' }
        }
        $signature = Get-AuthenticodeSignature -LiteralPath $exe
        if ($signature.Status -ne 'Valid' -or !$signature.TimeStamperCertificate) {
            throw 'A trusted timestamped Authenticode signature is required. Supply the team signing certificate thumbprint.'
        }
        & $signTool verify /pa /tw $exe
        if ($LASTEXITCODE -ne 0) { throw 'STOPA.exe signature verification failed.' }
    }

    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($stage, $archive)
    [IO.File]::Move($archive, $zip)
    Get-FileHash -LiteralPath $zip -Algorithm SHA256
} finally {
    if (Test-Path -LiteralPath $archive) { Remove-Item -LiteralPath $archive -Force }
    $tempRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd([IO.Path]::DirectorySeparatorChar)
    $resolvedTemp = (Resolve-Path -LiteralPath $temp).ProviderPath
    if ([IO.Path]::GetDirectoryName($resolvedTemp) -eq $tempRoot -and
        [IO.Path]::GetFileName($resolvedTemp) -match '^stopa-package-[a-f0-9-]{36}$') {
        Remove-Item -LiteralPath $resolvedTemp -Recurse -Force
    }
}
