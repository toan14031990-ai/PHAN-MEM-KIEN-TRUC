# NT-FACTORY

Phần mềm thiết kế kiến trúc nhà xưởng.

Phần mềm hỗ trợ thiết kế nhà xưởng công nghiệp (khung thép tiền chế, khung BTCT, có cầu trục, có thể kèm khối văn phòng).
Người dùng mô tả công trình bằng một tệp JSON; phần mềm dựng **một mô hình công trình trung tâm** rồi sinh mọi đầu ra từ đó,
nên bản vẽ, tính toán, mô hình ETABS/Revit và khối lượng luôn khớp nhau.

> Kết quả là công cụ hỗ trợ thiết kế. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.

**Mốc 1:** mô hình trung tâm, lưới trục, định vị cột, xuất tờ A1 *MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT* ra DXF.
**Mốc 2 – mặt bằng kiến trúc:** tường bao, vách, cửa (tự bố trí + kiểm tra), khối văn phòng nhiều tầng, nền và ngoài nhà;
xuất bộ tờ *MẶT BẰNG KIẾN TRÚC*, *MẶT BẰNG TẦNG n KHỐI VĂN PHÒNG*, *THỐNG KÊ CỬA*.
**Mốc 3 – mái, mặt đứng, mặt cắt:** mái (dạng, độ dốc, vươn mái/sênô, cửa trời, tấm lấy sáng, vật liệu), máng xối và ống thoát nước
tự bố trí, cao độ tự tính, kiểm tra khe hở cầu trục; xuất *MẶT BẰNG KIẾN TRÚC MÁI*, 4 *MẶT ĐỨNG*, *MẶT CẮT A-A* (dọc) và *B-B* (ngang).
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
**Mốc 8 – xuất ETABS (luồng B):** lệnh `nhaxuong etabs` ghi mô hình kết cấu (không gian + khung phẳng) ra `.e2k` cho ETABS, kèm
giá trị kỳ vọng; đã giải lại độc lập bằng PyNite và so với nội lực / tiết diện mốc 6–7 ([báo cáo](mau/ket_qua_moc8/etabs/BAO_CAO_KIEM_CHUNG_ETABS.md)).
**Mốc 11 – kết nối ETABS API hai chiều:** lệnh `nhaxuong etabs-run` tự mở ETABS (22+), dựng mô hình qua CSI OAPI, chạy phân tích + thiết kế,
đọc nội lực / chuyển vị / kết quả thiết kế về, so với phần mềm và đồng bộ tiết diện ([hướng dẫn](HUONG_DAN_ETABS_API.md),
[báo cáo chạy thử](mau/ket_qua_moc11/BAO_CAO_CHAY_THU_ETABS.md)).
Xem [TIEN_DO.md](TIEN_DO.md) để biết đã làm gì và việc còn lại.

## Nhãn hiệu và giấy phép

- Phần mềm độc lập, không thuộc và không liên kết với Autodesk. Chú thích nhãn hiệu: [giay-phep/nhan-hieu.txt](giay-phep/nhan-hieu.txt).
- Thư viện nguồn mở đi kèm: [giay-phep/thu-vien.txt](giay-phep/thu-vien.txt). Thêm thư viện mới thì thêm vào tệp này (test `NhanHieuTests` kiểm tra).

## Cài đặt

- .NET SDK 8 (Windows, Linux, macOS).
- Tuỳ chọn, để kiểm tra / xem tệp IFC: `pip install ifcopenshell numpy matplotlib` (`tools/kiem_tra_ifc.py`, `tools/ve_ifc_png.py`).
- Tuỳ chọn, để render ảnh PNG kiểm tra bản vẽ: Python 3 và `pip install ezdxf matplotlib pymupdf`
  (`pymupdf` cho `xuat --png` và `tools/do_ty_le.py`; trên Linux nên cài thêm `fonts-liberation` để chữ có số đo giống Arial).
