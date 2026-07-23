param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "src\NitroxNoFoodDecay\NitroxNoFoodDecay.csproj"
$output = Join-Path $root "src\NitroxNoFoodDecay\bin\$Configuration\net472\NitroxNoFoodDecay.dll"
$dist = Join-Path $root "dist"
$pluginDirectory = Join-Path $dist "plugins\NitroxNoFoodDecay"
$looseDll = Join-Path $pluginDirectory "NitroxNoFoodDecay.dll"
$archive = Join-Path $dist "NitroxNoFoodDecay-1.0.0.zip"

dotnet build $project --configuration $Configuration

New-Item -ItemType Directory -Path $pluginDirectory -Force | Out-Null
Copy-Item -LiteralPath $output -Destination $looseDll -Force

if (Test-Path -LiteralPath $archive)
{
    Remove-Item -LiteralPath $archive -Force
}

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$zip = [System.IO.Compression.ZipFile]::Open(
    $archive,
    [System.IO.Compression.ZipArchiveMode]::Create)

try
{
    $entry = $zip.CreateEntry(
        "plugins/NitroxNoFoodDecay/NitroxNoFoodDecay.dll",
        [System.IO.Compression.CompressionLevel]::Optimal)
    $entry.LastWriteTime = [DateTimeOffset]::new(
        1980, 1, 1, 0, 0, 0, [TimeSpan]::Zero)

    $inputStream = [System.IO.File]::OpenRead($looseDll)
    $outputStream = $entry.Open()

    try
    {
        $inputStream.CopyTo($outputStream)
    }
    finally
    {
        $outputStream.Dispose()
        $inputStream.Dispose()
    }
}
finally
{
    $zip.Dispose()
}

Write-Host "Created $archive"
