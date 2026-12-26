# ARCHITECTURAL DESIGN - NT dùng với Revit – hướng dẫn build, cài, dùng

Add-in dựng mô hình nhà xưởng trực tiếp trong **Revit 2026** (.NET 8) bằng family thật: Level, lưới trục, cột, kèo, dầm cầu trục,
xà gồ, giằng, thanh chống, móng + cổ móng + cọc, giằng móng, dầm văn phòng, tường (phần xây + tấm bao che, tường hồi theo dốc mái),
cửa đi / cửa sổ / louver (khoét lỗ phần tường còn lại), nền, sàn văn phòng (có lỗ thang), mái tôn.

Phần tử Revit sinh từ **cùng mô hình 3D trung lập** với tệp IFC (`NhaXuong.Core.MoHinh3D`), cùng mã phần tử (`COT/2-A`, `KEO/K-2/K-A-B-1`,
`TUONG/TB-A-1/XAY`…), nên Revit, IFC, bản vẽ, thuyết minh luôn khớp nhau.

> Công cụ hỗ trợ thiết kế: kỹ sư có chứng chỉ kiểm tra và ký.

## 1. Build

Cần **Windows + Visual Studio 2022 (17.8 trở lên)** hoặc **.NET 8 SDK**. Không cần cài Revit SDK: Revit API được tham chiếu qua gói NuGet
`Nice3point.Revit.Api.RevitAPI / RevitAPIUI 2026.*` (chỉ dùng khi biên dịch, không chép `RevitAPI.dll` ra thư mục đầu ra).

```bat
cd <thư mục repo>
dotnet build NhaXuong.Revit.sln -c Release
dotnet test tests\NhaXuong.Revit.Tests
```

Kết quả ở `src\NhaXuong.Revit\bin\Release\net8.0-windows\`: `NhaXuong.Revit.dll`, `NhaXuong.Revit.KeHoach.dll`, `NhaXuong.Core.dll`,
`NhaXuong.addin`, `nhaxuong_revit.mau.json`.

Build cho Revit 2025 (cũng .NET 8): `dotnet build NhaXuong.Revit.sln -c Release -p:RevitVersion=2025` (bỏ khối `<ManifestSettings>` trong
`NhaXuong.addin` vì Revit 2025 chưa có).

## 2. Cài

**Người dùng:** chạy `NhaXuong_CaiDat.exe`. Máy có Revit 2026 thì bộ cài thêm add-in và add-in tự cập nhật cùng plugin AutoCAD. Cấu hình family
riêng của công ty đặt ở `%APPDATA%\NhaXuong\nhaxuong_revit.json` (đặt cạnh dll thì mất sau mỗi lần cập nhật).

**Bản tự build (tự chép sau khi build):** bản cài bằng bộ cài sẽ ghi đè tệp `NhaXuong.addin` của bản này.

```bat
dotnet build src\NhaXuong.Revit -c Release -p:CaiVaoRevit=true
```

**Cách tay:** chép vào `%APPDATA%\Autodesk\Revit\Addins\2026\`

```
%APPDATA%\Autodesk\Revit\Addins\2026\
├─ NhaXuong.addin
└─ NhaXuong\
   ├─ NhaXuong.Revit.dll
   ├─ NhaXuong.Revit.KeHoach.dll
   ├─ NhaXuong.Core.dll
   └─ (các tệp .deps.json, .pdb đi kèm)
