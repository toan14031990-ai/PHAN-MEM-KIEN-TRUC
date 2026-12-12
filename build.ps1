<#
.SYNOPSIS
  Build plugin AutoCAD NhaXuong + chương trình hộp thoại độc lập, đóng gói thư mục tự nạp NhaXuong.bundle.

.DESCRIPTION
  Mặc định: AutoCAD 2025 (.NET 8) – gói này nạp được trên AutoCAD 2025, 2026 và 2027 (2027 chạy .NET 10, vẫn nạp plugin .NET 8).
  Kết quả:
    dist\NhaXuong.bundle\PackageContents.xml
    dist\NhaXuong.bundle\Contents\NhaXuong.AutoCAD.dll (+ thư viện phụ thuộc)
    dist\NhaXuongHopThoai\NhaXuongHopThoai.exe        (hộp thoại chạy không cần AutoCAD, xuất DXF)
  Cần: .NET SDK 8 (https://dotnet.microsoft.com/download), Windows 10/11 x64. Không cần cài AutoCAD để build
  (tham chiếu gói NuGet AutoCAD.NET của Autodesk); có AutoCAD thì có thể dùng DLL thật bằng -AcadDir.

.EXAMPLE
  .\build.ps1                     # AutoCAD 2025 (mặc định), Release
  .\build.ps1 -KiemThu            # chạy toàn bộ test trước khi đóng gói
  .\build.ps1 -AutoCAD 2027       # biên dịch riêng cho 2027 (net10.0-windows, cần .NET SDK 10)
  .\build.ps1 -AcadDir "C:\Program Files\Autodesk\AutoCAD 2025"
#>
[CmdletBinding()]
param(
    [ValidateSet('2025', '2026', '2027')] [string] $AutoCAD = '2025',
    [string] $AcadDir = '',
    [ValidateSet('Release', 'Debug')] [string] $CauHinh = 'Release',
    [switch] $KiemThu
)
$ErrorActionPreference = 'Stop'
$goc = $PSScriptRoot
$dist = Join-Path $goc 'dist'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'

function Buoc($s) { Write-Host "`n== $s" -ForegroundColor Cyan }

Buoc 'Kiểm tra .NET SDK'
$sdk = & dotnet --list-sdks 2>$null
if (-not $sdk) { throw 'Chưa cài .NET SDK. Tải .NET SDK 8 tại https://dotnet.microsoft.com/download rồi chạy lại.' }
$sdk | ForEach-Object { Write-Host "  $_" }
$canSdk = if ($AutoCAD -eq '2027') { 10 } else { 8 }
if (-not ($sdk | Where-Object { [int]($_.Split('.')[0]) -ge $canSdk })) { throw "Cần .NET SDK $canSdk trở lên cho AutoCAD $AutoCAD." }

$thamSo = @("-c", $CauHinh, "-nologo", "-v", "minimal")
switch ($AutoCAD) {
    '2025' { $thamSo += '-p:AcadNuGet=25.0.1' }
    '2026' { $thamSo += '-p:AcadNuGet=25.1.0' }
    '2027' { $thamSo += @('-p:AcadNuGet=26.0.0', '-p:AcadTfm=net10.0-windows') }
}
if ($AcadDir) {
    if (-not (Test-Path (Join-Path $AcadDir 'acmgd.dll'))) { throw "Không thấy acmgd.dll trong '$AcadDir'." }
    $thamSo += "-p:AcadDir=$AcadDir"
}

if ($KiemThu) {
    Buoc 'Chạy test (NhaXuong.Tests, NhaXuong.Structural.Tests)'
    & dotnet test (Join-Path $goc 'tests/NhaXuong.Tests') -c $CauHinh -nologo
    if ($LASTEXITCODE -ne 0) { throw 'Có test không đạt – dừng đóng gói.' }
    & dotnet test (Join-Path $goc 'tests/NhaXuong.Structural.Tests') -c $CauHinh -nologo
    if ($LASTEXITCODE -ne 0) { throw 'Có test không đạt – dừng đóng gói.' }
}

Buoc "Build plugin cho AutoCAD $AutoCAD"
$plugin = Join-Path $goc 'src/NhaXuong.AutoCAD/NhaXuong.AutoCAD.csproj'
$raPlugin = Join-Path $dist 'tam_plugin'
if (Test-Path $raPlugin) { Remove-Item $raPlugin -Recurse -Force }
& dotnet build $plugin @thamSo -o $raPlugin
if ($LASTEXITCODE -ne 0) { throw 'Build plugin thất bại.' }

Buoc 'Đóng gói NhaXuong.bundle'
$bundle = Join-Path $dist 'NhaXuong.bundle'
if (Test-Path $bundle) { Remove-Item $bundle -Recurse -Force }
$contents = New-Item -ItemType Directory -Force (Join-Path $bundle 'Contents')
Copy-Item (Join-Path $raPlugin 'PackageContents.xml') $bundle
Get-ChildItem $raPlugin -File | Where-Object { $_.Name -ne 'PackageContents.xml' } | Copy-Item -Destination $contents
# Phòng hờ: không bao giờ chép DLL của AutoCAD vào gói.
Get-ChildItem $contents -File | Where-Object { $_.Name -match '^(acmgd|acdbmgd|accoremgd|AcWindows|AdWindows|AcCui|AcMr|AcDx|AcTcMgd|AcSeamless|AdUIMgd|AdUiPalettes)\.dll$' } | Remove-Item -Force
Remove-Item $raPlugin -Recurse -Force

Buoc 'Build chương trình hộp thoại độc lập (NhaXuongHopThoai.exe)'
$hop = Join-Path $goc 'src/NhaXuong.HopThoai/NhaXuong.HopThoai.csproj'
$raHop = Join-Path $dist 'NhaXuongHopThoai'
if (Test-Path $raHop) { Remove-Item $raHop -Recurse -Force }
& dotnet build $hop -c $CauHinh -f net8.0-windows -nologo -v minimal -o $raHop
if ($LASTEXITCODE -ne 0) { throw 'Build hộp thoại độc lập thất bại.' }

Buoc 'Xong'
Write-Host "  Gói plugin : $bundle"
Write-Host "  Hộp thoại  : $(Join-Path $raHop 'NhaXuongHopThoai.exe')"
Write-Host "  Cài vào AutoCAD: .\caidat.ps1   (gỡ: .\caidat.ps1 -GoBo)"
