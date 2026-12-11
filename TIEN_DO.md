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

## Mốc 2 – Luồng A: Mặt bằng kiến trúc (hoàn thành, chờ kỹ sư soát bản vẽ)

### Đã làm
- **Mô hình (Core, `schemaVersion` = `1.1`, vẫn đọc được tệp `1.0`)**: mục `kienTruc` mới gồm
  - `tuongBao`: theo từng mặt (trục biên, có thể chia đoạn `tuTruc`/`denTruc`), phần xây (cao, dày, vật liệu `GachDac` / `GachRong` / `Block`) + phần trên (`Ton1Lop`, `PanelEps`, `PanelPu`, `PanelBongKhoang`, dày) + cao độ giằng tường (bỏ trống thì tự đặt ≤ 3 m và ở đỉnh tường xây). Mặt không khai báo lấy tường mặc định trong cấu hình.
  - `vachNgan`: theo trục (`truc` + `tuTruc`/`denTruc`) hoặc toạ độ (`dau`/`cuoi`), vật liệu, dày, cao.
  - `cua`: loại (cửa cuốn, trượt, đi 1/2 cánh, thoát hiểm, cửa sổ, louver; cửa trời tự sinh theo `khoiNha.cuaTroi`), rộng × cao, cao độ bậu, vị trí (trục + trục mốc + khoảng cách; bỏ khoảng cách = giữa ô), tầng, chiều mở, bản lề, vật liệu, mã (bỏ trống = tự sinh C1, CC1, CS1…). `tuDongBoTriCua` (mặc định: bật khi chưa khai báo cửa nào).
  - `nen`: vỉa hè, rãnh thoát nước, ram dốc (sâu, độ dốc), cốt ngoài nhà, lưới khe co giãn nền; `huongBac`.
  - `khoiVanPhong` thêm: danh sách phòng theo tầng (tên, diện tích mong muốn, WC), bề rộng hành lang, ô thang, tường ngoài/trong, cốt nền tầng 1.
- **Quy tắc tự động** (cấu hình trong `src/NhaXuong.Core/CauHinh/kien_truc.json`, thay bằng `--quy-tac-kien-truc`):
  - Tự bố trí cửa: cửa cuốn mỗi đầu hồi theo từng nhịp (ô hồi gần tim nhịp), cửa thoát hiểm dọc nhà n = ⌈L / 30 m⌉ mỗi mặt, cửa sổ mỗi bước cột còn trống dọc nhà, louver mỗi ô đầu hồi còn trống; bỏ qua phạm vi văn phòng và các ô đã có cửa khai báo; cửa luôn né cột.
  - Khối văn phòng: hành lang giữa theo phương dài, ô thang để trống (khung + "XEM CHI TIẾT THANG", thang làm ở mốc 4), WC gom về phía thang, phòng xếp theo diện tích mong muốn và bắt vào trục khi lệch ≤ 600 mm; cửa chính 2 cánh, cửa phòng ra hành lang, cửa sổ tường ngoài. Diện tích là **thông thuỷ** (trừ chiều dày tường), thông báo lệch so với mong muốn, cảnh báo khi lệch > 30 %.
  - Mã cửa: gom theo loại + kích thước + cao độ bậu + vật liệu + chiều dày tường; tiền tố theo cấu hình (C, CC, CT, CTH, CS, LV, CTR); mã người dùng đặt được giữ, cảnh báo khi một mã dùng cho cửa khác nhau.
  - Kiểm tra cửa (cảnh báo tiếng Việt, ghi ô nhập và vị trí "trục A, giữa trục 3–4"): cửa trùng cột, vượt bước cột, mép cửa quá gần cột, vượt ra ngoài đoạn tường, cửa cuốn rộng hơn giới hạn (6 m, cấu hình), đỉnh cửa cao hơn đỉnh cột, hai cửa chồng nhau. Lỗi nhập (trục không có, trục mốc sai, kích thước ≤ 0) báo đường dẫn ô `kienTruc.cua[i].truc`…
  - Ram dốc tự sinh tại cửa xe (cửa cuốn, cửa trượt) trên tường bao; ký hiệu mặt cắt 1-1, 2-2 và 4 mặt đứng để nối mốc 3.
- **Bản vẽ** (lệnh `ve` giờ xuất cả bộ, đánh số tờ `…-KT-01…`):
  - *MẶT BẰNG KIẾN TRÚC*: tường hatch theo vật liệu (gạch đặc, gạch rỗng, block, panel tô đặc, tôn nét mảnh; phần trên tường xây nét đứt), vách, cột, cửa chèn block theo mã kèm mã và chiều mở (cửa cao hơn mặt phẳng cắt +1.000 vẽ nét đứt), phòng + diện tích, ô thang, cốt nền, vỉa hè/rãnh/ram + độ dốc, khe co giãn, dầm cầu trục/ray nét đứt + "CẦU TRỤC Q = … T, Lk = …", ký hiệu mặt cắt/mặt đứng, mũi tên Bắc; kích thước 3 lớp mỗi phía (tổng – trục – chi tiết mép cửa, mặt tường); bảng tường bao, ký hiệu vật liệu, ghi chú.
  - *MẶT BẰNG TẦNG n KHỐI VĂN PHÒNG* mỗi tầng một tờ, 1:50 (hoặc 1:100), kích thước trong nhà, bảng diện tích phòng.
  - *THỐNG KÊ CỬA*: ký hiệu (block), mã, loại, R × C, cao độ bậu, số lượng, vị trí, vật liệu, tổng; tự đếm từ mô hình, khổ tự chọn A3 → A0.
  - **Thư viện block cửa** `src/NhaXuong.Drawing/CauHinh/thu_vien_cua.json` (thay bằng `--thu-vien-cua`): mỗi mã cửa là một block `NX_CUA_<mã>`, mọi cửa cùng mã chèn cùng block nên sửa block là đổi tất cả. Muốn dùng block công ty: điền `tepDxf` + `tenKhoi` + `rongGoc`/`dayGoc`, phần mềm nạp block đó vào và co giãn theo kích thước từng mã.
  - Tự kiểm tra thêm: hatch biên hỏng, hatch tràn khung, mẫu hatch quá dày ở tỷ lệ in. `tools/ve_png.py` render theo đúng khổ giấy của tờ (`--kho`).
