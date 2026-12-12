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

## Mốc 3 – Luồng A: Mái, mặt đứng, mặt cắt (hoàn thành, chờ kỹ sư soát bản vẽ)

### Đã làm
- **Mô hình (Core, `schemaVersion` = `1.2`, vẫn đọc tệp `1.0`, `1.1`)**: `kienTruc.mai` (dạng 2 mái dốc / 1 mái dốc / nhiều nhịp máng xối giữa / răng cưa, độ dốc %, phía thấp, vươn mái hoặc sênô, tôn: loại + dày + màu + mã màu, cách nhiệt PU / bông thuỷ tinh / EPS, lưới, cửa trời hoặc mái thông gió: cao, rộng, chạy từ trục đến trục, tấm lấy sáng theo tỷ lệ % hoặc theo ô trục), `mangXoi`, `mangXoiGiua` (rộng, sâu, độ dốc đáy, vật liệu), `ongThoatNuoc` (đường kính, m² mái tối đa mỗi ống, khoảng cách tối đa), `opTrangTri` (vùng ốp trên mặt nhà + mã màu), `cauTaoNen`, `maMau` cho phần xây / phần tấm của tường bao; `cauTruc[i].chieuCaoGabarit` (Hk), `b1`.
- **Quy tắc tự động** (`BoTriKienTruc.Mai.cs`, cấu hình trong `kien_truc.json`):
  - Mặt mái theo dạng; cao độ tự tính: sân, nền, đỉnh tường xây, vai cột, đỉnh ray, đỉnh cột (và đỉnh cột phía cao với mái 1 dốc / răng cưa), đỉnh mái, đỉnh cửa trời, đỉnh sênô. Mặt bằng mái, mặt đứng, mặt cắt đọc cùng danh sách này nên luôn khớp (có test so chữ cao độ trên mọi tờ với mô hình).
  - Máng xối ở mép thấp và giữa các nhịp; ống thoát nước mỗi máng n = max(⌈diện tích thu / m² mỗi ống⌉, ⌈chiều dài máng / khoảng cách tối đa⌉), đặt vào trục ngang gần nhất, ống máng giữa né cột. Căn cứ mặc định (D114 ≤ 200 m², ≤ 24 m, q5 ≈ 450 l/(s·ha), tham khảo TCVN 4474:1987) ghi trong cấu hình `mangXoi.nguon` và in ra thông báo; người dùng khai báo thì ghi "theo khai báo".
  - Cảnh báo độ dốc mái nhỏ hơn tối thiểu theo loại tôn (sóng vuông 5 %, sóng tròn 8,7 %, kẹp/khoá 1,7 %, cấu hình `mai.doDocToiThieu` kèm nguồn).
  - Khe hở cầu trục: đứng (đỉnh cầu trục = ray + Hk đến đáy kèo/nách khung, quét trên toàn bề rộng cầu trục) ≥ 100 mm; ngang (mút cầu trục B1 đến mặt trong cột) ≥ 60 mm; Hk, B1 tra bảng theo sức nâng (3–50 T) hoặc người dùng nhập. Thiếu thì cảnh báo ghi ô `cauTruc[i].caoDoDinhRay` / `.timRayDenTruc`, đủ thì in khe hở thực tế.
  - Cửa trời chỉ đặt trên nóc (cảnh báo với mái 1 dốc / răng cưa); cửa trời trên mặt bằng kiến trúc (mốc 2) giờ sinh từ chính dải cửa trời của mái. Tấm lấy sáng theo tỷ lệ hoặc theo ô, báo tỷ lệ đạt được.
  - Khung vẽ theo tiết diện người dùng nhập (`cauKien.keo`, `cauKien.cot`) hoặc sơ bộ: kèo thép h = L/40 (≥ 400), nách 1,5h dài 0,1L; kèo BTCT h = L/20 (≥ 500). Ghi rõ nguồn trên bản vẽ.
- **Bản vẽ** (bộ tờ mới, đánh số tiếp theo mốc 2):
  - *MẶT BẰNG MÁI*: mép mái, tường nét đứt, nóc, hướng dốc + i, máng xối (mã MXn, độ dốc, mũi tên hướng chảy), ống thoát nước, cửa trời, tấm lấy sáng (tô), khe nhiệt, ký hiệu mặt cắt 1-1, 2-2 trùng vị trí mặt bằng kiến trúc, kích thước theo trục 3 lớp, bảng máng xối – ống (căn cứ số ống).
  - *MẶT ĐỨNG TRỤC …* 4 phía (trục đầu – trục cuối): vùng gạch / tôn / panel / ốp hatch đúng vùng và trừ lỗ cửa, cửa theo mã, ống thoát nước, mái + cửa trời nhìn thấy, đường cao độ + cốt bên trái (tự giãn không đè nhau), ghi chú vật liệu + mã màu bằng đường dẫn bên phải (tự chọn điểm để đường dẫn không cắt chữ), mặt đứng khối văn phòng gắn liền (sàn tầng 2 trên cao độ).
  - *MẶT CẮT 1-1* (ngang, qua nhịp): nền các lớp, tường bị cắt (xây tô gạch chéo, tấm bao che), khung nhìn thấy (cột, kèo có nách), vai cột, dầm cầu trục + ray bị cắt, đường bao cầu trục kèm kích thước khe hở đứng, mái bị cắt + xà gồ, máng xối, cửa trời, sênô. *MẶT CẮT 2-2* (dọc, qua bước cột): kèo bị cắt tại mỗi trục, hàng cột nhìn thấy, dầm cầu trục + cầu trục nhìn đầu, giằng cột chữ X (khoang thứ 2 từ hai đầu và hai bên khe nhiệt, cấu hình), cửa tường đối diện theo mã, sàn văn phòng. Ghi chú cấu tạo nền / mái / tường (các lớp), ký hiệu chi tiết vòng tròn số (①…) + bảng "KÝ HIỆU CHI TIẾT" trỏ sang mốc sau. Mặt cắt thử 1:50 trước 1:100, 1:200.
  - Lớp mới trong `chuan_ban_ve.json` (KT-MAI…, KT-MD-…, KT-MC-…, KT-KETCAU, KT-GIANG, KT-CAUTRUC-MC, KT-GHICHU, KT-CHITIET…); mẫu hatch tôn sóng (nét đứng), panel (nét ngang), gạch xây.
  - Tự kiểm tra thêm: đường cao độ / đường dẫn ghi chú / ký hiệu chi tiết không đè chữ, hatch mặt đứng / mặt cắt không chồng nhau và không phủ lên cửa.
