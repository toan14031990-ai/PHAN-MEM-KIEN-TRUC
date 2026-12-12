<#
.SYNOPSIS
  Cài (hoặc gỡ) plugin NhaXuong vào AutoCAD 2025 / 2026 / 2027 theo cơ chế tự nạp ApplicationPlugins.

.DESCRIPTION
  Chép dist\NhaXuong.bundle (do build.ps1 tạo) vào:
    - mặc định, cho người dùng hiện tại (không cần quyền quản trị): %APPDATA%\Autodesk\ApplicationPlugins\NhaXuong.bundle
      AutoCAD hỏi một lần "Load / Always load" (SECURELOAD) – chọn Always load.
    - -TatCaNguoiDung (cần chạy PowerShell bằng quyền Administrator): %ProgramData%\Autodesk\ApplicationPlugins\NhaXuong.bundle
      – thư mục tin cậy sẵn của AutoCAD, không hỏi.
  Mở lại AutoCAD, gõ NHAXUONG.

.EXAMPLE
  .\caidat.ps1
  .\caidat.ps1 -TatCaNguoiDung
  .\caidat.ps1 -GoBo
#>
[CmdletBinding()]
param(
    [switch] $GoBo,
    [switch] $TatCaNguoiDung,
    [string] $Nguon = (Join-Path $PSScriptRoot 'dist/NhaXuong.bundle')
)
$ErrorActionPreference = 'Stop'
$goc = if ($TatCaNguoiDung) { Join-Path $env:ProgramData 'Autodesk\ApplicationPlugins' } else { Join-Path $env:APPDATA 'Autodesk\ApplicationPlugins' }
$dich = Join-Path $goc 'NhaXuong.bundle'

if (Get-Process -Name acad -ErrorAction SilentlyContinue) {
    Write-Warning 'AutoCAD đang chạy: tệp plugin đang bị khoá. Hãy đóng AutoCAD rồi chạy lại.'
    exit 1
}
if ($TatCaNguoiDung) {
    $laAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
    if (-not $laAdmin) { throw 'Cài cho mọi người dùng cần mở PowerShell bằng "Run as administrator".' }
}

if ($GoBo) {
    if (Test-Path $dich) { Remove-Item $dich -Recurse -Force; Write-Host "Đã gỡ $dich" -ForegroundColor Green }
    else { Write-Host "Chưa cài ở $dich." }
    exit 0
}

if (-not (Test-Path (Join-Path $Nguon 'PackageContents.xml'))) { throw "Không thấy gói '$Nguon'. Chạy .\build.ps1 trước." }
$acad = Get-ChildItem 'HKLM:\SOFTWARE\Autodesk\AutoCAD' -ErrorAction SilentlyContinue | ForEach-Object { $_.PSChildName }
if ($acad) { Write-Host "Phiên bản AutoCAD tìm thấy trong registry: $($acad -join ', ') (R25.0 = 2025, R25.1 = 2026, R26.0 = 2027)" }
if ($acad -and -not ($acad | Where-Object { $_ -in @('R25.0', 'R25.1', 'R26.0') })) {
    Write-Warning 'Không thấy AutoCAD 2025/2026/2027. Plugin .NET 8 không nạp được trên AutoCAD 2024 trở về trước (.NET Framework).'
}

New-Item -ItemType Directory -Force $goc | Out-Null
if (Test-Path $dich) { Remove-Item $dich -Recurse -Force }
Copy-Item $Nguon $dich -Recurse
# Bỏ dấu "tải từ Internet" để .NET cho phép nạp DLL.
Get-ChildItem $dich -Recurse -File | Unblock-File
Write-Host "Đã cài vào $dich" -ForegroundColor Green
Write-Host 'Mở AutoCAD, gõ NHAXUONG. Nếu AutoCAD hỏi về tệp chưa tin cậy, chọn "Always load".'
