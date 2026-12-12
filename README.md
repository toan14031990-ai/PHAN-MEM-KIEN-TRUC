# PHẦN MỀM THIẾT KẾ KIẾN TRÚC – NHÀ XƯỞNG

Phần mềm hỗ trợ thiết kế nhà xưởng công nghiệp (khung thép tiền chế, khung BTCT, có cầu trục, có thể kèm khối văn phòng).
Người dùng mô tả công trình bằng một tệp JSON; phần mềm dựng **một mô hình công trình trung tâm** rồi sinh mọi đầu ra từ đó,
nên bản vẽ, tính toán, mô hình ETABS/Revit và khối lượng luôn khớp nhau.

> Kết quả là công cụ hỗ trợ thiết kế. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.

**Mốc 1:** mô hình trung tâm, lưới trục, định vị cột, xuất tờ A1 *MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT* ra DXF.
**Mốc 2 – mặt bằng kiến trúc:** tường bao, vách, cửa (tự bố trí + kiểm tra), khối văn phòng nhiều tầng, nền và ngoài nhà;
xuất bộ tờ *MẶT BẰNG KIẾN TRÚC*, *MẶT BẰNG TẦNG n KHỐI VĂN PHÒNG*, *THỐNG KÊ CỬA*.
**Mốc 3 – mái, mặt đứng, mặt cắt:** mái (dạng, độ dốc, vươn mái/sênô, cửa trời, tấm lấy sáng, vật liệu), máng xối và ống thoát nước
tự bố trí, cao độ tự tính, kiểm tra khe hở cầu trục; xuất *MẶT BẰNG MÁI*, 4 *MẶT ĐỨNG*, *MẶT CẮT 1-1* (ngang) và *2-2* (dọc).
**Mốc 4 – tải trọng và tổ hợp (luồng B):** dự án `NhaXuong.Structural` lập tĩnh tải, hoạt tải, gió, cầu trục lên từng khung ngang
và tổ hợp tải trọng theo TCVN 2737:2023 (chưa giải khung); lệnh `nhaxuong taitrong` xuất Excel + CSV để kiểm tra tay.
**Mốc 5 – xuất hồ sơ:** khung tên mẫu công ty tự điền, tự xếp các bản vẽ lên tờ A1/A3 (chọn tỷ lệ 1:100/1:150/1:200, tách hình lớn
có đường nối), đánh số tờ KT-01…, bìa, danh mục bản vẽ, ghi chú chung – ký hiệu – quy cách vật liệu, chi tiết cửa;
xuất **một PDF nhiều trang** + **DXF mỗi tờ một layout** bằng lệnh `xuat`.
**Mốc 6 – bộ giải nội lực khung phẳng (luồng B):** dựng sơ đồ tính khung ngang 2D từ mô hình, giải PTHH thanh (ma trận độ cứng)
cho mọi trường hợp tải, tổ hợp, bao nội lực M/N/V, chuyển vị, phản lực; lệnh `nhaxuong noiluc` xuất Excel + biểu đồ DXF/PNG.
Đã kiểm chứng với lời giải tay và với PyNite ([báo cáo](mau/ket_qua/noi_luc/BAO_CAO_KIEM_CHUNG.md)). Tiết diện mốc này là SƠ BỘ.
**Mốc 7 – thiết kế kết cấu thép (luồng A):** kiểm tra cột, kèo, cột hồi, xà gồ, dầm cầu trục, giằng theo TCVN 5575:2024 (bền,
ổn định tổng thể / cục bộ, độ mảnh, biến dạng), **tự chọn tiết diện nhẹ nhất đạt** (hệ số ≤ 0,95), giải lại khung tới khi hội tụ,
ghi tiết diện vào mô hình; lệnh `nhaxuong thietke` xuất thuyết minh Word/PDF từng cấu kiện + bảng Excel. Đã tính tay độc lập
([báo cáo](mau/ket_qua/thiet_ke_thep/BAO_CAO_KIEM_CHUNG_THEP.md)).
**Mốc 9 – xuất IFC4 (luồng A):** mô hình 3D trung lập trong Core (`NhaXuong.Core.MoHinh3D`, dùng chung cho IFC và add-in Revit) và lệnh
`nhaxuong ifc` xuất lưới trục, cao độ, cột, dầm, kèo (nách vát), xà gồ, giằng, tường, cửa, sàn, mái, móng, cọc ra IFC4 đúng phân loại
(IfcColumn, IfcBeam, IfcMember, IfcWall, IfcSlab, IfcRoof, IfcFooting, IfcPile, IfcDoor, IfcWindow…); kiểm tra độc lập bằng IfcOpenShell
([báo cáo](mau/ket_qua_moc9/BAO_CAO_KIEM_TRA_IFC.md)).
Xem [TIEN_DO.md](TIEN_DO.md) để biết đã làm gì và việc còn lại.

## Cài đặt

- .NET SDK 8 (Windows, Linux, macOS).
- Tuỳ chọn, để kiểm tra / xem tệp IFC: `pip install ifcopenshell numpy matplotlib` (`tools/kiem_tra_ifc.py`, `tools/ve_ifc_png.py`).
- Tuỳ chọn, để render ảnh PNG kiểm tra bản vẽ: Python 3 và `pip install ezdxf matplotlib pymupdf`
  (`pymupdf` cho `xuat --png` và `tools/do_ty_le.py`; trên Linux nên cài thêm `fonts-liberation` để chữ có số đo giống Arial).
- PDF dùng font Arial của máy; không có thì Liberation Sans hoặc DejaVu Sans. Đặt biến `NHAXUONG_FONT_DIR` để chỉ thư mục font khác.

```bash
dotnet build
dotnet test
```

## Cách chạy

```bash
# Kiểm tra dữ liệu nhập
dotnet run --project src/NhaXuong.Cli -- kiemtra mau/mau1_thep_1nhip_24x72.json

# Xuất bản vẽ DXF (và ảnh PNG để tự kiểm tra)
dotnet run --project src/NhaXuong.Cli -- ve mau/mau1_thep_1nhip_24x72.json -o ket_qua --png
```

Sau khi `dotnet publish src/NhaXuong.Cli -c Release -o publish`, lệnh rút gọn là `nhaxuong ve <file.json> -o <thu_muc>`.

