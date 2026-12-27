# PHẦN MỀM PHÂN LOẠI HỒ SƠ CẤP PHÉP XÂY DỰNG

> Tệp này là "bộ nhớ" của dự án con. Mỗi cuộc trò chuyện mới với Claude: đọc tệp này trước, rồi cập nhật mục **Tiến độ** và **Việc còn lại** sau mỗi bước.

## 1. Mục tiêu (anh Toản, 14/12/2026)

Làm một phần mềm giống phần mềm thiết kế PCCC đã làm: nhập **Giấy chứng nhận đăng ký đầu tư** vào là ra:

- **Hạng nguy hiểm cháy nổ** (A, B, C1–C4, D, E) của gian phòng và của nhà;
- **Cấp công trình** (đặc biệt, I, II, III, IV);
- **Quy mô dự án** (quan trọng quốc gia, nhóm A, B, C);
- **Dự án thuộc hồ sơ nào**: chỉ cần Báo cáo kinh tế - kỹ thuật, hay Báo cáo nghiên cứu khả thi; thẩm định tại cơ quan chuyên môn (miễn giấy phép) hay phải cấp giấy phép xây dựng; cơ quan có thẩm quyền; có thuộc diện thẩm định thiết kế PCCC không; danh mục hồ sơ cần chuẩn bị;

theo luật Việt Nam hiện hành, chủ yếu Luật Xây dựng 2025 và **Nghị định 217/2026/NĐ-CP**.

## 2. Kế hoạch (anh đã duyệt 14/12/2026, chọn bản Windows C#)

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
| Thẩm định thiết kế PCCC | NĐ 105/2025 Phụ lục III, **thay bởi NĐ 347/2026/NĐ-CP** (ban hành 08/09/2026, hiệu lực 15/09/2026; ngưỡng công nghiệp giữ nguyên, ngưỡng dân dụng đã cập nhật trong `quy_tac.json`) (mục 9d: SX hạng A,B ≥ 7000 m³ hoặc ≥ 1000 m²; C ≥ 15000 m³ hoặc ≥ 2000 m²; D,E ≥ 30000 m³ hoặc ≥ 10000 m²; mục 10 kho A,B,C ≥ 15000 m³ hoặc ≥ 2000 m²); lồng ghép với thẩm định BCNCKT theo NĐ 217 Điều 74 |
| Cơ sở PCCC, bảo hiểm cháy nổ | NĐ 105/2025 Phụ lục I, II, VII |
| Mật độ xây dựng (kiểm tra thêm) | QCVN 01:2021 mục 2.5.3 (70 %, 60 % khi > 5 sàn SX); thay bằng QCVN 01:2026 từ 01/01/2027 |
| Danh mục hồ sơ | NĐ 217 Điều 35 (thẩm định), Điều 57 (GPXD mới); mẫu PC11 (thẩm định PCCC) |

### Cách làm (đã chốt)
- C# trong repo này – thư viện quy tắc (netstandard2.0), lệnh CLI `capphep`, hộp thoại nhập liệu, xuất Word/PDF. Phương án khác: trang web chạy trình duyệt.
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

Còn thiếu / cần đối chiếu: văn bản gốc NĐ 347/2026 (mới tra trên mạng, chưa có .docx trong repo); bản hợp nhất Luật Đầu tư công 2026 (81/VBHN-VPQH); QCVN 01:2026/BXD (TT 46/2026, hiệu lực 01/01/2027); phần mềm PCCC cũ của anh để làm giao diện giống (chưa tìm thấy, có thể ở Desktop "PCCC XINWEI…").

## 4. Tiến độ

