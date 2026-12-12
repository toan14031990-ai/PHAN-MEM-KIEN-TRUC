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

## Mốc 4 – Luồng B: Tải trọng và tổ hợp (hoàn thành, chờ kỹ sư kiểm tra hệ số)

### Đã làm
- **Dự án mới `NhaXuong.Structural`** (netstandard2.0, chỉ đọc mô hình đã dựng của Core, không sửa Core/Drawing). Lập tải **tiêu chuẩn** lên từng khung ngang (mỗi hàng cột khung một khung, kể cả cột đôi ở khe nhiệt; dải nhận tải đến giữa hai khung kề, khung đầu hồi đến mép mái). Phần tử khung: cột, các mặt kèo (cả vươn mái), đố và mái cửa trời, dầm sàn văn phòng, dầm sàn thao tác; toạ độ Y–Z (m).
- **Tĩnh tải** (tách TT1…TT5 theo nhóm γf: thép 1,05; BTCT 1,1; xây 1,1; vật liệu nhà máy 1,2; hoàn thiện công trường 1,3): tôn + cách nhiệt + lưới + xà gồ/giằng mái (trừ lỗ cửa trời, cộng mái và lá chớp cửa trời), bản thân kèo/cột từ tiết diện sơ bộ của mốc 3 (I tổ hợp hoặc BTCT), tường tôn/panel và xà gồ tường treo trên cột biên phía trên phần xây, dầm cầu trục + ray (lực tập trung tại tim ray + mô men lệch tâm), sàn văn phòng (bản 120 + các lớp + tường ngăn quy đổi), sàn thao tác. Tường xây ghi riêng là tải lên dầm móng.
- **Hoạt tải**: mái 0,3 kN/m² mỗi nhịp một trường hợp (HTM1, HTM2… và phương án toàn mái); sàn văn phòng theo công năng từng phòng (từ khoá tên phòng → B1 / B4 / C1 / kho, hành lang, ô cầu thang); sàn thao tác khai báo.
- **Gió** TCVN 2737:2023: Wk = 0,852 W0 · k(ze) · c · Gf, k theo công thức (12), ze = h (hoặc theo cao độ cho tường đón gió), Gf = 0,85, γf = 2,1; hệ số khí động Phụ lục F: tường D/E nội suy theo h/d, tường dọc A/B/C, mái hai dốc θ = 0° (F/G/H/I/J) và θ = 90° (F/G/H/I) nội suy theo góc dốc; ranh giới vùng theo e = min(b; 2h); khi dải nhận tải của khung nằm qua nhiều vùng thì tích phân chính xác. Nhà nhiều nhịp, cửa trời (đố đón gió/khuất gió + mái cửa trời), phần tường trên đỉnh cột (sênô). Áp lực trong ci ±0,2 (khai báo được). 8 trường hợp gió (2 chiều ngang × 2 dấu ci + 2 chiều dọc × 2 dấu ci; tự thêm phương án áp lực dương khi mái dốc đủ lớn). Lực gió dọc nhà lên tường hồi ghi riêng để tính giằng.
- **Cầu trục** TCVN 2737:2023 mục 9: Pmax/Pmin từ catalogue khai báo hoặc từ trọng lượng (bảng tham khảo, có cảnh báo), đường ảnh hưởng phản lực dầm cầu trục đơn giản (một hoặc hai cầu trục sát nhau, bỏ qua dầm qua khe nhiệt), Dmax/Dmin tại tim ray kèm mô men lệch tâm, lực hãm ngang T = 0,05(Q + Gxe)/n0 × Σy tại mặt dầm cầu trục, lực hãm dọc cho giằng; hệ số 2 / 4 cầu trục theo nhóm chế độ; hai nhịp kề cùng hoạt động.
- **Tổ hợp** mục 6: cơ bản (ψ = 1,0 / 0,9 / 0,7 cho tải chủ đạo / thứ hai / còn lại, tối đa 3 tác động, mọi phương án loại trừ nhau), tĩnh tải có lợi 0,9 + gió (nhổ, lật), tiêu chuẩn (TTGH II), đặc biệt (khi khai báo `taiTrong.dacBiet`: ψ = 0,5 / 0,3). Hệ số tổ hợp đã gồm γf × ψ × hệ số phương án; bỏ tổ hợp trùng.
- **Cấu hình** `src/NhaXuong.Structural/CauHinh/tai_trong.json`: mọi hệ số, bảng tra kèm trường `nguon` ghi điều khoản (thay bằng `--cau-hinh-tai`). Khai báo thêm mục `taiTrong` trong tệp mô hình hoặc `--tai-trong` (W0, ci, Gf, cách lấy ze, catalogue cầu trục, sàn thao tác, tải đặc biệt, tải treo mái); Core bỏ qua mục này nên không đổi schema.
- **Lệnh** `nhaxuong taitrong <tep.json> --xuat <tep.xlsx|thu_muc>`: Excel tự ghi (không cần thư viện ngoài) mỗi bảng một trang, ô diễn giải có công thức để kiểm tra tay, + CSV từng bảng; in tóm tắt gió, cầu trục, khung điển hình. `tools/kiem_tra_xlsx.py` tính lại mọi công thức bằng LibreOffice và so với giá trị phần mềm.
- **Test**: dự án `tests/NhaXuong.Structural.Tests`, 28 test với số liệu tính tay viết trong chú thích: k(z) 3 dạng địa hình và z < zmin, W0 tiểu vùng, nội suy ce theo góc dốc và h/d, khớp Ví dụ 12 hướng dẫn IBST, tích phân vùng, tải gió lên khung (chiều, độ lớn, gió dọc khung gần hồi, cửa trời, nhịp sau), Σy một/hai cầu trục, Pmax/Pmin, Dmax/Dmin/T/mô men lệch tâm, catalogue khai báo, hệ số 2 cầu trục, lớp mái, diện tích I sơ bộ, tổng tĩnh tải mái, hoạt tải từng nhịp và theo công năng phòng, ψ trong tổ hợp, không trùng tổ hợp, tổ hợp đặc biệt, công thức Excel, xuất xlsx/csv, 3 mẫu đủ tải.

