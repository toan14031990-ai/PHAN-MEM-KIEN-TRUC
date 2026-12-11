# TIẾN ĐỘ

## Mốc 1 – Nền móng (hoàn thành, chờ kỹ sư soát bản vẽ)

### Đã làm
- **Solution .NET** 4 project: `NhaXuong.Core` (netstandard2.0), `NhaXuong.Drawing` (net48 + net8.0), `NhaXuong.Cli` (net8.0), `NhaXuong.Tests` (xUnit, 65 test, đều đạt).
- **Mô hình trung tâm** lưu JSON, `schemaVersion` = `1.0`: công trình (tên, địa điểm, vùng gió, dạng địa hình, cốt nền), khối nhà (loại khung, nhịp, bước cột hoặc tự chia, cao độ đỉnh cột, độ dốc mái, cửa trời, trục phụ, khe nhiệt, bao che), cầu trục (nhịp đặt, số lượng, sức nâng, Lk, chế độ làm việc, đỉnh ray, λ, vai cột, dầm cầu trục), khối văn phòng (phạm vi theo trục, số tầng, chiều cao tầng), lớp khai báo cột/dầm/kèo/sàn/tường/cửa/mái (chưa dùng).
- **Quy tắc tự động**
  - Tên trục: ngang 1, 2, 3…; dọc A, B, C… bỏ I và O, quá Z thì AA, AB…; trục phụ 1a, 1b… và A', A''….
  - Tự chia bước đều từ tổng chiều dài + bước mong muốn; cảnh báo bước lệch 6 / 7,5 / 9 / 12 m hoặc không chẵn 100 mm. Cảnh báo nhịp không theo mô đun 3 m (≤ 18 m) / 6 m (> 18 m).
  - Cột biên (mép ngoài trùng trục), cột giữa, cột hồi (chia đều mỗi nhịp theo bước cột hồi tối đa), cột đôi tại khe nhiệt, cột khối văn phòng tại giao trục chưa có cột. Khung BTCT: tâm cột khung đầu hồi lùi 500 mm.
  - Khe nhiệt: tự động / theo khai báo / không; giới hạn lấy từ cấu hình kèm ghi nguồn, cảnh báo đoạn vượt giới hạn và bề rộng vượt giới hạn ngang.
  - Kiểm tra dữ liệu nhập: thông báo tiếng Việt kèm đường dẫn ô (`khoiNha.nhip[1]`, `cauTruc[0].caoDoDinhRay`…), cả lỗi kiểu dữ liệu JSON (nói rõ ô phải là số / lựa chọn nào hợp lệ) và lỗi cú pháp (dòng, cột).
- **Bản vẽ**: tờ A1 *MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT*, tự chọn 1:100/1:200 và tự chọn bố cục (bảng bên phải hoặc dải dưới), đầu trục tròn hai đầu mỗi trục, kích thước 3 lớp phía dưới và trái (chi tiết – trục – tổng), 2 lớp phía trên và phải, ký hiệu cột theo loại khung (thép: chữ I, BTCT: chữ nhật tô đặc) kèm mã C1…C4, tim ray cầu trục, khe nhiệt, ranh giới văn phòng, bảng ghi chú, bảng ký hiệu cột (có số lượng), bảng thông số chính, khung tên theo bố cục TCVN 5571 (thông tin công ty và người ký lấy từ cấu hình).
- **Tự kiểm tra trình bày** sau mỗi lần xuất: chữ chồng chữ, chữ kích thước đè đường kích thước khác, chữ tràn khung. CLI in kết quả và trả mã 3 nếu có vấn đề. Ảnh PNG render bằng `tools/ve_png.py` và đã được soát bằng mắt cho cả 3 mẫu.