| Ngày | Việc | Kết quả |
|---|---|---|
| 14/12/2026 | Đọc repo, tra cứu NĐ 217, TT 34, lập kế hoạch | Kế hoạch gửi anh, chờ duyệt |
| 14/12/2026 | Nạp văn bản pháp lý anh gửi vào `tai-lieu/phap-ly/` | 7 nhóm văn bản, nhánh `claude/project-thread-dz06ku` |
| 14/12/2026 | Anh duyệt kế hoạch, chọn bản Windows | |
| 14/12/2026 | Cấu hình JSON có nguồn + bộ quy tắc `CapPhep.Core` | cấp công trình, hạng cháy nổ, nhóm dự án, BC KTKT/BCNCKT, thẩm định, GPXD, PCCC, mật độ, danh mục hồ sơ |
| 14/12/2026 | Đọc GCN (`DocGiayChungNhan`), đọc tệp + xuất Word (`CapPhep.TepTin`) | 2 GCN mẫu đã ẩn danh trong `tests/CapPhep.Tests/MauGcn` |
| 14/12/2026 | CLI `capphep`, chương trình Windows `CapPhep.UngDung` (OCR Windows cho GCN scan), `CapPhep.sln`, `capphep.ps1` | build OK trên Linux; **chưa chạy thử giao diện trên Windows** |
| 14/12/2026 | Kiểm thử | 53 bài đạt (ví dụ TT 34 PL III, C.2 QCVN 06, kịch bản dự án, đọc GCN, 3 hồ sơ mẫu `mau/cap_phep`) |

