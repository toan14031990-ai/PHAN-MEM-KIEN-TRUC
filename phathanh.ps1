<#
.SYNOPSIS
  Phát hành một bản mới: mọi máy đã cài sẽ tự tải về và chuyển sang bản này ở lần mở AutoCAD kế tiếp.

.DESCRIPTION
  1. Ghi số phiên bản vào Directory.Build.props, chạy test, build (build.ps1 -KiemThu).
  2. Đóng gói NhaXuong_<bản>.zip (máy đã cài tự tải) và NhaXuong_CaiDat.exe (gửi cho người mới, tên tệp không đổi nên đường dẫn tải không đổi).
  3. Ghi cả hai và latest.json vào thư mục nhaxuong của kho phát hành an-update (công khai, dùng chung với ANDROMEDA; không đụng tệp của ANDROMEDA).
  4. Có -Day thì commit và đẩy lên kho phát hành. Từ lúc này các máy bắt đầu nhận bản mới. Không có -Day thì chỉ chuẩn bị tệp để xem trước.

.PARAMETER KhoPhatHanh
  Bản clone của https://github.com/toan14031990-ai/an-update

.EXAMPLE
  .\phathanh.ps1 -PhienBan 0.15.0 -GhiChu "Thêm mặt cắt C-C" -KhoPhatHanh ..\an-update -Day
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [ValidatePattern('^\d+\.\d+\.\d+$')] [string] $PhienBan,
    [Parameter(Mandatory)] [string] $GhiChu,
    [Parameter(Mandatory)] [string] $KhoPhatHanh,
    [switch] $Day
)
$ErrorActionPreference = 'Stop'
$goc = $PSScriptRoot
$dist = Join-Path $goc 'dist'
$diaChi = 'https://raw.githubusercontent.com/toan14031990-ai/an-update/main/nhaxuong/'
if (-not (Test-Path (Join-Path $KhoPhatHanh '.git'))) { throw "'$KhoPhatHanh' không phải bản clone của kho an-update." }
$kho = (Resolve-Path $KhoPhatHanh).Path
function ChayGit { & git -C $kho @args; if ($LASTEXITCODE -ne 0) { throw "git $($args -join ' ') lỗi." } }
if ((& git -C $kho remote get-url origin) -notmatch 'toan14031990-ai/an-update(\.git)?/?$') { throw "'$kho' không trỏ tới kho toan14031990-ai/an-update." }
ChayGit pull --ff-only --quiet

$ra = Join-Path $kho 'nhaxuong'
$tepMoi = Join-Path $ra 'latest.json'
$banCu = $null
if (Test-Path $tepMoi) {
    $banCu = (Get-Content $tepMoi -Raw -Encoding UTF8 | ConvertFrom-Json).version
    # Máy người dùng chỉ nhận bản có số lớn hơn.
    if ([version]$PhienBan -le [version]$banCu) { throw "Bản đang phát hành là $banCu. Số phiên bản mới phải lớn hơn." }
}

$props = Join-Path $goc 'Directory.Build.props'
[IO.File]::WriteAllText($props, ([IO.File]::ReadAllText($props) -replace '<Version>[^<]*</Version>', "<Version>$PhienBan</Version>"))
& (Join-Path $goc 'build.ps1') -KiemThu

$bundle = Join-Path $dist 'NhaXuong.bundle'
foreach ($r in 'R21', 'R25') {
    if (-not (Test-Path (Join-Path $bundle "Contents/$PhienBan/$r/NhaXuong.AutoCAD.dll"))) { throw "Gói thiếu bản $r." }
}
if (-not (Test-Path (Join-Path $bundle "Contents/$PhienBan/Revit2026/NhaXuong.Revit.dll"))) { throw 'Gói thiếu add-in Revit.' }
$tenZip = "NhaXuong_$PhienBan.zip"
$zip = Join-Path $dist $tenZip
if (Test-Path $zip) { Remove-Item $zip }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($bundle, $zip)

Write-Host "`n== Build bộ cài" -ForegroundColor Cyan
$raCai = Join-Path $dist 'CaiDat'
& dotnet build (Join-Path $goc 'src/NhaXuong.CaiDat/NhaXuong.CaiDat.csproj') -c Release -nologo -v minimal "-p:GoiZip=$zip" -o $raCai
if ($LASTEXITCODE -ne 0) { throw 'Build bộ cài thất bại.' }

New-Item -ItemType Directory -Force $ra | Out-Null
# Giữ lại gói của bản liền trước cho máy đang tải dở, bỏ các gói cũ hơn.
Get-ChildItem $ra -Filter 'NhaXuong_*.zip' | Where-Object { $_.Name -ne "NhaXuong_$banCu.zip" } | Remove-Item
Copy-Item $zip $ra -Force
Copy-Item (Join-Path $raCai 'NhaXuong_CaiDat.exe') $ra -Force
$tt = [ordered]@{ version = $PhienBan; url = $diaChi + $tenZip; sha256 = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant(); notes = $GhiChu }
[IO.File]::WriteAllText($tepMoi, ($tt | ConvertTo-Json))

Write-Host "`n== Đã chuẩn bị bản $PhienBan trong $ra" -ForegroundColor Green
if ($Day) {
    ChayGit add -A nhaxuong
    ChayGit commit --quiet -m "NHA XUONG $PhienBan"
    ChayGit push --quiet
    Write-Host "Đã phát hành. Người mới tải bộ cài ở: ${diaChi}NhaXuong_CaiDat.exe"
    Write-Host 'Nhớ commit Directory.Build.props (số phiên bản) vào kho mã.'
}
else { Write-Host 'Chưa đẩy lên. Chạy lại với -Day để phát hành.' }