- **Test**: 111 test (thêm 27): cao độ 2 mái / 1 mái / nhiều nhịp / răng cưa / sênô, độ dốc tối thiểu theo 4 loại tôn, số ống theo diện tích và khoảng cách (mặc định và khai báo), khe hở cầu trục đủ / thiếu đứng / thiếu ngang / Hk nhập, cửa trời khớp mặt bằng, tấm lấy sáng, tự kiểm tra 7 tờ mới × 3 mẫu, cao độ khớp giữa các tờ, mặt cắt có cầu trục, ray, vai cột, giằng, ghi chú nền/mái.

### Kết quả 3 mẫu (`mau/ket_qua/`, mọi tờ qua tự kiểm tra, đã soát PNG bằng mắt)
| Mẫu | Mái | Cao độ chính | Ống | Khe hở cầu trục |
|---|---|---|---|---|
| 1. Thép 1 nhịp 24 × 72 m | 2 mái dốc 10 %, tôn sóng vuông 0,47 xanh ngọc BS-XN01, bông thuỷ tinh 50 + lưới, lấy sáng 5,2 % | vai cột +4.900, ray +5.500, đỉnh cột +8.000, đỉnh mái +9.401 | 10 (2 máng) | đứng 501, ngang 200 |
| 2. Thép 2 nhịp 2 × 30 × 120 m | nhiều nhịp máng giữa 10 %, tôn kẹp 0,47 + PU 50, cửa trời 3000 × 1000 mỗi nóc, lấy sáng 10,1 % | vai cột +6.350, ray +7.000, đỉnh cột +10.500, đỉnh mái +12.201, cửa trời +13.201 | 27 (3 máng, D140 ≤ 300 m²) | đứng 544, ngang 170 |
| 3. BTCT 18 × 54 m + văn phòng | 2 mái dốc 15 % có sênô cao 900, tôn đỏ đậm RD-02 | đỉnh cột +7.200, sênô +8.325, đỉnh mái +8.753 | 6 | (không cầu trục) |

### Quyết định
1. **Cao độ đỉnh cột H** = cao độ mặt trên kèo tại trục biên (mép ngoài cột) ở phía thấp; mặt tôn = H + (cao xà gồ + dày tôn)/cosα. Đỉnh mái, sênô, máng xối đều suy ra từ H và độ dốc.
2. **Đổi số liệu cầu trục 2 mẫu** vì kiểm tra khe hở mới phát hiện mẫu cũ không lắp được: mẫu 1 ray +6.000 → +5.500, λ 750 → 1000, Lk 22500 → 22000; mẫu 2 ray +8.000 → +7.000, λ 750 → 1000, Lk 28500 → 28000 (ray cũ cộng Hk chạm nách khung, λ 750 làm mút cầu trục chạm cột). Kỹ sư kết cấu xác nhận lại theo catalogue cầu trục thực.
3. Bảng Hk / B1 theo sức nâng, khe hở tối thiểu 100 / 60 mm, độ dốc tối thiểu theo loại tôn, căn cứ ống thoát nước, tiết diện sơ bộ là **giá trị cấu hình mặc định có ghi nguồn**, cần đối chiếu catalogue nhà sản xuất và TCVN 4474.
4. Các phần dùng chung trong Core do luồng A làm chủ: `MoHinhMai` (cao độ, máng xối, kết cấu sơ bộ) để luồng B và các mốc sau đọc khối lượng mái, máng, ống mà không phải tính lại.
5. Khối văn phòng nằm trong xưởng (mẫu 3) có mái là mái xưởng: mặt cắt không vẽ sàn mái riêng khi đỉnh văn phòng chạm đáy kèo.

### Hạn chế đã biết
- Mặt đứng dọc nhà dài (72–120 m) ra 1:200 trên A1 nên hình khá nhỏ; có thể ghép 2 mặt đứng một tờ hoặc dùng A0 (`--kho A0`).
- Giằng mái, xà gồ trên mặt bằng mái, chi tiết diềm/úp nóc chưa vẽ (ký hiệu chi tiết đã đánh số, nội dung để mốc sau).
- Cầu trục vẽ dạng đường bao gabarit, không theo hình dạng hãng.
- Chưa mở thử DXF bằng AutoCAD thật; ảnh PNG render bằng ezdxf.

## Mốc 4 – Luồng A: Cầu thang và chi tiết (hoàn thành, chờ kỹ sư soát bản vẽ)