### Xuất bộ hồ sơ PDF + DXF

```bash
dotnet run --project src/NhaXuong.Cli -- xuat mau/mau1_thep_1nhip_24x72.json --kho A1 --pdf ket_qua/KT.pdf
# rút gọn: nhaxuong xuat <file.json> --kho A1 --pdf <ten.pdf>
```

Kết quả: `KT.pdf` (bìa, danh mục, ghi chú chung, rồi từng tờ bản vẽ theo thứ tự bộ, đúng khổ) và thư mục `KT_DXF/`
(mỗi tờ một tệp `.dxf` có 1 layout khổ thật, hình đặt bằng viewport đúng tỷ lệ). CLI in danh sách tờ và kết quả tự kiểm tra
(khung tên đủ thông tin, số tờ liên tục, danh mục khớp, chữ in ≥ 1,8 mm, không chồng, không tràn khung).

| Tuỳ chọn | Ý nghĩa |
|---|---|
| `--pdf <ten.pdf>` | Tệp PDF đầu ra (bắt buộc) |
| `--kho A1` | Khổ tờ (A0…A3); mặc định theo `ho_so.json` |
| `--dxf <đường dẫn>` | Thư mục DXF theo tờ (mặc định `<ten>_DXF/`), hoặc tên tệp khi gộp |
| `--dxf-gop` | Một tệp DXF nhiều layout thay vì mỗi tờ một tệp |
| `--ho-so <tep.json>` | Cấu hình bộ hồ sơ: tiền tố số tờ (KT), số bắt đầu, giai đoạn, nhóm hình xếp chung tờ, bìa, ghi chú chung, vật liệu thêm (mẫu: `src/NhaXuong.Drawing/CauHinh/ho_so.json`) |
| `--png <thư mục>` | Render từng trang PDF ra PNG để soát bố cục (`tools/pdf_png.py`) |
| `--chuan-ban-ve`, `--thu-vien-cua`, `--quy-tac…`, `--ngay` | Như lệnh `ve`. Mẫu khung tên công ty: `khungTen.mau` trong `chuan_ban_ve.json` |

Người ký trong khung tên lấy `thongTin.nguoiKy` (`chuNhiem`, `chuTri`, `thietKe`, `ve`, `kiemTra`) và giai đoạn `thongTin.giaiDoan`
của tệp mô hình; bỏ trống thì lấy cấu hình. Muốn có DWG: mở DXF bằng AutoCAD rồi lưu DWG, hoặc chuyển hàng loạt bằng ODA File Converter.

Đo tỷ lệ in trên PDF: `python tools/do_ty_le.py KT.pdf 4 150 1 2 6000` (trang 4, tỷ lệ 1:150, trục 1–2 cách 6000 mm).

### Xuất bộ bản vẽ kết cấu (mốc 6)

```bash
dotnet run --project src/NhaXuong.Cli -- ketcau mau/mau1_thep_1nhip_24x72.json -o ket_qua/KC --png
# rút gọn: nhaxuong ketcau <file.json> -o <thu_muc> [--png] [--kho A1] [--ngay dd/MM/yyyy] [--quy-tac-ket-cau <tep.json>]
```

Dựng mô hình kết cấu từ cùng lưới trục / cột / mái của kiến trúc (khung ngang, vai cột, dầm cầu trục, xà gồ, giằng, văn phòng BTCT, móng),
in tóm tắt và các mục kiểm tra (cao độ khớp kiến trúc, cầu trục, liên kết, giằng theo khối nhiệt độ, xà gồ, móng), rồi xuất mỗi tờ một DXF
`<ten>_KC-MB-MONG.dxf`, `_KC-CT-MONG`, `_KC-MB-COT`, `_KC-KHUNG-NGANG`, `_KC-MB-MAI`, `_KC-GIANG-COT`, `_KC-CT-LIEN-KET`,
`_KC-THEP-BTCT` (khi có cấu kiện BTCT), `_KC-THONG-KE`; `--png` render ảnh cạnh DXF. Tiết diện là **sơ bộ** (nhập hoặc theo cấu hình
`src/NhaXuong.Core/CauHinh/ket_cau.json`); lệnh `kiemtra` cũng in phần tóm tắt kết cấu.

### Bộ hồ sơ kết cấu hoàn chỉnh theo tiết diện đã tính (mốc 8)

```bash
dotnet run --project src/NhaXuong.Cli -- hosokc mau/mau3_btct_18x54_van_phong.json --pdf ket_qua/KC_A1.pdf --ngay 12/12/2026
# nhaxuong hosokc <tep.json> --pdf <ten.pdf> [--kho A1] [--dxf <thu_muc>] [--dxf-gop] [--ho-so <tep.json>] [--png <thu_muc>] [--khong-docx]
```

Thiết kế thép (TCVN 5575) → BTCT + móng (TCVN 5574/9362/10304) → dựng bản vẽ KC từ mô hình đã thiết kế → xếp bộ (bìa, danh mục, ghi chú chung
có vật liệu / tải trọng / tiết diện đã chọn, khung tên `KC-01…`, **dải cảnh báo "thiết kế sơ bộ – kỹ sư kiểm tra và ký" trên mọi tờ**).
Đầu ra cạnh PDF: `<goc>_DXF/` (mỗi tờ một DXF; AutoCAD Save As DWG), `<goc>_THUYET-MINH.pdf/.docx` (một tập tải trọng + thép + BTCT + móng,
có bìa và mục lục), `<goc>_DA-THIET-KE.json`, `<goc>_TIET-DIEN-THEP.xlsx`, `_TIET-DIEN-BTCT.xlsx`, `_TAI-TRONG.xlsx`.
Mã thoát 3 nếu còn cấu kiện không đạt hoặc tự kiểm tra còn vấn đề. Mẫu: `mau/ket_qua_moc8/`.

Trường mô hình do thiết kế ghi (đọc lại được bằng mọi lệnh): `ketCau.daThietKe {thep, btct, mong, ngay, thuyetMinh}`,
`ketCau.cotThep.{cotBien|cotGiua|cotHoi|cotVanPhong|keo|damVanPhong}` (số thanh, Φ, đai, μ/η), `ketCau.mong[].nTinhToan/mTinhToan/apLucTb/apLucMax/pCocMax/heSoSuDung`,
`vanPhong.thepSanDuoi/thepSanTren`.