- PDF dùng font Arial của máy; không có thì Liberation Sans hoặc DejaVu Sans. Đặt biến `NHAXUONG_FONT_DIR` để chỉ thư mục font khác.
- Song ngữ Trung, Hàn cần phông của thứ tiếng đó. Windows dùng Microsoft YaHei, Malgun Gothic; máy Linux chạy kiểm tra cài `fonts-wqy-microhei` (hoặc `fonts-wqy-zenhei`) và `fonts-nanum`.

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
| `--den-trang` | PDF và layout in đen trắng để nộp hồ sơ; mặc định in màu theo layer, màu nhạt được đậm lại cho rõ trên giấy trắng |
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
`<ten>_KC-MB-MONG.dxf`, `_KC-CT-MONG`, `_KC-CT-CO-MONG` (cổ móng, giằng móng), `_KC-MB-COT`, `_KC-KHUNG-NGANG`, `_KC-MB-MAI`, `_KC-GIANG-COT`, `_KC-CT-LIEN-KET`,
`_KC-CT-XA-GO` (lỗ khoan xà gồ, giằng, thanh chống xiên), `_KC-QUY-DINH-THEP` (quy định hàn, siết bu lông, bu lông neo; khung thép), `_KC-CT-NOC-GIO` (khi có nóc gió), `_KC-THEP-BTCT` (khi có cấu kiện BTCT), `_KC-THEP-COT` (thép cột theo tầng), `_KC-THEP-SAN` / `_KC-THEP-SAN-VP` (mặt bằng thép sàn tầng, sàn văn phòng), `_KC-THEP-THANG` (cầu thang BTCT), `_KC-CT-LANH-TO` (lanh tô cửa tường xây), `_KC-THONG-KE`; `--png` render ảnh cạnh DXF. Tiết diện là **sơ bộ** (nhập hoặc theo cấu hình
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

### Trần và đèn từng phòng
Khai ở `kienTruc.tran` (hộp thoại: nhóm "Trần và đèn", chi tiết ở trang "Trần, đèn"):

| Khoá | Ý nghĩa |
|---|---|
| `loai` | `Khong`, `ThachCaoTha` (thả 600×600), `ThachCaoChim` (khung chìm), `Panel`, `ChongAmTha`, `ChongAmChim`. Thiết kế mới lấy `ThachCaoTha`; tệp cũ không khai thì không có trần |
| `wc` | Trần phòng vệ sinh, mặc định `ChongAmTha` |
| `cao`, `caoWc` | Cao trần từ mặt sàn; để trống lấy theo `kien_truc.json`, tự hạ xuống dưới dầm |
| `boTriDen` | Tự đặt đèn theo độ rọi; tắt thì không đặt đèn nào |
| `xuong` | Đèn khu sản xuất theo công việc: `Khong`, `Kho`, `LapRapTho`, `LapRapTrungBinh`, `LapRapNho`, `LapRapChinhXac`. Thiết kế mới lấy `LapRapTrungBinh`; tệp cũ không khai thì không có |
| `doRoiXuong` | Độ rọi khu sản xuất, lux; trống thì theo công việc |
| `denThang` | Đèn buồng thang bộ, 150 lux |
| `phong[]` | Phòng chọn riêng: `ten`, `tang`, `loai`, `cao`, `doRoi` |

Số đèn N = E·S/(Φ·U·M). Độ rọi yêu cầu lấy số cao hơn giữa TCVN 7114-1:2008 và QCVN 22:2016/BYT theo tên phòng: văn phòng, họp 500; lễ tân, tiếp khách 300.
Vệ sinh, hành lang, kho lấy 300 lux theo yêu cầu, cao hơn mức tối thiểu 200, 100, 100 của tiêu chuẩn; bảng thống kê ghi cả hai số (`lux`, `luxTieuChuan`). Bảng độ rọi, mẫu đèn, hệ số sử dụng nằm ở mục `tran` của `kien_truc.json`; quang thông và hệ số là số sơ bộ, thay theo đèn được duyệt.
Khu sản xuất: kho 300 (tiêu chuẩn 100), lắp ráp thô 200, trung bình 300, chi tiết nhỏ 500, chính xác 750 lux. Đèn treo giữa hai khung, đáy đèn ngang đáy kèo hoặc đáy dầm phụ, tránh cột, vách, dầm, cầu trục.
Mẫu đèn 80 đến 200 W chọn theo chiều cao treo. Buồng thang: đèn dưới bản chiếu nghỉ, chiếu tới phía trên, chỗ trên cùng gắn tường. Chưa có đèn sự cố, đèn thoát nạn, đèn ngoài nhà, dây và tủ điện.
Dữ liệu dùng chung cho mặt bằng, bảng thống kê, mặt cắt, SketchUp, IFC, Revit, khối lượng, dự toán, tiến độ (`MoHinhKienTruc.Tran`, `KhuDen`, `CacDen()`).

### Xuất ETABS, Revit từ hộp thoại

- **Xuất ETABS…** ghi `<ten>_ETABS.e2k` (khung không gian). Trong ETABS: File > Import > ETABS .e2k Text File.
- **Xuất Revit…** ghi `<ten>_REVIT.json` và `<ten>_REVIT.ifc`. Revit 2026 có add-in: tab NT-FACTORY > Dựng mô hình, tệp vừa xuất được chọn sẵn. Bản Revit khác: File > Open > IFC.
- Cả hai mang tiết diện đã tính, cùng nguồn với bản vẽ kết cấu và thuyết minh (`XuatMoHinhTinh`).

### Xuất mô hình cho SketchUp

```bash
nhaxuong sketchup <tep.json> --xuat <ten>      # ra <ten>.bat, <ten>.rb, <ten>.dae
nhaxuong sketchup <tep.json> --xuat <ten> --phoi-mau <mau.json>   # đổi màu; chỉ cần ghi các màu muốn đổi
```

Trong hộp thoại: nút **Xuất SketchUp…** ghi ba tệp này rồi mở SketchUp dựng luôn.

- **`.bat` + `.rb`** (nên dùng): để hai tệp cùng thư mục, bấm đúp `.bat`. SketchUp mới nhất trên máy mở lên, tự dựng mô hình rồi lưu `<ten>.skp`. Nếu SketchUp hiện bảng báo có bản mới hay bảng chào thì đóng bảng, chọn mẫu, máy mới dựng tiếp.
  Cấu kiện giống nhau (cửa, cột, xà gồ, sóng tôn…) là bản sao của cùng một component, có tag theo nhóm và vật liệu đặt tên riêng; kính trong. Móng và chân cột nằm dưới nền: góc nhìn ngoài nhà, trong nhà tắt cả hai tag; góc "Chân cột, bu lông neo" bật cả hai, bê tông móng để trong, nền cắt sau lưng cột tại ±0.000.
- **`.dae`** (dự phòng): File > Import trong SketchUp. Có component và vật liệu nhưng không có tag, không có cọc. Độ bóng ghi theo độ nhám từng vật liệu và kính sáng, trong hơn so với SketchUp để đưa sang phần mềm render (D5).
- Không dùng IFC cho việc này: SketchUp nhập IFC thì mỗi phần tử thành một component riêng, sửa một cửa không đổi các cửa còn lại.
- Có cầu thang kèm lan can, vách ngăn và cửa buồng WC. Chưa có: thiết bị vệ sinh, ray và vai cầu trục, bản mã và bu lông liên kết khung, cốt thép (lệnh in danh sách phần chưa xuất).
- **Màu**: bộ mặc định ở `src/NhaXuong.SketchUp/phoi_mau.json` (trắng, ghi, xanh đậm). Màu khai trong phương án (tôn mái, tường, vùng ốp) luôn được dùng trước. Vào SketchUp vẫn đổi được ở bảng Materials, đổi một chỗ là đổi hết.
- **Mặt ngoài** (tag "Ốp mặt ngoài"): trang trí mặt tiền (khung cổng ốp alu, lam nhôm, dải ốp nối các ô cửa, logo NT và số điện thoại), diềm đỉnh tường, nẹp đầu mái. Mặt tiền là phía có nhiều cửa cuốn nhất. Phần trang trí mặt tiền cùng hình với mặt đứng CAD, chọn ở ô "Mặt tiền" của trang gọn hoặc `kienTruc.mauMatTien`: `VachKinh` (vách kính lớn, viền màu chữ L ngược, trụ ốp đá, mái hiên trắng; mặc định), `MangCheo` (khung có một chân là mảng chéo, lam chéo), `KhungCong` (khung cổng thẳng), `FullKinh` (vách kính khung nhôm phủ cả mặt tiền từ nền lên mái, mái đón có thanh treo, logo trên kính góc phải). Nhà văn phòng đứng riêng mặc định là cửa sổ từng phòng, ô "Mặt tiền" chọn được "Full kính" (`trangTriMatTien: true`, `mauMatTien: "FullKinh"`). Cửa ở mặt tiền chọn ở `kienTruc.cuaMatTien`: `CuaCuon` (mặc định) hoặc `CuaKinh` (cửa kính lối vào, cửa cuốn chuyển sang hông và phía sau). Mẫu `T3T-30x54` là nhà 3 tầng dựng sẵn kiểu này, có dải văn phòng sau mặt tiền (`kienTruc.vanPhongTang`) và WC ở mọi tầng. Đổi màu viền bằng `kienTruc.mauVienMatTien`, tắt bằng `kienTruc.trangTriMatTien: false`. Vách kính đầu hồi là cửa thật của mô hình nên có trong thống kê cửa, khối lượng, IFC, Revit.
- **Tường dọc nhà**: tấm hai màu xen kẽ theo bước cột (`kienTruc.tuongXenKe`, `mauTuongSang`, `mauTuongDam`); tường đã chọn màu riêng thì giữ màu đó. Chọn bằng bảng màu ở trang gọn, mục "Tường và cửa"; `mauTuongSang` cũng là màu của hai đầu hồi, và của cả nhà khi `tuongXenKe: false`. Màu tùy ý ghi dạng `xanh dương (RGB 58-105-170)`. Mặt đứng CAD vẽ màu đậm nhạt bớt cho dễ đọc, mô hình 3D giữ đúng màu.
- **Sân, ram dốc**: nền xưởng ±0.000, sân theo cốt sân ngoài nhà của phương án (mặc định -0.200), ram dốc ở mỗi cửa xe; cùng số liệu với bản vẽ CAD. Mặc định không dựng xe, người, hàng rào; cần quay hình thì tích ô "Sân đường, cảnh quan quanh nhà" (`kienTruc.canhQuan: true`, có thêm tờ mặt bằng tổng thể và khối lượng, dự toán sân đường), xe, người, đường nằm ở tag "Cảnh quan"; hàng rào, cổng xếp, nhà bảo vệ (lấy từ mô hình mẫu của anh Toản) ở tag "Hàng rào, nhà bảo vệ".
- **Vật liệu**: mỗi loại bề mặt một vật liệu có tên riêng, kèm vân (đường nhựa, sân, cỏ, đá, bê tông), độ nhám, độ kim loại; bảng ở `TinhChatVatLieu.cs`. Độ nhám, kim loại cần SketchUp 2025 trở lên, bản cũ chỉ có màu và vân.
- **Chân cột** (tag "Chân cột, bu lông neo"): vữa, bản đế, sườn đế, bu lông neo, long đen, hai đai ốc; cùng số liệu với tờ chi tiết CAD. Bản đế nằm dưới mặt nền, xem ở góc nhìn "Chân cột, bu lông neo" hoặc tắt tag "Nền", "Sân".
- **Góc nhìn**: 8–10 scene có sẵn (mặt tiền, phối cảnh góc, toàn cảnh, ngang tầm mắt, góc sau, khung kết cấu, bên trong từng tầng, bỏ tôn mái nhìn xuống), hướng nắng theo hướng bắc của phương án, bóng đổ tắt sẵn (bật ở View > Shadows). Bấm scene rồi File > Export > 2D Graphic là ra ảnh.
- **Quay video**: dựng xong, thực đơn **Extensions > NT quay video** có *Xoay một vòng (20 giây)*, *Xoay chậm một vòng (40 giây)*, *Vừa xoay vừa dựng dần từ móng tới mái (60 giây)*. Máy quay lùi vừa đủ theo từng hướng nên nhà luôn trọn vẹn, nằm giữa khung hình; cửa sổ SketchUp hẹp hơn 16:9 thì tự lùi thêm. Lúc dựng dần có khối đất đào quanh móng (tag "Hố móng", tắt sẵn), tới bước nền thì thay bằng sân. Cọc để ở tag "Cọc", tắt sẵn ở mọi góc nhìn và khi quay. Bật phần mềm quay màn hình rồi chọn; Esc để dừng, xong thì góc nhìn và tag về như cũ. Muốn SketchUp tự ghi MP4: chọn *Thêm cảnh … để xuất MP4* rồi File > Export > Animation. Thực đơn chỉ có trong phiên SketchUp vừa dựng mô hình; các cảnh thêm vào thì lưu theo tệp .skp. Đường quay và thứ tự dựng ở `DungCanh.QuayVideo.cs`, lệnh ở `quay_video.rb`.
- Mã ở `src/NhaXuong.SketchUp`: `DungCanh` dựng cảnh từ mô hình 3D trung lập, `GhiRuby` và `GhiDae` ghi cùng một cảnh ra hai định dạng.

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
| Trần từng phòng; bộ đèn | `IfcCovering` CEILING; `IfcLightFixture` | thuộc tính cao trần, độ rọi, công suất, quang thông |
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
`%APPDATA%\Autodesk\Revit\Addins\2026`), mở Revit → tab **NT-FACTORY** → *Dựng mô hình*.
Thuộc tính đi theo phần tử, không qua IFC: đúng category và loại (tiết diện, kích thước, vật liệu), cao độ theo Level, Mark = mã phần tử,
mọi thuộc tính khác của mô hình (ký hiệu, tầng, vị trí, liên kết, mã cửa, chiều cao tường, nguồn tiết diện…) thành tham số chia sẻ `NX_…`
lập bảng thống kê được. Có thêm cầu thang (Stairs + lan can), thiết bị vệ sinh, vách compact, phòng (Room), nóc gió, tường chắn mái.
Chi tiết build, cài, cấu hình family, danh sách thử: [src/NhaXuong.Revit/HUONG_DAN.md](src/NhaXuong.Revit/HUONG_DAN.md). Kế hoạch dựng 3 mẫu: `mau/ket_qua_moc9/revit/`.

Tuỳ chọn của lệnh `ve`:

| Tuỳ chọn | Ý nghĩa |
|---|---|
| `-o <thu_muc>` | Thư mục ghi tệp DXF |
| `--gop` | (lệnh `ve`) mọi tờ nằm cạnh nhau trong một tệp `<ten>_BAN-VE.dxf`: hàng mặt bằng, hàng mặt đứng, hàng mặt cắt; tờ đầu giữ gốc toạ độ tại trục 1-A |
| `--chi <mã,…>` | (lệnh `ve`) chỉ xuất các tờ có mã bắt đầu như vậy, vd `MB-KIEN-TRUC,MB-TANG,MB-MAI,MAT-DUNG,MAT-CAT` |
| `--ty-le 200` | Cố định tỷ lệ; bỏ trống thì tự chọn 1:100, 1:150 hoặc 1:200 (mặt cắt thử 1:50 trước; tỷ lệ dự phòng 1:250, 1:500 kèm cảnh báo) |
| `--kho A1` | Khổ giấy (A0…A3 theo cấu hình) |
| `--chuan-ban-ve <tep.json>` | Thay chuẩn layer, chữ, kích thước, khung tên bằng chuẩn công ty |
| `--quy-tac <tep.json>` | Thay cấu hình quy tắc thiết kế (bước quy chuẩn, giới hạn khe nhiệt…) |
| `--quy-tac-kien-truc <tep.json>` | Thay cấu hình kiến trúc (tường mặc định, tự bố trí cửa, giới hạn cửa, văn phòng, nền) |
| `--thu-vien-cua <tep.json>` | Thay thư viện block cửa (dùng block DXF của công ty) |
| `--png` | Gọi `tools/ve_png.py` render ảnh PNG cạnh tệp DXF, đúng khổ giấy của từng tờ |
| `--ngay dd/MM/yyyy` | Ngày ghi trong khung tên |

Lệnh `ve` xuất cả bộ tờ: `<ten>_MB-DINH-VI.dxf`, `<ten>_MB-KIEN-TRUC.dxf`, `<ten>_MB-VP-TANG-<n>.dxf` (khi có văn phòng),
`<ten>_MB-MAI.dxf`, `<ten>_MAT-DUNG-1…4.dxf`, `<ten>_MAT-CAT-A-A.dxf`, `<ten>_MAT-CAT-B-B.dxf`, `<ten>_CT-THANG-<ma>.dxf` (mỗi cầu thang một tờ chi tiết), `<ten>_THONG-KE-CUA.dxf`.
Cầu thang vẽ trên mặt bằng kiến trúc / mặt bằng từng tầng văn phòng (bậc, đường cắt, LÊN/XUỐNG, cao độ) và trỏ sang tờ chi tiết.
Vị trí mặt cắt và hướng nhìn mặt đứng lấy đúng ký hiệu đặt trên mặt bằng kiến trúc; mọi cao độ đọc từ cùng một mô hình mái.

Mã thoát: `0` thành công · `1` sai cú pháp lệnh · `2` dữ liệu nhập có lỗi (thông báo chỉ rõ ô sai, ví dụ `khoiNha.nhip[1]`) · `3` đã xuất nhưng bước tự kiểm tra trình bày còn vấn đề.

## Nhập nhanh: thư viện mẫu xưởng và ô mô tả (mốc 12)

Không cần viết tệp JSON từ đầu: chọn một mẫu, hoặc viết một câu mô tả, phần mềm điền các ô rồi ghi tệp mô hình và kiểm tra ngay.

```bash
# Liệt kê 13 mẫu (thép 1 nhịp / nhiều nhịp / BTCT; có, không cầu trục; có, không văn phòng)
nhaxuong mau
# Nạp một mẫu: in các ô đã điền, ghi tệp mô hình
nhaxuong mau T24-8-9-10T -o xuong.json
# Ô mô tả bằng chữ (có dấu hoặc không dấu)
nhaxuong mota "xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi" -o xuong.json
# Bắt đầu từ mẫu, mô tả chỉ ghi đè các ô được nhắc tới
nhaxuong mota "cao 9m cầu trục 10T" --mau T24-6-8-5T -o xuong.json
# Sau đó dùng như mọi tệp mô hình
nhaxuong ve xuong.json -o ket_qua
```

Nhà văn phòng đứng riêng (không có xưởng): `nhaxuong mota "nhà văn phòng 4 tầng 16x42m" -o vp.json`, sau đó dùng mọi lệnh như nhà xưởng. Trong hộp thoại chọn nút **NHÀ VĂN PHÒNG**.
Mục `nhaVanPhong` của JSON: `phong` (danh sách phòng từng tầng), `soGianSanh` (số gian sảnh lễ tân), `rongVeThang`.

Lệnh `mota` in ba phần: **ĐÃ HIỂU** (ô ← đoạn chữ gốc), **CÁC Ô** (giá trị cuối kèm nguồn: mô tả / mẫu / mặc định / tự tính) và
thông báo (phần chưa hiểu, giá trị đã suy ra, cảnh báo). Mã thoát 2 nếu mô hình có lỗi.

Bộ đọc hiểu các cách viết sau (không phân biệt hoa thường, có dấu hay không dấu):

| Ô | Ví dụ |
|---|---|
| Kích thước | `48x96m`, `48 × 96`, `rộng 48m dài 96m`, `2x30x120` (số nhịp × nhịp × dài) |
| Nhịp | `nhịp 24`, `2 nhịp 24m`, `2 nhịp x 18m`, `nhịp 2x24`, `nhịp 24+30`, `3 nhịp` (chia đều bề rộng) |
| Bước, cao | `bước 8`, `bước cột 7,5m`, `cao 9m`, `cao độ đỉnh cột +9.000`, `cao đỉnh mái 12m` (tự suy ra đỉnh cột) |
| Cầu trục | `cầu trục 10T`, `2 cầu trục 5 tấn`, `cầu trục 10/3,2T`, `… mỗi nhịp`, `… ở nhịp 2`, `chế độ nặng`, `không cầu trục` |
| Văn phòng | `văn phòng 2 tầng`, `văn phòng 12m 2 tầng`, `đầu hồi` / `đầu hồi phải`, `tầng cao 3,3m`, `không văn phòng` |
| Khác | `khung BTCT` / `thép tiền chế`, `dốc mái 8%`, `có nóc gió`, `không có nóc gió` (mặc định có), `không có tường chắn mái` (mặc định có), `vùng gió II-B`, `địa hình C`, `tại KCN Quế Võ, Bắc Ninh`, tên đầu câu (`Xưởng cơ khí …`) |

Đơn vị: có `mm` là mm, có `m` là mét; số trần ≤ 200 hiểu là mét, lớn hơn là mm. Từ nào không khớp mẫu câu nào được báo "Chưa hiểu"
để người dùng kiểm tra, phần mềm không đoán.

Khi dựng mô hình từ các ô: ô trống lấy mặc định và ghi rõ; chưa nhập nhịp thì chia bề rộng theo nhịp tối đa (thép 36 m, BTCT 24 m);
đỉnh ray và λ cầu trục tự chọn bằng bộ kiểm tra khe hở cầu trục của mô hình (mốc 3), lấy đỉnh ray cao nhất còn đạt; văn phòng đặt ở
đầu hồi, ưu tiên nhịp không có cầu trục, chiều dài làm tròn theo bước cột (cảnh báo nếu văn phòng nằm dưới đường chạy cầu trục);
nhà dài tự khai báo thêm khoang giằng để khoảng cách giữa hai khoang ≤ 60 m. Thư viện mẫu là `src/NhaXuong.Core/CauHinh/thu_vien_mau.json`;
công ty chép tệp này, sửa / thêm mẫu và dùng `--thu-vien <tep.json>`. Tệp mô hình của 13 mẫu có sẵn trong `mau/thu_vien_mau/`.

## Rà soát theo tiêu chuẩn (mốc 12)

```
nhaxuong rasoat mau/mau1_thep_1nhip_24x72.json --xuat ra/ --png
```

Kiểm tra mô hình theo bảng quy tắc `src/NhaXuong.Core/CauHinh/ra_soat_tieu_chuan.json` (QCVN 06:2022/BXD + Sửa đổi 1:2023 và các
tiêu chuẩn liên quan): số lối ra, phân tán lối ra, kích thước và chiều mở cửa thoát nạn, khoảng cách thoát nạn đo theo đường đi thực,
hành lang, số lối ra tầng văn phòng; bậc thang (h, b, 2h + b, dốc, bề rộng vế, chiếu nghỉ, thông thuỷ), lan can; tĩnh không cầu trục.
Mỗi lỗi / cảnh báo ghi vị trí theo trục và tầng, điều khoản, mức độ, đề xuất và ô dữ liệu cần sửa.

Đầu ra: `<ten>_RA-SOAT.pdf / .docx / .md / .csv` và mặt bằng rà soát `<ten>_RA-SOAT.dxf` (+ `_RA-SOAT-TANG-n.dxf` cho tầng văn phòng).
Mã thoát 3 khi còn lỗi. Thông số công trình nhập trong mục tuỳ chọn `raSoat` của tệp JSON:

```json
"raSoat": { "hangNguyHiemChayNo": "C2", "bacChiuLua": "II", "capNguyHiemKetCau": "S0",
            "soNguoiXuong": 60, "soNguoiVanPhongMoiTang": 15, "coSprinkler": false,
            "boQua": [ { "ma": "TN-07", "lyDo": "Đã tính riêng theo Phụ lục G" } ] }
```