### Đã làm
- **Mô hình (Core, `schemaVersion` = `1.3`, vẫn đọc tệp `1.0`–`1.2`)**: `kienTruc.cauThang[]` (`CauThangKhaiBao`): loại `MotVe` / `HaiVe` / `BaVeChuU` / `Xoan` / `ThepDocDung`; vật liệu `Btct` / `ThepBan` (limông + bậc thép) / `ThepXuongCa`; đặt trong ô thang văn phòng (`trongOThangVanPhong`, `tuTang`, `denTang`) hoặc tự do (`goc`, `huong`, `quay`, `caoDoChan`, `caoDoDinh`); bề rộng vế, số bậc, chiều cao bậc, bề rộng mặt bậc, giếng thang, chiếu nghỉ (sâu, cao độ), chiếu tới, lan can (kiểu thanh đứng / thanh ngang, cao, khoảng cách, cỡ thanh, vật liệu, tay vịn), bán kính thang xoắn, bản thang / dầm chiếu nghỉ / limông người dùng nhập. Ô nào bỏ trống thì tự tính.
- **Cấu hình** `kien_truc.json` mục `cauThang`: 3 nhóm giới hạn `VanPhong` (thang BTCT), `CongNghiep` (thang thép lên sàn thao tác), `DocDung` (thang thép dốc 45–65°) — h, b, 2h + b, góc dốc, rộng vế, số bậc/vế, cao vế, thông thuỷ đầu người, cao lan can, khe hở thanh đứng/ngang; mỗi nhóm ghi nguồn (QCVN 06:2022/BXD, TCVN 4319:2012, QCVN 10:2024, ISO 14122-3). Mặc định kích thước, tiết diện sơ bộ (bản thang h = L/30, dầm chiếu nghỉ h = L/12, limông C200, xương cá hộp 200×100×6, dốc đứng PL 180×10) và ghi chú cấu tạo theo vật liệu. **Mốc 8 thay tiết diện sơ bộ bằng tiết diện tính.**
- **Quy tắc** (`TinhBacThang` — hàm thuần; `BoTriKienTruc.CauThang.cs`):
  - Số bậc n chọn trong [⌈H/hMax⌉, ⌊H/hMin⌋] gần h mục tiêu nhất (thang 2 vế ưu tiên n chẵn); chia đều h = H/n, bậc cuối trùng mặt sàn đến; b = (2h + b mục tiêu) − 2h làm tròn 10 mm (thang dốc đứng: b theo góc giữa khoảng); chia vế gần đều; số vế tối thiểu theo số bậc / chiều cao vế.
  - Văn phòng ≥ 2 tầng chưa khai báo thang: tự đặt thang T1 2 vế BTCT trong ô thang, mỗi tầng một đợt, vế xuất phát phía hành lang, chiếu nghỉ sát tường xa; tránh cột.
  - Kiểm tra (cảnh báo chỉ rõ ô `kienTruc.cauThang[i].…`): h, b, 2h + b, góc dốc, số bậc × h = chiều cao tầng, số bậc / vế, cao vế, rộng vế, sâu chiếu nghỉ ≥ rộng vế, thông thuỷ đầu người (vế trên, chiếu nghỉ, sàn trên, đáy kèo, dầm cầu trục và cầu trục), cao lan can, khe hở thanh; cột lấn vào vế.
- **Bản vẽ**:
  - Mặt bằng kiến trúc / mặt bằng từng tầng văn phòng (mốc 2): vẽ thang thay ô "xem chi tiết thang" — cổ bậc (phần trên mặt phẳng cắt +1.000 nét đứt), đường cắt bậc zic-zắc, số bậc, mép vế, chiếu nghỉ, lan can, đường đi + mũi tên + chữ LÊN / XUỐNG, nhãn "THANG Tn (n BẬC)", cao độ chiếu nghỉ / sàn; tầng trên vẽ vế đến. Ở 1:200 chỉ ghi "Tn". Ghi "XEM CHI TIẾT THANG Tn: TỜ …".
  - Tờ mới **CHI TIẾT CẦU THANG Tn** (`<ten>_CT-THANG-Tn.dxf`, đánh số ngay trước THỐNG KÊ CỬA, tỷ lệ từng hình tự chọn 1:25–1:100 / 1:10–1:25): mặt bằng thang phóng to (tầng chân + sàn đến, kích thước "k×b=…", ký hiệu cắt A-A), mặt cắt dọc A-A (nền, bản thang BTCT hoặc limông thép, bậc, chiếu nghỉ + dầm, cột chống, lan can, cao độ, kích thước "n×h=H" từng vế, ghi chú vật liệu có đường dẫn, ký hiệu chi tiết ①–⑤), CHI TIẾT 1 bậc điển hình, CHI TIẾT 2 lan can + tay vịn + liên kết chân trụ; thang thép thêm CHI TIẾT 3, 4 liên kết limông vào nền / dầm (bản đế, bản mã, bulông) và CHI TIẾT 5 bậc thép chống trượt (mặt bằng + mặt cắt tấm); bảng THÔNG SỐ, KIỂM TRA, THỐNG KÊ BẬC (cao độ từng bậc), GHI CHÚ (cấu tạo, nguồn giới hạn, tờ liên quan).
  - Lớp mới `KT-THANG-KHUAT`, `-LANCAN`, `-MUITEN`, `-CAT`, `-HATCH`, `-CHU`.
