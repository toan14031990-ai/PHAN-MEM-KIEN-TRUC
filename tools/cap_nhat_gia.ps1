<#
.SYNOPSIS
  Chạy cập nhật công bố giá vật liệu một lần và hiện thông báo nếu có kỳ mới.
  Được Task Scheduler gọi theo lịch (xem dat_lich_cap_nhat_gia.ps1); chạy tay cũng được.
.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\cap_nhat_gia.ps1 -Tinh "Bắc Ninh"
#>
param(
  [string]$Tinh = "Bắc Ninh",
  [string]$NhaXuong = (Join-Path $PSScriptRoot "..\publish\nhaxuong.exe"),
  [string]$Kho = (Join-Path $PSScriptRoot "..\du_lieu\gia"),
  [switch]$KhongThongBao
)
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
if (-not (Test-Path $NhaXuong)) {
  Write-Error "Không thấy $NhaXuong. Chạy trước: dotnet publish src/NhaXuong.Cli -c Release -o publish"
  exit 2
}
$ra = & $NhaXuong gia cap-nhat --tinh $Tinh --kho $Kho 2>&1 | Out-String
$ma = $LASTEXITCODE
Write-Output $ra

if ($KhongThongBao) { exit $ma }
$tieuDe = "Công bố giá $Tinh"
$noiDung = $null
switch ($ma) {
  10 { $noiDung = "Đã tải và nhập công bố giá kỳ mới.`n`n$ra" }
  11 { $noiDung = "Đã nhập kỳ mới, CÓ DÒNG CẦN CHỌN MÃ VẬT TƯ.`nMở tệp *_can_chon.csv, điền cột chon_ma rồi chạy: nhaxuong gia chon <tệp>`n`n$ra" }
  2  { $noiDung = "Cập nhật gặp lỗi, xem nhật ký: $Kho`n`n$ra" }
}
if ($noiDung) {
  try { (New-Object -ComObject WScript.Shell).Popup($noiDung, 0, $tieuDe, 64) | Out-Null } catch { }
  if ($ma -eq 11) {
    $tep = Get-ChildItem -Path $Kho -Recurse -Filter "*_can_chon.csv" | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($tep) { Start-Process $tep.FullName }
  }
}
exit $ma
