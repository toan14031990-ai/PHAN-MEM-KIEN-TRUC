# Báo cáo đối chiếu – Mốc 10: Dự toán tổng hợp kiểu G8

Ngày lập: 12/12/2026. Phạm vi: 3 mô hình mẫu đã thiết kế kết cấu ở mốc 8 (`mau/ket_qua_moc8/*_DA-THIET-KE.json`).

## 0. Nói rõ trước khi đọc

* **Dự án chưa có một dự toán G8 xưởng thật nào** (tệp .G8/.xlsx do đơn vị tư vấn lập) để đối chiếu từng dòng. Yêu cầu
  "đối chiếu với 1 dự toán G8 xưởng thật" **chưa làm được**. Thay vào đó báo cáo này đối chiếu với:
  1. **Suất vốn đầu tư** do Bộ Xây dựng công bố (QĐ 425/QĐ-BXD ngày 30/3/2026, mặt bằng giá Quý IV/2025);
  2. **Bảng thống kê thép trên bản vẽ kết cấu** do phần mềm xuất ở mốc 8;
  3. **Kiểm tay** một số dòng khối lượng.
* **Giá vật liệu, đơn giá nhân công, giá ca máy và phần lớn hao phí định mức là GIẢ LẬP / ƯỚC TÍNH** (xem TIEN_DO.md mốc 2B, 3B, 5B).
  Con số tiền trong 3 bộ Excel chỉ dùng để kiểm cấu trúc và công thức, **không dùng để trình duyệt hay ký hợp đồng**.
  Khi có công bố giá tỉnh, đơn giá nhân công, ca máy thật thì chỉ cần thay tệp đầu vào và chạy lại lệnh.

Lệnh đã chạy (cho cả 3 mẫu):

```bash
nhaxuong dutoan mau/ket_qua_moc8/<mẫu>_KC_A1_DA-THIET-KE.json --toanbo --xuat mau/ket_qua/du_toan_tong_hop/<mẫu>_DU-TOAN.xlsx \
  --bang-gia mau/dinh_muc/bang_gia_chung_gia_lap.csv \
  --ky-goc 2026-07 --bang-gia-goc mau/du_toan_moc10/bang_gia_ky_goc_2026-07_gia_lap.csv \
  --gia-bo-sung mau/du_toan_moc10/bao_gia_bo_sung_gia_lap.csv
```

## 1. Kết quả 3 mẫu

| | Mẫu 1 – thép 1 nhịp 24×72, cầu trục 5T | Mẫu 2 – thép 2×30×120, 2 cầu trục 10T, móng cọc | Mẫu 3 – BTCT lắp ghép 18×54 + VP 2 tầng |
|---|---:|---:|---:|
| Số dòng công việc | 52 | 53 | 65 |
| Gán mã chắc / CẦN CHỌN (tạm tính) / THIẾU MÃ | 32 / 20 / 0 | 33 / 20 / 0 | 47 / 18 / 0 |
| Dòng THIẾU GIÁ | 2 (ray cầu trục, tấm alu) | 1 (ray cầu trục) | 0 |
| Phần kết cấu (T) | 2,272 tỷ | 15,124 tỷ | 1,116 tỷ |
| Phần kiến trúc (T) | 1,496 tỷ | 4,770 tỷ | 1,503 tỷ |
| Phần mái và bao che (T) | 0,675 tỷ | 4,175 tỷ | 0,386 tỷ |
| Bù chênh lệch vật liệu (kỳ gốc 2026-07) | 0,101 tỷ | 0,401 tỷ | 0,049 tỷ |
| Gxd (gồm C, TT, TL, GTGT 10 %) | **5,733 tỷ** | **30,872 tỷ** | **3,853 tỷ** |
| Tổng (thêm nhà tạm) | 5,796 tỷ | 31,180 tỷ | 3,895 tỷ |
| Diện tích xây dựng | 1.728 m² | 7.200 m² | 972 m² (sàn: 972 + 216 tầng 2 VP = 1.188 m²) |
| **Gxd / m²** | **3,32 tr** | **4,29 tr** | **3,96 tr/m² XD** (3,24 tr/m² sàn) |

Excel đã được LibreOffice tính lại toàn bộ: mẫu 1 có 1.544 công thức, mẫu 2 có 1.571, mẫu 3 có 1.853, **0 ô lỗi**.
Gxd trên Excel lệch so với bản tính C# khoảng 2.500 đ trên 5,8 tỷ (do làm tròn đơn giá từng dòng).

## 2. Đối chiếu suất vốn đầu tư QĐ 425/QĐ-BXD (2026)