- **Test**: 141 test (thêm 30): chọn số bậc (5 trường hợp, ưu tiên chẵn, h người dùng), chia bậc đều (tổng = H, bậc cuối = sàn), b theo 2h + b, 2h + b đạt / không đạt, thang dốc đứng theo góc, chia vế, số vế tối thiểu, thang văn phòng tự động khớp chiều cao và chiếu nghỉ, thang thép mẫu 2, cảnh báo h / lan can / khe hở / thông thuỷ dưới kèo, lỗi nhập chỉ rõ ô, thang xoắn + 3 vế dựng được, tờ chi tiết qua tự kiểm tra và "n×h" khớp số bậc mặt bằng (4 thang), mặt bằng văn phòng có thang + LÊN + số tờ chi tiết.

### Kết quả 3 mẫu (`mau/ket_qua/`, mọi tờ qua tự kiểm tra, đã soát PNG bằng mắt)
| Mẫu | Thang | Bậc | 2h + b, dốc | Thông thuỷ | Tờ chi tiết |
|---|---|---|---|---|---|
| 1. Thép 1 nhịp | T1 2 vế thép bản lên sàn thao tác ±0 → +3.000 | 17 × 176,5, b 280 (9 + 8) | 633, 32,2° | 2676 | 1:50 / 1:25 / 1:10 |
| 2. Thép 2 nhịp | T1 1 vế xương cá lên sàn kỹ thuật +4.500 | 25 × 180, b 270 (13 + 12, chiếu nghỉ giữa) | 630, 33,7° | 2680 | 1:50 / 1:50 / 1:20 |
| | T2 dốc đứng lên bục máy +2.400 | 11 × 218,2, b 150 | 55,5° | 4818 | 1:25 / 1:25 / 1:10 |
| 3. BTCT + văn phòng 2 tầng | T1 2 vế BTCT tự bố trí trong ô thang | 22 × 163,6, b 300 (11 + 11) | 627, 28,6° | 3644 | 1:50 / 1:25 / 1:10 |

### Quyết định
1. Thang thuộc Core (`MoHinhKienTruc.CauThang`, `CauThangDinhVi`) để mốc 5+ (tải trọng, khối lượng, mốc 8 kết cấu thang) đọc lại, không tính lại.
2. Nhóm giới hạn chọn theo loại/vật liệu: thang BTCT → `VanPhong`, thang thép → `CongNghiep`, dốc đứng → `DocDung`. Giá trị là **cấu hình mặc định có ghi nguồn, kỹ sư đối chiếu văn bản hiện hành** trước khi phát hành.
3. Chia bậc đều không làm tròn h (ghi 1 chữ số thập phân) để số bậc × h đúng bằng chiều cao tầng; sai lệch thi công xử lý ở lớp hoàn thiện.
4. Thang tự do (ngoài văn phòng) bắt buộc nhập `goc` và `caoDoDinh`; không tự đặt thang trong xưởng.

### Hạn chế đã biết
- Mặt cắt 1-1 / 2-2 (mốc 3) chưa vẽ thang khi mặt cắt đi qua thang.
- Thang xoắn và thang 3 vế chữ U mới thử qua test đơn vị, chưa có trong mẫu; thang xoắn chưa đặt được trong ô thang văn phòng.
- Chi tiết liên kết, bậc thép vẽ theo cấu tạo điển hình (kích thước bản mã, bulông lấy cấu hình), chưa tính.
- Chưa mở thử DXF bằng AutoCAD thật; ảnh PNG render bằng ezdxf.

## Mốc 5 – Luồng A: Trình bày và xuất hồ sơ (hoàn thành, chờ kỹ sư soát bộ PDF)

Nhánh gốc: `claude/project-thread-cd12w6` (PR 7, đã chứa code mốc 2–4 của PR 3, 5, 7).

