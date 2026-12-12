# Báo cáo chạy ETABS qua API – mau2_thep_2nhip_2x30x120_KC_A1_DA-THIET-KE

Ngày 12/12/2026. Lệnh `nhaxuong etabs-run` (mốc 11). **ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0**.

Mô hình dựng trực tiếp qua API từ mô hình công trình (không qua .e2k), phạm vi **không gian**: 2678 nút, 4320 thanh, 17 tiết diện, 55 cao độ (story), 20 trường hợp tải, 8142 tổ hợp + 2 bao, 37150 tải thanh, 792 tải nút. ETABS tự đảo chiều 0 thanh (đã đổi khớp, tải và đầu thanh khi so).

Thời gian (s): dung 0.5, phanTich 3.4, ketQua 0.8, thietKe 15.4.

## 1. Cân bằng: tổng tải mô hình và tổng phản lực ETABS

| Trường hợp | ΣFY tải (kN) | ΣRY ETABS | ΣFZ tải (kN) | ΣRZ ETABS | Dư |
|---|---:|---:|---:|---:|---:|
| TT1 | 0.00 | -0.00 | -2733.50 | 2733.50 | 4.2E-7 |
| TT4 | 0.00 | -0.00 | -702.34 | 702.34 | 1.5E-7 |
| HTM1 | 0.00 | -0.00 | -1127.06 | 1127.06 | 1.6E-7 |
| HTM2 | 0.00 | -0.00 | -1127.06 | 1127.06 | 5.2E-7 |
| GIO1 | 1008.77 | -1008.77 | 4042.31 | -4042.31 | 1.3E-6 |
| GIO2 | 1008.77 | -1008.77 | 2125.17 | -2125.17 | 8.1E-7 |
| GIO3 | -1008.77 | 1008.77 | 4042.31 | -4042.31 | 1.1E-6 |
| GIO4 | -1008.77 | 1008.77 | 2125.17 | -2125.17 | 5.5E-7 |
| GIO5 | 0.00 | 0.00 | 3922.39 | -3922.39 | 1.1E-6 |
| GIO6 | -0.00 | 0.00 | 2005.25 | -2005.25 | 5.3E-7 |
| GIO7 | -0.00 | 0.00 | 3922.39 | -3922.39 | 1.1E-6 |
| GIO8 | -0.00 | 0.00 | 2005.25 | -2005.25 | 5.4E-7 |
| CT1-DT | 0.00 | 0.00 | -4474.33 | 4474.33 | 3.1E-8 |
| CT1-DP | 0.00 | 0.00 | -4474.33 | 4474.33 | 8.7E-8 |
| CT1-HT | 88.23 | -88.23 | 0.00 | 0.00 | 2.1E-8 |
| CT1-HP | 88.23 | -88.23 | 0.00 | 0.00 | 2.1E-8 |
| CT2-DT | 0.00 | -0.00 | -4474.33 | 4474.33 | 9.4E-8 |
| CT2-DP | 0.00 | 0.00 | -4474.33 | 4474.33 | 1.7E-8 |
| CT2-HT | 88.23 | -88.23 | 0.00 | 0.00 | 2.1E-8 |
| CT2-HP | 88.23 | -88.23 | 0.00 | 0.00 | 4.5E-9 |

## 2. Nội lực, chuyển vị, phản lực: phần mềm (bộ giải mốc 6) so với ETABS

So hai đầu mọi thanh khung ngang, mọi trường hợp tải (53600 cặp giá trị). N có dấu (kéo +), |V|, |M| (dấu phụ thuộc trục địa phương). Sai số = |lệch| / max(1, |phần mềm|) (kN, kNm). Ngưỡng: ≤ 2 % TRÙNG, ≤ 10 % CHÊNH, lớn hơn LỆCH NHIỀU.

- Nội lực: sai số lớn nhất **8.5E+0**; chuyển vị: **2.7E+0**; phản lực: **6.0E+0**.
- Phạm vi không gian: khung giữa nhà phải gần trùng; khung đầu hồi / cạnh khe nhiệt / khoang giằng lệch nhiều hơn do làm việc không gian – không phải lỗi. Đối chiếu đúng số liệu: chạy thêm `--pham-vi khung-phang`.