### Kết quả 3 mẫu (`mau/ket_qua/tai_trong/`: Excel + CSV + nhật ký; đối chiếu trong `DOI_CHIEU.md`)
| Mẫu | Khung | Gió Wk/c (kN/m²) | Cầu trục (tiêu chuẩn) | Trường hợp / tổ hợp |
|---|---|---|---|---|
| 1. Thép 24 × 72 m | 13 | II-B: 0,680 (tính toán 1,427) | 5 T: Pmax 64,3, Dmax 91,1, T 2,50 kN | 15 / 594 |
| 2. Thép 2 × 30 × 120 m, cửa trời | 22 | II-A: 0,638 (1,340) | 2 × 10 T: Pmax 118,9, Dmax 150,7, T 4,35 kN, ψ = 0,85 khi 2 nhịp | 20 / 8142 |
| 3. BTCT 18 × 54 m + văn phòng | 11 | I-A: 0,388 (0,814) | không | 15 / 192 |

Đối chiếu: không có thuyết minh thật trong Ngữ cảnh. Hệ số khí động khớp Ví dụ 12 hướng dẫn IBST (sai lệch ≤ 0,005 do làm tròn); tính tay mẫu 1 (gió, cầu trục, tĩnh tải) khớp phần mềm; áp lực gió tính toán theo bản 2023 lớn hơn cách tính 1995 khoảng 27 %.

### Quyết định
1. **Tiêu chuẩn TCVN 2737:2023** (thay bản 1995). Các bảng tra lấy từ bản điện tử công khai; chỗ bản điện tử lỗi định dạng (F.5a cột I/J hàng 5°–15°) lấy theo EN 1991-1-4 cùng nguồn gốc và ghi rõ trong `nguon`.
2. **Tải trong trường hợp tải là giá trị tiêu chuẩn**, γf và ψ nằm trong hệ số tổ hợp, đúng cách ETABS dùng (mốc 8 xuất thẳng). Tĩnh tải tách theo nhóm γf thay vì một trường hợp TT.
3. **Không sửa Core**: số liệu tải riêng đọc từ mục `taiTrong` của chính tệp JSON (Core bỏ qua thuộc tính lạ). Khi gộp có thể chuyển lớp `KhaiBaoTaiTrong` vào Core nếu luồng A muốn đưa vào schema.
4. **Mọi giá trị kinh nghiệm** (catalogue cầu trục, xà gồ, dầm cầu trục, tiết diện sơ bộ, hệ số nhiều nhịp, cửa trời, tiểu vùng A) ghi "tham khảo/giả định/sơ bộ" trong cấu hình và in cảnh báo khi đang dùng.
5. **Số tổ hợp lớn** (mẫu 2: 8142) là đầy đủ theo quy tắc ψ (thứ tự chủ đạo/thứ hai có ý nghĩa, 24 phương án cầu trục × 8 gió × 3 hoạt tải mái). Mốc 8 giải 20 trường hợp rồi cộng tuyến tính nên không tốn; khi xuất ETABS có thể lọc bao.