### Đã làm
- **Lệnh mới** `nhaxuong xuat <file.json> --kho A1 --pdf <ten.pdf>`: dựng mô hình, sinh mọi hình, xếp thành bộ tờ, xuất **một PDF nhiều trang** (vector, đúng khổ, đúng thứ tự tờ) và **DXF mỗi tờ một layout** (mặc định mỗi tờ một tệp trong `<ten>_DXF/`; `--dxf-gop` hoặc `ho_so.json` → `dxf.gop` để gộp một tệp nhiều layout). Tuỳ chọn `--dxf <đường dẫn>`, `--ho-so <tep.json>`, `--png <thư mục>` (render từng trang PDF để soát), cùng các tuỳ chọn cấu hình của lệnh `ve`.
- **Khung tên theo mẫu công ty (TCVN 5571)**: bố cục là danh sách ô trong `chuan_ban_ve.json` → `khungTen.mau` (toạ độ, kiểu ô, nhãn, trường, cỡ chữ), công ty thay được mà không sửa code. Tự điền từ mô hình: tên công trình, chủ đầu tư, hạng mục, giai đoạn, tên tờ, ký hiệu, số tờ "n/N", tỷ lệ, ngày; người ký (chủ nhiệm, chủ trì, thiết kế, vẽ, kiểm tra) lấy `thongTin.nguoiKy` trong mô hình, bỏ trống thì lấy cấu hình. Mô hình thêm `thongTin.giaiDoan`, `thongTin.nguoiKy` (tuỳ chọn, tệp cũ vẫn đọc được).
- **Tự xếp tờ** (`HoSo/XepHoSo`): mỗi bản vẽ sinh ở dạng *khung nhìn* (hình + bảng ghi chú, không khung): MB định vị, MB kiến trúc, MB từng tầng văn phòng, MB mái, 4 mặt đứng, mặt cắt, chi tiết cầu thang, thống kê cửa và **tờ mới CHI TIẾT CỬA (MẶT ĐỨNG)** (mặt đứng từng mã cửa, kích thước, bậu, ghi chú). Tỷ lệ tự chọn 1:100 → 1:150 → 1:200 cho vừa vùng vẽ (mặt cắt thử 1:50 trước), chừa lề và chỗ khung tên; nếu ở tỷ lệ đó còn chữ chồng chữ thì thử tỷ lệ kế. Hình cùng nhóm (mặt đứng / mặt cắt / cửa) xếp chung tờ khi vừa (thuật toán MaxRects). Hình quá lớn cho khổ: tách thành lưới nhiều tờ, đường cắt ưu tiên trùng trục, có **đường nối (MATCH LINE) ghi số tờ bên kia** và tên "(PHẦN i/n)". Chi tiết cầu thang không vừa khổ (A3) thì chia hình sang nhiều tờ "(TỜ i/n)", bảng chia theo cột.
- **Đánh số tờ** `<mã hồ sơ>-KT-01, 02…` (tiền tố, số bắt đầu, số chữ số cấu hình được), số tờ "01/15"; tham chiếu chéo (ký hiệu mặt cắt, "xem chi tiết thang tờ …", thống kê cửa) tính lại đến khi số tờ ổn định, nên thêm/bớt hình tự cập nhật.
- **Tờ DANH MỤC BẢN VẼ** (STT, ký hiệu, tên, tỷ lệ, khổ, ghi chú, "Tổng cộng n tờ"); số tờ danh mục tự tăng nếu bảng dài.
- **Tờ GHI CHÚ CHUNG – KÝ HIỆU – QUY CÁCH VẬT LIỆU**: ghi chú chung từ `ho_so.json`, bảng ký hiệu (đầu trục, cao độ, mặt cắt, chi tiết, cửa, vật liệu), quy cách vật liệu lấy từ mô hình (tôn mái, tường, nền, cửa…) + dòng cấu hình thêm.
- **BÌA HỒ SƠ**: tên công trình, hạng mục, địa điểm, chủ đầu tư, phần, mã hồ sơ, giai đoạn, đơn vị tư vấn, thời gian, ô ký (cấu hình `ho_so.json` → `bia`).
- **PDF** bằng PDFsharp 6.1.1 (MIT): nét theo bề dày lớp, kiểu đường đứt theo tỷ lệ, hatch, kích thước, block, chữ font Arial (không có thì Liberation Sans / DejaVu Sans; đổi bằng biến `NHAXUONG_FONT_DIR`). **DXF**: model space tỷ lệ thật, mỗi tờ một layout khổ giấy thật, mỗi hình một viewport (lớp `KT-VIEWPORT` không in) đúng tỷ lệ, kiểu kích thước riêng cho từng tỷ lệ, cài đặt in monochrome.ctb.
- **Tự kiểm tra bộ hồ sơ** (`BoCuc/KiemTraHoSo`, CLI trả mã 3 nếu có vấn đề): khổ tờ, khung tên có ký hiệu / số tờ / tỷ lệ, khung nhìn trong khung và không đè khung tên, không chồng nhau, nội dung không bị cắt (trừ chỗ tách có đường nối), **chữ in ≥ 1,8 mm**, tự kiểm tra chữ chồng chữ trong từng hình, số tờ liên tục, danh mục đủ mọi ký hiệu tờ.
- **Đo tỷ lệ in**: `tools/do_ty_le.py` đo khoảng cách hai đầu trục trên trang PDF × mẫu số tỷ lệ so với kích thước thật.
- **Test**: 150 test (thêm 9): 3 mẫu A1 tự kiểm tra sạch, số tờ liên tục, đúng thứ tự bộ; khung tên tự điền; danh mục khớp số tờ; A3 tách hình và chia tờ chi tiết thang; chia đoạn theo trục; PDF đúng số trang và khổ; DXF mỗi tờ một layout, số viewport = số hình, tệp gộp đủ layout; khoảng cách trục trên giấy đúng tỷ lệ.

### Kết quả 3 mẫu (`mau/ket_qua_moc5/`: PDF A1 + DXF theo tờ; mọi tờ qua tự kiểm tra, đã soát PNG từng trang bằng mắt)
| Mẫu | Trang PDF | Tờ | Tỷ lệ |
|---|---|---|---|
| 1. Thép 1 nhịp 24 × 72 m | 12 | bìa + KT-01…11 | MB 1:150; 3 mặt đứng chung tờ; MC 1-1 1:50, 2-2 1:150; thang + thống kê/chi tiết cửa "NHƯ HÌNH" |
| 2. Thép 2 nhịp 2 × 30 × 120 m | 16 | bìa + KT-01…15 | MB định vị / kiến trúc / mái 1:200 tách 2 tờ có đường nối; 2 tờ chi tiết thang (T1, T2) |
| 3. BTCT 18 × 54 m + văn phòng 2 tầng | 14 | bìa + KT-01…13 | MB 1:100–1:150, MB tầng văn phòng 1:50, mặt đứng 1:100 |

Đo trên PDF mẫu 1, tờ KT-03 (1:150): trục 1–2 = 40,00 mm giấy → 6000 mm; A–B = 160,00 mm → 24000 mm; 1–13 = 480,00 mm → 72000 mm (sai 0,00 %). Mẫu 2 (1:200) A–B → 30000 mm, mẫu 3 (1:100) 1–2 → 6000 mm, đều đúng. Khổ trang PDF 841 × 594 mm (A1), 420 × 297 mm (A3).