```

Mở Revit 2026: lần đầu Revit hỏi có nạp add-in chưa ký số không → **Always Load**. Ribbon có tab **ARCHITECTURAL DESIGN - NT** với 2 nút
**Dựng mô hình** và **Xoá phần tử NX**.

`NhaXuong.addin` bật nạp trong ngữ cảnh riêng của Revit 2026 (`<ManifestSettings><UseRevitContext>False</UseRevitContext>`) để thư viện
kèm theo không xung đột với add-in khác. Nếu Revit báo lỗi đọc manifest, xoá khối `<ManifestSettings>` rồi thử lại.

## 3. Dùng

1. Mở (hoặc tạo) một dự án Revit từ template công ty (template quyết định loại tường / sàn / mái gốc và family đã nạp).
2. **ARCHITECTURAL DESIGN - NT → Dựng mô hình**, chọn:
   - tệp mô hình nhà xưởng `.json` (ví dụ `mau\ket_qua_moc8\mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE.json` – mô hình đã tính tiết diện), hoặc
   - tệp kế hoạch đã lập sẵn `*_KE-HOACH-REVIT.json` (ví dụ `mau\ket_qua_moc9\revit\`), dựng đúng như kế hoạch đã soát.
3. Hộp thoại chọn nhóm phần tử (mặc định tất cả trừ thanh chống xà gồ) và **Xoá phần tử NX cũ** (dựng lại từ đầu, giữ Level, trục).
4. Xong, add-in hiện tổng hợp và ghi **nhật ký** `<tên>_REVIT_NHAT_KY.txt` cạnh tệp mô hình (family nào được dùng cho nhóm nào,
   tham số nào đặt được, phần tử dựng bằng family / hình khối / lỗ mở, lỗi). Kế hoạch dựng được lưu thành `<tên>_KE-HOACH-REVIT.json`.

Toàn bộ lần dựng là một bước **Undo**. Mỗi nhóm (cột, kèo – dầm, móng, tường, cửa, sàn, mái) là một transaction riêng: một nhóm lỗi không làm
mất các nhóm khác; cảnh báo Revit (dầm chồng, tường chồng…) được bỏ qua tự động để không hiện hàng nghìn hộp thoại.

Mỗi phần tử có **Comments** = `NX:<mã> | <vị trí / ghi chú>` và **Mark** = mã, dùng để lọc, lập bảng thống kê và để nút **Xoá phần tử NX**
nhận ra. Hình khối dự phòng (DirectShape) có `ApplicationId = NhaXuong`, `ApplicationDataId` = mã.

## 4. Family – công ty, thư viện Revit, dự phòng

Thứ tự chọn cho mỗi nhóm (cột thép I, cột BTCT, dầm thép I, dầm BTCT, xà gồ C/Z, thanh tròn, ống, thép góc, móng đơn, các loại cửa):

1. Ứng viên trong `nhaxuong_revit.json` theo thứ tự: family **đã nạp trong dự án** cùng tên, hoặc tệp `.rfa` tìm trong
   `thuMucFamilyCongTy` (trước) rồi `thuMucThuVienRevit` và thư mục thư viện khai báo trong Revit (Options → File Locations).
2. Family đã nạp bất kỳ cùng category, đúng vật liệu (thép / bê tông), có đủ tham số kích thước.
3. Không có: kết cấu dựng **hình khối DirectShape** đúng tiết diện, đúng category (Structural Columns / Framing / Foundations);
   cửa thì **khoét lỗ** đúng kích thước trên tường.

Với family chọn được, add-in **nhân bản loại** tên `NX <tiết diện>` (vd `NX I400x250x6x12`, `NX 300x400`, `NX M1 2400x3600x400`,
`NX CC1 4000x4500`) và đặt kích thước theo ánh xạ tham số. Tường / sàn / mái là **family hệ thống**: tạo loại `NX …` một lớp đúng chiều dày
và vật liệu (`NX Gạch rỗng`, `NX Tôn`, `NX Panel PU`… màu theo `mauVatLieu`), hoặc dùng loại công ty khai báo trong `loaiHeThongCongTy`.

**Dùng family công ty:** sao chép `nhaxuong_revit.mau.json` (cạnh dll) thành `nhaxuong_revit.json` đặt cạnh `NhaXuong.Revit.dll` hoặc
`%APPDATA%\NhaXuong\nhaxuong_revit.json`, rồi:

```jsonc
"thuMucFamilyCongTy": [ "D:\\ThuVienCongTy\\Revit" ],
"family": {
  "CotThepI": [
    { "family": "CTY_Cot_I_Han", "tep": "CTY_Cot_I_Han.rfa",
      "thamSo": { "h": ["H_TD"], "b": ["B_TD"], "tw": ["tw"], "tf": ["tf"] },
      "xoayThem": 0, "nguon": "công ty" },
    ...
  ]
},
"loaiHeThongCongTy": { "NX Gạch block 200": "Tường block 200 – CTY" }
```

- Khoá kích thước: `h, b, tw, tf` (chữ I), `b, h` (chữ nhật), `h, b, t, c` (xà gồ C/Z), `d` (tròn), `d, t` (ống), `h, b, t` (thép góc),
  `rong, dai, day` (móng: theo X, theo Y, chiều dày), `rong, cao` (cửa). Thiếu `thamSo` thì thử danh sách `thamSoMacDinh`.
- `xoayThem` (độ): family đặt chiều cao tiết diện khác quy ước NX (cột: h theo Y ở góc 0; dầm: bụng đứng).
- Tên tệp thư viện Revit 2026 trong cấu hình là **gợi ý**; Revit 2026 tải nội dung theo nhu cầu nên nhiều máy không có sẵn — khi đó add-in
  dùng family đã nạp trong template hoặc hình khối dự phòng, nhật ký ghi rõ.

### Thuộc tính đi theo phần tử (không qua IFC)

Add-in dựng thẳng phần tử Revit thật nên giữ được thuộc tính ở dạng Revit dùng được:

| Thuộc tính | Nằm ở đâu trong Revit |
|---|---|
| Loại cấu kiện | đúng category: Structural Columns / Framing / Foundations, Walls, Floors, Roofs, Doors, Windows, Stairs, Railings, Plumbing Fixtures, Rooms |
| Tiết diện, kích thước | tên loại `NX I400x250x6x12`, `NX 600x500`, `NX M1 2400x3600x400`, `NX CT1 4000x4000` + tham số kích thước của family (h, b, tw, tf, Width…) |
| Vật liệu | Structural Material của loại cột / dầm / móng; lớp vật liệu của loại tường, sàn, mái (`NX Thép …`, `NX Bê tông …`, `NX Gạch …`, `NX Tôn`) |
| Cao độ | Level theo tầng của mô hình + offset chân / đỉnh đúng cao độ; Base / Top Offset của cầu thang, lan can |
| Mã phần tử, mã cửa | **Mark** = mã (`COT/1-A`, `CUA/CT1/1`…), **Comments** = `NX:<mã>`; tên loại cửa theo ký hiệu cửa |
| Thông tin công trình | Project Information: tên công trình, địa điểm, chủ đầu tư, mã hồ sơ, hạng mục |
| **Các thuộc tính khác của mô hình** | **tham số chia sẻ `NX_…`** (Identity Data) trên từng phần tử, xem dưới |

**Tham số chia sẻ `NX_…`.** Lần dựng đầu, add-in tạo tệp `%APPDATA%\NhaXuong\NhaXuong_ThamSoChiaSe.txt` (nhóm `NhaXuong`), gắn các tham số
vào dự án (instance, mọi category ở bảng trên) rồi ghi giá trị. Tệp tham số chia sẻ đang dùng của anh được trả lại ngay sau đó. Mỗi tên
tham số có GUID cố định, nên mọi dự án và mọi lần dựng lại dùng chung một bộ: lập **Schedule**, **Filter**, **Tag** theo `NX_…` được.
Tham số thường gặp:

| Tham số | Ví dụ |
|---|---|
| `NX_Ma`, `NX_MaGoc` | `COT/1-A`; cổ móng `MONG/1-A/CO/0` → mã gốc `MONG/1-A` |
| `NX_Nhom`, `NX_Loai` | `KC-COT`, `KC-KEO`, `KT-TUONG-XAY`, `KT-VACH-WC`, `KT-CAU-THANG`…; `I400x250x6x12` |
| `NX_Ten`, `NX_KyHieu`, `NX_ViTri`, `NX_Tang` | `Cột biên C1 1-A`, `C1`, `1-A`, `TẦNG 1 – NỀN ±0.000` |
| `NX_VatLieu`, `NX_TietDien`, `NX_NguonTietDien` | `Thép CCT38 (Q235B)`, `I400x250x6x12`, nguồn tính toán (khi mô hình đã thiết kế) |
| `NX_ChiuLuc`, `NX_BenNgoai`, `NX_ChieuDai`, `NX_ChieuDay`, `NX_DoDoc` | `có`, `có`, `8270 mm`, `200 mm`, `10 %` |
| `NX_LienKetChan`, `NX_LienKet`, `NX_CaoDoMatTren` | `ngàm` / `khớp`, kèo `khớp với cột`, dầm cầu trục |
| `NX_ChieuCaoTuong`, `NX_LoaiTuong`, `NX_Truc` | chiều cao tường theo loại (bản 0.17) |
| `NX_MaCua`, `NX_KichThuoc`, `NX_CaoDoBau`, `NX_SoCanh`, `NX_BanLe`, `NX_TuongChu` | `CT1`, `4000x4000`, … |
| `NX_KichThuoc`, `NX_NguonKichThuoc`, `NX_CotThep`, `NX_HoatTai`, `NX_CacLop` | móng, sàn, nền, mái |
| `NX_SoBac`, `NX_CaoBac`, `NX_RongBac`, `NX_RongVe` | cầu thang |

Tắt được bằng ô **Ghi thuộc tính mô hình thành tham số NX_…** trong hộp thoại.

### Cầu thang, lan can, vệ sinh, phòng, nóc gió, tường chắn mái

- **Cầu thang**: `Stairs` thật (StairsEditScope): mỗi vế một `StairsRun` thẳng theo tim vế, đúng số bậc, chiều cao cổ bậc, bề rộng mặt bậc, bề rộng vế;
  chiếu nghỉ tự động giữa hai vế; loại thang riêng `NX Thang … h×b`. Thang xoắn hoặc khi Revit từ chối thì dựng hình khối (DirectShape category Stairs).
  Cầu thang dựng ngoài bước Undo chung (Revit bắt buộc phiên sửa thang riêng).
- **Lan can**: dọc vế gắn vào cầu thang (Revit tự chạy theo bậc, hai bên vế); mép lỗ sàn ở tầng trên là lan can phẳng theo đúng đường mặt bằng.
  Loại `NX Lan can 900` (nhân bản loại lan can có sẵn, đặt chiều cao tay vịn).
- **Vệ sinh**: xí bệt, tiểu nam, lavabo là family Plumbing Fixtures (danh sách `XiBet`, `TieuNam`, `Lavabo` trong cấu hình; family đặt tự do,
  quay mặt trước về −Y). Family gắn tường / gắn mặt, phễu thu, chậu giặt, cửa buồng compact: hình khối đúng chỗ, đúng cỡ. Vách compact là
  tường hệ thống `NX Compact 12` cao 1900, hở chân 150 (vách chắn tiểu 400 → 1300).
- **Trần, đèn**: trần từng phòng là Ceiling một lớp `NX Trần …`, đúng cao trần; template thiếu loại trần nhiều lớp thì dựng hình khối. Đèn là hình khối đúng cỡ, đúng chỗ,
  danh mục Lighting Fixtures, có `NX_LoaiDen`, `NX_CongSuat`, `NX_QuangThong`. Tắt bằng ô **Trần, đèn**.
- **Phòng**: Room tại tâm mỗi phòng văn phòng, tên + số phòng `tầng.số`; diện tích thiết kế ghi ở `NX_DienTichThietKe` để so với diện tích Revit tính.
- **Nóc gió, tường chắn mái, chiều cao tường**: đi theo mô hình 3D chung với IFC: khung nóc gió (kèo, xà gồ, trụ), mái nóc gió, mái chính chừa họng;
  tường bao chạy tới đỉnh tường chắn mái; chiều cao tường theo loại.

### Khung nhìn 3D, ẩn hiện từng nhóm (làm video nhà dựng dần)

Dựng xong, add-in mở khung nhìn **NX 3D – 0 Toàn bộ**: nhà nằm giữa khung, hộp cắt ôm sát nhà (nới 300 mm), ẩn trục, level, scope box, nhìn chéo từ góc trục 1-A,
tô bóng có cạnh, mức chi tiết Fine. Kèm 9 khung nhìn **NX 3D – 1 Móng**, **2 Cột**, **3 Kèo, dầm**, **4 Xà gồ, giằng**, **5 Nền, sàn, cầu thang**,
**6 Tường**, **7 Cửa, mặt tiền**, **8 Mái**, **9 Trần, đèn, thiết bị, phòng**: mỗi khung nhìn hiện các bước tới bước đó, nên chuyển lần lượt là thấy nhà dựng dần.

Mỗi bước là một bộ lọc **NX – <số> <bước>** (theo tham số `NX_Nhom`). Trong một khung nhìn bất kỳ: *Visibility/Graphics → Filters*, bỏ / đánh dấu
cột *Visibility* để ẩn hiện cả nhóm; đổi màu, độ trong suốt cũng ở đây. Dựng lại không tạo trùng khung nhìn, bộ lọc (cập nhật theo tên).
Cần bật ô "Ghi thuộc tính mô hình thành tham số NX_…" (mặc định bật) thì mới có bộ lọc.

### Mặt tiền và màu như SketchUp

Ô "Mặt tiền và màu như SketchUp" (mặc định bật) cho Revit cùng hình, cùng màu với mô hình SketchUp và mặt đứng CAD:
- **Trang trí mặt tiền** (mẫu vách kính viền màu, mẫu mảng chéo, khung cổng): khung viền / khung cổng ốp alu, kính ốp hoặc nền tối, dải ốp, vạch màu,
  nắp đố, trụ ốp đá, lam nhôm, logo giữ chỗ. Cùng hình `MatTien` mà CAD và SketchUp dùng; mỗi nhóm một DirectShape Generic Model
  (`MATTIEN/KHUNG`, `MATTIEN/KINH-OP`, `MATTIEN/LOGO`…, `NX_Nhom = KT-MAT-TIEN`, bước dựng 7). Vách kính mặt tiền là cửa sổ thật như trước.
- **Tường dọc nhà hai màu xen kẽ**: mỗi bước cột một tường riêng (mã phần đầu giữ mã IFC, phần sau `…/M2`, `…/M3`), loại `NX Tôn … – mảng đậm` cho mảng đậm.
  Ranh giới rơi vào cửa thì dời ra ngoài mép cửa 100 mm (cửa Revit phải nằm gọn trong một tường).
- **Màu**: tôn mái sáng, tôn tường, mặt tiền, chân tường, tường văn phòng theo bộ phối màu SketchUp (màu khai trong phương án được dùng trước).
  Vật liệu `NX …` được gán lại màu mỗi lần dựng; tham số `NX_HoanThien` ghi tên lớp hoàn thiện.

### Xoay quay video

Nút **Xoay quay video** (panel *Video*): đứng ở khung nhìn 3D (không thì lệnh mở `NX 3D – 0 Toàn bộ`), bật phần mềm quay màn hình rồi chọn
*Xoay một vòng 20 giây*, *Xoay chậm 40 giây* hoặc *Vừa xoay vừa dựng dần 60 giây* (móng → cột → … → mái → thiết bị hiện dần trong 60 % đầu vòng).
Tâm xoay là giữa hộp cắt, giữ nguyên góc nhìn từ trên xuống nên nhà luôn ở giữa. Nhấn giữ Esc để dừng; xong khung nhìn về lại như cũ (không lưu gì vào dự án).
Mẹo: phóng to cửa sổ Revit, ẩn Properties / Project Browser, đặt *Graphic Display Options* bóng đổ và nền trời cho đẹp trước khi quay.

### Khi Revit từ chối một phần tử

Add-in không bỏ phần tử: tường theo biên thử lại với biên đã làm sạch / đảo chiều, vẫn lỗi thì dựng tường chữ nhật tới mép mái rồi gắn đỉnh vào mái (Attach Top), mái theo đường bao lỗi thì chuyển sang mái đùn (Extrusion Roof),
sàn / mái / tường vẫn lỗi thì dựng hình khối đúng chỗ với category Floors / Roofs / Walls (vẫn có mã và tham số `NX_…`). Nhật ký ghi rõ loại lỗi
và hàm của add-in nơi lỗi xảy ra để sửa tiếp.

## 5. Quy ước hình học

- Gốc toạ độ: giao trục 1-A trùng gốc nội bộ (internal origin) của Revit; X dọc nhà, Y ngang nhà; Z = cao độ so với ±0.000; đơn vị mô hình mm.
- Level lấy theo tầng của mô hình 3D (IFC): `MÓNG (ĐÁY …)`, `TẦNG 1 – NỀN ±0.000`, `TẦNG n VĂN PHÒNG`, `VAI CỘT`, `ĐỈNH CỘT`.
  Level cùng tên hoặc cùng cao độ có sẵn trong dự án được dùng lại; level mới có mặt bằng tầng.
- Cột: chân, đỉnh theo cao độ mô hình (offset so với level); cột hồi xoay 90° (h theo dọc nhà).
- Dầm / kèo / xà gồ / giằng: đường định vị là trọng tâm tiết diện (z-Justification = Center), không cho Revit tự nối đầu thanh; xà gồ mái
  xoay tiết diện vuông góc mặt mái (Cross-Section Rotation = atan(i)); xà gồ tường bụng nằm ngang, ra ngoài mặt cột.
  Đoạn **nách vát** dựng một thanh tiết diện đầu lớn, mặt trên phẳng với kèo (Revit không có family vát mặc định); Comments ghi hai tiết diện.
- Tường: tim theo mô hình, mặt ngoài quay ra ngoài nhà; phần tấm phía trên phần xây có mặt ngoài phẳng với tường xây; tường hồi dựng theo
  biên (profile) bám dốc mái; tôn 0,45 mm thể hiện bằng lớp 1 mm (giữ mặt ngoài).
- Mái: mỗi mặt mái một mái theo đường bao (FootPrintRoof), chỉ cạnh mép thấp định độ dốc; mặt trên tôn đúng cao độ mô hình.

## 6. Thử trên máy (việc kỹ sư làm khi nhận bàn giao)

Các luồng đám mây không có Revit nên chỉ biên dịch với Revit 2026 API và kiểm thử logic (`tests/NhaXuong.Revit.Tests`, 142 test, 7 mẫu).
Khi thử lần đầu xin kiểm:

1. Dựng 3 mẫu `mau\ket_qua_moc8\*_DA-THIET-KE.json` vào template kết cấu metric mặc định; đối chiếu số phần tử với
   `mau\ket_qua_moc9\revit\BAO_CAO_KE_HOACH_REVIT.md` và nhật ký.
2. Mở mặt cắt qua một khung: kèo nằm trên cột, nách sát mặt cột, dầm cầu trục trên vai, xà gồ nằm trên kèo và nghiêng theo mái
   (nếu xà gồ nghiêng ngược chiều: đổi dấu bằng `xoayThem` hoặc báo lại để sửa quy ước góc).
3. Móng family `M_Footing-Rectangular`: mặt trên đế đúng cao độ (gốc family ở mặt trên).
4. Cửa: chiều mở / mặt ngoài (Flip) theo mặt bằng kiến trúc.
5. Nạp IFC cùng mẫu (luồng A, `nhaxuong ifc`) vào cùng dự án: phần tử trùng chỗ nhau.
6. Thuộc tính: chọn một cột, một cửa, một tường → Properties, nhóm Identity Data có các `NX_…`; thử lập Schedule cột theo `NX_TietDien`, `NX_LienKetChan`.
7. Cầu thang mẫu 3 (văn phòng 2 tầng) và mẫu 4 (xưởng 3 tầng): đủ bậc, chân / đỉnh đúng sàn, chiếu nghỉ đúng chỗ, lan can hai bên vế.
   Nếu nhật ký ghi "không dựng được Stairs", gửi em dòng lỗi. Dự án đã dựng bằng bản trước (commit 26cf636) có thể còn cầu thang Revit
   không đánh dấu NX (bản đó tạo được thang nhưng lỗi ở bước lan can): xoá tay hai cầu thang đó hoặc dựng vào dự án mới.
8. Khu WC mẫu 3: xí, tiểu, lavabo đúng chỗ và quay mặt ra phòng (family không quay về −Y thì đặt `xoayThem`), vách compact, cửa buồng; Room có tên.
9. Mặt tiền: khung viền, kính ốp, logo nằm sát ngoài mặt tường mặt tiền như SketchUp; chữ logo đọc xuôi khi đứng ngoài nhìn vào. Tường dọc nhà
   xen kẽ hai màu theo bước cột, mái màu sáng (khung nhìn Shaded). Nút *Xoay quay video* xoay mượt, Esc dừng được.

## 7. Cấu trúc mã

```
src/NhaXuong.Revit.KeHoach   net8.0, KHÔNG cần Revit – kiểm thử được
  LapKeHoach.cs              MoHinh3D (dùng chung IFC) → KeHoachRevit: level, trục, loại, cột, thanh, móng, tường, cửa, sàn, mái
  LapKeHoach.MatTien.cs      trang trí mặt tiền, tường hai màu xen kẽ, màu theo bộ phối màu SketchUp (dùng chung MatTien / TuongXenKe / PhoiMau)
  LapKeHoach.BoSung.cs       cầu thang + lan can, thiết bị vệ sinh + vách compact, phòng (từ mô hình kiến trúc); bảng thuộc tính NX_…
  KiemTraKeHoach.cs          tự kiểm tra: khớp mô hình 3D (mã), cột – kèo – móng, tường – mái, cửa – tường, mái liền
  CauHinhFamily.cs           cấu hình + logic chọn family thuần (khoá bắt buộc, ánh xạ tham số, tìm tệp)
  HinhDangTietDien.cs        đường bao tiết diện I, chữ nhật, C, Z, L, tròn, ống cho hình khối dự phòng
  LuuKeHoach.cs              đọc / ghi kế hoạch JSON
  CauHinh/nhaxuong_revit.json  cấu hình family mặc định (nhúng)
