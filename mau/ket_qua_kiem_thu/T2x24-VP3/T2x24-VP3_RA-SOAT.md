# BÁO CÁO RÀ SOÁT THEO TIÊU CHUẨN – Nhà xưởng 48 × 90 m

Lập ngày 12/12/2026. **Công cụ hỗ trợ**: giá trị "cần đối chiếu" là tham khảo; kỹ sư thiết kế và kỹ sư PCCC đối chiếu QCVN 06:2022/BXD + SĐ1:2023 và ký.

**Kết luận:** Phát hiện 0 lỗi và 3 cảnh báo; 49 mục đạt.

## Thông số rà soát
| Thông số | Giá trị | Nguồn |
|---|---|---|
| Nhóm nguy hiểm cháy theo công năng | F5.1 (gian sản xuất); khối văn phòng F4.3 | QCVN 06:2022 Bảng 6 |
| Hạng nguy hiểm cháy và cháy nổ gian xưởng | C | mặc định cấu hình |
| Bậc chịu lửa của nhà | IV | mặc định cấu hình (khung thép không bọc chống cháy) |
| Cấp nguy hiểm cháy kết cấu | S0 | mặc định cấu hình |
| Sprinkler toàn bộ | không | mặc định cấu hình |
| Diện tích gian xưởng (theo trục, trừ văn phòng) | 3960 m² | mô hình |
| Số người ca đông nhất ở gian xưởng | 198 | giả định 20 m²/người – NHẬP raSoat.soNguoiXuong ĐỂ CHÍNH XÁC |
| Diện tích mỗi tầng văn phòng (theo trục) | 360 m² | mô hình |
| Số người mỗi tầng văn phòng | 60 | giả định 6 m²/người |

## Lỗi (0)
Không có lỗi.

## Cảnh báo (3)
| STT | Mã | Đối tượng | Vị trí | Tầng | Nội dung | Thực tế | Giới hạn | Căn cứ | Đề xuất |
|---|---|---|---|---|---|---|---|---|---|
| 1 | TN-09 | Khối văn phòng – tầng 2 | sát trục 2, giữa trục A–B | Tầng 2 | Số lối ra từ tầng: 1 (thang T1); tầng 360 m², 60 người. | 1 | ≥ 2 (hoặc 1 theo 3.2.6.2) | QCVN 06:2022/BXD, 3.2.6.1 a), 3.2.6.2 (cần đối chiếu) | Bổ sung thang thứ hai hoặc thang thoát hiểm ngoài nhà ở đầu hành lang đối diện. [ô kienTruc.cauThang] |
| 2 | TN-10 | Khối văn phòng – tầng 2 | sát trục 1, sát trục A | Tầng 2 | Điểm xa nhất của tầng cách lối vào buồng thang 27,5 m (đường đi qua cửa phòng, hành lang); chỉ một lối ra. | 27,5 m | ≤ 25 m | QCVN 06:2022/BXD, 3.3.2, Phụ lục G (bảng cho nhà nhóm F4) (cần đối chiếu) | Bổ sung lối ra thứ hai hoặc dời thang về giữa hành lang. [ô khoiVanPhong.thang] |
| 3 | TN-09 | Khối văn phòng – tầng 3 | sát trục 2, giữa trục A–B | Tầng 3 | Số lối ra từ tầng: 1 (thang T1); tầng 360 m², 60 người. | 1 | ≥ 2 (hoặc 1 theo 3.2.6.2) | QCVN 06:2022/BXD, 3.2.6.1 a), 3.2.6.2 (cần đối chiếu) | Bổ sung thang thứ hai hoặc thang thoát hiểm ngoài nhà ở đầu hành lang đối diện. [ô kienTruc.cauThang] |

