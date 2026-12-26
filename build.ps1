$ErrorActionPreference = 'Stop'
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path

[string[]]$sources = @(
    (Join-Path $dir 'Localization.cs'),
    (Join-Path $dir 'AudioCore.cs'),
    (Join-Path $dir 'Settings.cs'),
    (Join-Path $dir 'HotkeyManager.cs'),
    (Join-Path $dir 'MainForm.cs'),
    (Join-Path $dir 'Program.cs')
)

$outExe = Join-Path $dir 'EAS.exe'
$icoFile = Join-Path $dir 'eas.ico'
$logoFile = Join-Path $dir 'eas_logo.png'

$provider = New-Object Microsoft.CSharp.CSharpCodeProvider
$params = New-Object System.CodeDom.Compiler.CompilerParameters
$params.GenerateExecutable = $true
$params.GenerateInMemory = $false
$params.OutputAssembly = $outExe
$params.CompilerOptions = '/target:winexe /optimize+ /win32icon:' + $icoFile
$params.ReferencedAssemblies.Add('System.dll') | Out-Null
$params.ReferencedAssemblies.Add('System.Drawing.dll') | Out-Null
$params.ReferencedAssemblies.Add('System.Windows.Forms.dll') | Out-Null

# Embed icon & logo with explicit manifest resource names
$resIco = Join-Path $dir 'EAS.eas.ico'
$resLogo = Join-Path $dir 'EAS.eas_logo.png'
Copy-Item $icoFile $resIco -Force
Copy-Item $logoFile $resLogo -Force

try {
    $params.EmbeddedResources.Add($resIco) | Out-Null
    $params.EmbeddedResources.Add($resLogo) | Out-Null
    $results = $provider.CompileAssemblyFromFile($params, $sources)
}
finally {
    Remove-Item $resIco, $resLogo -Force -ErrorAction SilentlyContinue
}

if ($results.Errors.HasErrors) {
    foreach ($err in $results.Errors) {
        Write-Host $err.ToString() -ForegroundColor Red
    }
    exit 1
}

Write-Host "Erfolgreich kompiliert: $outExe ($((Get-Item $outExe).Length) Bytes)" -ForegroundColor Green