### Xuất mô hình IFC4 cho Revit / BIM (mốc 9)

```bash
dotnet run --project src/NhaXuong.Cli -- ifc mau/ket_qua_moc8/mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE.json --xuat ket_qua/mau1.ifc --kiem-tra
# nhaxuong ifc <tep.json> --xuat <ten.ifc> [--kiem-tra] [--tac-gia <ten>] [--ngay dd/MM/yyyy] [--quy-tac* <tep.json>]
```

Xuất IFC4 (ISO 16739-1:2018, đơn vị mm, gốc giao trục 1-A, ±0.000 = nền xưởng; khung nhìn tham chiếu):

| Mô hình | Lớp IFC | Ghi chú |
|---|---|---|
| Lưới trục (cả trục phụ) | `IfcGrid` + `IfcGridAxis` | trục ngang 1, 2… = UAxes; trục dọc A, B… = VAxes; vươn 3 m ra ngoài trục biên |
| Cao độ | `IfcBuildingStorey` | MÓNG (đáy móng), TẦNG 1 ±0.000, tầng văn phòng, VAI CỘT (có cầu trục), ĐỈNH CỘT |
| Cột khung, cột hồi, cột văn phòng | `IfcColumn` COLUMN | tiết diện tham số (`IfcIShapeProfileDef`, `IfcRectangleProfileDef`); cột hồi xoay (h theo trục X) |
| Kèo / dầm mái, dầm cầu trục, dầm sàn VP, giằng móng | `IfcBeam` BEAM | kèo cắt tại mặt cột; nách vát là khối đa diện đúng hình, mặt trên phẳng với kèo |
| Xà gồ mái / tường, giằng mái / cột, thanh chống | `IfcMember` PURLIN / MEMBER / BRACE / STRUT | xà gồ mái nghiêng theo mái, xà gồ tường quay ra ngoài |
| Tường xây, tấm bao che, vách ngăn | `IfcWall` SOLIDWALL / ELEMENTEDWALL / PARTITIONING | phần xây và phần tấm tách riêng, mép ngoài phẳng; tường hồi theo dốc mái |
| Cửa đi, cửa cuốn, cửa sổ | `IfcOpeningElement` + `IfcDoor` / `IfcWindow` | lỗ khoét mọi phần tường mà cửa đi qua; cửa lấp lỗ của tường chứa bậu |
| Nền, sàn văn phòng (có lỗ thang), mặt mái | `IfcSlab` BASESLAB / FLOOR / ROOF | mặt mái gom trong `IfcRoof` |
| Móng đơn, đài cọc, móng băng (+ cổ móng); cọc | `IfcFooting` PAD_FOOTING / PILE_CAP / STRIP_FOOTING; `IfcPile` | kích thước đã tính khi mô hình có `ketCau.mong` |

Mỗi phần tử có vật liệu (`IfcMaterial`), `Pset_*Common` (Reference = tiết diện, LoadBearing, IsExternal), Pset `NhaXuong_ThongTin`
(mã, ký hiệu, vị trí, tiết diện, nguồn tiết diện, liên kết, cốt thép…) và `BaseQuantities` (chiều dài, thể tích, khối lượng thép).
GlobalId sinh tất định từ mã phần tử: xuất lại sau khi sửa mô hình, phần tử giữ nguyên id. Dùng `<goc>_DA-THIET-KE.json` của `hosokc`
để IFC mang tiết diện đã tính. `--kiem-tra` ghi `<ten>_KIEM-TRA-IFC.json` và chạy `tools/kiem_tra_ifc.py` (IfcOpenShell) → `<ten>_BAO-CAO-KIEM-TRA-IFC.md`.
Xem nhanh: `python3 tools/ve_ifc_png.py <ten.ifc> <anh.png> [--bo IfcWall,IfcSlab]`. Mẫu: `mau/ket_qua_moc9/`.

Mở trong Revit: *Insert → Link IFC* (giữ liên kết, cập nhật khi xuất lại) hoặc *File → Open → IFC* (tạo tệp .rvt; phần tử thành
DirectShape, category theo bảng ánh xạ lớp IFC của Revit – *IFC Options*; lưới trục và cao độ đọc từ IfcGrid / IfcBuildingStorey).
Chưa mở thử bằng Revit thật trong môi trường đám mây: anh mở 3 tệp mẫu để xác nhận.
Muốn đối tượng Revit "thật" (family hệ thống, sửa được tham số) thì dùng add-in `NhaXuong.Revit` (mốc 9 luồng B) – đọc cùng `MoHinh3D` nên trùng mã phần tử.

### Dựng mô hình trực tiếp trong Revit 2026 (add-in, mốc 9)

Add-in `NhaXuong.Revit` (.NET 8) đọc tệp JSON mô hình (hoặc `_DA-THIET-KE.json`) và dựng bằng phần tử Revit thật: Level, lưới trục, cột, dầm /
kèo / xà gồ / giằng, móng, tường, cửa, sàn, mái – ưu tiên family công ty, thiếu thì family thư viện Revit, cuối cùng DirectShape.
Phần tử trùng mã với IFC. Build trên Windows: `dotnet build src/NhaXuong.Revit -c Release` (tự chép vào
`%APPDATA%\Autodesk\Revit\Addins\2026`), mở Revit → tab **Nhà xưởng** → *Dựng mô hình*.
Chi tiết build, cài, cấu hình family, danh sách thử: [src/NhaXuong.Revit/HUONG_DAN.md](src/NhaXuong.Revit/HUONG_DAN.md). Kế hoạch dựng 3 mẫu: `mau/ket_qua_moc9/revit/`.

Tuỳ chọn của lệnh `ve`:

| Tuỳ chọn | Ý nghĩa |
|---|---|
| `-o <thu_muc>` | Thư mục ghi tệp DXF |
| `--ty-le 200` | Cố định tỷ lệ; bỏ trống thì tự chọn 1:100, 1:150 hoặc 1:200 (mặt cắt thử 1:50 trước; tỷ lệ dự phòng 1:250, 1:500 kèm cảnh báo) |
| `--kho A1` | Khổ giấy (A0…A3 theo cấu hình) |
| `--chuan-ban-ve <tep.json>` | Thay chuẩn layer, chữ, kích thước, khung tên bằng chuẩn công ty |
| `--quy-tac <tep.json>` | Thay cấu hình quy tắc thiết kế (bước quy chuẩn, giới hạn khe nhiệt…) |
| `--quy-tac-kien-truc <tep.json>` | Thay cấu hình kiến trúc (tường mặc định, tự bố trí cửa, giới hạn cửa, văn phòng, nền) |
| `--thu-vien-cua <tep.json>` | Thay thư viện block cửa (dùng block DXF của công ty) |
| `--png` | Gọi `tools/ve_png.py` render ảnh PNG cạnh tệp DXF, đúng khổ giấy của từng tờ |
| `--ngay dd/MM/yyyy` | Ngày ghi trong khung tên |

Lệnh `ve` xuất cả bộ tờ: `<ten>_MB-DINH-VI.dxf`, `<ten>_MB-KIEN-TRUC.dxf`, `<ten>_MB-VP-TANG-<n>.dxf` (khi có văn phòng),
`<ten>_MB-MAI.dxf`, `<ten>_MAT-DUNG-1…4.dxf`, `<ten>_MAT-CAT-1-1.dxf`, `<ten>_MAT-CAT-2-2.dxf`, `<ten>_CT-THANG-<ma>.dxf` (mỗi cầu thang một tờ chi tiết), `<ten>_THONG-KE-CUA.dxf`.
Cầu thang vẽ trên mặt bằng kiến trúc / mặt bằng từng tầng văn phòng (bậc, đường cắt, LÊN/XUỐNG, cao độ) và trỏ sang tờ chi tiết.
Vị trí mặt cắt và hướng nhìn mặt đứng lấy đúng ký hiệu đặt trên mặt bằng kiến trúc; mọi cao độ đọc từ cùng một mô hình mái.

Mã thoát: `0` thành công · `1` sai cú pháp lệnh · `2` dữ liệu nhập có lỗi (thông báo chỉ rõ ô sai, ví dụ `khoiNha.nhip[1]`) · `3` đã xuất nhưng bước tự kiểm tra trình bày còn vấn đề.

## Tải trọng và tổ hợp

```bash
dotnet run --project src/NhaXuong.Cli -- taitrong mau/mau1_thep_1nhip_24x72.json --xuat ket_qua/
```

Xuất `ket_qua/<ten>_TAI-TRONG.xlsx` (mỗi bảng một trang: ThongSo, TinhTai, HoatTai, Gio, CauTruc, TruongHopTai, HinhHocKhung,
TaiKhung, ToHop, CanCu; các ô diễn giải có công thức Excel để kiểm tra tay) và thư mục `<ten>_TAI-TRONG_csv/` cùng nội dung.

| Tuỳ chọn | Ý nghĩa |
|---|---|
| `--xuat <tep.xlsx\|thu_muc>` | Tệp Excel đầu ra hoặc thư mục |
| `--dinh-dang xlsx\|csv\|ca-hai` | Mặc định `ca-hai` |
| `--cau-hinh-tai <tep.json>` | Thay bảng hệ số `src/NhaXuong.Structural/CauHinh/tai_trong.json` (mỗi hệ số ghi căn cứ điều khoản) |
| `--tai-trong <tep.json>` | Khai báo tải riêng, thay cho mục `taiTrong` trong tệp mô hình |

Mục tuỳ chọn `taiTrong` trong tệp mô hình (bỏ trống thì tự tính từ mô hình và cấu hình):

```json
"taiTrong": {
  "gio": { "w0": 0.83, "ciDuong": 0.8, "ciAm": -0.5, "cachLayZe": "TheoCaoDo" },
  "hoatTaiMai": 0.3,
  "tinhTaiMaiThem": 0.15,
  "cauTruc": [ { "pMax": 72, "pMin": 28, "xeCon": 21, "beRong": 5000, "khoangCachBanh": 3500, "hang": "catalogue hãng X" } ],
  "sanThaoTac": [ { "ten": "Sàn kỹ thuật", "tuTrucNgang": "2", "denTrucNgang": "4", "tuTrucDoc": "A", "denTrucDoc": "B", "caoDo": 4500, "hoatTai": 5 } ],
  "dacBiet": [ { "ten": "Xe nâng va vào cột", "phanTu": "C-A", "huong": "Ngang", "viTri": 1000, "giaTri": 50 } ]
}
```

Đơn vị: kN, m (cao độ, kích thước khai báo vẫn là mm như phần còn lại của mô hình). Tải trong trường hợp tải là giá trị tiêu chuẩn;
hệ số tổ hợp đã gồm γf × ψ. Đối chiếu với tính tay và ví dụ IBST: [mau/ket_qua/tai_trong/DOI_CHIEU.md](mau/ket_qua/tai_trong/DOI_CHIEU.md).
`python3 -I tools/kiem_tra_xlsx.py <tep.xlsx>` tính lại mọi công thức trong tệp Excel bằng LibreOffice và so với giá trị phần mềm.

## Tệp mô hình JSON

Đơn vị mm, cao độ so với ±0.000. Ví dụ rút gọn:

```json
{
  "schemaVersion": "1.4",
  "thongTin": { "ten": "Xưởng cơ khí", "maHoSo": "NX01",
                "diaDiem": { "ten": "Bắc Ninh", "vungGio": "II-B", "dangDiaHinh": "B" } },
  "khoiNha": {
    "loaiKhung": "ThepTienChe",               // hoặc "Btct" (+ "phuongPhapThiCong": "LapGhep" | "ToanKhoi")
    "moiTruongNhiet": "KhongSuoi",            // "CoSuoi" | "HoNgoaiTroi" – dùng cho giới hạn khe nhiệt
    "nhip": [24000],                          // nhịp giữa các trục dọc A, B, C…
    "chiaBuoc": { "chieuDaiTong": 72000, "buocMongMuon": 6000 },   // hoặc "buocCot": [6000, 6000, …]
    "caoDoDinhCot": 8000, "doDocMai": 10, "cuaTroi": false,
    "trucPhu": [ { "phuong": "Doc", "sauTruc": "A", "khoangCach": 6000 } ],  // sinh trục A'
    "kheNhiet": { "cheDo": "TuDong" },        // "TheoKhaiBao" + "taiTruc": ["11"] | "Khong"
    "baoChe": { "mepNgoaiDenTruc": 200 }
  },
  "cauTruc": [ { "nhip": 1, "sucNang": 5, "nhipCauTruc": 22000, "caoDoDinhRay": 5500, "timRayDenTruc": 1000,
                 "chieuCaoGabarit": 1200, "b1": 200 } ],   // Hk, B1 bỏ trống thì tra bảng theo sức nâng (cấu hình cauTruc)
  "khoiVanPhong": { "tuTrucNgang": "1", "denTrucNgang": "3", "tuTrucDoc": "A", "denTrucDoc": "B",
                    "soTang": 2, "chieuCaoTang": [3600],
                    "phong": [ { "ten": "Phòng họp", "tang": 2, "dienTich": 36 }, { "ten": "WC nam", "tang": 1, "dienTich": 12, "laWc": true } ] },
  "kienTruc": {
    "tuDongBoTriCua": true,                   // tự thêm cửa cuốn đầu hồi, thoát hiểm, cửa sổ, louver vào chỗ còn trống
    "tuongBao": [ { "truc": "A", "phanXay": { "cao": 1500, "day": 200, "vatLieu": "GachRong" },
                    "phanTren": { "loai": "PanelPu", "day": 50 } } ],      // mặt không khai báo lấy mặc định
    "vachNgan": [ { "truc": "11", "tuTruc": "A", "denTruc": "B", "vatLieu": "GachRong", "day": 200, "cao": 3000 } ],
    "cua": [ { "loai": "CuaCuon", "rong": 4000, "cao": 4500, "truc": "B", "tuTruc": "9" },          // giữa ô 9–10
             { "loai": "CuaTruot", "rong": 3000, "cao": 2800, "truc": "11", "tuTruc": "A", "khoangCach": 12000, "ma": "CT-A" } ],
    "nen": { "rongViaHe": 1000, "rongRanh": 300, "kheCoGianX": 6000, "kheCoGianY": 6000 },
    "huongBac": 0,                             // góc mũi tên Bắc, độ, ngược chiều kim đồng hồ
    "mai": {                                   // mốc 3; mọi ô bỏ trống thì lấy cấu hình mục "mai"
      "dang": "HaiMaiDoc",                     // "MotMaiDoc" (+ "phiaThap": "Dau" | "Cuoi") | "NhieuNhipMangXoiGiua" | "RangCua"
      "doDoc": 10,                             // %, bỏ trống = khoiNha.doDocMai; cảnh báo nếu nhỏ hơn tối thiểu của loại tôn
      "diemMai": "VuonMai", "vuonMai": 300,    // hoặc "Seno" + "caoSeno": 900
      "ton": { "loai": "SongVuong", "day": 0.47, "mauSac": "xanh ngọc", "maMau": "BS-XN01" },   // SongTron | KlipLok | SeamLock
      "cachNhiet": { "loai": "BongThuyTinh", "day": 50 }, "luoi": true,                         // PU | Eps | Khong
      "cuaTroi": { "loai": "CuaTroi", "rong": 3000, "cao": 1000 },                              // hoặc "ThongGioNoc"
      "tamLaySang": { "tyLe": 5 }              // hoặc "viTri": [ { "tuTruc": "2", "denTruc": "10" } ], "soTamMoiO": 1
    },
    "mangXoi": { "rong": 300, "sau": 200, "doDoc": 0.5, "vatLieu": "Máng xối tôn mạ kẽm dày 0,8 mm" },  // "mangXoiGiua" tương tự
    "ongThoatNuoc": { "duongKinh": 114, "dienTichToiDa": 200, "khoangCachToiDa": 24000 },       // m² mái mỗi ống, mm giữa hai ống
    "opTrangTri": [ { "truc": "A", "tuTruc": "5", "denTruc": "8", "tuCao": 6800, "denCao": 8000, "vatLieu": "Tấm ốp alu", "maMau": "AL-W01" } ],
    "cauTaoNen": [ "Bê tông B20 dày 200…", "…" ],  // bỏ trống thì lấy cấu hình cauTao.nen
    "cauThang": [                              // mốc 4; văn phòng ≥ 2 tầng không khai báo thì tự đặt thang 2 vế BTCT trong ô thang
      { "ma": "T1", "loai": "HaiVe",           // "MotVe" | "BaVeChuU" | "Xoan" | "ThepDocDung"
        "vatLieu": "ThepBan",                  // "Btct" | "ThepXuongCa"
        "moTa": "Thang thép lên sàn thao tác +3.000",
        "goc": { "x": 800, "y": 1600 }, "huong": "YDuong", "quay": "Phai",   // chân thang, hướng lên, phía quay vế 2
        "caoDoChan": 0, "caoDoDinh": 3000,
        "rongVe": 900,                         // bỏ trống: soBac, chieuCaoBac, rongMatBac tự tính theo 2h + b (cấu hình cauThang)
        "chieuNghi": { "sau": 1200 },
        "lanCan": { "kieu": "ThanhNgang", "cao": 1100, "khoangCach": 500, "tayVin": "Ống thép D42×2,5" } }
      // { "trongOThangVanPhong": true, "tuTang": 1, "denTang": 2, "loai": "HaiVe", "vatLieu": "Btct" }
    ]
  }
}
```

Khai báo kết cấu (schema 1.4, mọi mục tuỳ chọn; bỏ trống thì lấy `ket_cau.json`):

```json
"ketCau": {
  "diaChat": { "sucChiuTai": 150, "chieuSauChonMong": 1500, "moTa": "Sét pha dẻo cứng" },  // R (kPa), đáy móng (mm)
  "chanCot": "TuDong",                       // "Ngam" | "Khop"; tự động: thép có cầu trục → ngàm, không → khớp; BTCT → ngàm
  "loaiMong": "TuDong",                      // "Don" | "Bang" | "Coc"; tự động chuyển cọc khi R < 80 kPa hoặc cạnh móng > 4 m
  "loaiMongVanPhong": "Bang",
  "coc": { "canh": 300, "chieuDai": 18000, "sucChiuTai": 450 },
  "cotBien": { "h": 600, "b": 250 }, "keo": { "h": 600, "b": 200 }, "nach": { "h": 900 },
  "xaGoMai": { "h": 200, "khoangCach": 1200 },  // khoảng cách mặc định theo loại tôn
  "giangMai": "Φ20", "giangCot": "Φ22", "khoangGiang": [2, 11],  // khoang giằng: số thứ tự bước cột
  "vanPhong": { "sanDay": 120, "damB": 220, "damH": 500, "cotB": 300, "cotH": 300 }
}
```

