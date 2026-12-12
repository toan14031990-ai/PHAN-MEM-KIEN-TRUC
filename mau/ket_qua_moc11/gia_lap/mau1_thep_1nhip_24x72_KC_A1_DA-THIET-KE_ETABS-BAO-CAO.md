# Báo cáo chạy ETABS qua API – mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE

Ngày 12/12/2026. Lệnh `nhaxuong etabs-run` (mốc 11). **ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0**.

Mô hình dựng trực tiếp qua API từ mô hình công trình (không qua .e2k), phạm vi **không gian**: 791 nút, 1318 thanh, 15 tiết diện, 36 cao độ (story), 15 trường hợp tải, 594 tổ hợp + 2 bao, 11338 tải thanh, 364 tải nút. ETABS tự đảo chiều 0 thanh (đã đổi khớp, tải và đầu thanh khi so).

Thời gian (s): dung 0.2, phanTich 0.7, ketQua 0.2, thietKe 1.2.

## 1. Cân bằng: tổng tải mô hình và tổng phản lực ETABS

| Trường hợp | ΣFY tải (kN) | ΣRY ETABS | ΣFZ tải (kN) | ΣRZ ETABS | Dư |
|---|---:|---:|---:|---:|---:|
| TT1 | 0.00 | -0.00 | -583.12 | 583.12 | 2.6E-9 |
| TT4 | 0.00 | -0.00 | -155.78 | 155.78 | 1.1E-9 |
| HTM | 0.00 | -0.00 | -546.00 | 546.00 | 5.3E-9 |
| GIO1 | 419.18 | -419.18 | 1032.53 | -1032.53 | 1.4E-8 |
| GIO2 | 419.18 | -419.18 | 537.68 | -537.68 | 1.0E-8 |
| GIO3 | -419.18 | 419.18 | 1032.53 | -1032.53 | 4.6E-9 |
| GIO4 | -419.18 | 419.18 | 537.68 | -537.68 | 4.0E-9 |
| GIO5 | 0.00 | 0.00 | 1019.64 | -1019.64 | 8.2E-9 |
| GIO6 | 0.00 | 0.00 | 524.79 | -524.79 | 4.1E-9 |
| GIO7 | 0.00 | 0.00 | 1019.64 | -1019.64 | 9.8E-9 |
| GIO8 | -0.00 | 0.00 | 524.79 | -524.79 | 5.7E-9 |
| CT1-DT | 0.00 | -0.00 | -1677.70 | 1677.70 | 2.2E-9 |
| CT1-DP | 0.00 | 0.00 | -1677.70 | 1677.70 | 2.2E-9 |
| CT1-HT | 30.71 | -30.71 | 0.00 | -0.00 | 6.0E-10 |
| CT1-HP | 30.71 | -30.71 | 0.00 | -0.00 | 4.0E-10 |

## 2. Nội lực, chuyển vị, phản lực: phần mềm (bộ giải mốc 6) so với ETABS

So hai đầu mọi thanh khung ngang, mọi trường hợp tải (11220 cặp giá trị). N có dấu (kéo +), |V|, |M| (dấu phụ thuộc trục địa phương). Sai số = |lệch| / max(1, |phần mềm|) (kN, kNm). Ngưỡng: ≤ 2 % TRÙNG, ≤ 10 % CHÊNH, lớn hơn LỆCH NHIỀU.

- Nội lực: sai số lớn nhất **2.7E+0**; chuyển vị: **4.1E-1**; phản lực: **1.0E+0**.
- Phạm vi không gian: khung giữa nhà phải gần trùng; khung đầu hồi / cạnh khe nhiệt / khoang giằng lệch nhiều hơn do làm việc không gian – không phải lỗi. Đối chiếu đúng số liệu: chạy thêm `--pham-vi khung-phang`.

