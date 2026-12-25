# Kế hoạch dựng Revit – 3 mẫu (mô hình đã thiết kế mốc 8)

## mau1_thep_1nhip_24x72

Level 4, trục 15, loại 29, cột 64, thanh 230, móng 32, tường 31, cửa 52, lỗ mở 10, sàn 1, mái 2, cầu thang 1 (2 vế, 3 lan can), thiết bị vệ sinh 0, vách WC 0, phòng 0; thuộc tính NX_…: 421 phần tử, 40 tham số.

Thuộc tính ghi lên phần tử `COT/1-A`:

| Tham số | Giá trị |
|---|---|
| NX_Ma | COT/1-A |
| NX_Nhom | KC-COT |
| NX_Loai | I400x250x6x12 |
| NX_Ten | Cột biên C1 1-A |
| NX_KyHieu | C1 |
| NX_Tang | TẦNG 1 – NỀN ±0.000 |
| NX_ViTri | 1-A |
| NX_VatLieu | Thép CCT38 (Q235B) |
| NX_ChiuLuc | có |
| NX_BenNgoai | có |
| NX_TietDien | I400x250x6x12 |
| NX_ChieuDai | 8270 mm |
| NX_NguonTietDien | Tiết diện theo kết quả tính toán (TCVN 5575:2024), xem mau1_thep_1nhip_24x72_KC_A1_THUYET-MINH.pdf. Thiết kế sơ bộ do phần mềm hỗ trợ: kỹ sư có chứng chỉ kiểm tra và ký. |
| NX_LienKetChan | ngàm |

Thuộc tính ghi lên phần tử `CUA/CT1/1`:

| Tham số | Giá trị |
|---|---|
| NX_Ma | CUA/CT1/1 |
| NX_Nhom | KT-CUA |
| NX_Loai | CT1 4000x4000 |
| NX_Ten | Cửa đi CT1 4000x4000 (trục A, ô 6–7, tim cách trục 6 3000 mm) |
| NX_KyHieu | CT1 |
| NX_Tang | TẦNG 1 – NỀN ±0.000 |
| NX_ViTri | trục A, ô 6–7, tim cách trục 6 3000 mm |
| NX_VatLieu | Cửa trượt khung thép bọc tôn |
| NX_ChiuLuc | không |
| NX_BenNgoai | có |
| NX_MaCua | CT1 |
| NX_KichThuoc | 4000x4000 |
| NX_CaoDoBau | 0 mm |
| NX_SoCanh | 1 |
| NX_BanLe | Trai |
| NX_TuongChu | TUONG/TB-A-1/XAY |
| NX_LoaiCua | CuaTruot |

Thuộc tính ghi lên phần tử `TUONG/TB-A-1/XAY`:

| Tham số | Giá trị |
|---|---|
| NX_Ma | TUONG/TB-A-1/XAY |
| NX_Nhom | KT-TUONG-XAY |
| NX_Loai | Gạch rỗng 200 |
| NX_Ten | Tường bao gạch rỗng 200 trục A (cao 1500) |
| NX_KyHieu | TB-A-1 |
| NX_Tang | TẦNG 1 – NỀN ±0.000 |
| NX_VatLieu | Gạch rỗng |
| NX_ChiuLuc | không |
| NX_BenNgoai | có |
| NX_ChieuDay | 200 mm |
| NX_LoaiTuong | BaoChe |
| NX_Truc | A |
| NX_ChieuCaoTuong | 1500 |
| NX_HoanThien | Tường gạch rỗng trát sơn – chân tường |

| Nhóm | Số phần tử |
|---|---|
| KC-COT | 32 |
| KC-CO-MONG | 32 |
| KC-KEO | 56 |
| KC-DAM-CAU-TRUC | 24 |
| KC-CHAN-CUOI-RAY | 4 |
| KC-GIANG-MONG | 32 |
| KC-XA-GO-MAI | 22 |
| KC-XA-GO-TUONG | 24 |
| KC-GIANG-MAI | 16 |
| KC-GIANG-COT | 16 |
| KC-THANH-CHONG | 36 |
| KT-TUONG (phần) | 31 |

Level: MÓNG (ĐÁY -1.500), TẦNG 1 – NỀN ±0.000, VAI CỘT +5.000, ĐỈNH CỘT +8.000

