# Kế hoạch dựng Revit – 3 mẫu (mô hình đã thiết kế mốc 8)

## mau1_thep_1nhip_24x72

Level 4, trục 15, loại 22, cột 64, thanh 226, móng 32, tường 9, cửa 33, lỗ mở 10, sàn 1, mái 2.

| Nhóm | Số phần tử |
|---|---|
| KC-COT | 32 |
| KC-CO-MONG | 32 |
| KC-KEO | 56 |
| KC-DAM-CAU-TRUC | 24 |
| KC-GIANG-MONG | 32 |
| KC-XA-GO-MAI | 22 |
| KC-XA-GO-TUONG | 24 |
| KC-GIANG-MAI | 16 |
| KC-GIANG-COT | 16 |
| KC-THANH-CHONG | 36 |
| KT-TUONG (phần) | 9 |

Level: MÓNG (ĐÁY -1.500), TẦNG 1 – NỀN ±0.000, VAI CỘT +5.000, ĐỈNH CỘT +8.000

Loại: NX I300x150x6x8 (CotThepI), NX I400x250x6x12 (CotThepI), NX 600x500 (CotBtct), NX 600x900 (CotBtct), NX I350x200x8x12 (DamThepI), NX I550x150x5x8 (DamThepI), NX I800x150x5x8 (DamThepI), NX 220x400 (DamBtct), NX C150x50x20x1,8 (XaGoC), NX C200x65x20x2,5 (XaGoC), NX Φ28 (ThanhTron), NX Ống D114x4 (Ong), NX 2L63x5 (ThepGoc), NX 2L75x6 (ThepGoc), NX M1 2400x3600x400 (MongDon), NX M2 800x800x400 (MongDon), NX CC1 4000x4500 (CuaCuon), NX CT1 4000x4000 (CuaTruot), NX CT2 3000x2800 (CuaTruot), NX CTH1 1200x2400 (CuaThoatHiem), NX CS1 2400x1200 (CuaSo), NX LV1 2400x800 (Louver)

Tự kiểm tra:
- [ĐẠT] Trục: 15/15 trục, tên không trùng.
- [ĐẠT] Level: 4 mức, tên không trùng.
- [ĐẠT] Loại: 22 loại, mọi phần tử đều có loại.
- [ĐẠT] Mã phần tử không trùng.
- [ĐẠT] Mọi phần tử gắn với level có trong danh sách.
- [ĐẠT] Khớp mô hình 3D (IFC): 335/335 phần tử có trong kế hoạch Revit, cùng mã.
- [ĐẠT] Cột: 32 cột Revit / 32 cột mô hình 3D (IFC) / 32 cột kết cấu.
- [ĐẠT] Mọi cột có đỉnh cao hơn chân.
- [ĐẠT] Đầu kèo tựa lên cột biên: 26/26 đầu kèo nằm trên tiết diện cột.
- [ĐẠT] Móng: 32/32 móng.
- [ĐẠT] Cột có móng bên dưới: 32/32.
- [ĐẠT] Tường: 9 phần tường, 0 phần hỏng (biên < 4 điểm, cao ≤ 0, dày ≤ 0).
- [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô): 0 điểm vượt.
- [ĐẠT] Cửa: 33/33 cửa trên tường, 0 cửa nằm ngoài tường chủ.
- [ĐẠT] Mái phủ kín mặt bằng nhà (Y -500…24500, nền -200…24200).
- [ĐẠT] Độ dốc mái 10 % khớp mọi mặt mái.
- [ĐẠT] Các mặt mái liền nhau tại nóc / máng (cùng cao độ ở mép chung).

Ghi chú:
- Chưa dựng (như IFC): Máng xối, sênô, ống thoát nước mái.
- Chưa dựng (như IFC): Cầu thang (có tờ chi tiết; mô hình 3D chỉ để lỗ sàn).
- Chưa dựng (như IFC): Ray cầu trục, vai cột (bản mã đỡ dầm cầu trục), cầu trục.
- Chưa dựng (như IFC): Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).
- Đoạn nách khung vát dựng bằng tiết diện đầu lớn, mặt trên phẳng với kèo (Revit không có family vát mặc định); tiết diện hai đầu ghi trong Comments.
- Thanh chống xà gồ (24 thanh) không dựng theo tuỳ chọn mặc định.
- Tôn bao che thể hiện bằng lớp dày 1 mm (Revit cần chiều dày lớp tối thiểu), mặt ngoài giữ đúng vị trí.
- Chiều mở cửa và mặt ngoài cửa cần soát lại trong Revit (Flip) theo mặt bằng kiến trúc.