| Khung | Cấu kiện | TRÙNG | CHÊNH | LỆCH NHIỀU | Sai số lớn nhất | Trường hợp |
|---|---:|---:|---:|---:|---:|---|
| 1 | 33 | 2 | 0 | 31 | 2.7E+0 (C-A-2) | GIO1 |
| 2 | 28 | 2 | 18 | 8 | 2.0E-1 (K-A-B-3) | GIO6 |
| 3 | 28 | 2 | 18 | 8 | 2.8E-1 (C-A-1) | GIO6 |
| 4 | 28 | 28 | 0 | 0 | 6.2E-9 (K-A-B-2) | GIO1 |
| 5 | 28 | 28 | 0 | 0 | 6.2E-9 (K-A-B-2) | GIO1 |
| 6 | 28 | 28 | 0 | 0 | 6.2E-9 (K-A-B-2) | GIO1 |
| 7 (điển hình) | 28 | 28 | 0 | 0 | 6.2E-9 (K-A-B-2) | GIO1 |
| 8 | 28 | 28 | 0 | 0 | 6.2E-9 (K-A-B-2) | GIO1 |
| 9 | 28 | 28 | 0 | 0 | 6.2E-9 (K-A-B-2) | GIO1 |
| 10 | 28 | 28 | 0 | 0 | 6.2E-9 (K-A-B-2) | GIO1 |
| 11 | 28 | 2 | 18 | 8 | 2.8E-1 (C-A-1) | GIO8 |
| 12 | 28 | 2 | 18 | 8 | 2.0E-1 (K-A-B-3) | GIO8 |
| 13 | 33 | 2 | 0 | 31 | 2.7E+0 (C-A-2) | GIO1 |

Khung 7 – các đầu thanh có |M| lớn nhất (trường hợp quyết định):

| Cấu kiện | Đầu | TH | N pm | N ETABS | V pm | V ETABS | M pm | M ETABS | Sai số |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|
| K-A-B-1 | đầu | GIO1 | 29.44 | 29.44 | -39.33 | 39.33 | 144.20 | 144.20 | 2.1E-11 |
| K-A-B-4 | cuối | GIO3 | 29.44 | 29.44 | 39.33 | -39.33 | 144.20 | 144.20 | 1.1E-11 |
| C-A-2 | cuối | GIO1 | 45.98 | 45.98 | 25.92 | 25.92 | 142.82 | -142.82 | 2.5E-11 |
| C-B-2 | cuối | GIO3 | 45.98 | 45.98 | -25.92 | -25.92 | -142.82 | 142.82 | 1.1E-11 |
| C-A-1 | đầu | GIO1 | 45.98 | 45.98 | 42.28 | 42.28 | -131.80 | 131.80 | 1.5E-11 |
| C-B-1 | đầu | GIO3 | 45.98 | 45.98 | -42.28 | -42.28 | 131.80 | -131.80 | 3.5E-12 |
| C-A-1 | cuối | GIO1 | 45.98 | 45.98 | 42.28 | 42.28 | -121.23 | 121.23 | 1.6E-11 |
| C-B-1 | cuối | GIO3 | 45.98 | 45.98 | -42.28 | -42.28 | 121.23 | -121.23 | 3.5E-12 |
| K-A-B-1 | cuối | GIO1 | 29.44 | 29.44 | -35.68 | 35.68 | 119.70 | 119.70 | 2.1E-11 |
| K-A-B-4 | đầu | GIO3 | 29.44 | 29.44 | 35.68 | -35.68 | 119.70 | 119.70 | 1.2E-11 |
| C-B-2 | đầu | GIO3 | 45.98 | 45.98 | -30.98 | -30.98 | -74.73 | 74.73 | 1.1E-11 |
| C-A-2 | đầu | GIO1 | 45.98 | 45.98 | 30.98 | 30.98 | 74.73 | -74.73 | 2.1E-11 |

## 3. Thiết kế ETABS và đồng bộ tiết diện

Tiêu chuẩn ETABS: thép **AISC 360-16**, BTCT **(đang đặt trong ETABS)**; tổ hợp thiết kế = các tổ hợp tính toán TCVN 2737 của phần mềm. ETABS tự chọn tiết diện cho nhóm cotBien, keo trong thư viện tổ hợp hàn của phần mềm, 2 vòng phân tích – thiết kế. ETABS không có TCVN 5575 nên tỉ số thép chỉ để đối chiếu; quyết định theo TCVN vẫn là của phần mềm + kỹ sư. Nhóm ghi THAM KHẢO (cột hồi, dầm cầu trục, xà gồ, giằng…) có tải quyết định không nằm hết trong mô hình ETABS (gió vuông góc mặt hồi, bánh xe, tải mái truyền qua xà gồ – phần mềm tính riêng) nên không đánh dấu lệch. BTCT so diện tích thép dọc yêu cầu của ETABS với thép phần mềm đã bố trí.