Loại: NX I300x150x6x8 (CotThepI), NX I400x250x6x12 (CotThepI), NX 600x500 (CotBtct), NX 600x900 (CotBtct), NX I250x250x9x14 (DamThepI), NX I350x200x8x12 (DamThepI), NX I550x150x5x8 (DamThepI), NX I800x150x5x8 (DamThepI), NX 220x400 (DamBtct), NX C150x50x20x1,8 (XaGoC), NX C200x65x20x2,5 (XaGoC), NX Φ28 (ThanhTron), NX Ống D114x4 (Ong), NX 2L63x5 (ThepGoc), NX 2L75x6 (ThepGoc), NX M1 2400x3600x400 (MongDon), NX M2 800x800x400 (MongDon), NX CC1 5400x6000 (CuaCuon), NX CC2 4000x4500 (CuaCuon), NX CT1 4000x4000 (CuaTruot), NX CT2 3000x2800 (CuaTruot), NX CTH1 1200x2400 (CuaThoatHiem), NX CS1 4800x3000 (CuaSo), NX CS2 4800x1550 (CuaSo), NX CS3 4500x3000 (CuaSo), NX CS4 4500x1550 (CuaSo), NX CS5 3000x2000 (CuaSo), NX CS6 3000x1000 (CuaSo), NX LV1 2400x800 (Louver)

Tự kiểm tra:
- [ĐẠT] Trục: 15/15 trục, tên không trùng.
- [ĐẠT] Level: 4 mức, tên không trùng.
- [ĐẠT] Loại: 29 loại, mọi phần tử đều có loại.
- [ĐẠT] Mã phần tử không trùng.
- [ĐẠT] Mọi phần tử gắn với level có trong danh sách.
- [ĐẠT] Khớp mô hình 3D (IFC): 358/358 phần tử có trong kế hoạch Revit, cùng mã.
- [ĐẠT] Cột: 32 cột Revit / 32 cột mô hình 3D (IFC) / 32 cột kết cấu.
- [ĐẠT] Mọi cột có đỉnh cao hơn chân.
- [ĐẠT] Đầu kèo tựa lên cột biên: 26/26 đầu kèo nằm trên tiết diện cột.
- [ĐẠT] Móng: 32/32 móng.
- [ĐẠT] Cột có móng bên dưới: 32/32.
- [ĐẠT] Tường: 31 phần tường, 0 phần hỏng (biên < 4 điểm, cao ≤ 0, dày ≤ 0).
- [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô, tường chắn mái): 0 điểm vượt.
- [ĐẠT] Cửa: 52/52 cửa trên tường, 0 cửa nằm ngoài tường chủ.
- [ĐẠT] Cầu thang: 1/1 đợt thang, 2 vế; 0 vế lệch số bậc / chiều dài / cao độ.
- [ĐẠT] Thuộc tính NX_…: 413/413 phần tử có bảng thuộc tính, 40 tham số.
- [ĐẠT] Mái phủ kín mặt bằng nhà (Y -500…24500, nền -200…24200).
- [ĐẠT] Độ dốc mái 10 % khớp mọi mặt mái.
- [ĐẠT] Các mặt mái liền nhau tại nóc / máng (cùng cao độ ở mép chung).

Ghi chú:
- Trang trí mặt tiền mẫu VachKinh (trục 1) dựng bằng DirectShape Generic Model cùng hình mặt đứng CAD và SketchUp; logo là chữ giữ chỗ, thay bằng logo công ty.
- Chưa dựng (như IFC): Máng xối, sênô, ống thoát nước mái.
- Chưa dựng (như IFC): Ray cầu trục, vai cột (bản mã đỡ dầm cầu trục), giảm chấn cao su của chặn cuối ray, cầu trục.
- Chưa dựng (như IFC): Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).
- Đoạn nách khung vát dựng bằng tiết diện đầu lớn, mặt trên phẳng với kèo (Revit không có family vát mặc định); tiết diện hai đầu ghi trong Comments.
- Thanh chống xà gồ (24 thanh) không dựng theo tuỳ chọn mặc định.
- Tôn bao che thể hiện bằng lớp dày 1 mm (Revit cần chiều dày lớp tối thiểu), mặt ngoài giữ đúng vị trí.
- Chiều mở cửa và mặt ngoài cửa cần soát lại trong Revit (Flip) theo mặt bằng kiến trúc.

## mau2_thep_2nhip_2x30x120