Khổ A3 (`--kho A3`): mẫu 1 / 2 / 3 ra 33 / 59 / 41 trang, các mặt bằng tách 2–6 tờ; tự kiểm tra còn 1 / 13 / 13 chỗ chữ chồng ở các tờ đã tách (mặt bằng, mặt cắt, chi tiết thang; chữ dày ở tỷ lệ nhỏ) — xem hạn chế.

### Quyết định
1. Bản vẽ sinh một lần ở dạng khung nhìn rồi đặt lên tờ; PDF và DXF dùng chung cấu trúc `BoHoSo` nên thứ tự, số tờ, danh mục luôn khớp.
2. Thêm 1:150 vào tỷ lệ ưu tiên (`chuan_ban_ve.json` → `tyLeUuTien`: 100, 150, 200); lệnh `ve` cũng dùng (mẫu 1 MB định vị nay 1:150).
3. DWG: phần mềm xuất DXF (AutoCAD mở trực tiếp, Save As DWG hoặc chuyển hàng loạt bằng ODA File Converter); không nhúng thư viện DWG thương mại.
4. Font PDF: dùng Arial nếu máy có, không thì Liberation Sans (cùng số đo). Chữ đậm/thường theo kiểu chữ của chuẩn bản vẽ.

### Hạn chế đã biết
- Khổ A3: các tờ tách của mặt bằng, mặt cắt, chi tiết thang còn vài chữ chồng (tự kiểm tra báo rõ tờ, chữ); khổ chuẩn của công ty là A1.
- Chưa mở thử bằng AutoCAD thật; layout/viewport đã kiểm bằng netDxf và ezdxf (render layout ra ảnh đúng).
- Mẫu khung tên mặc định là bố cục TCVN 5571 chung; cần thay toạ độ ô theo mẫu công ty trong `chuan_ban_ve.json`.
- Nội dung ghi chú chung, quy cách vật liệu là mẫu, kỹ sư soát trước khi phát hành.

## Mốc 6 – Luồng A: Kết cấu – hình học và bản vẽ (hoàn thành, chờ kỹ sư soát bộ KC)

Nhánh gốc: `claude/project-thread-tkqowq` (PR 9, đã chứa mốc 2–5 luồng A). Luồng B (bộ giải nội lực) làm song song ở PR riêng; phần dùng chung trong Core do luồng A làm chủ. **Tiết diện ở mốc này là SƠ BỘ** (người dùng nhập hoặc kinh nghiệm trong cấu hình); tiết diện tính toán thay vào ở mốc 8.

### Đã làm
- **Khai báo kết cấu** (schema **1.4**, tệp 1.0–1.3 vẫn đọc được): `ketCau` – địa chất (`diaChat.sucChiuTai` R kPa, `chieuSauChonMong`, mô tả), liên kết chân cột (`TuDong`/`Ngam`/`Khop`), loại móng (`TuDong`/`Don`/`Bang`/`Coc`, riêng khối văn phòng), cọc (cạnh, dài, sức chịu tải), tiết diện sơ bộ cột biên / giữa / hồi, kèo, nách, dầm cầu trục, xà gồ mái / tường, giằng, thanh chống, khoang giằng, kết cấu văn phòng. Bỏ trống thì lấy cấu hình.
- **Cấu hình mới** `src/NhaXuong.Core/CauHinh/ket_cau.json` (nhúng sẵn, thay bằng `--quy-tac-ket-cau`), mỗi mục có `nguon`: chiều dày bản bụng/cánh theo chiều cao, E thép / bê tông, khoảng cách xà gồ theo loại tôn, thanh chống xà gồ, giằng (Φ20 mái, Φ22 cột, L75x6 / 2L75x6 khi có cầu trục, ống D114x4), chân cột (số / đường kính bu lông neo, bản đế, neo 25d, mác bu lông), móng (R mặc định, ngưỡng chuyển cọc, cạnh tối đa, γ, tỷ lệ L/B, cao độ mặt móng, giằng móng, cọc, đài, móng băng), tải sơ bộ (mái, tường, gió, sàn văn phòng, Pmax cầu trục), hàm lượng cốt thép, văn phòng, mối nối kèo, bảng ray theo sức nâng.
- **Mô hình kết cấu** (`NhaXuong.Core.KetCau`, dựng trong `DungMoHinh` sau kiến trúc, `MoHinhDaDung.KetCau`):
  - Khung ngang mỗi trục (khe nhiệt: 2 khung `K-11a`/`K-11b`, mỗi cột thuộc một khung): nút trên tim cột / tim kèo, cột chữ I tổ hợp hoặc BTCT, kèo (vì kèo thép có nách vát, mối nối ≤ 12 m, đỉnh nóc) hoặc dầm mái BTCT (gối khớp lên cột khi lắp ghép), vai cột đỡ dầm cầu trục (cao độ vai = đỉnh ray − ray − dầm), cột hồi khung đầu hồi. Chân cột: thép có cầu trục → ngàm, không cầu trục → khớp, BTCT → ngàm; người dùng ép được.
  - Dầm cầu trục + ray theo sức nâng; xà gồ mái (khoảng cách theo loại tôn, đo theo mặt dốc, cách mép / nóc theo cấu hình), xà gồ tường 4 mặt (hồi cắt theo đáy kèo), thanh chống xà gồ (1 hàng nếu bước ≤ 6 m, 2 hàng nếu lớn hơn); khoang giằng tự chọn theo khối nhiệt độ (khoang thứ 2 hai đầu, cạnh khe nhiệt, khoảng cách ≤ 60 m) hoặc khai báo; giằng mái chữ thập, thanh chống đỉnh cột / nóc, giằng cột chữ thập mỗi hàng cột (có cầu trục: dưới vai 2L75x6, trên vai L75x6; khoang cao chia 2 chữ X; bỏ khoang thuộc văn phòng).
  - Khối văn phòng BTCT: cột, dầm trên mọi đường lưới (h = L/12), sàn mỗi tầng.
  - Móng: tải chân cột sơ bộ theo diện chịu tải (mái, cột, tường, sàn văn phòng, Dmax cầu trục, mô men gió khi chân ngàm); móng đơn kiểm tra p_tb ≤ R, p_max ≤ 1,2R; tự chuyển móng cọc khi R < 80 kPa hoặc cạnh > 4 m (số cọc theo N, M, [P], bố trí 3d, mép 1d); móng băng dưới ≥ 2 cột văn phòng cùng hàng; móng chồng nhau gộp thành móng ghép và tăng kích thước đến khi đạt; mã M#, ĐC#, MB#; cổ móng, giằng móng theo trục dọc và trục đầu hồi; bản đế, bu lông neo.
  - Cốt thép sơ bộ (cột, dầm mái, dầm / sàn văn phòng, lưới đáy móng, cổ móng, giằng móng) và thống kê thép hình / cốt thép.
  - **Kiểm tra** (in ở `kiemtra`, `ketcau`): cao độ đỉnh cột kết cấu khớp kiến trúc, trục / nhịp / cột đúng định vị, vai – dầm – ray khớp cao độ ray và λ, dầm cầu trục phủ suốt nhà, liên kết đủ bất biến hình, mỗi khối nhiệt độ có khoang giằng, khoảng cách xà gồ ≤ giới hạn tôn, đủ móng cho mọi cột, không chồng, áp lực ≤ R.
