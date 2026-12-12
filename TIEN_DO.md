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

## Việc còn lại (đề xuất từ mốc 1)
1. ~~Mặt đứng, mặt cắt ngang khung (cao độ đỉnh cột, vai cột, đỉnh ray, mái dốc, cửa trời) từ cùng mô hình~~ (xong ở mốc 3 luồng A); chi tiết cấu tạo theo ký hiệu chi tiết để mốc sau.
2. ~~Bố trí cửa, mặt bằng các tầng văn phòng~~ (xong ở mốc 2 luồng A); ~~cầu thang chi tiết~~ (xong ở mốc 4 luồng A).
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

## Mốc 5 – Luồng B: Dự toán sơ bộ phần kiến trúc (`NhaXuong.DuToan.MoHinh`, lệnh `nhaxuong dutoan`)

### Căn cứ
- **Chi phí: TT 36/2026/TT-BXD** (ban hành 26/6/2026, hiệu lực 01/7/2026, bãi bỏ TT 11/2021, TT 14/2023 và một phần TT 60/2025), Phụ lục III: bảng 3.3 chi phí chung (công trình công nghiệp 6,2 % khi ≤ 40 tỷ … 4,6 %), 3.5 chi phí không xác định được khối lượng từ thiết kế 2,0 %, 3.6 thu nhập chịu thuế tính trước 6,0 %, 3.7 nhà tạm 1,1 % … 0,85 %, 3.8 cách tổng hợp. Số liệu đọc qua công cụ đọc web (máy phát triển bị chặn trang .gov.vn), **cần soát toàn văn**. Mọi tỷ lệ là cấu hình (`du_toan_kien_truc.json`).
- **Định mức**: bảng tra mốc 3 (TT 38/2026, phần lớn mã CHƯA đối chiếu văn bản, hao phí ước tính). **Giá vật liệu**: bảng giá chung mốc 2 (**giả lập**). **Đơn giá nhân công, ca máy**: bảng **giả lập** nhúng sẵn (thay bằng công bố của tỉnh).
- Thư mục Ngữ cảnh **không có dự toán G8 thật**, nên chưa đối chiếu được khối lượng/giá với hồ sơ thật (xem `mau/ket_qua/du_toan_kt/DOI_CHIEU.md`).

### Đã làm
- **Dự án mới `src/NhaXuong.DuToan.MoHinh`** (netstandard2.0, tham chiếu Core + DuToan, ClosedXML 0.104 để ghi Excel). Không sửa Core.
- **Bóc khối lượng kiến trúc từ mô hình đã dựng** (`BocKhoiLuongKienTruc`), đọc đúng đối tượng mà bản vẽ đọc nên khớp bản vẽ; mỗi dòng có **diễn giải kiểu G8** ("TB-A-1 (trục A): 72,40 × 1,50 − cửa 11,40 m² (CT1, CTH1) = 97,20 m² × dày 0,20"):
  - Tường xây (m³) theo vật liệu + chiều dày + lớp chiều cao: tường bao, tường văn phòng, vách ngăn, tường sênô; trừ lỗ cửa giao với dải xây (theo cao độ bậu, tầng), trừ cột nằm trên tim tường.
  - Trát ngoài / trong (m²), bả (tường văn phòng; tường xưởng theo cấu hình), sơn ngoài / trong (đã bả / không bả); trừ phần ốp WC.
  - Ốp gạch WC (chu vi phòng × cao ốp − cửa), ốp trang trí mặt ngoài (alu) theo `opTrangTri`.
  - Nền theo **cấu tạo nền của mô hình**: bê tông (mác từ "B20" → M250, cách thi công theo cấu hình), cốt thép lưới (D10a200 → kg/m²), tăng cứng, nilon, cấp phối đá dăm, cát đắp K95; lớp không nhận ra vẫn thành dòng để đánh dấu THIẾU MÃ. Diện tích nền = hộp mặt ngoài bao che trừ chiều dày tường. Lát gạch văn phòng = Σ diện tích thông thuỷ các phòng.
  - Mái tôn theo mặt dốc (÷ cosα), trừ tấm lấy sáng, cộng mái cửa trời; tôn PU 3 lớp dùng vật tư tôn cách nhiệt; bông thuỷ tinh + lưới; tấm lấy sáng; úp nóc (nóc + cửa trời); diềm hồi; lá chớp cửa trời.
  - Vách bao che phía trên phần xây: tôn / panel EPS / PU / bông khoáng; mặt dọc lên đến mặt kèo tại tường, mặt hồi tích phân theo dốc mái; trừ cửa.
  - Cửa theo **bảng thống kê cửa** (mã, R × C, số bộ).
  - Máng xối theo từng máng, ống thoát nước = số ống × (miệng máng − cốt sân + 0,5 m), phễu thu.