| Khung | Cấu kiện | TRÙNG | CHÊNH | LỆCH NHIỀU | Sai số lớn nhất | Trường hợp |
|---|---:|---:|---:|---:|---:|---|
| 1 | 70 | 14 | 0 | 56 | 4.8E+0 (K-A-B-6) | CT2-DT |
| 2 | 60 | 12 | 0 | 48 | 3.1E+0 (K1-VM) | GIO1 |
| 3 | 60 | 12 | 0 | 48 | 2.8E+0 (K-B-C-3) | HTM1 |
| 4 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO7 |
| 5 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO7 |
| 6 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 7 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 8 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 9 (điển hình) | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 10 | 60 | 4 | 8 | 48 | 7.3E+0 (K-B-C-1) | HTM1 |
| 11 (trái khe) | 60 | 4 | 8 | 48 | 8.5E+0 (K-B-C-1) | HTM1 |
| 11 (phải khe) | 60 | 4 | 8 | 48 | 8.5E+0 (K-A-B-4) | HTM2 |
| 12 | 60 | 4 | 8 | 48 | 7.3E+0 (K-A-B-4) | HTM2 |
| 13 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 14 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 15 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 16 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 17 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 18 | 60 | 60 | 0 | 0 | 9.4E-8 (C-B-2) | GIO5 |
| 19 | 60 | 12 | 0 | 48 | 2.8E+0 (K-A-B-2) | HTM2 |
| 20 | 60 | 12 | 0 | 48 | 3.1E+0 (K1-VM) | GIO1 |
| 21 | 70 | 14 | 0 | 56 | 4.7E+0 (K-B-C-1) | GIO2 |

Khung 9 – các đầu thanh có |M| lớn nhất (trường hợp quyết định):

| Cấu kiện | Đầu | TH | N pm | N ETABS | V pm | V ETABS | M pm | M ETABS | Sai số |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|
| K-A-B-4 | cuối | GIO3 | 39.02 | 39.02 | 48.60 | -48.60 | 274.10 | 274.10 | 9.0E-11 |
| K-B-C-1 | đầu | GIO1 | 39.02 | 39.02 | -48.60 | 48.60 | 274.10 | 274.10 | 5.8E-10 |
| K-A-B-4 | đầu | GIO3 | 39.02 | 39.02 | 46.10 | -46.10 | 235.44 | 235.44 | 9.0E-11 |
| K-B-C-1 | cuối | GIO1 | 39.02 | 39.02 | -46.10 | 46.10 | 235.44 | 235.44 | 5.8E-10 |
| K-A-B-1 | đầu | GIO1 | 34.36 | 34.36 | -47.44 | 47.44 | 209.28 | 209.28 | 3.7E-10 |
| K-B-C-4 | cuối | GIO3 | 34.36 | 34.36 | 47.44 | -47.44 | 209.28 | 209.28 | 3.2E-10 |
| C-A-1 | đầu | GIO1 | 54.70 | 54.70 | 49.51 | 49.51 | -208.62 | 208.62 | 4.0E-10 |
| C-C-1 | đầu | GIO3 | 54.70 | 54.70 | -49.51 | -49.51 | 208.62 | -208.62 | 2.6E-10 |
| C-A-2 | cuối | GIO1 | 54.70 | 54.70 | 30.08 | 30.08 | 207.69 | -207.69 | 4.1E-10 |
| C-C-2 | cuối | GIO3 | 54.70 | 54.70 | -30.08 | -30.08 | -207.69 | 207.69 | 3.2E-10 |
| C-A-1 | cuối | GIO1 | 54.70 | 54.70 | 49.51 | 49.51 | -196.25 | 196.25 | 4.1E-10 |
| C-C-1 | cuối | GIO3 | 54.70 | 54.70 | -49.51 | -49.51 | 196.25 | -196.25 | 2.6E-10 |

## 3. Thiết kế ETABS và đồng bộ tiết diện

Tiêu chuẩn ETABS: thép **AISC 360-16**, BTCT **(đang đặt trong ETABS)**; tổ hợp thiết kế = các tổ hợp tính toán TCVN 2737 của phần mềm. ETABS tự chọn tiết diện cho nhóm cotBien, cotGiua, keo trong thư viện tổ hợp hàn của phần mềm, 2 vòng phân tích – thiết kế. ETABS không có TCVN 5575 nên tỉ số thép chỉ để đối chiếu; quyết định theo TCVN vẫn là của phần mềm + kỹ sư. Nhóm ghi THAM KHẢO (cột hồi, dầm cầu trục, xà gồ, giằng…) có tải quyết định không nằm hết trong mô hình ETABS (gió vuông góc mặt hồi, bánh xe, tải mái truyền qua xà gồ – phần mềm tính riêng) nên không đánh dấu lệch. BTCT so diện tích thép dọc yêu cầu của ETABS với thép phần mềm đã bố trí.