Quy tắc đánh dấu "cần đối chiếu" là giá trị tham khảo (đặc biệt bảng khoảng cách thoát nạn nhà F5): kỹ sư PCCC sửa trong tệp cấu hình,
tắt quy tắc bằng `"bat": false`, hoặc thay cả bảng bằng `--quy-tac-ra-soat <tep.json>`.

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
        "lanCan": { "kieu": "ThanhNgang", "cao": 1100, "khoangCach": 206, "tayVin": "Ống thép D50" } }   // bỏ trống: thang trong xưởng lấy lan can thanh ngang theo mẫu, thang văn phòng lấy thanh đứng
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
theo TCVN 5574:2018, TCVN 9362:2026, TCVN 10304:2025 từ nội lực bộ giải khung. Tự chọn tiết diện + cốt thép, giải lại khung với tiết diện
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

## Kiểm thử toàn quy trình (`tools/kiem_thu_toan_quy_trinh.py`)

Chạy cả chuỗi nhập → KT → KC → tính toán + thuyết minh → rà soát → dự toán → ETABS → IFC → kế hoạch Revit trên 5 mẫu xưởng, rồi đối chiếu chéo
tiết diện / đỉnh ray giữa các đầu ra (`tools/doi_chieu_dau_ra.py`). Ghi bảng mã thoát và nhật ký từng bước.

```bash
dotnet build src/NhaXuong.Cli -c Release
python3 tools/kiem_thu_toan_quy_trinh.py --ra ket_qua_kiem_thu      # --chi TK18 B24-5T để chạy một số mẫu
nhaxuong revit <tep_DA-THIET-KE.json> --xuat <ten>_KE-HOACH-REVIT.json   # kế hoạch dựng Revit + tự kiểm tra (không cần Revit)
```

Báo cáo lần chạy 12/12/2026: [mau/ket_qua_kiem_thu/BAO_CAO_KIEM_THU.md](mau/ket_qua_kiem_thu/BAO_CAO_KIEM_THU.md).

## Plugin AutoCAD và hộp thoại nhập liệu (mốc 13)

Lệnh **`NHAXUONG`** trong AutoCAD mở hộp thoại tiếng Việt, rồi vẽ thẳng bộ bản vẽ (kiến trúc và/hoặc kết cấu) vào bản vẽ đang mở,
dùng layer, kiểu chữ, kiểu kích thước, block theo `chuan_ban_ve.json` của công ty; mỗi tờ một layout có viewport đúng tỷ lệ.
Lớp vẽ AutoCAD và bộ ghi DXF dùng **chung một giao diện** (`IBeMatVe` + `TrinhPhatVe`), nên DXF và bản vẽ AutoCAD giống nhau (có test so sánh).

- **Phiên bản mục tiêu:** AutoCAD **2025** (.NET 8, gói NuGet `AutoCAD.NET` 25.0.1). Bản build này cũng dự kiến chạy trên 2026;
  2027 (.NET 10) build bằng `-AutoCAD 2027` khi máy có SDK .NET 10.
- **Hộp thoại:** chọn mẫu xưởng, ô mô tả bằng chữ, mọi thông số theo trang (Công trình, Khối nhà, Cầu trục, Văn phòng, Kiến trúc, Mái,
  Cầu thang, Kết cấu, Rà soát), nút Mới / Mở / Lưu phương án `.json`, kiểm tra tức thì (bấm vào lỗi để nhảy tới ô sai), xem trước bản vẽ.
- **Nhập CAD đã sửa tay** (nút trên hộp thoại, hoặc lệnh `nhaxuong dongbo`): đọc DWG/DXF đã sửa, đưa chỗ sửa vào mô hình rồi vẽ lại mọi hình; khối lượng, dự toán, tiến độ, tiết diện kết cấu tính lại theo.
- **Địa chất…** (nút trên hộp thoại, hoặc lệnh `nhaxuong diachat`): đọc báo cáo khảo sát PDF / Word, hoặc lấy địa chất tham khảo Bắc Ninh, Hải Phòng;
  xem và sửa số trước khi áp dụng, phần mềm tính sức chịu tải nền, chọn móng nông hay cọc (cọc tròn ly tâm D300 đến D600, nhà mới điền sẵn D400, hoặc cọc vuông).
- **Ứng dụng độc lập** `NhaXuongHopThoai.exe`: cùng hộp thoại, không cần AutoCAD, xuất DXF.

```powershell
.\build.ps1                 # build plugin (AutoCAD 2025) + ứng dụng độc lập vào dist\
.\build.ps1 -AutoCAD 2027   # build cho AutoCAD 2027 (.NET 10)
.\caidat.ps1                # cài bundle vào %APPDATA%\Autodesk\ApplicationPlugins (đóng AutoCAD trước)
.\caidat.ps1 -GoBo          # gỡ
```

Chi tiết: [HUONG_DAN_AUTOCAD.md](HUONG_DAN_AUTOCAD.md). Ảnh demo hộp thoại: `mau/ket_qua_moc13/`.
## Công bố giá vật liệu (`nhaxuong gia`)

Nhập tệp công bố giá của Sở Xây dựng (Excel .xlsx/.xls, CSV, hoặc PDF có lớp chữ), chuẩn hoá về một bảng chung và khớp với danh mục vật tư định mức.

```bash
# Nhập (kỳ tự đọc từ tiêu đề tệp nếu bỏ --ky)
dotnet run --project src/NhaXuong.Cli -- gia nhap cong_bo_gia_T10_2026.xlsx --tinh "Bắc Ninh" --ky 10/2026

# Tìm giá (không phân biệt dấu; mặc định kỳ mới nhất của mỗi tỉnh)
dotnet run --project src/NhaXuong.Cli -- gia tim "xi mang pcb40"
dotnet run --project src/NhaXuong.Cli -- gia tim thep d16 --tinh "Bắc Ninh" --lich-su

# Điền cột chon_ma trong tệp *_can_chon.csv (mã vật tư, hoặc "-" nếu không thuộc danh mục) rồi áp dụng
dotnet run --project src/NhaXuong.Cli -- gia chon du_lieu/gia/bac-ninh/2026-10_can_chon.csv
```

| Tuỳ chọn | Ý nghĩa |
|---|---|
| `--tinh <tên>` | Tỉnh của tệp công bố (bắt buộc khi nhập) |
| `--ky <kỳ>` | `10/2026`, `T10/2026`, `Q3/2026`, `quý III/2026`, `2026` |
| `--kho <thư mục>` | Kho giá, mặc định `du_lieu/gia` |
| `--danh-muc <tệp.csv>` | Danh mục vật tư thay cho `src/NhaXuong.DuToan/CauHinh/vat_tu_dinh_muc.csv` |
| `--lich-su` / `--tat-ca` | Khi tìm: xem mọi kỳ / in hết kết quả |

### Tự cập nhật hằng tháng (Bắc Ninh)

```bash
# Dò trang Sở Xây dựng, tải công bố giá kỳ mới (chưa có trong kho), nhập vào kho; chạy lại không sao
nhaxuong gia cap-nhat --tinh "Bắc Ninh"
nhaxuong gia cap-nhat --tinh "Bắc Ninh" --chi-xem          # chỉ liệt kê các tệp tìm thấy
nhaxuong gia cap-nhat --tinh "Bắc Ninh" --url <địa chỉ tệp> # tải đúng một tệp
```

Trang dò và từ khoá nằm trong `src/NhaXuong.DuToan/CauHinh/nguon_cong_bo_gia.json`; sửa bản sao rồi dùng `--nguon <tệp.json>`.
Nên đặt `trangBatDau` đúng trang chuyên mục "Công bố giá" của Sở. Mã thoát: `0` không có kỳ mới, `10` đã nhập kỳ mới, `11` kỳ mới có dòng cần chọn mã, `2` lỗi.
PDF dạng ảnh scan được OCR bằng `ocrmypdf` (cài `pip install ocrmypdf` và Tesseract có gói tiếng Việt `vie`).

Đặt lịch trên Windows (chạy 8:30 ngày 5, 15, 25 hằng tháng; có kỳ mới thì hiện hộp thông báo, có dòng cần chọn mã thì mở luôn tệp `_can_chon.csv`):

```powershell
dotnet publish src/NhaXuong.Cli -c Release -o publish
powershell -ExecutionPolicy Bypass -File tools\dat_lich_cap_nhat_gia.ps1 -Tinh "Bắc Ninh"
schtasks /Run /TN "NhaXuong - Cap nhat cong bo gia"        # chạy thử ngay
```

Kho giá: `bang_gia_chung.csv` (mọi tỉnh, mọi kỳ), `<tinh>/<ky>.csv|.json`, `<tinh>/<ky>_can_chon.csv`, `<tinh>/<ky>_bao_cao.txt`, `tu_dien_khop.csv`.
Cột bảng giá: tỉnh, kỳ, mã nội bộ, tên chuẩn, tên gốc, quy cách, đơn vị, giá trước thuế, giá sau thuế, khu vực, nhóm, ghi chú, trạng thái khớp, điểm, đơn vị định mức, giá quy đổi, nguồn.