### Kết quả 3 mẫu (`mau/ket_qua/`)
| Mẫu | Tỷ lệ | Cột | Ghi chú |
|---|---|---|---|
| 1. Thép 1 nhịp 24 × 72 m, bước 6 m, cầu trục 5 T | 1:200 | 32 (26 C1, 6 C3) | Không cần khe nhiệt (72 m < 200 m) |
| 2. Thép 2 nhịp 2 × 30 × 120 m, cầu trục 10 T | 1:200 | 78 (44 C1, 22 C2, 12 C3) | Khe nhiệt **theo khai báo** tại trục 11 (xem quyết định 3) |
| 3. BTCT 18 × 54 m + văn phòng 2 tầng | 1:100 | 30 (22 C1, 4 C3, 4 C4) | Khe nhiệt **tự động** tại trục 5 vì 54 m > 48 m |

### Quyết định
1. **Lớp vẽ nhắm net48 + net8.0, không phải netstandard2.0.** netDxf 2023.11.10 (bản mới nhất) chỉ phát hành cho net48 và net6.0, nên `NhaXuong.Drawing` build hai đích, vẫn nạp được vào AutoCAD đời cũ và AutoCAD/Revit 2025+. `NhaXuong.Core` giữ netstandard2.0 như yêu cầu.
2. **C#:** `LangVersion=latest` trên SDK .NET 8 (C# 12). Môi trường build hiện có SDK 8; khi nâng SDK thì tự lên C# mới hơn.
3. **Khe nhiệt mẫu 2.** Theo TCVN 5575 (nhà khung thép một tầng không sưởi) giới hạn dọc nhà là 200 m, nên 120 m không bắt buộc khe nhiệt. Vì đề bài yêu cầu mẫu 2 có khe nhiệt, tệp mẫu dùng chế độ `TheoKhaiBao` tại trục 11 và phần mềm ghi rõ "tiêu chuẩn không bắt buộc". Nếu công ty dùng giới hạn chặt hơn thì sửa `quy_tac_thiet_ke.json`, khe sẽ tự đặt.
4. **Giới hạn khe nhiệt** (trong `quy_tac_thiet_ke.json`, có ghi nguồn từng dòng): thép 230/200/130 m (có sưởi / không sưởi / ngoài trời); BTCT lắp ghép 72/48 m, toàn khối 50/30 m. Số liệu lấy theo TCVN 5575:2012 và TCVN 5574:2018 (gốc SNiP II-23-81*, SP 63.13330). **Cần kỹ sư đối chiếu với TCVN 5575:2024** đang hiệu lực, vì phiên này không truy cập được toàn văn tiêu chuẩn.
5. **Vẽ trong model space theo tỷ lệ thật**, khung giấy phóng theo mẫu số tỷ lệ; kích thước dùng `DIMSCALE` = mẫu số tỷ lệ, `LTSCALE` = mẫu số tỷ lệ. Chữ dùng Arial (TrueType, hiển thị đủ dấu tiếng Việt), DXF bản AutoCAD 2013 (UTF-8).
6. **Vị trí chữ kích thước do phần mềm tính** (đoạn hẹp như khe 1000, mép bao che 200 được đưa ra ngoài hoặc xuống dưới đường kích thước) và ghi vào DXF như chữ "người dùng đặt" để AutoCAD giữ nguyên.
7. Khung tên: bố cục theo TCVN 5571, kích thước 185 × 60 mm để dạng cấu hình; lề khung trái 25 mm, các phía khác 5 mm.
8. Tiết diện trong ký hiệu cột là **sơ bộ để định vị** (cấu hình được), tiết diện thật sẽ do mốc tính toán chọn.

### Hạn chế đã biết
- Ảnh PNG render bằng ezdxf + Liberation Sans (cùng số đo Arial), chưa mở thử bằng AutoCAD thật: **anh mở 3 tệp DXF để xác nhận**.
- Chưa tự đặt khe nhiệt theo phương ngang nhà (chỉ cảnh báo).
- Khối văn phòng chỉ đặt trong lưới trục của xưởng; văn phòng nằm ngoài xưởng (lưới riêng) chưa hỗ trợ.
- Cầu thang và cửa chưa bố trí (để mốc kiến trúc).