## mau2_thep_2nhip_2x30x120

Level 4, trục 24, loại 25, cột 708, thanh 634, móng 75, tường 6, cửa 56, lỗ mở 8, sàn 1, mái 4.

| Nhóm | Số phần tử |
|---|---|
| KC-COT | 78 |
| KC-CO-MONG | 78 |
| KC-COC | 552 |
| KC-KEO | 184 |
| KC-DAM-CAU-TRUC | 80 |
| KC-GIANG-MONG | 76 |
| KC-XA-GO-MAI | 44 |
| KC-XA-GO-TUONG | 38 |
| KC-GIANG-MAI | 64 |
| KC-GIANG-COT | 48 |
| KC-THANH-CHONG | 100 |
| KT-TUONG (phần) | 6 |

Level: MÓNG (ĐÁY -1.800), TẦNG 1 – NỀN ±0.000, VAI CỘT +6.500, ĐỈNH CỘT +10.500

Loại: NX I400x150x6x12 (CotThepI), NX I500x250x8x10 (CotThepI), NX I550x300x8x12 (CotThepI), NX 300x300 (CotBtct), NX 600x1000 (CotBtct), NX 650x1050 (CotBtct), NX 700x500 (CotBtct), NX I350x200x10x20 (DamThepI), NX I750x200x6x8 (DamThepI), NX I950x200x6x8 (DamThepI), NX 220x400 (DamBtct), NX C150x50x20x1,8 (XaGoC), NX C250x72x20x2,3 (XaGoC), NX Φ32 (ThanhTron), NX Ống D114x4 (Ong), NX 2L75x6 (ThepGoc), NX ĐC1 2500x3300x700 (MongDon), NX ĐC2 2500x5100x700 (MongDon), NX ĐC3 1500x2400x500 (MongDon), NX ĐC4 2400x2400x500 (MongDon), NX ĐC5 1100x1500x500 (MongDon), NX CC1 4000x4500 (CuaCuon), NX CTH1 1200x2400 (CuaThoatHiem), NX CS1 2400x1200 (CuaSo), NX LV1 2400x800 (Louver)

Tự kiểm tra:
- [ĐẠT] Trục: 24/24 trục, tên không trùng.
- [ĐẠT] Level: 4 mức, tên không trùng.
- [ĐẠT] Loại: 25 loại, mọi phần tử đều có loại.
- [ĐẠT] Mã phần tử không trùng.
- [ĐẠT] Mọi phần tử gắn với level có trong danh sách.
- [ĐẠT] Khớp mô hình 3D (IFC): 1406/1406 phần tử có trong kế hoạch Revit, cùng mã.
- [ĐẠT] Cột: 78 cột Revit / 78 cột mô hình 3D (IFC) / 78 cột kết cấu.
- [ĐẠT] Mọi cột có đỉnh cao hơn chân.
- [ĐẠT] Đầu kèo tựa lên cột biên: 44/44 đầu kèo nằm trên tiết diện cột.
- [ĐẠT] Móng: 75/75 móng.
- [ĐẠT] Cột có móng bên dưới: 78/78.
- [ĐẠT] Tường: 6 phần tường, 0 phần hỏng (biên < 4 điểm, cao ≤ 0, dày ≤ 0).
- [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô): 0 điểm vượt.
- [ĐẠT] Cửa: 56/56 cửa trên tường, 0 cửa nằm ngoài tường chủ.
- [ĐẠT] Mái phủ kín mặt bằng nhà (Y -500…60500, nền -200…60200).
- [ĐẠT] Độ dốc mái 10 % khớp mọi mặt mái.
- [ĐẠT] Các mặt mái liền nhau tại nóc / máng (cùng cao độ ở mép chung).

Ghi chú:
- Chưa dựng (như IFC): Cửa trời / mái thông gió trên nóc (chỉ có trên bản vẽ mặt bằng mái, mặt cắt).
- Chưa dựng (như IFC): Máng xối, sênô, ống thoát nước mái.
- Chưa dựng (như IFC): Cầu thang (có tờ chi tiết; mô hình 3D chỉ để lỗ sàn).
- Chưa dựng (như IFC): Ray cầu trục, vai cột (bản mã đỡ dầm cầu trục), cầu trục.
- Chưa dựng (như IFC): Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).
- Đoạn nách khung vát dựng bằng tiết diện đầu lớn, mặt trên phẳng với kèo (Revit không có family vát mặc định); tiết diện hai đầu ghi trong Comments.
- Thanh chống xà gồ (80 thanh) không dựng theo tuỳ chọn mặc định.
- Chiều mở cửa và mặt ngoài cửa cần soát lại trong Revit (Flip) theo mặt bằng kiến trúc.