## Mã hiệu định mức (`nhaxuong dinhmuc`)

Bảng tra **loại công việc → mã hiệu định mức** cho nhà xưởng (đào đắp, bê tông, cốt thép, ván khuôn, kết cấu thép, mái/vách tôn,
xây, trát, sơn, nền, cửa, máng xối, ống thoát nước), kèm hao phí vật liệu/nhân công/máy và liên kết vật liệu sang bảng giá đã nhập bằng `nhaxuong gia`.
Bộ định mức hiện hành là **TT 38/2026/TT-BXD** (hiệu lực 01/7/2026, thay TT 12/2021, 09/2024, 08/2025); hệ mã AB/AE/AF/AI/AK giữ như trước.

> Mỗi mã ghi rõ mức đối chiếu: *đã trích văn bản* (cần soát toàn văn), *CHƯA đối chiếu* (theo hiểu biết chung về hệ mã), *tạm tính* (định mức không có mã riêng).
> Phần lớn hao phí hiện là **số ước tính**: thay bằng số liệu văn bản bằng `dinhmuc nhap` trước khi dùng cho hồ sơ.

```bash
# Tra một mã / gán theo mô tả (in hao phí và đơn giá vật liệu nếu đủ thông tin)
dotnet run --project src/NhaXuong.Cli -- dinhmuc tim "Bê tông móng thương phẩm đổ bằng bơm, rộng ≤250cm, mác 300"

# Gán mã cho cả bảng khối lượng (.csv/.xlsx): ghi _dinh_muc.csv, _can_chon.csv, _bao_cao.txt
dotnet run --project src/NhaXuong.Cli -- dinhmuc gan mau/dinh_muc/cong_viec_mau1_thep_24x72.csv -o ket_qua

# Điền cột chon_ma cho dòng CẦN CHỌN rồi lưu vào từ điển (lần sau cùng mô tả tự nhận mã)
dotnet run --project src/NhaXuong.Cli -- dinhmuc chon ket_qua/cong_viec_mau1_thep_24x72_can_chon.csv

# Vật tư trong định mức chưa có giá trong bảng giá
dotnet run --project src/NhaXuong.Cli -- dinhmuc kiemtra --ra vat_tu_chua_co_gia.csv

# Đối chiếu với một dự toán G8 mẫu; --hoc ghi mã G8 vào từ điển
dotnet run --project src/NhaXuong.Cli -- dinhmuc doichieu du_toan_mau.xlsx --hoc

# Thay hao phí bằng số liệu từ tệp định mức thật (cột Mã hiệu | Thành phần hao phí | Đơn vị | Định mức)
dotnet run --project src/NhaXuong.Cli -- dinhmuc nhap trich_dinh_muc_TT38.xlsx

# Xuất 3 tệp bảng tra để sửa, rồi dùng bằng --bang-tra <thư mục>
dotnet run --project src/NhaXuong.Cli -- dinhmuc xuat du_lieu/dinh_muc/bang_tra
```

| Tệp (trong `src/NhaXuong.DuToan/CauHinh/`, nhúng sẵn) | Nội dung |
|---|---|
| `ma_dinh_muc.csv` | Mã hiệu, tên, đơn vị, nhóm, **từ khoá** nhận diện (cú pháp như danh mục vật tư), **điều kiện** thuộc tính (`cap_dat=2; rong<=6; thi_cong=bom`), mã gợi ý, mức đối chiếu, nguồn |
| `hao_phi_dinh_muc.csv` | Hao phí cho 1 đơn vị định mức: VL (mã vật tư, có mẫu `BT.M{mac:250}`, `TON.{ma_ton:045}`), NC, M; nguồn từng dòng |
| `cap_phoi_vua.csv` | Vữa xi măng / vữa bê tông theo mác → xi măng, cát, đá, nước (ước tính, cần đối chiếu Phụ lục VII) |

Cách gán: (1) từ điển người dùng; (2) luật từ khoá chọn họ công việc cụ thể nhất; (3) thuộc tính đọc từ mô tả (cấp đất, rộng, sâu, cao,
tiết diện, đường kính, chiều dày, mác, gầu, tải xe, cự ly, độ chặt, bơm/trộn tại chỗ, loại ván khuôn…) hoặc truyền từ mô hình lọc đúng lớp
(mô tả "≤6m" là lớp ≤6m). Còn nhiều mã, thiếu thông tin, mã tạm tính, hoặc chỉ khớp gần đúng → **CẦN CHỌN** kèm 2–3 mã gợi ý.
Mác bê tông/vữa, đường kính thép, độ dày tôn chọn **vật tư** trong hao phí, không đổi mã hiệu.
Mã thoát `doichieu`: 0 không có dòng khác mã, 3 có dòng KHÁC MÃ cần xem.

## Dự toán sơ bộ phần kiến trúc (`nhaxuong dutoan`)

Bóc khối lượng kiến trúc **từ chính mô hình** mà bản vẽ đọc (tường, cửa, phòng, nền, mái, máng, ống), gán mã bằng bảng tra định mức,
điền đơn giá từ công bố giá, tính VL/NC/M và tổng hợp chi phí theo TT 36/2026/TT-BXD. Phần kết cấu: xem mục mốc 10 bên dưới.

```bash
dotnet run --project src/NhaXuong.Cli -- dutoan mau/mau1_thep_1nhip_24x72.json --phan kientruc --xuat ket_qua/mau1_DU-TOAN-KT.xlsx \
    --bang-gia du_lieu/gia/bang_gia_chung.csv --gia-bo-sung bao_gia_cong_ty.csv

# Xuất cấu hình (tỷ lệ chi phí, trát/bả/sơn, ốp WC, nền…) và bảng đơn giá nhân công/ca máy để sửa
dotnet run --project src/NhaXuong.Cli -- dutoan --xuat-cau-hinh du_lieu/du_toan
```

| Đầu ra | Nội dung |
|---|---|
| `<tên>.xlsx` | Sheet **Tong hop** (kinh phí: VL, NC, M, T, chi phí chung, không xác định KL, TL, G, GTGT, Gxd, nhà tạm, bằng chữ); **Du toan chi tiet** (mã hiệu, nội dung, đơn vị định mức, khối lượng, đơn giá, thành tiền, **dòng diễn giải** khối lượng, cột đánh dấu); **Don gia chi tiet** (phân tích đơn giá từng mã); **Phan tich vat tu**; **Tong hop vat tu** (giá nhập một chỗ, chữ xanh); **Can bo sung**; **Thong so** |
| `<tên>_nhap_G8.xlsx` | STT, Mã hiệu, Nội dung, Đơn vị (định mức), Khối lượng, diễn giải – để nhập khối lượng vào G8 |
| `<tên>_can_chon.csv` | Dòng CẦN CHỌN / THIẾU MÃ: điền `chon_ma` rồi `nhaxuong dinhmuc chon <tệp>`, chạy lại `dutoan` |
| `<tên>_bao_cao.txt` | Tóm tắt, dòng thiếu mã/giá, giả định bóc khối lượng |

Mọi thành tiền trong Excel là **công thức**: sửa đơn giá ở `Tong hop vat tu` hoặc tỷ lệ ở `Tong hop` thì cả bảng tự tính lại.
Đánh dấu: **CẦN CHỌN MÃ** (ô vàng, đang tạm tính bằng mã tạm tính / gợi ý 1), **THIẾU MÃ** (ô đỏ, chưa tính tiền), **THIẾU GIÁ: <mã vật tư>** (ô đỏ, vật tư đó tính 0).

Tuỳ chọn: `--bang-gia`, `--tinh`, `--khu-vuc` (như `dinhmuc`), `--gia-bo-sung <csv: ma,ten,don_vi,gia,nguon>` (chỉ lấp vật tư công bố giá không có),
`--don-gia-nc-may <csv>` (mặc định bảng **giả lập** nhúng sẵn – thay bằng đơn giá nhân công, giá ca máy tỉnh công bố), `--cau-hinh <json>`, `--bang-tra`, `--du-lieu`.

### Dự toán tổng hợp toàn bộ công trình (mốc 10)

Sau khi mô hình đã thiết kế kết cấu (mốc 8, tệp `*_DA-THIET-KE.json`), `--toanbo` bóc thêm **phần kết cấu** (đào đắp, cọc, bê tông,
ván khuôn, cốt thép theo bảng thống kê bản vẽ, thép hình cột/kèo/dầm cầu trục/ray/giằng/xà gồ, bu lông neo, bản mã, sơn) và chia dự toán
thành I. Kết cấu, II. Kiến trúc, III. Mái và bao che.

```bash
nhaxuong dutoan mau/ket_qua_moc8/mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE.json --toanbo --xuat ket_qua/mau1_DU-TOAN.xlsx \
    --bang-gia mau/dinh_muc/bang_gia_chung_gia_lap.csv \
    --ky-goc 2026-07 --bang-gia-goc mau/du_toan_moc10/bang_gia_ky_goc_2026-07_gia_lap.csv \
    --gia-bo-sung mau/du_toan_moc10/bao_gia_bo_sung_gia_lap.csv
```

