param([switch]$Test)
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$null = New-Item -ItemType Directory -Path 'dist' -Force
$options = @('/nologo','/codepage:65001','/langversion:5','/optimize+','/platform:x64','/warn:4','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Web.Extensions.dll','/r:System.Core.dll')
if ($Test) {
    $null = New-Item -ItemType Directory -Path 'assets' -Force
    & $compiler @options /out:dist\Check.exe /main:Luma.Check tests\*.cs src\*.cs
    if ($LASTEXITCODE -eq 0) { & .\dist\Check.exe }
} else {
    & $compiler @options /target:winexe /out:dist\Luma.exe /win32icon:assets\Luma.ico src\*.cs
}
exit $LASTEXITCODE