### Hạn chế đã biết
- Chưa có catalogue cầu trục thật cho 3 mẫu: Pmax đang theo bảng tham khảo (có thể lệch ±20–30 %).
- Mái một dốc, răng cưa: hệ số đang lấy tạm theo bảng mái hai dốc (có cảnh báo). Ma sát gió, xoáy, động đất chưa xét.
- Nách khung, sườn, bản mã chỉ kể bằng hệ số 1,1; tường gạch trên dầm sàn văn phòng chưa kể riêng (đã có tường ngăn quy đổi).
- Hoạt tải mái chỉ xếp theo từng nhịp (chưa xếp lệch nửa nhịp).
- Bản Drawing net48 của nhánh mốc 3 đang lỗi build (`System.Index` trong `MatCat.cs`); không thuộc luồng B, báo luồng A.

## Mốc 6 – Luồng B: Bộ giải nội lực khung phẳng (hoàn thành, chờ kỹ sư soát sơ đồ tính)

### Đã làm
- **Bộ giải** `NhaXuong.Structural/NoiLuc` (netstandard2.0, không sửa Core): PTHH thanh phẳng 3 bậc tự do/nút, ma trận độ cứng trực tiếp, thanh Euler–Bernoulli kể biến dạng dọc trục; khớp đầu thanh bằng khử tĩnh; tải phân bố tuyến tính (lực đầu ngàm chính xác), lực/mô men tập trung tại nút; giải Cholesky nhiều vế phải; báo **sơ đồ biến hình** bằng tiếng Việt (nút nào, bậc tự do nào không bị cản); nút có mọi thanh khớp được giữ xoay tự động. Nội lực N, V, M tại vị trí bất kỳ phục hồi chính xác (M bậc ba). Phản lực, kiểm tra cân bằng tổng thể từng trường hợp.
- **Dựng sơ đồ tính từ mô hình** (`DungSoDoTinh`): lấy hình học khung ngang và tải tiêu chuẩn của module tải trọng mốc 4 (cột theo tim cột từ ±0.000, kèo theo mặt trên kèo kể vươn mái, đố + mái cửa trời, dầm sàn văn phòng), thêm cột văn phòng từ mô hình; nối phần tử tại giao điểm (đỉnh cột trên kèo, nóc, khe máng, dầm sàn cắt cột), chia thanh tại mọi điểm đặt lực / điểm đổi tải / giới hạn nách; hạ chân đố cửa trời ~200 mm từ mặt tôn xuống mặt kèo (giữ nguyên tổng tải). Quy đổi tải: đứng theo mặt bằng → theo chiều dài thanh (× cos α), pháp tuyến theo chiều dài thật hướng vào mặt, ngang, tập trung, mô men lệch tâm cầu trục. Tiết diện SƠ BỘ: cột từ ký hiệu cột (I tổ hợp tw = max(6; h/100), tf = max(8; b/25) hoặc chữ nhật BTCT), kèo h = L/40 có nách (mô hình bậc, h tương đương), đố cửa trời I200×100, dầm sàn 220 × L/12.
- **Liên kết** theo loại khung (`CauHinh/noi_luc.json`, có ghi nguồn): thép có cầu trục chân ngàm / không cầu trục chân khớp, cột–kèo cứng; BTCT lắp ghép chân ngàm, kèo gác khớp đầu cột; BTCT toàn khối nút cứng; chân đố cửa trời khớp; dầm sàn văn phòng gác khớp lên cột khung, liên tục qua cột văn phòng. Đổi riêng trong mục `noiLuc` của tệp mô hình (`chanCot`, `keoCot`, `dinhCotGiua`, `damSanCotKhung`, `khung`).
- **Tổ hợp và bao** (`PhanTichNoiLuc`): giải mọi trường hợp tải một lần, tổ hợp tuyến tính theo hệ số mốc 4 (đã gồm γf × ψ); bao M, N, V (lớn nhất / nhỏ nhất kèm nội lực tương ứng và mã tổ hợp) tại điểm cách nhau ≤ 0,25 m, TTGH I; bao chuyển vị nút TTGH II; bao phản lực chân cột cho móng.
- **Lệnh** `nhaxuong noiluc <tep.json> --xuat <bang_noi_luc.xlsx|thu_muc> --bieudo M,N,V [--khung …] [--png] [--so-do] [--kiem-chung <thu_muc>]`: Excel 10 trang (ThongSo, Nut, Thanh, NoiLucTH, BaoNoiLuc, CucTri, ChuyenVi, BaoChuyenVi, PhanLuc, CanBang); mỗi đại lượng một tờ A1 DXF (hình lớn: bao TTGH I đỏ/xanh; hình nhỏ: từng trường hợp tải tiêu chuẩn; ghi giá trị đầu thanh và cực trị, tự né chữ chồng, khung tên); JSON sơ đồ + kết quả.
- **Kiểm chứng** (`mau/ket_qua/noi_luc/BAO_CAO_KIEM_CHUNG.md`): (1) 13 bài có lời giải tay, 50 đại lượng – dầm đơn giản, công xôn, hai đầu ngàm, ngàm–khớp (2 cách, có khớp đầu thanh), liên tục 2 nhịp, tải tam giác, nén dọc trục, khung cổng chữ nhật chân ngàm/khớp (Kleinlogel), khung mái dốc hai khớp (phương pháp lực) và ba khớp: **sai số lớn nhất 2,7·10⁻⁸**; (2) giải lại sơ đồ tính 3 mẫu + khung văn phòng bằng **PyNite** (PTHH mã nguồn mở) qua `tools/doi_chieu_pynite.py`: lệch chuyển vị, phản lực, nội lực đầu thanh ≤ **4·10⁻¹²**; (3) cân bằng mọi trường hợp ≤ 4·10⁻⁹ kN và tổng tải đứng sơ đồ = bảng tải mốc 4.
- **Test**: `tests/NhaXuong.Structural.Tests` thêm 16 test (tổng 44): bài mẫu lời giải tay, dầm đơn giản/thanh nghiêng tính tay, báo biến hình, khung ba khớp, cân bằng + tổng tải 4 khung, đối xứng mẫu 1, liên kết + nách, chân khớp khai báo cho M chân = 0, đố cửa trời nối kèo chân khớp, BTCT kèo khớp + văn phòng (cột, dầm sàn khớp), bao chứa mọi tổ hợp và bằng Σ hệ số × trường hợp, xuất Excel/JSON. `NhaXuong.Tests` 111 test vẫn đạt.

