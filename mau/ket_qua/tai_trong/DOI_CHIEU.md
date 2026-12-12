# Báo cáo đối chiếu – Module tải trọng (mốc 4, luồng B)

Ngày lập: 11/12/2026. Phạm vi: tĩnh tải, hoạt tải, gió, cầu trục và tổ hợp theo TCVN 2737:2023, lập bằng `nhaxuong taitrong` cho 3 mẫu. Chưa giải khung (để mốc 8).

## 1. Nguồn đối chiếu

- **Thuyết minh tính toán thật trong Ngữ cảnh: không có.** Thư mục dự án (`moc1`–`moc3`) chỉ có bản vẽ DXF/PNG và số liệu dự toán. Vì vậy phần đối chiếu dùng hai nguồn thay thế:
  1. **Ví dụ 12, "Hướng dẫn áp dụng TCVN 2737:2023 – Phần 2" (IBST)**: nhà công nghiệp một tầng 36 × 100 m, h = 10,2 m, mái dốc 8,5°. Đây là ví dụ đã công bố duy nhất tra được có số liệu nhà xưởng. Hướng dẫn chỉ in hệ số khí động (Hình 49, 50), không in áp lực và tải lên khung.
  2. **Tính tay độc lập** cho mẫu 1 (xưởng thép 24 × 72 m, cầu trục 5 T): mọi bước ghi bên dưới, so với kết quả phần mềm trong `mau1_thep_1nhip_24x72_TAI-TRONG.xlsx`.
- Điều khoản TCVN 2737:2023 tra từ bản điện tử đăng công khai (thư viện số ĐH Kỹ thuật Công nghiệp, có lỗi định dạng ở một số bảng). Máy làm việc không vào được trang .gov.vn, nên **kỹ sư cần đối chiếu bản in chính thức** cho các mục đánh dấu ở mục 5.

## 2. Đối chiếu với Ví dụ 12 (IBST)

Gió thổi vào đầu hồi rộng 36 m (theo phân loại của phần mềm là gió dọc nóc, θ = 90°), β = 8,5°, h/d = 10,2/100 = 0,102.

| Vùng | Hướng dẫn IBST (Hình 49) | Phần mềm (nội suy bảng cấu hình) | Chênh lệch |
|---|---|---|---|
| Mái F | −1,5 | −1,495 | 0,005 (làm tròn) |
| Mái G | −1,3 | −1,300 | 0 |
| Mái H | −0,67 | −0,665 | 0,005 (làm tròn) |
| Mái I | −0,57 | −0,565 | 0,005 (làm tròn) |
| Tường A / B / C | −1,2 / −0,8 / −0,5 | −1,2 / −0,8 / −0,5 | 0 |
| Tường D / E | +0,7 / −0,3 | +0,7 / −0,3 | 0 |

Kết luận: khớp toàn bộ (sai lệch chỉ do làm tròn 2 chữ số). Có test tự động `HeSoKhiDong_KhopViDu12HuongDanIbst`.

Bảng F.5a (gió vuông góc nóc, các vùng F–J) **chưa đối chiếu được** với ví dụ đã công bố vì hình của hướng dẫn cho hướng này không in hệ số mái; giá trị trong cấu hình lấy theo bản điện tử TCVN 2737:2023 và EN 1991-1-4 Bảng 7.4a (cùng nguồn gốc).

## 3. Tính tay mẫu 1 so với phần mềm (khung trục 7, bề rộng nhận tải 6 m)

### 3.1. Gió (vùng II-B, địa hình B)

| Bước | Tính tay | Phần mềm | Sai số |
|---|---|---|---|
| W3s,10 = 0,852 × 0,95 | 0,8094 kN/m² | 0,809 | 0 |
| k(ze), ze = h = 9,401 m: 2,01 × (9,401/274,32)^(2/9,5) | 0,9880 | 0,988 | 0 |
| Wk/c = 0,8094 × 0,9880 × 0,85 | 0,6797 kN/m² | 0,680 | 0 |
| ce D, E (h/d = 9,401/24,4 = 0,385, nội suy Bảng F.4) | +0,718 / −0,336 | +0,72 / −0,34 | 0 |
| ce mái θ = 0°, β = 5,71°: G; H; J; I | −1,172; −0,579; −0,628; −0,586 | −1,17; −0,58; −0,63; −0,59 | 0 |
| Tường đón gió, ci = +0,2: (0,718 − 0,2) × 0,6797 × 6 | 2,113 kN/m | 2,113 | 0 |
| Tường khuất gió: (−0,336 − 0,2) × 0,6797 × 6 | −2,186 kN/m (hút ra ngoài) | 2,186 theo +Y | 0 (đúng chiều) |
| Mái vùng H: (−0,579 − 0,2) × 0,6797 × 6 | −3,176 kN/m | −3,176 | 0 |
| Mái vùng G (sâu e/10 = 1,88 m từ mép mái): (−1,172 − 0,2) × 0,6797 × 6 | −5,594 kN/m | −5,594 | 0 |
| Áp lực tính toán ứng với c = 1: 2,1 × 0,6797 | 1,427 kN/m² | 1,427 | 0 |

### 3.2. Cầu trục 5 T, Lk = 22 m (số liệu cầu trục tham khảo, xem 5.1)

