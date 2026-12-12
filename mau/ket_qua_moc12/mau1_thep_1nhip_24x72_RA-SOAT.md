# BÁO CÁO RÀ SOÁT THEO TIÊU CHUẨN – Xưởng cơ khí số 1

Lập ngày 12/12/2026. **Công cụ hỗ trợ**: giá trị "cần đối chiếu" là tham khảo; kỹ sư thiết kế và kỹ sư PCCC đối chiếu QCVN 06:2022/BXD + SĐ1:2023 và ký.

**Kết luận:** Phát hiện 1 lỗi và 0 cảnh báo; 34 mục đạt.

## Thông số rà soát
| Thông số | Giá trị | Nguồn |
|---|---|---|
| Nhóm nguy hiểm cháy theo công năng | F5.1 (gian sản xuất) | QCVN 06:2022 Bảng 6 |
| Hạng nguy hiểm cháy và cháy nổ gian xưởng | C | mặc định cấu hình |
| Bậc chịu lửa của nhà | IV | mặc định cấu hình (khung thép không bọc chống cháy) |
| Cấp nguy hiểm cháy kết cấu | S0 | mặc định cấu hình |
| Sprinkler toàn bộ | không | mặc định cấu hình |
| Diện tích gian xưởng (theo trục, trừ văn phòng) | 1728 m² | mô hình |
| Số người ca đông nhất ở gian xưởng | 87 | giả định 20 m²/người – NHẬP raSoat.soNguoiXuong ĐỂ CHÍNH XÁC |

## Lỗi (1)
| STT | Mã | Đối tượng | Vị trí | Tầng | Nội dung | Thực tế | Giới hạn | Căn cứ | Đề xuất |
|---|---|---|---|---|---|---|---|---|---|
| 1 | TN-06 | Vùng không có lối thoát | sát trục 12, giữa trục A–B | Tầng 1 | Vùng sàn khoảng 273 m² không có đường tới lối ra thoát nạn qua cửa đi mở bản lề (chỉ ra được qua CT2 (trục 11, ô A–B), CC1 (trục 13, ô A–B) – cửa cuốn / cửa trượt không được tính trên đường thoát nạn). | không có lối ra | ≥ 1 lối ra (≥ 2 nếu > 25 người hoặc > 1 000 m², hạng C) | QCVN 06:2022/BXD, 3.3.2, Phụ lục G (bảng cho nhà nhóm F5) (cần đối chiếu) | Thêm cửa thoát hiểm ra ngoài trên tường bao của vùng này, hoặc cửa đi mở bản lề (cửa ngách) trên vách ngăn / cạnh cửa trượt. [ô kienTruc.cua] |

## Cảnh báo (0)
Không có cảnh báo.

