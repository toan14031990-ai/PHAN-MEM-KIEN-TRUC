# Hướng dẫn kết nối ETABS API hai chiều (mốc 11)

Lệnh `nhaxuong etabs-run <file.json>` mở ETABS qua **CSI OAPI**, dựng mô hình kết cấu **trực tiếp từ dữ liệu nội bộ** (không qua `.e2k`),
gán tải + tổ hợp, lưu `.edb`, chạy phân tích, chạy thiết kế thép / BTCT, đọc kết quả về, so với phần mềm và đồng bộ tiết diện.

> **Công cụ hỗ trợ thiết kế:** kỹ sư có chứng chỉ hành nghề kiểm tra và ký. ETABS không có tiêu chuẩn thép TCVN 5575, nên tỉ số
> thiết kế thép của ETABS chỉ để đối chiếu; quyết định theo TCVN vẫn là của phần mềm (lệnh `thietke`) và kỹ sư.

## 1. Yêu cầu

| Thứ cần | Ghi chú |
|---|---|
| Windows 10/11 x64 | ETABS chỉ chạy trên Windows. |
| ETABS **22 trở lên**, có bản quyền | ETABS 22+ phát hành `ETABSv1.dll` dạng .NET Standard 2.0 – nạp được thẳng từ `nhaxuong` (.NET 8). ETABS 21 trở về trước chỉ có thư viện COM cho .NET Framework: xem mục 6. |
| .NET 8 SDK | `dotnet --version` ≥ 8.0. |
| Đã mở ETABS bằng tay ít nhất một lần | Để ETABS đăng ký COM (ProgID `CSI.ETABS.API.ETABSObject`). Nếu báo lỗi tạo đối tượng: chạy ETABS một lần bằng *Run as administrator*, hoặc điền `duongDanExe`. |

## 2. Build

```powershell
git checkout <nhánh mốc 11>
dotnet build NhaXuong.sln -c Release
# lệnh: src\NhaXuong.Cli\bin\Release\net8.0\nhaxuong.exe
```

Bản build **không** tham chiếu `ETABSv1.dll` lúc biên dịch – thư viện được nạp lúc chạy theo đường dẫn trong cấu hình, nên một bản
`nhaxuong` dùng được cho nhiều bản ETABS và build được cả trên máy không có ETABS.

## 3. Cấu hình phiên bản ETABS (`etabs.json`)

Mặc định nằm trong `src/NhaXuong.Structural/CauHinh/etabs.json` (nhúng sẵn). Chép ra một tệp riêng, sửa, rồi chạy với
`--cau-hinh-etabs <tep.json>`:

| Khoá | Ý nghĩa | Mặc định |
|---|---|---|
| `duongDanDll` | `ETABSv1.dll` trong thư mục cài ETABS | `C:\Program Files\Computers and Structures\ETABS 22\ETABSv1.dll` |
| `duongDanExe` | `ETABS.exe` cần mở. Để trống = bản ETABS đăng ký gần nhất theo ProgID. **Máy cài nhiều bản ETABS thì điền** để chắc chắn đúng bản. | `""` |
| `progId` | ProgID COM | `CSI.ETABS.API.ETABSObject` |
| `ganVaoPhienDangMo` | `true` = dùng ETABS đang mở (tương đương `--gan-vao`). Mô hình đang mở bị thay bằng mô hình mới – lưu trước! | `false` |
| `hienCuaSo` | `false` = ẩn cửa sổ ETABS (nhanh hơn; `--an`) | `true` |
| `dongKhiXong` | Đóng ETABS khi xong (mặc định để ETABS mở cho kỹ sư xem) | `false` |
| `boBienDangTruot` | Hệ số diện tích chịu cắt × 1000 cho mọi tiết diện để ETABS bỏ biến dạng trượt như bộ giải phần mềm (Euler–Bernoulli) → số liệu đối chiếu được đúng. `false` = ETABS tính đầy đủ. | `true` |
| `tieuChuanThep` | Danh sách thử lần lượt cho `DesignSteel.SetCode` | `AISC 360-16`, `AISC 360-22`, `Eurocode 3-2005` |
| `tieuChuanBtct` | Danh sách thử cho `DesignConcrete.SetCode` | `TCVN 5574:2012`, `ACI 318-19`, `Eurocode 2-2004` |
| `vatLieuCotThep`, `lopBaoVeCot`, `lopBaoVeDam`, `coThanhDoc`, `coThanhDai` | Thép cho tiết diện BTCT (ETABS cần để thiết kế). Tên cỡ thanh theo bộ cỡ thanh của ETABS đang dùng (`16`, `#5`, `16d`…) – sai tên chỉ ra cảnh báo. | `CB400-V`, 30 / 35 mm, `16`, `8` |
| `tuChonTietDien` | ETABS tự chọn tiết diện (Auto Select): nhóm, số ứng viên, khoảng khối lượng / chiều cao, số vòng phân tích – thiết kế | nhóm `cotBien`, `cotGiua`, `keo`; 40 ứng viên; 0,6–1,8 × A; 0,7–1,5 × h; 3 vòng |
| `nguong` | Ngưỡng đánh dấu: nội lực TRÙNG ≤ 2 %, LỆCH NHIỀU > 10 %; tiết diện lệch > 15 % diện tích; tỉ số lệch > 0,25; thép BTCT lệch > 25 % | |

