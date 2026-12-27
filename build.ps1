<#
.SYNOPSIS
  Build plugin AutoCAD NhaXuong + chương trình hộp thoại độc lập, đóng gói thư mục tự nạp NhaXuong.bundle.

.DESCRIPTION
  Gói gồm hai bản plugin, AutoCAD tự chọn theo phiên bản (PackageContents.xml):
    - .NET 8 (mặc định AutoCAD 2025) → Contents\<bản>\R25 – nạp trên AutoCAD 2025, 2026, 2027 (2027 chạy .NET 10, vẫn nạp plugin .NET 8);
    - .NET Framework 4.8 (gói AutoCAD.NET 21.0.2) → Contents\<bản>\R21 – nạp trên AutoCAD 2017–2024 (đã chạy thử trên AutoCAD 2023).
  Kết quả (<bản> = Version trong Directory.Build.props; mỗi bản một thư mục để cập nhật được khi AutoCAD đang mở):
    dist\NhaXuong.bundle\PackageContents.xml
    dist\NhaXuong.bundle\Contents\<bản>\R25\NhaXuong.AutoCAD.dll, Contents\<bản>\R21\NhaXuong.AutoCAD.dll (+ thư viện phụ thuộc)
    dist\NhaXuong.bundle\Contents\<bản>\Revit2026\NhaXuong.Revit.dll   (add-in Revit 2026, bộ cài trỏ Revit vào đây)
    dist\NhaXuongHopThoai\NhaXuongHopThoai.exe        (hộp thoại chạy không cần AutoCAD, xuất DXF)
  Cần: .NET SDK 8 (https://dotnet.microsoft.com/download), Windows 10/11 x64. Không cần cài AutoCAD để build
  (tham chiếu gói NuGet AutoCAD.NET của Autodesk); có AutoCAD thì có thể dùng DLL thật bằng -AcadDir.

.EXAMPLE
  .\build.ps1                     # AutoCAD 2025 (mặc định), Release
  .\build.ps1 -KiemThu            # chạy toàn bộ test trước khi đóng gói
  .\build.ps1 -AutoCAD 2027       # biên dịch riêng cho 2027 (net10.0-windows, cần .NET SDK 10)
  .\build.ps1 -AcadDir "C:\Program Files\Autodesk\AutoCAD 2025"
  .\build.ps1 -KhongNet48        # bỏ bản AutoCAD 2017–2024
#>
[CmdletBinding()]
param(
    [ValidateSet('2025', '2026', '2027')] [string] $AutoCAD = '2025',
    [string] $AcadDir = '',
    [ValidateSet('Release', 'Debug')] [string] $CauHinh = 'Release',
    [switch] $KiemThu,
    [switch] $KhongNet48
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

# Mã ứng dụng của máy chủ tài khoản không nằm trong kho mã; thiếu thì bản cài không đăng nhập được.
if (-not $env:NHAXUONG_MA_UNG_DUNG -and -not (Test-Path (Join-Path $goc 'ma_ung_dung.txt'))) {
    throw "Thiếu mã ứng dụng. Tạo tệp ma_ung_dung.txt ở thư mục gốc, ghi giá trị APP_TOKEN trong may_chu/wrangler.toml của kho andromeda."
}

if ($KiemThu) {
    Buoc 'Chạy test'
    foreach ($t in 'NhaXuong.Revit.Tests', 'NhaXuong.DuToan.Tests', 'NhaXuong.DuToan.MoHinh.Tests', 'NhaXuong.Tests', 'NhaXuong.Structural.Tests') {
        & dotnet test (Join-Path $goc "tests/$t") -c $CauHinh -nologo
        if ($LASTEXITCODE -ne 0) { throw "Có test không đạt ($t) – dừng đóng gói." }
    }
}

$plugin = Join-Path $goc 'src/NhaXuong.AutoCAD/NhaXuong.AutoCAD.csproj'
$bundle = Join-Path $dist 'NhaXuong.bundle'
$phienBan = ([xml](Get-Content (Join-Path $goc 'Directory.Build.props') -Raw -Encoding UTF8)).SelectSingleNode('//Version').InnerText
if (Test-Path $bundle) { Remove-Item $bundle -Recurse -Force }
New-Item -ItemType Directory -Force (Join-Path $bundle 'Contents') | Out-Null

function DongGoi([string] $ten, [string[]] $thamSoBuild, [string] $thuMucCon) {
    Buoc "Build plugin $ten"
    $raPlugin = Join-Path $dist 'tam_plugin'
    if (Test-Path $raPlugin) { Remove-Item $raPlugin -Recurse -Force }
    & dotnet build $plugin @thamSoBuild -o $raPlugin
    if ($LASTEXITCODE -ne 0) { throw "Build plugin $ten thất bại." }
    $contents = New-Item -ItemType Directory -Force (Join-Path $bundle "Contents\$phienBan\$thuMucCon")
    $xml = [IO.File]::ReadAllText((Join-Path $raPlugin 'PackageContents.xml')).Replace('{PHIENBAN}', $phienBan)
    [IO.File]::WriteAllText((Join-Path $bundle 'PackageContents.xml'), $xml)
    Get-ChildItem $raPlugin -File | Where-Object { $_.Name -ne 'PackageContents.xml' -and $_.Extension -ne '.pdb' } | Copy-Item -Destination $contents
    # Phòng hờ: không bao giờ chép DLL của AutoCAD vào gói.
    Get-ChildItem $contents -File | Where-Object { $_.Name -match '^(acmgd|acdbmgd|accoremgd|AcWindows|AdWindows|AcCui|AcMr|AcDx|AcTcMgd|AcSeamless|AdUIMgd|AdUiPalettes)\.dll$' } | Remove-Item -Force
    Remove-Item $raPlugin -Recurse -Force
}

DongGoi "AutoCAD $AutoCAD (.NET)" $thamSo 'R25'
if (-not $KhongNet48 -and -not $AcadDir) {
    DongGoi 'AutoCAD 2017–2024 (.NET Framework 4.8)' @("-c", $CauHinh, "-nologo", "-v", "minimal", '-p:AcadTfm=net48', '-p:AcadNuGet=21.0.2') 'R21'
}

Buoc 'Build add-in Revit 2026'
# Chú thích nhãn hiệu; thư viện .NET theo MIT, Apache 2.0; mẫu xe theo CC BY 4.0, cây và three.js theo MIT: người nhận gói phải đọc được nguồn và giấy phép.
$giayPhep = foreach ($t in 'giay-phep/nhan-hieu.txt', 'giay-phep/thu-vien.txt', 'src/NhaXuong.SketchUp/mau/NGUON.md', 'src/NhaXuong.VideoThiCong/web/giay-phep.txt') { [IO.File]::ReadAllText((Join-Path $PSScriptRoot $t)) }
[IO.File]::WriteAllText((Join-Path $bundle "Contents/$phienBan/GIAY-PHEP.txt"), ($giayPhep -join "`n`n"))
$raRevit = Join-Path $bundle "Contents/$phienBan/Revit2026"
& dotnet build (Join-Path $goc 'src/NhaXuong.Revit/NhaXuong.Revit.csproj') -c $CauHinh -nologo -v minimal -o $raRevit
if ($LASTEXITCODE -ne 0) { throw 'Build add-in Revit thất bại.' }
# Phòng hờ: không bao giờ chép DLL của Revit vào gói.
Get-ChildItem $raRevit -File -Recurse | Where-Object { $_.Extension -eq '.pdb' -or $_.Name -match '^(RevitAPI|RevitAPIUI|AdWindows|UIFramework)\.dll$' } | Remove-Item -Force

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