## Việc còn lại cho mốc 2 (đề xuất)
1. Mặt đứng, mặt cắt ngang khung (cao độ đỉnh cột, vai cột, đỉnh ray, mái dốc, cửa trời) từ cùng mô hình.
2. Bố trí cửa, cầu thang khối văn phòng, mặt bằng các tầng văn phòng.
3. Tải trọng theo TCVN 2737 (tĩnh tải, hoạt tải mái, gió theo vùng/địa hình, cầu trục), tổ hợp tải trọng; bắt đầu `NhaXuong.Structural`.
4. Xuất ETABS `.e2k` cho khung phẳng/không gian.
5. Danh mục bản vẽ, đánh số tờ tự động cho bộ hồ sơ nhiều tờ; xuất PDF.
6. Thay `chuan_ban_ve.json` bằng chuẩn công ty, đối chiếu giới hạn khe nhiệt với TCVN 5575:2024.

## Mốc 2 – Luồng B: Nhập công bố giá vật liệu (dự án `NhaXuong.DuToan`)

### Đã làm
- **Dự án mới `src/NhaXuong.DuToan`** (netstandard2.0, không phụ thuộc Core/Drawing). Thư viện: ExcelDataReader 3.7 (.xlsx, .xls), PdfPig 0.1.13 (PDF có lớp chữ), System.Text.Json.
- **Đọc tệp → bảng ô**: Excel (giữ vùng ô gộp), CSV (dấu phẩy hoặc chấm phẩy), PDF (gom chữ thành dòng theo cao độ, tách ô theo khoảng trống, lấy dòng tiêu đề làm mốc cột, tách cột "Giá" thành các cột con, nối dòng tên bị ngắt). PDF scan không có lớp chữ thì báo lỗi rõ ràng để xin bản Excel hoặc OCR.
- **Nhận diện bảng công bố giá** (`NhanDienCongBoGia`): tìm dòng tiêu đề (cột Tên + Đơn vị, tiêu đề 1–3 dòng, bỏ dòng đánh số cột (1)(2)…), gán vai trò cột STT / tên / quy cách / đơn vị / ghi chú-nhà sản xuất / các cột giá. Mỗi cột giá nhận **khu vực** từ nhãn ("Giá bán đến chân công trình tại TX. Từ Sơn" → "TX. Từ Sơn") và **trước/sau thuế** từ nhãn hoặc từ câu ghi chú trong tệp ("giá chưa bao gồm thuế GTGT"); cột "nghìn đồng" nhân 1000. Giữ ngữ cảnh nhóm 2 cấp (I. XI MĂNG › Xi măng Bỉm Sơn) và ghép tên nhóm cho dòng chỉ ghi quy cách ("- Ø10" → "Thép Hòa Phát CB300-V – Ø10"). Kỳ công bố đọc từ tiêu đề/tên tệp ("tháng 10 năm 2026", "quý III/2026").
- **Chuẩn hoá** về một bảng chung: tỉnh, kỳ (`2026-10`, `2026-Q3`, `2026`), mã nội bộ, tên chuẩn, tên gốc, quy cách, đơn vị (m3, m2, m, kg, tấn, viên, 1000 viên…), giá trước thuế, giá sau thuế, khu vực, nhóm, ghi chú, trạng thái khớp, đơn vị định mức, giá quy đổi (tấn → kg, 1000 viên → viên), nguồn (tệp › trang › dòng).
- **Khớp tên vật liệu → vật tư định mức** (`KhopVatTu`), danh mục 80 vật tư dùng cho nhà xưởng trong `CauHinh/vat_tu_dinh_muc.csv` (xi măng, cát, đá, gạch, thép tròn D6–D32, thép hình/tấm/hộp/ống, xà gồ, bu lông, tôn theo độ dày, panel, bê tông thương phẩm theo mác, sơn, cửa, ống…), mỗi vật tư có luật từ khoá bắt buộc/loại trừ. Thứ tự: (1) từ điển người dùng đã chọn, (2) luật từ khoá, lấy luật cụ thể nhất, (3) so khớp gần đúng chỉ để gợi ý. Đánh dấu **CẦN CHỌN** khi khớp nhiều vật tư ngang nhau (ví dụ "Ø16 – Ø22"), đơn vị không quy đổi được (xi măng tính theo "bao"), hoặc chỉ khớp gần đúng.
- **Kho giá nhiều kỳ** (`KhoGia`, mặc định `du_lieu/gia/`): mỗi tỉnh/kỳ một tệp `.json` + `.csv`, `bang_gia_chung.csv` gộp mọi tỉnh mọi kỳ, `*_can_chon.csv` để người dùng điền mã, `*_bao_cao.txt`, `tu_dien_khop.csv` để kỳ sau tự khớp tên đã chọn. CSV ghi UTF-8 có BOM để Excel mở đúng tiếng Việt. Nhập lại cùng tỉnh + kỳ thì thay thế kỳ đó.
- **Lệnh**: `nhaxuong gia nhap <tệp> --tinh <tên> [--ky <tháng/năm>]`, `nhaxuong gia tim <từ khoá> [--tinh] [--ky] [--lich-su]`, `nhaxuong gia chon <tệp _can_chon.csv>`.
- **Tự cập nhật hằng tháng** (`CapNhatGia`, lệnh `nhaxuong gia cap-nhat --tinh "Bắc Ninh"`): dò trang Sở Xây dựng theo `CauHinh/nguon_cong_bo_gia.json` (trang bắt đầu, từ khoá, từ loại trừ như "chỉ số giá", độ sâu 2), lấy liên kết tới .xlsx/.xls/.pdf/.csv hoặc tệp đính kèm dạng `/documents/…`, đọc kỳ từ chữ liên kết/tiêu đề bài/tên tệp, chỉ tải kỳ mới hơn kỳ mới nhất trong kho (lần đầu: kỳ mới nhất), ưu tiên kỳ ghi trong tệp, OCR PDF ảnh bằng `ocrmypdf`, nhập, ghi `cap_nhat.log`. Script `tools/cap_nhat_gia.ps1` + `tools/dat_lich_cap_nhat_gia.ps1` đặt lịch Task Scheduler (ngày 5/15/25 hằng tháng) và báo khi có kỳ mới / dòng cần chọn mã.
- **Test**: dự án `tests/NhaXuong.DuToan.Tests`, 126 test (chuẩn hoá chữ/số/đơn vị, kỳ, khớp 29 tên điển hình, nhận diện 2 kiểu bố cục, .xls = .xlsx, PDF = Excel, kho nhiều kỳ, chọn mã và dùng lại kỳ sau).