src/NhaXuong.Revit           net8.0-windows, Revit 2026 API
  UngDung.cs                 ribbon tab "ARCHITECTURAL DESIGN - NT"
  LenhDungMoHinh.cs          lệnh Dựng mô hình / Xoá phần tử NX
  LenhXoayVideo.cs           lệnh Xoay quay video (xoay khung nhìn 3D một vòng, kèm dựng dần theo bộ lọc bước)
  DungTrongRevit.MatTien.cs  trang trí mặt tiền bằng DirectShape mang vật liệu màu
  DungTrongRevit.cs          gọi Revit API: Level, Grid, FamilyInstance, Wall, Opening, Floor, FootPrintRoof, DirectShape
  DungTrongRevit.BoSung.cs   Project Information, Stairs + Railing, thiết bị vệ sinh, Room
  DungTrongRevit.TranDen.cs  trần (Ceiling), bộ đèn
  DungTrongRevit.KhungNhin.cs  khung nhìn NX 3D (nhà giữa khung, hộp cắt), bộ lọc theo bước dựng, khung nhìn dựng dần
  ThamSoChiaSe.cs            tham số chia sẻ NX_… (GUID cố định), gắn category, ghi giá trị
  KhoFamily.cs               tìm / nạp family, nhân bản loại, đặt tham số
  FormTuyChon.cs, NhatKy.cs, BoQuaCanhBao.cs, DonVi.cs
tests/NhaXuong.Revit.Tests   xUnit: kế hoạch 7 mẫu (sơ bộ + đã thiết kế), thuộc tính, cầu thang, vệ sinh, chọn family, hình dạng tiết diện
```