### Kết quả 3 mẫu (`mau/ket_qua/noi_luc/`: Excel, DXF + PNG biểu đồ M/N/V, JSON sơ đồ, đối chiếu PyNite, nhật ký)
| Mẫu – khung | Sơ đồ | Tổ hợp TTGH I | M cột (kNm) | M kèo / dầm (kNm) | N cột min (kN) | uY đỉnh cột TTGH II |
|---|---|---|---|---|---|---|
| 1. Thép 24 m – trục 7 | 21 nút, 20 thanh, chân ngàm, nách 2,4 m | 301 | −247,7 ÷ 250,3 | kèo −158,3 ÷ 253,8 | −169,2 | 10,0 mm (H/807) |
| 2. Thép 2 × 30 m, cửa trời – trục 9 | 44 nút, 45 thanh | 4075 | biên −373,8 ÷ 373,8; giữa ±219,5 | kèo −364,3 ÷ 503,2 | −454,5 (cột giữa) | 28,0 mm (H/375, cột giữa 250×500 sơ bộ) |
| 3. BTCT 18 m – trục 7 | 15 nút, 14 thanh, kèo gác khớp | 100 | −118,0 ÷ 118,0 | kèo 0 ÷ 399,0 | −145,3 | 5,5 mm |
| 3. BTCT – trục 2 (có văn phòng) | 27 nút, 27 thanh, 2 cột VP, dầm S2 | 100 | −93,3 ÷ 94,0 | dầm S2 −193,2 ÷ 137,1 | −342,9 (cột VP) | 4,7 mm |