* `--phan kientruc|ketcau|toanbo` chọn phần (`--toanbo` = `--phan toanbo`). Mô hình chưa thiết kế kết cấu vẫn chạy được, phần kết cấu ghi "SƠ BỘ".
* `--ky-goc <kỳ> --bang-gia-goc <tệp>`: đơn giá lập theo giá kỳ gốc, chênh lệch so với `--bang-gia` vào sheet **Bu gia** và dòng CLVL.
* Excel thêm sheet **Tong hop theo phan** và **Bu gia**; tệp nhập G8 có dòng phần I/II/III.
* Giả định bóc kết cấu (cấp đất, mở rộng hố đào, tỷ lệ đào thủ công, ván khuôn, tỷ lệ bản mã 8 %, sơn…) ở mục `ketCau` của cấu hình (`--xuat-cau-hinh`).
* Mẫu đã chạy và báo cáo đối chiếu (suất vốn QĐ 425/QĐ-BXD, kiểm tay): `mau/ket_qua/du_toan_tong_hop/` (`DOI_CHIEU.md`). Giá là **giả lập**.

### Nút "Xuất khối lượng…" trên hộp thoại

Hộp thoại NHAXUONG (AutoCAD và chương trình độc lập) có nút **Xuất khối lượng…**: chọn tên tệp, phần mềm ghi bộ Excel dự toán kiểu G8 của
phương án đang nhập, gồm **kiến trúc** (tường, hoàn thiện, nền, cửa, cầu thang, lan can, tam cấp, thiết bị vệ sinh, vách compact,
trang trí mặt tiền: khung cổng alu, lam nhôm, dải ốp, logo), **mái và bao che**, và **kết cấu sơ bộ** (theo tiết diện sơ bộ khi chưa thiết kế).
Cùng một hàm với lệnh `nhaxuong dutoan --toanbo` (`XuatDuToanMoHinh`).

* Excel có sheet **Dien giai khoi luong**: mỗi công việc là tổng các dòng diễn giải (cấu kiện × kích thước), sửa số ở đây thì
  sheet dự toán chi tiết (lấy khối lượng từ sheet này) và tổng hợp tự tính lại. Kèm tệp `_nhap_G8.xlsx`, `_can_chon.csv`, `_bao_cao.txt`.
* Bảng giá: ô **Bảng giá (.csv)** ở chế độ đầy đủ; để trống thì tìm `du_lieu\gia\bang_gia_chung.csv` cạnh tệp phương án hoặc cạnh chương trình.
  Không có bảng giá (hoặc bảng giá thiếu mã): vật liệu lấy **GIÁ MẪU** nhúng sẵn (`gia_vat_lieu_mau.csv`, 104 vật tư: bê tông thương phẩm
  M150–M400, thép tròn D6–D32, ván ép phủ phim, gỗ ván khuôn, dây buộc, que hàn…). Giá mẫu là mức **ước định**, không phải công bố giá:
  sheet Tong hop vat tu tô vàng ô đơn giá, cột Nguồn ghi "GIÁ MẪU", sheet Thong so liệt kê mã dùng giá mẫu. Sửa ô đơn giá thì dự toán tự tính lại;
  hoặc chọn công bố giá thật (ưu tiên hơn giá mẫu); hoặc `nhaxuong dutoan --xuat-cau-hinh <thư mục>` lấy tệp giá mẫu ra sửa rồi dùng
  lại với `--gia-bo-sung`. Không muốn lấp: `--khong-gia-mau` (vật tư thiếu giá để trống, tô đỏ).
* Cốt thép cấu kiện chưa có bảng thống kê thép (sàn xưởng tầng, dốc xe, cầu thang) tính SƠ BỘ theo hàm lượng kg/m³
  (`ketCau.hamLuongThepSan/Dam/Cot/CauThang` trong cấu hình); vách compact cao `hoanThien.caoVachVs`.
* Mẫu: `mau/ket_qua/xuat_khoi_luong/` (mẫu 1, mẫu 4 nhiều tầng, xưởng 55×98 có văn phòng; giá **giả lập**).

### Tiến độ thi công (Excel + Microsoft Project)

```bash
dotnet run --project src/NhaXuong.Cli -- tiendo mau/mau2_thep_2nhip_2x30x120.json --xuat ket_qua/mau2_TIEN-DO.xlsx --khoi-cong 01/03/2027
```

Nút **Tiến độ thi công…** trên hộp thoại dùng cùng hàm (`XuatTienDo`). Phần mềm gom dòng khối lượng của dự toán vào công việc theo trình tự thi công,
số ngày = công (hoặc ca máy) theo định mức chia cho tổ đội (số máy), rồi tính đường găng. Ghi hai tệp cùng tên:

* `.xlsx`: sheet **Tien do** (biểu đồ ngang, nhân lực mỗi ngày), **To doi, nang suat** (sửa số tổ, số máy, hệ số năng suất, ấn định ngày), **May moc**, **Khoi luong**
  (dòng dự toán nào nằm ở công việc nào), **Ngay nghi**. Mọi ngày là công thức nên sửa ô chữ xanh thì cả bảng tự tính lại.
* `.xml`: tệp trao đổi của Microsoft Project, mở bằng *File > Open* rồi *Save As* ra `.mpp`. Có lịch nghỉ, liên kết trước sau, nhân công và máy.

Trình tự, gối đầu, tổ đội, máy đi kèm, ngày nghỉ nằm ở `tien_do.json` (mục `congViec`, có phần riêng cho khung bê tông nhiều tầng; `nhaxuong tiendo --xuat-cau-hinh <thư mục>` để lấy ra sửa, `--cau-hinh` để dùng). Các số này là
**giả thiết**. Cơ điện, PCCC, sân đường, giàn giáo chưa có khối lượng trong mô hình nên tính công theo diện tích.

### Thuyết minh kiến trúc, kết cấu, biện pháp thi công (Word + PDF)

```bash
nhaxuong thuyetminh <tep.json> --xuat <tên gốc> [--phan kt,kc,tc] [--chi-word|--chi-pdf] [--ngay 26/12/2026] [--khoi-cong 01/03/2027] [--lam-chu-nhat]
```

Nút **Thuyết minh…** trên hộp thoại dùng cùng hàm (`XuatThuyetMinh`). Ba tập, mỗi tập một Word và một PDF cùng nội dung: `_THUYET-MINH-KIEN-TRUC`, `_THUYET-MINH-KET-CAU`,
`_BIEN-PHAP-THI-CONG`. Kết cấu chạy lại phần thiết kế nên lâu hơn. Biện pháp thi công chỉ viết việc có trong tiến độ.
Xuất kèm tập kết cấu thì biện pháp theo mô hình đã thiết kế (khớp số cọc, tiết diện); xuất riêng thì theo phương án đang nhập, khớp tệp Excel, Project và video cùng ngày khởi công.

* Tập kết cấu có phần mô hình tính toán và nội lực: sơ đồ không gian, tên và tiết diện cấu kiện, liên kết, gán tải từng trường hợp, biểu đồ bao M, V, N, chuyển vị, phản lực, hệ số sử dụng, lấy từ lời giải của phần mềm. Kèm hai tệp `_MO-HINH-ETABS.e2k` (mở bằng ETABS) và `.json`.
* Muốn in thêm mục so sánh với ETABS: chạy `nhaxuong etabs-run <tên gốc>_MO-HINH-ETABS.json` trên máy có ETABS, rồi xuất lại thuyết minh cùng tên gốc. Kết quả của phương án khác hoặc của bộ giả lập không được đưa vào.
* Danh mục văn bản, tiêu chuẩn và tình trạng tra cứu nằm ở `CauHinh/thuyet_minh.json`; mục ghi "Cần đối chiếu" phải kiểm tra trước khi nộp.
* Phần mềm không có số liệu (chủ trương đầu tư, nhân sự…) thì để ô trống cho kỹ sư điền.
* Lực ép cọc nhỏ nhất, lớn nhất tính theo TCVN 9394:2012, 3.5 và 3.6 (`QuyTac/LucEpCoc.cs`): 1,5 và 2 lần tải thiết kế, không vượt sức chịu tải vật liệu cọc; thiết kế chốt lại sau khi ép thử.

### Song ngữ Việt – Trung / Anh / Hàn

```bash
nhaxuong xuat <tep.json> --pdf ho_so.pdf --song-ngu trung        # trung | anh | han
nhaxuong tiendo <tep.json> --xuat tien_do.xlsx --song-ngu anh
nhaxuong thuyetminh <tep.json> --xuat <tên gốc> --phan tc --song-ngu han
```

Trên hộp thoại: ô **Ngôn ngữ**. Chữ Việt ở trên, bản dịch ở dưới; trên bản vẽ bản dịch nằm ở layer riêng (`DICH-TRUNG`, `DICH-ANH`, `DICH-HAN`). Muốn đổi cách dịch hoặc thêm từ thì đặt tệp
`tu_dien_rieng.tsv` (bốn cột cách nhau bằng tab: Việt, Trung, Anh, Hàn; `#` là số hoặc mã hiệu) vào `Documents\NhaXuong`. Thuyết minh kiến trúc và kết cấu chưa có bản dịch.

### Video trình tự thi công (MP4)

```bash
nhaxuong video <tep.json> --xuat <ten.mp4> [--giay 60] [--nhac bai.mp3] [--khong-chu] [--khong-mua] [--khong-lan-can] [--khong-canh-quan] [--co 1080|1440|2160]
```

