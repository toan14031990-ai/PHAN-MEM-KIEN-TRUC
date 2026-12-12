# Báo cáo chạy ETABS qua API – mau3_btct_18x54_van_phong_KC_A1_DA-THIET-KE

Ngày 12/12/2026. Lệnh `nhaxuong etabs-run` (mốc 11). **ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0**.

Mô hình dựng trực tiếp qua API từ mô hình công trình (không qua .e2k), phạm vi **khung phẳng**: 219 nút, 211 thanh, 5 tiết diện, 10 cao độ (story), 15 trường hợp tải, 192 tổ hợp + 2 bao, 2799 tải thanh, 242 tải nút. ETABS tự đảo chiều 0 thanh (đã đổi khớp, tải và đầu thanh khi so).

Thời gian (s): dung 0.1, phanTich 0.1, ketQua 0.2.

## 1. Cân bằng: tổng tải mô hình và tổng phản lực ETABS

| Trường hợp | ΣFY tải (kN) | ΣRY ETABS | ΣFZ tải (kN) | ΣRZ ETABS | Dư |
|---|---:|---:|---:|---:|---:|
| TT1 | 0.00 | -0.00 | -100.99 | 100.99 | 2.9E-9 |
| TT2 | 0.00 | 0.00 | -2510.72 | 2510.72 | 5.1E-8 |
| TT3 | 0.00 | -0.00 | -162.00 | 162.00 | 1.2E-11 |
| TT4 | 0.00 | -0.00 | -191.10 | 191.10 | 2.6E-9 |
| TT5 | 0.00 | -0.00 | -174.96 | 174.96 | 1.3E-11 |
| HTM | 0.00 | 0.00 | -291.20 | 291.20 | 1.2E-8 |
| HTS | 0.00 | -0.00 | -520.20 | 520.20 | 3.9E-11 |
| GIO1 | 190.19 | -190.19 | 298.84 | -298.84 | 1.4E-8 |
| GIO2 | 190.19 | -190.19 | 148.33 | -148.33 | 1.4E-8 |
| GIO3 | -190.19 | 190.19 | 298.84 | -298.84 | 3.1E-8 |
| GIO4 | -190.19 | 190.19 | 148.33 | -148.33 | 2.6E-8 |
| GIO5 | 0.00 | 0.00 | 302.53 | -302.53 | 1.0E-8 |
| GIO6 | 0.00 | 0.00 | 152.02 | -152.02 | 4.9E-9 |
| GIO7 | 0.00 | -0.00 | 302.53 | -302.53 | 1.1E-8 |
| GIO8 | 0.00 | -0.00 | 152.02 | -152.02 | 5.4E-9 |

## 2. Nội lực, chuyển vị, phản lực: phần mềm (bộ giải mốc 6) so với ETABS

So hai đầu mọi thanh khung ngang, mọi trường hợp tải (6330 cặp giá trị). N có dấu (kéo +), |V|, |M| (dấu phụ thuộc trục địa phương). Sai số = |lệch| / max(1, |phần mềm|) (kN, kNm). Ngưỡng: ≤ 2 % TRÙNG, ≤ 10 % CHÊNH, lớn hơn LỆCH NHIỀU.

- Nội lực: sai số lớn nhất **9.4E-8**; chuyển vị: **8.7E-10**; phản lực: **4.0E-9**.