| 14/12/2026 | Chạy trên máy anh: OCR Windows không có tiếng Việt (mất dấu, đọc 0 mục) → chuyển sang Tesseract + `vie.traineddata` (tải khi build); bộ đọc GCN tìm nhãn trên bản bỏ dấu | GCN thật đọc đủ 8 mục trên máy anh (~18 giây/3 trang); 55 bài kiểm thử đạt |
| 14/12/2026 | Gói tự chứa (.NET, tessdata, VC++ DLL); kiểm tra chính tả tiếng Việt offline (`CapPhep.Core.ChinhTa`) | "thành phố", "Gia Bình II"… tự sửa; chữ nghi ngờ tô đỏ |
| 14/12/2026 | Trang 3 tự phân loại khi mở; nhà xưởng mẫu (3 tầng, cao 25 m, 80 × 150 m) tô cam đến khi nhập số thật; trang 2 ghi rõ Rộng/Dài là của từng nhà, nút Thêm xưởng/kho/văn phòng/nhà khác, Nhân bản, Xóa | đã chạy trên máy anh |
| 14/12/2026 | **Xuất bộ hồ sơ Word** (`CapPhep.TepTin/XuatBoHoSo.cs`, nút ở thanh công cụ và trang 3, CLI `--hoso`): chọn văn bản theo kết quả phân loại, điền sẵn; **chữ đỏ = phần mềm tự điền (anh yêu cầu để kiểm tra), nền vàng = còn thiếu**; trang 1 thêm MSDN, địa chỉ, người đại diện, chức vụ, điện thoại, cơ quan cấp GCN, tiến độ, thời hạn, đơn vị tư vấn (đọc từ GCN nếu có) | 88 bài kiểm thử đạt |
| 15/12/2026 | Trang 2 tự hiện **hạng cháy nổ** (tính từ gian phòng, hoặc gợi ý theo ngành VSIC của GCN, tô cam); nút **tạo gian phòng gợi ý theo ngành** (khu sản xuất chính = toàn bộ sàn, khu hàn/nhiệt luyện D, khu sơn, kho C – `gianPhongMau` trong `nganh_vsic.json`); **tính tải trọng cháy riêng** q = Σ(G×Q)/S, S ≥ 10 m² (`tai_trong_chay.json`: nhiệt trị tham khảo theo cách tính SP 12.13130, QCVN 06 C.3.1 cho tham khảo tài liệu chuẩn) → C1–C4 theo Bảng C.1; cột "Hạng phần mềm tính" từng gian | 92 bài kiểm thử đạt |
| 15/12/2026 | **Danh mục hồ sơ theo mẫu anh** (STT – Tên hồ sơ – Phiên bản – Ghi chú): `danh_muc_ho_so.json` (NĐ 217 Đ35 k2, Mẫu 04/05 mục II, Đ55–57; NĐ 105 Đ9 k4; Luật XD Đ43 k3) + mục thực tế của anh; bảng ở trang 3 và tệp Word riêng từng bộ; mọi văn bản ghi GCN đủ "mã số – cơ quan cấp – ngày cấp" (đọc thêm ngày cấp lần đầu/thay đổi) bằng chữ đỏ | 95 bài kiểm thử đạt; **chưa đóng gói zip theo yêu cầu anh** |
| 15/12/2026 | Anh gửi 3 mẫu (thẩm tra TKCS, thuyết minh TKTC, BCNCKT – chỉ tham khảo bố cục, hồ sơ khách hàng không lưu vào repo). Thêm xuất Word: **Báo cáo kết quả thẩm tra thiết kế trong BCNCKT (Mẫu 02 PL I NĐ 217)**, **Báo cáo kết quả thẩm tra thiết kế triển khai sau (Mẫu 11 PL I)**, **Thuyết minh thiết kế bản vẽ thi công** (NĐ 217 Đ23, Đ22 k2, Đ24; 10 phần: chung, kiến trúc, kết cấu, điện, điện nhẹ, cấp thoát nước, thông gió, PCCC có bảng hạng gian phòng, chỉ dẫn kỹ thuật/bảo trì, danh mục bản vẽ); khung BCNCKT viết lại theo bố cục mẫu (hạ tầng, công nghệ, nhân lực, từng hạng mục, tiêu chuẩn, giải pháp điện/nước/HVAC, môi trường, cơ cấu tổng mức). Danh mục quy chuẩn, tiêu chuẩn theo bộ môn trong `tieu_chuan_ap_dung.json` (tham khảo, kiểm hiệu lực). Thẩm tra "bắt buộc" khi Luật XD Đ26 k5 (thẩm định PCCC hoặc thẩm định tại CQCM) | 97 bài kiểm thử đạt |
| 15/12/2026 | Bỏ nút Phân loại (F5), Xuất Word, Xuất Markdown (a3f31b5). **Xem trước bộ hồ sơ**: nút "👁 Xem trước bộ hồ sơ" (thanh công cụ, trang 3) lập vào thư mục tạm rồi mở cửa sổ: trái là danh sách văn bản, bấm văn bản nào thì phải hiện bản xem (`XemTruocWord`: docx → RTF giữ chữ đỏ, nền vàng, đậm, bảng), có nút Mở bằng Word, Lưu bộ hồ sơ; sau khi Xuất bộ hồ sơ cũng mở cửa sổ này | 98 bài kiểm thử đạt |
| 15/12/2026 | Trang 3: bảng danh mục hồ sơ chia đôi, **khung xem trước ngay bên dưới**: bấm dòng nào có 👁 (văn bản phần mềm lập được: Mẫu 01/04/05, thuyết minh BCNCKT/KTKT, thẩm tra Mẫu 02/11, thuyết minh TKTC, PC11, đơn GPXD, thông báo khởi công; dòng tiêu đề bộ = danh mục bộ đó) thì hiện văn bản; mục `vanBan` trong `danh_muc_ho_so.json` | 101 bài kiểm thử đạt |
| 15/12/2026 | 4 việc anh duyệt: (1) cửa sổ xem bộ hồ sơ có bảng **Điền / sửa**: sửa thông tin chữ đỏ (ghi luôn vào trang 1), điền ô vàng (gom theo gợi ý, `HoSoDuAn.DienThem`, lập lại thành chữ đỏ ở mọi chỗ), bấm Áp dụng lập lại cả bộ vào đúng thư mục (`XuatBoHoSo.XuatVao`); (2) cột **Đã có** trong danh mục trang 3, đếm đã có/còn thiếu, lưu `HoSoDuAn.DaCo` (mã ổn định bộ|nguồn#thứ tự), Word danh mục ghi "✓ Đã có"; (3) **Xuất PDF cả bộ** bằng Word có sẵn (COM) hoặc LibreOffice, gộp một tệp bằng PdfPig; (4) **tự lưu** (đang mở .json thì ghi đè, chưa có thì %AppData%\CapPhep\tu_luu) khi phân loại, xuất, đóng; menu **Gần đây** | 104 bài kiểm thử đạt; PDF qua Word chưa chạy thử trên Windows |
| 15/12/2026 | Đổi tên hiển thị: dải tên trên cùng (chữ vàng cam cỡ 16 trên nền xanh đậm) + thanh tiêu đề, đọc từ `thuong_hieu.json` cạnh CapPhep.exe (tên, liên hệ của anh – **không commit vào repo công khai**, chỉ có trong bản cài). Kéo thả GCN/hồ sơ vào cửa sổ để mở; Ctrl+O mở, Ctrl+S lưu đè hồ sơ .json đang mở | 101 bài kiểm thử đạt |

### Cấu trúc mã

- `src/CapPhep.Core/CauHinh/*.json`: mọi ngưỡng theo luật, có ghi nguồn (nhúng vào dll; đặt bản sửa vào thư mục `CauHinh` cạnh exe để ghi đè).
- `src/CapPhep.Core/QuyTac/`: `XacDinhCapCongTrinh`, `XacDinhHangChayNo`, `PhanLoaiDuAn` (luồng chính).
- `src/CapPhep.Core/DocTep/DocGiayChungNhan.cs`: tách thông tin từ chữ của GCN.
- `src/CapPhep.TepTin/`: lấy chữ từ .pdf/.docx/.txt, xuất Word; `XuatBoHoSo` + `VanBanWord` lập bộ hồ sơ (đánh dấu «đỏ» ‹vàng› ⟦đậm⟧ ⟨nghiêng⟩).
- `src/CapPhep.Cli/`: `capphep docgcn <gcn> -o ho_so.json`, `capphep phanloai ho_so.json --docx kq.docx`.
- `src/CapPhep.UngDung/`: WinForms 3 trang (GCN, công trình + gian phòng, kết quả). OCR: Tesseract tiếng Việt (`tessdata/vie.traineddata`, gói NuGet Tesseract 5.2.0, cần VC++ 2015–2022 x64), dự phòng `Windows.Media.Ocr`. `CapPhep.exe --ocr gcn.pdf ra.txt` để thử OCR không cần giao diện.
- Đóng gói: `.\capphep.ps1` → `phat-hanh\CapPhep\CapPhep.exe`.

### Yêu cầu cố định của anh (14/12/2026)
**Bộ đọc tiếng Việt phải chạy được trên mọi máy Windows 10/11 64-bit mà không cài thêm gì.** Gói phát hành (`capphep.ps1`) vì vậy:
- tự chứa .NET 8 (self-contained, không dùng single-file vì Tesseract nạp DLL gốc từ thư mục `x64`);
- kèm `tessdata\vie.traineddata` (OCR tiếng Việt, không dựa vào gói ngôn ngữ của Windows);
- kèm `msvcp140.dll`, `vcruntime140.dll`, `vcruntime140_1.dll` (Tesseract cần) ở thư mục gốc và `x64`;
- không cần quyền Administrator; giải nén `CapPhep.zip` ở đâu cũng chạy.
Khi sửa phần OCR hoặc đóng gói, phải giữ đủ các điều trên.

**Mẫu, danh mục anh gửi chỉ để tham khảo cách trình bày (15/12/2026).** Thành phần hồ sơ, mẫu đơn, tờ trình phải theo văn bản pháp luật hiện hành; khi luật hoặc mẫu thay đổi thì cập nhật theo quy định mới (sửa `CauHinh/danh_muc_ho_so.json` và mẫu trong `XuatBoHoSo.cs`, ghi nguồn). Mục lấy từ mẫu của anh mà luật không yêu cầu thì ghi "Theo thực tế hồ sơ". Chưa đóng gói zip khi anh chưa bảo.

**Cập nhật phần mềm trên máy công ty (15/12/2026):** máy công ty cài tại `C:\Users\ADMIN\Documents\CAP PHEP XAY DUNG\CapPhep`. Mỗi lần sửa xong: publish self-contained vào `/mnt/project-files/phan-mem/ban-moi-nhat/CapPhep` (không zip, ghi `PHIEN_BAN.txt` = commit + giờ), rồi báo điều phối (luồng này không nhắn trực tiếp được luồng "Cập nhật phần mềm trên máy công ty") danh sách tệp thay đổi so với bản đang cài để chép đè và mở lại. **Bản đang cài trên máy công ty: d4e65e2** (15/12/2026, có xem trước bộ hồ sơ). Sau khi chép chạy `Get-ChildItem <thư mục> -Recurse | Unblock-File` để Windows không chặn.

### Bộ hồ sơ xuất ra (theo kết quả phân loại)
| Văn bản | Khi nào | Mẫu / căn cứ |
|---|---|---|
| 00 Danh mục bộ hồ sơ | luôn | tóm tắt kết quả, danh sách tệp, hồ sơ cần chuẩn bị thêm, cách kiểm tra |
| 01 Kết quả phân loại | luôn | báo cáo phân loại có căn cứ |
| Văn bản đề nghị thẩm định BC KTKT + khung thuyết minh BC KTKT | chỉ lập BC KTKT | Mẫu 04 PL I NĐ 217; Luật XD Đ25, NĐ 217 Đ30 k1 (a–q) |
| Tờ trình thẩm định BCNCKT | BCNCKT thẩm định tại cơ quan chuyên môn | Mẫu 01 PL I NĐ 217 |
| Văn bản đề nghị thẩm định BCNCKT + khung thuyết minh BCNCKT | lập BCNCKT | Mẫu 05 PL I NĐ 217; Luật XD Đ24 k2, NĐ 217 Đ29 k2 |
| Báo cáo kết quả thẩm tra thiết kế trong BCNCKT | lập BCNCKT (bắt buộc khi Luật XD Đ26 k5) | Mẫu 02 PL I NĐ 217 |
| Thuyết minh thiết kế bản vẽ thi công | luôn | NĐ 217 Đ23, Đ22 k2, Đ24; Luật XD Đ65; tiêu chuẩn từ `tieu_chuan_ap_dung.json` |
| Báo cáo kết quả thẩm tra thiết kế triển khai sau (BC KTKT: thiết kế một bước) | luôn | Mẫu 11 PL I NĐ 217; Luật XD Đ29 k3 |
| Đề nghị thẩm định thiết kế PCCC | có nhà thuộc diện thẩm định PCCC | Mẫu PC11 NĐ 105/2025, Đ9 k4 |
| Đơn đề nghị cấp GPXD | không miễn phép | Mẫu 01 PL II NĐ 217 (1 nhà: mục 4.1/4.5; nhiều nhà: mục 4.7 Dự án); tài liệu kèm theo Đ57 k1 |
| Thông báo khởi công | luôn (trừ trường hợp đặc biệt Đ43 k2 a) | Luật XD Đ43 k3, Đ48 k1 đ; **NĐ 217 không có mẫu** – soạn theo nội dung luật; miễn phép thì kèm hồ sơ tương ứng hồ sơ GPXD |

### Bảo mật hồ sơ khách hàng
Repo công khai: **không commit** bản gốc GCN, đơn thẩm định, tên công ty thật. Bản gốc chỉ để trong thư mục dự án riêng (`/mnt/project-files/ho-so-mau/`). Dữ liệu mẫu trong repo đã ẩn danh ("CÔNG TY TNHH MẪU A/B/C").

## 5. Việc còn lại

1. Anh dùng thử bản mới (gói zip trong thread, chạy ở máy công ty); sửa lỗi theo phản hồi. Còn một dòng rác OCR "4 AẠ . | 2599" ở khung chữ bên trái.
2. Đối chiếu: bản gốc NĐ 347/2026 (Phụ lục III mới); bản hợp nhất Luật ĐTC 81/VBHN-VPQH; nhà ăn có tính là "nhà hàng" trong Phụ lục III PCCC không.
3. NĐ 105 Phụ lục I, II, VII (cơ sở thuộc diện quản lý PCCC, bảo hiểm cháy nổ bắt buộc): chưa đưa vào kết quả.
4. Hồ sơ mẫu thêm: kho hóa chất hạng A, văn phòng cao tầng ngoài KCN.
5. Xuất PDF (hiện có Word, Markdown). Bộ hồ sơ: anh kiểm tra nội dung các mẫu; thẩm quyền PCCC (Cục C07 hay Công an tỉnh) đang ghi gợi ý Công an tỉnh; thông báo khởi công dùng mẫu địa phương nếu có.
6. Giao diện giống phần mềm PCCC cũ của anh (cần anh chỉ chỗ để).
7. QCVN 01:2026 có hiệu lực 01/01/2027: cập nhật ngưỡng mật độ.