Nguồn: Phụ lục QĐ 425/QĐ-BXD, Bảng 45 "Nhà sản xuất"
(<https://moc.gov.vn/Images/FileVanBan/BXD_425-QD-BXD_30032026_Phuluc.pdf>; tóm tắt văn bản:
<https://luatvietnam.vn/dau-tu/quyet-dinh-425-qd-bxd-2026-cong-bo-suat-von-dau-tu-va-gia-xay-dung-tong-hop-2025-430428-d1.html>).
Suất vốn tính theo mặt bằng giá Quý IV/2025, **đã gồm GTGT 10 %**, chưa gồm dự phòng; khi dùng cho dự án cụ thể phải nhân hệ số
thời gian Ktg và khu vực Kkv theo Phần 4 QĐ 409/QĐ-BXD. Bảng dưới **chưa** nhân các hệ số đó.

| Mã suất (QĐ 425) | Mô tả | Suất vốn | **Chi phí XD** (nghìn đ/m²) | So với mẫu |
|---|---|---:|---:|---|
| 12610.16 | Nhịp 18 m, cao 9 m, cầu trục 5T, cột kèo thép, tường gạch, mái tôn | 5.448 | **5.081** | Mẫu 1: 3.318 = **65 %** |
| 12610.18 | Như trên, kèo thép liền nhịp, tường tôn | 5.265 | 4.910 | Mẫu 1: 68 % |
| 12610.21 | Nhịp 24 m, cao 9 m, cầu trục 10T, cột kèo thép | 9.170 | **8.546** | Mẫu 2: 4.288 = **50 %** |
| 12610.22 | Nhịp 30 m, cao 7,5 m, không cầu trục, cột kèo thép | 5.198 | 4.738 | Mẫu 2: 91 % (mẫu 2 lại có cầu trục 10T) |
| 12610.15 | Nhịp 18 m, cầu trục 5T, cột kèo BTCT | 6.109 | 5.693 | Mẫu 3: 3.964 = **70 %** |
| 12610.14 | Nhịp 18 m, cầu trục 5T, cột BTCT kèo thép | 5.767 | 5.375 | Mẫu 3: 74 % |

**Kết luận:** chi phí xây dựng/m² của 3 mẫu **thấp hơn suất vốn 26–50 %**. Hướng lệch là hợp lý, độ lớn chưa thể kết luận
vì các lý do sau (xếp theo mức ảnh hưởng ước đoán):

1. **Chưa có phần cơ điện**: điện chiếu sáng, động lực, chống sét, cấp thoát nước, PCCC. Mô hình chưa có dữ liệu cơ điện nên
   sheet "Tong hop theo phan" ghi dòng "PHẦN CƠ ĐIỆN – chưa lập". Suất vốn công bố tính cho công trình hoàn chỉnh.
2. **Giá giả lập**: đơn giá nhân công, ca máy và giá vật liệu chưa phải công bố giá tỉnh thật.
3. **20 dòng còn tạm tính** (cửa, vách tôn/panel, úp nóc, máng xối…) dùng hao phí ước tính; 1–2 dòng thiếu giá tính 0 đ
   (ray cầu trục: mẫu 1 khoảng 3,4 t, mẫu 2 nhiều hơn).
4. **Chưa tính**: san nền, đường nội bộ, sơn chống cháy kết cấu thép, cọc thử/nén tĩnh, mối nối cọc, cầu thang BTCT văn phòng,
   chi tiết liên kết (đang tạm cộng 8 %).
5. **Chưa nhân Ktg, Kkv**. Mẫu suất vốn cũng có chiều cao và tải trọng cầu trục khác với mẫu (mẫu 2 nhịp 30 m với cầu trục 10T
   không có mã suất đúng loại).

Nghĩa là: **cấu trúc dự toán đúng, khối lượng kết cấu khớp bản vẽ, nhưng tổng tiền chưa đủ tin cậy để thay một dự toán thật.**
Khi có một dự toán G8 thật của một xưởng tương tự, nên chạy lại phép so sánh theo từng hạng mục (mục 3).

## 3. Cơ cấu chi phí (để so khi có dự toán thật)

| Tỷ trọng trong T | Mẫu 1 | Mẫu 2 | Mẫu 3 |
|---|---:|---:|---:|
| Phần kết cấu | 50 % | 62 % | 37 % |
| Phần kiến trúc | 33 % | 19 % | 49 % |
| Phần mái và bao che | 15 % | 17 % | 13 % |

Chỉ số kiểm tra nhanh: thép hình (chưa kể bản mã) / diện tích = **36,4 kg/m²** (mẫu 1) và **39,2 kg/m²** (mẫu 2).
Theo kinh nghiệm, nhà thép có cầu trục 5–10T thường ở khoảng 30–50 kg/m². Đây là ước lượng kinh nghiệm, không phải số công bố chính thức.

## 4. Đối chiếu khối lượng với bảng thống kê thép trên bản vẽ

| | Cốt thép: bản vẽ / dự toán | Thép hình: bản vẽ / dự toán |
|---|---:|---:|
| Mẫu 1 | 5,218 / 5,218 t | 62,903 / 62,903 t |
| Mẫu 2 | 12,958 / 12,958 t | 282,452 / 282,452 t |
| Mẫu 3 | 19,663 / 19,664 t (làm tròn) | 10,605 / 10,605 t |

Dự toán còn cộng thêm **8 % bản mã, sườn, chi tiết liên kết** vào cột và kèo (mô hình chưa vẽ chi tiết liên kết). Dòng này ghi
rõ trong diễn giải; tỷ lệ sửa ở cấu hình `ketCau.tyLeBanMaLienKet`. Các mức khớp này được kiểm bằng test tự động
(`DuToanTongHopTests`, sai số ±0,002 t).

## 5. Kiểm tay vài dòng (mẫu 1)

| Dòng | Tính tay | Phần mềm |
|---|---|---|
| Bê tông đế móng M1 | 26 × 2,40 × 3,60 × 0,40 = **89,856 m³** | 89,856 |
| Bê tông móng (đế + cổ M1, M2) | 89,856 + 26×0,6×0,9×0,85 (11,934) + 6×0,8×0,8×0,4 (1,536) + 6×0,6×0,5×0,85 (1,530) = **104,856 m³** | 104,856 |
| Ván khuôn móng | 26×2×6,0×0,4 + 26×2×1,5×0,85 + 6×2×1,6×0,4 + 6×2×1,1×0,85 = 124,8 + 66,3 + 7,68 + 11,22 = **210,0 m²** | 2,100 (100 m²) |
| Đào hố móng M1 (phần máy 90 %) | 26 × 3,2 × 4,4 × sâu 1,45 = 530,82 m³ × 0,9 = **477,74 m³** | 477,734 |
| Đào thủ công 10 % | (530,82 + 6×1,6×1,6×1,45 = 22,27) × 0,1 = **55,31 m³** | 55,309 |
| Đắp đất K95 | đào 622,20 − chiếm chỗ (lót 33,49 + đế 91,39 + cổ 13,46 + giằng 15,09 = 153,44) = **468,76 m³** | 468,764 |
| Giằng móng 220×400 | (190,70 − 19,20) × 0,22 × 0,40 = **15,092 m³** | 15,092 |
| Trọng lượng cột I400×250×6×12 | (2×250×12 + 376×6) mm² × 7850 kg/m³ = **64,81 kg/m**; 26 × 8,27 m × 64,81 = **13.935 kg** | 13.935,4 kg |
| Chu vi sơn cột I400×250×6×12 | 2×0,40 + 4×0,25 − 2×0,006 = **1,788 m/m** | 1,788 (test `ChuViSon`) |

Tất cả khớp. Một số giả định bóc khối lượng (ghi trong `*_bao_cao.txt` và sheet "Thong so"): hố móng thành đứng mở rộng 300 mm,
đất cấp II, chưa trừ phần đào trùng của hai hố móng gần nhau, cát đắp nền lấy 300 mm khi bản vẽ không ghi chiều dày.

## 6. Dòng đã đánh dấu

* **CẦN CHỌN MÃ (ô vàng, đang tạm tính)**: các công việc mà bảng tra định mức chưa có mã riêng (ray cầu trục, bu lông neo, đập đầu
  cọc, cửa, vách tôn/panel, úp nóc, diềm, máng xối, phễu thu, cấp phối đá dăm, phụ gia tăng cứng, nilon, bông cách nhiệt, xây gạch
  rỗng/block). Danh sách đầy đủ ở `*_can_chon.csv`: điền `chon_ma` rồi chạy `nhaxuong dinhmuc chon <tệp>`.
* **THIẾU GIÁ (ô đỏ, vật tư tính 0 đ)**: `RAY.CAUTRUC` (mẫu 1, 2) và `TAM.ALU` (mẫu 1). Đây là chủ ý để thử cờ báo: thêm giá vào
  `--gia-bo-sung` là hết.
* **THIẾU MÃ (ô đỏ, chưa tính tiền)**: 0 dòng ở cả 3 mẫu.

## 7. Đầu ra bàn giao

| Tệp | Nội dung |
|---|---|
| `<mẫu>_DU-TOAN.xlsx` | Tong hop, Tong hop theo phan, Du toan chi tiet, Don gia chi tiet, Phan tich vat tu, Tong hop vat tu, Bu gia, Can bo sung, Thong so |
| `<mẫu>_DU-TOAN_nhap_G8.xlsx` | Tệp nhập khối lượng vào G8: phần I/II/III → hạng mục → mã hiệu, nội dung, đơn vị, khối lượng, diễn giải |
| `<mẫu>_DU-TOAN_can_chon.csv` | Dòng cần chọn mã |
| `<mẫu>_DU-TOAN_bao_cao.txt` | Tóm tắt, đối chiếu bản vẽ, giả định |

Tệp nhập G8 theo bố cục bảng khối lượng thông dụng (STT, mã hiệu, nội dung, đơn vị, khối lượng). **Chưa thử nhập vào phần mềm G8
thật** vì môi trường phát triển không có G8; cần một người dùng G8 mở thử và báo lại cột nào cần đổi.