Nút **Video thi công…** trên hộp thoại dùng cùng hàm. Phần mềm tự dựng cảnh từ mô hình 3D của phương án, mở một trang trong Google Chrome để quay từng khung hình
rồi lưu thẳng ra tệp MP4 (1920×1080, 30 hình/giây). Không cần SketchUp hay phần mềm quay màn hình; máy chỉ cần có Chrome.

* Trình tự: ép cọc (nếu có), đào móng, bê tông móng, lấp đất, khung (thép: cột, dầm sàn, kèo, xà gồ; bê tông: từng tầng cột, cốp pha, cốt thép, đổ sàn), mái, dàn giáo, tường,
  cửa kính, sân và hàng rào. Máy móc, số máy, đường chạy và góc quay tự đặt theo kích thước nhà.
* Trên hình có ngày tháng chạy theo lịch, số ngày còn lại đếm lùi về 0, tên việc đang làm và thời tiết.
* Trời nắng, xen vài đợt mưa ngắn (tránh lúc đổ bê tông, lợp mái). Mưa chỉ là hình minh hoạ, tiến độ không tính ngày mưa; tắt bằng ô chọn trong hộp thoại hoặc `--khong-mua`.
* Quanh khu đất có khu công nghiệp: nhà máy, kho, văn phòng, bãi thùng hàng, hàng rào, đường có xe chạy; cả video không có cây. Tên nhà máy trên hình là tên chung, không phải hãng có thật. Lô nào che nhà chính hoặc vướng máy quay thì tự hạ thấp hoặc bỏ.
  Chỉ là bối cảnh của video, không vào mô hình, khối lượng, dự toán, tiến độ; tắt bằng ô chọn hoặc `--khong-lan-can`.
* Nhạc nền: chọn tệp MP3, M4A, WAV trong hộp thoại (nhớ cho lần sau) hoặc `--nhac`. Bài ngắn hơn video thì phát lại, âm lượng tự chỉnh, nhỏ dần ở cuối. Phần mềm không kèm sẵn bài nào;
  người dùng tự lo quyền dùng bài nhạc khi đăng video.
* Số ngày, tên việc trên hình lấy từ tiến độ thi công. Tốc độ từng đoạn phim chia cho dễ xem, không tỷ lệ đều với số ngày. Máy và thợ trên hình là minh hoạ, không phải số lượng trong tiến độ.
* Trang quay chỉ chạy trên máy (127.0.0.1, địa chỉ có mã ngẫu nhiên), không gửi mô hình đi đâu.
* Mã: `src/NhaXuong.VideoThiCong` (ghi cảnh, nhận video) và `tools/video-thi-cong` (trang dựng cảnh, cách đóng gói ở README trong đó).

## Xuất ETABS (.e2k) – mốc 8 luồng B

```bash
dotnet run --project src/NhaXuong.Cli -- etabs mau/ket_qua_moc8/mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE.json --xuat ket_qua/mau1.e2k --khung-phang
python3 tools/kiem_chung_e2k.py ket_qua/mau1_KHUNG-PHANG.e2k --mo-hinh <tep.json> --thiet-ke <KIEM-CHUNG-THEP.json|TIET-DIEN-BTCT.xlsx> --bang-etabs --bao-cao bao_cao.md
```

> **Công cụ hỗ trợ thiết kế:** kỹ sư có chứng chỉ hành nghề kiểm tra và ký trước khi phát hành.

Xuất mô hình kết cấu (lưới trục, cao độ, nút, cột/kèo/dầm/xà gồ/giằng, tiết diện, vật liệu, gối, tải trọng, tổ hợp) ra tệp `.e2k`
cho ETABS *File › Import › ETABS .e2k Text File*. Nên dùng mô hình đã thiết kế (`…_DA-THIET-KE.json` của `hosokc`) để tiết diện là tiết diện đã tính.
`--pham-vi khong-gian` (mặc định: toàn nhà, thêm dầm cầu trục, xà gồ, giằng, thanh chống) hoặc `khung-phang` (chỉ khung ngang, khóa ngoài
mặt phẳng – đúng sơ đồ bộ giải `noiluc`); `--khung-phang` ghi cả hai. Kèm `<ten>_KY-VONG.json` (nội lực, chuyển vị, phản lực kỳ vọng
theo từng trường hợp + bao TTGH1) và `<ten>_BANG-TEN.csv` (phần tử sơ đồ ↔ tên thanh ETABS). Đơn vị kN, m; tải ghi giá trị tiêu chuẩn,
hệ số nằm trong tổ hợp; bao `BAO-TTGH1`, `BAO-TTGH2`. Cách đối chiếu trong ETABS: `mau/ket_qua_moc8/etabs/BAO_CAO_KIEM_CHUNG_ETABS.md` mục 4.

## Kết nối ETABS API – mốc 11

```bash
# Trên Windows có ETABS 22+ (đường dẫn DLL trong src/NhaXuong.Structural/CauHinh/etabs.json hoặc --dll)
nhaxuong etabs-run mau/ket_qua_moc8/mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE.json --xuat ket_qua/etabs [--pham-vi khung-phang] [--chi-phan-tich] [--cap-nhat cotBien,keo]
# Không có ETABS: chạy với bộ giả lập (build src/NhaXuong.EtabsGiaLap trước)
nhaxuong etabs-run <tep.json> --gia-lap --xuat ket_qua/etabs
# Chạy thử đầy đủ trên máy có ETABS, gom nhật ký
powershell -ExecutionPolicy Bypass -File tools\chay_thu_etabs.ps1 -Etabs "C:\Program Files\Computers and Structures\ETABS 22"
```

