param(
    [string]$UnityExe = ""
)

$ProjectRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)

if ([string]::IsNullOrWhiteSpace($UnityExe)) {
    $Candidates = Get-ChildItem `
        "C:\Program Files\Unity\Hub\Editor\*\Editor\Unity.exe", `
        "D:\Unity\*\Editor\Unity.exe", `
        "D:\Unity\Hub\Editor\*\Editor\Unity.exe" `
        -ErrorAction SilentlyContinue |
        Sort-Object FullName -Descending
    if ($Candidates.Count -gt 0) {
        $UnityExe = $Candidates[0].FullName
    }
}

if ([string]::IsNullOrWhiteSpace($UnityExe) -or -not (Test-Path $UnityExe)) {
    Write-Host "ERROR: Unity Editor (2022.3 LTS with Android Build Support) was not found." -ForegroundColor Red
    Write-Host "Install Unity 2022.3 LTS + Android Build Support via Unity Hub, or pass -UnityExe 'C:\path\to\Unity.exe'." -ForegroundColor Yellow
    exit 1
}

$LogPath = Join-Path $ProjectRoot "Builds\unity-apk-build.log"
$DesktopApk = "C:\Users\thena\Desktop\MedVision_AR.apk"
New-Item -ItemType Directory -Force -Path (Split-Path $LogPath) | Out-Null

Write-Host "Building MedVision_AR.apk using: $UnityExe" -ForegroundColor Cyan
& $UnityExe -batchmode -quit -projectPath $ProjectRoot -executeMethod ARMedicalAnatomy.Editor.AndroidCLIBuilder.BuildApkBatch -logFile $LogPath

if ($LASTEXITCODE -eq 0 -and (Test-Path $DesktopApk)) {
    Write-Host "SUCCESS! APK created at: $DesktopApk" -ForegroundColor Green
} else {
    Write-Host "Build failed. Check log: $LogPath" -ForegroundColor Red
    exit 1
}
