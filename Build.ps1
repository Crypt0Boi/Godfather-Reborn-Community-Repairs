# Build the community installer itself on x64 Windows. Does not install or run the game.
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $payload = Join-Path $PSScriptRoot 'payload.pyz'
    if (Test-Path -LiteralPath $payload) { Remove-Item -LiteralPath $payload }
    [System.IO.Compression.ZipFile]::CreateFromDirectory((Join-Path $PSScriptRoot 'payload'),$payload)
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    & $compiler /nologo /optimize+ /target:winexe /platform:x64 /codepage:65001 /win32manifest:setup.manifest /resource:payload.pyz,payload /resource:Guide.txt,Guide /resource:Credits.txt,Credits /out:Reborn-Community-Repairs-v4.exe Core.cs App.cs
    if ($LASTEXITCODE) { throw 'Compilation failed.' }
    Get-FileHash -Algorithm SHA256 -LiteralPath 'Reborn-Community-Repairs-v4.exe'
} finally { Pop-Location }
