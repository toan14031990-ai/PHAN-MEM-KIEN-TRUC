# Build phần mềm Phân loại hồ sơ cấp phép xây dựng (Windows 10/11).
#   .\capphep.ps1            -> chạy kiểm thử rồi đóng gói ra thư mục phat-hanh\CapPhep (một tệp CapPhep.exe, không cần cài .NET)
#   .\capphep.ps1 -BoQuaTest -> bỏ qua kiểm thử
# Cần .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
param([switch]$BoQuaTest)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (-not $BoQuaTest) { dotnet test tests\CapPhep.Tests -c Release }
$ra = Join-Path $PSScriptRoot 'phat-hanh\CapPhep'
dotnet publish src\CapPhep.UngDung -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o $ra
dotnet publish src\CapPhep.Cli -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o $ra
Copy-Item mau\cap_phep\*.json $ra -Force
Write-Host "Xong: $ra\CapPhep.exe"
# Gói nhận dạng chữ tiếng Việt cho GCN bản scan (PowerShell quyền Administrator, chỉ cần một lần):
#   Add-WindowsCapability -Online -Name "Language.OCR~~~vi-VN~0.0.1.0"
