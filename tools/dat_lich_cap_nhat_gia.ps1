<#
.SYNOPSIS
  Đặt lịch Windows Task Scheduler tự cập nhật công bố giá vật liệu.
  Mặc định chạy 8:30 các ngày 5, 15, 25 hằng tháng: Sở Xây dựng không công bố cùng một ngày mỗi tháng,
  nên kiểm tra 3 lần/tháng để lấy kỳ mới sớm. Chạy lại khi chưa có kỳ mới thì không làm gì.
.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\dat_lich_cap_nhat_gia.ps1 -Tinh "Bắc Ninh"
  powershell -ExecutionPolicy Bypass -File tools\dat_lich_cap_nhat_gia.ps1 -Xoa      # gỡ lịch
#>
param(
  [string]$Tinh = "Bắc Ninh",
  [string]$Gio = "08:30",
  [string]$Ngay = "5,15,25",
  [string]$TenTac = "NhaXuong - Cap nhat cong bo gia",
  [switch]$Xoa
)
if ($Xoa) { schtasks /Delete /TN $TenTac /F; exit $LASTEXITCODE }
$script = Join-Path $PSScriptRoot "cap_nhat_gia.ps1"
$lenh = "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$script`" -Tinh `"$Tinh`""
# /IT: chỉ chạy khi người dùng đang đăng nhập, để hiện được hộp thông báo.
schtasks /Create /TN $TenTac /TR $lenh /SC MONTHLY /D $Ngay /ST $Gio /IT /F
if ($LASTEXITCODE -eq 0) {
  Write-Output "Đã đặt lịch '$TenTac': $Gio các ngày $Ngay hằng tháng, tỉnh $Tinh."
  Write-Output "Chạy thử ngay: schtasks /Run /TN `"$TenTac`""
}
exit $LASTEXITCODE
