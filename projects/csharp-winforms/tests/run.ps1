param([string]$MSBuild)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (-not $MSBuild) {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    $MSBuild = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
}
if (-not $MSBuild -or -not (Test-Path -LiteralPath $MSBuild)) { throw 'MSBuild not found' }
$compiler = Join-Path (Split-Path -Parent $MSBuild) 'Roslyn\csc.exe'
$solutions = @(Get-ChildItem -Path "$root\*\*.sln" -File | Sort-Object Name)
if ($solutions.Count -eq 0) { throw 'No solutions found' }
$common = @('/nologo','/t:Rebuild','/p:Configuration=Release','/p:Platform=Any CPU','/p:UseSharedCompilation=false','/v:quiet','/nodeReuse:false')
$dialogs = Join-Path $PSScriptRoot 'Dialogs.targets'
foreach ($sln in $solutions) {
    & $MSBuild $sln.FullName @common
    if ($LASTEXITCODE) { throw "Release failed: $($sln.Name)" }
    $source = Join-Path $sln.DirectoryName "$($sln.BaseName)\Form1.cs"
    if (Select-String -LiteralPath $source -Pattern 'MessageBox\.Show\(' -Quiet) {
        & $MSBuild $sln.FullName @common "/p:CustomAfterMicrosoftCommonTargets=$dialogs" '/p:OutputPath=bin\DialogTests/' '/p:IntermediateOutputPath=obj\DialogTests/'
        if ($LASTEXITCODE) { throw "Dialog build failed: $($sln.Name)" }
    }
    Write-Host "BUILD $($sln.Name)"
}
$runner = Join-Path ([System.IO.Path]::GetTempPath()) ("WinFormsChecks-" + [guid]::NewGuid() + ".exe")
try {
    & $compiler /nologo /utf8output /codepage:65001 "/out:$runner" /r:System.Windows.Forms.dll /r:System.Drawing.dll "$PSScriptRoot\Checks.cs"
    if ($LASTEXITCODE) { throw 'Test compilation failed' }
    foreach ($mode in 'Release','DialogTests') {
        & $runner $root $mode
        if ($LASTEXITCODE) { throw "Tests failed: $mode" }
    }
} finally {
    if (Test-Path -LiteralPath $runner) { Remove-Item -LiteralPath $runner }
}
