# BÁO CÁO KIỂM CHỨNG BỘ GIẢI NỘI LỰC KHUNG PHẲNG (mốc 6, luồng B)

Bộ giải: phương pháp phần tử hữu hạn thanh (ma trận độ cứng trực tiếp), thanh Euler–Bernoulli kể biến dạng dọc trục, bỏ qua biến dạng trượt và hiệu ứng bậc hai (P-Δ). Khớp đầu thanh xử lý bằng khử tĩnh. Nội lực dọc thanh phục hồi chính xác từ lực đầu thanh và tải phân bố tuyến tính. Mã nguồn `src/NhaXuong.Structural/NoiLuc/`.

Kiểm chứng gồm ba lớp, độc lập nhau:

1. **So với lời giải tay** (13 bài, 50 đại lượng): công thức sức bền vật liệu, bảng Kleinlogel cho khung cổng chữ nhật, phương pháp lực cho khung cổng mái dốc hai khớp, tĩnh định cho khung ba khớp. Chạy lại: `nhaxuong noiluc --kiem-chung <thu_muc>` (ghi `KIEM_CHUNG.xlsx`, `KIEM_CHUNG.md`); cũng là test `BaiMau_CoLoiGiaiTay_SaiSoRatNho`.
2. **So với chương trình PTHH khác (PyNite 3.2, mã nguồn mở)** trên chính sơ đồ tính của 3 mẫu: dựng lại mô hình từ `*_SO-DO-TINH_K*.json`, giải từng trường hợp tải, so chuyển vị nút, phản lực, nội lực hai đầu mọi thanh. Chạy lại: `python3 tools/doi_chieu_pynite.py <tep_SO-DO-TINH.json>`.
3. **Cân bằng tổng thể** mọi trường hợp tải (tổng tải + tổng phản lực) và **tổng tải đứng khớp bảng tải mốc 4** (không mất / không nhân đôi tải khi chia thanh, nắn hình học) – trang `CanBang` của từng tệp Excel và test `BaMau_CanBang_VaTongTaiDungKhopBangTai`.

## 1. Bài mẫu có lời giải tay

Các bài chỉ xét uốn lấy A = 10⁴ m² để bỏ biến dạng dọc trục như giả thiết của lời giải tay; sai số ~10⁻⁸ còn lại ở bài khung (B8–B12) chính là phần biến dạng dọc trục rất nhỏ đó. Bài B4 giải hai cách (gối di động; ngàm + khớp đầu thanh) để kiểm tra khử tĩnh khớp. B11 kiểm tra cả cách quy tải đứng theo mặt bằng lên kèo dốc.

| Bài | Mô tả |
|---|---|
| B1 | Dầm đơn giản, tải phân bố đều – L = 6 m, q = 10 kN/m |
| B2 | Dầm công xôn, lực tập trung ở đầu tự do – L = 4 m, P = 20 kN |
| B3 | Dầm hai đầu ngàm, tải phân bố đều – L = 6 m, q = 10 kN/m |
| B4 | Dầm một đầu ngàm một đầu khớp, lực giữa nhịp – L = 6 m, P = 40 kN |
| B5 | Dầm liên tục 2 nhịp bằng nhau, tải đều – 2 × 5 m, q = 12 kN/m |
| B6 | Dầm đơn giản, tải tam giác 0 → q – L = 6 m, q = 18 kN/m (cực trị trong thân thanh) |
| B7 | Thanh chịu nén dọc trục – L = 5 m, P = 100 kN, A = 0,01 m² |
| B8 | Khung cổng chữ nhật chân ngàm, lực ngang đỉnh cột – h = 6, L = 12, I_dầm = 2 I_cột, H = 30 kN (Kleinlogel) |
| B9 | Khung cổng chữ nhật chân khớp, tải đều trên dầm – q = 10 kN/m (Kleinlogel) |
| B10 | Khung cổng chữ nhật chân ngàm, tải đều trên dầm – q = 10 kN/m (Kleinlogel) |
| B11 | Khung cổng mái dốc hai khớp, tải đứng đều theo mặt bằng – L = 24, h = 8, f = 1,2 m, I_kèo = 1,5 I_cột, q = 6 kN/m (phương pháp lực) |
| B12 | Khung cổng mái dốc ba khớp, tải đứng đều theo mặt bằng – như B11, khớp ở nóc (tĩnh định) |
| B13 | Dầm đơn giản, mô men tập trung ở gối – L = 6 m, M = 30 kNm |

B11 – công thức phương pháp lực (tự lập, kiểm tra được bằng tay): với k = (I_kèo/I_cột)(h/s), φ = f/h, s chiều dài một mái kèo:
H = qL²(8 + 5φ) / [32 h (k + 3 + 3φ + φ²)], M_góc = −H·h, M_nóc = qL²/8 − H(h + f).