| Bước | Tính tay | Phần mềm | Sai số |
|---|---|---|---|
| G = (11 + 4 × 5,5/6) T × 9,81 (nội suy catalogue theo Lk) | 143,88 kN | 143,9 | 0 |
| Pmax = [(143,88 − 21,58)/2 + (49,05 + 21,58) × 21/22] / 2 | 64,29 kN | 64,3 | 0 |
| Pmin = (49,05 + 143,88)/2 − 64,29 | 32,18 kN | 32,2 | 0 |
| Σy (bước 6 m hai bên, K = 3,5 m): 1 + (1 − 3,5/6) | 1,4167 | 1,417 | 0 |
| Dmax = 64,29 × 1,4167 / Dmin = 32,18 × 1,4167 | 91,07 / 45,59 kN | 91,07 / 45,59 | 0 |
| T1 = 0,05 × (49,05 + 21,58) / 2; T = T1 × Σy | 1,766; 2,502 kN | 1,766; 2,50 | 0 |
| Mô men lệch tâm: e = λ − h/2 = 1,0 − 0,3; M = −91,07 × 0,7 | −63,75 kNm | −63,75 | 0 |
| Dmax tính toán = 1,2 × 91,07 | 109,3 kN | 109,3 | 0 |

### 3.3. Tĩnh tải

| Thành phần | Tính tay | Phần mềm (TT1 + TT4) | Sai số |
|---|---|---|---|
| Lớp mái nhà máy (tôn 0,042 + bông 0,012 + lưới 0,010) / cos α × 6 × 25 m | 9,678 kN | 9,678 | 0 |
| Xà gồ 0,07 / cos α × 6 × 25 + kèo I600×200×6×8 (0,579 kN/m) / cos α × 23,4 m | 24,16 kN | 24,17 | < 0,1 % |
| Cột I600×250×6×10 (0,732 kN/m) × 8,03 × 2 + xà gồ tường 0,06 × 6 × 6,53 × 2 + dầm cầu trục 0,8 × 6 × 2 | 26,06 kN | 26,06 | 0 |
| Tôn tường 0,0406 × 6 × 6,53 × 2 | 3,18 kN | 3,18 | 0 |

Toàn bộ công thức trong tệp Excel (69 ô ở 3 mẫu) đã được tính lại bằng LibreOffice và khớp giá trị phần mềm ghi sẵn (`tools/kiem_tra_xlsx.py`).

## 4. So sánh với cách tính cũ TCVN 2737:1995 (tham khảo)

Với mẫu 1 (II-B, địa hình B, z ≈ 9,4 m), áp lực gió tính toán ứng với c = 1:

- TCVN 2737:1995: n · W0 · k = 1,2 × 0,95 × 0,986 ≈ 1,124 kN/m²
- TCVN 2737:2023: γf · 0,852 · W0 · k(ze) · Gf = 2,1 × 0,852 × 0,95 × 0,988 × 0,85 ≈ 1,427 kN/m²

Áp lực theo bản 2023 lớn hơn khoảng 27 %, cùng xu hướng các bài báo đánh giá TCVN 2737:2023 đã nêu. Đây không phải sai số phần mềm, nhưng **kỹ sư cần biết khi so với hồ sơ cũ**.

## 5. Nghi vấn và giả định cần kỹ sư xác nhận

1. **Số liệu cầu trục (chênh lệch có thể lớn).** Chưa có catalogue nhà cung cấp cho 3 mẫu. Phần mềm dùng bảng tham khảo cầu trục 2 dầm (trọng lượng cầu trục, xe con, B, K) nên Pmax mẫu 1 = 64,3 kN, mẫu 2 = 118,9 kN. Pmax thực có thể chênh ±20–30 % tuỳ hãng và kiểu dầm (1 dầm / 2 dầm). Khai báo `taiTrong.cauTruc[i].pMax / pMin / beRong / khoangCachBanh` theo catalogue thì cảnh báo tự tắt.
2. **Bảng F.5a, cột I và J hàng 5°–15°.** Bản điện tử bị lỗi định dạng ở đúng chỗ này, giá trị lấy theo EN 1991-1-4 (cùng nguồn gốc).
3. **Nhà nhiều nhịp (mẫu 2).** Nhịp đón gió theo Bảng F.5a, các nhịp sau lấy ce = −0,6 (giả định, bất lợi hơn mức −0,5 của F.8.3/F.9).
4. **Cửa trời (mẫu 2).** Mặt đón gió +0,7, mặt khuất gió −0,6, mái cửa trời −0,8 là giả định theo sơ đồ quen dùng, vì chưa đọc được toàn văn F.9.
5. **Tiểu vùng A** (mẫu 2: II-A, mẫu 3: I-A). Phần mềm giữ cách giảm W0 của bản 1995 (IIA = 83, IA = 55 daN/m²). Bản 2023 tra W0 theo địa danh trong QCVN 02:2022/BXD. Nếu QCVN cho giá trị khác thì nhập `taiTrong.gio.w0`.
6. **Gf = 0,85** chỉ đúng khi chu kỳ dao động riêng T1 ≤ 1 s. Mốc 8 tính T1 để xác nhận.
7. **γf hoạt tải = 1,3** cho mọi công năng (8.3.5 bản điện tử). Bản 1995 dùng 1,2 khi p ≥ 2 kPa. Nếu bản in khác thì sửa `tai_trong.json`.
8. **Tải sơ bộ** gồm tiết diện kèo/cột, xà gồ (0,07 kN/m²), dầm cầu trục (kN/m theo sức nâng) và bản sàn 120 mm. Mốc 8 thay bằng tiết diện tính.
9. **Ví dụ 2 của hướng dẫn IBST** (biển quảng cáo) ghi k(3,5 m) ≈ 0,87 và nhân với "950". Công thức (12) với zmin = 4,57 m cho k = 0,849, và W0 vùng II là 95 daN/m², nên ví dụ này có vẻ có lỗi in. Phần mềm theo đúng công thức (12), không theo ví dụ.