## Các mục đạt (34)
| Mã | Đối tượng | Vị trí | Tầng | Nội dung | Thực tế | Giới hạn |
|---|---|---|---|---|---|---|
| TN-01 | Gian xưởng – tầng 1 | toàn nhà | Tầng 1 | Số lối ra thoát nạn (cửa đi mở bản lề trên tường bao: 6×CTH1). Yêu cầu: hạng C, 87 người, 1728 m² (> 25 người hoặc > 1000 m² thì cần 2). Không tính 4 cửa cuốn / cửa trượt. | 6 | ≥ 2 |
| TN-02 | Gian xưởng – tầng 1 | toàn nhà | Tầng 1 | Hai lối ra xa nhau nhất: CTH1 (trục A, ô 2–3, tim cách trục 2 3000 mm) và CTH1 (trục B, ô 10–11, tim cách trục 10 3000 mm); đường chéo mặt bằng 76,4 m. | 53,76 m | ≥ 1/2 đường chéo = 38,2 m |
| TN-03 | Cửa CTH1 (6 cửa) | trục A, ô 2–3; trục A, ô 7–8; trục A, ô 10–11; trục B, ô 2–3; trục B, ô 6–7; trục B, ô 10–11 | Tầng 1 | Bề rộng thông thuỷ cửa thoát hiểm 1200 × 2400; gian xưởng 87 người > 50 | 1200 mm | ≥ 1200 mm |
| TN-04 | Cửa CTH1 (6 cửa) | trục A, ô 2–3; trục A, ô 7–8; trục A, ô 10–11; trục B, ô 2–3; trục B, ô 6–7; trục B, ô 10–11 | Tầng 1 | Chiều cao thông thuỷ cửa thoát hiểm | 2400 mm | ≥ 1900 mm |
| TN-05 | Cửa CTH1 (6 cửa) | trục A, ô 2–3; trục A, ô 7–8; trục A, ô 10–11; trục B, ô 2–3; trục B, ô 6–7; trục B, ô 10–11 | Tầng 1 | Chiều mở cửa thoát hiểm trên lối ra: mở ra ngoài | ra ngoài | mở ra ngoài (theo chiều thoát nạn) |
| TN-05 | Cửa CT1 | trục A, ô 6–7, tim cách trục 6 3000 mm | Tầng 1 | cửa trượt 4000 × 4000: không tính là lối ra thoát nạn (chỉ để vận chuyển). | không tính | — |
| TN-05 | Cửa CC1 | trục B, ô 9–10, tim cách trục 9 3000 mm | Tầng 1 | cửa cuốn 4000 × 4500: không tính là lối ra thoát nạn (chỉ để vận chuyển). | không tính | — |
| TN-05 | Cửa CC1 | trục 1, ô A–B, tim cách trục A 9000 mm | Tầng 1 | cửa cuốn 4000 × 4500: không tính là lối ra thoát nạn (chỉ để vận chuyển). | không tính | — |
| TN-05 | Cửa CC1 | trục 13, ô A–B, tim cách trục A 9000 mm | Tầng 1 | cửa cuốn 4000 × 4500: không tính là lối ra thoát nạn (chỉ để vận chuyển). | không tính | — |
| TN-07 | Gian xưởng – tầng 1 | toàn nhà | Tầng 1 | Tổng bề rộng 6 lối ra 7,2 m, bỏ lối ra lớn nhất còn 6,0 m; 87 người / 100 người mỗi mét. | 6,0 m | ≥ 0,87 m |
| TN-06 | Gian xưởng – tầng 1 | sát trục 5, giữa trục A–B | Tầng 1 | Điểm xa nhất trên sàn xưởng cách lối ra gần nhất 17,2 m (đo theo đường đi vòng qua tường, vách, khối văn phòng; lưới 250 mm). Giới hạn tra theo hạng C, bậc IV, S0, nhà 1 tầng. | 17,2 m | ≤ 80 m |
| TH-01 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Bề rộng vế (thang tới chỗ làm việc đơn lẻ (sàn thao tác)) | 900 mm | ≥ 700 mm |
| TH-02 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Chiều cao bậc (16 bậc chia đều 3000 mm) | 187,5 mm | 50–220 mm |
| TH-03 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Chiều rộng mặt bậc | 260 mm | ≥ 250 mm |
| TH-04 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Độ dốc vế (thang tới chỗ làm việc đơn lẻ (sàn thao tác)) | 35,8° | ≤ 45° |
| TH-05 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | 2h + b = 2 × 187,5 + 260 | 635 mm | 600–660 mm |
| TH-06 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Chiều rộng chiếu nghỉ (cao độ +1,500) | 1200 mm | ≥ bề rộng vế 900 mm |
| TH-07 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Thông thuỷ đầu người trên vế thang (tới vế trên, sàn, dầm, kèo, cầu trục) | 2688 mm | ≥ 2000 mm |
| TH-08 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Số bậc vế 1 | 8 | 3–18 |
| TH-08 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Số bậc vế 2 | 8 | 3–18 |
| LC-01 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Chiều cao lan can (thang thép) | 1100 mm | ≥ 1100 mm |
| LC-02 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Khe hở thông thuỷ giữa các thanh lan can (thanh ngang) | 473 mm | ≤ 500 mm |
| TH-09 | Thang T1 | giữa trục 1–2, giữa trục A–B | +0,000 → +3,000 | Thang / sàn đến +3,000 nằm trong vùng cầu trục 5 T chạy (nhịp A–B): khoảng tới mặt dưới cầu trục (≈ đỉnh ray +5,500) | 2500 mm | ≥ 2000 mm |
| CT-01 | Cầu trục 5 T (cauTruc[0]) | nhịp A–B | Gian xưởng | Đỉnh cầu trục +6,700 (ray +5,500 + Hk 1200) đến mặt dưới kèo / nách khung, nhỏ nhất cách trục A 0,8 m | 501 mm | ≥ 100 mm |
| CT-02 | Cầu trục 5 T (cauTruc[0]) | nhịp A–B, phía trục A | Gian xưởng | Mút cầu trục (B1 = 200) đến mặt trong cột trục A | 200 mm | ≥ 60 mm |
| CT-02 | Cầu trục 5 T (cauTruc[0]) | nhịp A–B, phía trục B | Gian xưởng | Mút cầu trục (B1 = 200) đến mặt trong cột trục B | 200 mm | ≥ 60 mm |
| CT-04 | Cửa CT1 | trục A, ô 6–7, tim cách trục 6 3000 mm | Tầng 1 | Đỉnh cửa +4,000 dưới mặt dưới dầm cầu trục +4,900 (ray +5,500 − cao ray − dầm 450) | 900 mm | ≥ 200 mm |
| CT-04 | Cửa CC1 | trục B, ô 9–10, tim cách trục 9 3000 mm | Tầng 1 | Đỉnh cửa +4,500 dưới mặt dưới dầm cầu trục +4,900 (ray +5,500 − cao ray − dầm 450) | 400 mm | ≥ 200 mm |
| CT-04 | Cửa CTH1 | trục A, ô 2–3, tim cách trục 2 3000 mm | Tầng 1 | Đỉnh cửa +2,400 dưới mặt dưới dầm cầu trục +4,900 (ray +5,500 − cao ray − dầm 450) | 2500 mm | ≥ 200 mm |
| CT-04 | Cửa CTH1 | trục A, ô 7–8, tim cách trục 7 3000 mm | Tầng 1 | Đỉnh cửa +2,400 dưới mặt dưới dầm cầu trục +4,900 (ray +5,500 − cao ray − dầm 450) | 2500 mm | ≥ 200 mm |
| CT-04 | Cửa CTH1 | trục A, ô 10–11, tim cách trục 10 3000 mm | Tầng 1 | Đỉnh cửa +2,400 dưới mặt dưới dầm cầu trục +4,900 (ray +5,500 − cao ray − dầm 450) | 2500 mm | ≥ 200 mm |
| CT-04 | Cửa CTH1 | trục B, ô 2–3, tim cách trục 2 3000 mm | Tầng 1 | Đỉnh cửa +2,400 dưới mặt dưới dầm cầu trục +4,900 (ray +5,500 − cao ray − dầm 450) | 2500 mm | ≥ 200 mm |
| CT-04 | Cửa CTH1 | trục B, ô 6–7, tim cách trục 6 3000 mm | Tầng 1 | Đỉnh cửa +2,400 dưới mặt dưới dầm cầu trục +4,900 (ray +5,500 − cao ray − dầm 450) | 2500 mm | ≥ 200 mm |
| CT-04 | Cửa CTH1 | trục B, ô 10–11, tim cách trục 10 3000 mm | Tầng 1 | Đỉnh cửa +2,400 dưới mặt dưới dầm cầu trục +4,900 (ray +5,500 − cao ray − dầm 450) | 2500 mm | ≥ 200 mm |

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