Ba tệp mẫu đầy đủ nằm trong [`mau/`](mau), kết quả DXF + PNG của chúng trong [`mau/ket_qua/`](mau/ket_qua); bộ hồ sơ PDF A1 + DXF theo tờ trong [`mau/ket_qua_moc5/`](mau/ket_qua_moc5); bộ bản vẽ kết cấu (DXF + PNG từng tờ, PDF gộp) trong [`mau/ket_qua_moc6/`](mau/ket_qua_moc6).

## Nội lực khung phẳng

```bash
dotnet run --project src/NhaXuong.Cli -- noiluc mau/mau1_thep_1nhip_24x72.json --xuat ket_qua/bang_noi_luc.xlsx --bieudo M,N,V --png
dotnet run --project src/NhaXuong.Cli -- noiluc --kiem-chung ket_qua/   # chạy bài mẫu có lời giải tay
```

Mặc định giải **khung điển hình** (bề rộng nhận tải lớn nhất, gần giữa nhà); `--khung 2` hoặc `--khung tat-ca` để chọn khác.
Excel gồm: ThongSo (giả thiết, liên kết, quy ước dấu), Nut, Thanh (tiết diện sơ bộ, E, A, I, khớp), NoiLucTH (N, V, M từng trường hợp
tải tại đầu/giữa/cuối mỗi thanh), BaoNoiLuc (Mmax/Mmin/Nmax/Nmin/|V|max kèm nội lực tương ứng và mã tổ hợp – TTGH I), CucTri
(cực trị theo phần tử kể cả trong thân thanh), ChuyenVi, BaoChuyenVi (TTGH II), PhanLuc (từng trường hợp + bao cho móng), CanBang.
Biểu đồ: mỗi đại lượng một tờ A1 `<ten>_BIEU-DO-M_K<khung>.dxf` – hình lớn là bao TTGH I, các hình nhỏ là từng trường hợp tải.
`--so-do` ghi thêm `<ten>_SO-DO-TINH_K<khung>.json`; `python3 tools/doi_chieu_pynite.py <tep.json>` giải lại bằng PyNite và so.

Liên kết mặc định theo loại khung trong `src/NhaXuong.Structural/CauHinh/noi_luc.json` (thép có cầu trục: chân ngàm, cột–kèo cứng;
BTCT lắp ghép: chân ngàm, kèo gác khớp; đố cửa trời chân khớp; dầm sàn văn phòng gác khớp lên cột khung). Đổi riêng trong tệp mô hình:

```json
"noiLuc": { "chanCot": "Khop", "keoCot": "Cung", "dinhCotGiua": "Khop", "damSanCotKhung": "Cung", "khung": "4" }
```

Quy ước dấu: N dương kéo; M dương căng thớ dưới của kèo/dầm, căng thớ phải (+Y) của cột; biểu đồ M vẽ về phía thớ căng.

## Thiết kế kết cấu thép (TCVN 5575)

```bash
dotnet run --project src/NhaXuong.Cli -- thietke mau/mau1_thep_1nhip_24x72.json --xuat ket_qua/thiet_ke_thep
python3 tools/kiem_chung_thep.py ket_qua/thiet_ke_thep/mau1_thep_1nhip_24x72_KIEM-CHUNG-THEP.json --md bao_cao.md   # tính tay độc lập
```

Đầu ra: `<ten>_THUYET-MINH-THEP.docx/.pdf` (thuyết minh tính toán từng cấu kiện: nội lực tổ hợp quyết định, công thức thay số,
hệ số sử dụng, kết luận; cảnh báo "kỹ sư có chứng chỉ kiểm tra và ký" ở đầu, chân trang, cuối), `<ten>_TIET-DIEN-THEP.xlsx`
(TIET-DIEN: tiết diện đã chọn + hệ số; KIEM-TRA: mọi điều kiện kèm công thức; BIEN-DANG), `<ten>_DA-CHON.json` (mô hình gốc,
chỉ thay `ketCau` và `cauTruc[i].damCauTruc` bằng tiết diện đã chọn – dùng tiếp cho `ketcau`, `noiluc`, `thietke-btct` (luồng B) để thiết kế
móng theo khung đã chọn), `<ten>_KIEM-CHUNG-THEP.json`. `--chi-kiem-tra` chỉ kiểm tra tiết diện đang khai báo.
Vật liệu, γc, độ mảnh / biến dạng giới hạn, thư viện tiết diện, hệ số mục tiêu: `src/NhaXuong.Structural/CauHinh/thiet_ke_thep.json`
(mọi giá trị ghi nguồn), thay bằng `--cau-hinh-thiet-ke <tep.json>`.

## Thiết kế BTCT và móng (mốc 7 – luồng B)

```bash
dotnet run --project src/NhaXuong.Cli -- thietke-btct mau/mau3_btct_18x54_van_phong.json --xuat ket_qua/thiet_ke_btct
dotnet run --project src/NhaXuong.Cli -- thietke-btct --kiem-chung ket_qua/kc && python3 tools/kiem_chung_btct.py ket_qua/kc
```

> **Công cụ hỗ trợ thiết kế:** kỹ sư có chứng chỉ hành nghề kiểm tra và ký trước khi phát hành.