## mau3_btct_18x54_van_phong

Level 4, trục 14, loại 28, cột 56, thanh 172, móng 26, tường 27, cửa 47, lỗ mở 24, sàn 2, mái 2.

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
| KT-TUONG (phần) | 27 |

Level: MÓNG (ĐÁY -1.500), TẦNG 1 – NỀN ±0.000, TẦNG 2 VĂN PHÒNG +3.600, ĐỈNH CỘT +7.200

Loại: NX 200x200 (CotBtct), NX 200x250 (CotBtct), NX 300x400 (CotBtct), NX 400x400 (CotBtct), NX 500x600 (CotBtct), NX 200x700 (DamBtct), NX 220x400 (DamBtct), NX 250x1000 (DamBtct), NX C150x50x20x1,8 (XaGoC), NX C200x50x20x2 (XaGoC), NX Φ20 (ThanhTron), NX Φ22 (ThanhTron), NX Ống D114x4 (Ong), NX M1 1500x2300x400 (MongDon), NX M2 2500x2000x400 (MongDon), NX M3 1400x1400x400 (MongDon), NX M4 1500x2300x400 (MongDon), NX M5 1400x1400x400 (MongDon), NX MB1 7200x2300x400 (MongDon), NX CC1 4000x4500 (CuaCuon), NX C2 900x2200 (CuaDi1Canh), NX C3 750x2200 (CuaDi1Canh), NX C1 1400x2400 (CuaDi2Canh), NX CTH1 1200x2400 (CuaThoatHiem), NX CS1 2400x1200 (CuaSo), NX CS2 1400x1500 (CuaSo), NX CS3 800x1500 (CuaSo), NX LV1 2400x800 (Louver)

Tự kiểm tra:
- [ĐẠT] Trục: 14/14 trục, tên không trùng.
- [ĐẠT] Level: 4 mức, tên không trùng.
- [ĐẠT] Loại: 28 loại, mọi phần tử đều có loại.
- [ĐẠT] Mã phần tử không trùng.
- [ĐẠT] Mọi phần tử gắn với level có trong danh sách.
- [ĐẠT] Khớp mô hình 3D (IFC): 306/306 phần tử có trong kế hoạch Revit, cùng mã.
- [ĐẠT] Cột: 30 cột Revit / 30 cột mô hình 3D (IFC) / 30 cột kết cấu.
- [ĐẠT] Mọi cột có đỉnh cao hơn chân.
- [ĐẠT] Đầu kèo tựa lên cột biên: 22/22 đầu kèo nằm trên tiết diện cột.
- [ĐẠT] Móng: 26/26 móng.
- [ĐẠT] Cột có móng bên dưới: 30/30.
- [ĐẠT] Tường: 27 phần tường, 0 phần hỏng (biên < 4 điểm, cao ≤ 0, dày ≤ 0).
- [ĐẠT] Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô): 0 điểm vượt.
- [ĐẠT] Cửa: 47/47 cửa trên tường, 0 cửa nằm ngoài tường chủ.
- [ĐẠT] Mái phủ kín mặt bằng nhà trong tường chắn sênô (Y 150…17850, nền -220…18220).
- [ĐẠT] Độ dốc mái 15 % khớp mọi mặt mái.
- [ĐẠT] Các mặt mái liền nhau tại nóc / máng (cùng cao độ ở mép chung).

Ghi chú:
- Sườn móng băng MB1 (450x600) chưa dựng riêng trong Revit; đế dựng như móng chữ nhật.
- Chưa dựng (như IFC): Máng xối, sênô, ống thoát nước mái.
- Chưa dựng (như IFC): Cầu thang (có tờ chi tiết; mô hình 3D chỉ để lỗ sàn).
- Chưa dựng (như IFC): Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).
- Thanh chống xà gồ (18 thanh) không dựng theo tuỳ chọn mặc định.
- Tôn bao che thể hiện bằng lớp dày 1 mm (Revit cần chiều dày lớp tối thiểu), mặt ngoài giữ đúng vị trí.
- Chiều mở cửa và mặt ngoài cửa cần soát lại trong Revit (Flip) theo mặt bằng kiến trúc.