### Kết quả trên tệp giả lập (`tests/NhaXuong.DuToan.Tests/TepMau/`, sinh bằng `tao_tep_mau.py`)
| Tệp | Dòng giá | Khớp chắc | Cần chọn | Không thuộc danh mục | Bỏ qua |
|---|---|---|---|---|---|
| Kiểu A (3 khu vực, .xlsx và .xls) | 75 | 69 (92%) | 3 | 3 (bồn cầu) | 1 ("Liên hệ") |
| Kiểu B (giá trước/sau thuế, .xlsx và .pdf) | 13 | 12 (92%) | 0 | 1 (đèn LED) | 0 |

### Quyết định
1. **Mã nội bộ = mã vật tư trong danh mục định mức của phần mềm** (ví dụ `XM.PCB40`, `THEP.D16`), không phải mã hiệu định mức của Bộ Xây dựng. Khi có tệp mã hiệu (như `mahieu_g8.csv` của NhaPho) sẽ thêm cột ánh xạ, không đổi mã nội bộ.
2. Tệp không ghi rõ trước/sau thuế thì coi là **giá chưa thuế** (thông lệ công bố giá) và in cảnh báo.
3. Mặc định `gia tim` chỉ lấy **kỳ mới nhất của mỗi tỉnh**; `--lich-su` để xem mọi kỳ.
4. Hỏi người dùng **một lần cho mỗi tên**; lựa chọn áp cho mọi khu vực cùng tên và lưu vào từ điển cho các kỳ sau.
5. **Bảng giá của phần mềm nhà dân cũ (NhaPho)**: anh Toản muốn lấy giá theo công bố giá của phần mềm cũ nhưng phiên này không truy cập được kho/tệp đó. Giả định `dongia.csv` là bảng phẳng có tiêu đề kiểu `ma_hieu, ten_vat_tu, don_vi, don_gia` (hoặc tiếng Việt có dấu); bộ nhập nhận dạng được dạng này (cột mã hiệu giữ ở `ma_hieu_nguon`), nhưng bảng phẳng không ghi kỳ nên phải gõ `--ky`. Test: `TepMau/dongia_kieu_phan_mem_cu.csv` (giả lập). Khi có tệp thật, chỉ cần chỉnh nhãn cột nếu khác.