**Đổi phiên bản ETABS** = sửa `duongDanDll` (+ `duongDanExe`) sang thư mục bản mới, không cần build lại. Ví dụ ETABS 23:
`C:\Program Files\Computers and Structures\ETABS 23\ETABSv1.dll`.

## 4. Quy trình chạy thử (kiểm chứng) trên máy có ETABS

Cách nhanh nhất – một lệnh làm cả 4 bước và ghi nhật ký:

```powershell
powershell -ExecutionPolicy Bypass -File tools\chay_thu_etabs.ps1 -Etabs "C:\Program Files\Computers and Structures\ETABS 22"
```

Hoặc từng bước:

```powershell
$nx   = "src\NhaXuong.Cli\bin\Release\net8.0\nhaxuong.exe"
$json = "mau\ket_qua_moc8\mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE.json"   # mô hình đã thiết kế (tiết diện mốc 7)

# B0. Bộ giả lập – kiểm tra bản build, không cần ETABS (phải ra "nội lực sai số lớn nhất" ~1e-10)
& $nx etabs-run $json --gia-lap --pham-vi khung-phang --xuat chay_thu\gia_lap

# B1. ETABS, khung phẳng, chỉ phân tích – đối chiếu ĐÚNG số liệu với bộ giải phần mềm
& $nx etabs-run $json --cau-hinh-etabs etabs.json --pham-vi khung-phang --chi-phan-tich --xuat chay_thu\etabs

# B2. ETABS, không gian + thiết kế + tự chọn tiết diện + ghi mô hình cập nhật
& $nx etabs-run $json --cau-hinh-etabs etabs.json --cap-nhat --xuat chay_thu\etabs
```

**Kỳ vọng:**

| Bước | Đạt khi |
|---|---|
| B1 | Bảng "Cân bằng": dư ≈ 0 mọi trường hợp. Mục 2: mọi khung **TRÙNG** (sai số ≤ 2 %; với `boBienDangTruot = true` thường < 0,1 %). Mã thoát 0. |
| B2 | Khung điển hình (đánh dấu "điển hình") TRÙNG; khung đầu hồi / cạnh khe nhiệt CHÊNH hoặc LỆCH NHIỀU là bình thường (làm việc không gian). Mục 3 có tỉ số ETABS cho mọi nhóm, tiết diện ETABS chọn cho cột biên / kèo; `_ETABS-CAP-NHAT.json` được ghi. |

