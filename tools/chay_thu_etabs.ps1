# Mốc 11 – CHẠY THỬ KẾT NỐI ETABS API trên máy Windows có ETABS (22 trở lên).
# Cách dùng (PowerShell, tại thư mục gốc kho mã):
#   powershell -ExecutionPolicy Bypass -File tools\chay_thu_etabs.ps1 [-Etabs "C:\Program Files\Computers and Structures\ETABS 22"] [-Mau mau1_thep_1nhip_24x72]
# Các bước: build → chạy bộ giả lập (kiểm tra bản build) → khung phẳng (đối chiếu số liệu) → không gian + thiết kế + cập nhật tiết diện.
# Mọi đầu ra + nhật ký nằm trong chay_thu_etabs\<ngày giờ>\ – gửi lại cả thư mục này.
param(
    [string]$Etabs = "C:\Program Files\Computers and Structures\ETABS 22",
    [string]$Mau = "mau1_thep_1nhip_24x72",
    [switch]$An
)
$ErrorActionPreference = "Stop"
$goc = Split-Path -Parent $PSScriptRoot
Set-Location $goc
$dll = Join-Path $Etabs "ETABSv1.dll"
$exe = Join-Path $Etabs "ETABS.exe"
if (-not (Test-Path $dll)) { Write-Error "Không thấy $dll – sửa tham số -Etabs (thư mục cài ETABS)." }
$ra = Join-Path $goc ("chay_thu_etabs\" + (Get-Date -Format "yyyyMMdd_HHmm"))
New-Item -ItemType Directory -Force -Path $ra | Out-Null
$log = Join-Path $ra "nhat_ky.txt"
function Ghi($s) { $s | Tee-Object -FilePath $log -Append }

Ghi "== Máy: $env:COMPUTERNAME, Windows $([Environment]::OSVersion.VersionString), .NET: $(dotnet --version)"
Ghi "== ETABS: $exe (phiên bản tệp $((Get-Item $exe).VersionInfo.FileVersion)), API: $dll ($((Get-Item $dll).VersionInfo.FileVersion))"

# Cấu hình riêng cho lần chạy: chép etabs.json mặc định, điền đường dẫn
$cfg = Get-Content "src\NhaXuong.Structural\CauHinh\etabs.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$cfg.duongDanDll = $dll
$cfg.duongDanExe = $exe
if ($An) { $cfg.hienCuaSo = $false }
$tepCfg = Join-Path $ra "etabs.json"
$cfg | ConvertTo-Json -Depth 10 | Set-Content -Path $tepCfg -Encoding UTF8
Ghi "== Cấu hình: $tepCfg"

Ghi "== 1. Build"
dotnet build NhaXuong.sln -c Release 2>&1 | Tee-Object -FilePath $log -Append | Select-String -Pattern "error|Error\(s\)|Warn" | Out-Host
$nx = "src\NhaXuong.Cli\bin\Release\net8.0\nhaxuong.exe"
$json = "mau\ket_qua_moc8\$($Mau)_KC_A1_DA-THIET-KE.json"

function Chay($ten, [string[]]$thamSo) {
    Ghi "== $ten : nhaxuong $($thamSo -join ' ')"
    $t = Measure-Command { & $nx @thamSo 2>&1 | Tee-Object -FilePath $log -Append | Out-Host }
    Ghi "   mã thoát $LASTEXITCODE, $([math]::Round($t.TotalSeconds,1)) s"
}

Chay "2. Bộ giả lập (kiểm tra bản build, không cần ETABS)" @("etabs-run", $json, "--gia-lap", "--pham-vi", "khung-phang", "--xuat", (Join-Path $ra "gia_lap"))
Chay "3. ETABS – khung phẳng, chỉ phân tích (đối chiếu số liệu)" @("etabs-run", $json, "--cau-hinh-etabs", $tepCfg, "--pham-vi", "khung-phang", "--chi-phan-tich", "--xuat", (Join-Path $ra "etabs"))
Chay "4. ETABS – không gian + thiết kế + cập nhật tiết diện" @("etabs-run", $json, "--cau-hinh-etabs", $tepCfg, "--cap-nhat", "--xuat", (Join-Path $ra "etabs"))
Ghi "== Xong. Gửi lại thư mục $ra (nhat_ky.txt, etabs\*_ETABS-BAO-CAO.md, *.csv, *.json; tệp .edb nếu cần xem)."