Phần mềm mở (hoặc gắn vào, `--gan-vao`) ETABS, dựng nút/thanh/tiết diện/gối/khớp/tải/tổ hợp trực tiếp qua API, chạy phân tích, thiết kế thép
(AISC/EC3, tự chọn từ thư viện I của phần mềm) và BTCT, rồi ghi `_ETABS-BAO-CAO.md`, `_ETABS-NOI-LUC.csv`, `_ETABS-DONG-BO.csv`,
`_ETABS-THANH-LECH.csv`, `_ETABS-KET-QUA.json`; `--cap-nhat` ghi thêm `_ETABS-CAP-NHAT.json` với tiết diện theo ETABS. Mã thoát 3 khi có cấu kiện
lệch nhiều. Cấu hình phiên bản, quy trình chạy thử và lỗi thường gặp: [HUONG_DAN_ETABS_API.md](HUONG_DAN_ETABS_API.md).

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
│  ├─ GiaoDien/             Mốc 13: NutTruong (cây ô nhập theo mô hình), NhanTruong (nhãn tiếng Việt, nhan_truong.json), PhuongAnNhap (mở/lưu/mẫu/mô tả)
│  ├─ NhapNhanh/            Mốc 12: ThongSoNhanh (các ô nhập nhanh), ThuVienMau (thư viện mẫu xưởng), DocMoTa (đọc mô tả bằng chữ),
│  │                         DungTuThongSo (ô → CongTrinh, tự chọn đỉnh ray theo khe hở, văn phòng, khoang giằng)
│  ├─ MoHinh3D/             Mô hình 3D trung lập (mốc 9): Truc3D, CaoDo3D, Thanh3D, Tuong3D, San3D, MatMai3D, Mong3D, Coc3D, Cua3D;
│  │                         DungMoHinh3D dựng từ MoHinhDaDung – đầu vào chung của IFC và add-in Revit
│  ├─ KetCau/               Mô hình kết cấu (MoHinhKetCau: khung ngang, cột, dầm cầu trục, xà gồ, giằng, móng, văn phòng, cốt thép sơ bộ, kiểm tra)
│  │                         và DungKetCau (dựng từ lưới trục / cột / mái kiến trúc + ket_cau.json)
│  └─ CauHinh/              quy_tac_thiet_ke.json, kien_truc.json, ket_cau.json, thu_vien_mau.json (nhúng sẵn): bước quy chuẩn, giới hạn khe nhiệt kèm nguồn TCVN, quy tắc kiến trúc
├─ src/NhaXuong.Drawing     net48 + net8.0 (netDxf chỉ phát hành cho net48/net6+)
│  ├─ TrungGian/            Lớp vẽ trung gian: đường, đa tuyến, chữ, kích thước, tô, block, tờ giấy
│  ├─ BoGhi/                IBoGhiBanVe + BoGhiDxf (netDxf), BoGhiHoSoDxf (layout + viewport mỗi tờ), BoGhiPdf (PDFsharp, vector);
│  │                         mốc 13: IBeMatVe (mặt vẽ chung), TrinhPhatVe, BeMatDxf, BeMatGhiLai (test)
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
│  ├─ Etabs/                MoHinhEtabs, DungMoHinhEtabs (từ SoDoTinh + cấu kiện phụ), GhiE2k, KiemTraE2k, KyVongEtabs
│  ├─ Etabs/Api/            Mốc 11: IEtabsApi (lớp giao tiếp), OApiPhanChieu (CSI OAPI qua phản chiếu), DayMoHinhEtabs, ChayEtabs,
│  │                         SoSanhEtabs, DongBoTietDien, BaoCaoEtabs; cấu hình phiên bản CauHinh/etabs.json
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
├─ src/NhaXuong.DuToan      netstandard2.0 – Gia/: đọc công bố giá (Excel, CSV, PDF), nhận diện bảng, khớp vật tư định mức, kho giá nhiều kỳ
│  ├─ DinhMuc/              Bảng tra mã định mức, đọc thuộc tính công việc, gán mã, hao phí + đơn giá vật liệu, đối chiếu G8, nhập định mức
│  └─ CauHinh/              vat_tu_dinh_muc.csv (danh mục vật tư + luật từ khoá), ma_dinh_muc.csv, hao_phi_dinh_muc.csv, cap_phoi_vua.csv
├─ src/NhaXuong.DuToan.MoHinh  netstandard2.0 – dự toán từ mô hình: BocKhoiLuong/ (bóc khối lượng kiến trúc, kết cấu + diễn giải), LapDuToan/ (gán mã,
│  │                         đơn giá VL/NC/M, tổng hợp chi phí theo phần, bù giá), Xuat/ (Excel kiểu G8 bằng ClosedXML, tệp nhập G8)
│  └─ CauHinh/              du_toan_kien_truc.json (tỷ lệ chi phí TT 36/2026, hoàn thiện, nền, mái), don_gia_nhan_cong_may.csv (GIẢ LẬP)
├─ src/NhaXuong.Cli         net8.0 – lệnh `nhaxuong`
├─ src/NhaXuong.UngDung     net48 + net8.0 – mốc 13: LapBoBanVe (lập bộ KT/KC từ mô hình, dùng chung cho plugin và ứng dụng độc lập), XemTruoc
├─ src/NhaXuong.GiaoDien    net48 + net8.0-windows (WinForms) – hộp thoại HopThoaiNhaXuong, TrinhDungO (ô nhập sinh từ mô hình), KhungXemTruoc
├─ src/NhaXuong.HopThoai    ứng dụng độc lập NhaXuongHopThoai.exe (hộp thoại + xuất DXF, không cần AutoCAD)
├─ src/NhaXuong.AutoCAD     net8.0-windows x64 – plugin: lệnh NHAXUONG / NHAXUONG_DWG / NHAXUONG_CHUAN, BeMatAutoCad, BoGhiAutoCad, PackageContents.xml
├─ tests/NhaXuong.Tests     xUnit – chia trục, đặt tên trục, kiểm tra dữ liệu, bố trí cột, khe nhiệt, bản vẽ, kết cấu (xà gồ, giằng, móng)
├─ tests/NhaXuong.Structural.Tests  xUnit – tải trọng (số liệu tính tay, ví dụ IBST), tổ hợp, Excel; bộ giải (lời giải tay, cân bằng, 3 mẫu)
├─ tests/NhaXuong.DuToan.Tests  xUnit – nhập công bố giá, gán mã định mức; TepMau/ chứa tệp giả lập (công bố giá, dự toán G8, định mức)
├─ tests/NhaXuong.DuToan.MoHinh.Tests  xUnit – khối lượng kiểm tra bằng tính tay, gán mã theo thuộc tính mô hình, đơn giá, tổng hợp, Excel
├─ mau/                     3 mô hình mẫu + ket_qua/ (DXF, PNG; tai_trong/, noi_luc/) + ket_qua_moc5/ (PDF A1 + DXF) + ket_qua_moc6/ (KC) + ket_qua_moc8/ (bộ KC đã tính + thuyết minh)
│                            + ket_qua/du_toan_kt/ (dự toán KT mốc 5) + ket_qua/du_toan_tong_hop/ (dự toán toàn bộ mốc 10) + du_toan_moc10/ (giá kỳ gốc, báo giá bổ sung giả lập); dinh_muc/: bảng công việc mẫu, dự toán G8 giả lập, kết quả gán mã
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
├─ src/NhaXuong.EtabsGiaLap netstandard2.0 – bộ giả lập ETABSv1.dll (cùng API, bộ giải khung không gian riêng) để kiểm thử không cần ETABS
├─ tests/NhaXuong.Tests     xUnit – chia trục, đặt tên trục, kiểm tra dữ liệu, bố trí cột, khe nhiệt, bản vẽ, kết cấu (xà gồ, giằng, móng)
├─ tests/NhaXuong.Structural.Tests  xUnit – tải trọng (số liệu tính tay, ví dụ IBST), tổ hợp, Excel; bộ giải (lời giải tay, cân bằng, 3 mẫu)
├─ mau/                     3 mô hình mẫu + ket_qua/ (DXF, PNG; tai_trong/, noi_luc/) + ket_qua_moc5/ (PDF A1 + DXF) + ket_qua_moc6/ (KC) + ket_qua_moc8/ (bộ KC đã tính + thuyết minh) + ket_qua_moc11/ (chạy ETABS API)
└─ tools/                   ve_png.py (DXF → PNG), pdf_png.py (PDF → PNG từng trang), do_ty_le.py (đo tỷ lệ in trên PDF),
                            kiem_tra_xlsx.py (tính lại Excel tải), doi_chieu_pynite.py (giải lại bằng PyNite),
                            kiem_chung_thep.py (tính tay độc lập thiết kế thép), kiem_chung_btct.py (lời giải tay BTCT & móng),
                            chay_thu_etabs.ps1 (chạy thử ETABS API trên Windows)
```

Các mốc sau dự kiến thêm liên kết, chân cột trong `NhaXuong.Structural`, `NhaXuong.Etabs`, `NhaXuong.Revit`.
Các mốc sau dự kiến thêm liên kết, chân cột trong `NhaXuong.Structural`, `NhaXuong.Etabs`, `NhaXuong.AutoCAD`.

## Mặt bằng theo mẫu xưởng và layer cho phần mềm PCCC

Mặt bằng kiến trúc chép theo bản vẽ mẫu xưởng 78 × 33 m: đầu trục là block `K.H TRUC`, kích thước đặt phía dưới và bên trái, cột bê tông có ký hiệu vật liệu,
cột thép vẽ chữ I, thang bộ hai vế trong buồng gạch 220, ram dốc có mũi tên lối xe, bước cột chia đều theo chiều dài nhà.
Chọn **cột bê tông / thép I / thép H / cột vát** bằng bốn nút đầu trang "Nhập thông số thiết kế" (`khoiNha.loaiKhung`, `khoiNha.kieuCotThep`).
Thép I là cột tổ hợp hàn từ thép tấm; thép H (`HCanNong`) là thép hình cán nóng JIS G 3192, tính toán chỉ chọn cỡ có trong bảng 150×150 đến 900×300.
Cột vát (`Vat`) là cột biên chữ I hàn chân nhỏ, đầu to, mép ngoài thẳng đứng; chỉ dùng cho nhà thép không cầu trục. Nhà nhiều tầng chỉ vát tầng trên cùng, từ mặt sàn trên cùng lên; các tầng dưới giữ cột chữ I đều. Chiều cao chân cột (chân đoạn vát) phần mềm tự chọn, hoặc khai ở `ketCau.cotBienHChan`.

Tên layer theo bộ lệnh NT để phần mềm PCCC mở ra là nhận dạng được:

| Đối tượng | Layer |
|---|---|
| Tường | `NT-TUONG` |
| Cột | `NT-COT` |
| Vách panel / vách khác | `NT-VACH PANEL` / `NT-VACH KHAC` |
| Trục | `NT-TRUC` |
| Cửa đi / cửa cuốn / cửa sổ, lá chớp (block) | `NT-CUA` / `NT-CUA CUON` / `NT-CUA SO` |
| Vùng xưởng tường gạch / vùng thang bộ (đa tuyến kín) | `NT-XUONG (GACH)` / `NT-THANG` |

Vùng văn phòng, WC, ram dốc, xưởng vách tôn: điền tên lớp vào `matBang.vungNhanDang` trong `chuan_ban_ve.json` là vẽ; để trống thì không vẽ.

**Kích thước phủ bì** (`khoiNha.baoChe.tinhPhuBi`): chiều dài, chiều rộng nhập là mép ngoài tường; các bước chia đều, trục biên lùi vào đúng khoảng
mép tường đến trục (78 m → 220 · 9530 · 9750 … 9530 · 220). Công trình lập từ mẫu / nhập nhanh bật sẵn; tệp cũ không có khoá này vẫn tính theo tim trục.
Công trình mới cũng không tự đặt khe nhiệt, cột đôi (`khoiNha.kheNhiet.cheDo` = `Khong`), chỉ cảnh báo khi vượt giới hạn.

**Mặt bằng mái, mặt đứng, mặt cắt** trình bày theo bản vẽ mẫu: cao độ bên trái có đường suốt hình, kích thước cửa / trục / tổng phía dưới, chân tường tô đặc,
mái canopy trên cửa xe, thang thép lên mái, ký hiệu lớp M1 / S1 / n1 với bảng cấu tạo. Canopy và thang chỉnh ở mục `matDung` của `chuan_ban_ve.json`.
Nhà nhiều nhịp mặc định một nóc giữa nhà, dốc về hai bên. Muốn mỗi nhịp một nóc, máng xối giữa thì đặt `kienTruc.mai.dang` = `NhieuNhipMangXoiGiua` (mặc định chung: `dangNhieuNhip` trong `kien_truc.json`).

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