### Hạn chế / việc còn lại
- **Chưa chạy với tệp công bố giá thật**: phiên làm việc không tải được tệp từ các trang .gov.vn (mạng bị chặn) và thư mục dự án chưa có tệp. Cần anh Toản gửi 1–2 tệp thật để chạy và chỉnh luật.
- Chưa có tệp NhaPho (`DonGia.cs`, `dongia.csv`, `mahieu_g8.csv`) để đối chiếu cách làm đơn giá; định dạng ở quyết định 5 là giả định. Chưa ánh xạ mã hiệu G8 → mã nội bộ (cần `mahieu_g8.csv`).
- Đã thử lấy tệp công bố giá thật qua mạng: các trang Sở Xây dựng (.gov.vn) bị chặn, trang tổng hợp chỉ đăng bảng giá dạng ảnh. Bộ nhập mới chạy trên tệp giả lập.
- **Địa chỉ trang Sở Xây dựng Bắc Ninh trong cấu hình chưa được kiểm tra** (máy phát triển bị chặn .gov.vn; tỉnh Bắc Giang đã sáp nhập vào Bắc Ninh nên để cả `sxd.bacninh.gov.vn` và `sxd.bacgiang.gov.vn`). Lần chạy đầu trên máy anh Toản: `nhaxuong gia cap-nhat --tinh "Bắc Ninh" --chi-xem`; nếu không thấy tệp, dán địa chỉ trang chuyên mục công bố giá vào `trangBatDau`. Bộ dò đã test với trang giả lập (trang chuyên mục → bài viết → tệp đính kèm).
- PDF dạng ảnh scan cần OCR (tự gọi `ocrmypdf` nếu đã cài); bảng PDF có cột rất sát nhau có thể tách cột sai, nên ưu tiên bản Excel.

## Mốc 3 – Luồng B: Gán mã hiệu định mức (`NhaXuong.DuToan/DinhMuc`)