- **Bộ bản vẽ KC** (lệnh mới `ketcau`, tờ đánh số `<mã>-KC-01…`, tham chiếu chéo số tờ chi tiết):
  1. MẶT BẰNG MÓNG + thống kê móng; 2. CHI TIẾT MÓNG (mặt bằng + mặt cắt từng loại: lót, đế / đài, cọc, cổ, lưới thép, thép cổ + đai, bu lông neo, bản đế; mặt cắt giằng móng; bảng thông số); 3. MẶT BẰNG ĐỊNH VỊ CỘT (tiết diện thật, bản đế, bu lông, mã cột, lệch tim; thống kê cột); 4. SƠ ĐỒ KHUNG NGANG (khung điển hình ghi tiết diện, khung đầu hồi, sơ đồ tính có số nút / mã thanh / gối / khớp; bảng thanh, toạ độ nút, đặc trưng tiết diện); 5. MẶT BẰNG KẾT CẤU MÁI (kèo, xà gồ, thanh chống, giằng mái, thanh chống đỉnh cột / nóc); 6. HỆ GIẰNG CỘT – MẶT ĐỨNG (mỗi hàng cột, hàng giống nhau gộp; khung đầu hồi + xà gồ tường hồi); 7. CHI TIẾT LIÊN KẾT (thép: chân cột + mặt bằng bản đế, đỉnh cột – kèo, đỉnh nóc, mối nối kèo, xà gồ – kèo, vai cột – dầm cầu trục; BTCT: chân cột – cổ móng, gối dầm mái, đỉnh dầm mái, xà gồ – dầm mái); 8. CHI TIẾT THÉP BTCT – KẾT CẤU VĂN PHÒNG (khi có BTCT: mặt cắt cột, dầm mái, dầm văn phòng, mặt đứng dầm với vùng đai dày, mặt bằng kết cấu sàn); 9. BẢNG THỐNG KÊ THÉP HÌNH – CỐT THÉP.
  - Lớp `KC-*` mới trong `chuan_ban_ve.json`; tờ nhiều hình tự thử tỷ lệ đến khi vừa khổ; mọi tờ qua tự kiểm tra (chữ chồng, đè kích thước, tràn khung).
- **Test**: 178 test (thêm 28 trong `KetCauTests`): schema 1.4; mọi mục kiểm tra KC đạt ở 3 mẫu; khung khớp trục / cao độ kiến trúc; vai – dầm – ray; chân cột ngàm / khớp theo cầu trục, ép bằng khai báo; dầm mái BTCT gối khớp; **bố trí xà gồ** (khoảng cách theo mặt dốc, nằm trên mặt mái, hai bên nóc, theo loại tôn), thanh chống xà gồ theo bước, xà gồ tường; **giằng** (mỗi khối nhiệt độ có khoang, chữ thập đủ trên mỗi hàng cột, khoảng cách giữa khoang, giằng dưới vai khi có cầu trục); **định vị móng** (mỗi cột đúng một móng, tâm trùng tâm cột, không chồng, áp lực ≤ R, nền yếu → cọc, cọc trong đài, móng băng văn phòng, giằng móng gối lên móng); bộ KC 8 / 8 / 9 tờ tự kiểm tra sạch.

