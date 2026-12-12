# Báo cáo chạy thử kết nối ETABS API (mốc 11)

Trạng thái: **phần 1 xong (bộ giả lập, đám mây); phần 2 chờ chạy trên máy Windows có ETABS** theo `HUONG_DAN_ETABS_API.md` mục 4
(`tools\chay_thu_etabs.ps1`). Kết quả là công cụ hỗ trợ thiết kế – kỹ sư có chứng chỉ kiểm tra và ký.

## 1. Chạy với bộ giả lập ETABS (12/12/2026)

Bộ giả lập `src/NhaXuong.EtabsGiaLap` biên dịch thành `ETABSv1.dll` cùng tên lớp, hàm, tham số như CSI OAPI, nên lệnh chạy **đúng mã**
sẽ dùng với ETABS thật (`OApiPhanChieu` nạp DLL theo đường dẫn, gọi hàm theo tên tham số). Bộ giả lập có bộ giải khung không gian riêng
(12 bậc tự do, trục địa phương theo quy ước ETABS, khớp khử tĩnh, tải hình thang theo phương tổng thể) – độc lập với bộ giải khung phẳng
của phần mềm – nên phép so dưới đây kiểm tra được **toàn bộ chuỗi dựng mô hình qua API** (toạ độ, tiết diện, góc xoay, khớp, gối, tải, đảo
chiều I–J, đọc kết quả, ghép đầu thanh). "Thiết kế" của bộ giả lập chỉ là kiểm tra ứng suất đơn giản: các tỉ số ETABS ở đây không có ý nghĩa
kỹ thuật, chỉ để thử luồng tự chọn – đồng bộ – cập nhật.

Đầu vào: `mau/ket_qua_moc8/<mẫu>_KC_A1_DA-THIET-KE.json` (tiết diện đã tính mốc 7). Kết quả: `mau/ket_qua_moc11/gia_lap/`.

| Mẫu | Mô hình qua API | Khung phẳng: sai số lớn nhất N/V/M · u · R | Không gian: khung điển hình | Thiết kế + đồng bộ (giả lập) | Thời gian |
|---|---|---|---|---|---|
| 1 – thép 24×72 | 791 nút, 1318 thanh, 36 tầng, 15 TH, 594 tổ hợp, 11 338 tải thanh | 2,8e-10 · 9,9e-11 · 3,2e-11 – TRÙNG | khung 7: 6,2e-9 – TRÙNG; khung 1, 13 (đầu hồi) lệch do không gian | tự chọn cột biên, kèo, hội tụ 2 vòng; ghi `_ETABS-CAP-NHAT.json` | 7 s |
| 2 – thép 2×30×120 | 2678 nút, 4320 thanh, 55 tầng, 20 TH, 8142 tổ hợp, 37 150 tải thanh | (chạy không gian) | khung 9: 9,4e-8 – TRÙNG | tự chọn cột biên, cột giữa, kèo, hội tụ 2 vòng | 25 s |
| 3 – BTCT 18×54 + VP | 557 nút, 892 thanh, 29 tầng, 15 TH, 192 tổ hợp | 9,4e-8 · 8,7e-10 · 4,0e-9 – TRÙNG | khung 7: 5,7e-8 – TRÙNG | thép yêu cầu cột / dầm (As) so với thép đã bố trí | 3 s |

Cân bằng tổng tải mô hình + tổng phản lực: dư ≤ 1,3e-6 kN mọi trường hợp (mẫu 2, tổng tải hàng nghìn kN; mẫu 1, 3 ≤ 3e-7 kN – mục 1 từng báo cáo).
Kết luận phần 1: dựng mô hình qua API cho cùng sơ đồ với bộ giải phần mềm (khung phẳng trùng tới sai số máy); luồng thiết kế – tự chọn –
đồng bộ – ghi mô hình cập nhật chạy hết cho cả 3 mẫu.

## 2. Chạy với ETABS thật (chờ người dùng)

Chạy `powershell -ExecutionPolicy Bypass -File tools\chay_thu_etabs.ps1 -Etabs "<thư mục ETABS>"` rồi gửi lại thư mục `chay_thu_etabs\<ngày giờ>\`.
Điền bảng sau từ `etabs\*_ETABS-BAO-CAO.md`:

| Hạng mục | Kỳ vọng | Kết quả ETABS |
|---|---|---|
| Phiên bản ETABS / API | 22 trở lên | |
| B1 khung phẳng: cân bằng | dư ≈ 0 | |
| B1 khung phẳng: nội lực, chuyển vị, phản lực | TRÙNG (≤ 2 %; với `boBienDangTruot` thường < 0,1 %) | |
| B2 không gian: khung điển hình | TRÙNG | |
| B2 tỉ số thép ETABS cột biên / kèo (AISC) | cùng cỡ hệ số TCVN (khác tiêu chuẩn) | |
| B2 tiết diện ETABS chọn cột biên / kèo | gần tiết diện phần mềm (±15 % diện tích) | |
| Cảnh báo lớp giao tiếp | không có, hoặc chỉ hàm tuỳ chọn | |
| Thời gian dựng + phân tích + thiết kế | | |