Thiết kế cột, dầm mái (khung BTCT), cột / dầm / sàn khối văn phòng BTCT (mọi loại khung) và móng (đơn hoặc cọc, mọi loại khung)
theo TCVN 5574:2018, TCVN 9362:2012, TCVN 10304:2014 từ nội lực bộ giải khung. Tự chọn tiết diện + cốt thép, giải lại khung với tiết diện
mới đến khi ổn định. Đầu ra: `<ten>_THUYET-MINH-BTCT.docx/.pdf` (số liệu, nội lực, công thức thay số, hệ số sử dụng, kết luận đạt/không),
`<ten>_TIET-DIEN-BTCT.xlsx` (tiết diện + hệ số sử dụng, mọi điều kiện kiểm tra, móng), `<ten>_CAP-NHAT-BTCT.json` (mô hình đã ghi
`ketCau.cotBien/cotGiua/cotHoi/keo`, `ketCau.vanPhong`, `ketCau.mong`; `--ghi-de` để ghi luôn vào tệp gốc). Thay cấu hình bằng
`--cau-hinh-btct <tep.json>` (mẫu: `src/NhaXuong.Structural/CauHinh/thiet_ke_btct.json`). Khai báo riêng trong mô hình:

```json
"thietKeBtct": { "capBeTong": "B25", "capBeTongMong": "B20", "thepDoc": "CB400-V", "thepDai": "CB240-T",
                 "diaChat": { "modunBienDang": 12000, "trongLuongRieng": 18 }, "soVongLap": 5 }
```

Sức chịu tải nền lấy `ketCau.diaChat.sucChiuTai`, cọc lấy `ketCau.coc {canh, chieuDai, sucChiuTai}`. Đổi cấp bê tông khung thì đổi
đồng thời `ket_cau.json` (E của bộ giải) – phần mềm cảnh báo khi hai nơi khác nhau.

## Cấu trúc solution

```
NhaXuong.sln
├─ src/NhaXuong.Core        netstandard2.0 – nạp được trong AutoCAD đời cũ (.NET Framework 4.8) và AutoCAD/Revit 2025+ (.NET 8)
│  ├─ ThuyetMinh/           TaiLieu (khối nội dung thuyết minh) + GhiDocx (Word) – dùng chung cho thiết kế thép và BTCT
│  ├─ MoHinh/               Lớp dữ liệu: CongTrinh, KhoiNha, CauTruc, KhoiVanPhong, CauKien (cột, dầm, kèo, sàn, tường, cửa, mái)
│  ├─ QuyTac/               Đặt tên trục, chia bước, dựng lưới, khe nhiệt, bố trí cột, DungMoHinh (điểm vào)
│  ├─ KiemTra/              Kiểm tra dữ liệu nhập, thông báo tiếng Việt kèm đường dẫn ô
│  ├─ LuuTru/               Đọc/ghi JSON có phiên bản schema
│  ├─ QuyTac/BoTriKienTruc*  Tường bao, vách, văn phòng, tự bố trí + kiểm tra cửa, mã cửa, nền, ký hiệu mặt cắt/đứng,
│  │                         mái (BoTriKienTruc.Mai: mặt mái, máng xối, ống thoát nước, cửa trời, tấm lấy sáng, cao độ, khe hở cầu trục)
│  ├─ MoHinh3D/             Mô hình 3D trung lập (mốc 9): Truc3D, CaoDo3D, Thanh3D, Tuong3D, San3D, MatMai3D, Mong3D, Coc3D, Cua3D;
│  │                         DungMoHinh3D dựng từ MoHinhDaDung – đầu vào chung của IFC và add-in Revit
│  ├─ KetCau/               Mô hình kết cấu (MoHinhKetCau: khung ngang, cột, dầm cầu trục, xà gồ, giằng, móng, văn phòng, cốt thép sơ bộ, kiểm tra)
│  │                         và DungKetCau (dựng từ lưới trục / cột / mái kiến trúc + ket_cau.json)
│  └─ CauHinh/              quy_tac_thiet_ke.json, kien_truc.json, ket_cau.json (nhúng sẵn): bước quy chuẩn, giới hạn khe nhiệt kèm nguồn TCVN, quy tắc kiến trúc
├─ src/NhaXuong.Drawing     net48 + net8.0 (netDxf chỉ phát hành cho net48/net6+)
│  ├─ TrungGian/            Lớp vẽ trung gian: đường, đa tuyến, chữ, kích thước, tô, block, tờ giấy
│  ├─ BoGhi/                IBoGhiBanVe + BoGhiDxf (netDxf), BoGhiHoSoDxf (layout + viewport mỗi tờ), BoGhiPdf (PDFsharp, vector)
│  ├─ BoCuc/                Đo chữ theo số đo Arial, tự kiểm tra chồng chữ/đè kích thước/tràn khung, KiemTraHoSo (cả bộ tờ)
│  ├─ BanVe/                ToGiay, MatBangCoSo, MatBangDinhVi, MatBangKienTruc (cả nhà / từng tầng văn phòng), BangThongKeCua,
│  │                         MatBangMai, HinhDungCoSo (cao độ, ghi chú vật liệu, ký hiệu chi tiết), MatDung, MatCat,
│  │                         ChiTietCauThang, ChiTietCua,
│  │                         BieuDoNoiLuc (tờ biểu đồ M/N/V, dữ liệu trung lập không phụ thuộc Structural)
│  ├─ BanVe/KetCau/         Bộ bản vẽ KC: MB móng, chi tiết móng, MB định vị cột, sơ đồ khung ngang, MB kết cấu mái, hệ giằng cột,
│  │                         chi tiết liên kết, thép BTCT – sàn văn phòng, thống kê thép (BoBanVeKetCau: danh mục, số tờ)
│  ├─ HoSo/                 XepHoSo (xếp hình lên tờ, chọn tỷ lệ, tách tờ, đánh số; chế độ KC có dải cảnh báo), ToDacBiet (bìa, danh mục, ghi chú chung)
│  └─ CauHinh/              chuan_ban_ve.json, thu_vien_cua.json, ho_so.json (nhúng sẵn): layer, chữ, dim, khổ giấy, mẫu khung tên, block cửa, bộ hồ sơ
├─ src/NhaXuong.Structural  netstandard2.0 – tải trọng và tổ hợp theo TCVN 2737:2023
│  ├─ TaiTrong/             LapTaiTrong (khung ngang, điểm vào), TinhTinhTaiHoatTai, TinhGio, TinhCauTruc, LapToHop, KhaiBaoTaiTrong
│  ├─ NoiLuc/               SoDoTinh (nút, thanh, gối, khớp), GiaiKhung (ma trận độ cứng), DungSoDoTinh (từ mô hình + tải mốc 4),
│  │                         PhanTichNoiLuc (tổ hợp, bao, bảng), KiemChung (bài mẫu có lời giải tay)
│  ├─ Btct/                 Thiết kế BTCT & móng: TinhTietDien (uốn, cắt, nứt, độ cứng), TinhCot (nén lệch tâm), TamKirchhoff (ô bản),
│  │                         TinhMong (móng đơn, cọc), ThietKeBtct (chọn tiết diện + lặp giải khung), XuatThietKeBtct (thuyết minh, Excel, ghi mô hình)
│  ├─ ThietKeThep/          TieuChuanThep (φ, φe, φb, c, giới hạn cục bộ, μ), KiemTraCauKien (cột, kèo, cột hồi),
│  │                         ThietKeKhungThep (vòng chọn tiết diện + giải lại), ThietKePhu (xà gồ, dầm cầu trục, giằng), ThuyetMinhThep
│  ├─ HoSo/                 ThietKeTongHop (mốc 8: thép → BTCT + móng → thuyết minh gộp có mục lục, bảng ghi chú KC)
│  ├─ Xuat/                 GhiBang: Excel .xlsx (không cần thư viện ngoài, có công thức) và CSV; GhiSoDoTinh: JSON sơ đồ + kết quả
│  └─ CauHinh/              tai_trong.json, noi_luc.json, thiet_ke_thep.json, bang_phi_e.json, thiet_ke_btct.json (nhúng sẵn):
│                            hệ số tải kèm điều khoản; vật liệu E, liên kết mặc định; vật liệu thép/BTCT, giới hạn, thư viện tiết diện; bảng φe
├─ src/NhaXuong.Ifc         netstandard2.0 – BoGhiStep (ISO 10303-21, \X2\ tiếng Việt, GlobalId tất định), GhiIfc (MoHinh3D → IFC4),
│                            BangKiemTraIfc (giá trị kỳ vọng cho tools/kiem_tra_ifc.py)
├─ src/NhaXuong.Cli         net8.0 – lệnh `nhaxuong`
├─ src/NhaXuong.Revit.KeHoach  netstandard2.0 – MoHinh3D → kế hoạch dựng Revit (level, trục, loại, phần tử), tự kiểm tra, cấu hình family
├─ src/NhaXuong.Revit       net8.0-windows – add-in Revit 2026 (solution riêng NhaXuong.Revit.sln), xem HUONG_DAN.md
├─ tests/NhaXuong.Tests     xUnit – chia trục, đặt tên trục, kiểm tra dữ liệu, bố trí cột, khe nhiệt, bản vẽ, kết cấu (xà gồ, giằng, móng), mô hình 3D + IFC
├─ tests/NhaXuong.Revit.Tests  xUnit – kế hoạch dựng Revit 3 mẫu, khớp mã IFC, cấu hình family
├─ tests/NhaXuong.Structural.Tests  xUnit – tải trọng (số liệu tính tay, ví dụ IBST), tổ hợp, Excel; bộ giải (lời giải tay, cân bằng, 3 mẫu)
├─ mau/                     3 mô hình mẫu + ket_qua/ (DXF, PNG; tai_trong/, noi_luc/) + ket_qua_moc5/ (PDF A1 + DXF) + ket_qua_moc6/ (KC) + ket_qua_moc8/ (bộ KC đã tính + thuyết minh) + ket_qua_moc9/ (IFC4 + báo cáo kiểm tra)
└─ tools/                   ve_png.py (DXF → PNG), pdf_png.py (PDF → PNG từng trang), do_ty_le.py (đo tỷ lệ in trên PDF),
                            kiem_tra_xlsx.py (tính lại Excel tải), doi_chieu_pynite.py (giải lại bằng PyNite),
                            kiem_chung_thep.py (tính tay độc lập thiết kế thép), kiem_chung_btct.py (lời giải tay BTCT & móng),
                            kiem_tra_ifc.py (mở lại IFC bằng IfcOpenShell, kiểm tra đủ đối tượng / đúng vị trí), ve_ifc_png.py (IFC → ảnh 3D)
```

