# Báo cáo chạy ETABS qua API – mau3_btct_18x54_van_phong_KC_A1_DA-THIET-KE

Ngày 12/12/2026. Lệnh `nhaxuong etabs-run` (mốc 11). **ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0**.

Mô hình dựng trực tiếp qua API từ mô hình công trình (không qua .e2k), phạm vi **không gian**: 557 nút, 892 thanh, 10 tiết diện, 29 cao độ (story), 15 trường hợp tải, 192 tổ hợp + 2 bao, 8057 tải thanh, 242 tải nút. ETABS tự đảo chiều 0 thanh (đã đổi khớp, tải và đầu thanh khi so).

Thời gian (s): dung 0.1, phanTich 0.4, ketQua 0.3, thietKe 0.3.

## 1. Cân bằng: tổng tải mô hình và tổng phản lực ETABS

| Trường hợp | ΣFY tải (kN) | ΣRY ETABS | ΣFZ tải (kN) | ΣRZ ETABS | Dư |
|---|---:|---:|---:|---:|---:|
| TT1 | 0.00 | 0.00 | -100.99 | 100.99 | 1.2E-8 |
| TT2 | 0.00 | 0.00 | -2510.72 | 2510.72 | 2.0E-7 |
| TT3 | 0.00 | 0.00 | -162.00 | 162.00 | 3.2E-10 |
| TT4 | 0.00 | 0.00 | -191.10 | 191.10 | 1.0E-8 |
| TT5 | 0.00 | 0.00 | -174.96 | 174.96 | 3.4E-10 |
| HTM | 0.00 | 0.00 | -291.20 | 291.20 | 4.9E-8 |
| HTS | 0.00 | 0.00 | -520.20 | 520.20 | 1.1E-9 |
| GIO1 | 190.19 | -190.19 | 298.84 | -298.84 | 2.6E-7 |
| GIO2 | 190.19 | -190.19 | 148.33 | -148.33 | 2.4E-7 |
| GIO3 | -190.19 | 190.19 | 298.84 | -298.84 | 1.7E-7 |
| GIO4 | -190.19 | 190.19 | 148.33 | -148.33 | 1.9E-7 |
| GIO5 | 0.00 | -0.00 | 302.53 | -302.53 | 4.6E-8 |
| GIO6 | 0.00 | -0.00 | 152.02 | -152.02 | 2.3E-8 |
| GIO7 | 0.00 | -0.00 | 302.53 | -302.53 | 4.3E-8 |
| GIO8 | -0.00 | -0.00 | 152.02 | -152.02 | 2.1E-8 |

## 2. Nội lực, chuyển vị, phản lực: phần mềm (bộ giải mốc 6) so với ETABS

So hai đầu mọi thanh khung ngang, mọi trường hợp tải (6330 cặp giá trị). N có dấu (kéo +), |V|, |M| (dấu phụ thuộc trục địa phương). Sai số = |lệch| / max(1, |phần mềm|) (kN, kNm). Ngưỡng: ≤ 2 % TRÙNG, ≤ 10 % CHÊNH, lớn hơn LỆCH NHIỀU.

- Nội lực: sai số lớn nhất **1.5E+1**; chuyển vị: **4.1E-1**; phản lực: **3.4E+0**.
- Phạm vi không gian: khung giữa nhà phải gần trùng; khung đầu hồi / cạnh khe nhiệt / khoang giằng lệch nhiều hơn do làm việc không gian – không phải lỗi. Đối chiếu đúng số liệu: chạy thêm `--pham-vi khung-phang`.

| Khung | Cấu kiện | TRÙNG | CHÊNH | LỆCH NHIỀU | Sai số lớn nhất | Trường hợp |
|---|---:|---:|---:|---:|---:|---|
| 1 | 28 | 4 | 0 | 24 | 2.6E+0 (C-A) | TT2 |
| 2 | 29 | 4 | 15 | 10 | 9.5E-1 (K-A-B-2) | HTM |
| 3 | 26 | 4 | 12 | 10 | 9.1E-1 (K-A-B-1) | HTM |
| 4 | 16 | 2 | 0 | 14 | 1.6E+0 (K-A-B-1) | HTM |
| 5 (trái khe) | 16 | 2 | 0 | 14 | 1.6E+0 (K-A-B-2) | HTM |
| 5 (phải khe) | 16 | 2 | 0 | 14 | 1.5E+0 (K-A-B-2) | HTM |
| 6 | 16 | 2 | 0 | 14 | 1.5E+0 (K-A-B-1) | HTM |
| 7 (điển hình) | 16 | 16 | 0 | 0 | 5.7E-8 (K2-VM) | GIO2 |
| 8 | 16 | 2 | 4 | 10 | 1.1E+0 (K-A-B-2) | HTM |
| 9 | 16 | 2 | 4 | 10 | 1.1E+0 (K-A-B-1) | HTM |
| 10 | 16 | 2 | 0 | 14 | 1.5E+1 (C-B) | TT2 |

Khung 7 – các đầu thanh có |M| lớn nhất (trường hợp quyết định):

