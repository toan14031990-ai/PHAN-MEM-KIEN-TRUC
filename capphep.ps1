# Đóng gói phần mềm Phân loại hồ sơ cấp phép xây dựng (Windows 10/11 64-bit).
# Yêu cầu cố định: chạy được trên MỌI máy Windows 10/11 x64 mà không cài thêm gì
#   - kèm .NET 8 (self-contained), kèm dữ liệu OCR tiếng Việt (tessdata\vie.traineddata),
#   - kèm thư viện Visual C++ (msvcp140, vcruntime140, vcruntime140_1) mà Tesseract cần, chép từ máy build.
#   .\capphep.ps1            -> kiểm thử rồi đóng gói ra phat-hanh\CapPhep và phat-hanh\CapPhep.zip
#   .\capphep.ps1 -BoQuaTest -> bỏ qua kiểm thử
# Cần .NET 8 SDK trên máy build: https://dotnet.microsoft.com/download/dotnet/8.0
param([switch]$BoQuaTest)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (-not $BoQuaTest) { dotnet test tests\CapPhep.Tests -c Release }
$ra = Join-Path $PSScriptRoot 'phat-hanh\CapPhep'
if (Test-Path $ra) { Remove-Item $ra -Recurse -Force }
# Không dùng PublishSingleFile: Tesseract nạp DLL gốc từ thư mục x64 cạnh CapPhep.exe.
dotnet publish src\CapPhep.UngDung -c Release -r win-x64 --self-contained true -o $ra
dotnet publish src\CapPhep.Cli -c Release -r win-x64 --self-contained true -o $ra
Remove-Item (Join-Path $ra 'x86') -Recurse -Force -ErrorAction SilentlyContinue
Get-ChildItem $ra -Filter *.pdb | Remove-Item
foreach ($dll in 'msvcp140.dll','vcruntime140.dll','vcruntime140_1.dll') {
  $nguon = Join-Path $env:WINDIR "System32\$dll"
  if (-not (Test-Path $nguon)) { throw "Máy build thiếu $dll (cài Visual C++ Redistributable 2015-2022 x64 trên máy build)." }
  Copy-Item $nguon (Join-Path $ra 'x64') -Force
  Copy-Item $nguon $ra -Force
}
if (-not (Test-Path (Join-Path $ra 'tessdata\vie.traineddata'))) { throw 'Thiếu tessdata\vie.traineddata' }
Copy-Item mau\cap_phep\*.json $ra -Force
$zip = Join-Path $PSScriptRoot 'phat-hanh\CapPhep.zip'
if (Test-Path $zip) { Remove-Item $zip }
Compress-Archive -Path "$ra\*" -DestinationPath $zip
Write-Host "Xong: $ra\CapPhep.exe  (gói chép sang máy khác: $zip)"