### Kết quả 3 mẫu (`mau/ket_qua_moc6/`: DXF + PNG từng tờ và PDF gộp PNG; mọi tờ qua tự kiểm tra, đã soát PNG bằng mắt)
| Mẫu | Khung | Móng | Thép hình / cốt thép (sơ bộ) | Tờ KC |
|---|---|---|---|---|
| 1. Thép 1 nhịp 24 × 72 m, cầu trục 5 T | 13 khung, chân ngàm; cột I600x250, kèo I600x200, nách I900 dài 2,4 m; 2 khoang giằng | R = 150 kPa: M1 1800×2400×400 (26), M2 1200×1200×400 (6) | 73,8 t / 4,8 t | 8 (MB móng 1:150, khung 1:100, chi tiết 1:15–1:20) |
| 2. Thép 2 nhịp 2 × 30 × 120 m, 2 cầu trục, khe nhiệt | 22 khung (K-11a/b), chân ngàm; kèo I750x200, nách I1150; 4 khoang giằng | R = 70 kPa → cọc 300×300 L = 18 m: ĐC1–ĐC5 (2–9 cọc), ĐC1/ĐC2 đài ghép cột đôi khe nhiệt | 301,6 t / 12,5 t | 8 (MB 1:200, giằng 1:250) |
| 3. BTCT 18 × 54 m + văn phòng | 11 khung BTCT, cột 400×600, dầm mái 300×900 gối khớp; văn phòng 17 dầm 220×500, sàn 120 | R = 120 kPa: M1–M5, MB1 móng băng văn phòng | 10,6 t / 21,8 t | 9 (thêm tờ thép BTCT – sàn văn phòng) |

### Quyết định
1. Kết cấu dựng từ **cùng** lưới trục, cột định vị và mô hình mái của kiến trúc; mọi cao độ (đỉnh cột, vai, ray, nóc) đọc lại từ đó nên hai bộ không lệch nhau. Kiến trúc nay đọc chiều cao xà gồ, kèo, nách từ `ketCau` (nếu có) để mặt cắt kiến trúc và khung kết cấu khớp.
2. **Giao diện cho bộ giải (luồng B)**: `MoHinhKetCau.KhungNgang` – mỗi khung có `Nut` (Y, Z, gối ngàm/khớp), `Thanh` (mã `C-A`, `K-A-B-1`…, tiết diện đầu/cuối có E, A, Ix, Iy, Wx, kg/m; `KhopDau`/`KhopCuoi` = khớp xoay trong mặt phẳng), `Vai` (nút, độ lệch tâm ray). E theo vật liệu ở từng tiết diện (thép 210 000, bê tông theo cấp trong cấu hình). Bộ chuyển `KhungNgangKc → SoDoTinh` của luồng B do điều phối viên nối khi gộp. Tải chân cột sơ bộ hiện ở `LoaiMongKc.NTinhToan/MTinhToan`; khi có phản lực của bộ giải sẽ thay vào kích thước móng.
3. Tải chân cột cho móng là **ước lượng** (diện chịu tải, không tổ hợp) để định kích thước sơ bộ; ghi rõ trên bản vẽ.
4. Sức chịu tải nền: chưa khai báo `ketCau` thì chỉ thông tin (hồ sơ đang ở bước kiến trúc), đã khai báo mà thiếu R thì cảnh báo; móng tính với R mặc định 150 kPa.

### Hạn chế đã biết
- Tiết diện, bản mã, số bu lông, cốt thép đều theo cấu tạo / hàm lượng kinh nghiệm, **chưa tính** (mốc 8).
- Chi tiết liên kết vẽ một cấu tạo điển hình cho mỗi loại (theo khung điển hình), chưa vẽ riêng từng nút khác tiết diện; vai cột BTCT, cửa trời, sênô chưa có chi tiết kết cấu riêng.
- Mặt cắt móng ghép (cột đôi khe nhiệt) chỉ cắt qua một cổ móng; móng băng vẽ mặt bằng ở tỷ lệ nhỏ.
- Bộ KC hiện xuất bằng lệnh `ketcau` (DXF + PNG từng tờ); chưa gộp vào bộ hồ sơ PDF của lệnh `xuat` (bìa, danh mục) — đề xuất mốc sau.
- Chưa mở thử DXF bằng AutoCAD thật; PNG render bằng ezdxf.

## Việc còn lại (đề xuất từ mốc 1)
1. ~~Mặt đứng, mặt cắt ngang khung (cao độ đỉnh cột, vai cột, đỉnh ray, mái dốc, cửa trời) từ cùng mô hình~~ (xong ở mốc 3 luồng A); chi tiết cấu tạo theo ký hiệu chi tiết để mốc sau.
2. ~~Bố trí cửa, mặt bằng các tầng văn phòng~~ (xong ở mốc 2 luồng A); ~~cầu thang chi tiết~~ (xong ở mốc 4 luồng A).
3. ~~Hình học kết cấu, móng sơ bộ, bộ bản vẽ KC~~ (xong ở mốc 6 luồng A). Tải trọng theo TCVN 2737 (tĩnh tải, hoạt tải mái, gió theo vùng/địa hình, cầu trục), tổ hợp tải trọng; bắt đầu `NhaXuong.Structural`.
4. Xuất ETABS `.e2k` cho khung phẳng/không gian.
5. ~~Danh mục bản vẽ, đánh số tờ tự động cho bộ hồ sơ nhiều tờ; xuất PDF~~ (xong ở mốc 5 luồng A).
6. Thay `chuan_ban_ve.json` bằng chuẩn công ty, đối chiếu giới hạn khe nhiệt với TCVN 5575:2024.