### Căn cứ
- **Bộ định mức hiện hành: TT 38/2026/TT-BXD** (ban hành 26/6/2026, hiệu lực 01/7/2026), thay TT 12/2021, TT 09/2024, TT 08/2025 và Điều 2 TT 60/2025. Phụ lục II là định mức dự toán xây dựng, Phụ lục VII là định mức sử dụng vật liệu. Hệ mã AA…AL giữ như TT 12/2021.
- Thư mục Ngữ cảnh **không có** tệp định mức hay dự toán G8. Máy phát triển bị chặn các trang .gov.vn; chỉ đọc được **phần đầu Phụ lục II (chương AA, AB)** qua công cụ đọc web. Từ đó lấy được số liệu thật cho đào móng thủ công (AB.114xx), đào móng bằng máy (AB.251xx–AB.254xx), đắp (AB.13111, AB.13411), vận chuyển đất ô tô 10T (AB.41xx3, AB.42xx3). Ván khuôn AF.82/AF.83 và tấm lấy sáng AK.1242 lấy từ QĐ 1172/QĐ-BXD (2012), cần đối chiếu lại với TT 38/2026.
- Các mã còn lại (bê tông AF.1/AF.3, cốt thép AF.6, kết cấu thép AI, xây AE, trát/sơn/lát AK, ống BB) **theo hiểu biết chung về hệ mã TT 12/2021, CHƯA đối chiếu văn bản**, và được ghi rõ như vậy ở từng dòng.

### Đã làm
- **Bảng tra sửa được** (nhúng sẵn, xuất ra bằng `dinhmuc xuat`): `ma_dinh_muc.csv` 183 mã (81 đã trích văn bản, 90 chưa đối chiếu, 12 tạm tính), `hao_phi_dinh_muc.csv` 624 dòng VL/NC/M, `cap_phoi_vua.csv` 9 loại vữa. Mỗi mã có từ khoá nhận diện, điều kiện thuộc tính, mã gợi ý, mức đối chiếu, nguồn.
- **Đọc thuộc tính từ mô tả** kiểu dự toán: cấp đất, rộng, sâu, cao, tiết diện, đường kính, chiều dày (tường/trát, tôn), mác bê tông (cả B20 → M250), mác vữa, cỡ đá, gầu, tải xe, cự ly, độ chặt K, khẩu độ, bơm/trộn tại chỗ, loại ván khuôn, cột tổ hợp/thép hình. Thuộc tính từ mô hình (cột trong bảng công việc hoặc truyền trong mã) đè lên mô tả.
- **Gán mã**: từ điển người dùng → luật từ khoá (lấy họ công việc cụ thể nhất) → điều kiện thuộc tính lọc đúng lớp → kiểm đơn vị (m3 ↔ 100m3, kg ↔ tấn). **CẦN CHỌN** kèm 2–3 mã gợi ý khi: nhiều mã ngang nhau, mô tả thiếu thông tin (nói rõ thiếu gì), mã tạm tính, trái điều kiện, hoặc chỉ khớp gần đúng.
- **Hao phí và giá**: hao phí cụ thể hoá theo thuộc tính (`BT.M{mac:250}` → `BT.M300`; thép Ø6–8 → thép cuộn; `TON.{ma_ton}`), vữa phân tích ra xi măng/cát/đá/nước theo cấp phối, đơn giá vật liệu tính từ `bang_gia_chung.csv` của mốc 2 (kỳ mới nhất mỗi tỉnh, trung vị các khu vực, chỉ dòng đã khớp chắc hoặc người dùng chọn). Đã thêm 11 vật tư vào danh mục (nước, đinh, ô xy, gas, gỗ đà nẹp, ván công nghiệp, vít tôn, bông thuỷ tinh, lưới thép, máng xối, keo dán ống).
- **Lệnh** `nhaxuong dinhmuc`: `tim`, `kiemtra` (vật tư chưa có giá, xét mọi biến thể mác/đường kính/độ dày), `gan`, `chon`, `doichieu [--hoc]`, `nhap` (thay hao phí từ tệp định mức thật, giữ mẫu theo mác, đọc số kiểu Việt Nam "1,015"), `xuat`.
- **Đối chiếu G8**: đọc bảng dự toán (cột Mã hiệu, Nội dung công việc, Đơn vị, Khối lượng; bỏ dòng nhóm, dòng diễn giải), so mã phần mềm gán với mã G8 (cùng mã / có trong gợi ý / KHÁC MÃ / mã chưa có trong bảng tra), báo khi chính tệp G8 dùng hai mã cho cùng một mô tả; `--hoc` ghi mã G8 vào từ điển để lần sau cùng công việc ra cùng mã.
- **Test**: thêm 127 test (`DinhMucTests`), tổng dự án DuToan 253 test, đều đạt.

