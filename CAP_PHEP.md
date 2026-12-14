# PHẦN MỀM PHÂN LOẠI HỒ SƠ CẤP PHÉP XÂY DỰNG

> Tệp này là "bộ nhớ" của dự án con. Mỗi cuộc trò chuyện mới với Claude: đọc tệp này trước, rồi cập nhật mục **Tiến độ** và **Việc còn lại** sau mỗi bước.

## 1. Mục tiêu (anh Toản, 14/12/2026)

Làm một phần mềm giống phần mềm thiết kế PCCC đã làm: nhập **Giấy chứng nhận đăng ký đầu tư** vào là ra:

- **Hạng nguy hiểm cháy nổ** (A, B, C1–C4, D, E) của gian phòng và của nhà;
- **Cấp công trình** (đặc biệt, I, II, III, IV);
- **Quy mô dự án** (quan trọng quốc gia, nhóm A, B, C);
- **Dự án thuộc hồ sơ nào**: chỉ cần Báo cáo kinh tế - kỹ thuật, hay Báo cáo nghiên cứu khả thi; thẩm định tại cơ quan chuyên môn (miễn giấy phép) hay phải cấp giấy phép xây dựng; cơ quan có thẩm quyền; có thuộc diện thẩm định thiết kế PCCC không; danh mục hồ sơ cần chuẩn bị;

theo luật Việt Nam hiện hành, chủ yếu Luật Xây dựng 2025 và **Nghị định 217/2026/NĐ-CP**.

## 2. Kế hoạch (đã gửi anh, đang chờ duyệt và chọn dạng phần mềm)

### Đầu vào
- Giấy chứng nhận đăng ký đầu tư (PDF/Word): tự đọc tên dự án, mục tiêu/ngành nghề, địa điểm (trong KCN?), diện tích đất, công suất, tổng vốn đầu tư.
- Nhập thêm: danh sách nhà/công trình (công năng, số tầng, chiều cao, tổng diện tích sàn, nhịp lớn nhất, tầng hầm, khối tích), danh sách gian phòng (công năng, diện tích, chất cháy / tải trọng cháy, có chữa cháy tự động), chi phí bồi thường + tiền sử dụng đất (trừ khỏi tổng mức đầu tư).

### Quy tắc phân loại (mỗi dòng kết quả ghi điều, khoản căn cứ)
| Kết quả | Căn cứ |
|---|---|
| Hạng nguy hiểm cháy nổ gian phòng | QCVN 06:2022/BXD + SĐ1:2023, Bảng C.1 (C1 > 2200, C2 1401–2200, C3 181–1400, C4 1–180 MJ/m²); gợi ý theo C.3.2 |
| Hạng nguy hiểm cháy nổ của nhà | QCVN 06 mục C.2 (ngưỡng 5 % / 200 m², ngoại lệ 25 % + chữa cháy tự động; C: 5 %/10 %, 3500 m²; D: 5000 m²) |
| Cấp công trình | TT 34/2026/TT-BXD: cấp cao nhất giữa Phụ lục I (công suất, mức quan trọng) và Phụ lục II Bảng 2 (nhà: cao ≤6/>6–28/>28–75/>75–H*; tầng 1/2–7/8–24/25–50/>50; sàn <1/1–10/>10–30/>30 nghìn m²; nhịp <15/15–<50/50–<100/100–200/>200; ngầm…); dự án nhiều nhà → nhà cấp cao nhất (Điều 3) |
| Nhóm dự án | Luật Đầu tư công 58/2024 Điều 8–11 (ngưỡng trong cấu hình, cần đối chiếu bản hợp nhất 2026) |
| BC KTKT hay BCNCKT | NĐ 217 Điều 27 khoản 2 (TMĐT ≤ 40 tỷ không gồm bồi thường, GPMB, tiền SDĐ; tôn giáo; sửa chữa bảo trì nhóm C…), khoản 3 |
| Thẩm định tại cơ quan chuyên môn | NĐ 217 Điều 32, 33; Phụ lục IV (công trình ảnh hưởng lớn an toàn cộng đồng, phần lớn cấp II trở lên; công nghiệp II.1–II.7 cấp II trở lên) |
| Miễn / cấp giấy phép xây dựng | Luật XD 135/2025 Điều 43 khoản 2 (a–h, đặc biệt e: đã thẩm định BCNCKT tại CQCM), khoản 3 thông báo khởi công |
| Cơ quan cấp phép | NĐ 217 Điều 53 (Ban QL KCN; UBND cấp xã cấp III, IV; Sở XD còn lại; theo công trình cấp cao nhất) |
| Thời gian thẩm định | NĐ 217 Điều 37 (12–25 ngày làm việc theo nhóm và cấp I) |
| Thẩm định thiết kế PCCC | NĐ 105/2025 Phụ lục III (mục 9d: SX hạng A,B ≥ 7000 m³ hoặc ≥ 1000 m²; C ≥ 15000 m³ hoặc ≥ 2000 m²; D,E ≥ 30000 m³ hoặc ≥ 10000 m²; mục 10 kho A,B,C ≥ 15000 m³ hoặc ≥ 2000 m²); lồng ghép với thẩm định BCNCKT theo NĐ 217 Điều 74 |
| Cơ sở PCCC, bảo hiểm cháy nổ | NĐ 105/2025 Phụ lục I, II, VII |
| Mật độ xây dựng (kiểm tra thêm) | QCVN 01:2021 mục 2.5.3 (70 %, 60 % khi > 5 sàn SX); thay bằng QCVN 01:2026 từ 01/01/2027 |
| Danh mục hồ sơ | NĐ 217 Điều 35 (thẩm định), Điều 57 (GPXD mới); mẫu PC11 (thẩm định PCCC) |