Level 4, trục 24, loại 34, cột 708, thanh 642, móng 75, tường 6, cửa 128, lỗ mở 8, sàn 1, mái 4, cầu thang 2 (3 vế, 4 lan can), thiết bị vệ sinh 0, vách WC 0, phòng 0; thuộc tính NX_…: 1573 phần tử, 42 tham số.

Thuộc tính ghi lên phần tử `COT/1-A`:

| Tham số | Giá trị |
|---|---|
| NX_Ma | COT/1-A |
| NX_Nhom | KC-COT |
| NX_Loai | I550x300x8x12 |
| NX_Ten | Cột biên C1 1-A |
| NX_KyHieu | C1 |
| NX_Tang | TẦNG 1 – NỀN ±0.000 |
| NX_ViTri | 1-A |
| NX_VatLieu | Thép CCT38 (Q235B) |
| NX_ChiuLuc | có |
| NX_BenNgoai | có |
| NX_TietDien | I550x300x8x12 |
| NX_ChieuDai | 10778 mm |
| NX_NguonTietDien | Tiết diện theo kết quả tính toán (TCVN 5575:2024), xem mau2_thep_2nhip_2x30x120_KC_A1_THUYET-MINH.pdf. Thiết kế sơ bộ do phần mềm hỗ trợ: kỹ sư có chứng chỉ kiểm tra và ký. |
| NX_LienKetChan | ngàm |

Thuộc tính ghi lên phần tử `CUA/CC1/1`:

| Tham số | Giá trị |
|---|---|
| NX_Ma | CUA/CC1/1 |
| NX_Nhom | KT-CUA |
| NX_Loai | CC1 6000x6000 |
| NX_Ten | Cửa đi CC1 6000x6000 (trục 1, ô A–B, tim cách trục A 11250 mm) |
| NX_KyHieu | CC1 |
| NX_Tang | TẦNG 1 – NỀN ±0.000 |
| NX_ViTri | trục 1, ô A–B, tim cách trục A 11250 mm |
| NX_VatLieu | Cửa cuốn thép, mô tơ điện |
| NX_ChiuLuc | không |
| NX_BenNgoai | có |
| NX_MaCua | CC1 |
| NX_KichThuoc | 6000x6000 |
| NX_CaoDoBau | 0 mm |
| NX_SoCanh | 1 |
| NX_BanLe | Trai |
| NX_TuongChu | TUONG/TB-1-1/TAM |
| NX_LoaiCua | CuaCuon |

Thuộc tính ghi lên phần tử `TUONG/TB-A-1/XAY`:

| Tham số | Giá trị |
|---|---|
| NX_Ma | TUONG/TB-A-1/XAY |
| NX_Nhom | KT-TUONG-XAY |
| NX_Loai | Gạch block 200 – sơn ghi đậm |
| NX_Ten | Tường bao gạch block 200 trục A (cao 1200) |
| NX_KyHieu | TB-A-1 |
| NX_Tang | TẦNG 1 – NỀN ±0.000 |
| NX_VatLieu | Gạch block |
| NX_ChiuLuc | không |
| NX_BenNgoai | có |
| NX_ChieuDay | 200 mm |
| NX_LoaiTuong | BaoChe |
| NX_Truc | A |
| NX_ChieuCaoTuong | 1200 |
| NX_HoanThien | Tường gạch block trát sơn – chân tường – sơn ghi đậm |

| Nhóm | Số phần tử |
|---|---|
| KC-COT | 78 |
| KC-CO-MONG | 78 |
| KC-COC | 552 |
| KC-KEO | 184 |
| KC-DAM-CAU-TRUC | 80 |
| KC-CHAN-CUOI-RAY | 8 |
| KC-GIANG-MONG | 76 |
| KC-XA-GO-MAI | 44 |
| KC-XA-GO-TUONG | 38 |
| KC-GIANG-MAI | 64 |
| KC-GIANG-COT | 48 |
| KC-THANH-CHONG | 100 |
| KT-TUONG (phần) | 6 |

Level: MÓNG (ĐÁY -1.800), TẦNG 1 – NỀN ±0.000, VAI CỘT +6.500, ĐỈNH CỘT +10.500