### Kết quả (`mau/dinh_muc/ket_qua/`, bảng giá giả lập của mốc 2)
| Danh sách | Công việc | Gán chắc | Cần chọn | Không có mã | Vật tư chưa có giá |
|---|---|---|---|---|---|
| Mẫu 1 – thép 24 × 72 m, cầu trục (viết như bảng khối lượng thường gặp) | 52 | 35 | 16 (11 là tạm tính: cửa, vách tôn, máng xối, bu lông, hardener, epoxy…) | 1 (chống sét) | 12 |
| Mẫu 3 – BTCT 18 × 54 m + văn phòng (có thuộc tính từ mô hình) | 35 | 34 | 1 (cửa nhôm kính, tạm tính) | 0 | 11 |
| Bảng tra (`kiemtra`) | 183 mã | | | | 39 / 62 vật tư |
| Dự toán G8 **giả lập** (22 dòng, cài sẵn 2 lỗi) | 22 | 18 cùng mã | 1 có trong gợi ý | 1 mã G8 chưa có trong bảng tra | 2 KHÁC MÃ: đúng 2 lỗi cài sẵn |

### Quyết định
1. **Mác bê tông, mác vữa, đường kính thép, độ dày tôn chọn vật tư, không đổi mã hiệu** (thông lệ định mức sau TT 10/2019). Riêng xây/trát vẫn để mác vữa trong mã (AE.22214, AK.21224) như cách các phần mềm dự toán đang ghi.
2. **Mô tả "≤6m", ">20m" là tên lớp định mức**: quy về một điểm đại diện để khớp đúng một lớp, không coi là khoảng.
3. **"cốt thép" và "cột thép" bỏ dấu đều là "cot thep"**: phần mềm đổi "cốt thép" thành từ riêng `cotthep` trước khi so luật.
4. Bê tông móng/cột/dầm/sàn **không ghi bơm hay trộn tại chỗ thì CẦN CHỌN**, không tự giả định.
5. Công việc định mức không có mã riêng (cửa theo báo giá, vách tôn, máng xối, bu lông neo, cách nhiệt, hardener, sơn epoxy, xây gạch block) dùng mã `TT.*` và **luôn CẦN CHỌN** kèm mã vận dụng.
6. Từ điển lựa chọn lưu theo mô tả chuẩn hoá (giữ phép so sánh, nên "d≤18" khác "d>18") ở `du_lieu/dinh_muc/tu_dien_dinh_muc.csv`.

### Hạn chế / việc còn lại
- **Cần tệp định mức TT 38/2026 (Phụ lục II, VII)** dạng Excel/Word để chạy `nhaxuong dinhmuc nhap` và đối chiếu 90 mã "CHƯA đối chiếu" + 484 dòng hao phí ước tính. Đây là việc phải làm trước khi dùng đơn giá cho hồ sơ.
- **Chưa có tệp dự toán G8 thật**; tệp `du_toan_g8_gia_lap.csv` chỉ để thử lệnh. Gửi 1 tệp G8 của công ty để chạy `doichieu --hoc`.
- Chưa có tiện ích tính khối lượng từ mô hình (mốc sau); hiện gán trên bảng khối lượng nhập tay hoặc xuất từ G8. Khi có, mô hình truyền thẳng thuộc tính (cấp đất, cao độ, tiết diện, mác…) nên phần lớn dòng sẽ gán chắc như mẫu 3.
- Hao phí nhân công/máy đã có nhưng chưa có giá nhân công/ca máy (chỉ tính đơn giá vật liệu).
