# BÁO CÁO KIỂM CHỨNG – THIẾT KẾ KẾT CẤU THÉP (mốc 7, luồng A)

> **KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ.** Kỹ sư có chứng chỉ hành nghề kiểm tra số liệu, sơ đồ tính, nội lực và toàn bộ kết quả, chịu trách nhiệm và ký trước khi phát hành.

## 1. Cách kiểm chứng

- `nhaxuong thietke` xuất `<ten>_KIEM-CHUNG-THEP.json`: kích thước tiết diện, chiều dài, điểm giằng, nội lực N, M, V của mọi tổ hợp nguy hiểm tại mọi điểm của **cấu kiện quyết định** mỗi nhóm (và cấu kiện có hệ số bền / ổn định lớn nhất nếu khác), số liệu bánh xe dầm cầu trục, cùng giá trị phần mềm của từng điều kiện.
- `tools/kiem_chung_thep.py` **tính lại từ đầu bằng Python, viết độc lập theo công thức TCVN 5575** (không gọi mã C#): đặc trưng tiết diện (Ix theo định lý trục song song – khác cách viết của phần mềm), σ, τ, σtđ, μ cột khung, λ và [λ] = 180 − 60α, φ, **φe bằng phương pháp Ježek cài riêng** (thớ mịn hơn 10 + 60 lớp, quét độ cong bằng numpy, hiệu chỉnh độ cong ban đầu để φe(m = 0) = φ) trên **đúng tiết diện thực** – trong khi phần mềm tra bảng φe(λ̄, m, Af/Aw) nội suy; c, φy, φb, ổn định cục bộ cánh / bụng, ổn định ô bụng có sườn; dầm cầu trục: tự dò đoàn bánh xe trên đường ảnh hưởng, σ, τ, σloc, φb, độ võng bằng chồng nghiệm đường đàn hồi.
- Ngưỡng: 1 % cho công thức trực tiếp, 3 % cho ổn định trong mặt phẳng (bảng nội suy so với Ježek trực tiếp), 2 % cho độ võng dầm cầu trục.
- Tái lập: `nhaxuong thietke mau/<mau>.json --xuat <thu_muc>` rồi `python3 tools/kiem_chung_thep.py <thu_muc>/<mau>_KIEM-CHUNG-THEP.json --md bao_cao.md`.

## 2. Kết quả tổng hợp

| Nội dung | Kết quả |
|---|---|
| Số đại lượng so sánh (mẫu 1 + mẫu 2) | 145 (+ chiều dài tính toán lx cột khung) |
| Số đại lượng lệch ngoài ngưỡng | **0** |
| Sai lệch lớn nhất – công thức trực tiếp (σ, τ, σtđ, λ, φb, c, cục bộ, dầm cầu trục) | 0.11 % |
| Sai lệch lớn nhất – ổn định trong mặt phẳng (φe bảng nội suy so với Ježek trực tiếp) | 1.48 % |
| Cấu kiện đã tính tay | cột biên (2 khung mỗi mẫu), cột giữa (mẫu 2), kèo (2 khung mỗi mẫu), cột hồi, dầm cầu trục |

Quá trình kiểm chứng đã phát hiện và sửa 3 lỗi của phần mềm trước khi chốt:
1. φe khi m lớn (m > 20, cột hồi chịu gió): ngoại suy cũ lệch 5–6 % về phía **không an toàn** → mở rộng bảng tới m = 100 và nội suy theo 1/φe; nay lệch ≤ 1.5 %.
2. Dầm cầu trục: khoảng cách bánh xe K, B đã ở đơn vị m nhưng bị chia 1000 lần nữa (hai bánh gần như trùng nhau, thiên an toàn nhưng sai) → sửa.
3. Độ võng dầm cầu trục: công thức gần đúng M·L²/(10EI) lệch 2–16 % → thay bằng chồng nghiệm đường đàn hồi dò vị trí đoàn bánh; nay khớp 0,00 %.

## 3. Móng

Móng (móng đơn, móng cọc) do **luồng B** thiết kế (`nhaxuong thietke-btct`, PR 12) và đã tính tay độc lập móng M1 mẫu 3 và một móng cọc (báo cáo `mau/ket_qua/thiet_ke_btct/BAO_CAO_KIEM_CHUNG_BTCT.md` trong PR 12). Với khung thép, chạy `thietke` trước để có tiết diện đã chọn (`<ten>_DA-CHON.json`), rồi `thietke-btct` trên tệp đó để thiết kế móng theo phản lực của khung đã chọn.

## 4. Đối chiếu thuyết minh xưởng thật

Ngữ cảnh dự án **không có** thuyết minh tính toán xưởng thật nào (chỉ có một ảnh chụp màn hình), nên chưa đối chiếu được. Khi có một bộ thuyết minh thật (khung thép tiền chế, cùng tiêu chuẩn), nhập lại số liệu hình học + tải vào tệp mô hình, chạy `thietke --chi-kiem-tra` với đúng tiết diện của bộ thuyết minh đó và so từng hệ số.

## 5. Giới hạn đã biết (kỹ sư cần lưu ý)

- φe lấy theo phương pháp Ježek (cơ sở lý thuyết của bảng φe trong TCVN 5575) thay vì tra bảng mef = η·m của tiêu chuẩn; kỹ sư đối chiếu bảng khi duyệt.
- ψ khi tính φb: cột lấy trường hợp tải phân bố cánh trên (1,6 + 0,08α), kèo lấy trường hợp có ≥ 2 điểm giằng (2,25 + 0,07α), dầm cầu trục tải tập trung cánh trên (1,75 + 0,09α).
- Chưa tính: liên kết, chân cột, mỏi dầm cầu trục, tiết diện hữu hiệu xà gồ thành mỏng, P-Δ, giằng theo hệ không gian (đang tính gần đúng).

## 6. Chi tiết từng cấu kiện

### Mẫu `mau1_thep_1nhip_24x72`



#### Cột biên – khung K-1, C-A

- Tiết diện thân I400x250x6x12: A = 8256 mm², Ix = 2.5247e+08 mm⁴, Iy = 3.1257e+07 mm⁴, Wx = 1262333 mm³, ix = 174.9, iy = 61.5 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1
- μ cột khung: n = Σ(Is/ls)/(Ic/lc) = 0.320 → μ = 1.383, lx = 11056 mm (phần mềm 11056 mm)
- λx = 11056/174.9 = 63.2 (λ̄ = 2.092, φx = 0.812); λy = 5250/61.5 = 85.3 (λ̄ = 2.824, φy = 0.594); [λ] = 150.0
- Chiều dài tính toán lx: tay 11056 mm, phần mềm 11056 mm → KHỚP

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 77.807 | 230.000 | 77.807 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 17.080 | 133.400 | 17.080 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 76.266 | 264.500 | 76.266 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 63.225 | 150.000 | 63.225 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 85.324 | 150.000 | 85.324 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 73.768 | 230.000 | 74.392 | 230.000 | 0.84 % | KHỚP |
| Ổn định ngoài mặt phẳng | 64.995 | 230.000 | 64.995 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 82.378 | 230.000 | 82.378 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 10.167 | 19.410 | 10.167 | 19.410 | 0.00 % | KHỚP |
| Bản bụng hw/tw | 62.667 | 66.123 | 62.667 | 66.123 | 0.00 % | KHỚP |

#### Cột biên – khung K-3, C-A

- Tiết diện thân I400x250x6x12: A = 8256 mm², Ix = 2.5247e+08 mm⁴, Iy = 3.1257e+07 mm⁴, Wx = 1262333 mm³, ix = 174.9, iy = 61.5 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1
- μ cột khung: n = Σ(Is/ls)/(Ic/lc) = 0.320 → μ = 1.383, lx = 11056 mm (phần mềm 11056 mm)
- λx = 11056/174.9 = 63.2 (λ̄ = 2.092, φx = 0.812); λy = 5250/61.5 = 85.3 (λ̄ = 2.824, φy = 0.594); [λ] = 150.0
- Chiều dài tính toán lx: tay 11056 mm, phần mềm 11056 mm → KHỚP

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 217.935 | 230.000 | 217.935 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 36.084 | 133.400 | 36.084 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 206.657 | 264.500 | 206.657 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 63.225 | 150.000 | 63.225 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 85.324 | 150.000 | 85.324 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 197.628 | 230.000 | 199.076 | 230.000 | 0.73 % | KHỚP |
| Ổn định ngoài mặt phẳng | 185.033 | 230.000 | 185.033 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 211.476 | 230.000 | 211.476 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 10.167 | 19.410 | 10.167 | 19.410 | 0.00 % | KHỚP |
| Bản bụng hw/tw | 62.667 | 66.123 | 62.667 | 66.123 | 0.00 % | KHỚP |

#### Kèo (xà ngang) – khung K-1, K-A-B

- Tiết diện thân I550x150x5x8: A = 5070 mm², Ix = 2.3972e+08 mm⁴, Iy = 4.5056e+06 mm⁴, Wx = 871703 mm³, ix = 217.4, iy = 29.8 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1; nách I800x150x5x8
- λx = 23718/217.4 = 109.1 (λ̄ = 3.610, φx = 0.522); λy = 2400/29.8 = 80.5 (λ̄ = 2.664, φy = 0.624); [λ] = 150.0

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 33.702 | 230.000 | 33.702 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 7.210 | 133.400 | 7.210 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 33.190 | 264.500 | 33.190 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 109.075 | 150.000 | 109.075 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 80.508 | 150.000 | 80.508 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 31.100 | 230.000 | 30.930 | 230.000 | 0.55 % | KHỚP |
| Ổn định ngoài mặt phẳng | 34.805 | 230.000 | 34.804 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 29.044 | 230.000 | 29.044 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 9.062 | 15.108 | 9.062 | 15.108 | 0.00 % | KHỚP |
| Bản bụng λ̄w (cấu tạo) | 5.189 | 5.500 | 5.189 | 5.500 | 0.00 % | KHỚP |
| Ổn định ô bản bụng (có sườn) | 0.158 | 1.000 | 0.158 | 1.000 | 0.00 % | KHỚP |

#### Kèo (xà ngang) – khung K-3, K-A-B

- Tiết diện thân I550x150x5x8: A = 5070 mm², Ix = 2.3972e+08 mm⁴, Iy = 4.5056e+06 mm⁴, Wx = 871703 mm³, ix = 217.4, iy = 29.8 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1; nách I800x150x5x8
- λx = 23718/217.4 = 109.1 (λ̄ = 3.610, φx = 0.522); λy = 2400/29.8 = 80.5 (λ̄ = 2.664, φy = 0.624); [λ] = 150.0

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 190.281 | 230.000 | 190.281 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 20.944 | 133.400 | 20.944 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 187.651 | 264.500 | 187.651 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 109.075 | 150.000 | 109.075 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 80.508 | 150.000 | 80.508 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 97.969 | 230.000 | 97.201 | 230.000 | 0.79 % | KHỚP |
| Ổn định ngoài mặt phẳng | 98.523 | 230.000 | 98.523 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 142.151 | 230.000 | 142.151 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 9.062 | 15.108 | 9.062 | 15.108 | 0.00 % | KHỚP |
| Bản bụng λ̄w (cấu tạo) | 5.189 | 5.500 | 5.189 | 5.500 | 0.00 % | KHỚP |
| Ổn định ô bản bụng (có sườn) | 0.785 | 1.000 | 0.785 | 1.000 | 0.00 % | KHỚP |

#### Cột hồi – khung K-1, CH-12

- Tiết diện thân I300x150x6x8: A = 4104 mm², Ix = 6.2624e+07 mm⁴, Iy = 4.5051e+06 mm⁴, Wx = 417496 mm³, ix = 123.5, iy = 33.1 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1
- λx = 9174/123.5 = 74.3 (λ̄ = 2.458, φx = 0.749); λy = 3174/33.1 = 95.8 (λ̄ = 3.170, φy = 0.532); [λ] = 150.0

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 200.990 | 230.000 | 200.990 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 0.000 | 133.400 | 0.000 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 190.632 | 264.500 | 190.632 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 74.263 | 150.000 | 74.263 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 95.787 | 150.000 | 95.787 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 179.895 | 230.000 | 179.939 | 230.000 | 0.02 % | KHỚP |
| Ổn định ngoài mặt phẳng | 213.340 | 230.000 | 213.340 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 210.748 | 230.000 | 210.748 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 9.000 | 20.457 | 9.000 | 20.457 | 0.00 % | KHỚP |
| Bản bụng hw/tw | 47.333 | 69.498 | 47.333 | 69.498 | 0.00 % | KHỚP |

#### Dầm cầu trục nhịp 1 (Q = 5 T)

- Dầm cầu trục I350x200x8x12: L = 6 m, bánh xe [0, 3.5], Pmax = 64.29 kN; ΣM(P = 1) = 1.505, ΣR = 1.417

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp (cánh trên) | 168.774 | 230.000 | 168.774 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp (gối) | 45.064 | 133.400 | 45.056 | 133.400 | 0.02 % | KHỚP |
| Ứng suất cục bộ dưới bánh xe | 214.725 | 230.000 | 214.725 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể (không có dàn hãm) | 193.745 | 230.000 | 193.745 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 8.000 | 15.108 | 8.000 | 15.108 | 0.00 % | KHỚP |
| Bản bụng λ̄w (có ứng suất cục bộ) | 1.349 | 2.500 | 1.349 | 2.500 | 0.00 % | KHỚP |
| Độ võng (1 cầu trục, tiêu chuẩn) | 10.527 | 12.000 | 10.528 | 12.000 | 0.00 % | KHỚP |

**Kết luận: mọi giá trị khớp trong ngưỡng.**

### Mẫu `mau2_thep_2nhip_2x30x120`



#### Cột biên – khung K-1, C-A

- Tiết diện thân I550x300x8x12: A = 11408 mm², Ix = 6.1811e+08 mm⁴, Iy = 5.4022e+07 mm⁴, Wx = 2247661 mm³, ix = 232.8, iy = 68.8 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1
- μ cột khung: n = Σ(Is/ls)/(Ic/lc) = 0.359 → μ = 1.357, lx = 14112 mm (phần mềm 14112 mm)
- λx = 14112/232.8 = 60.6 (λ̄ = 2.006, φx = 0.825); λy = 6750/68.8 = 98.1 (λ̄ = 3.246, φy = 0.519); [λ] = 150.0
- Chiều dài tính toán lx: tay 14112 mm, phần mềm 14112 mm → KHỚP

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 74.599 | 230.000 | 74.599 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 12.167 | 133.400 | 12.167 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 72.919 | 264.500 | 72.919 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 60.624 | 150.000 | 60.624 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 98.089 | 150.000 | 98.089 | 150.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 83.712 | 230.000 | 83.712 | 230.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 74.423 | 230.000 | 74.063 | 230.000 | 0.49 % | KHỚP |
| Ổn định ngoài mặt phẳng | 71.842 | 230.000 | 71.842 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 12.167 | 20.687 | 12.167 | 20.687 | 0.00 % | KHỚP |
| Bản bụng hw/tw | 65.750 | 69.498 | 65.750 | 69.498 | 0.00 % | KHỚP |

#### Cột biên – khung K-3, C-A

- Tiết diện thân I550x300x8x12: A = 11408 mm², Ix = 6.1811e+08 mm⁴, Iy = 5.4022e+07 mm⁴, Wx = 2247661 mm³, ix = 232.8, iy = 68.8 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1
- μ cột khung: n = Σ(Is/ls)/(Ic/lc) = 0.359 → μ = 1.357, lx = 14112 mm (phần mềm 14112 mm)
- λx = 14112/232.8 = 60.6 (λ̄ = 2.006, φx = 0.825); λy = 6750/68.8 = 98.1 (λ̄ = 3.246, φy = 0.519); [λ] = 150.0
- Chiều dài tính toán lx: tay 14112 mm, phần mềm 14112 mm → KHỚP

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 189.789 | 230.000 | 189.789 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 23.624 | 133.400 | 23.624 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 184.516 | 264.500 | 184.516 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 60.624 | 150.000 | 60.624 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 98.089 | 150.000 | 98.089 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 169.398 | 230.000 | 168.952 | 230.000 | 0.26 % | KHỚP |
| Ổn định ngoài mặt phẳng | 149.534 | 230.000 | 149.534 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 209.350 | 230.000 | 209.350 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 12.167 | 20.687 | 12.167 | 20.687 | 0.00 % | KHỚP |
| Bản bụng hw/tw | 65.750 | 69.498 | 65.750 | 69.498 | 0.00 % | KHỚP |

#### Cột giữa – khung K-3, C-B

- Tiết diện thân I500x250x8x10: A = 8840 mm², Ix = 3.7389e+08 mm⁴, Iy = 2.6062e+07 mm⁴, Wx = 1495579 mm³, ix = 205.7, iy = 54.3 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1
- μ cột khung: n = Σ(Is/ls)/(Ic/lc) = 1.185 → μ = 1.148, lx = 11904 mm (phần mềm 11904 mm)
- λx = 11904/205.7 = 57.9 (λ̄ = 1.916, φx = 0.839); λy = 6750/54.3 = 124.3 (λ̄ = 4.114, φy = 0.386); [λ] = 145.7
- Chiều dài tính toán lx: tay 11904 mm, phần mềm 11904 mm → KHỚP

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 160.684 | 230.000 | 160.684 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 14.087 | 133.400 | 14.087 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 155.235 | 264.500 | 155.235 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 57.881 | 145.740 | 57.881 | 145.740 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 124.315 | 145.740 | 124.315 | 145.740 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 153.858 | 230.000 | 153.217 | 230.000 | 0.42 % | KHỚP |
| Ổn định ngoài mặt phẳng | 186.211 | 230.000 | 186.211 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 215.898 | 230.000 | 215.898 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 12.100 | 22.965 | 12.100 | 22.965 | 0.00 % | KHỚP |
| Bản bụng hw/tw | 60.000 | 69.498 | 60.000 | 69.498 | 0.00 % | KHỚP |

#### Kèo (xà ngang) – khung K-1, K-A-B

- Tiết diện thân I750x200x6x8: A = 7604 mm², Ix = 6.3819e+08 mm⁴, Iy = 1.0680e+07 mm⁴, Wx = 1701845 mm³, ix = 289.7, iy = 37.5 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1; nách I950x200x6x8
- λx = 29873/289.7 = 103.1 (λ̄ = 3.413, φx = 0.560); λy = 3000/37.5 = 80.0 (λ̄ = 2.649, φy = 0.626); [λ] = 150.0

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 38.095 | 230.000 | 38.095 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 6.565 | 133.400 | 6.565 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 37.607 | 264.500 | 37.607 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 103.116 | 150.000 | 103.116 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 80.050 | 150.000 | 80.050 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 27.335 | 230.000 | 26.991 | 230.000 | 1.27 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 26.324 | 230.000 | 26.324 | 230.000 | 0.00 % | KHỚP |
| Ổn định ngoài mặt phẳng | 30.809 | 230.000 | 30.809 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 12.125 | 15.108 | 12.125 | 15.108 | 0.00 % | KHỚP |
| Bản bụng λ̄w (cấu tạo) | 5.152 | 5.500 | 5.152 | 5.500 | 0.00 % | KHỚP |
| Ổn định ô bản bụng (có sườn) | 0.167 | 1.000 | 0.167 | 1.000 | 0.00 % | KHỚP |

#### Kèo (xà ngang) – khung K-3, K-A-B

- Tiết diện thân I750x200x6x8: A = 7604 mm², Ix = 6.3819e+08 mm⁴, Iy = 1.0680e+07 mm⁴, Wx = 1701845 mm³, ix = 289.7, iy = 37.5 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1; nách I950x200x6x8
- λx = 29873/289.7 = 103.1 (λ̄ = 3.413, φx = 0.560); λy = 3000/37.5 = 80.0 (λ̄ = 2.649, φy = 0.626); [λ] = 150.0

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 207.881 | 230.000 | 207.881 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 17.323 | 133.400 | 17.323 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 205.139 | 264.500 | 205.139 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 103.116 | 150.000 | 103.116 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 80.050 | 150.000 | 80.050 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 94.525 | 230.000 | 93.145 | 230.000 | 1.48 % | KHỚP |
| Ổn định ngoài mặt phẳng | 97.934 | 230.000 | 97.934 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 138.799 | 230.000 | 138.799 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 12.125 | 15.108 | 12.125 | 15.108 | 0.00 % | KHỚP |
| Bản bụng λ̄w (cấu tạo) | 5.152 | 5.500 | 5.152 | 5.500 | 0.00 % | KHỚP |
| Ổn định ô bản bụng (có sườn) | 0.822 | 1.000 | 0.822 | 1.000 | 0.00 % | KHỚP |

#### Cột hồi – khung K-1, CH-7,5

- Tiết diện thân I400x150x6x12: A = 5856 mm², Ix = 1.6211e+08 mm⁴, Iy = 6.7568e+06 mm⁴, Wx = 810557 mm³, ix = 166.4, iy = 34.0 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1
- λx = 11123/166.4 = 66.9 (λ̄ = 2.212, φx = 0.792); λy = 3000/34.0 = 88.3 (λ̄ = 2.923, φy = 0.576); [λ] = 150.0

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 176.601 | 230.000 | 176.601 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 0.000 | 133.400 | 0.000 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 166.440 | 264.500 | 166.440 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 66.853 | 150.000 | 66.853 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 88.319 | 150.000 | 88.319 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 159.120 | 230.000 | 159.924 | 230.000 | 0.50 % | KHỚP |
| Ổn định ngoài mặt phẳng | 184.273 | 230.000 | 184.273 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 183.842 | 230.000 | 183.842 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 6.000 | 19.710 | 6.000 | 19.710 | 0.00 % | KHỚP |
| Bản bụng hw/tw | 62.667 | 67.171 | 62.667 | 67.171 | 0.00 % | KHỚP |

#### Cột hồi – khung K-21, CH-15

- Tiết diện thân I400x150x6x12: A = 5856 mm², Ix = 1.6211e+08 mm⁴, Iy = 6.7568e+06 mm⁴, Wx = 810557 mm³, ix = 166.4, iy = 34.0 mm; f = 230 MPa, fv = 133.4 MPa, γc = 1
- λx = 11873/166.4 = 71.4 (λ̄ = 2.362, φx = 0.767); λy = 3000/34.0 = 88.3 (λ̄ = 2.923, φy = 0.576); [λ] = 150.0

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp | 202.552 | 230.000 | 202.552 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp | 0.000 | 133.400 | 0.000 | 133.400 | 0.00 % | KHỚP |
| Ứng suất tương đương (mép bụng) | 190.758 | 264.500 | 190.758 | 264.500 | 0.00 % | KHỚP |
| Độ mảnh trong mặt phẳng λx | 71.361 | 150.000 | 71.361 | 150.000 | 0.00 % | KHỚP |
| Độ mảnh ngoài mặt phẳng λy | 88.319 | 150.000 | 88.319 | 150.000 | 0.00 % | KHỚP |
| Ổn định trong mặt phẳng (nén – uốn) | 182.473 | 230.000 | 183.453 | 230.000 | 0.53 % | KHỚP |
| Ổn định ngoài mặt phẳng | 208.058 | 230.000 | 208.058 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể khi uốn (φb) | 211.316 | 230.000 | 211.316 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 6.000 | 19.710 | 6.000 | 19.710 | 0.00 % | KHỚP |
| Bản bụng hw/tw | 62.667 | 67.171 | 62.667 | 67.171 | 0.00 % | KHỚP |

#### Dầm cầu trục nhịp 1 (Q = 10 T)

- Dầm cầu trục I350x200x10x20: L = 6 m, bánh xe [0, 4.4], Pmax = 118.95 kN; ΣM(P = 1) = 1.500, ΣR = 1.267

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp (cánh trên) | 202.445 | 230.000 | 202.445 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp (gối) | 59.864 | 133.400 | 59.796 | 133.400 | 0.11 % | KHỚP |
| Ứng suất cục bộ dưới bánh xe | 205.431 | 230.000 | 205.431 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể (không có dàn hãm) | 206.752 | 230.000 | 206.752 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 4.750 | 15.108 | 4.750 | 15.108 | 0.00 % | KHỚP |
| Bản bụng λ̄w (có ứng suất cục bộ) | 1.026 | 2.500 | 1.026 | 2.500 | 0.00 % | KHỚP |
| Độ võng (1 cầu trục, tiêu chuẩn) | 10.902 | 12.000 | 10.902 | 12.000 | 0.00 % | KHỚP |

#### Dầm cầu trục nhịp 2 (Q = 10 T)

- Dầm cầu trục I350x200x10x20: L = 6 m, bánh xe [0, 4.4], Pmax = 118.95 kN; ΣM(P = 1) = 1.500, ΣR = 1.267

| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |
|---|---|---|---|---|---|---|
| Ứng suất pháp (cánh trên) | 202.445 | 230.000 | 202.445 | 230.000 | 0.00 % | KHỚP |
| Ứng suất tiếp (gối) | 59.864 | 133.400 | 59.796 | 133.400 | 0.11 % | KHỚP |
| Ứng suất cục bộ dưới bánh xe | 205.431 | 230.000 | 205.431 | 230.000 | 0.00 % | KHỚP |
| Ổn định tổng thể (không có dàn hãm) | 206.752 | 230.000 | 206.752 | 230.000 | 0.00 % | KHỚP |
| Bản cánh b0/tf | 4.750 | 15.108 | 4.750 | 15.108 | 0.00 % | KHỚP |
| Bản bụng λ̄w (có ứng suất cục bộ) | 1.026 | 2.500 | 1.026 | 2.500 | 0.00 % | KHỚP |
| Độ võng (1 cầu trục, tiêu chuẩn) | 10.902 | 12.000 | 10.902 | 12.000 | 0.00 % | KHỚP |

**Kết luận: mọi giá trị khớp trong ngưỡng.**