Loại: NX I400x150x6x12 (CotThepI), NX I500x250x8x10 (CotThepI), NX I550x300x8x12 (CotThepI), NX 300x300 (CotBtct), NX 600x1000 (CotBtct), NX 650x1050 (CotBtct), NX 700x500 (CotBtct), NX I250x250x9x14 (DamThepI), NX I350x200x10x20 (DamThepI), NX I750x200x6x8 (DamThepI), NX I950x200x6x8 (DamThepI), NX 220x400 (DamBtct), NX C150x50x20x1,8 (XaGoC), NX C250x72x20x2,3 (XaGoC), NX Φ32 (ThanhTron), NX Ống D114x4 (Ong), NX 2L75x6 (ThepGoc), NX ĐC1 2500x3300x700 (MongDon), NX ĐC2 2500x5100x700 (MongDon), NX ĐC3 1500x2400x500 (MongDon), NX ĐC4 2400x2400x500 (MongDon), NX ĐC5 1100x1500x500 (MongDon), NX CC1 6000x6000 (CuaCuon), NX CTH1 1200x2400 (CuaThoatHiem), NX CS1 6300x3000 (CuaSo), NX CS2 6300x1800 (CuaSo), NX CS3 6100x3000 (CuaSo), NX CS4 6100x1800 (CuaSo), NX CS5 5800x3000 (CuaSo), NX CS6 5800x1800 (CuaSo), NX CS7 3000x2000 (CuaSo), NX CS8 3000x1000 (CuaSo), NX LV1 3000x1000 (Louver), NX LV2 2400x800 (Louver)

Tự kiểm tra:
- [ĐẠT] Trục: 24/24 trục, tên không trùng.
- [ĐẠT] Level: 4 mức, tên không trùng.
- [ĐẠT] Loại: 34 loại, mọi phần tử đều có loại.
- [ĐẠT] Mã phần tử không trùng.
- [ĐẠT] Mọi phần tử gắn với level có trong danh sách.
- [ĐẠT] Khớp mô hình 3D (IFC): 1486/1486 phần tử có trong kế hoạch Revit, cùng mã.
- [ĐẠT] Cột: 78 cột Revit / 78 cột mô hình 3D (IFC) / 78 cột kết cấu.
- [ĐẠT] Mọi cột có đỉnh cao hơn chân.
- [ĐẠT] Đầu kèo tựa lên cột biên: 44/44 đầu kèo nằm trên tiết diện cột.
- [ĐẠT] Móng: 75/75 móng.
- [ĐẠT] Cột có móng bên dưới: 78/78.
- [ĐẠT] Tường: 6 phần tường, 0 phần hỏng (biên < 4 điểm, cao ≤ 0, dày ≤ 0).
- [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô, tường chắn mái): 0 điểm vượt.
- [ĐẠT] Cửa: 128/128 cửa trên tường, 0 cửa nằm ngoài tường chủ.
- [ĐẠT] Cầu thang: 2/2 đợt thang, 3 vế; 0 vế lệch số bậc / chiều dài / cao độ.
- [ĐẠT] Thuộc tính NX_…: 1566/1566 phần tử có bảng thuộc tính, 42 tham số.
- [ĐẠT] Mái phủ kín mặt bằng nhà (Y -500…60500, nền -200…60200).
- [ĐẠT] Độ dốc mái 10 % khớp mọi mặt mái.
- [ĐẠT] Các mặt mái liền nhau tại nóc / máng (cùng cao độ ở mép chung).

Ghi chú:
- Trang trí mặt tiền mẫu VachKinh (trục 1) dựng bằng DirectShape Generic Model cùng hình mặt đứng CAD và SketchUp; logo là chữ giữ chỗ, thay bằng logo công ty.
- Chưa dựng (như IFC): Cửa trời / mái thông gió trên nóc (có trên bản vẽ và mô hình SketchUp).
- Chưa dựng (như IFC): Máng xối, sênô, ống thoát nước mái.
- Chưa dựng (như IFC): Ray cầu trục, vai cột (bản mã đỡ dầm cầu trục), giảm chấn cao su của chặn cuối ray, cầu trục.
- Chưa dựng (như IFC): Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).
- Đoạn nách khung vát dựng bằng tiết diện đầu lớn, mặt trên phẳng với kèo (Revit không có family vát mặc định); tiết diện hai đầu ghi trong Comments.
- Thanh chống xà gồ (80 thanh) không dựng theo tuỳ chọn mặc định.
- Chiều mở cửa và mặt ngoài cửa cần soát lại trong Revit (Flip) theo mặt bằng kiến trúc.