Các mốc sau dự kiến thêm liên kết, chân cột trong `NhaXuong.Structural`, `NhaXuong.Etabs`, `NhaXuong.AutoCAD`.

## Thay chuẩn công ty

Sao chép `src/NhaXuong.Drawing/CauHinh/chuan_ban_ve.json`, sửa tên layer, màu, kiểu nét, cỡ chữ, thông tin công ty và người ký trong `khungTen`,
rồi chạy với `--chuan-ban-ve <tep_cua_ban.json>`. Tương tự với `src/NhaXuong.Core/CauHinh/quy_tac_thiet_ke.json` và `--quy-tac`,
`src/NhaXuong.Core/CauHinh/kien_truc.json` và `--quy-tac-kien-truc` (mốc 3 thêm các mục `mai` – độ dốc tối thiểu theo loại tôn,
`mangXoi` – căn cứ bố trí ống thoát nước, `cauTruc` – bảng Hk/B1 và khe hở tối thiểu, `tietDienSoBo` – tiết diện kèo vẽ sơ bộ,
`matDung` – hoàn thiện và màu mặc định, `cauTao` – các lớp nền/mái/tường, `matCat` – giằng cột, ghi chú chung).
Mốc 4 thêm mục `cauThang`: giới hạn h, b, 2h + b, góc dốc, thông thuỷ, lan can theo 3 nhóm `VanPhong` / `CongNghiep` / `DocDung`
(kèm nguồn, kỹ sư đối chiếu), kích thước mặc định, tiết diện sơ bộ bản thang / dầm chiếu nghỉ / limông và ghi chú cấu tạo thang.

**Block cửa của công ty:** sao chép `src/NhaXuong.Drawing/CauHinh/thu_vien_cua.json`, với loại cửa cần thay điền
`"tepDxf": "block_cua.dxf", "tenKhoi": "CUA_CUON", "rongGoc": 1000, "dayGoc": 200` (đường dẫn tương đối so với tệp cấu hình;
block vẽ với gốc tại tâm cửa trên tim tường, X dọc tường, Y về phía cánh mở), rồi chạy với `--thu-vien-cua <tep.json>`.
Mỗi mã cửa là một block `NX_CUA_<mã>`, sửa block đó trong AutoCAD là đổi tất cả cửa cùng mã.
