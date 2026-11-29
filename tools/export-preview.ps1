param(
    [string]$SourcePath = 'artwork/Preview-source.png',
    [string]$DestinationPath = 'About/Preview.png'
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
Add-Type -AssemblyName System.Drawing
$source = [Drawing.Image]::FromFile((Resolve-ProjectPath $SourcePath))
try {
    $bitmap = [Drawing.Bitmap]::new(768, 768, [Drawing.Imaging.PixelFormat]::Format24bppRgb)
    try {
        $graphics = [Drawing.Graphics]::FromImage($bitmap)
        try {
            $graphics.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
            $graphics.DrawImage($source, [Drawing.Rectangle]::new(0, 0, 768, 768))
        } finally { $graphics.Dispose() }
        $destination = Resolve-ProjectPath $DestinationPath
        $bitmap.Save($destination, [Drawing.Imaging.ImageFormat]::Png)
    } finally { $bitmap.Dispose() }
} finally { $source.Dispose() }
$file = Get-Item -LiteralPath $destination
if ($file.Length -ge 1000000) { throw 'Preview exceeds the conservative 1,000,000 byte budget.' }
Write-Host "Preview : $destination ($($file.Length) octets)"