### Cách làm (đề xuất, chờ anh chọn)
- Phương án đề xuất: C# trong repo này – thư viện quy tắc (netstandard2.0), lệnh CLI `capphep`, hộp thoại nhập liệu, xuất Word/PDF. Phương án khác: trang web chạy trình duyệt.
- Mọi ngưỡng, danh mục để trong tệp cấu hình JSON có ghi nguồn → luật đổi chỉ sửa cấu hình.
- Test: 10 ví dụ Phụ lục III TT 34/2026 phải ra đúng cấp; 5 hồ sơ mẫu (xưởng trong KCN, ngoài KCN, dự án < 40 tỷ, kho hóa chất hạng A, văn phòng cao tầng).
- Kết quả hạng cháy nổ là gợi ý, kỹ sư PCCC xác nhận.

## 3. Văn bản pháp lý đã nạp

Tất cả ở [`tai-lieu/phap-ly/`](tai-lieu/phap-ly/README.md) (bản gốc + bản .md để tìm kiếm), bản sao trong Library dự án (`/mnt/project-files/tai-lieu/`):

- Luật Xây dựng 135/2025/QH15
- Nghị định 217/2026/NĐ-CP
- Thông tư 34/2026/TT-BXD (cấp công trình) + Phụ lục I, II, III tách riêng
- QCVN 06:2022/BXD + Sửa đổi 1:2023 (bản đầy đủ .txt là bản chính; .docx là văn bản sửa đổi)
- QCVN 01:2021/BXD (TT 01/2021/TT-BXD)
- Nghị định 105/2025/NĐ-CP (PCCC) + Phụ lục I–VII + mẫu PC01–PC23 (`ND-105-2025-PCCC/`)
- Luật Đầu tư công 58/2024/QH15

Còn thiếu / cần đối chiếu: bản hợp nhất Luật Đầu tư công 2026 (81/VBHN-VPQH); QCVN 01:2026/BXD (TT 46/2026, hiệu lực 01/01/2027); phần mềm PCCC cũ của anh để làm giao diện giống (chưa tìm thấy, có thể ở Desktop "PCCC XINWEI…").

## 4. Tiến độ

| Ngày | Việc | Kết quả |
|---|---|---|
| 14/12/2026 | Đọc repo, tra cứu NĐ 217, TT 34, lập kế hoạch | Kế hoạch gửi anh, chờ duyệt |
| 14/12/2026 | Nạp văn bản pháp lý anh gửi vào `tai-lieu/phap-ly/` | 7 nhóm văn bản, nhánh `claude/project-thread-dz06ku` |

## 5. Việc còn lại

1. Anh duyệt kế hoạch và chọn dạng phần mềm (Windows C# hay web).
2. Chuyển các bảng (TT 34 Phụ lục I, II; NĐ 217 Phụ lục IV; NĐ 105 Phụ lục I, II, III, VII; QCVN 06 Phụ lục C; Luật ĐTC Điều 8–11) sang tệp cấu hình JSON có ghi nguồn.
3. Viết bộ quy tắc + test (ví dụ Phụ lục III TT 34).
4. Đọc Giấy chứng nhận đăng ký đầu tư (PDF/Word) tự động.
5. Giao diện nhập liệu + xuất báo cáo Word/PDF.
6. Chạy thử 5 hồ sơ mẫu, mở PR.