- **Test**: 84 test (thêm 19): tự bố trí cửa 1 và 2 nhịp, tắt tự bố trí khi có cửa khai báo, né văn phòng, mã và thống kê cửa (đếm, gộp, giữ mã người dùng), cảnh báo trùng cột / vượt bước cột / cửa cuốn quá rộng, lỗi nhập có đường dẫn ô, tường bao mặc định, diện tích thông thuỷ, phòng văn phòng không chồng nhau và sát diện tích mong muốn, tự kiểm tra 5 tờ mặt bằng kiến trúc + bảng thống kê, mã cửa ≥ 2,5 mm trên giấy, block công ty từ tệp DXF.

### Kết quả 3 mẫu (`mau/ket_qua/`, mọi tờ qua tự kiểm tra, đã soát PNG bằng mắt)
| Mẫu | Tờ | Cửa | Ghi chú |
|---|---|---|---|
| 1. Thép 1 nhịp 24 × 72 m | 3 (định vị, kiến trúc 1:200, thống kê) | 33 cửa, 6 mã | Tường gạch rỗng 1,5 m + tôn; vách ngăn trục 11; 3 cửa khai báo + tự bố trí phần còn lại |
| 2. Thép 2 nhịp 2 × 30 × 120 m | 3 | 136 cửa, 5 mã (80 cửa trời) | Mặt dọc block 1,2 m + panel PU 50, đầu hồi panel EPS 75 không xây; Bắc lệch 30° |
| 3. BTCT 18 × 54 m + văn phòng 2 tầng | 5 (thêm VP tầng 1, tầng 2 tỷ lệ 1:50) | 47 cửa, 9 mã | Tường gạch đặc 220 cao 2 m + tôn; 12 phòng, diện tích thông thuỷ lệch ≤ 6 % |

### Quyết định
1. Lớp `CauKien.Tuong` / `CauKien.Cua` của mốc 1 (chưa dùng) giữ nguyên để tương thích; dữ liệu kiến trúc mới nằm trong mục `kienTruc`.
2. Toạ độ mặt bằng: gốc tại giao trục 1-A, X dọc nhà, Y ngang nhà; tường bao đặt tim theo `baoChe.mepNgoaiDenTruc` (mép ngoài tường trùng mép bao che).
3. Mặt phẳng cắt mặt bằng ở +1.000 (cấu hình): cửa sổ, louver có bậu cao hơn vẽ nét đứt và không cắt tường.
4. Gốc block cửa: tâm cửa trên tim tường, X dọc tường, Y về phía cánh mở; lật block để đổi bản lề và chiều mở.
5. Giới hạn cửa cuốn 6 m và khoảng cách cửa thoát hiểm 30 m là **giá trị cấu hình mặc định**, kỹ sư cần đối chiếu QCVN 06 và thông số nhà sản xuất cửa.

### Hạn chế đã biết
- Bố trí phòng văn phòng là thuật toán gợi ý (hành lang giữa, phòng xếp hai bên); mặt bằng phức tạp hơn cần khai báo vách/cửa tay.
- Cửa trên vách ngăn khai báo theo toạ độ chưa hỗ trợ chọn trục mốc (chỉ vách theo trục).
- Chưa mở thử DXF bằng AutoCAD thật; ảnh PNG render bằng ezdxf.

## Việc còn lại (đề xuất từ mốc 1)
1. Mặt đứng, mặt cắt ngang khung (cao độ đỉnh cột, vai cột, đỉnh ray, mái dốc, cửa trời) từ cùng mô hình.
2. ~~Bố trí cửa, mặt bằng các tầng văn phòng~~ (xong ở mốc 2 luồng A); cầu thang chi tiết để mốc 4.
3. Tải trọng theo TCVN 2737 (tĩnh tải, hoạt tải mái, gió theo vùng/địa hình, cầu trục), tổ hợp tải trọng; bắt đầu `NhaXuong.Structural`.
4. Xuất ETABS `.e2k` cho khung phẳng/không gian.
5. Danh mục bản vẽ, đánh số tờ tự động cho bộ hồ sơ nhiều tờ; xuất PDF.
6. Thay `chuan_ban_ve.json` bằng chuẩn công ty, đối chiếu giới hạn khe nhiệt với TCVN 5575:2024.