| Cấu kiện | Đầu | TH | N pm | N ETABS | V pm | V ETABS | M pm | M ETABS | Sai số |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|
| K-A-B-2 | đầu | TT2 | -0.72 | -0.72 | 0.11 | -0.11 | 243.75 | 243.75 | 3.1E-8 |
| K-A-B-1 | cuối | TT2 | -0.72 | -0.72 | -0.11 | 0.11 | 243.75 | 243.75 | 7.5E-9 |
| K-A-B-2 | cuối | TT2 | -2.36 | -2.36 | -10.83 | 10.83 | 234.25 | 234.25 | 6.5E-10 |
| K-A-B-1 | đầu | TT2 | -2.36 | -2.36 | 10.83 | -10.83 | 234.25 | 234.25 | 6.1E-10 |
| C-B | đầu | GIO4 | 8.82 | 8.82 | -14.20 | -14.20 | 53.70 | -53.70 | 5.1E-10 |
| C-A | đầu | GIO2 | 8.82 | 8.82 | 14.20 | 14.20 | -53.70 | 53.70 | 1.1E-9 |
| C-B | cuối | GIO4 | 8.82 | 8.82 | -14.20 | -14.20 | 46.60 | -46.60 | 5.1E-10 |
| C-A | cuối | GIO2 | 8.82 | 8.82 | 14.20 | 14.20 | -46.60 | 46.60 | 1.1E-9 |
| K2-VM | đầu | GIO3 | 0.00 | 0.00 | -0.15 | 0.15 | 0.00 | 0.00 | 1.3E-8 |
| K1-VM | cuối | GIO1 | 0.00 | 0.00 | 0.15 | -0.15 | 0.00 | 0.00 | 3.8E-8 |
| K2-VM | cuối | GIO2 | -0.00 | -0.00 | -0.00 | -0.00 | -0.00 | 0.00 | 8.9E-9 |
| K1-VM | đầu | GIO2 | 0.00 | 0.00 | -0.00 | 0.00 | 0.00 | -0.00 | 4.2E-8 |

## 3. Thiết kế ETABS và đồng bộ tiết diện

Tiêu chuẩn ETABS: thép **AISC 360-16**, BTCT **TCVN 5574:2012**; tổ hợp thiết kế = các tổ hợp tính toán TCVN 2737 của phần mềm. Chỉ kiểm tra tiết diện phần mềm (không tự chọn). ETABS không có TCVN 5575 nên tỉ số thép chỉ để đối chiếu; quyết định theo TCVN vẫn là của phần mềm + kỹ sư. Nhóm ghi THAM KHẢO (cột hồi, dầm cầu trục, xà gồ, giằng…) có tải quyết định không nằm hết trong mô hình ETABS (gió vuông góc mặt hồi, bánh xe, tải mái truyền qua xà gồ – phần mềm tính riêng) nên không đánh dấu lệch. BTCT so diện tích thép dọc yêu cầu của ETABS với thép phần mềm đã bố trí.

| Nhóm | Thanh | Tiết diện phần mềm | Hệ số TCVN | Tiết diện ETABS | Tỉ số ETABS | As pm / ETABS (mm²) | Kết luận |
|---|---:|---|---:|---|---:|---|---|
| Cột biên | 202 | BT300x400 | 0.98 | – | 0.35 | 2036 / 1679 | KHỚP |
| Kèo (xà ngang) | 308 | BT250x1000 | 1.00 | – | 0.00 | 1847 / 1348 | KHỚP |
| Dầm văn phòng | 31 | BT200x700 | 0.99 | – | 0.00 | 1018 / 1007 | KHỚP |
| Cột hồi | 8 | BT200x200 | 0.59 | – | 0.20 | 804 / 320 | THAM KHẢO (mô hình thiếu tải quyết định) |
| Cột văn phòng | 8 | BT200x250 | 0.95 | – | 0.29 | 804 / 584 | KHỚP |
| Xà gồ mái | 162 | C200x50x20x2 | – | (giữ) | 0.00 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Thanh chống | 27 | ONG-D114x4 | – | (giữ) | 0.00 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Giằng mái | 32 | D20 | – | (giữ) | 0.03 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Giằng cột | 12 | D22 | – | (giữ) | 0.02 | – | THAM KHẢO (mô hình thiếu tải quyết định) |
| Xà gồ tường | 102 | C150x50x20x1.8 | – | (giữ) | 0.18 | – | THAM KHẢO (mô hình thiếu tải quyết định) |

### Cập nhật tiết diện theo ETABS

Không ghi thay đổi (chạy với `--cap-nhat` để ghi `<ten>_ETABS-CAP-NHAT.json`, hoặc ETABS chọn trùng tiết diện phần mềm).

## Nhật ký

```
Kết nối: ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0
1. Dựng mô hình trong ETABS qua API (không qua .e2k)…
  Vật liệu 2, tiết diện 10, tầng 29.
  Nút 557.
  Thanh 892 (0 thanh ETABS tự đảo chiều I–J, đã đổi khớp/tải theo).
  Trường hợp 15, tải thanh 8057, tải nút 242, tổ hợp 192 + bao.
2. Lưu mau/ket_qua_moc11/gia_lap/mau3_btct_18x54_van_phong_KC_A1_DA-THIET-KE.edb và chạy phân tích…
3. Đọc kết quả: nội lực thanh, chuyển vị nút, phản lực gối (từng trường hợp tải)…
  40140 dòng nội lực, 8355 dòng chuyển vị, 420 dòng phản lực.
  So với bộ giải phần mềm: nội lực sai số lớn nhất 1.5E+1, chuyển vị 4.1E-1, phản lực 3.4E+0.
4. Thiết kế thép trong ETABS…
  Tiêu chuẩn AISC 360-16: 335 thanh, tỉ số lớn nhất 0.184.
5. Thiết kế BTCT trong ETABS…
  Tiêu chuẩn TCVN 5574:2012: 218 cột, 339 dầm.
6. Đồng bộ tiết diện: 10 nhóm, 0 nhóm lệch nhiều, 0 thanh đánh dấu.
```

KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.