## Các mục đạt (49)
| Mã | Đối tượng | Vị trí | Tầng | Nội dung | Thực tế | Giới hạn |
|---|---|---|---|---|---|---|
| TN-01 | Gian xưởng – tầng 1 | toàn nhà | Tầng 1 | Số lối ra thoát nạn (cửa đi mở bản lề trên tường bao: 6×CTH1, C1). Yêu cầu: hạng C, 198 người, 3960 m² (> 25 người hoặc > 1000 m² thì cần 2). Không tính 3 cửa cuốn / cửa trượt. | 7 | ≥ 2 |
| TN-02 | Gian xưởng – tầng 1 | toàn nhà | Tầng 1 | Hai lối ra xa nhau nhất: CTH1 (trục C, ô 10–11, tim cách trục 10 3750 mm) và C1 (trục A, ô 2–3, tim cách trục 2 1100 mm); đường chéo mặt bằng 102,54 m. | 79,05 m | ≥ 1/2 đường chéo = 51,27 m |
| TN-03 | Cửa CTH1 (6 cửa) | trục A, ô 3–4; trục A, ô 6–7; trục A, ô 10–11; trục C, ô 2–3; trục C, ô 6–7; trục C, ô 10–11 | Tầng 1 | Bề rộng thông thuỷ cửa thoát hiểm 1200 × 2400; gian xưởng 198 người > 50 | 1200 mm | ≥ 1200 mm |
| TN-04 | Cửa CTH1 (6 cửa) | trục A, ô 3–4; trục A, ô 6–7; trục A, ô 10–11; trục C, ô 2–3; trục C, ô 6–7; trục C, ô 10–11 | Tầng 1 | Chiều cao thông thuỷ cửa thoát hiểm | 2400 mm | ≥ 1900 mm |
| TN-05 | Cửa CTH1 (6 cửa) | trục A, ô 3–4; trục A, ô 6–7; trục A, ô 10–11; trục C, ô 2–3; trục C, ô 6–7; trục C, ô 10–11 | Tầng 1 | Chiều mở cửa thoát hiểm trên lối ra: mở ra ngoài | ra ngoài | mở ra ngoài (theo chiều thoát nạn) |
| TN-03 | Cửa C1 | trục A, ô 2–3 | Tầng 1 | Bề rộng thông thuỷ cửa đi 2 cánh 1400 × 2400; gian xưởng 198 người > 50 | 1400 mm | ≥ 1200 mm |
| TN-04 | Cửa C1 | trục A, ô 2–3 | Tầng 1 | Chiều cao thông thuỷ cửa đi 2 cánh | 2400 mm | ≥ 1900 mm |
| TN-05 | Cửa C1 | trục A, ô 2–3 | Tầng 1 | Chiều mở cửa đi 2 cánh trên lối ra: mở ra ngoài | ra ngoài | mở ra ngoài (theo chiều thoát nạn) |
| TN-05 | Cửa CC1 | trục 1, ô B–C, tim cách trục B 9000 mm | Tầng 1 | cửa cuốn 4000 × 4500: không tính là lối ra thoát nạn (chỉ để vận chuyển). | không tính | — |
| TN-05 | Cửa CC1 | trục 13, ô A–B, tim cách trục A 9000 mm | Tầng 1 | cửa cuốn 4000 × 4500: không tính là lối ra thoát nạn (chỉ để vận chuyển). | không tính | — |
| TN-05 | Cửa CC1 | trục 13, ô B–C, tim cách trục B 9000 mm | Tầng 1 | cửa cuốn 4000 × 4500: không tính là lối ra thoát nạn (chỉ để vận chuyển). | không tính | — |
| TN-07 | Gian xưởng – tầng 1 | toàn nhà | Tầng 1 | Tổng bề rộng 7 lối ra 8,6 m, bỏ lối ra lớn nhất còn 7,2 m; 198 người / 100 người mỗi mét. | 7,2 m | ≥ 1,98 m |
| TN-06 | Gian xưởng – tầng 1 | giữa trục 12–13, sát trục B | Tầng 1 | Điểm xa nhất trên sàn xưởng cách lối ra gần nhất 30,2 m (đo theo đường đi vòng qua tường, vách, khối văn phòng; lưới 250 mm). Giới hạn tra theo hạng C, bậc IV, S0, nhà 1 tầng. | 30,2 m | ≤ 80 m |
| TN-08 | Hành lang văn phòng | giữa trục 2–3, giữa trục A–B | Tầng 1 | Bề rộng thông thuỷ hành lang (tim – tim 2000 trừ vách 110); tầng có 60 người > 50 | 1890 mm | ≥ 1200 mm |
| TN-08 | Hành lang văn phòng | giữa trục 2–3, giữa trục A–B | Tầng 1 | Chiều cao thông thuỷ hành lang (cao tầng 3300 trừ sàn 120, chưa kể trần / dầm) | 3180 mm | ≥ 2000 mm |
| TN-10 | Khối văn phòng – tầng 1 | sát trục 1, giữa trục A–B | Tầng 1 | Điểm xa nhất trong văn phòng tầng 1 cách lối ra ngoài nhà gần nhất 29,6 m (qua cửa văn phòng và gian xưởng). | 29,6 m | ≤ 40 m |
| TN-08 | Hành lang văn phòng | giữa trục 2–3, giữa trục A–B | Tầng 2 | Bề rộng thông thuỷ hành lang (tim – tim 2000 trừ vách 110); tầng có 60 người > 50 | 1890 mm | ≥ 1200 mm |
| TN-08 | Hành lang văn phòng | giữa trục 2–3, giữa trục A–B | Tầng 2 | Chiều cao thông thuỷ hành lang (cao tầng 3300 trừ sàn 120, chưa kể trần / dầm) | 3180 mm | ≥ 2000 mm |
| TN-08 | Hành lang văn phòng | giữa trục 2–3, giữa trục A–B | Tầng 3 | Bề rộng thông thuỷ hành lang (tim – tim 2000 trừ vách 110); tầng có 60 người > 50 | 1890 mm | ≥ 1200 mm |
| TN-08 | Hành lang văn phòng | giữa trục 2–3, giữa trục A–B | Tầng 3 | Chiều cao thông thuỷ hành lang (cao tầng 3300 trừ sàn 120, chưa kể trần / dầm) | 3180 mm | ≥ 2000 mm |
| TN-10 | Khối văn phòng – tầng 3 | sát trục 1, sát trục A | Tầng 3 | Điểm xa nhất của tầng cách lối vào buồng thang 23,5 m (đường đi qua cửa phòng, hành lang); chỉ một lối ra. | 23,5 m | ≤ 25 m |
| TH-01 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Bề rộng vế (thang thoát nạn) | 1210 mm | ≥ 900 mm |
| TH-02 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Chiều cao bậc (20 bậc chia đều 3300 mm) | 165,0 mm | 50–220 mm |
| TH-03 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Chiều rộng mặt bậc | 300 mm | ≥ 250 mm |
| TH-04 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Độ dốc vế (thang thoát nạn) | 28,8° | ≤ 45° |
| TH-05 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | 2h + b = 2 × 165,0 + 300 | 630 mm | 600–650 mm |
| TH-06 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Chiều rộng chiếu nghỉ (cao độ +1,650) | 1210 mm | ≥ bề rộng vế 1210 mm |
| TH-07 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Thông thuỷ đầu người trên vế thang (tới vế trên, sàn, dầm, kèo, cầu trục) | không vướng | ≥ 2000 mm |
| TH-08 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Số bậc vế 1 | 10 | 3–18 |
| TH-08 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Số bậc vế 2 | 10 | 3–18 |
| LC-01 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Chiều cao lan can (thang trong nhà) | 900 mm | ≥ 900 mm |
| LC-02 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 1→2 | Khe hở thông thuỷ giữa các thanh lan can (thanh đứng) | 96 mm | ≤ 100 mm |
| TH-01 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Bề rộng vế (thang thoát nạn) | 1210 mm | ≥ 900 mm |
| TH-02 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Chiều cao bậc (20 bậc chia đều 3300 mm) | 165,0 mm | 50–220 mm |
| TH-03 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Chiều rộng mặt bậc | 300 mm | ≥ 250 mm |
| TH-04 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Độ dốc vế (thang thoát nạn) | 28,8° | ≤ 45° |
| TH-05 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | 2h + b = 2 × 165,0 + 300 | 630 mm | 600–650 mm |
| TH-06 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Chiều rộng chiếu nghỉ (cao độ +4,950) | 1210 mm | ≥ bề rộng vế 1210 mm |
| TH-07 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Thông thuỷ đầu người trên vế thang (tới vế trên, sàn, dầm, kèo, cầu trục) | 3345 mm | ≥ 2000 mm |
| TH-08 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Số bậc vế 1 | 10 | 3–18 |
| TH-08 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Số bậc vế 2 | 10 | 3–18 |
| LC-01 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Chiều cao lan can (thang trong nhà) | 900 mm | ≥ 900 mm |
| LC-02 | Thang T1 | giữa trục 1–2, giữa trục A–B | Tầng 2→3 | Khe hở thông thuỷ giữa các thanh lan can (thanh đứng) | 96 mm | ≤ 100 mm |
| CT-01 | Cầu trục 5 T (cauTruc[0]) | nhịp B–C | Gian xưởng | Đỉnh cầu trục +9,600 (ray +8,400 + Hk 1200) đến mặt dưới kèo / nách khung, nhỏ nhất cách trục B 23,2 m | 101 mm | ≥ 100 mm |
| CT-02 | Cầu trục 5 T (cauTruc[0]) | nhịp B–C, phía trục B | Gian xưởng | Mút cầu trục (B1 = 200) đến mặt trong cột trục B | 550 mm | ≥ 60 mm |
| CT-02 | Cầu trục 5 T (cauTruc[0]) | nhịp B–C, phía trục C | Gian xưởng | Mút cầu trục (B1 = 200) đến mặt trong cột trục C | 200 mm | ≥ 60 mm |
| CT-04 | Cửa CTH1 | trục C, ô 2–3, tim cách trục 2 3750 mm | Tầng 1 | Đỉnh cửa +2,400 dưới mặt dưới dầm cầu trục +7,600 (ray +8,400 − cao ray − dầm 650) | 5200 mm | ≥ 200 mm |
| CT-04 | Cửa CTH1 | trục C, ô 6–7, tim cách trục 6 3750 mm | Tầng 1 | Đỉnh cửa +2,400 dưới mặt dưới dầm cầu trục +7,600 (ray +8,400 − cao ray − dầm 650) | 5200 mm | ≥ 200 mm |
| CT-04 | Cửa CTH1 | trục C, ô 10–11, tim cách trục 10 3750 mm | Tầng 1 | Đỉnh cửa +2,400 dưới mặt dưới dầm cầu trục +7,600 (ray +8,400 − cao ray − dầm 650) | 5200 mm | ≥ 200 mm |

