# Báo cáo chạy ETABS qua API – mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE

Ngày 12/12/2026. Lệnh `nhaxuong etabs-run` (mốc 11). **ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0**.

Mô hình dựng trực tiếp qua API từ mô hình công trình (không qua .e2k), phạm vi **khung phẳng**: 387 nút, 374 thanh, 8 tiết diện, 16 cao độ (story), 15 trường hợp tải, 594 tổ hợp + 2 bao, 5536 tải thanh, 364 tải nút. ETABS tự đảo chiều 0 thanh (đã đổi khớp, tải và đầu thanh khi so).

Thời gian (s): dung 0.1, phanTich 0.1, ketQua 0.3.

## 1. Cân bằng: tổng tải mô hình và tổng phản lực ETABS

| Trường hợp | ΣFY tải (kN) | ΣRY ETABS | ΣFZ tải (kN) | ΣRZ ETABS | Dư |
|---|---:|---:|---:|---:|---:|
| TT1 | 0.00 | 0.00 | -583.12 | 583.12 | 6.5E-10 |
| TT4 | 0.00 | 0.00 | -155.78 | 155.78 | 2.8E-10 |
| HTM | 0.00 | 0.00 | -546.00 | 546.00 | 1.3E-9 |
| GIO1 | 419.18 | -419.18 | 1032.53 | -1032.53 | 4.7E-9 |
| GIO2 | 419.18 | -419.18 | 537.68 | -537.68 | 3.7E-9 |
| GIO3 | -419.18 | 419.18 | 1032.53 | -1032.53 | 8.1E-10 |
| GIO4 | -419.18 | 419.18 | 537.68 | -537.68 | 1.0E-9 |
| GIO5 | -0.00 | -0.00 | 1019.64 | -1019.64 | 2.0E-9 |
| GIO6 | 0.00 | -0.00 | 524.79 | -524.79 | 1.0E-9 |
| GIO7 | -0.00 | -0.00 | 1019.64 | -1019.64 | 2.0E-9 |
| GIO8 | 0.00 | -0.00 | 524.79 | -524.79 | 1.0E-9 |
| CT1-DT | 0.00 | 0.00 | -1677.70 | 1677.70 | 9.4E-10 |
| CT1-DP | 0.00 | -0.00 | -1677.70 | 1677.70 | 1.1E-9 |
| CT1-HT | 30.71 | -30.71 | 0.00 | -0.00 | 2.7E-10 |
| CT1-HP | 30.71 | -30.71 | 0.00 | -0.00 | 2.1E-10 |

## 2. Nội lực, chuyển vị, phản lực: phần mềm (bộ giải mốc 6) so với ETABS

So hai đầu mọi thanh khung ngang, mọi trường hợp tải (11220 cặp giá trị). N có dấu (kéo +), |V|, |M| (dấu phụ thuộc trục địa phương). Sai số = |lệch| / max(1, |phần mềm|) (kN, kNm). Ngưỡng: ≤ 2 % TRÙNG, ≤ 10 % CHÊNH, lớn hơn LỆCH NHIỀU.

- Nội lực: sai số lớn nhất **2.8E-10**; chuyển vị: **9.9E-11**; phản lực: **3.2E-11**.

| Khung | Cấu kiện | TRÙNG | CHÊNH | LỆCH NHIỀU | Sai số lớn nhất | Trường hợp |
|---|---:|---:|---:|---:|---:|---|
| 1 | 33 | 33 | 0 | 0 | 2.2E-10 (K-A-B-6) | GIO1 |
| 2 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 3 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 4 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 5 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 6 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 7 (điển hình) | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 8 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 9 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 10 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 11 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 12 | 28 | 28 | 0 | 0 | 1.7E-10 (K-A-B-4) | CT1-DP |
| 13 | 33 | 33 | 0 | 0 | 2.8E-10 (K-A-B-6) | GIO1 |

Khung 7 – các đầu thanh có |M| lớn nhất (trường hợp quyết định):

| Cấu kiện | Đầu | TH | N pm | N ETABS | V pm | V ETABS | M pm | M ETABS | Sai số |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|
| K-A-B-1 | đầu | GIO1 | 29.44 | 29.44 | -39.33 | 39.33 | 144.20 | 144.20 | 5.8E-12 |
| K-A-B-4 | cuối | GIO3 | 29.44 | 29.44 | 39.33 | -39.33 | 144.20 | 144.20 | 8.2E-12 |
| C-A-2 | cuối | GIO1 | 45.98 | 45.98 | 25.92 | 25.92 | 142.82 | -142.82 | 4.9E-12 |
| C-B-2 | cuối | GIO3 | 45.98 | 45.98 | -25.92 | -25.92 | -142.82 | 142.82 | 6.9E-12 |
| C-A-1 | đầu | GIO1 | 45.98 | 45.98 | 42.28 | 42.28 | -131.80 | 131.80 | 4.9E-12 |
| C-B-1 | đầu | GIO3 | 45.98 | 45.98 | -42.28 | -42.28 | 131.80 | -131.80 | 6.9E-12 |
| C-A-1 | cuối | GIO1 | 45.98 | 45.98 | 42.28 | 42.28 | -121.23 | 121.23 | 4.9E-12 |
| C-B-1 | cuối | GIO3 | 45.98 | 45.98 | -42.28 | -42.28 | 121.23 | -121.23 | 6.9E-12 |
| K-A-B-1 | cuối | GIO1 | 29.44 | 29.44 | -35.68 | 35.68 | 119.70 | 119.70 | 6.4E-12 |
| K-A-B-4 | đầu | GIO3 | 29.44 | 29.44 | 35.68 | -35.68 | 119.70 | 119.70 | 9.0E-12 |
| C-B-2 | đầu | GIO3 | 45.98 | 45.98 | -30.98 | -30.98 | -74.73 | 74.73 | 6.9E-12 |
| C-A-2 | đầu | GIO1 | 45.98 | 45.98 | 30.98 | 30.98 | 74.73 | -74.73 | 4.9E-12 |

## Nhật ký

```
Kết nối: ETABS GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS) (số hiệu 0.11), thư viện ETABSv1 0.0.11.0
1. Dựng mô hình trong ETABS qua API (không qua .e2k)…
  Vật liệu 1, tiết diện 8, tầng 16.
  Nút 387.
  Thanh 374 (0 thanh ETABS tự đảo chiều I–J, đã đổi khớp/tải theo).
  Trường hợp 15, tải thanh 5536, tải nút 364, tổ hợp 594 + bao.
2. Lưu mau/ket_qua_moc11/gia_lap/mau1_thep_1nhip_24x72_KC_A1_DA-THIET-KE_KHUNG-PHANG.edb và chạy phân tích…
3. Đọc kết quả: nội lực thanh, chuyển vị nút, phản lực gối (từng trường hợp tải)…
  16830 dòng nội lực, 5805 dòng chuyển vị, 5805 dòng phản lực.
  So với bộ giải phần mềm: nội lực sai số lớn nhất 2.8E-10, chuyển vị 9.9E-11, phản lực 3.2E-11.
```

KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.