| Nhóm | Thanh | Tiết diện phần mềm | Hệ số TCVN | Tiết diện ETABS | Tỉ số ETABS | As pm / ETABS (mm²) | Kết luận |
|---|---:|---|---:|---|---:|---|---|
| Cột biên | 274 | I400x250x6x12 | 0.95 | I550x180x6x14 | 0.82 | – | KHỚP |
| Kèo (xà ngang) | 312 | I550x150x5x8 | 0.94 | I450x150x5x8 | 0.84 | – | KHỚP |
| Đoạn nách kèo (vát) | 156 | I581.3x150x5x8 | – | (giữ) | 0.87 | – | KHỚP |
| Cột hồi | 36 | I300x150x6x8 | 0.93 | (giữ) | 0.07 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Dầm cầu trục | 24 | I350x200x8x12 | 0.93 | (giữ) | 0.00 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Xà gồ mái | 264 | C200x65x20x2.5 | 0.91 | (giữ) | 0.02 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Thanh chống | 36 | ONG-D114x4 | – | (giữ) | 0.01 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Giằng mái | 16 | D28 | 0.80 | (giữ) | 0.04 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Giằng cột | 16 | 2L75x6 | 0.87 | (giữ) | 0.03 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Xà gồ tường | 184 | C150x50x20x1.8 | – | (giữ) | 0.08 | – | THAM KHẢO (mô hình thiếu tải quyết định) |

### Cập nhật tiết diện theo ETABS

- ketCau.cotBien: {"h":400,"b":250,"tw":6,"tf":12} → {"h":550,"b":180,"tw":6,"tf":14} (I400x250x6x12 → I550x180x6x14)
- ketCau.keo: {"h":550,"b":150,"tw":5,"tf":8} → {"h":450,"b":150,"tw":5,"tf":8} (I550x150x5x8 → I450x150x5x8)
- ketCau.nach: {"h":800,"b":150,"tw":5,"tf":8} → {"h":650,"b":150,"tw":5,"tf":8} (giữ tỉ lệ nách/kèo 1.45)

Đã ghi `_ETABS-CAP-NHAT.json`; mục `ketCau.daThietKe.thep` đặt lại false – chạy `nhaxuong thietke` để kiểm tra theo TCVN 5575 trước khi dùng.

## Nhật ký

```
Kết nối: ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0
1. Dựng mô hình trong ETABS qua API (không qua .e2k)…
  Vật liệu 1, tiết diện 15, tầng 36.
  Nút 791.
  Thanh 1318 (0 thanh ETABS tự đảo chiều I–J, đã đổi khớp/tải theo).
  Trường hợp 15, tải thanh 11338, tải nút 364, tổ hợp 594 + bao.
  Danh sách tự chọn AUTO-cotBien: 39 tiết diện (I550x180x6x14 … I550x180x5x16), gán cho 274 thanh, bắt đầu từ I400x250x6x12.
  Danh sách tự chọn AUTO-keo: 39 tiết diện (I450x150x5x8 … I400x180x6x10), gán cho 312 thanh, bắt đầu từ I550x150x5x8.
2. Lưu mau/ket_qua_moc11/gia_lap/mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE.edb và chạy phân tích…
3. Đọc kết quả: nội lực thanh, chuyển vị nút, phản lực gối (từng trường hợp tải)…
  59310 dòng nội lực, 11865 dòng chuyển vị, 480 dòng phản lực.
  So với bộ giải phần mềm: nội lực sai số lớn nhất 2.7E+0, chuyển vị 4.1E-1, phản lực 1.0E+0.
4. Thiết kế thép trong ETABS…
  Vòng 1: 586 thanh có tiết diện thiết kế khác tiết diện phân tích → phân tích lại.
  Tự chọn hội tụ sau 2 vòng.
  Tiêu chuẩn AISC 360-16: 1318 thanh, tỉ số lớn nhất 0.872.
6. Đồng bộ tiết diện: 10 nhóm, 0 nhóm lệch nhiều, 0 thanh đánh dấu.
```

KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.