Mở `chay_thu\etabs\<ten>.edb` bằng ETABS để xem mô hình, kết quả, thiết kế. **Gửi lại** thư mục `chay_thu_etabs\<ngày giờ>\`
(hoặc `chay_thu\`): nhật ký màn hình, `*_ETABS-BAO-CAO.md`, `*.csv`, `*.json` – để hoàn thiện báo cáo chạy thử
(`mau/ket_qua_moc11/BAO_CAO_CHAY_THU_ETABS.md`). Nếu lỗi, gửi nguyên văn dòng `[ETABS] …` – thông báo có sẵn chữ ký hàm của bản ETABS để sửa.

Sau B2: `nhaxuong thietke <ten>_ETABS-CAP-NHAT.json --xuat …` để kiểm tra lại theo TCVN 5575 các tiết diện ETABS đề xuất
(mục `ketCau.daThietKe.thep` đã được đặt lại `false`).

## 5. Đầu ra

| Tệp | Nội dung |
|---|---|
| `<ten>.edb` | Mô hình ETABS (đã phân tích + thiết kế) |
| `<ten>_ETABS-BAO-CAO.md` | 1. cân bằng tổng tải ↔ tổng phản lực; 2. nội lực / chuyển vị / phản lực phần mềm ↔ ETABS theo khung, bảng khung điển hình; 3. thiết kế ETABS + đồng bộ tiết diện theo nhóm, thanh đánh dấu, thay đổi đã ghi; cảnh báo lớp giao tiếp; nhật ký |
| `<ten>_ETABS-NOI-LUC.csv` | Mọi đầu thanh khung × trường hợp: N, V, M phần mềm và ETABS, sai số |
| `<ten>_ETABS-DONG-BO.csv` | Mỗi nhóm cấu kiện: tiết diện + hệ số phần mềm, tiết diện + tỉ số ETABS, thép BTCT, kết luận |
| `<ten>_ETABS-THANH-LECH.csv` | Thanh ETABS không đạt hoặc chọn tiết diện khác xa tiết diện nhóm |
| `<ten>_ETABS-KET-QUA.json` | Kết quả thiết kế từng thanh, tóm tắt so sánh (máy đọc) |
| `<ten>_ETABS-CAP-NHAT.json` | (với `--cap-nhat`) mô hình thay tiết diện nhóm tự chọn theo ETABS (nách kèo giữ tỉ lệ cũ) |

Quy ước so sánh: N có dấu (kéo +, cùng quy ước ETABS), |V2|, |M3| (dấu phụ thuộc trục địa phương), sai số = |lệch| / max(1, |phần mềm|)
(kN, kNm); chuyển vị uY, uZ có dấu; phản lực RY, RZ có dấu, |M|. Đầu thanh xác định theo nút, kể cả khi ETABS tự đảo chiều I–J.

Nhóm **THAM KHẢO** (cột hồi, dầm cầu trục, xà gồ, giằng, thanh chống, khung cửa trời): tải quyết định của chúng không nằm hết trong
mô hình ETABS (gió vuông góc mặt hồi, áp lực bánh xe, tải mái truyền qua xà gồ – phần mềm tính riêng), nên không tự chọn và không đánh dấu lệch.

## 6. Kiến trúc lớp giao tiếp – đổi phiên bản ETABS dễ

```
NhaXuong.Structural/Etabs/Api/
  IEtabsApi.cs         giao diện trung lập (đơn vị kN-m-°C): dựng, tải, phân tích, đọc kết quả, thiết kế – phần mềm chỉ dùng giao diện này
  OApiPhanChieu.cs     bộ điều khiển CSI OAPI: nạp ETABSv1.dll theo đường dẫn, cHelper.CreateObject / CreateObjectProgID / GetObject,
                       mọi tên hàm OAPI nằm ở đây
  PhanChieu.cs         gọi hàm bằng phản chiếu, GHÉP THAM SỐ THEO TÊN (như tài liệu CSI), tên thay thế "Ham_2|Ham", đổi số → enum ETABS
  DayMoHinhEtabs.cs    MoHinhEtabs (cùng sơ đồ với bộ giải mốc 6 và .e2k mốc 8) → IEtabsApi
  ChayEtabs.cs         quy trình: dựng → lưu → phân tích → đọc → so → thiết kế (lặp tự chọn) → đồng bộ
  SoSanhEtabs.cs       so nội lực / chuyển vị / phản lực với GiaiKhung
  DongBoTietDien.cs    nhóm cấu kiện, ứng viên tự chọn, so tiết diện / tỉ số / thép, ghi JSON
  BaoCaoEtabs.cs       Markdown, CSV, JSON
  CauHinhEtabs.cs      etabs.json