### Quyết định
1. **Dựng sơ đồ từ hình học + tải mốc 4** vì nhánh này dựng trên PR 6, chưa có `MoHinhKetCau` của luồng A (đang ở nhánh `claude/project-thread-afl8cd`, dựng trên PR 9). Bộ giải chỉ ăn `SoDoTinh` trung lập; khi gộp, viết bộ chuyển `KhungNgangKc → SoDoTinh` (giữ tên thanh của luồng A) để sơ đồ tính khớp bản vẽ khung ngang. Tải vẫn đặt theo phần tử mốc 4.
2. Biểu đồ vẽ trong `NhaXuong.Drawing/BanVe/BieuDoNoiLuc.cs` với dữ liệu trung lập (Drawing không tham chiếu Structural); layer `KC-NL-*` thêm lúc chạy, không sửa `chuan_ban_ve.json`.
3. Nách khung mô hình bằng đoạn thanh bậc có h tương đương (h_nách + h_kèo)/2 trên chiều dài nách – đủ cho mốc sơ bộ; mốc 8 có thể chia nhỏ đoạn vát.
4. Dầm sàn văn phòng giữ đoạn công xôn ngắn ngoài cột khung (mép sàn) để không mất tải; nhịp trong gác khớp lên cột khung.
5. Bảng nội lực là giá trị **từng trường hợp tiêu chuẩn** + **bao tổ hợp tính toán**; không in toàn bộ 4075 tổ hợp (mẫu 2) mà ghi mã tổ hợp gây cực trị.
6. **E bê tông**: cấu hình B25 = 30 000 MPa (TCVN 5574:2018); luồng A dùng B20 = 27 500 MPa (`ket_cau.json`). Đã thống nhất với luồng A: bộ chuyển `KhungNgangKc → SoDoTinh` lấy E từ `TietDienKc` (một nguồn duy nhất, đổi cấp bê tông ở cấu hình của luồng A); liên kết mặc định hai luồng trùng nhau (dầm mái BTCT `KhopDau/KhopCuoi` = true). `KhungNgangKc` không có đố cửa trời và dầm sàn văn phòng: bộ chuyển cần bổ sung hai phần này từ hình học mốc 4.

### Hạn chế đã biết
- Tuyến tính bậc nhất: chưa P-Δ, chưa giảm độ cứng BTCT do nứt; chưa so chuyển vị với giới hạn – mốc 8.
- Cột tính từ ±0.000 (chưa kể chiều sâu cổ móng); vai cột không tạo nút lệch tâm (lệch tâm đã là mô men trong bảng tải).
- Mẫu 2: chuyển vị ngang cột giữa H/375 với tiết diện sơ bộ 250×500 – dấu hiệu cần tăng tiết diện ở mốc 8.
- Chỉ giải khung ngang phẳng; gió dọc nhà lên tường hồi, lực hãm dọc (cho giằng) chưa giải.
- Chưa mở thử DXF biểu đồ bằng AutoCAD thật; PNG render bằng ezdxf (đơn sắc).

## Việc còn lại (đề xuất từ mốc 1)
1. ~~Mặt đứng, mặt cắt ngang khung (cao độ đỉnh cột, vai cột, đỉnh ray, mái dốc, cửa trời) từ cùng mô hình~~ (xong ở mốc 3 luồng A); chi tiết cấu tạo theo ký hiệu chi tiết để mốc sau.
2. ~~Bố trí cửa, mặt bằng các tầng văn phòng~~ (xong ở mốc 2 luồng A); cầu thang chi tiết để mốc 4.
3. ~~Tải trọng theo TCVN 2737 (tĩnh tải, hoạt tải mái, gió theo vùng/địa hình, cầu trục), tổ hợp tải trọng; bắt đầu `NhaXuong.Structural`~~ (xong ở mốc 4 luồng B); ~~giải khung~~ (xong ở mốc 6 luồng B); chọn tiết diện ở mốc 8.
4. Xuất ETABS `.e2k` cho khung phẳng/không gian (có sẵn JSON sơ đồ tính + tải của mốc 6 làm đầu vào).
5. Danh mục bản vẽ, đánh số tờ tự động cho bộ hồ sơ nhiều tờ; xuất PDF.
6. Thay `chuan_ban_ve.json` bằng chuẩn công ty, đối chiếu giới hạn khe nhiệt với TCVN 5575:2024.