| Bài | Đại lượng | Công thức | Đáp án | Phần mềm | Sai số |
|---|---|---|---:|---:|---:|
| B1 | M giữa nhịp (kNm) | qL²/8 | 45,0000 | 45,0000 | 3.2E-16 |
| B1 | V tại gối trái (kN) | qL/2 | 30,0000 | 30,0000 | 2.4E-16 |
| B1 | Phản lực đứng gối phải (kN) | qL/2 | 30,0000 | 30,0000 | 2.4E-16 |
| B1 | Độ võng giữa nhịp (mm) | 5qL⁴/(384EI) | -4,0179 | -4,0179 | 4.4E-16 |
| B1 | Góc xoay gối trái (rad) | qL³/(24EI) | -2,143E-3 | -2,143E-3 | 6.1E-16 |
| B2 | M tại ngàm (kNm) | −PL | -80,0000 | -80,0000 | 1.8E-16 |
| B2 | Mô men phản lực ngàm (kNm) | PL | 80,0000 | 80,0000 | 1.8E-16 |
| B2 | Độ võng đầu tự do (mm) | PL³/(3EI) | -10,1587 | -10,1587 | 0.0E+0 |
| B2 | Góc xoay đầu tự do (rad) | PL²/(2EI) | -3,810E-3 | -3,810E-3 | 1.1E-16 |
| B3 | M tại ngàm (kNm) | −qL²/12 | -30,0000 | -30,0000 | 1.2E-16 |
| B3 | M giữa nhịp (kNm) | qL²/24 | 15,0000 | 15,0000 | 2.4E-16 |
| B3 | Độ võng giữa nhịp (mm) | qL⁴/(384EI) | -0,803571 | -0,803571 | 1.4E-16 |
| B4 | M tại ngàm (kNm) | −3PL/16 | -45,0000 | -45,0000 | 1.6E-16 |
| B4 | M dưới lực (kNm) | 5PL/32 | 37,5000 | 37,5000 | 3.8E-16 |
| B4 | Phản lực gối khớp (kN) | 5P/16 | 12,5000 | 12,5000 | 2.8E-16 |
| B4 (khớp đầu thanh) | M tại ngàm (kNm) | −3PL/16 | -45,0000 | -45,0000 | 0.0E+0 |
| B4 (khớp đầu thanh) | M dưới lực (kNm) | 5PL/32 | 37,5000 | 37,5000 | 0.0E+0 |
| B4 (khớp đầu thanh) | Phản lực gối khớp (kN) | 5P/16 | 12,5000 | 12,5000 | 0.0E+0 |
| B4 (khớp đầu thanh) | M tại đầu khớp (kNm) | 0 | 0 | 0 | 0.0E+0 |
| B5 | M tại gối giữa (kNm) | −qL²/8 | -37,5000 | -37,5000 | 0.0E+0 |
| B5 | Phản lực gối biên (kN) | 3qL/8 | 22,5000 | 22,5000 | 0.0E+0 |
| B5 | Phản lực gối giữa (kN) | 10qL/8 | 75,0000 | 75,0000 | 0.0E+0 |
| B5 | M dương lớn nhất (x = 3L/8) (kNm) | 9qL²/128 | 21,0938 | 21,0938 | 3.4E-16 |
| B6 | Phản lực gối trái (kN) | qL/6 | 18,0000 | 18,0000 | 2.0E-16 |
| B6 | Phản lực gối phải (kN) | qL/3 | 36,0000 | 36,0000 | 0.0E+0 |
| B6 | M lớn nhất tại x = L/√3 (kNm) | qL²/(9√3) | 41,5692 | 41,5692 | 3.4E-16 |
| B6 | V tại x = L/√3 (kN) | 0 | 0 | 0 | 7.1E-15 |
| B7 | Lực dọc (kN) | −P | -100,000 | -100,000 | 0.0E+0 |
| B7 | Co ngắn đỉnh cột (mm) | PL/(EA) | -0,238095 | -0,238095 | 0.0E+0 |
| B8 | |M| chân cột (kNm) | Hh/2·(3k+1)/(6k+1) | 51,4286 | 51,4286 | 7.2E-9 |
| B8 | |M| đỉnh cột (kNm) | Hh/2·3k/(6k+1) | 38,5714 | 38,5714 | 5.0E-9 |
| B8 | Phản lực ngang mỗi chân (kN) | H/2 | -15,0000 | -15,0000 | 6.3E-9 |
| B8 | Phản lực đứng chân phải (kN) | (H·h − 2M_chân)/L | 6,4286 | 6,4286 | 2.5E-9 |
| B9 | M góc khung (kNm) | −qL²/(4(2k+3)) | -72,0000 | -72,0000 | 6.7E-10 |
| B9 | M giữa dầm (kNm) | qL²/8 − M_B | 108,000 | 108,000 | 4.4E-10 |
| B9 | Lực xô ngang chân cột (kN) | M_B/h | 12,0000 | 12,0000 | 6.7E-10 |
| B10 | M góc khung (kNm) | −qL²/(6(k+2)) | -80,0000 | -80,0000 | 1.7E-9 |
| B10 | M chân cột (kNm) | qL²/(12(k+2)) | 40,0000 | 40,0000 | 6.7E-9 |
| B10 | M giữa dầm (kNm) | qL²/8 − M_B | 100,000 | 100,000 | 1.3E-9 |
| B11 | Lực xô ngang H (kN) | qL²(8+5φ)/(32h(k+3+3φ+φ²)) | 26,4407 | 26,4407 | 6.6E-10 |
| B11 | M góc khung (kNm) | −H·h | -211,526 | -211,526 | 6.6E-10 |
| B11 | M đỉnh nóc (kNm) | qL²/8 − H(h+f) | 188,745 | 188,745 | 3.7E-9 |
| B11 | Phản lực đứng mỗi chân (kN) | qL/2 | 72,0000 | 72,0000 | 4.5E-10 |
| B12 | Lực xô ngang H (kN) | qL²/(8(h+f)) | 46,9565 | 46,9565 | 2.7E-8 |
| B12 | M góc khung (kNm) | −H·h | -375,652 | -375,652 | 2.7E-8 |
| B12 | M tại khớp nóc (kNm) | 0 | 0 | 0 | 3.4E-13 |
| B12 | N trong kèo tại nóc (kN) | −H·cos α (V = 0 tại nóc) | -46,7235 | -46,7235 | 5.6E-9 |
| B13 | M tại gối trái (kNm) | −M (ngược chiều kim đồng hồ làm căng thớ trên) | -30,0000 | -30,0000 | 2.4E-16 |
| B13 | Phản lực gối phải (kN) | −M/L | -5,0000 | -5,0000 | 1.8E-16 |
| B13 | Góc xoay gối trái (rad) | ML/(3EI) | 1,429E-3 | 1,429E-3 | 3.0E-16 |