- **Gán mã** bằng `GanMaDinhMuc` (mốc 3) với **thuộc tính truyền thẳng từ mô hình** (dày tường/trát, mác vữa, đường kính ống/thép, độ dày tôn, loại panel, mác + cách thi công bê tông). Đổi khối lượng sang đơn vị định mức (m² → 100m2, m → 100m, kg → tấn).
- **Đơn giá**: hao phí cụ thể hoá (vữa → xi măng/cát), VL theo bảng giá chung (kỳ mới nhất, trung vị khu vực) + **báo giá bổ sung** (`--gia-bo-sung`, chỉ lấp chỗ công bố giá không có), NC theo bậc thợ, M theo ca máy; % vật liệu khác.
- **Tổng hợp**: VL, NC, M → T; C = T × tỷ lệ (tra bậc theo T); TT; GT; TL = (T + GT) × 6 %; G; GTGT; Gxd; nhà tạm = G × tỷ lệ × (1 + GTGT); bằng chữ.
- **Đánh dấu**: `CẦN CHỌN MÃ (đang tạm tính)` khi mã tạm tính hoặc nhiều mã (vẫn tính tiền bằng mã gợi ý 1, ô vàng); `THIẾU MÃ` (không tính tiền, ô đỏ); `THIẾU GIÁ: <mã vật tư>` (vật tư đó tính 0, ô đỏ). Sheet *Can bo sung* + tệp `_can_chon.csv` dùng được ngay với `nhaxuong dinhmuc chon`.
- **Excel kiểu G8** (`XuatExcelG8`): Tong hop (kinh phí), Du toan chi tiet (có diễn giải), Don gia chi tiet, Phan tich vat tu, Tong hop vat tu, Can bo sung, Thong so. **Toàn bộ thành tiền là công thức** (đơn giá chi tiết → ô giá ở Tổng hợp vật tư; khối lượng vật tư = SUMIFS phân tích); kiểm bằng LibreOffice: 577–753 công thức mỗi tệp, 0 lỗi.
- **Tệp nhập G8** `_nhap_G8.xlsx`: STT | Mã hiệu | Nội dung | Đơn vị định mức | Khối lượng (+ diễn giải, ghi chú đánh dấu).
- **Bảng tra mốc 3 bổ sung 9 mã** (đều ghi "mốc 5"): `TT.XAY.GACHRONG`, `AK.31110` (ốp gạch – chưa đối chiếu), `TT.OPALU`, `TT.VACHPANEL`, `TT.UPNOC`, `TT.DIEMMAI`, `TT.PHEUTHU`, `TT.NILON`, `TT.NEN.CPDD`; 5 vật tư mới (`NILON`, `PK.UPNOC`, `PK.DIEM`, `TAM.ALU`, `PHEU.THU`); ống BB.13107/13108 đổi điều kiện từ `d=110`/`d=140` thành khoảng (`d≤125`, `125<d≤160`) để ống D114 của mô hình khớp. Kết quả mốc 3 trong `mau/dinh_muc/ket_qua/` chạy lại: đối chiếu G8 giả lập 19/22 cùng mã (trước 18), gán 2 bảng công việc mẫu không đổi.
- **Test**: dự án `tests/NhaXuong.DuToan.MoHinh.Tests`, 27 test (khối lượng mẫu 1/3 kiểm bằng tính tay, cửa khớp thống kê cửa ×3 mẫu, sênô, ốp WC, vách panel, mái PU, gán mã theo thuộc tính, đổi đơn vị, đơn giá VL/NC/M, tỷ lệ TT 36, tra bậc, thiếu giá / thiếu mã / tạm tính / từ điển người dùng, báo giá bổ sung không đè công bố, Excel đủ sheet + công thức + đánh dấu, tệp nhập G8, đọc số thành chữ). Test DuToan 253 (sửa 1 test: AK.31110 nay có trong bảng tra), Core/Drawing 141: đều đạt.