src/NhaXuong.EtabsGiaLap/   BỘ GIẢ LẬP ETABSv1.dll (cùng tên lớp / hàm / tham số) + bộ giải khung không gian – để kiểm thử khi không có ETABS
```

Vì gọi theo **tên tham số**, khác biệt thường gặp giữa các bản ETABS (thêm tham số tuỳ chọn ở cuối, đổi thứ tự, hậu tố `_1`/`_2`) không cần
sửa mã. Khi một bản ETABS **đổi tên hàm**, thêm tên mới vào chuỗi tên thay thế trong `OApiPhanChieu.cs`, ví dụ
`G("Story", "SetStories_2|SetStories", …)`. Thông báo lỗi luôn in chữ ký hàm thật của thư viện (ví dụ
`thư viện có SetMPIsotropic(Name, E, U, A, Temp?)`) để biết cần sửa gì. Muốn một bộ điều khiển khác (ví dụ tham chiếu trực tiếp
ETABSv1.dll, hoặc .NET Framework 4.8 cho ETABS ≤ 21): viết lớp mới cài `IEtabsApi`, phần còn lại giữ nguyên.

Hàm OAPI đang dùng (để đối chiếu tài liệu bản ETABS của anh): `cHelper.CreateObject/CreateObjectProgID/GetObject`; `cOAPI.ApplicationStart/Hide/ApplicationExit/SapModel`;
`SapModel.InitializeNewModel/SetPresentUnits/SetModelIsLocked/GetVersion`; `File.NewBlank/Save`; `Story.SetStories_2`;
`PropMaterial.SetMaterial/SetMPIsotropic/SetWeightAndMass/SetOSteel_1/SetOConcrete_1/SetORebar_1`;
`PropFrame.SetISection/SetRectangle/SetChannel/SetPipe/SetAngle/SetDblAngle/SetCircle/SetModifiers/SetAutoSelectSteel/SetRebarColumn/SetRebarBeam`;
`PointObj.AddCartesian/SetRestraint/SetLoadForce`; `FrameObj.AddByPoint/GetPoints/SetSection/SetReleases/SetLocalAxes/SetLoadDistributed`;
`LoadPatterns.Add/Delete`; `RespCombo.Add/SetCaseList`; `Analyze.RunAnalysis/SetRunCaseFlag`;
`Results.Setup.DeselectAllCasesAndCombosForOutput/SetCaseSelectedForOutput`; `Results.FrameForce/JointDispl/JointReact`;
`DesignSteel.SetCode/SetComboStrength/StartDesign/GetSummaryResults/GetDesignSection/VerifySections` (+ `SetComboAutoGenerate` nếu có);
`DesignConcrete.SetCode/SetComboStrength/StartDesign/GetSummaryResultsColumn/GetSummaryResultsBeam`.

**ETABS 21 trở về trước:** `ETABSv1.dll` là thư viện COM cho .NET Framework, thường không nạp được vào .NET 8 (lỗi "Không nạp được …").
Dùng lệnh `nhaxuong etabs` (xuất `.e2k`, mốc 8) cho các bản này, hoặc build một bộ điều khiển net48 cài `IEtabsApi` (chưa làm).

## 7. Lỗi thường gặp

| Thông báo | Cách xử lý |
|---|---|
| `Không tìm thấy thư viện ETABS API` | Sửa `duongDanDll` hoặc dùng `--dll`. |
| `Không tạo / gắn được ETABS` | Mở ETABS bằng tay một lần (quyền quản trị) để đăng ký COM; hoặc điền `duongDanExe`; kiểm tra bản quyền ETABS. |
| `Không thấy phiên ETABS nào đang mở` | Với `--gan-vao`, mở ETABS trước. |
| `… trả về 1` ở một hàm bắt buộc | Dừng, ETABS không nhận lệnh đó – gửi lại dòng lỗi (có tên hàm và tham số). |
| Cảnh báo `SetCode: ETABS không nhận tên nào` | Đặt tiêu chuẩn trong ETABS bằng tay hoặc sửa danh sách `tieuChuanThep` / `tieuChuanBtct` đúng tên trong ETABS (*Design › … › View/Revise Preferences*). |
| Cảnh báo `SetRebarColumn` / `SetRebarBeam` | Tên cỡ thanh (`coThanhDoc`, `coThanhDai`) không có trong bộ cỡ thanh của ETABS – sửa theo *Define › Reinforcing Bar Sizes*. |
| Tổ hợp quyết định tên `DStl…` / `DCon…` | ETABS đang tự sinh tổ hợp thiết kế – tắt *Automatically generate code-based design load combinations* trong ETABS để chỉ dùng tổ hợp TCVN 2737 của phần mềm. |

## 8. Hạn chế đã biết

- **Chưa chạy với ETABS thật** (môi trường phát triển không có ETABS): tên hàm / tham số theo tài liệu CSI OAPI và được thử trên bộ giả lập
  cùng chữ ký; chỗ ít chắc nhất: `SetStories_2` (tên tham số `color`), `SetOSteel_1`/`SetOConcrete_1`/`SetORebar_1`, `SetRebarColumn` (tên cỡ thanh),
  tên tiêu chuẩn BTCT `TCVN 5574:2012`, `SetComboAutoGenerate`. Các hàm này gọi ở chế độ "tuỳ chọn": lỗi chỉ ra cảnh báo, không dừng.
- Không dựng: lưới trục (cần DatabaseTables, để mốc sau – nút vẫn đúng toạ độ), sàn/tấm, móng, giằng chỉ chịu kéo, động đất.
- Thiết kế thép của ETABS theo AISC/Eurocode (không có TCVN 5575); thiết kế BTCT theo tiêu chuẩn đặt được. So sánh là đối chiếu, không thay kết quả TCVN.
- Tự chọn tiết diện: ETABS chọn cho từng thanh, phần mềm lấy tiết diện nặng nhất trong nhóm (một tiết diện cho cả nhóm như mốc 7); nách kèo giữ cố định.
- Bộ giả lập chỉ để thử luồng dữ liệu: bộ giải khung không gian của nó đúng (khớp bộ giải phần mềm ~1e-10), nhưng "thiết kế" là kiểm tra ứng suất đơn giản và chỉ xét 1500 tổ hợp đầu.