## mau3_btct_18x54_van_phong

Level 4, trục 14, loại 37, cột 56, thanh 172, móng 26, tường 73, cửa 55, lỗ mở 13, sàn 2, mái 2, cầu thang 2 (4 vế, 4 lan can), thiết bị vệ sinh 34, vách WC 30, phòng 14; thuộc tính NX_…: 443 phần tử, 43 tham số.

Thuộc tính ghi lên phần tử `COT/1-A`:

| Tham số | Giá trị |
|---|---|
| NX_Ma | COT/1-A |
| NX_Nhom | KC-COT |
| NX_Loai | 300x400 |
| NX_Ten | Cột biên C1 1-A |
| NX_KyHieu | C1 |
| NX_Tang | TẦNG 1 – NỀN ±0.000 |
| NX_ViTri | 1-A |
| NX_VatLieu | Bê tông B20 |
| NX_ChiuLuc | có |
| NX_BenNgoai | có |
| NX_TietDien | 300x400 |
| NX_ChieuDai | 7730 mm |
| NX_NguonTietDien | Tiết diện theo kết quả tính toán (TCVN 5574:2018), xem mau3_btct_18x54_van_phong_KC_A1_THUYET-MINH.pdf. Thiết kế sơ bộ do phần mềm hỗ trợ: kỹ sư có chứng chỉ kiểm tra và ký. |
| NX_LienKetChan | ngàm |

Thuộc tính ghi lên phần tử `CUA/CC1/1`:

| Tham số | Giá trị |
|---|---|
| NX_Ma | CUA/CC1/1 |
| NX_Nhom | KT-CUA |
| NX_Loai | CC1 5400x6000 |
| NX_Ten | Cửa đi CC1 5400x6000 (trục 10, ô A'–A'', tim cách trục A' 3000 mm) |
| NX_KyHieu | CC1 |
| NX_Tang | TẦNG 1 – NỀN ±0.000 |
| NX_ViTri | trục 10, ô A'–A'', tim cách trục A' 3000 mm |
| NX_VatLieu | Cửa cuốn thép, mô tơ điện |
| NX_ChiuLuc | không |
| NX_BenNgoai | có |
| NX_MaCua | CC1 |
| NX_KichThuoc | 5400x6000 |
| NX_CaoDoBau | 0 mm |
| NX_SoCanh | 1 |
| NX_BanLe | Trai |
| NX_TuongChu | TUONG/TB-10-1/XAY |
| NX_LoaiCua | CuaCuon |

Thuộc tính ghi lên phần tử `TUONG/TB-A-1/XAY`:

| Tham số | Giá trị |
|---|---|
| NX_Ma | TUONG/TB-A-1/XAY |
| NX_Nhom | KT-TUONG-XAY |
| NX_Loai | Gạch đặc 220 |
| NX_Ten | Tường bao gạch đặc 220 trục A (cao 2000) |
| NX_KyHieu | TB-A-1 |
| NX_Tang | TẦNG 1 – NỀN ±0.000 |
| NX_VatLieu | Gạch đặc |
| NX_ChiuLuc | không |
| NX_BenNgoai | có |
| NX_ChieuDay | 220 mm |
| NX_LoaiTuong | BaoChe |
| NX_Truc | A |
| NX_ChieuCaoTuong | 2000 |
| NX_HoanThien | Tường gạch đặc trát sơn – chân tường |

| Nhóm | Số phần tử |
|---|---|
| KC-COT | 26 |
| KC-COT-VP | 4 |
| KC-CO-MONG | 26 |
| KC-KEO | 22 |
| KC-DAM-VP | 17 |
| KC-GIANG-MONG | 24 |
| KC-XA-GO-MAI | 18 |
| KC-XA-GO-TUONG | 20 |
| KC-GIANG-MAI | 32 |
| KC-GIANG-COT | 12 |
| KC-THANH-CHONG | 27 |
| KT-TUONG (phần) | 73 |

Level: MÓNG (ĐÁY -1.500), TẦNG 1 – NỀN ±0.000, TẦNG 2 VĂN PHÒNG +3.600, ĐỈNH CỘT +7.200