| Nhóm | Thanh | Tiết diện phần mềm | Hệ số TCVN | Tiết diện ETABS | Tỉ số ETABS | As pm / ETABS (mm²) | Kết luận |
|---|---:|---|---:|---|---:|---|---|
| Cột biên | 564 | I550x300x8x12 | 0.95 | I600x280x8x12 | 0.87 | – | KHỚP |
| Cột giữa | 136 | I500x250x8x10 | 0.94 | I400x180x10x14 | 0.86 | – | KHỚP |
| Kèo (xà ngang) | 1056 | I750x200x6x8 | 0.94 | I650x220x6x8 | 0.67 | – | **LỆCH NHIỀU**: tỉ số ETABS 0.67 vs phần mềm 0.94 |
| Đoạn nách kèo (vát) | 572 | I775x200x6x8 | – | (giữ) | 0.90 | – | KHỚP |
| Khung cửa trời | 264 | I200x100x6x8 | – | (giữ) | 0.21 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Cột hồi | 108 | I400x150x6x12 | 0.93 | (giữ) | 0.09 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Dầm cầu trục | 80 | I350x200x10x20 | 0.91 | (giữ) | 0.01 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Xà gồ mái | 880 | C250x72x20x2.3 | 0.81 | (giữ) | 0.03 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Thanh chống | 100 | ONG-D114x4 | – | (giữ) | 0.02 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Giằng mái | 64 | D32 | 0.95 | (giữ) | 0.10 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Giằng cột | 48 | 2L75x6 | 0.88 | (giữ) | 0.11 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Xà gồ tường | 448 | C150x50x20x1.8 | – | (giữ) | 0.13 | – | THAM KHẢO (mô hình thiếu tải quyết định) |

### Cập nhật tiết diện theo ETABS

- ketCau.cotBien: {"h":550,"b":300,"tw":8,"tf":12} → {"h":600,"b":280,"tw":8,"tf":12} (I550x300x8x12 → I600x280x8x12)
- ketCau.cotGiua: {"h":500,"b":250,"tw":8,"tf":10} → {"h":400,"b":180,"tw":10,"tf":14} (I500x250x8x10 → I400x180x10x14)
- ketCau.keo: {"h":750,"b":200,"tw":6,"tf":8} → {"h":650,"b":220,"tw":6,"tf":8} (I750x200x6x8 → I650x220x6x8)
- ketCau.nach: {"h":950,"b":200,"tw":6,"tf":8} → {"h":800,"b":220,"tw":6,"tf":8} (giữ tỉ lệ nách/kèo 1.27)

Đã ghi `_ETABS-CAP-NHAT.json`; mục `ketCau.daThietKe.thep` đặt lại false – chạy `nhaxuong thietke` để kiểm tra theo TCVN 5575 trước khi dùng.

## Nhật ký

```
Kết nối: ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0
1. Dựng mô hình trong ETABS qua API (không qua .e2k)…
  Vật liệu 1, tiết diện 17, tầng 55.
  Nút 2678.
  Thanh 4320 (0 thanh ETABS tự đảo chiều I–J, đã đổi khớp/tải theo).
  Trường hợp 20, tải thanh 37150, tải nút 792, tổ hợp 8142 + bao.
  Danh sách tự chọn AUTO-cotBien: 39 tiết diện (I600x280x8x12 … I800x220x8x12), gán cho 564 thanh, bắt đầu từ I550x300x8x12.
  Danh sách tự chọn AUTO-cotGiua: 39 tiết diện (I400x180x10x14 … I600x180x8x12), gán cho 136 thanh, bắt đầu từ I500x250x8x10.
  Danh sách tự chọn AUTO-keo: 39 tiết diện (I650x220x6x8 … I550x150x6x16), gán cho 1056 thanh, bắt đầu từ I750x200x6x8.
2. Lưu mau/ket_qua_moc11/gia_lap/mau2_thep_2nhip_2x30x120_KC_A1_DA-THIET-KE.edb và chạy phân tích…
3. Đọc kết quả: nội lực thanh, chuyển vị nút, phản lực gối (từng trường hợp tải)…
  259200 dòng nội lực, 53560 dòng chuyển vị, 1560 dòng phản lực.
  So với bộ giải phần mềm: nội lực sai số lớn nhất 8.5E+0, chuyển vị 2.7E+0, phản lực 6.0E+0.
4. Thiết kế thép trong ETABS…
  Vòng 1: 1756 thanh có tiết diện thiết kế khác tiết diện phân tích → phân tích lại.
  Tự chọn hội tụ sau 2 vòng.
  Tiêu chuẩn AISC 360-16: 4320 thanh, tỉ số lớn nhất 0.899.
6. Đồng bộ tiết diện: 12 nhóm, 1 nhóm lệch nhiều, 0 thanh đánh dấu.
```

KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.