Sai số tương đối lớn nhất: 2.7E-8 (50 đại lượng, 13 bài).


**Kết luận lớp 1:** sai số tương đối lớn nhất 2,7·10⁻⁸ – trùng lời giải tay đến sai số làm tròn.

## 2. Đối chiếu PyNite trên sơ đồ tính 3 mẫu

| Khung | Kết quả |
|---|---|
| Khung trục 7 (21 nút, 20 thanh, 15 trường hợp tải) | chuyển vị 2.5e-13, phản lực 6.2e-13, nội lực đầu thanh 5.8e-13 (so với giá trị lớn nhất tương ứng: 31.35 mm, 132.86 kN, 143.67 kN·m). |
| Khung trục 9 (44 nút, 45 thanh, 20 trường hợp tải) | chuyển vị 1.5e-12, phản lực 9.9e-13, nội lực đầu thanh 1.1e-12 (so với giá trị lớn nhất tương ứng: 44.66 mm, 188.92 kN, 298.68 kN·m). |
| Khung trục 2 (27 nút, 27 thanh, 15 trường hợp tải) | chuyển vị 2.0e-12, phản lực 2.6e-12, nội lực đầu thanh 1.7e-12 (so với giá trị lớn nhất tương ứng: 14.30 mm, 146.40 kN, 239.65 kN·m). |
| Khung trục 7 (15 nút, 14 thanh, 15 trường hợp tải) | chuyển vị 2.2e-12, phản lực 3.9e-12, nội lực đầu thanh 2.0e-12 (so với giá trị lớn nhất tương ứng: 14.92 mm, 102.85 kN, 253.38 kN·m). |

Chi tiết từng trường hợp tải trong `*_SO-DO-TINH_K*_PYNITE.md`. **Kết luận lớp 2:** hai chương trình độc lập cho cùng kết quả đến 10⁻¹² (sai số máy) trên cả khung thép có nách, khung 2 nhịp có cửa trời (đố chân khớp), khung BTCT kèo gác khớp và khung có sàn văn phòng.

## 3. Cân bằng và khớp bảng tải

Mọi trường hợp tải của 4 khung: dư cân bằng ≤ 4·10⁻⁹ kN (kNm). Tổng tải đứng của sơ đồ tính bằng tổng tải đứng bảng tải mốc 4 đến 10⁻⁶ kN (test tự động).

## Giới hạn của kiểm chứng

- Bộ giải là tuyến tính bậc nhất: chưa xét P-Δ, độ mảnh, độ cứng giảm của BTCT do nứt – để mốc 8.
- Kiểm chứng xác nhận **bộ giải đúng với sơ đồ tính đã dựng**. Sơ đồ tính (liên kết, tiết diện sơ bộ, cột tính từ ±0.000, nách mô hình bậc) là giả thiết – kỹ sư cần soát trang `ThongSo` và `Thanh` của từng tệp Excel.
