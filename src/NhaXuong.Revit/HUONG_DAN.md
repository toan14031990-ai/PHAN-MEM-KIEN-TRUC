# Add-in Revit ARCHITECTURAL DESIGN - NT – hướng dẫn build, cài, dùng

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

**Cách nhanh (tự chép sau khi build):**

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

Các luồng đám mây không có Revit nên chỉ biên dịch với Revit 2026 API và kiểm thử logic (`tests/NhaXuong.Revit.Tests`, 67 test).
Khi thử lần đầu xin kiểm:

1. Dựng 3 mẫu `mau\ket_qua_moc8\*_DA-THIET-KE.json` vào template kết cấu metric mặc định; đối chiếu số phần tử với
   `mau\ket_qua_moc9\revit\BAO_CAO_KE_HOACH_REVIT.md` và nhật ký.
2. Mở mặt cắt qua một khung: kèo nằm trên cột, nách sát mặt cột, dầm cầu trục trên vai, xà gồ nằm trên kèo và nghiêng theo mái
   (nếu xà gồ nghiêng ngược chiều: đổi dấu bằng `xoayThem` hoặc báo lại để sửa quy ước góc).
3. Móng family `M_Footing-Rectangular`: mặt trên đế đúng cao độ (gốc family ở mặt trên).
4. Cửa: chiều mở / mặt ngoài (Flip) theo mặt bằng kiến trúc.
5. Nạp IFC cùng mẫu (luồng A, `nhaxuong ifc`) vào cùng dự án: phần tử trùng chỗ nhau.

## 7. Cấu trúc mã

```
src/NhaXuong.Revit.KeHoach   netstandard2.0, KHÔNG cần Revit – kiểm thử được
  LapKeHoach.cs              MoHinh3D (dùng chung IFC) → KeHoachRevit: level, trục, loại, cột, thanh, móng, tường, cửa, sàn, mái
  KiemTraKeHoach.cs          tự kiểm tra: khớp mô hình 3D (mã), cột – kèo – móng, tường – mái, cửa – tường, mái liền
  CauHinhFamily.cs           cấu hình + logic chọn family thuần (khoá bắt buộc, ánh xạ tham số, tìm tệp)
  HinhDangTietDien.cs        đường bao tiết diện I, chữ nhật, C, Z, L, tròn, ống cho hình khối dự phòng
  LuuKeHoach.cs              đọc / ghi kế hoạch JSON
  CauHinh/nhaxuong_revit.json  cấu hình family mặc định (nhúng)
src/NhaXuong.Revit           net8.0-windows, Revit 2026 API
  UngDung.cs                 ribbon tab "ARCHITECTURAL DESIGN - NT"
  LenhDungMoHinh.cs          lệnh Dựng mô hình / Xoá phần tử NX
  DungTrongRevit.cs          gọi Revit API: Level, Grid, FamilyInstance, Wall, Opening, Floor, FootPrintRoof, DirectShape
  KhoFamily.cs               tìm / nạp family, nhân bản loại, đặt tham số
  FormTuyChon.cs, NhatKy.cs, BoQuaCanhBao.cs, DonVi.cs
tests/NhaXuong.Revit.Tests   xUnit: kế hoạch 3 mẫu (sơ bộ + đã thiết kế), chọn family, hình dạng tiết diện
```