| Khung | Cấu kiện | TRÙNG | CHÊNH | LỆCH NHIỀU | Sai số lớn nhất | Trường hợp |
|---|---:|---:|---:|---:|---:|---|
| 1 | 28 | 28 | 0 | 0 | 5.3E-8 (K1-VM) | GIO2 |
| 2 | 29 | 29 | 0 | 0 | 5.4E-8 (K2-VM) | GIO3 |
| 3 | 26 | 26 | 0 | 0 | 4.6E-8 (K2-VM) | GIO1 |
| 4 | 16 | 16 | 0 | 0 | 9.4E-8 (K2-VM) | GIO4 |
| 5 (trái khe) | 16 | 16 | 0 | 0 | 4.5E-8 (K1-VM) | GIO2 |
| 5 (phải khe) | 16 | 16 | 0 | 0 | 4.5E-8 (K1-VM) | GIO2 |
| 6 | 16 | 16 | 0 | 0 | 9.4E-8 (K2-VM) | GIO4 |
| 7 (điển hình) | 16 | 16 | 0 | 0 | 7.8E-8 (K1-VM) | GIO2 |
| 8 | 16 | 16 | 0 | 0 | 7.8E-8 (K1-VM) | GIO2 |
| 9 | 16 | 16 | 0 | 0 | 6.2E-8 (K1-VM) | GIO1 |
| 10 | 16 | 16 | 0 | 0 | 3.8E-8 (K2-VM) | GIO4 |

Khung 7 – các đầu thanh có |M| lớn nhất (trường hợp quyết định):

| Cấu kiện | Đầu | TH | N pm | N ETABS | V pm | V ETABS | M pm | M ETABS | Sai số |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|
| K-A-B-2 | đầu | TT2 | -0.72 | -0.72 | 0.11 | -0.11 | 243.75 | 243.75 | 2.4E-10 |
| K-A-B-1 | cuối | TT2 | -0.72 | -0.72 | -0.11 | 0.11 | 243.75 | 243.75 | 2.4E-10 |
| K-A-B-2 | cuối | TT2 | -2.36 | -2.36 | -10.83 | 10.83 | 234.25 | 234.25 | 1.0E-10 |
| K-A-B-1 | đầu | TT2 | -2.36 | -2.36 | 10.83 | -10.83 | 234.25 | 234.25 | 1.0E-10 |
| C-B | đầu | GIO4 | 8.82 | 8.82 | -14.20 | -14.20 | 53.70 | -53.70 | 3.4E-9 |
| C-A | đầu | GIO2 | 8.82 | 8.82 | 14.20 | 14.20 | -53.70 | 53.70 | 1.6E-9 |
| C-B | cuối | GIO4 | 8.82 | 8.82 | -14.20 | -14.20 | 46.60 | -46.60 | 3.4E-9 |
| C-A | cuối | GIO2 | 8.82 | 8.82 | 14.20 | 14.20 | -46.60 | 46.60 | 1.6E-9 |
| K2-VM | đầu | GIO3 | 0.00 | -0.00 | -0.15 | 0.15 | 0.00 | 0.00 | 2.5E-8 |
| K1-VM | cuối | GIO1 | 0.00 | -0.00 | 0.15 | -0.15 | 0.00 | 0.00 | 6.3E-8 |
| K2-VM | cuối | GIO2 | -0.00 | 0.00 | -0.00 | -0.00 | -0.00 | -0.00 | 2.3E-8 |
| K1-VM | đầu | GIO2 | 0.00 | -0.00 | -0.00 | -0.00 | 0.00 | -0.00 | 3.6E-8 |

## Nhật ký

```
Kết nối: ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0
1. Dựng mô hình trong ETABS qua API (không qua .e2k)…
  Vật liệu 2, tiết diện 5, tầng 10.
  Nút 219.
  Thanh 211 (0 thanh ETABS tự đảo chiều I–J, đã đổi khớp/tải theo).
  Trường hợp 15, tải thanh 2799, tải nút 242, tổ hợp 192 + bao.
2. Lưu mau/ket_qua_moc11/gia_lap/mau3_btct_18x54_van_phong_KC_A1_DA-THIET-KE_KHUNG-PHANG.edb và chạy phân tích…
3. Đọc kết quả: nội lực thanh, chuyển vị nút, phản lực gối (từng trường hợp tải)…
  9495 dòng nội lực, 3285 dòng chuyển vị, 3285 dòng phản lực.
  So với bộ giải phần mềm: nội lực sai số lớn nhất 9.4E-8, chuyển vị 8.7E-10, phản lực 4.0E-9.
```

KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.
