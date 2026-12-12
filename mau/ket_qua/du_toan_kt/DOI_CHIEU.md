# Mốc 5 luồng B – Kiểm tra dự toán sơ bộ phần kiến trúc

> **Dữ liệu giá và định mức là GIẢ LẬP / ƯỚC TÍNH.** Bảng giá: `mau/dinh_muc/bang_gia_chung_gia_lap.csv` (mốc 2, giả lập) +
> `mau/dinh_muc/bao_gia_bo_sung_gia_lap.csv` (mốc 5, giả lập). Đơn giá nhân công, ca máy: `don_gia_nhan_cong_may.csv` (giả lập).
> Hao phí định mức phần lớn "ước tính – cần đối chiếu" (mốc 3). Số tiền dưới đây chỉ để kiểm tra phần mềm tính đúng, **không dùng làm giá trị dự toán**.

## 1. Đối chiếu với dự toán G8 thật

Thư mục Ngữ cảnh của dự án **không có tệp dự toán G8 thật** (đã kiểm tra lại ở mốc 5). Chỉ có `mau/dinh_muc/du_toan_g8_gia_lap.csv`
(giả lập ở mốc 3, không dựng từ mô hình nào), nên chỉ so được **mã hiệu** cho các công việc cùng loại, không so được khối lượng:

| Công việc | Mã trong G8 giả lập | Mã phần mềm gán (mẫu 1 / mẫu 3) | Ghi chú |
|---|---|---|---|
| Lợp mái tôn | AK.12221 | AK.12221 | khớp |
| Xây tường gạch đặc ≤30 cm, mác 75 | AE.22214 | AE.22214 (mẫu 3) | khớp; mẫu 1 xây gạch rỗng → TT.XAY.GACHRONG (tạm tính, gợi ý AE.22214) |
| Trát tường trong 1,5 cm, mác 75 | AK.21224 (và AK.21223 – tệp tự mâu thuẫn) | AK.21224 | khớp mã đúng; phần mềm báo tệp G8 dùng 2 mã |
| Lắp dựng vách tôn | AK.12221 | TT.VACHTON → gợi ý AK.12221 | CẦN CHỌN: định mức không có mã vách riêng |
| Ốp gạch tường | AK.31110 | AK.31110 (mẫu 3, WC) | khớp (mốc 5 thêm AK.31110 vào bảng tra) |
| Cửa cuốn | TT | TT.CUA.CUON | khớp (tạm tính theo báo giá) |

`nhaxuong dinhmuc doichieu mau/dinh_muc/du_toan_g8_gia_lap.csv` sau mốc 5: 19/22 cùng mã (trước: 18), 0 mã G8 chưa có trong bảng tra (trước: 1),
2 KHÁC MÃ đúng là 2 lỗi cài sẵn (`mau/dinh_muc/ket_qua/doi_chieu_g8_gia_lap.txt`).

**Việc cần làm:** gửi 1 dự toán G8 thật của một nhà xưởng tương tự (Excel xuất từ G8) để: chạy `dinhmuc doichieu --hoc` (học mã của công ty),
so khối lượng từng hạng mục với cùng mô hình nhập lại vào phần mềm, và so đơn giá khi có công bố giá thật.

## 2. Kiểm tra khối lượng bằng tính tay

Các dòng sau được tính tay từ số liệu trên bản vẽ (mốc 2–4) và đã viết thành test tự động (`tests/NhaXuong.DuToan.MoHinh.Tests`).

### Mẫu 1 – thép 1 nhịp 24 × 72 m