### Kết quả 3 mẫu (`mau/ket_qua/du_toan_kt/`, giá GIẢ LẬP)
| Mẫu | Dòng | Gán chắc | CẦN CHỌN | THIẾU MÃ | THIẾU GIÁ | Tổng (gồm GTGT, nhà tạm) |
|---|---|---|---|---|---|---|
| 1. Thép 24 × 72 | 27 | 10 | 17 | 0 | 2 | 2,81 tỷ |
| 2. Thép 2 × 30 × 120 | 26 | 10 | 16 | 0 | 1 | 11,54 tỷ |
| 3. BTCT 18 × 54 + VP | 34 | 16 | 18 | 0 | 1 | 2,43 tỷ |

### Quyết định
1. **Dự án riêng `NhaXuong.DuToan.MoHinh`** thay vì thêm vào Core hay DuToan: DuToan giữ không phụ thuộc mô hình (nhập giá, định mức dùng độc lập), Core không phụ thuộc dự toán; phần kết cấu sau mốc 8 thêm vào cùng dự án.
2. **Bóc khối lượng bằng mô tả kiểu dự toán + thuộc tính mô hình**, rồi gán mã bằng bảng tra mốc 3 (không gán cứng mã trong code): sửa bảng tra hoặc từ điển người dùng là đổi mã, không phải sửa phần mềm.
3. **Dòng CẦN CHỌN vẫn tính tiền** bằng mã tạm tính / gợi ý 1 để dự toán sơ bộ không bị thiếu hạng mục lớn (cửa, vách, phụ kiện mái), nhưng luôn đánh dấu; chỉ THIẾU MÃ mới để 0.
4. **Bê tông nền giả định thương phẩm đổ bơm** (`nen.thiCongBeTong = "bom"`) vì mô hình chưa có ô này; ghi rõ trong báo cáo, để trống để chuyển thành CẦN CHỌN.
5. **Trát/sơn trừ lỗ cửa, không cộng má cửa**; ngưỡng trừ lỗ là cấu hình (`truLoCuaToiThieuM2`, mặc định trừ mọi lỗ).
6. Nền nhà xưởng (bê tông, thép lưới, CPĐD, cát) tính trong phần kiến trúc theo yêu cầu mốc 5; mốc 8 có thể chuyển sang kết cấu bằng cấu hình nếu công ty tách khác.
7. Bố cục tệp nhập G8 theo cách nhập Excel thông dụng (STT, Mã hiệu, Nội dung, Đơn vị, Khối lượng); **chưa thử trên bản G8 thật**.

### Hạn chế / việc còn lại
- **Cần 1 dự toán G8 thật** của nhà xưởng tương tự để đối chiếu khối lượng và mã (`dinhmuc doichieu --hoc`), và thử nhập `_nhap_G8.xlsx` vào G8.
- **Cần công bố giá, đơn giá nhân công, giá ca máy thật của tỉnh**; hiện mọi số tiền chỉ để kiểm tra phần mềm.
- Chưa tính: giằng tường BTCT, lanh tô, trần, cầu thang (hoàn thiện, lan can), vỉa hè, rãnh, ram dốc, điện nước, chống sét; má cửa; trát cột/dầm BTCT lộ ra; sàn tầng 2 văn phòng (kết cấu).
- Ống thoát nước giả định chạy thẳng từ miệng máng xuống cốt sân + 0,5 m; chưa tính ống ngang, cút theo tuyến thực.
- Cát đắp nền: cấu tạo chỉ ghi "từng lớp 200" nên lấy 300 mm (cấu hình được qua cấu tạo nền `dày …`); kỹ sư sửa theo cao độ san nền.
- `NhaXuong.Drawing` (luồng A, từ mốc 3) build đích net48 báo lỗi `System.Index` ở `BanVe/MatCat.cs` dòng 348 (`tuong[^1]` không có trong .NET Framework 4.8), nên `dotnet build` cả solution lỗi; đích net8.0 và mọi test chạy bình thường. Luồng A sửa (thay bằng `tuong[tuong.Count - 1]`).