## Quy tắc áp dụng
| Mã | Quy tắc | Căn cứ | Mức độ | Số liệu | Bật |
|---|---|---|---|---|---|
| TN-01 | Số lối ra thoát nạn từ gian xưởng / tầng 1 | QCVN 06:2022/BXD, 3.2.5 f), 3.2.6.1 d), 3.2.7 | Lỗi | đã đối chiếu | có |
| TN-02 | Bố trí phân tán các lối ra | QCVN 06:2022/BXD, 3.2.8 | Lỗi | đã đối chiếu | có |
| TN-03 | Chiều rộng thông thuỷ lối ra thoát nạn | QCVN 06:2022/BXD, 3.2.9 | Lỗi | đã đối chiếu | có |
| TN-04 | Chiều cao thông thuỷ lối ra thoát nạn | QCVN 06:2022/BXD, 3.2.9 | Lỗi | đã đối chiếu | có |
| TN-05 | Chiều mở cửa thoát nạn và loại cửa | QCVN 06:2022/BXD, 3.2.10 | Lỗi | CẦN ĐỐI CHIẾU | có |
| TN-06 | Khoảng cách từ chỗ làm việc xa nhất tới lối ra thoát nạn gần nhất (xưởng F5) | QCVN 06:2022/BXD, 3.3.2, Phụ lục G (bảng cho nhà nhóm F5) | Lỗi | CẦN ĐỐI CHIẾU | có |
| TN-07 | Tổng chiều rộng lối ra theo số người | QCVN 06:2022/BXD, 3.2.4, Phụ lục G | Cảnh báo | CẦN ĐỐI CHIẾU | có |
| TN-08 | Chiều rộng và chiều cao hành lang thoát nạn | QCVN 06:2022/BXD, 3.3.6 | Lỗi | đã đối chiếu | có |
| TN-09 | Số lối ra từ các tầng trên của khối văn phòng | QCVN 06:2022/BXD, 3.2.6.1 a), 3.2.6.2 | Cảnh báo | CẦN ĐỐI CHIẾU | có |
| TN-10 | Khoảng cách thoát nạn trên tầng văn phòng tới lối ra (thang / cửa ra ngoài) | QCVN 06:2022/BXD, 3.3.2, Phụ lục G (bảng cho nhà nhóm F4) | Cảnh báo | CẦN ĐỐI CHIẾU | có |
| TH-01 | Chiều rộng vế thang thoát nạn | QCVN 06:2022/BXD, 3.4.1 | Lỗi | đã đối chiếu | có |
| TH-02 | Chiều cao bậc thang | QCVN 06:2022/BXD, 3.4.2 | Lỗi | đã đối chiếu | có |
| TH-03 | Chiều rộng mặt bậc | QCVN 06:2022/BXD, 3.4.2 | Lỗi | đã đối chiếu | có |
| TH-04 | Độ dốc vế thang | QCVN 06:2022/BXD, 3.4.2 | Lỗi | đã đối chiếu | có |
| TH-05 | Công thức bước chân 2h + b | TCVN 4319:2012; ISO 14122-3 (thang thép công nghiệp), thực hành thiết kế | Cảnh báo | CẦN ĐỐI CHIẾU | có |
| TH-06 | Chiều rộng / chiều dài chiếu nghỉ | QCVN 06:2022/BXD, 3.4.3 | Lỗi | đã đối chiếu | có |
| TH-07 | Chiều cao thông thuỷ trên vế thang | QCVN 06:2022/BXD, 3.3.6 (đường thoát nạn cao thông thuỷ ≥ 2 m) | Lỗi | CẦN ĐỐI CHIẾU | có |
| TH-08 | Số bậc trong một vế | TCVN 4319:2012, thực hành thiết kế | Cảnh báo | CẦN ĐỐI CHIẾU | có |
| LC-01 | Chiều cao lan can cầu thang | TCVN 4319:2012; QCVN 06:2022/BXD 3.4.2 (thang loại 3); ISO 14122-3 (thang thép), lan can thang | Lỗi | CẦN ĐỐI CHIẾU | có |
| LC-02 | Khe hở giữa các thanh lan can | TCVN 4319:2012; ISO 14122-3, lan can thang | Cảnh báo | CẦN ĐỐI CHIẾU | có |
| CT-01 | Tĩnh không đứng: đỉnh cầu trục đến mặt dưới kết cấu mái | Giáo trình thiết kế nhà công nghiệp một tầng; catalogue cầu trục, khe hở an toàn | Lỗi | CẦN ĐỐI CHIẾU | có |
| CT-02 | Tĩnh không ngang: mút cầu trục đến mặt trong cột | Giáo trình thiết kế nhà công nghiệp một tầng; catalogue cầu trục, khe hở an toàn | Lỗi | CẦN ĐỐI CHIẾU | có |
| CT-03 | Khối văn phòng / sàn trong phạm vi cầu trục chạy | Yêu cầu an toàn cầu trục (TCVN 4244:2005), khoảng cách an toàn dưới cầu trục | Lỗi | CẦN ĐỐI CHIẾU | có |
| CT-04 | Cửa trên tường dọc dưới dầm cầu trục | Thực hành thiết kế, phối hợp kiến trúc – kết cấu | Cảnh báo | CẦN ĐỐI CHIẾU | có |
| TH-09 | Thông thuỷ đầu người dưới cầu trục và dầm cầu trục | QCVN 06:2022/BXD 3.3.6; TCVN 4244:2005, chiều cao thông thuỷ đường thoát nạn | Lỗi | CẦN ĐỐI CHIẾU | có |

## Phạm vi và hạn chế
- Khoảng cách thoát nạn đo theo đường đi ngắn nhất trên lưới ô vuông (mặc định 250 mm), vòng qua tường, vách, khối văn phòng; chưa xét máy móc, kệ hàng, cột.
- Số người khi không nhập (raSoat.soNguoiXuong) là giả định theo định mức m²/người trong cấu hình; kết quả TN-01, TN-03, TN-05, TN-07 phụ thuộc số này.
- Chưa rà soát: khoảng cách phòng cháy giữa các nhà, diện tích khoang cháy, giới hạn chịu lửa từng cấu kiện, hệ thống báo cháy / chữa cháy, đường cho xe chữa cháy, buồng thang không nhiễm khói.
- Kích thước cửa được coi là thông thuỷ (khấu trừ khuôn theo cấu hình khauTruKhuonCua).