| Dòng | Tính tay | Phần mềm |
|---|---|---|
| Xây gạch rỗng 200, mặt trục A | 72,40 × 1,50 = 108,60 m²; trừ lỗ cửa trong dải 0–1,5 m: CT1 4,0 × 1,5 = 6,00 và 3 CTH1 (thoát hiểm n = ⌈72/30⌉ = 3 mỗi mặt) × 1,2 × 1,5 = 5,40 → 11,40; CS1 bậu +1,5 không cắt phần xây → 97,20 m² × 0,2 = **19,44 m³** | 19,44 ✔ |
| Tổng xây | A 19,44 + B 19,44 + hồi 1: (24 × 1,5 − CC1 4 × 1,5) × 0,2 = 6,00 + hồi 13: 6,00 + vách trục 11: (24 × 3 − CT2 3 × 2,8 − 2 cột 0,6 × 3) × 0,2 = 12,00 → **62,88 m³** | 62,88 ✔ |
| Trát ngoài | 97,2 × 2 + 30 × 2 = **254,40 m²** | 254,40 ✔ |
| Trát trong | 254,40 + vách 60 × 2 mặt = **374,40 m²** | 374,40 ✔ |
| Bê tông nền B20 dày 200 | (72,40 − 0,40) × (24,40 − 0,40) = 1728 m² × 0,20 = **345,60 m³** | 345,60 ✔ |
| Cốt thép nền D10a200 1 lớp | 2 phương × 5 thanh/m × 0,617 kg/m × 1,05 = 6,479 kg/m² × 1728 = **11,195 tấn** | 11,1948 ✔ |
| Lợp mái tôn 0,47 | mép mái 25,00 × 72,80 = 1820 m² ; cosα (i = 10 %) = 0,99504 → 1829,08; trừ lấy sáng 95 / 0,99504 = 95,47 → **1733,60 m² = 17,336 (100m2)** | 17,336 ✔ |
| Úp nóc | 1 nóc × 72,80 = **72,80 m** | 72,80 ✔ |
| Máng xối | 2 máng × 72,80 = **145,60 m** | 145,60 ✔ |
| Ống D114 | 10 ống × (8,13 + 0,15 + 0,5) = **87,81 m = 0,878 (100m)** | 0,8781 ✔ |
| Cửa | CC1 3 × 4 × 4,5 = 54; CS1 16 × 2,4 × 1,2 = 46,08; CT1 16; CT2 8,4; CTH1 6 × 1,2 × 2,4 = 17,28; LV1 6 × 2,4 × 0,8 = 11,52 → khớp bảng thống kê cửa | ✔ (test so tổng với thống kê cửa cho cả 3 mẫu) |

### Mẫu 3 – BTCT 18 × 54 m + văn phòng 2 tầng

| Dòng | Tính tay | Phần mềm |
|---|---|---|
| Tường sênô 220 cao 900 | 2 bên × 54,84 × 0,90 × 0,22 = 2 × 10,858 m³ | 10,8583 × 2 ✔ |
| Bê tông nền | (54,44 − 0,44) × (18,44 − 0,44) = 972 m² × 0,2 = **194,40 m³** | 194,40 ✔ |
| Ốp WC cao 1,8 | 4 phòng × (chu vi 16,0 × 1,8 − cửa 0,75 × 1,8) = 4 × 27,45 = **109,80 m²** | 109,80 ✔ |
| Lát gạch văn phòng | Σ diện tích thông thuỷ 14 phòng (đúng bảng diện tích trên tờ MB văn phòng) = **382,60 m²** | 382,60 ✔ |

### Đơn giá (mẫu 1, dòng trát ngoài AK.21124)

NC = 0,20 công × 310.000 = 62.000 đ/m²; M = 0,003 ca × 320.000 = 960 đ/m²; VL = 0,017 m³ vữa M75 phân tích ra xi măng, cát theo cấp phối
× giá bảng giá giả lập = 12.817 đ/m². Thành tiền VL = 254,40 × 12.817 = 3.260.645 đ ✔ (test `DonGia_VatLieuNhanCongMay_TuHaoPhi`).

## 3. Kết quả 3 mẫu (giá giả lập)

| Mẫu | Dòng công việc | Đã gán chắc | CẦN CHỌN (tạm tính) | THIẾU MÃ | Dòng THIẾU GIÁ | T (trực tiếp) | Tổng (gồm GTGT, nhà tạm) | Đ/m² nền |
|---|---|---|---|---|---|---|---|---|
| 1. Thép 24 × 72 | 27 | 10 | 17 | 0 | 2 (dây thép buộc, tấm alu) | 2,20 tỷ | 2,81 tỷ | ≈ 1,62 tr |
| 2. Thép 2 × 30 × 120 | 26 | 10 | 16 | 0 | 1 (dây thép buộc) | 9,05 tỷ | 11,54 tỷ | ≈ 1,60 tr |
| 3. BTCT 18 × 54 + VP | 34 | 16 | 18 | 0 | 1 (dây thép buộc) | 1,91 tỷ | 2,43 tỷ | ≈ 2,50 tr |

Dòng CẦN CHỌN chủ yếu là công việc **định mức không có mã riêng** (cửa theo báo giá, vách tôn/panel, phụ kiện mái, máng xối, cách nhiệt,
nilon, cấp phối đá dăm nền, tăng cứng nền): phần mềm vẫn tính tiền bằng hao phí tạm tính và đánh dấu để kỹ sư chọn mã vận dụng.
Hạng mục nền chiếm 36–48 % chi phí trực tiếp vì nền nhà xưởng (BT 200 + thép + CPĐD + cát) được tính trong phần kiến trúc theo yêu cầu mốc 5.