Loại: NX 200x200 (CotBtct), NX 200x250 (CotBtct), NX 300x400 (CotBtct), NX 400x400 (CotBtct), NX 500x600 (CotBtct), NX 200x700 (DamBtct), NX 220x400 (DamBtct), NX 250x1000 (DamBtct), NX C150x50x20x1,8 (XaGoC), NX Z200x50x20x2 (XaGoZ), NX Φ20 (ThanhTron), NX Φ22 (ThanhTron), NX Ống D114x4 (Ong), NX M1 1500x2300x400 (MongDon), NX M2 2500x2000x400 (MongDon), NX M3 1400x1400x400 (MongDon), NX M4 1500x2300x400 (MongDon), NX M5 1400x1400x400 (MongDon), NX MB1 7200x2300x400 (MongDon), NX CC1 5400x6000 (CuaCuon), NX C2 900x2200 (CuaDi1Canh), NX C3 750x2200 (CuaDi1Canh), NX C1 1600x2400 (CuaDi2Canh), NX CTH1 1200x2400 (CuaThoatHiem), NX CS1 4500x3000 (CuaSo), NX CS10 1300x2800 (CuaSo), NX CS2 3600x2800 (CuaSo), NX CS3 3000x2000 (CuaSo), NX CS4 3000x1000 (CuaSo), NX CS5 2900x2800 (CuaSo), NX CS6 2300x2800 (CuaSo), NX CS7 2200x2800 (CuaSo), NX CS8 1900x2800 (CuaSo), NX CS9 1400x1500 (CuaSo), NX Xí bệt (XiBet), NX Tiểu nam (TieuNam), NX Lavabo (Lavabo)

Tự kiểm tra:
- [ĐẠT] Trục: 14/14 trục, tên không trùng.
- [ĐẠT] Level: 4 mức, tên không trùng.
- [ĐẠT] Loại: 37 loại, mọi phần tử đều có loại.
- [ĐẠT] Mã phần tử không trùng.
- [ĐẠT] Mọi phần tử gắn với level có trong danh sách.
- [ĐẠT] Khớp mô hình 3D (IFC): 316/316 phần tử có trong kế hoạch Revit, cùng mã.
- [ĐẠT] Cột: 30 cột Revit / 30 cột mô hình 3D (IFC) / 30 cột kết cấu.
- [ĐẠT] Mọi cột có đỉnh cao hơn chân.
- [ĐẠT] Đầu kèo tựa lên cột biên: 22/22 đầu kèo nằm trên tiết diện cột.
- [ĐẠT] Móng: 26/26 móng.
- [ĐẠT] Cột có móng bên dưới: 30/30.
- [ĐẠT] Tường: 73 phần tường, 0 phần hỏng (biên < 4 điểm, cao ≤ 0, dày ≤ 0).
- [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô, tường chắn mái): 0 điểm vượt.
- [ĐẠT] Cửa: 55/55 cửa trên tường, 0 cửa nằm ngoài tường chủ.
- [ĐẠT] Cầu thang: 2/2 đợt thang, 4 vế; 0 vế lệch số bậc / chiều dài / cao độ.
- [ĐẠT] Vệ sinh: 34/34 thiết bị + cửa buồng, 30/30 vách compact.
- [ĐẠT] Thuộc tính NX_…: 436/436 phần tử có bảng thuộc tính, 43 tham số.
- [ĐẠT] Mái phủ kín mặt bằng nhà trong tường chắn sênô (Y 165…17835, nền -220…18220).
- [ĐẠT] Độ dốc mái 15 % khớp mọi mặt mái.
- [ĐẠT] Các mặt mái liền nhau tại nóc / máng (cùng cao độ ở mép chung).

Ghi chú:
- Sườn móng băng MB1 (450x600) chưa dựng riêng trong Revit; đế dựng như móng chữ nhật.
- Trang trí mặt tiền mẫu KhungCong (trục 10) dựng bằng DirectShape Generic Model cùng hình mặt đứng CAD và SketchUp; logo là chữ giữ chỗ, thay bằng logo công ty.
- Chưa dựng (như IFC): Máng xối, sênô, ống thoát nước mái.
- Chưa dựng (như IFC): Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).
- Thanh chống xà gồ (18 thanh) không dựng theo tuỳ chọn mặc định.
- Tôn bao che thể hiện bằng lớp dày 1 mm (Revit cần chiều dày lớp tối thiểu), mặt ngoài giữ đúng vị trí.
- Chiều mở cửa và mặt ngoài cửa cần soát lại trong Revit (Flip) theo mặt bằng kiến trúc.

