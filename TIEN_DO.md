# TIẾN ĐỘ

## Bốn tờ thép văn phòng theo bản mẫu kết cấu văn phòng (27/12/2026)

- `KC-THEP-COT` (`ThepCotKc`): mặt đứng thép cột từng loại theo tầng, vùng đai dày, nối chồng trên mặt sàn, neo thép ở đỉnh cột biên, cột giữa. Cột văn phòng nay cắt thép theo từng tầng trong bảng thống kê; đai dày 1000 mỗi đầu đoạn cột ở cả bản vẽ và thống kê.
- `KC-THEP-SAN`, `KC-THEP-SAN-VP` (`ThepSanKc`): mặt bằng thép lớp dưới, lớp trên, mặt cắt qua dầm. Số hiệu trùng bảng thống kê. Thép viền lỗ thang chỉ ghi chú, chưa vào thống kê.
- `KC-THEP-THANG` (`ThepThangTo`, tính ở `ThepThangKc`): thép bản thang, chiếu nghỉ, dầm thang tính theo sơ đồ dầm đơn giản cho từng kiểu; có trong thống kê và thay tỷ lệ kg/m³ trong dự toán. Chưa kiểm tra võng, nứt.
- `KC-CT-LANH-TO` (`LanhToTo`, tính ở `LanhToKc`): lanh tô cửa tường xây theo bề dày tường và bề rộng cửa. Thép vào thống kê cốt thép; bê tông, ván khuôn, thép vào dự toán, khối xây trừ phần lanh tô chiếm chỗ.
- Bản mẫu còn bể tự hoại và lanh tô riêng của công trình đó: không lấy.

## Ba tờ chi tiết kết cấu theo bộ bản vẽ mẫu anh Toản gửi (27/12/2026)

- Tờ `KC-QUY-DINH-THEP` (`QuyDinhThepKc`, khung thép): 12 loại liên kết hàn có hình, bảng lực siết bu lông 8.8, bu lông neo và mặt bằng định vị theo từng kiểu chân cột, vật liệu, quy định gia công lắp dựng.
- Tờ `KC-CT-XA-GO` (`ChiTietXaGoKc`): từng loại thanh xà gồ mái, xà gồ tường (chiều dài, vị trí lỗ, số thanh), bản mã xà gồ, thanh giằng xà gồ, thanh chống xiên cánh dưới kèo, giằng mái thanh tròn qua bụng kèo với đệm nửa ống, tăng đơ.
- Tờ `KC-CT-CO-MONG` (`ChiTietCoMongKc`): mặt cắt cổ móng, mặt cắt dọc và ngang giằng móng.
- Kích thước, thép, bu lông lấy từ mô hình từng nhà; bản mẫu chỉ cho cách thể hiện và các quy định cố định.
- Thanh chống xiên cách 2 xà gồ là giả thiết có sẵn trong tính khung (`chongXienMoiNXaGo`), trước đây không tờ nào vẽ. Số thanh, chiều dài, bản mã, bu lông tính ở `ChongXienKc`; tờ chi tiết, thống kê thép hình, thống kê bu lông và dự toán cùng đọc từ đó. Chiều dài lấy theo kèo ngoài đoạn nách.
- Bản mẫu nối xà gồ bằng 4 bu lông trên bản mã rộng 150; phần mềm giữ 2 bu lông, bản mã rộng 120 như thống kê hiện có.

## Lấy kiến trúc theo bản vẽ mẫu: WC mẫu 5, mặt tiền mẫu 5, tờ chi tiết xưởng (27/12/2026)

- WC mẫu 5 (`MauVeSinh.KhoangDem`): khoảng đệm 2000 × 1200 ở giữa, cửa nam và nữ hai cánh đối nhau, đứng ngoài không nhìn vào trong. Chọn được ở khu WC chính và khu WC thêm. Cần có cả nam và nữ, chỉ một bên thì về mẫu 1.
- Mặt tiền mẫu 5 (`MauMatTien.ThapGoc`): tháp góc ốp alu cao hơn tường, kính đứng nối với dải kính ngang thành chữ L, lam nhôm ngang, dải mái ngang. Chỉ cho mặt tiền đầu hồi của xưởng; mặt dài hoặc không đủ chỗ thì về khung cổng. Mặt đứng, mặt bằng, 3D, khối lượng cùng lấy từ `MatTien`.
- Nhóm tờ `CT-XUONG` (`ChiTietMai.Xuong.cs`), tối đa 9 hình: đầu và bệ cửa sổ, ốp góc tường, úp nóc và ke chắn nước, đai ống thoát nước, mái hiên cửa xe, treo cửa trượt, hè và rãnh, đường dốc. Hình nào nhà không có thì không vẽ.
- Mẫu cũ và lựa chọn mặc định không đổi. Chưa lấy: mặt cắt WC, hố ga, bể nước.

## Xà gồ tường theo từng đoạn tường, ba tờ kết cấu còn đè chữ và tràn khung (27/12/2026)

- Xà gồ tường (`DungKetCau.XaGo`) tính theo từng đoạn tường có chiều cao xây khác nhau. Trước đây cả mặt nhà lấy theo đoạn xây cao nhất, nên nhà có văn phòng trong xưởng bị thiếu xà gồ ở phần tường thấp, văn phòng cao hơn đỉnh cột thì xà gồ nằm trên cả mái. Khối lượng xà gồ tường, bu lông của các nhà này tăng theo.
- Tờ hệ giằng cột: đầu hồi trục 1 xây kín, không có xà gồ tường thì vẽ đầu hồi kia.
- Sơ đồ tính khung: mã cột nằm hẳn bên trái nét cột, độ lệch vai ghi ngoài điểm ray, hai vai lệch cao độ 100 mm không còn đè chữ. Chi tiết đỉnh cột chừa đủ chỗ cho ba chuỗi kích thước bên trái.

## Tờ mặt đứng triển khai khung tràn khung (27/12/2026)

- Phần chừa trên mái cho hai chuỗi kích thước tính theo mm giấy (`KhungTrienKhaiKc`), trước cố định 900 mm nên tràn khung ở nhà 24×60 ba tầng, cầu trục 10 tấn. Tỷ lệ in các hồ sơ khác không đổi.

## Thang lên mái ở góc nhà, có trên mặt bằng, kéo được (27/12/2026)

- Thang có trên mặt bằng mọi tầng của xưởng (block `NX_THANGMAI_MB_TANG`, chữ "THANG LÊN MÁI"); trước đây chỉ có ở mặt bằng mái, mặt đứng, mặt cắt.
- Mặc định ở góc nhà (`Drawing/BanVe/ChoThangMai.cs`): tránh cửa, mái canopy, ống thoát nước, ram dốc; ưu tiên góc xa mặt tiền, tường không có máng xối ngoài, cách cửa sổ từ 1 m. Góc nào cũng vướng thì lấy chỗ trống gần góc nhất. Phương án cũ chưa dời thang cũng về góc.
- Kéo trên mặt bằng quanh cả bốn mặt tường, thang tự xoay vuông góc với tường; Ctrl+Z, "Trả về chỗ cũ" dùng được. Chỗ vướng thì nép sang bên tối đa 1,5 m, không được thì giữ chỗ cũ và nêu lý do. Lưu ở `kienTruc.doiThangMai` theo trục đầu gian.
- Mặt đứng, mặt cắt, mặt bằng mái, mô hình SketchUp lấy chung một chỗ. Mặt bằng phóng to khối văn phòng không vẽ thang. IFC chưa có thang này.
- Khối lượng, dự toán, tiến độ có hai dòng cho thang: thép (tấn, kể cả lồng bảo vệ) và sơn (m²), xếp ở MÁI VÀ PHỤ KIỆN MÁI. Số lấy từ `CauTaoThangMai`, cũng là chỗ mô hình SketchUp dựng thang. Dòng thép dùng mã tạm tính `TT.THANG.MAI`, bảng dự toán ghi CẦN CHỌN MÃ.
- Đã kéo thử trên hộp thoại (Mono), chưa thử trong AutoCAD thật.

## Mô tả bằng chữ: nhà nhiều tầng (27/12/2026)

- "xưởng 18x48m 2 tầng", "cao 2 tầng" đọc ra số tầng xưởng dù không đứng ngay sau chữ "xưởng". Số tầng đứng sau chữ "văn phòng" là của văn phòng, có thông báo.
- Xưởng nhiều tầng không nhập đỉnh cột: tầng trên cùng cao như các tầng dưới (ít nhất 4 m), có cầu trục thì nâng từng 0,5 m tới khi đỉnh ray cách sàn 3,5 m. Số đã nhập giữ nguyên, thấp quá vẫn báo lỗi.
- Lệnh `ketcau`, `ve` chỉ xuất DXF: gặp `--pdf`, `--dxf`, `--ho-so` thì dừng và chỉ sang `hosokc`, `xuat`.

## Cột cao từ 13 m của khung thép một tầng (26/12/2026)

- Nguyên nhân không đạt: cột chỉ được giữ ngoài mặt phẳng khung ở chân, vai cầu trục và đỉnh. Đoạn cột dài hơn 12 m (`giang.doanCotCanChong`) nay có thêm hàng thanh chống dọc nhà ở giữa, mỗi đoạn tối đa 8 m (`giang.doanCotToiDa`); chữ X của giằng cột có nút đúng cao độ đó. Nằm chung trong `ThanhChongDs` (ký hiệu CC) nên bản vẽ, thống kê, 3D, IFC, ETABS, Revit cùng lấy.
- Thanh chống tính nén theo lực cắt quy ước Vf của các cột nó giữ, tự lên cỡ, ghi ở `ketCau.thanhChongCot`.
- Cỡ cột thường dùng không đủ mới dò thêm cỡ lớn (h tới 1600, b tới 600, bản tới 20/40 mm), rồi thử giảm lại (`ThietKeKhungThep.CotCao.cs`). Không cỡ nào đạt thì đưa vào cỡ gần đạt nhất và nêu điều kiện còn thiếu.
- Kết luận và bảng thông báo nêu thẳng tên cấu kiện không đạt. Móng nông do người dùng nhập thì ghi cần đáy móng sâu bao nhiêu để chôn bu lông neo.
- Tệp mẫu 1, 2, 3 để trống chiều sâu móng (trước ghi 1,5 và 1,8 m) như thư viện mẫu trong phần mềm: nâng nhà lên cao thì phần mềm tự hạ đáy móng.
- Chưa tính: liên kết thanh chống vào bụng cột (vẽ theo cấu tạo, có sườn hai bên). Cột hình H cán nóng dừng ở cỡ lớn nhất trong bảng.

## Nhà cỡ lạ: bản vẽ và số nhập (26/12/2026)

- Bản vẽ: nhà dài 300–500 m, rộng tới 200 m, ngắn 6–12 m, mái dốc 50 %, nhiều tầng không còn tràn khổ, đè chữ. Tỷ lệ đang chọn không vừa hình thật thì thử tỷ lệ kế tiếp; mặt đứng giằng cột nhà dài cắt thành 2–4 đoạn theo trục (`HeGiangCotKc.cs`); bảng không vừa bên phải thì xếp thành dải dưới (`ToNhieuHinhKc.XepBangDuoi`).
- Văn phòng một tầng không chừa ô thang. Rà soát TN-06 bỏ qua dải một ô lưới sát mép nên không báo nhầm.
- Cao trần nhập dưới 2,4 m hoặc cao hơn tầng thì báo ngay trên số nhập, kể cả khi nhà chưa có phòng; đang làm trần mà dưới 2,0 m là lỗi (`KiemTraNhapLieu.KiemTraCaoTran`).
- Chọn tiết diện khung thép lặp tối đa 12 vòng (trước 6).
- Kiểm thử: `KichThuocNhaTests`, có nhà thép 2 tầng 18 × 48 m, đỉnh cột +14.
- Còn báo KHÔNG ĐẠT (đúng, không nới tiêu chuẩn): nhà một mái đôi rộng 200 m, mái dốc 50 %, khung BTCT 2 tầng nhịp lớn, bước cột 15–18 m. Văn phòng cao hơn đỉnh cột xưởng chỉ cảnh báo, hình cắt chưa đẹp.

## Song ngữ Việt – Trung / Anh / Hàn (26/12/2026)

- Ô **Ngôn ngữ** trên hộp thoại, trong hộp Tiến độ và Thuyết minh; lệnh thêm `--song-ngu trung|anh|han` (`xuat`, `hosokc`, `thuyetminh`, `tiendo`, `trich`). Để "Chỉ tiếng Việt" thì mọi thứ ra như cũ.
- Bản vẽ: chữ Việt ở trên, bản dịch ở dưới trên layer riêng `DICH-TRUNG`, `DICH-ANH`, `DICH-HAN`. Bảng, ghi chú, đường dẫn, khung tên chừa chỗ cho dòng dịch ngay khi xếp (`BoCuc/DoanNgat.cs`); chữ còn lại do `HoSo/DichBanVe.cs` tìm chỗ trống, hết chỗ thì bỏ dòng dịch và báo số lượng, không đè lên chữ khác.
- Biện pháp thi công (Word, PDF), tiến độ (Excel, Project) cũng song ngữ. Công thức Excel giữ nguyên. Thuyết minh kiến trúc, kết cấu chưa có bản dịch, vẫn chỉ tiếng Việt.
- Từ điển `Core/SongNgu/tu_dien.tsv` khoảng 2.900 mục, không cần mạng; số và mã hiệu thay bằng `#` nên một mục dùng cho mọi kích thước. Sửa hoặc thêm từ: tệp `tu_dien_rieng.tsv` trong `Documents\NhaXuong`. Câu người dùng tự gõ mà từ điển chưa có thì giữ tiếng Việt và báo.
- Bản dịch do máy soạn, chưa có người bản ngữ rà.
- Nhập CAD đã sửa tay bỏ qua các layer dịch.
- Đã kiểm: quét 20 nhà mẫu × 3 thứ tiếng (A3, A1 kiến trúc, A1 kết cấu). Chưa mở trong AutoCAD, Word, Excel, Project thật.

## Chữ nhãn hiệu AutoCAD, giấy phép thư viện (26/12/2026)

- Tên trong danh sách ứng dụng của Windows bỏ chữ "(AutoCAD, Revit)". Bộ cài và cửa sổ tài khoản có chú thích nhãn hiệu, câu không liên kết với Autodesk.
- `GIAY-PHEP.txt` trong gói cài có thêm chú thích nhãn hiệu và giấy phép các thư viện .NET (trước đây chỉ có mẫu xe, cây, three.js).
- Giữ nguyên tên tệp `NhaXuong.AutoCAD.dll`, lệnh `NHAXUONG_DWG`: máy đã cài cần để tự cập nhật, người dùng đã quen.

## Lối vào từ trên cao cho nhà văn phòng (26/12/2026)

- Nhà nhóm F4.3 cao PCCC (1.4.9) không quá 15 m thì QCVN 06:2022/BXD không bắt buộc bãi đỗ xe chữa cháy (6.2.2.1) và lối vào từ trên cao (6.3.5); trên 15 m thì bắt buộc. Phần mềm bố trí ở cả hai trường hợp, thông báo ghi rõ chiều cao và điều khoản.
- Dùng cửa sổ, ô vách kính sẵn có ở mặt tiền; vách kính có một cánh mở quay ở ô giữa hàng dưới, cùng tam giác đỏ và biển. Hình dạng ô mở ở `Core/QuyTac/LoiVaoTrenCao.cs`, CAD và SketchUp dùng chung.
- Sân đường nhà văn phòng: bãi đỗ xe chữa cháy nằm trên đường trước nhà, dài theo Bảng 15 (trước đây lấy nhầm Bảng 16 của nhóm F5).
- Chưa xét: miễn bãi đỗ cho nhà không quá 50 người mỗi tầng, nhà cao trên 50 m, nhà có sprinkler.

## Mặt tiền full kính (26/12/2026)

- Mẫu 4 `FullKinh` cho xưởng và nhà văn phòng: ô kính thật từ cao 100 tới dưới dầm từng tầng (nhà một tầng là các hàng chồng nhau), kính ốp cùng màu nối các ô trước sàn và cột, viền alu, lam đứng ở trục cột, logo góc phải trên cùng. Tường sau kính ốp vẫn giữ.
- Ống thoát nước ở mặt full kính chuyển vào trong nhà, cạnh cột. Mái đón hạ cho vừa dải kính ốp trước sàn tầng 2.
- Lối vào từ trên cao ở hai hông và phía sau giữ nguyên.
- Chưa có: tính khung xương nhôm, bát liên kết theo gió; kiểm tra dải ngăn cháy giữa các tầng ở vách kính; chưa mở trong AutoCAD, SketchUp, Revit thật.

## Xuất thuyết minh ra Word và PDF (26/12/2026)

- Nút **Thuyết minh…** và lệnh `nhaxuong thuyetminh`: ba tập kiến trúc, kết cấu, biện pháp thi công; Word và PDF cùng nội dung. Dùng cho nhà xưởng và nhà văn phòng.
- Kiến trúc: `Core/ThuyetMinh/ThuyetMinhKienTruc.cs`. Kết cấu: thêm căn cứ và giải pháp (`HoSo/GiaiPhapKetCau.cs`) trước phần tính có sẵn. Biện pháp: `DuToan.MoHinh/ThuyetMinh/ThuyetMinhThiCong.cs`, lấy ngày, máy, người từ tiến độ.
- Bỏ chữ "sơ bộ" và tên mốc phát triển trong thuyết minh; ghi "tính theo địa chất và thông số đã nhập", vẫn nêu nguồn địa chất.
- Tiêu chuẩn tra trên mạng 26/12/2026, chưa so bản in. Lực ép cọc theo TCVN 9394:2012 (`LucEpCoc.cs`), lấy cận dưới. Chưa có: tính toán giàn giáo, cẩu lắp, cấp điện nước thi công.
- Phần **mô hình tính toán và nội lực** của tập kết cấu (`HoSo/ThuyetMinhMoHinh.cs`, hình ở `HoSo/VeSoDo.cs`): sơ đồ không gian, tên và tiết diện cấu kiện, liên kết, gán tải từng trường hợp, biểu đồ bao M, V, N, chuyển vị, phản lực, hệ số sử dụng. Hình và số lấy từ mô hình đã thiết kế, cũng là mô hình ghi ra `_MO-HINH-ETABS.e2k` kèm hồ sơ. Hình trong Word là EMF, trong PDF là nét vẽ.
- Số ETABS chỉ in khi đã chạy `etabs-run` trên `_MO-HINH-ETABS.json` và số phần mềm trong tệp trùng phương án đang xuất; kết quả của bộ giả lập bị từ chối. Mới thử bằng bộ giả lập, chưa có lần chạy ETABS thật nào đưa vào thuyết minh.

## Cột thép hình H (26/12/2026)

- Ô "Loại cột" có ba nút: bê tông, thép I (tổ hợp hàn, như cũ), thép H (cán nóng). Trường `khoiNha.kieuCotThep` (`ToHop` mặc định, `HCanNong`); tệp cũ không đổi kết quả. Mô tả bằng chữ nhận "cột thép H".
- Bảng 20 cỡ JIS G 3192 ở `KetCau/ThepHinhH.cs`; A, Ix, Iy có kể góc lượn, khớp bảng nhà sản xuất trong 0,5 %. Tính toán chỉ chọn cỡ trong bảng; vượt cỡ lớn nhất thì báo đổi sang thép I.
- Đi hết các phần: bản vẽ KC (thân cột một chi tiết, không hàn bụng – cánh), 3D, IFC, Revit, ETABS (.e2k, API: hệ số A, Ix, Iy cho góc lượn), thống kê, dự toán (AI.11211), thuyết minh.
- φy, φb vẫn theo công thức tiết diện tổ hợp hàn, thiên về an toàn. ETABS mới kiểm bằng bộ giả lập, chưa mở trong ETABS thật.

## Cột thép vát (26/12/2026)

- Nút thứ tư "CỘT VÁT" ở ô "Loại cột" (`khoiNha.kieuCotThep = Vat`), mô tả bằng chữ nhận "cột vát", "cột chéo". Chỉ cột biên của nhà thép không cầu trục; có cầu trục thì phần mềm báo và dùng cột chữ I đều. Cột giữa, cột hồi vẫn chữ I đều.
- `ketCau.cotBien` là tiết diện đầu cột, `ketCau.cotBienHChan` là chiều cao tiết diện chân (bỏ trống: nửa đầu cột). Mép ngoài đứng, cánh trong xiên từ chân tới dưới nách kèo (`KetCau/CotVat.cs`), nên liên kết kèo giữ nguyên; chân cột, móng dời theo tim chân cột.
- Tính: cột chia đoạn theo tiết diện, tim nghiêng; độ mảnh theo tiết diện giữa chân và đầu; bền, ổn định kiểm tra từng điểm. Phần mềm thử chân = 0,4 / 0,5 / 0,6 / 0,75 đầu cột rồi lấy cặp nhẹ nhất. `tools/kiem_chung_thep.py` tính tay lại khớp ở hai nhà mẫu.
- Mẫu 24×72 m bỏ cầu trục: cột I500x300x8x14 → I300~650x300x6x12, thép hình cả nhà 57,8 → 53,7 tấn.
- Đài cọc đã thiết kế rộng hơn khoảng cách hai cột ở khe nhiệt (cổ móng rộng vì cánh cột 400) nay tự thành đài ghép; trước đó hai đài vẽ chồng nhau, cột chữ I đều cánh 400 cũng bị.
- Revit dựng đoạn vát thành 4 đoạn tiết diện tăng dần. ETABS, Revit chưa mở trên phần mềm thật. Dự toán vẫn dùng mã cột tổ hợp hàn (AI.11111).
- Nhà nhiều tầng (27/12/2026, anh Toản yêu cầu): chỉ vát tầng trên cùng, từ mặt sàn trên cùng (`CotKc.ZBatDauVat`); các tầng dưới giữ tiết diện `cotBien` nên bản đế, móng, liên kết dầm sàn không đổi. Hai đoạn lệch tim nhau: sơ đồ tính và ETABS có một thanh ngang ngắn, cứng (`NoiGiatCap`); bản vẽ có bản giật cấp và sườn đứng, chọn theo cấu tạo, kỹ sư kiểm tra.
  - Ở nhà nhiều tầng cột vát chưa chắc nhẹ hơn cột đều vì mô men tầng trên lớn ở cả hai đầu cột: nhà thử 2 tầng 18×48 m thép hình 116,0 → 120,3 tấn, nhà 3 tầng 171,7 → 174,7 tấn.

## Nhập khảo sát địa chất (26/12/2026)

- Nút **Địa chất…** và lệnh `nhaxuong diachat`: đọc báo cáo PDF, .docx (.doc nhờ Word trên máy), đổi chữ TCVN3 / VNI, đổi đơn vị; bảng lớp đất sửa được, ô phải suy đoán tô vàng, chỗ không chắc để trống, có chữ gốc đối chiếu.
- Tính R (TCVN 9362:2026), cọc (TCVN 10304:2025, tra bảng 2, 3, 4), lún theo từng lớp. Đất yếu trong 6 m dưới đáy móng thì chọn cọc. Số người dùng nhập tay luôn được ưu tiên.
- Địa chất tham khảo `CauHinh/nen_dat_mau.json`: Bắc Ninh (KCN Thuận Thành I, Yên Phong mở rộng), Hải Phòng (Đình Vũ). Không tìm được số liệu công khai của đúng Thuận Thành III và Yên Phong II-A nên lấy KCN lân cận.
- Chưa thử với báo cáo thật nào, chỉ với tệp tự tạo; PDF ảnh quét không đọc được; .doc chưa thử (cần Windows có Word).
- Chuyển sang TCVN 10304:2025 và TCVN 9362:2026 (anh Toản chốt 26/12/2026). Hộp thoại và thuyết minh ghi mức đối chiếu; chưa số nào đối chiếu với bản in của tiêu chuẩn mới:
  - Cọc ép (7.2.2.1): Rd = Rk/(γn·γk), γn = 1,15 (C2), γk = 1,4 (tra bảng); bảng 2, 3, 4 theo bản văn 2025 trên kiemdinhxaydungmiennam.com, khớp dự thảo 2024 của Bộ Xây dựng. Độ sâu tra bảng đo từ mặt đất tự nhiên; đắp, đào quá 3 m thì từ cao độ quy ước.
  - Lớp dính không có số IL: lấy cận trên của trạng thái ghi trong mô tả (TCVN 5746:2024, bảng F.3); không có cả hai thì không tính cọc.
  - R: công thức (6), γc1, k theo bài hướng dẫn TCVN 9362:2026 trên ktxdbinhdinh.vn; γc2 = 1, kz = 1. Lún 5.6.3: vùng chịu nén 0,5σbt (E ≤ 7 MPa: 0,2σbt), ít nhất b/2, giữ thêm mức 0,2σbt với ứng suất gây lún như bản 2012.
- Chưa chuyển vì thiếu bản văn: công thức SPT (phụ lục D, bảng D.1) nên SPT chỉ dùng xét đất yếu, độ chặt, lớp tựa mũi; R0 quy ước (9362:2012, phụ lục D); độ lún giới hạn 8 / 12 cm (9362:2012, bảng 16); khoảng cách cọc 3d (10304:2014, 8.13). αp, fL đã bỏ khỏi mã.
- Địa chất tham khảo, cọc vuông 300×300 (bản 2014 → bản mới): Thuận Thành 24,5 m, 850 → 690 kN; Yên Phong 13,5 m, 440 → 480 kN; Đình Vũ 25,5 m, 710 → 450 kN.
- Chưa trừ ma sát âm.
- Cọc tròn ly tâm là mặc định (anh Toản chốt 26/12/2026), cọc vuông vẫn chọn được: `ketCau.loaiCoc`, `ketCau.canhCoc`, hai ô chọn trong hộp thoại Địa chất, `diachat --coc D300|V300`.
  - Cỡ D300 dày 60 (PHC loại A), chọn được D350 đến D600: `QuyTac/CocLyTam.cs`. Theo đất: mũi bịt kín. Theo vật liệu (TCVN 7888:2014, phụ lục B): D300 chịu nén 860 kN, hệ số an toàn 4 (có nguồn ghi 3,5).
  - D300: Thuận Thành 24,5 m, 540 kN; Yên Phong 13,5 m, 380 kN; Đình Vũ 25,5 m, 350 kN. Mẫu 24×72 m: Thuận Thành 180 cọc, Yên Phong và Đình Vũ 258 cọc (đài cột biên 6 → 9 cọc vì uốn do lực ngang).
  - Chịu nhổ theo ma sát thân (7.2.2.4, γk 1,75 / 1,65 theo số cọc trong đài), không vượt σce·A0; chưa có địa chất thì vẫn giả định 0,3·Rd.
  - Chịu lực ngang (`Btct/CocChiuNgang.cs`): dầm trên nền đàn hồi nhiều lớp, đầu cọc ngàm; kiểm tra chuyển vị 10 mm, mô men không nứt, lực cắt, áp lực lên đất (khi có c, φ). Bảng K, bp, γc = 3 theo bản 2014 qua tài liệu trích dẫn; bản 2025 hạ K nhưng chưa có bảng số, tạm lấy nửa cận dưới. Mô men nứt đọc từ TCVN 7888:2008.
  - Bản vẽ móng, thuyết minh, SketchUp, IFC, Revit, khối lượng, dự toán, tiến độ theo loại cọc. Lấp lòng cọc 1,5 m, lồng 6Ø16 là giả định; định mức ép cọc ống ước theo mã AC.26, giá cọc và máy ép robot là giá mẫu.
  - Chưa có: chi tiết lấp lòng đầu cọc trên bản vẽ, mũi cọc; mô men Mx của đài một hàng cọc giao cho giằng móng dọc nhà, chưa kiểm tra thép giằng; móng đơn chưa kể lực dọc nhà.
  - Lực dọc nhà (`Btct/ThietKeBtct.LucDoc.cs`), chỉ cho móng cọc: gió lên tường hồi xuống chân cột hồi (qh/2), gió dọc nhà qua giằng cột (kèm nhổ, nén ±N), hãm dọc cầu trục; xưởng BTCT nhiều tầng chia đều cho các cột của hàng. Cọc kiểm theo hợp lực hai phương. Mẫu 24×72 m thêm 12 cọc (đài cột hồi 2 → 4 cọc); hai nhà 3 tầng không đổi.
  - Nhà mới nhập địa chất điền sẵn cọc D400 (`cocTronDuongKinhMoi`, ghi vào `ketCau.canhCoc`); tệp cũ không ghi cỡ cọc vẫn tính D300. Đất, cọc, đài theo giá mẫu, D300 → D400 (triệu đồng, chưa gồm chi phí chung, thuế): 24×72 Thuận Thành 2.039 → 1.870, Yên Phong 1.818 → 1.190, Đình Vũ 2.960 → 2.738; 60×90 thép 3 tầng 7.770 → 7.845, bê tông 3 tầng 6.405 → 6.181. Giá ép mỗi mét là giá giả lập, lấy như nhau cho D300 và D400.
  - Tùy chọn giãn cọc (`ketCau.gianCoc`, mặc định tắt): thử khoảng cách 3d đến 6d theo phương mô men, lấy phương án ít cọc nhất rồi ít bê tông đài nhất; khoảng cách đã chọn ghi ở `ketCau.mong[].khoangCachCoc`. Mẫu 24×72 m ở Yên Phong 258 → 180 cọc, bê tông đài 81,6 → 88,6 m³; Thuận Thành, Đình Vũ và hai nhà 3 tầng không đổi vì uốn do lực ngang quyết định.
- Hồ sơ kết cấu ghi "Tính theo địa chất và thông số đã nhập" thay cho "thiết kế sơ bộ" (`MoHinhKetCau.CanCuTinh`): dùng địa chất tham khảo thì nêu tên khu vực, chưa nhập địa chất hoặc chưa chạy tính toán thì ghi đúng như vậy.


## Lệnh khoanh vùng trích chi tiết (26/12/2026)

- Khoanh khung vuông, chữ nhật hoặc vòng tròn trên bất kỳ hình nào gắn với vị trí thật của nhà (mặt bằng, mặt đứng, mặt cắt, mái, trần đèn, tổng thể, khu vệ sinh; mặt bằng móng, cột, sàn, mái và khung ngang, hệ giằng của bộ kết cấu): có tờ chi tiết của đúng chỗ đó gồm mặt bằng, mặt đứng, mặt cắt 1-1 cùng tỷ lệ, đủ kích thước, trục, cao độ, ghi chú vật liệu. Chỗ khoanh có ký hiệu số chi tiết / số tờ.
- AutoCAD: lệnh `TRICHCHITIET` (gõ tắt `TCT`), vẽ thêm tờ `CT-01`, `CT-02`… vào bản vẽ đang mở. Hộp thoại: nút **Trích chi tiết**, chi tiết ghi vào phương án (`kienTruc.trichChiTiet`) nên bộ bản vẽ xuất ra có luôn. Dòng lệnh: `nhaxuong trich`.
- Mã: `src/NhaXuong.TrichChiTiet`. Ba hình cắt, chiếu từ cùng mô hình 3D của SketchUp (`DungCanh`), khử nét khuất nên luôn khớp nhau; thiết bị vệ sinh có khối riêng ở `ThietBi3D.cs`; bản bích, bu lông, sườn, bản mã nút khung thép ở `LienKet3D.cs`; vai cột, ray, cầu trục ở `CauTruc3D.cs`. Hình nhiều ô trên một tờ khai chỗ thật qua `ToBanVe.HinhCon`.
- Khi `NHAXUONG` vẽ, tệp DWG mang theo phương án và chỗ đặt từng hình (từ điển `NHAXUONG_TRICH`): mở lại tệp, dời hình đi chỗ khác vẫn trích được. Bản vẽ do phiên bản cũ vẽ thì phải vẽ lại một lần.
- Đã kiểm: khoanh hơn 320 chỗ trên 6 nhà, không còn chữ, số đè nhau; bấm thử nút trên hộp thoại (Mono). Plugin biên dịch được cho AutoCAD 2017–2024 và 2025 trở lên nhưng **chưa chạy trong AutoCAD thật**.
- Chưa có: cốt thép trong cấu kiện bê tông (xem tờ cốt thép của bộ kết cấu); khoanh trên tờ chi tiết điển hình, sơ đồ tính, bảng, phần vẽ tay. Cầu trục chỉ là khối bao theo nhà cung cấp. Hộp thoại chưa có hình kết cấu để khoanh, chỉ AutoCAD và dòng lệnh. Chiều cao đặt thiết bị vệ sinh là cỡ thông dụng. Vùng khoanh giữ toạ độ cũ khi đổi kích thước nhà.

## Mặt tiền và sân đường nhà mẫu (26/12/2026)

- Logo và SĐT sát góc phải mặt tiền; cửa kính lối vào hai bộ 1600×3000; mái đón vươn 3,5 m có thanh treo (`canopyLoiVaoVuon`, `canopyLoiVaoVuot`); trụ đá hai bên cửa và lam đứng chạy suốt chiều cao vách kính. Mặt đứng, mặt bằng, mặt bằng mái, SketchUp, Revit, khối lượng cùng lấy từ `MatTien`, `PhuKienMau.Canopy`. Mái đón và thanh treo chưa có trong bảng khối lượng, Revit.
- Sân đường trong rào (`DungCanh.SanDuong`): đường 7 m quanh nhà, bó vỉa bo góc, vỉa hè, thảm cỏ, vạch kẻ, ô đỗ xe con, cột cờ, nhà để xe, đèn. Chỉ có trong mô hình SketchUp và video, chưa có mặt bằng tổng thể CAD, chưa bóc khối lượng.
- Bãi đỗ xe chữa cháy rộng 6 m, dài theo Bảng 16 QCVN 06:2022/BXD (hợp nhất 92/2026/VBHN-TT-BXD), giả thiết nhóm F5 không sprinkler, khối tích tính đến đỉnh mái; mép cách tường 2–5 m; biển báo cách nhau dưới 30 m. Chỉ để trình bày, hồ sơ PCCC phải kiểm tra lại.

## Nhà văn phòng đứng riêng (26/12/2026)

- Loại nhà mới, chọn bằng nút **NHÀ VĂN PHÒNG**, hai mẫu `VP3T-16x30`, `VP4T-16x42` hoặc câu mô tả "nhà văn phòng 4 tầng 16x42m". Khung BTCT toàn khối, 2 tầng trở lên.
- Tự chia: hành lang giữa (nhà hẹp thì hành lang bên), phòng hai bên theo tầng, hai buồng thang kín ở hai đầu, WC nam nữ, cửa. Mã: `BoTriKienTruc.NhaVanPhong.cs`, khai báo ở `NhaVanPhong.cs`.
- Sảnh lễ tân tầng 1 mặc định 2 gian, có bàn lễ tân (mặt bằng, khối lượng, SketchUp); ô `nhaVanPhong.soGianSanh` để tăng giảm. Bàn chưa có mã trong bảng giá, chưa đưa sang Revit và IFC.
- Kết cấu tính thêm tường xây trên dầm, dầm mép lỗ thang; khối lượng, dự toán, tiến độ đổi chữ theo loại nhà.
- Nhà xưởng không đổi: so 4 công trình trước và sau khi sửa, bản vẽ kiến trúc và kết cấu giống nhau.
- Chưa có: mái bằng, thang máy, tự chia khe nhiệt cho nhà dài quá 30 m (chỉ cảnh báo), cầu thang trong IFC.

## Lưới trục nét đứt, bản in có màu (26/12/2026)

- Lưới trục và nét khuất đứt rõ ở tab Model, trên layout và trong khung xem trước: mỗi đối tượng mang tỷ lệ nét của hình chứa nó, không phụ thuộc LTSCALE (`IBeMatVe.TyLeNet`); layout đặt PSLTSCALE = 0. Bản vẽ cũ có layer lưới trục nét liền thì giữ layer, gán kiểu nét cho đối tượng.
- PDF và layout in màu theo layer, màu nhạt đậm lại cho rõ trên giấy trắng. Một bảng màu `MauNenTrang` dùng cho PDF, khung xem trước và bảng nét in `NX-MAU.ctb` (plugin tự chép vào thư mục Plot Styles).
- Đen trắng để nộp hồ sơ: ô "In đen trắng" trên hộp thoại, `--den-trang` trên dòng lệnh.
- Chưa thử trên AutoCAD thật: PSLTSCALE từng layout, chép `NX-MAU.ctb`, in ra PDF. Tệp NHAXUONG_DWG: layout đúng, tab Model lấy theo tỷ lệ chú thích 1:100.

## Tự quay video thi công (26/12/2026)

- Nút **Video thi công…** và lệnh `nhaxuong video`: từ phương án đang nhập và tiến độ, tự dựng cảnh thi công có máy móc, cẩu, dàn giáo, thợ, quay trong Chrome rồi lưu MP4.
- Nhà dùng móng cọc: video mở đầu bằng xe chở cọc, cẩu bốc xuống bãi, máy ép robot cẩu cọc, ép, hàn nối đoạn; đào móng xong thì đập đầu cọc rồi mới đổ đài. Số cọc, cỡ cọc lấy từ mô hình, ngày lấy từ tiến độ. Nhà móng đơn bỏ qua đoạn này.
- Trên hình có ngày tháng, số ngày còn lại đếm lùi, thời tiết nắng mưa (minh hoạ, tiến độ chưa tính ngày mưa). Cửa sổ theo dõi trong phần mềm hiện đã quay bao lâu, còn khoảng bao lâu.
- Quanh khu đất có khu công nghiệp (27/12/2026): nhà máy, kho, văn phòng, bãi thùng hàng, bãi xe, hàng rào, đường có xe chạy; bề mặt vẽ bằng công thức nên không thêm ảnh. Tắt được; mô hình xuất SketchUp chưa có. Video không còn cây (anh Toản chốt 27/12/2026).
- Nhạc nền do người dùng chọn tệp, máy nhớ cho lần sau. Không đóng kèm bài nào vì bài anh Toản đang dùng chưa rõ quyền.
- Chrome dựng hình bằng three.js, mã hoá bằng bộ mã hoá có sẵn (H.264, máy không có thì VP9), gửi tệp về phần mềm qua 127.0.0.1. Không cài thêm gì.
- Đã xem ảnh từng đoạn của 7 nhà mẫu (thép và bê tông, 1 tới 3 tầng, có và không có cọc, có văn phòng) và quay trọn một tệp trên máy chủ thử (không có card màn hình).
- Chưa chạy trên Windows và card màn hình thật; chưa đo thời gian quay ở đó.


## Lập tiến độ thi công (25/12/2026)

- Nút **Tiến độ thi công…** và lệnh `nhaxuong tiendo`: từ khối lượng dự toán ra Excel (biểu đồ ngang, nhân lực, máy, sửa là tự tính lại) và tệp `.xml` của Microsoft Project.
- Mã: `src/NhaXuong.DuToan.MoHinh/TienDo`; trình tự, tổ đội, máy, ngày nghỉ ở `CauHinh/tien_do.json`, đều là giả thiết. Số ngày lấy từ công và ca máy của định mức.
- Khung bê tông nhiều tầng tách từng tầng: cốt thép cột, ván khuôn và đổ cột, cây chống ván khuôn dầm sàn, cốt thép, đổ bê tông, tháo ván khuôn (chờ 20 ngày làm việc và xong sàn tầng trên).
- Giá trị ô công thức ghi sẵn bằng OpenXml, không gọi bộ tính của ClosedXML: nó tràn ngăn xếp với chuỗi công thức dài.
- Đã kiểm: LibreOffice tính lại công thức và bộ lập lịch của MPXJ tính lại tệp Project đều ra cùng ngày, cùng việc găng. Chưa mở trong Excel và Microsoft Project thật.
- Chưa có: cân bằng nhân lực, dòng tiền theo tiến độ, theo dõi thực tế so với kế hoạch.

## Nhà mẫu 3 tầng khung bê tông 60 × 90 m, xà gồ nhịp lớn (25/12/2026)

- Mẫu mới `B3T-60x90`: khung BTCT toàn khối, nhịp 9+9+9+6+9+9+9 m, bước 9 m, 3 tầng × 4,8 m, mặt tiền kính như mẫu thép, bậc chịu lửa II.
- `thietke-btct` / `hosokc` tính thêm dầm sàn chính, dầm sàn phụ, bản sàn từng tầng (hoạt tải đặt lệch nhịp); cột kiểm tra theo đoạn dài nhất giữa hai sàn; đai dầm sàn dày ở 1/3 nhịp mỗi đầu.
  Có tờ chi tiết thép dầm sàn, thống kê thép và khối lượng ghi "Dầm sàn tầng N – dầm chính/phụ", "tầng N" cho cột.
- Xà gồ mái: khi tiết diện lớn nhất trong thư viện vẫn không đạt (bước khung 9 m) thì tự giảm khoảng cách 100 mm một lần, không dưới 800. Trước đây lặng lẽ giữ Z200x50x20x2
  nên hai mẫu thép 3 tầng vượt sức 3,4 lần; nay Z300x80x22x3 cách 1100, hệ số 0,92. Xà gồ nóc gió đi theo.
- Nóc gió trên dầm mái BTCT, bước khung trên 7,5 m: chân trụ dùng bu lông xuyên dầm có bản đệm thay bu lông hoá chất (lực nhổ vượt sức bê tông quanh bu lông).
- Móng thiết kế đổi từ đài cọc sang móng đơn: bỏ cọc sơ bộ, đổi mã M, gộp móng giống nhau. Bảng thống kê thép dài thì tách tờ. Tấm sàn 3D không lòi ra mặt panel.
- Còn thiếu: chỉ tính khung ngang (chưa tính khung dọc nhà); hoạt tải sàn chưa xét tầng có tầng không; cột hồi BTCT, dầm và vách quanh ô thang, tải tập trung chưa thiết kế;
  cột cùng tiết diện suốt chiều cao; chưa tự chia khe nhiệt (nhà 90 × 60 m vượt 30 m, phần mềm chỉ cảnh báo).

## Quay video trong SketchUp (25/12/2026)

- Thực đơn Extensions > NT quay video: xoay một vòng quanh nhà 20 hoặc 40 giây, vừa xoay vừa dựng dần từ móng tới mái 60 giây (hiện dần trong 60 % đầu vòng, giống nút xoay của Revit), thêm cảnh để xuất MP4.
- Mỗi hướng máy lùi vừa đủ và đặt nhà giữa khung hình 16:9, cửa sổ hẹp hơn thì lùi thêm; nhìn cao lúc dựng khung, hạ thấp khi về mặt tiền. Lúc dựng dần có hố móng bằng đất (tag "Hố móng", tắt sẵn) và cảnh quan từ bước đầu nên không còn mảng sân lơ lửng. Tag mới chưa xếp bước nào thì hiện ở bước cuối.
- Đã chạy thử trong SketchUp thật: xoay mượt, dựng dần đủ bước. Cọc tách tag "Cọc", tắt khi quay vì trồi sâu dưới nền. Chưa thử xuất MP4 và chưa chạy lại bản tắt cọc, hố móng, đường quay mới trong SketchUp.

## Revit khớp SketchUp, xoay quay video (25/12/2026)

- Add-in Revit có trang trí mặt tiền như SketchUp / CAD (khung viền, kính ốp hoặc nền tối, dải ốp, vạch màu, nắp đố, trụ đá, lam, logo) bằng DirectShape mang vật liệu màu.
- Tường tấm dọc nhà dựng mỗi bước cột một tường, hai màu xen kẽ; mái sáng, tôn tường, mặt tiền, chân tường theo bộ phối màu SketchUp (màu phương án dùng trước).
- Nút mới **Xoay quay video**: xoay khung nhìn 3D một vòng 20 / 40 giây, hoặc vừa xoay vừa dựng dần móng → mái trong 60 giây; Esc dừng, xong trả khung nhìn như cũ.
- Lớp kế hoạch Revit chuyển sang net8.0 để dùng chung hình mặt tiền và phối màu với CAD / SketchUp. 142 test Revit đạt; chưa thử trên Revit thật.

## Trang trí mặt tiền (25/12/2026)

- Khung cổng ốp alu 500x700 quanh cửa chính (nhiều cửa xe thì đứng giữa nhà), nền tấm ốp tối, lam nhôm 60x150 bước 300, dải ốp nối các ô chớp / cửa sổ, vạch màu, logo giữ chỗ. Hình tính một chỗ ở `Drawing/BanVe/MatTien.cs`, dùng cho mặt đứng, mặt bên, mặt bằng, mặt bằng mái và SketchUp.
- Chân khung tự tránh cửa; mái hiên trong khung chạy hết lòng khung, mái hiên khác không phủ lên ô chớp và không thò quá góc nhà.
- Mặc định có, kể cả tệp cũ. Không vẽ khi: bỏ tích ở trang gọn, mặt tiền là văn phòng ngoài xưởng, người dùng đã khai `opTrangTri` ở mặt đó, hoặc mái hiên đã sát đỉnh tường.
- Chưa có: khung thép đỡ khung cổng, khối lượng trong dự toán, IFC, Revit, mặt cắt chi tiết liên kết. Chưa mở trong AutoCAD và SketchUp thật.

## Tường chắn mái tùy chọn (24/12/2026)

- Trang gọn có dòng "Tường chắn mái" với ô tích Có / Không và ô chiều cao. Phương án mới mặc định có; tệp cũ không khai thì giữ mái như trước.
- Theo mặt cắt mẫu: tấm bao che bốn mặt chạy cao hơn mái, tôn úp đỉnh 28/145/175, máng xối rộng 640 nằm trong tường, hộp thu 260x620, ống đứng D140 ngoài nhà.
- Để trống chiều cao thì tường vừa che kín tôn ở nóc (từ đỉnh cột, tối thiểu 1000, tối đa 3500). Số mặc định ở mục `mai.chanMai` của `kien_truc.json`. Thành máng phía mái thấp hơn 230 khi xà gồ mái thấp.
- Mã: `QuyTac/TuongChanMai.cs` (hình, chọn cỡ thép), `KetCau/ChanMaiKc.cs` (trụ, xà gồ, bản thép, bu lông); bản vẽ, thống kê, dự toán, 3D, IFC, SketchUp cùng lấy số ở đó. Bản tính: `ThietKeChanMai.cs`; gió và trọng lượng tường đặt vào đỉnh cột khung chính.
- Giả thiết: hệ số gió hai mặt cx = 1,4, kỹ sư đối chiếu phụ lục F TCVN 2737:2023; trụ ngàm trên đầu kèo; sườn kèo dưới trụ. Trụ hồi đứng trên kèo hồi, lực gió dọc của trụ hồi chưa đưa vào kèo hồi.
- Dự toán: hộp thu nước và tôn úp đỉnh chưa có mã định mức riêng, kỹ sư chọn mã. Chưa thử trong AutoCAD thật.

## Lan can cầu thang theo bản vẽ mẫu (24/12/2026)

- Thang thép và mọi thang trong xưởng dùng lan can thanh ngang chép từ mặt cắt 2-2 của bản vẽ mẫu TSL.NX2: trụ và tay vịn ống D50, 4 thanh D16 cách 206, cao 1100; trụ đầu lệch 40, trụ giữa ở giữa mặt bậc. Kích thước theo thang của phương án (`LanCanThanhNgang.cs`). Thang văn phòng giữ thanh đứng, tay vịn gỗ.
- Dùng chung cho tờ chi tiết thang, mặt cắt nhà và SketchUp. Bỏ tấm chắn chân vì mẫu không có.
- Bản đế trụ 120×120×6, 4 bu lông M8 là của phần mềm: tệp mẫu không kèm tờ A-X2-26, A-X2-30A.

## Hai mẫu mặt tiền, tường hai màu, mái sáng (25/12/2026)

- Mặt tiền có ba kiểu, chọn ở trang gọn: vách kính viền màu chữ L ngược (mặc định), mảng chéo, khung cổng. Hình tính ở `MatTien.cs`, `MatTien.Mau.cs`, dùng chung cho CAD, SketchUp, khối lượng. Không đủ chỗ cho kiểu đã chọn thì về khung cổng.
- Đầu hồi mặt tiền có vách kính thật ở từng ô giữa hai cột (`BoTriKienTruc.MatTien.cs`), vào thống kê cửa, khối lượng, IFC, Revit. Nhà tự khai danh sách cửa thì giữ nguyên cửa đã khai.
- Tấm tường dọc nhà hai màu xen kẽ theo bước cột; mái tôn sáng, nẹp chia theo bước cột, diềm mảnh.
- SketchUp có thêm cảnh quan để quay hình, mặc định tắt.
- Nhà mẫu 3 tầng `T3T-30x54` và `T3T-60x90`: mặt tiền kính, cửa kính lối vào thay cửa cuốn, văn phòng, WC, thang ở mọi tầng. Chưa có thang hàng.
- Hai nhà mẫu 3 tầng khai báo bậc chịu lửa III, chữa cháy tự động toàn nhà; bản vẽ ghi rõ giả thiết. Rà soát có thêm mục PC-01: diện tích khoang cháy và chiều cao nhà theo QCVN 06:2022 Bảng H.9. Mẫu `T3x24-7.5-19-3T` (12.500 m² mỗi tầng) chưa đạt mục này.
- Cảnh quan SketchUp: đường, cỏ, hàng rào, nhà bảo vệ, xe, người (cây có lại từ 26/12, xem mục cuối).
- Hàng rào, cổng xếp, nhà bảo vệ của cảnh quan lấy theo tệp SketchUp mẫu của anh Toản; biển cổng ghi logo NT. Vật liệu SketchUp có vân, độ nhám, độ kim loại để đưa sang D5. Chưa mở thử trong SketchUp, D5 thật.
- Logo NT và số điện thoại nổi trên mặt tiền (`ChuLogo.cs`, hình NT dùng chung với khung tên ở `LogoNt.cs`), đổi hoặc bỏ bằng `kienTruc.chuMatTien`, `kienTruc.sdtMatTien`. Nét chữ ở `chu_noi.json`, chỉ có chữ hoa tiếng Việt, số và dấu câu.
- Chưa có: khung, viền, trụ và màu xen kẽ trong Revit, IFC; thép đỡ khung mặt tiền; chưa mở trong AutoCAD, SketchUp thật.

## Bộ cài một tệp và tự cập nhật (23/12/2026)

- `NhaXuong_CaiDat.exe` (`src/NhaXuong.CaiDat`) cài không cần quyền quản trị. Plugin tự tải bản mới từ kho công khai `an-update/nhaxuong`, thay bản khi AutoCAD đóng (`src/NhaXuong.UngDung/CapNhat`, `src/NhaXuong.AutoCAD/CapNhatPlugin.cs`). Lệnh mới `NHAXUONG_CAPNHAT`.
- Phát hành bằng `phathanh.ps1`, cách dùng ở mục 3 của [HUONG_DAN_AUTOCAD.md](HUONG_DAN_AUTOCAD.md). Số phiên bản nằm ở `Directory.Build.props`.
- Chưa thử trong AutoCAD thật: nạp gói theo thư mục phiên bản, thay bản lúc đóng AutoCAD, danh sách tin cậy.

## Đăng nhập tài khoản Google (23/12/2026)

- Lệnh `NHAXUONG`, `NHAXUONG_DWG`, `NHAXUONG_CHUAN` và hộp thoại chạy độc lập đòi đăng nhập; thêm lệnh `NHAXUONG_TAIKHOAN`. Dùng lại máy chủ tài khoản của ANDROMEDA, không sửa máy chủ.
- Mã: `src/NhaXuong.UngDung/TaiKhoan`, `src/NhaXuong.GiaoDien/HopThoaiTaiKhoan.cs`. Dòng lệnh `nhaxuong` và add-in Revit chưa đòi đăng nhập.

## Mô hình SketchUp: phối màu, cảnh xung quanh, góc nhìn sẵn (24/12/2026)

- Phối màu mặt ngoài: mái, diềm, mảng nhấn mặt tiền, dải nối cửa sổ, chỗ đặt logo; đổi bằng `--phoi-mau`. Màu khai trong phương án được ưu tiên. Vùng ốp trang trí khai trong phương án đã được dựng.
- 8–9 góc nhìn có sẵn, có góc khung kết cấu (bỏ tôn, tường, cửa) và góc bên trong thấy kèo, xà gồ; hướng nắng theo hướng bắc, bóng đổ tắt sẵn. Không dựng cây, xe, người, hàng rào: chỉ tập trung vào xưởng.
- Chân cột thép: vữa, bản đế, sườn đế, bu lông neo, long đen, đai ốc, đóng component; số liệu chung với CAD (gộp PR 40). Lấy theo `CotKc.ChanCot` của từng cột: đã chạy thiết kế thì là số liệu tính theo phản lực (kèm sườn trong lòng cột, chốt chịu cắt), chưa thì là cấu tạo. Góc nhìn "Chân cột, bu lông neo" hiện cả móng (bê tông trong) và nền cắt tại ±0.000; các góc khác tắt cả móng lẫn chân cột. Còn lại: SketchUp đang tắt thì khi mở vẫn phải qua thông báo cập nhật và màn hình chọn mẫu.
- Cốt sân mặc định đổi từ -0.150 thành **-0.200** (`kien_truc.json`), áp dụng cho cả bản vẽ CAD, IFC, dự toán và SketchUp; ram dốc 2000 dài, dốc đúng 10%.
- Bản đầu đã dựng trong SketchUp 2025: 0 mặt lỗi, nhưng tệp `.skp` tự lưu ra rỗng dù SketchUp báo lưu được (chưa rõ nguyên nhân); nay kiểm dung lượng sau khi lưu, hỏng thì báo người dùng Save As. Bản sửa chưa mở lại trong SketchUp. Sửa mái, tường tôn đen khi nhìn xa bằng cách ẩn nét của từng sóng tôn, nan cửa cuốn, lá chớp.

## Mô hình SketchUp có component, cửa, kính, thang, vách WC (23/12/2026)

- Lệnh `nhaxuong sketchup`: ra `.bat` + `.rb` (SketchUp tự dựng, component dùng chung, tag, vật liệu) và `.dae` để nhập tay.
- Cửa, cửa sổ, cửa cuốn, louver theo nét chi tiết của bản vẽ; kính trong; tôn sóng, nẹp góc, máng xối, mái hiên, thang lên mái; tường văn phòng có lớp trát 20 mm phủ dầm, cột.
- Cầu thang đủ mọi vế, chiếu nghỉ, lan can; vách ngăn và cửa buồng WC.
- Nút **Xuất SketchUp…** trong hộp thoại: chọn chỗ lưu, phần mềm mở SketchUp mới nhất trên máy, tự dựng rồi lưu `.skp`; máy không có SketchUp thì để lại `.bat`, `.rb`, `.dae`. Vách WC theo mẫu bố trí đang chọn.
- Hạn chế: chưa có thiết bị vệ sinh, ray cầu trục, bản mã, bu lông liên kết khung.

## Giao diện gọn: một trang nhập cho kiến trúc nhà xưởng (23/12/2026)

- Hộp thoại mở lên chỉ còn một trang: loại cột, dài, rộng, số tầng, chiều cao tầng, bước cột, nhịp, độ dốc mái, tường bao ngoài (dày × cao), tôn hoặc panel phía trên, cỡ cửa cuốn / cửa đi / cửa sổ, tên công trình.
- Không xoá ô nào: nút **Thông số đầy đủ…** mở lại toàn bộ các trang cũ và tuỳ chọn vẽ; hai chế độ dùng chung một phương án. Phần đang có mà trang gọn không hiện (cầu trục, văn phòng…) được nhắc ở cuối trang.
- Đưa thêm ô ra trang gọn: thêm một dòng đường dẫn vào `trangGon` trong `src/NhaXuong.Core/CauHinh/nhan_truong.json`, không phải sửa mã (áp dụng cho ô đơn; danh sách như cầu trục, vách vẫn ở trang đầy đủ).
- Ô dài, rộng luôn hiện số dù phương án khai theo danh sách bước / nhịp (trước đây ô rộng để trống); tên mặc định đổi ngay khi sửa chiều rộng.
- Tường bao ngoài mặc định dày 220, cao 1,5 m; phía trên chọn **Tôn** hoặc **Panel** (EPS 50 mm; loại panel và chiều dày sửa ở trang Tường của "Thông số đầy đủ"). Lựa chọn chạy vào ghi chú, mặt đứng, mặt cắt, chi tiết, khối lượng. Phương án khai tường riêng từng mặt thì sửa ở trang gọn áp cho mọi mặt.
- Khung xem trước hiện một tờ tổng hợp: mặt bằng, hai mặt đứng, mặt cắt ngang và mặt cắt dọc (dưới mặt đứng dài, thẳng trục); gõ số là vẽ lại ngay. Nhà nhiều tầng có một mục cho mặt bằng từng tầng.
- **Kéo cửa cuốn trên mặt bằng ở khung xem**: thả vào gian nào thì cửa cân giữa hai trục của gian đó; cửa sổ chỗ mới tự bỏ, chỗ cũ tự thêm; mái hiên, ram dốc, mặt đứng, mặt cắt theo. Vướng buồng thang, văn phòng, cửa cuốn khác thì báo và giữ chỗ cũ; vướng cột hồi, giằng cột thì dời và nhắc. Phương án ghi ở `kienTruc.doiCuaCuon` theo tên trục. Nút "Trả cửa về chỗ cũ". Cửa cuốn mặt dọc tự bố trí cân đúng giữa hai trục (trước làm tròn 50 mm).
- **Kéo cửa đi thường và thang bộ trên mặt bằng ở khung xem**: cửa đi vào giữa gian khi thả gần giữa, tránh cột, cửa đi khác, buồng thang; buồng thang chuyển sang gian khác ở hai mặt dọc nhà, cửa và cửa sổ của thang theo ở mọi tầng. Gian có cửa cuốn hoặc thang khác thì báo và giữ chỗ cũ. Hai thang gần hơn mức QCVN 06:2022 (3.2.8) hoặc vượt khoảng cách thoát nạn thì cảnh báo. Cửa sổ không kéo, tự bố trí lại. Phương án ghi ở `kienTruc.doiCuaDi`, `kienTruc.doiBuongThang`; nút "Trả về chỗ cũ" xoá mọi chỗ đã kéo. Thang trong khối văn phòng và cửa trong nhà chưa kéo được.
- **Chọn kiểu cửa đi**: số cánh (1, 2), vật liệu (nhôm kính, kính cường lực, thép, thép chống cháy, gỗ, nhựa lõi thép), chiều mở và bên bản lề. Chọn cho cả nhà ở trang nhập, hoặc bấm vào từng cửa trên mặt bằng xem trước. Mặt bằng, mặt đứng, mặt cắt, thống kê cửa, dự toán, IFC, SketchUp theo cùng một mô hình; Revit mới ghi tham số chiều mở, chưa lật cánh. Cửa buồng thang giữ thép chống cháy; cửa thoát hiểm mở vào trong thì có cảnh báo QCVN 06. Giá cửa gỗ là giá mẫu ước định, cần thay bằng báo giá. Chưa thử trong AutoCAD và Revit thật.
- **Nút "Sửa cửa" ở khung xem trước**: khoanh cam mọi cửa đi đổi được trên mặt bằng, kể cả mặt bằng khối văn phòng; bấm vào cửa để chọn kiểu. Mã cửa và khung EI trên khổ A3 không còn đè nhau khi đổi kiểu.
- **Đổi kích thước từng cửa trên khung xem**: bấm vào cửa đi hoặc cửa cuốn, chọn "Đổi kích thước…", gõ rộng, cao. Vướng cột, vách, cửa bên cạnh thì báo cỡ lớn nhất còn lọt và giữ cửa như cũ. Cửa sổ và cửa kính lối vào chưa chỉnh riêng từng cái được.
- **Thêm, xóa, đổi loại mọi cửa trên khung xem; Ctrl+Z**: nút "Thêm cửa" (chọn loại, bấm vào tường, chỗ không đặt được thì nêu lý do), nút "Sửa cửa" khoanh cả cửa sổ và cửa đã xóa (khung đỏ, bấm để lấy lại). Cửa tự bố trí xóa theo khoá riêng (`kienTruc.xoaCua`), cửa thêm hoặc đổi loại ghi ở `kienTruc.themCua` theo trục. Xóa, đổi cửa làm hỏng thoát nạn, lối vào chữa cháy, chiếu sáng thang thì cảnh báo. Cửa sổ chọn 2, 3, 4 ô kính cho từng cửa hoặc cả nhà. Ctrl+Z, Ctrl+Y quay lại, làm lại tới 100 bước cho mọi thao tác.
- **Bấm cửa, ô chớp trên mặt đứng**: bấm vào nan chớp (louver), cửa sổ, cửa đi trên mặt đứng ở khung xem để đổi kích thước (một ô hoặc cả nhóm cùng mã), đổi loại, xóa, lấy lại; nhấn giữ rồi kéo vẫn dời hình. Chỗ bấm lấy từ `ToBanVe.CuaMatDung`.
- **Kiểu dáng trắng** cho mọi hộp thoại: nền xám rất nhạt, khung trắng bo góc viền mảnh, nút chính xanh lá đậm, thẻ chọn nền xanh nhạt, chữ Segoe UI. Màu và phông khai ở một chỗ: `src/NhaXuong.GiaoDien/KieuDang.cs`. Các ô, cách bố trí giữ nguyên.
- **Sửa sau khi thử trong AutoCAD 2023**: bảng chọn cắt ngang / cắt dọc và bảng chọn của ký hiệu mặt cắt nằm ngay trong hộp thoại (menu dạng cửa sổ riêng không hiện khi chạy trong AutoCAD). Kéo cửa đi vào chỗ cửa sổ thì cửa sổ tầng 1 nép sang bên, hẹp quá thì thu lại (không dưới 1200), tầng trên giữ giữa ô; không còn chỗ mới bớt và có báo.
- **Thêm mặt cắt**: nút Thêm mặt cắt ở khung xem, chọn cắt ngang hoặc dọc rồi bấm chỗ cắt trên mặt bằng; kéo ký hiệu để dời (cả A-A, B-B), bấm ký hiệu để xem riêng, đổi hướng nhìn, xoá. Lưu ở `kienTruc.matCat` theo trục đầu gian; đường cắt né cột, cách mặt cắt cùng phương ít nhất 2 m. Mặt cắt thêm có trên tờ tổng hợp, mặt bằng, mặt bằng mái và tờ riêng khi xuất. Chỉ cắt thẳng song song trục nhà, chưa có cắt gấp khúc.
- **Hai mặt cắt đi qua chỗ cần cắt**: A-A cắt dọc, B-B cắt ngang tự chọn chỗ đi qua thang bộ trước, rồi cửa cuốn kèm ram dốc, tránh cột; kéo thang, kéo cửa thì đường cắt tính lại. Mặt cắt vẽ vế thang, chiếu nghỉ, vách buồng thang bị cắt, lan can và ram dốc. Nhà không có thang, cửa cuốn trên đường cắt thì giữ vị trí cũ. Ký hiệu mặt đứng trên mặt bằng tự tránh ký hiệu mặt cắt.
- **Khu vệ sinh theo số người**: nhập số nam, số nữ mỗi ca của một tầng ở trang gọn; để trống thì không vẽ. Số thiết bị theo Phụ lục I Thông tư 58/2026/TT-BYT (hiệu lực 15/01/2027): đến 300 người thì 20 nam/xí, 20 nam/tiểu, 20 người/vòi; trên 300 người thì 35; xí nữ 30 người/buồng. Quy mô xét theo số người của tầng. Cỡ phòng tự ra; tầng nào cũng có, thẳng nhau, áp mặt dọc nhà, lọt giữa hai cột, gần thang nhất, tránh thang, cửa xe, cửa đi, vách, phòng khác; một gian không đủ thì chia nhiều khu. Kéo được trên khung xem, lưu ở `kienTruc.veSinhTheoNguoi.doi`; vướng thì báo và giữ chỗ cũ. Chưa có phòng tắm, thay đồ, WC người khuyết tật. Mỗi phòng có ô thoáng (chớp) 1200 × 600, bậu 2,2 m ở tường ngoài, phòng dài thì cứ 3 m một ô. Khu khai tay (`kienTruc.khuVeSinh`) giữ nguyên.
- Thiết bị vệ sinh, cửa buồng trên bản vẽ là block `NX_VS_…` (trước là nét rời), gốc chèn giữa mép sau áp tường. Xí bệt, tiểu nam, lavabo lấy từ tệp CAD của anh Toản (`XI BET A`, `Thiet bi_Tieu nam`, `Thiet bi_Lavabo_3`), bàn đá sâu 600; chậu giặt, phễu thu, cửa buồng tệp không có nên giữ hình cũ. Phòng WC theo số người rộng tối thiểu 2,2 m để cửa không quệt bàn đá.
- Phòng WC theo số người: cửa sát tường bên, cánh áp vào tường; lavabo áp tường có cửa, ngay cạnh cửa; vách che dài 1,2 m cách tường cửa 1,8 m, tiểu nam và chậu giặt nằm sau vách che. Phòng rộng đủ cho cửa và cả dãy lavabo (tim 750), buồng xí rộng 0,9–1,1 m. Mỗi tiểu nam có vách chắn compact hai bên (nhô 450). Một khu thì đứng cạnh thang gần nhất trong mọi thang; khe còn lại giữa WC và thang là chỗ cột trên trục.
- Bốn mẫu bố trí chọn ở trang gọn (`kienTruc.veSinhTheoNguoi.mau`), cùng số thiết bị: `TieuVachGiua` (mặc định: tiểu nam áp vách chung, ngăn đầu ngắn 450; đứng chéo ngoài cửa vẫn có thể thấy tiểu nam khi cửa mở), `RuaTayChung` (khoang rửa tay sâu 2,1 m, lối vào 1,2 m không cửa; cần có cả nam và nữ), `VachChe` (mẫu tả ở dòng trên: vách che 1,2 m), `MotDay` (theo bản vẽ WC nhà máy anh Toản gửi 24/12, tờ A-X2-20: xí và tiểu một dãy áp tường ngoài, cửa sát vách chung, hộp kỹ thuật 270, cửa sổ 2000 × 1000 bậu 2000; không có chậu giặt; mở cửa là nhìn thấy tiểu nam; khu dài nên hay phải chia thêm khu).
- Khu vệ sinh giành gian cạnh buồng thang: cửa thoát hiểm do phần mềm tự đặt sẽ nép sang cột bên kia hoặc sang gian khác, vẫn đủ số cửa và cách nhau không quá 30 m nới 10%; cửa người dùng đã kéo thì đứng yên. Không nhường được thì khu lấy chỗ gần thang nhất còn trống.
- Xí nữ: mức Thông tư 58 (30 nữ/buồng) là tối thiểu; lấy nhiều hơn xí nam một buồng, dừng ở khoảng 10 nữ/buồng (17 khi tầng trên 300 người). Chia nhiều khu thì khu nào nữ cũng nhiều hơn.
- Thang lên mái là block `NX_THANGMAI_MB`, `NX_THANGMAI_DUNG_<cao>`, `NX_THANGMAI_BEN_<cao>` ở mặt bằng mái, mặt đứng, mặt cắt.
- Bấm lại "Thêm mặt cắt" khi bảng chọn đang mở thì bảng đóng và không bật lên lại (trên Windows chưa thử).
- Mái mặc định một nóc giữa nhà, dốc về hai bên, cho mọi bề rộng nhịp (anh Toản chốt). Kiểu mỗi nhịp một nóc vẫn chọn được ở "Thông số đầy đủ"; tệp đã lưu trước đó (schema đến 1.5) giữ nguyên kiểu mái cũ. Schema lên `1.6`.

## Mặt bằng theo mẫu xưởng 78 × 33 m, layer NT cho PCCC (22/12/2026)

- Mặt bằng tầng chép theo mẫu `mat bang 3.dxf`: lưới trục, block đầu trục có thuộc tính, kiểu kích thước, chữ, cột, cửa, ram, thang bộ.
- Layer theo bảng lệnh NT của anh Toản, cửa sổ `NT-CUA SO`; thêm đường bao vùng xưởng và thang bộ. Chưa có tên lớp: văn phòng, trần, kho, ram dốc, thang máy, WC, nhà bơm, xưởng tôn, khung tầng.
- Kích thước nhà tính phủ bì tường như mẫu; công trình mới không tự vẽ khe nhiệt, cột đôi (vẫn cảnh báo).
- Mặt bằng mái, mặt đứng, mặt cắt A-A / B-B trình bày theo mẫu `mat dung.dxf`, thay kích thước theo mặt bằng, số tầng và chiều cao theo cài đặt.
- Hộp thoại: hai nút chọn cột bê tông / cột thép. Mẫu mới `mau/mau5_btct_2tang_78x33.json`.
- 765/765 test đạt; plugin AutoCAD và hộp thoại biên dịch được bản net48, chưa chạy thử trên Windows.

## Gộp vào nhánh chính `main` (12/12/2026)

Anh Toản đồng ý gộp hết. Cả 24 PR xếp chồng (PR 1 → PR 24) đã vào `main`; PR 24 (`claude/project-thread-zemtxz`) chứa toàn bộ 23 nhánh kia, các xung đột giữa luồng A/B đã được giải ở các bước tích hợp trước đó (tích hợp mốc 6 trên PR 13, gộp tạm ở PR 24), nên `main` được đưa lên đúng commit đã kiểm thử, không phát sinh xung đột mới.

- **Bộ giải nội lực ↔ khung kết cấu**: đã nối từ bước tích hợp mốc 6 (`DungSoDoTinh.KetCau.cs`, mục "Tích hợp mốc 6" ở trên); test Structural kiểm nút khung trùng nút sơ đồ và đủ tên thanh ở 3 mẫu.
- **Test theo từng bước gộp** (chạy lại toàn bộ test có ở mỗi đầu nhánh, .NET 8 trên Linux, thứ tự PR 1 → 24): tất cả đạt, không test nào hỏng. Trạng thái cuối trên `main`: **732/732 đạt** (NhaXuong.Tests 249, NhaXuong.Structural.Tests 120, NhaXuong.DuToan.Tests 253, NhaXuong.DuToan.MoHinh.Tests 43, NhaXuong.Revit.Tests 67).
- Chưa kiểm được trên Linux: biên dịch bản net48 / net8.0-windows (plugin AutoCAD, add-in Revit, hộp thoại) – chạy `.\build.ps1 -KiemThu` trên Windows.

## Bản vẽ KC thép: tờ chi tiết từng cấu kiện + chấm điểm + dò lỗi (13/12/2026)

- Tờ **CHI TIẾT CẤU KIỆN** (KC-CK-n, `ChiTietCauKienKc`): mỗi cột / đoạn kèo khác nhau một tờ (gộp cấu kiện giống hệt, kể cả đối xứng), như bộ mẫu KC1:
  mặt đứng cấu kiện có bóng số từng bản thép (cột vẽ cắt ngắn để lên tỷ lệ 1:10–1:15, con số kích thước vẫn là kích thước thật),
  mặt cánh có lỗ, mặt bích hai đầu kèo, mặt cắt, bản đế, **chi tiết từng bản thép** (PL…x…x…, lỗ / lỗ ô van, vát góc hàn, chiều dày, SL/CK),
  **chi tiết bu lông** (neo M24/M30 có móc + 2 đai ốc; bu lông liên kết M20 cấp bền 8.8), sơ đồ vị trí, bảng chi tiết (KG) + bảng bu lông.
- Hình học khung + mô hình gia công dùng chung (`HinhHocKhungKc`): tờ triển khai khung, tờ chi tiết cấu kiện, bảng bu lông luôn khớp nhau.
- **Bộ chấm điểm** `tools/cham_diem_ban_ve.py` / `nhaxuong chamdiem <thư mục DXF> [--do-loi]`: so với chuẩn KC1 (`tools/chuan_kc1.json`, lập từ 181 tờ):
  kích thước / tờ, bu lông / tờ, ghi quy cách / tờ, hình có tên / tờ, ghi chú / tờ, độ phủ tờ chi tiết cấu kiện → điểm 0–100.
- **Bộ dò lỗi** (`--do-loi`): chữ chồng chữ, chữ in < 1,8 mm, đường / vòng trùng, kích thước trùng / bằng 0, chữ ra ngoài khung, tờ chi tiết không có kích thước,
  cấu kiện trên mặt đứng khung chưa có tờ chi tiết. Đã bắt và sửa: tên phần tử tính toán K-A-B-1 trùng kiểu tên cấu kiện K-A-B.1 (nay ghi [K-A-B-1]),
  sườn cột giữa bị đếm / vẽ hai lần, vai cột ngắn hơn khoảng cách tới tim ray (nay công xôn ≥ mép cột → tim ray + 200).
- Gộp nhánh xưởng nhiều tầng: tờ mặt đứng triển khai khung vẽ **dầm sàn tầng** (bao, cánh, sàn BTCT, bản bích đầu dầm + bu lông xuyên cánh cột,
  sườn bản bích khi liên kết cứng, sườn cột tại cánh dầm, mối nối dầm > 12 m), cao độ sàn, mặt bích B4/B5, bảng cấu kiện + bu lông dầm sàn;
  mỗi đoạn dầm sàn (DS2-AB.1 …) có tờ chi tiết; tờ chi tiết cột có lỗ liên kết dầm sàn. Tên tờ / hình / bảng rút gọn "mã đầu … mã cuối" khi quá 3 mã.
  Mẫu 3 tầng 70×180: 19 tờ, điểm tổng 95,0/100, 0 lỗi.
- Xưởng 70×180 (cầu trục 10T): 22 tờ, **điểm chi tiết 87,8/100, sạch lỗi 100/100, tổng 90,2/100**. Còn thiếu so với KC1: số kích thước / tờ (54 so với 82), ghi chú / tờ.

## Bản vẽ KC thép: mặt đứng triển khai khung + chi tiết bu lông (13/12/2026)

- **Tờ mới `KC-KHUNG-TK-n` "MẶT ĐỨNG TRIỂN KHAI KHUNG"** (`Drawing/BanVe/KetCau/KhungTrienKhaiKc.cs`), khung thép, mỗi nhịp một tờ, tỷ lệ 1:40…1:100 (thường 1:50):
  cột, kèo vẽ đủ bản cánh và nách vát; kèo chia thành cấu kiện gia công theo mối nối / đỉnh nóc (K-A-B.1, K-A-B.2…, khung tên + tiết diện trên thân);
  bản bích + **từng bu lông** nhìn cạnh (thân + 2 đai ốc) ở liên kết cột – kèo, đỉnh nóc, mối nối kèo; sườn cột tại cao độ cánh kèo, sườn bụng cuối nách;
  xà gồ C cắt ngang + bản mã + 2 bu lông M12; chân cột (vữa, bản đế, sườn đế, bu lông neo, cổ móng); vai cột + dầm cầu trục + ray + bu lông;
  kích thước theo phương dốc (bước xà gồ, chiều dài từng cấu kiện), kích thước ngang (mặt cột, cuối nách, mối nối, trục), cao độ, ký hiệu chi tiết sang tờ chi tiết liên kết;
  hình **mặt bích nhìn chính diện** (lỗ bu lông, khoảng cách hàng / dãy) cho đầu kèo, đỉnh nóc, mối nối; **bảng cấu kiện** (tiết diện, dài, SL, kg) và **bảng bu lông** theo liên kết (M20x70…, số lượng / khung).
- Tờ chi tiết liên kết thêm mặt bích chi tiết 2 / 3 / 4 nhìn chính diện.
- `CauTaoLienKetKc`: hàng bu lông, khoảng cách dãy (≈ b/2), bề rộng bản bích, chiều dài bu lông – dùng chung cho hai tờ để số bu lông luôn khớp.
- Bộ KC thép tăng thêm số nhịp tờ (mẫu 1: 9 tờ, mẫu 2: 10 tờ). Test: `KhungTrienKhai_MoiNhipMotTo_DuBuLongVaTenCauKien`, `CauTaoLienKet_HangBuLong_…`.
- Việc còn lại: giằng chống xoắn cánh dưới (fly brace) chưa có trong mô hình nên chưa vẽ; bản vẽ gia công từng cấu kiện (kiểu "CHI TIẾT CỘT SC3-1") là bước sau; liên kết vẫn là cấu tạo, CHƯA tính.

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

## Tích hợp mốc 6 (nhánh `tich-hop-moc6`, đẩy lên `claude/project-thread-pevvy1`)

Gốc: nhánh PR 11 (`claude/project-thread-afl8cd`, khung kết cấu, gốc PR 9) gộp nhánh PR 10 (`claude/project-thread-cb3hx9`, bộ giải nội lực, gốc PR 6). Luồng B mốc 7 dựng trên commit tích hợp này.

- **Bộ chuyển mô hình kết cấu → sơ đồ tính** (`NhaXuong.Structural/NoiLuc/DungSoDoTinh.KetCau.cs`): khi mô hình có `KetCau.KhungNgang`, sơ đồ tính lấy theo khung kết cấu cùng hoành độ (cột đôi khe nhiệt: K-11a / K-11b): chân cột tại mặt móng (`ZMatMong`), kèo theo đường tim (mặt trên kèo hạ h/2cosα), nút vai cột, **tiết diện + E từ `TietDienKc`** (nách vát chia 4 đoạn, h tại giữa đoạn – thay mô hình bậc h tương đương), liên kết theo mô hình kết cấu (`ketCau.chanCot`, dầm mái BTCT gác khớp), **cột hồi** khung đầu hồi (chân khớp, đầu khớp). Mỗi thanh mang `MaKc` = tên thanh trên bản vẽ khung ngang (C-A-1, K-A-B-2, CH-6…). Tải vẫn theo bảng tải mốc 4 (kèo theo Y, cột theo cao độ); phần tải tường trên đỉnh tim cột quy về lực tập trung tại đỉnh nên tổng tải không đổi. Đố cửa trời, dầm sàn văn phòng (không có trong khung kết cấu) giữ hình học mốc 4. Tuỳ chọn `dungKetCau: false` giữ cách dựng cũ.
- **E bê tông một nguồn**: E lấy từ tiết diện mô hình kết cấu (`ket_cau.json` → `eBetong` B20 = 27 500 MPa); `noi_luc.json` (chỉ dùng khi không có mô hình kết cấu) đổi B25 → B20 = 27 500 cho trùng. Trọng lượng bản thân kèo/cột trong bảng tải cũng lấy diện tích tiết diện của mô hình kết cấu (trước: quy tắc tw, tf riêng).
- Sửa Core: tiết diện kèo / nách nhận `tw`, `tf` của `ketCau.keo` / `ketCau.nach` (trước chỉ nhận h, b).
- Kiểm tra: 48 test Structural (thêm 2: nút khung kết cấu trùng nút sơ đồ < 0,1 mm và đủ tên thanh ở mọi khung 3 mẫu; E BTCT, cột hồi khớp, nách vát giảm dần) + 178 test Core/bản vẽ đạt; cân bằng và tổng tải đứng = bảng tải mọi trường hợp; PyNite giải lại sơ đồ mới lệch ≤ 1,3·10⁻⁸. Bảng tải, nội lực, biểu đồ 3 mẫu trong `mau/ket_qua/tai_trong`, `mau/ket_qua/noi_luc` đã xuất lại. Mẫu 2 chuyển vị đỉnh cột giữa nay H/441 (trước H/375) do dùng tiết diện cột thật của mô hình kết cấu.

## Mốc 7 – Luồng A: Thiết kế kết cấu thép (hoàn thành, chờ kỹ sư kiểm tra và ký)

> KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ hành nghề kiểm tra và ký. Cảnh báo này in ở đầu, chân mọi trang và cuối thuyết minh.

Gốc: nhánh tích hợp mốc 6 ở trên (PR 11 + PR 10). Luồng A làm chủ phần dùng chung trong Core (bộ ghi thuyết minh, `ketCau.mong`).

### Đã làm
- **Phần dùng chung (Core)**: `NhaXuong.Core/ThuyetMinh` – `TaiLieu` (mục, đoạn, công thức, bảng, cảnh báo, ngắt trang) + `GhiDocx` (OOXML tự viết, không thư viện ngoài); `NhaXuong.Drawing/ThuyetMinh/GhiPdfThuyetMinh` (PDFsharp, A4, bảng lặp tiêu đề, chân trang "Trang i/N"); khai báo móng đã thiết kế `ketCau.mong[]` (luồng B ghi).
- **Công thức TCVN 5575** (`Structural/ThietKeThep/TieuChuanThep.cs`, hàm thuần, kiểm tra tay được): φ (đường cong a/b/c), φe (bảng φe(λ̄, m, Af/Aw) nhúng sẵn lập bằng phương pháp Ježek – thanh khớp, nửa sóng sin, thép đàn hồi – dẻo, độ cong ban đầu hiệu chỉnh để φe(m = 0) = φ; tái lập bằng `nhaxuong thietke --tao-bang-phi-e`), φb (α, ψ, φ1), hệ số c và c_max, giới hạn b0/tf, hw/tw cấu kiện nén – uốn, ô bụng có sườn (σcr, τcr), μ cột khung.
- **Kiểm tra cấu kiện chữ I** (cột biên, cột giữa, kèo có nách vát, cột hồi): bền (σ, τ, σtđ) tại mọi điểm với tiết diện tại điểm; độ mảnh [λ] = 180 − 60α; ổn định trong mặt phẳng (N/(φe·A)), ngoài mặt phẳng (N/(c·φy·A)) theo từng đoạn giằng (cột: chân – vai – đỉnh; kèo: cánh trên = bước xà gồ, cánh dưới = bước chống xiên), ổn định tổng thể khi uốn (φb); ổn định cục bộ cánh, bụng; biến dạng: võng kèo L/250, chuyển vị ngang đỉnh cột H/150 (H/300 khi có cầu trục) từ bộ giải. Nội lực: 6 tổ hợp nguy hiểm mỗi tiết diện (Mmax, Mmin, Nmax, Nmin, Vmax, Vmin kèm nội lực tương ứng) của mọi khung khác nhau.
- **Cấu kiện phụ**: xà gồ C/Z (uốn xiên tĩnh + hoạt, gió bốc, võng L/200), dầm cầu trục (dò đoàn bánh xe, σ, τ, σloc, φb, cánh, bụng, võng L/500 chồng nghiệm đường đàn hồi), giằng mái (dàn gió đầu hồi) và giằng cột (gió dọc + hãm dọc cầu trục) – thanh tròn / thép góc chỉ chịu kéo.
- **Tự chọn tiết diện**: thư viện I tổ hợp hàn (h 250–1200, b 150–400, tw 5–12, tf 8–25, ràng buộc cấu tạo; nách = 1–2 lần kèo), xếp theo khối lượng, lấy tiết diện nhẹ nhất có hệ số ≤ 0,95; dưới 0,80 ghi lý do. Đổi tiết diện → giải lại khung → chọn lại tới khi không đổi (sau vòng 3 chỉ cho tăng). Cấu kiện phụ chọn trước (đổi tĩnh tải mái, cao độ vai cột). Kết quả ghi vào mô hình (`ketCau.cotBien/cotGiua/cotHoi/keo/nach/xaGoMai/giangMai/giangCot`, `cauTruc[i].damCauTruc`).
- **Lệnh** `nhaxuong thietke <tep.json> --xuat <thu_muc> [--chi-kiem-tra] [--cau-hinh-thiet-ke <tep>]`: thuyết minh Word + PDF (căn cứ, số liệu, bảng tiết diện đã chọn + hệ số, quá trình chọn, từng cấu kiện: đặc trưng tiết diện, chiều dài tính toán, bảng nội lực tổ hợp quyết định, công thức thay số, hệ số, kết luận; biến dạng; cấu kiện phụ; kết luận và phạm vi), Excel (TIET-DIEN, KIEM-TRA từng điều kiện kèm công thức, BIEN-DANG), mô hình đã cập nhật `<ten>_DA-CHON.json`, số liệu kiểm chứng `<ten>_KIEM-CHUNG-THEP.json`. Mã thoát 3 nếu còn cấu kiện không đạt; khung BTCT từ chối (mã 2).
- **Cấu hình** `Structural/CauHinh/thiet_ke_thep.json` (mọi giá trị kèm nguồn): CCT38 f theo chiều dày, γc, độ mảnh giới hạn, biến dạng giới hạn, chiều dài tính toán, sườn bụng, hệ số sử dụng mục tiêu, thư viện tiết diện, hệ số dầm cầu trục.
- Sửa Core: cột khung đầu hồi lùi cùng một khoảng (theo bề rộng cánh cột biên) để mọi cột của khung đầu hồi nằm trên một mặt phẳng khi cột biên và cột giữa khác bề rộng cánh (trước đó tách thành hai "khung" và lỗi dựng cột hồi).

### Kết quả 2 mẫu thép (`mau/ket_qua/thiet_ke_thep/`: thuyết minh DOCX + PDF, Excel, mô hình đã chọn, số liệu + báo cáo kiểm chứng, nhật ký)
| Cấu kiện | Mẫu 1 (24 m, cầu trục 5 T) | Mẫu 2 (2×30 m, cầu trục 10 T) |
|---|---|---|
| Cột biên | I600×250×8×12 → **I400×250×6×12** (0,95 – bụng hw/tw) | I600×250×8×12 → **I550×300×8×12** (0,95 – bụng) |
| Cột giữa | – | I500×250×8×12 → **I500×250×8×10** (0,94 – φb) |
| Kèo / nách | I600/I900×200×8×10 → **I550 / I800×150×5×8** (0,94 – λ̄w cấu tạo) | I750/I1150×200×10×10 → **I750 / I950×200×6×8** (0,94) |
| Cột hồi | I350×180×6×8 → **I300×150×6×8** (0,93) | → **I400×150×6×12** (0,93) |
| Xà gồ | C200×50×20×2 → **C200×65×20×2,5** (0,91 – gió bốc) | → **C250×72×20×2,3** (0,81) |
| Giằng mái / cột | Φ28 / 2L63×5 | Φ32 / 2L75×6 |
| Dầm cầu trục | I450×200×8×10 → **I350×200×8×12** (0,93 – σloc) | → **I350×200×10×20** (0,91 – võng) |
Mẫu 1 hội tụ sau 3 vòng (≈ 4 s), mẫu 2 sau 4 vòng (≈ 50 s, 4 khung khác nhau × hàng nghìn tổ hợp). Mọi cấu kiện ĐẠT. Mẫu 3 là khung BTCT – thuộc luồng B.

### Kiểm chứng (`mau/ket_qua/thiet_ke_thep/BAO_CAO_KIEM_CHUNG_THEP.md`)
- `tools/kiem_chung_thep.py` tính lại độc lập (Python, không gọi mã C#) cột biên, cột giữa, kèo, cột hồi, dầm cầu trục của 2 mẫu: **145 đại lượng, 0 lệch ngoài ngưỡng**; công thức trực tiếp lệch ≤ 0,11 %; ổn định trong mặt phẳng (φe bảng nội suy so với Ježek trực tiếp trên tiết diện thực) lệch ≤ 1,5 %.
- Kiểm chứng đã phát hiện và sửa: ngoại suy φe khi m > 20 không an toàn 5–6 % (mở rộng bảng tới m = 100, nội suy 1/φe); khoảng cách bánh xe dầm cầu trục chia 1000 hai lần; độ võng dầm cầu trục gần đúng lệch tới 16 %.
- Móng: luồng B kiểm chứng (móng M1 mẫu 3, móng cọc). Không có thuyết minh xưởng thật trong ngữ cảnh để đối chiếu.
- Kiểm thử: 56 test Structural (thêm 8: φ, φb, μ, đoàn bánh xe có lời giải tay; φe bảng ↔ Ježek; giới hạn cục bộ; mẫu 1 hội tụ, đạt, hệ số hợp lý, ghi vào mô hình; chỉ kiểm tra mô hình đã chọn cho cùng hệ số; từ chối khung BTCT; thuyết minh DOCX có cảnh báo và đủ cấu kiện) + 181 test Core/bản vẽ đạt.

### Quyết định
- φe bằng Ježek (cơ sở lý thuyết bảng φe của TCVN 5575) thay vì chép bảng mef = η·m – không có bản bảng đáng tin để đối chiếu; ghi rõ trong thuyết minh để kỹ sư đối chiếu.
- Hệ số sử dụng mục tiêu ≤ 0,95 (dự trữ cho thay đổi nội lực khi đổi độ cứng); thư viện I chỉ gồm tấm chiều dày / bề rộng thông dụng.
- Xà gồ khi tự chọn chỉ lấy h/t ≤ 120 (chưa tính tiết diện hữu hiệu thành mỏng).
- Giằng tính gần đúng: tường hồi đón gió nhận phần D (ceD/(ceD + |ceE|)), nửa trên vào dàn giằng gió mái mỗi nhịp, hàng cột chuyển xuống móng qua các khoang giằng cột của khối.

### Hạn chế đã biết
- Chưa tính liên kết (bulông, hàn, bản mã đầu kèo), chân cột, mỏi dầm cầu trục, P-Δ, động đất; giằng chưa giải hệ không gian.
- ψ của φb: cột lấy tải phân bố cánh trên, kèo lấy ≥ 2 điểm giằng – kỹ sư điều chỉnh khi sơ đồ giằng khác.
- Bản vẽ KC chưa tự xuất lại sau khi chọn tiết diện (chạy `ketcau` trên `<ten>_DA-CHON.json`).

## Mốc 7 – Luồng B: Thiết kế kết cấu BTCT & móng (hoàn thành, chờ kỹ sư kiểm tra và ký)

> **KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ.** Kỹ sư có chứng chỉ hành nghề kiểm tra số liệu đầu vào, sơ đồ tính, nội lực và toàn bộ kết quả, chịu trách nhiệm và ký. Cảnh báo này in ở đầu, chân mọi trang và phần kết luận của thuyết minh.

Gốc: nhánh tích hợp `claude/project-thread-pevvy1` (commit `cb8ab27`, đã có phần dùng chung `TaiLieu`/`GhiDocx`/`GhiPdfThuyetMinh` và `ketCau.mong` của luồng A).

### Đã làm
- **Lệnh** `nhaxuong thietke-btct <tep.json> --xuat <thu_muc> [--ghi-de]` (`src/NhaXuong.Cli/LenhThietKeBtct.cs`): đọc mô hình → dựng mô hình kết cấu + tải + sơ đồ tính mọi khung ngang (mốc 4, 6) → thiết kế → xuất thuyết minh **Word + PDF** (bộ ghi dùng chung của luồng A), bảng **Excel** (tiết diện + hệ số sử dụng, mọi điều kiện kiểm tra, móng), mô hình **đã cập nhật** `<ten>_CAP-NHAT-BTCT.json` (hoặc ghi đè tệp gốc với `--ghi-de`). Mã thoát 3 nếu có cấu kiện KHÔNG ĐẠT.
- **Phạm vi**: khung BTCT (cột biên/giữa/hồi, dầm mái); khối văn phòng BTCT ở mọi loại khung (cột, dầm sàn, sàn); móng mọi loại khung (đơn hoặc cọc). Khung thép chỉ thiết kế móng (+ văn phòng nếu có); tiết diện thép do luồng A.
- **Cột** (TCVN 5574:2018 8.1.2.4): duyệt mọi cặp nội lực bao (Mmax, Mmin, Nmax, Nmin + tương ứng) tại mọi điểm tính của mọi cột cùng nhóm ở mọi khung; ea, e0, φL (phần dài hạn = tĩnh tải cùng tổ hợp), δe, kb, D, Ncr, η; chiều cao vùng nén với σs theo (8.15) khi ξ > ξR (nén lệch tâm bé), x < 2a' kiểm tra N·e' ≤ Rs·As·zs; kéo lệch tâm; ngoài mặt phẳng với ea và l0y; độ mảnh ≤ 120; μmin mỗi phía theo λ (0,1–0,25 %); cốt đai Ø ≥ 0,25d, s ≤ 15d, chịu cắt. Chiều dài tính toán theo loại nhà (lắp ghép 1 nhịp 1,5H, nhiều nhịp 1,2H, ngoài mặt phẳng 1,2H; văn phòng 1,0H).
- **Dầm** (dầm mái BTCT, dầm sàn văn phòng theo khung và dầm dọc liên tục tự giải): uốn (αm, ξ ≤ ξR, cốt kép khi cần, chọn thanh 1–2 lớp kiểm tra khoảng hở), cắt (Qb + Qsw với c nguy hiểm, dải nén 0,3Rb·b·h0, sw,max), **nứt** (σs từ tiết diện quy đổi có nứt, acrc dài hạn ≤ 0,3, ngắn hạn ≤ 0,4 mm), **võng** (độ cong κ = ML/BL + (M − ML)/BS từng điểm, tích phân với mô men đơn vị – đúng cả nhịp liên tục và dầm mái dốc; giới hạn L/150…L/300 nội suy). Không đạt nứt/võng thì tự tăng thép rồi mới tăng tiết diện.
- **Sàn**: ô bản theo lưới dầm văn phòng, cạnh có ô kề là ngàm; mô men từ lời giải **tấm Kirchhoff sai phân hữu hạn** cho đúng tổ hợp biên từng ô (khớp bảng Timoshenko < 1 %), bản dầm khi l2/l1 > 2; tải từng ô theo công năng phòng (mốc 4); chọn hb nhỏ nhất thoả chịu lực, võng và l/h; thép dưới X/Y, thép gối.
- **Móng đơn** (TCVN 9362:2026): mô men quy về đáy móng, lọc bao lồi (N, |M|); ptb ≤ R, pmax ≤ 1,2R, pmin ≥ 0; **lún** cộng lớp (Boussinesq, β = 0,8, dừng σz ≤ 0,2σbt); **chọc thủng** F/Fb,ult + M/Mb,ult ≤ 1; cắt không cốt đai; thép bản móng hai phương. Dò L × B × H chọn phương án rẻ nhất đạt.
- **Móng cọc** (TCVN 10304:2025): khi `ketCau.loaiMong` = Coc / nền yếu / móng đơn quá lớn: [P] = min(Rc,d nhập, Pvl), n ≥ 1,2N/[P], lưới 2×1…5×5, khoảng cách 3d, Pmax ≤ [P], cọc chịu nhổ Pmin ≥ −Rt,d (Rt,d = 0,3·Rc,d giả định, cấu hình), chọc thủng đài, thép đài.
- **Tự chọn tiết diện + lặp**: chọn trong dãy tiết diện cấu hình (b, h bước 50, h/b, μ hợp lý), ghi vào mô hình, **giải lại toàn bộ khung** với tiết diện mới đến khi không đổi (mẫu 3 hội tụ sau 4 vòng, 8 s).
- **Cập nhật mô hình**: `ketCau.cotBien/cotGiua/cotHoi/keo {b,h}`, `ketCau.vanPhong {cotB,cotH,damB,damH,sanDay}`, `ketCau.mong[]` (khớp theo loại cột: Bx, By, H, cổ móng, lưới thép, số cọc) – Core (luồng A) dùng ngay cho bản vẽ móng; kiểm thử đọc lại mô hình xác nhận kích thước móng và tiết diện trong mô hình kết cấu khớp.
- Bộ giải (`DungSoDoTinh.cs`, phần luồng B): cột văn phòng bắt đầu từ mặt móng và lấy tiết diện `CotVanPhong`; dầm sàn lấy tiết diện `DamVanPhong`; **cột hồi nằm dưới văn phòng ở khung đầu hồi làm gối cho dầm sàn** (trước đó dầm sàn khung K-1 thiếu gối giữa → M+ 1071 kNm sai). Tải sàn lấy chiều dày `ketCau.vanPhong.sanDay` khi có.
- Cấu hình `src/NhaXuong.Structural/CauHinh/thiet_ke_btct.json` (cấp bê tông B15–B35, thép CB240-T…CB500-V, lớp bảo vệ, dãy tiết diện, hàm lượng, độ võng, sàn, móng, cọc – mỗi mục ghi nguồn); khai báo riêng trong mô hình `thietKeBtct {capBeTong, capBeTongMong, thepDoc, thepDai, diaChat {modunBienDang, trongLuongRieng}, soVongLap}`. Cấp bê tông khung mặc định lấy từ `ket_cau.json` (B20) để khớp E của bộ giải.

### Kết quả 3 mẫu (`mau/ket_qua/thiet_ke_btct/`: DOCX + PDF + XLSX + JSON cập nhật)
| Mẫu | Cấu kiện | Tiết diện / cốt thép | Hệ số sử dụng |
|---|---|---|---|
| 1. Thép 24 × 72 m | Móng M1 cột biên; M2 cột hồi | 3500×2300×400; 900×900×400 | 0,70; 0,33 |
| 2. Thép 2 × 30 × 120 m (R = 70 kPa → cọc) | Đài M1 cột biên; M2 cột giữa; M3 cột hồi | 6 cọc 2400×1500×500; 6 cọc; 2 cọc | 0,98 (nhổ cọc); 1,00; 0,31 |
| 3. BTCT 18 × 54 m + văn phòng | Cột biên | 300×400, 8Ø18, đai Ø6a250 | 0,98 |
| | Cột hồi | 200×200, 4Ø16 | 0,59 |
| | Dầm mái 18 m | 250×1000, dưới 3Ø28, trên 2Ø14, đai Ø8a300 | 1,00 (võng 75,7/75,8 mm) |
| | Cột văn phòng | 200×250, 4Ø16 | 0,95 |
| | Sàn văn phòng | hb = 150, Ø10a180 / Ø8a100, gối Ø12a100 | 0,89 (l/h) |
| | Dầm sàn văn phòng | 200×700, dưới 4Ø16, trên 4Ø18, đai Ø12a250 | 0,99 (cắt) |
| | Móng M1 cột biên; M2 cột hồi | 2300×1500×400 Ø12a200; 1400×1400×400 | 0,88; 1,00 (ptb) |

### Kiểm chứng (`mau/ket_qua/thiet_ke_btct/BAO_CAO_KIEM_CHUNG_BTCT.md`)
Lời giải tay viết độc lập (`tools/kiem_chung_btct.py`, không gọi mã C#; lún dùng tích phân số Boussinesq, cột lệch tâm bé giải x dạng đóng, c nguy hiểm tìm giải tích) cho **cột biên C-A, dầm mái 18 m, móng M1 của mẫu 3** (nội lực chi phối đúng như thuyết minh in), thêm cột nén lệch tâm bé, móng 4 cọc và hệ số ô bản: 38 đại lượng, **sai số lớn nhất 0,0003 %** (hệ số tấm so với bảng Timoshenko ≤ 0,85 %). Chạy lại: `nhaxuong thietke-btct --kiem-chung <thu_muc>` rồi `python3 tools/kiem_chung_btct.py <thu_muc>`. Ngữ cảnh dự án **không có thuyết minh tính toán xưởng thật** (chỉ có ảnh chụp màn hình), nên chưa đối chiếu được với thuyết minh thật – đề nghị anh gửi một bộ để đối chiếu.
Kiểm thử: 75 test Structural (thêm 27: kiểm chứng tay, Timoshenko, cốt kép, mẫu 3 hội tụ + ĐẠT + ghi/đọc lại mô hình, mẫu 2 số cọc hợp lý) + 181 test Core/bản vẽ đạt.

### Quyết định
1. **Nội lực dùng bao tổ hợp của bộ giải mốc 6 ở mọi khung** (không chỉ khung điển hình); cấu kiện nhóm theo loại (một tiết diện cho mọi cột biên…), thuyết minh in cặp chi phối và 8 cặp bất lợi nhất.
2. **Phần dài hạn** (φL cột, nứt/võng dài hạn) = phần tĩnh tải trong cùng tổ hợp (thiên an toàn hơn vì hoạt tải dài hạn bỏ qua phần giảm).
3. Dầm mái BTCT 18 m tính như dầm chữ nhật không đổi – thuyết minh cảnh báo thực tế dùng dầm/vì kèo ƯLT chữ I.
4. Móng khung thép cho phép tách đáy/cọc chịu nhổ có giới hạn; sức kháng nhổ cọc và E0 nền là **giả định cấu hình** khi chưa có số liệu khảo sát (thuyết minh ghi rõ).

### Hạn chế đã biết
- Móng băng (văn phòng mẫu 3 chọn móng băng MB1) chưa thiết kế – giữ sơ bộ, cảnh báo trong thuyết minh. Lún móng cọc (khối quy ước) chưa tính.
- Cột hồi: khung phẳng chưa có gió thổi vào tường hồi (uốn ngoài mặt phẳng) – cảnh báo kỹ sư bổ sung. Vai cột / cột bậc nhà có cầu trục chưa thiết kế.
- Cột một hướng uốn (khung phẳng) + kiểm tra ngoài mặt phẳng với ea; chưa nén lệch tâm xiên.
- Ô sàn có lỗ cầu thang chỉ đánh dấu, chưa gia cường quanh lỗ. Chưa xuất bản vẽ bố trí thép chi tiết từ kết quả (bản vẽ KC luồng A dùng tiết diện + móng đã ghi vào mô hình).

## Việc còn lại (đề xuất từ mốc 1)
1. ~~Mặt đứng, mặt cắt ngang khung (cao độ đỉnh cột, vai cột, đỉnh ray, mái dốc, cửa trời) từ cùng mô hình~~ (xong ở mốc 3 luồng A); chi tiết cấu tạo theo ký hiệu chi tiết để mốc sau.
2. ~~Bố trí cửa, mặt bằng các tầng văn phòng~~ (xong ở mốc 2 luồng A); ~~cầu thang chi tiết~~ (xong ở mốc 4 luồng A).
3. ~~Tải trọng theo TCVN 2737, tổ hợp~~ (mốc 4 luồng B); ~~hình học kết cấu, móng sơ bộ, bộ bản vẽ KC~~ (mốc 6 luồng A); ~~giải khung~~ (mốc 6 luồng B); ~~chọn tiết diện thép~~ (mốc 7 luồng A); ~~chọn tiết diện BTCT + móng~~ (mốc 7 luồng B); liên kết, chân cột ở mốc sau.
4. ~~Xuất ETABS `.e2k` cho khung phẳng/không gian~~ (xong ở mốc 8 luồng B); ~~kết nối ETABS API hai chiều~~ (mốc 11, đã chạy với bộ giả lập; còn chờ người dùng chạy trên ETABS thật bằng `tools\chay_thu_etabs.ps1`).
5. ~~Danh mục bản vẽ, đánh số tờ tự động cho bộ hồ sơ nhiều tờ; xuất PDF~~ (xong ở mốc 5 luồng A).
6. Thay `chuan_ban_ve.json` bằng chuẩn công ty, đối chiếu giới hạn khe nhiệt với TCVN 5575:2024.

## Mốc 8 – Luồng A: Hoàn thiện bộ hồ sơ kết cấu (hoàn thành, chờ kỹ sư kiểm tra và ký)

Nhánh gốc: `claude/project-thread-10izzh` = nhánh PR 12 (`claude/project-thread-f79e77`, thiết kế thép + BTCT) gộp nhánh PR 13
(`claude/project-thread-pevvy1`, tích hợp mốc 6), commit tích hợp `f39d577` – luồng B (xuất ETABS) dựng trên cùng nhánh.

### Đã làm
- **Lệnh** `nhaxuong hosokc <tep.json> --pdf <ten.pdf> [--kho A1] [--ngay] [--png] [--dxf …] [--dxf-gop] [--khong-docx]` (`Cli/LenhHoSoKetCau.cs`):
  chuỗi thiết kế một lần (thép TCVN 5575 → ghi tiết diện → BTCT + móng TCVN 5574/9362/10304 → ghi cốt thép, móng) rồi dựng bản vẽ KC
  **từ mô hình đã thiết kế**, nên tiết diện trên bản vẽ, thuyết minh và thống kê trùng nhau. Đầu ra: PDF bộ KC, DXF theo tờ (layout + viewport,
  AutoCAD Save As DWG), thuyết minh PDF + Word, `<goc>_DA-THIET-KE.json`, Excel tiết diện thép / BTCT / tải trọng. Mã thoát 3 khi còn cấu kiện
  không đạt hoặc tự kiểm tra còn vấn đề.
- **Mô hình (Core)**: `ketCau.cotThep` (cốt thép đã tính theo nhóm: cotBien, cotGiua, cotHoi, cotVanPhong, keo, damVanPhong),
  `ketCau.daThietKe {thep, btct, mong, ngay, thuyetMinh}`, `ketCau.mong[].nTinhToan/mTinhToan/apLucTb/apLucMax/pCocMax/heSoSuDung`,
  `vanPhong.thepSanDuoi/thepSanTren`. `MoHinhKetCau.TietDienDaTinh/MongDaTinh/GhiChuNguonTietDien` quyết định câu ghi chú "đã tính" hay "sơ bộ".
  Đài cọc ghép nhiều cột: số cọc = số cọc thiết kế cho một cột × số cột, có ghi chú "kỹ sư kiểm tra đài ghép".
- **Bản vẽ KC theo tiết diện đã tính**: MB móng, chi tiết móng (bảng "THÔNG SỐ MÓNG (ĐÃ TÍNH)": N, M, p tb/max, số cọc, Pmax), MB cột,
  khung ngang, MB mái, thép BTCT (cốt thép đã tính + cột μ/η, đai), thống kê thép theo tiết diện đã tính. Tờ liên kết ghi rõ **chưa tính liên kết**.
- **Xếp bộ KC** (`XepHoSo(..., ketCau: true)`, cấu hình nhúng `Drawing/CauHinh/ho_so_ket_cau.json`): bìa, danh mục, ghi chú chung KC
  (vật liệu, tải trọng, bảng tiết diện đã chọn), khung tên đánh số `…-KC-01…`, tỷ lệ ghi theo tờ. **Dải cảnh báo** khung đôi chữ đậm
  "THIẾT KẾ SƠ BỘ DO PHẦN MỀM HỖ TRỢ – KỸ SƯ CÓ CHỨNG CHỈ HÀNH NGHỀ KIỂM TRA VÀ KÝ TRƯỚC KHI PHÁT HÀNH" ngay trên khung tên mọi tờ và trên bìa.
- **Thuyết minh gộp một tập** (`Structural/HoSo/ThietKeTongHop.cs`, `TaiTrong/ThuyetMinhTaiTrong.cs`): bìa (thông tin, cảnh báo, ô ký),
  **mục lục** (PDF đúng số trang – dựng hai lượt; Word dùng trường TOC, đệm sẵn số trang, tự cập nhật khi mở), MỞ ĐẦU + bảng tổng hợp
  kết quả, PHẦN tải trọng (thông số, tĩnh / hoạt / gió / cầu trục, khung điển hình, tổ hợp), PHẦN thép, PHẦN BTCT + móng, KẾT LUẬN CHUNG.
  `TaiLieu.ThemPhan` lùi cấp mục và đánh số lại theo phần.
- Kiểm thử: thêm 10 test Structural (`HoSoKetCauTests`: mẫu 1/3 đạt và ghi `daThietKe` + `cotThep`; mô hình đã thiết kế có tiết diện + móng
  đã tính; mô hình sơ bộ ghi "SƠ BỘ"; bộ KC tự kiểm tra sạch, ký hiệu KC-xx liên tục, đủ tờ, cảnh báo trên mọi trang, ghi chú có bảng vật liệu +
  tiết diện; thuyết minh có mục lục, số trang PDF tăng dần, Word có trường TOC; `ThemPhan`; mẫu 2 đài ghép n × số cột). Tổng 181 + 93 test đạt.

### Kết quả 3 mẫu (`mau/ket_qua_moc8/`: PDF A1 + DXF theo tờ + thuyết minh PDF/Word + JSON đã thiết kế + Excel; mọi tờ qua tự kiểm tra, đã soát PNG bằng mắt)
| Mẫu | Thiết kế | Bộ KC | Thuyết minh | Tiết diện / móng đã tính |
|---|---|---|---|---|
| 1 – thép 1 nhịp 24×72 | 3,9 s, mọi cấu kiện ĐẠT | 11 trang (bìa + KC-01…10) | 49 trang, mục lục 28 mục | cột I400x250x6x12 / I500x250x8x12, kèo I550x150x5x8, nách I800x150x5x8; móng M1 2400×3600, M2 800×800 |
| 2 – thép 2 nhịp 2×30×120 | 24,4 s, mọi cấu kiện ĐẠT | 11 trang (bìa + KC-01…10) | 78 trang, mục lục 29 mục | cột I550x300x8x12 / I500x250x8x10, kèo I750x200x6x8; đài cọc ĐC1–ĐC5 (ĐC1 12 cọc, ĐC2 18 cọc – đài ghép) |
| 3 – BTCT 18×54 + văn phòng | 6,3 s, mọi cấu kiện ĐẠT | 12 trang (bìa + KC-01…11, có tờ thép BTCT) | 42 trang, mục lục 19 mục | cột 300×400 / 400×600, dầm mái 250×1000; cốt thép cột, dầm mái, dầm sàn, sàn VP đã tính; móng đơn M1, M3–M5 |

### Quyết định
- Một lệnh `hosokc` chạy cả thiết kế lẫn xuất bản vẽ (không bắt người dùng chạy `thietke` → `thietke-btct` → `ketcau`), để bản vẽ không
  bao giờ lệch thuyết minh. `ketcau` giữ nguyên cho bản vẽ sơ bộ; khi mô hình có `ketCau.daThietKe` thì `ketcau` cũng in "đã tính".
- Dải cảnh báo là phần của khung tên (không thể tắt bằng chuẩn bản vẽ), nội dung đổi được trong `ho_so_ket_cau.json`.
- DWG: xuất DXF R2018 theo tờ (layout + viewport) như bộ KT mốc 5 – mở AutoCAD / ODA File Converter lưu DWG; không tự ghi DWG (định dạng đóng).

### Hạn chế đã biết
- **Chưa tính liên kết** (bu lông, hàn, bản mã đầu kèo, chân cột): tờ chi tiết liên kết vẫn là cấu tạo, có ghi rõ.
- Móng băng và móng đơn ghép nhiều cột giữ kích thước sơ bộ (ghi chú trên bản vẽ); đài cọc ghép chỉ nhân số cọc, kỹ sư kiểm tra đài.
- Khung thép được thiết kế trước, BTCT văn phòng sau (chưa lặp lại khung thép khi văn phòng đổi độ cứng).
- Thép cổ móng, giằng móng theo cấu tạo; Word cần cho phép cập nhật trường khi mở để mục lục đúng số trang của Word.

## Mốc 12 – Luồng B: Thư viện mẫu xưởng + ô mô tả bằng chữ (hoàn thành, chờ anh dùng thử)

Nhánh gốc: `claude/project-thread-10izzh` (PR 14, mốc 8 luồng A). Không sửa tệp Core có sẵn (luồng A rà soát làm chủ Core): mã mới nằm
trong thư mục riêng `src/NhaXuong.Core/NhapNhanh/`, cấu hình mới `CauHinh/thu_vien_mau.json`, lệnh mới `src/NhaXuong.Cli/LenhNhapNhanh.cs`;
`Program.cs` chỉ thêm 2 dòng gọi lệnh và dòng hướng dẫn.

### Đã làm
- **Các ô nhập nhanh** (`ThongSoNhanh`): tên, địa điểm, vùng gió, địa hình, loại khung, bề rộng, nhịp, chiều dài, bước, cao độ đỉnh cột,
  độ dốc, cửa trời, cầu trục (sức nâng, số lượng mỗi nhịp, nhịp có cầu trục, chế độ), văn phòng (số tầng, vị trí đầu hồi đầu/cuối,
  chiều dài, chiều cao tầng). Ô trống = chưa nhập. `GhepVoi` cho phép chọn mẫu rồi ghi đè bằng mô tả.
- **Dựng mô hình từ ô** (`DungTuThongSo`): ô trống lấy mặc định và liệt kê ô nào là mặc định; tự chia nhịp từ bề rộng; cầu trục:
  λ = 1000, Lk = L − 2λ, dầm cầu trục h ≈ bước/12, **đỉnh ray tự chọn** bằng chính bộ kiểm tra khe hở cầu trục (mốc 3): hạ tới khi đạt,
  rồi nâng tới mức cao nhất còn đạt; λ tự tăng nếu khe hở ngang thiếu. Văn phòng: đầu hồi trục 1 hoặc trục cuối, chiều dài làm tròn lên theo
  bước cột, **ưu tiên nhịp không có cầu trục**; nếu buộc nằm dưới cầu trục thì cảnh báo dừng ray trước văn phòng. Nhà dài: tự khai báo
  `ketCau.khoangGiang` thêm khoang giằng giữa khi quy tắc giằng mặc định để khoảng cách > 60 m. Chặn đơn vị sai (nhịp, bước, chiều dài vô lý → lỗi).
- **Thư viện 13 mẫu** (`thu_vien_mau.json`, thay bằng `--thu-vien`): thép 1 nhịp 18/24/30/36 m (không cầu trục, 5 T, 10 T, 20 T; bước
  6 / 7,5 / 8 / 9 m), thép 2–3 nhịp (cầu trục mỗi nhịp, cầu trục một nhịp + văn phòng 3 tầng nhịp kia, cửa trời, kho 3 nhịp), BTCT 18/24 m
  (văn phòng 2 tầng, cầu trục 5 T, kho). Tệp mô hình từng mẫu: `mau/thu_vien_mau/`.
- **Ô mô tả bằng chữ** (`DocMoTa`): kho NhaPho (MoTa.cs) không có trong dự án nên **tự viết bộ đọc**: bỏ dấu giữ nguyên vị trí ký tự,
  chạy lần lượt các mẫu câu (biểu thức chính quy) cho cầu trục, văn phòng, kích thước, nhịp, bước, cao, dốc, cửa trời, khung, vùng gió,
  địa hình, địa điểm, tên; mỗi ô nhớ đoạn chữ gốc đã cho ra nó; từ không khớp mẫu nào báo "Chưa hiểu", không đoán. Cách viết hỗ trợ: xem README.
- **Lệnh**: `nhaxuong mau` (liệt kê / nạp mẫu / `--tat-ca`), `nhaxuong mota "<mô tả>" [--mau MA] [-o tep.json]`; cả hai in các ô kèm nguồn
  (mô tả / mẫu / mặc định / tự tính), ghi tệp mô hình rồi dựng thử mô hình trung tâm và in lỗi, cảnh báo.
- **Test**: 21 test mới (202 test NhaXuong.Tests đều đạt): câu ví dụ đề bài, có dấu = không dấu, 5 cách viết nhịp, 3 số `2x30x120`,
  phủ định, cầu trục theo nhịp, cao đỉnh mái → đỉnh cột, báo từ chưa hiểu, văn phòng tránh nhịp cầu trục và đầu hồi cuối, ô mặc định,
  khoang giằng nhà dài, mọi mẫu dựng được không lỗi và không cảnh báo khe hở cầu trục / văn phòng / giằng, chọn mẫu rồi ghi đè.

### Kết quả (`mau/ket_qua_moc12/`)
- `vi_du_mo_ta.txt`: đầu ra lệnh `mota` cho 5 câu + 1 lần chọn mẫu rồi ghi đè; `vi_du_*.json` tệp mô hình tương ứng.
- Câu đề bài "xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi" → 2 nhịp 24 m × 96 m, 12 bước 8 m, đỉnh cột +9,000,
  2 cầu trục 10 T đỉnh ray +6,100, văn phòng 2 tầng trục 1–3 / A–B (16 m); mô hình 13 trục ngang, 51 cột, 59 cửa; bộ 13 tờ kiến trúc xuất được
  (PNG định vị, kiến trúc, mặt cắt 1-1 kèm theo).
- `thu_vien_mau_kiem_tra.txt`: 13/13 mẫu dựng được, 0 lỗi.

### Quyết định
1. Bộ đọc mô tả dùng mẫu câu cố định, không dùng AI: kết quả lặp lại được, chạy không cần mạng, mỗi ô chỉ ra đoạn chữ gốc. Câu lạ thì báo "Chưa hiểu".
2. "cao X" hiểu là **cao độ đỉnh cột**; "cao đỉnh mái X" thì suy ra đỉnh cột = X − nửa nhịp × độ dốc. Kích thước "a×b": số nhỏ là bề rộng.
3. Văn phòng chỉ đặt ở đầu hồi, trọn một nhịp (đúng kiểu mẫu 3). "Bên hông / dọc nhà / tách riêng" báo chưa hỗ trợ.
4. Mặc định khi không nhập: khung thép, nhịp 24 m (BTCT 18 m), bước 6 m, dài 72 m, đỉnh cột 7 m không cầu trục / 8–12 m theo sức nâng,
   dốc 10 % (BTCT 15 %), văn phòng dài 12 m, tầng cao 3,6 m, vùng gió II-B (kèm nhắc nhập theo địa điểm).

### Hạn chế đã biết
- Chưa có giao diện đồ hoạ: "ô" hiện là bảng in trên dòng lệnh; lớp `ThongSoNhanh.DanhSachO()` và `DocMoTa` sẵn để gắn vào form sau.
- Chưa tra vùng gió theo tên tỉnh/huyện (TCVN 2737 phụ lục F); địa điểm chỉ ghi vào khung tên.
- Xuất bản vẽ các mẫu mới làm lộ vài lỗi trình bày nhỏ ở mã vẽ có sẵn (tự kiểm tra báo, mã thoát 3, tờ vẫn xuất): (a) MẶT CẮT 2-2 nhà
  1 nhịp: đường dẫn ghi chú mái cắt ký hiệu chi tiết ② (mẫu TK18-6-7, T24-8-9-10T, B24-6-9-5T, T24-6-8-VP2); (b) MB tầng văn phòng sâu
  24 m: kích thước ô thang 2700 đè số bậc (T2x24-…-VP2, -VP3, câu ví dụ đề bài); (c) MB văn phòng 2 tầng nhịp 24 m: tên phòng đè kích thước
  (T24-6-8-VP2); (d) MB định vị: nhãn "KHỐI VĂN PHÒNG 3 TẦNG" đè mã cột C3 (T2x24-7.5-10.5-5T-VP3). Không sửa ở luồng này để tránh đụng mã
  bản vẽ của luồng khác; đề xuất sửa ở mốc sau.
- Thông số mẫu là cấu hình điển hình để bắt đầu; Hk, B1 cầu trục tra bảng cấu hình, kỹ sư thay bằng catalogue thực.

## Mốc 12 – Luồng A: Rà soát tự động theo tiêu chuẩn (hoàn thành, chờ kỹ sư thiết kế + kỹ sư PCCC soát bảng quy tắc)

Nhánh gốc: `claude/project-thread-10izzh` (PR 14, mô hình KT + KC + cầu thang đến mốc 8). Mốc 9–11 nằm ở các nhánh khác, chưa gộp.

### Đã làm
- **Bảng quy tắc cấu hình** `src/NhaXuong.Core/CauHinh/ra_soat_tieu_chuan.json` (thay bằng `--quy-tac-ra-soat`): 26 quy tắc, mỗi dòng có
  mã, nhóm, văn bản + điều khoản, mức độ (`Loi` / `CanhBao`), trạng thái số liệu (`DaDoiChieu` / `CanDoiChieu`), tham số, mô tả, cờ bật/tắt;
  bảng khoảng cách thoát nạn nhà F5 theo hạng – bậc chịu lửa – cấp kết cấu – số tầng; mặc định công trình (hạng C, bậc IV thép / II BTCT,
  S0, 20 m²/người xưởng, 6 m²/người văn phòng); loại cửa được / không được tính là lối ra; ánh xạ nhóm thang mốc 4 → loại thang thoát nạn.
  - Lối ra / cửa: TN-01 số lối ra (QCVN 06:2022 3.2.5 f, 3.2.6.1 d), TN-02 phân tán ≥ 1/2 đường chéo, 1/3 khi có sprinkler (3.2.8),
    TN-03 rộng thông thuỷ 0,8 / 1,2 m (3.2.9), TN-04 cao ≥ 1,9 m (3.2.9), TN-05 chiều mở + cửa cuốn / trượt không tính (3.2.10),
    TN-07 tổng bề rộng theo số người.
  - Đường thoát nạn: TN-06 khoảng cách từ chỗ làm việc xa nhất tới lối ra (3.3.2, Phụ lục G), TN-08 hành lang rộng 1,0 / 1,2 m, cao 2 m
    (3.3.6), TN-09 số lối ra tầng văn phòng (3.2.6.1 a, 3.2.6.2), TN-10 khoảng cách thoát nạn tầng văn phòng tới thang.
  - Cầu thang / lan can: TH-01 rộng vế 0,9 / 1,2 / 0,7 m (3.4.1), TH-02 h 5–22 cm, TH-03 b ≥ 25 cm, TH-04 dốc ≤ 45° (thang hở tới chỗ làm
    việc đơn lẻ ≤ 63,5°) (3.4.2), TH-05 2h + b, TH-06 chiếu nghỉ ≥ bề rộng vế, thang thẳng ≥ 1,0 m (3.4.3), TH-07 thông thuỷ ≥ 2 m,
    TH-08 số bậc / vế, TH-09 thang dưới vùng cầu trục; LC-01 cao lan can 0,9 / 1,1 m, LC-02 khe hở thanh.
  - Cầu trục: CT-01 tĩnh không đứng ≥ 100 mm, CT-02 ngang ≥ 60 mm, CT-03 khối văn phòng trong vùng cầu trục chạy, CT-04 đỉnh cửa dưới
    dầm cầu trục.
- **Bộ rà soát** `NhaXuong.Core.RaSoat` (`RaSoatTieuChuan.Chay(moHinh)`): chỉ đọc mô hình đã dựng (tường, cửa, phòng, thang, mái, cầu trục),
  không tính lại hình học. **Khoảng cách thoát nạn đo theo đường đi thực**: lưới 250 mm, tường / vách / khối văn phòng của từng tầng là vật
  cản, cửa đi mở bản lề khoét qua tường (cửa cuốn, cửa trượt không cho người thoát qua), Dijkstra 16 hướng (sai số < 3 % so với đường thẳng,
  có test); vùng sàn không tới được lối ra nào báo lỗi kèm vị trí và cửa cuốn / trượt gần đó. Mỗi mục: mô tả, đối tượng, **vị trí theo trục**
  ("giữa trục 12–13, sát trục A"), **tầng**, thực tế / giới hạn, căn cứ, mức độ, đề xuất, **ô dữ liệu cần sửa**, toạ độ điểm.
- **Core dùng chung**: `MoHinhMai.KheHoCauTruc` (khe hở cầu trục mốc 3 nay lưu lại trong mô hình), mục nhập tuỳ chọn `raSoat`
  (`RaSoatKhaiBao`: hạng, bậc chịu lửa, cấp kết cấu, số người, sprinkler, `boQua` [{ma, lyDo}]) – thêm vào schema 1.4, không đổi số phiên bản
  vì là mục tuỳ chọn, tệp cũ đọc như trước.
- **Lệnh** `nhaxuong rasoat <tep.json> --xuat <thu_muc> [--png]` (mã thoát 3 khi có lỗi): báo cáo **PDF + Word** (kết luận, thông số, lỗi,
  cảnh báo, mục đạt, bảng quy tắc + bảng F5, hạn chế), **Markdown**, **CSV** (mọi mục, có toạ độ), **MẶT BẰNG RÀ SOÁT THOÁT NẠN** DXF
  (tầng 1 + mỗi tầng trên văn phòng): lối ra được tính, đường đẳng khoảng cách, điểm xa nhất, vòng số đánh dấu lỗi / cảnh báo, bảng
  KẾT QUẢ RÀ SOÁT + TÓM TẮT, khung tên RS-01…; chữ tự tránh chữ / kích thước có sẵn, qua tự kiểm tra trình bày.
- **Test**: 23 test mới (bảng quy tắc, mã trong code khớp cấu hình, tra bảng F5, 3 mẫu, cửa hẹp / mở vào trong, không có lối ra, sprinkler,
  độ chính xác lưới, thang bậc cao / lan can thấp, thang dốc đứng, cầu trục ray cao, bỏ qua quy tắc, báo cáo, bản vẽ). Tổng 204 + 93 test đạt.

### Kết quả 3 mẫu (`mau/ket_qua_moc12/`, thư mục dự án `moc12/luong_a/`)
| Mẫu | Kết luận | Phát hiện chính | Khoảng cách thoát nạn lớn nhất |
|---|---|---|---|
| 1. Thép 1 nhịp 24 × 72 m | **1 lỗi**, 34 đạt | TN-06: vùng ~273 m² sau vách ngăn trục 11 (trục 11–13) chỉ ra được qua cửa trượt CT2 và cửa cuốn CC1 – không có lối thoát nạn. Sửa: thêm cửa thoát hiểm trên tường trục 13 hoặc cửa ngách mở bản lề trên vách (có test chứng minh hết lỗi) | 17,2 m, giữa trục A–B sát trục 5 (≤ 80 m) |
| 2. Thép 2 nhịp 2 × 30 × 120 m | 0 lỗi, 0 cảnh báo | 2 cầu trục: khe hở đứng 544 / 546 mm, ngang ≥ 170 mm; thang dốc đứng T2 55,5° ≤ 63,5° | 33,2 m tại giữa đầu hồi trục 1 / trục B (≤ 80 m) – đầu hồi chỉ có cửa cuốn |
| 3. BTCT 18 × 54 m + văn phòng 2 tầng | 0 lỗi, **1 cảnh báo** | TN-09: tầng 2 văn phòng (216 m², 36 người giả định) chỉ có 1 thang – cần thang thứ hai hoặc chứng minh điều kiện 3.2.6.2 | xưởng 17,1 m (≤ 100 m, bậc II); VP tầng 1 22,3 m, tầng 2 19,4 m (≤ 25 m tham khảo) |

### Quyết định
1. **Số liệu đã đối chiếu / cần đối chiếu.** Phiên này đọc được lời văn QCVN 06:2022/BXD (hợp nhất với Sửa đổi 1:2023) các mục 3.2.5,
   3.2.6.1, 3.2.7, 3.2.8, 3.2.9, 3.3.6, 3.4.1, 3.4.2, 3.4.3 – đánh `DaDoiChieu`. **Bảng khoảng cách thoát nạn F5 (Phụ lục G) không truy
   cập được toàn văn**: giá trị trong cấu hình là tham khảo theo cấu trúc bảng QCVN 06 cũ, đánh `CanDoiChieu`, in rõ trên báo cáo và bản vẽ.
   Các ngưỡng 3.2.6.2 (một lối ra), 3.2.10, khoảng cách tầng văn phòng, cầu trục, lan can, 2h + b cũng là `CanDoiChieu`.
2. Số người không nhập thì giả định theo m²/người và ghi "NHẬP raSoat.soNguoiXuong ĐỂ CHÍNH XÁC"; với mặc định 20 m²/người, mẫu 1 có 87
   người nên cửa thoát hiểm phải ≥ 1,2 m (đạt).
3. Cửa cuốn, cửa trượt không tính là lối ra và không cho người thoát qua trên lưới; cửa thoát hiểm của bộ tự bố trí cửa mở ra ngoài.
4. Thang thép lên sàn thao tác coi là thang tới chỗ làm việc đơn lẻ (rộng ≥ 0,7 m); thang dốc đứng không kiểm tra b ≥ 25 cm, dốc ≤ 63,5°.
5. Mặt bằng rà soát dùng lại mặt bằng kiến trúc (thêm `TieuDeThay`, `BangThem`, `VeThem` vào `MatBangKienTruc`), không vẽ lại tường / cửa.

### Hạn chế đã biết
- Chưa rà soát: khoảng cách phòng cháy giữa các nhà, diện tích khoang cháy, giới hạn chịu lửa từng cấu kiện, báo cháy / chữa cháy,
  đường xe chữa cháy, buồng thang không nhiễm khói.
- Đường thoát nạn chưa xét máy móc, kệ hàng, cột; cửa trong văn phòng chưa kiểm tra chiều mở (chỉ cửa ra ngoài của gian xưởng).
- Sàn thao tác (đỉnh thang thép) chưa có mô hình riêng nên chưa kiểm tra lan can mép sàn.

## Mốc 13: Plugin AutoCAD + hộp thoại nhập liệu (xong phần mã, chờ anh build và thử trên AutoCAD)

Nhánh gốc `claude/project-thread-10izzh` (PR 14), đã gộp nhánh PR 20 (thư viện mẫu, ô mô tả) và PR 21 (rà soát).

### Đã làm
- **Giao diện vẽ chung** `IBeMatVe` + `TrinhPhatVe` (Drawing/BoGhi): một bộ duyệt tờ / hồ sơ phát lệnh vẽ (layer, kiểu chữ, kiểu dim,
  block, layout, viewport, đường, chữ, kích thước, tô, chèn block) tới nhiều đích: `BeMatDxf` (netDxf), `BeMatAutoCad`
  (AutoCAD .NET API), `BeMatGdi` (xem trước trong hộp thoại), `BeMatGhiLai` (test). Test chứng minh DXF đi qua giao diện mới
  khớp bộ ghi DXF cũ (số thực thể theo loại và layer, layer, kiểu dim) trên mẫu 1 và 3, cả hồ sơ gộp có layout + viewport.
- **Plugin `NhaXuong.AutoCAD`** (net8.0-windows, x64):
  - `NHAXUONG`: mở hộp thoại → chọn điểm đặt (Enter = 0,0 hoặc bên phải hình đang có) → vẽ thẳng bộ KT và/hoặc KC vào model
    space của bản vẽ đang mở, mỗi tờ một layout (khổ giấy, máy in DWG To PDF, monochrome.ctb, viewport khoá đúng tỷ lệ, layer
    KT-VIEWPORT không in). Bộ KC đặt dưới bộ KT. Thông số và tuỳ chọn được giữ suốt phiên AutoCAD.
  - `NHAXUONG_DWG`: ghi mỗi bộ ra một tệp DWG riêng. `NHAXUONG_CHUAN`: chỉ nạp layer / kiểu chữ / kiểu dim chuẩn công ty.
  - Chuẩn công ty lấy từ `chuan_ban_ve.json` (hoặc tệp riêng chọn trong hộp thoại): layer (màu, nét, lineweight, in / không in),
    kiểu chữ (font, hệ số rộng), kiểu dim theo tỷ lệ (`DIMSCALE` = mẫu số, mũi tên, cỡ chữ, khoảng hở…), block cửa (nạp từ thư viện
    DWG/DXF nếu có). Tuỳ chọn *giữ định nghĩa có sẵn* (không ghi đè layer / style / block đã có trong bản vẽ) và *ghi đè layout trùng tên*.
  - Bundle Autoloader `NhaXuong.bundle` (PackageContents.xml) tự nạp khi mở AutoCAD.
- **Hộp thoại tiếng Việt** (`NhaXuong.GiaoDien`, WinForms, net48 + net8.0-windows):
  - Trang *Mẫu & mô tả*: 13 mẫu xưởng theo nhóm, ô mô tả bằng chữ (có / không dấu), tuỳ chọn bắt đầu từ mẫu, kết quả đọc mô tả.
  - 9 trang thông số sinh tự động từ mô hình (`NutTruong`), nhãn / đơn vị / gợi ý tiếng Việt cho 340 ô và mọi lựa chọn
    (`nhan_truong.json`, có test bảo đảm không ô nào thiếu nhãn): Công trình, Khối nhà, Cầu trục, Văn phòng, Kiến trúc, Mái, Cầu thang,
    Kết cấu, Rà soát. Danh sách (nhịp, cầu trục, thang…) có Thêm / Sao chép / Xoá mục; ô tuỳ chọn có ô "Có khai báo"; số nhập kiểu 7,5.
  - Thanh công cụ Mới / Mở… / Lưu / Lưu thành… phương án `.json` (Ctrl+O, Ctrl+S), hỏi lưu khi đóng.
  - Kiểm tra tức thì (F5 hoặc tự chạy sau 0,7 s): danh sách lỗi / cảnh báo, bấm đúp để nhảy tới ô sai, ô sai tô hồng.
  - Xem trước từng hình (mặt bằng định vị, kiến trúc, mái, mặt đứng, mặt cắt, khung KC…) vẽ bằng cùng `TrinhPhatVe`, phóng / kéo / vừa khung.
  - Tuỳ chọn vẽ: bộ KT, bộ KC (có / không thiết kế tiết diện), khổ giấy, mỗi tờ một layout, chuẩn trình bày, thư viện block cửa.
- **Ứng dụng độc lập** `NhaXuongHopThoai.exe`: cùng hộp thoại, không cần AutoCAD, xuất hồ sơ DXF. Dùng để nhập liệu trên máy không có AutoCAD.
- **`NhaXuong.UngDung`**: `LapBoBanVe` lập bộ KT (như lệnh `xuat`) và bộ KC (như `hosokc`), dùng chung cho plugin và ứng dụng độc lập.
- **Script**: `build.ps1` (`-AutoCAD 2025|2026|2027`, `-AcadDir`, `-KiemThu`) đóng gói `dist\NhaXuong.bundle` + `dist\NhaXuongHopThoai`;
  `caidat.ps1` (cài cho người dùng hiện tại hoặc `-TatCaNguoiDung`, `-GoBo`, từ chối khi AutoCAD đang mở, gỡ chặn tệp tải về).
  Hướng dẫn: `HUONG_DAN_AUTOCAD.md`.
- **Test**: 11 test mới (giao diện vẽ chung so với bộ ghi cũ, layout, nhãn tiếng Việt, cây ô nhập đọc / ghi / danh sách, phương án
  mẫu / mô tả / lưu / mở, lập bộ KT và KC). Tổng 236 + 93 test đạt; `build.ps1 -KiemThu` chạy trọn (pwsh trên Linux) ra bundle.

### Kết quả
- Ảnh demo hộp thoại `mau/ket_qua_moc13/` (10 ảnh + `demo_hop_thoai.gif`): mẫu & mô tả, từng trang thông số, cầu thang mẫu 2, báo lỗi ô sai.

### Quyết định
1. **AutoCAD mục tiêu 2025 (R25.0, .NET 8)**, tham chiếu gói NuGet chính thức `AutoCAD.NET` 25.0.1 (không chép DLL AutoCAD vào bundle).
   Repo NhaPho không có trong phiên này nên chưa đối chiếu được "mặc định như NhaPho"; nếu NhaPho nhắm bản khác, đổi bằng
   `build.ps1 -AutoCAD 2026|2027` hoặc `-AcadDir`. AutoCAD 2026 vẫn .NET 8 nên dùng chung bản build; AutoCAD 2027 chuyển .NET 10 nên cần build riêng.
2. Hộp thoại là WinForms (net48 + net8.0-windows) để dùng được cả trong AutoCAD lẫn ứng dụng độc lập, không phụ thuộc thư viện ngoài.
3. Ô nhập sinh từ mô hình bằng reflection, đường dẫn ô trùng đường dẫn trong thông báo kiểm tra, nên thêm thuộc tính mới vào mô hình
   chỉ cần thêm nhãn vào `nhan_truong.json` (test sẽ báo nếu thiếu).
4. Vẽ vào AutoCAD theo đúng thứ tự và toạ độ của bộ ghi DXF (model space tỷ lệ thật, các tờ xếp dọc trục X cách 20 m), để DXF và DWG đối chiếu được với nhau.

### Hạn chế đã biết
- **Chưa chạy trong AutoCAD thật** (môi trường đám mây không có AutoCAD): plugin build sạch với API 2025 nhưng cần anh thử lệnh
  `NHAXUONG`, kiểm tra layout / viewport, kiểu dim, tô hatch, block cửa ngoài. AutoCAD 2026 và 2027 chưa thử.
- Ảnh demo chụp bằng Mono trên Linux, nên phông và khoảng cách khác bản Windows; bố cục có thể cần chỉnh nhẹ sau khi anh chạy thật.
- Kích hoạt layout vừa tạo có bọc try/catch; nếu AutoCAD báo lỗi viewport lần đầu mở layout thì bấm REGEN.
- Chưa có lệnh sửa phương án đã vẽ (vẽ lại sẽ tạo bộ mới bên cạnh hoặc ghi đè layout cùng tên tuỳ chọn).

## Nâng cấp trình bày bản vẽ theo bộ mẫu công ty (xong, chờ anh mở DXF trên AutoCAD soát)

Nhánh gốc: `claude/project-thread-chrccq` (PR 22, mốc 13). Bộ mẫu đọc (chỉ đọc) từ `D:\7. DL BẢN VẼ\mau ban ve`: 8 tệp DXF
(A01.LQ.XUONG 1, S01 KCT, S03 BTCT, Intermax kiến trúc, Nikkosun KC, TSL KC, Hoà Thái kiến trúc, nhà văn phòng nghiên cứu 1).

### Rút ra từ bộ mẫu
- **Lớp**: kiến trúc và lớp dùng chung theo hệ đánh số DTC (`1.DTC-TUONG`, `2.DTC-BTCT`, `3.DTC-THAY`, `4.DTC-MANH`, `5.DTC-KHUAT`,
  `6.DTC-THEP 1`, `7.DTC-PANEL&TON`, `8.DTC-TRUC`, `9.DTC-HATCH`, `11.DTC-CUA`, `12.DTC-DIM`, `17.DTC-TEXT`, `20.DTC-KHUNG`), kết cấu
  theo hệ `KCS_*` (`KCS_STEEL`, `KCS_STIRRUP`, `KCS_HATCH`, `KCS_HIDDEN`, `KCS_PILE`, `KCS_TEXT`…). Màu theo mẫu (dim 252, hatch 251, khuất 161…).
- **Kiểu kích thước** `DTC-1-<tỷ lệ>`: chữ 2,0 mm (1,8 ở tỷ lệ nhỏ), gạch chéo kiến trúc 1,2 mm, đường gióng vượt 1,0 mm, khe chữ 0,9 mm,
  chữ trên đường kích thước, đường kích thước màu 8, chữ màu 3.
- **Kiểu chữ**: `DTC-UNICODE1` (Arial), `DTC ARIAL.TIEU DE` (Arial Bold, hệ số rộng 0,85).
- **Khung tên đứng** bên phải tờ suốt chiều cao (mẫu "KHUNG TEN" nhà văn phòng nghiên cứu 1): ghi chú, bảng hiệu chỉnh, phát hành
  (thiết kế cơ sở / kỹ thuật / bản vẽ thi công), dự án, chủ đầu tư, đơn vị thiết kế, người ký, hạng mục, tên bản vẽ, tỷ lệ, bản vẽ số.
- **Cốt cao độ trên mặt bằng**: vòng tròn tô hai góc phần tư đối đỉnh + đường gạch chân, chữ cao độ phía trên.

### Đã làm
- `chuan_ban_ve.json`: mỗi lớp thêm `tenXuat` (tên ghi ra DXF/DWG; nhiều lớp logic có thể chung một lớp xuất), màu theo mẫu; kiểu chữ thêm
  `tenXuat`; kích thước thêm `mauTenTheoTyLe` (`DTC-1-{0}`), `mauDuong`, `mauChu`, `duongGongCoDinh`; khung tên thêm `kieu` (`Dung`/`Ngang`),
  `rongDung` theo khổ (A0 75, A1 70, A2 65 mm), `giaiDoanPhatHanh`. Mã phần mềm vẫn dùng tên lớp logic (`KT-TRUC`…), PDF giữ nét in theo lớp logic.
- Bộ ghi DXF (netDxf) và bộ ghi AutoCAD (plugin) dùng tên xuất; kiểu kích thước đặt tên/màu theo mẫu, chữ đặt trên đường kích thước.
- Bộ hồ sơ (`xuat`, `hosokc`): khung tên đứng; vùng vẽ chừa cột khung tên; tờ KC dựng sẵn và tờ chi tiết thang tự chừa lề phải; dải cảnh báo
  "THIẾT KẾ SƠ BỘ…" của bộ KC đặt trong ô ghi chú của cột khung tên. Khổ A3 (hẹp) tự dùng khung tên ngang.
- Ký hiệu cốt cao độ mặt bằng kiểu mẫu; thêm dòng ký hiệu này vào bảng ký hiệu tờ ghi chú chung.

### Kết quả (`mau/ket_qua_ban_ve_mau/`: PDF A1 + DXF theo tờ của KT và KC, ảnh so sánh trước/sau trong `so_sanh/`)
| Mẫu | KT | KC | Tự kiểm tra |
|---|---|---|---|
| 1. Thép 1 nhịp 24 × 72 m | 12 trang | 11 trang | sạch |
| 2. Thép 2 nhịp 2 × 30 × 120 m | 16 trang | 11 trang | sạch |
| 3. BTCT 18 × 54 m + văn phòng | 13 trang | 12 trang | sạch |
Kiểm thử: 236 + 93 test đạt (sửa 1 test đổi tên lớp `KT-TRUC` → `8.DTC-TRUC`).

### Hạn chế đã biết
- Bộ mẫu dùng font SHX (romans/vns, 3t-unicode, vnsimli) cho ghi chú và kích thước; phần mềm giữ Arial TrueType để PDF và mọi máy hiển thị đủ
  dấu tiếng Việt. Muốn dùng SHX công ty: đổi `kieuChu[].font` trong `chuan_ban_ve.json`.
- Chưa có block ký hiệu riêng của công ty (đầu trục, cửa, ghi chú vật liệu `VT.GhiChuVatLieu`…); có thể nạp block công ty như thư viện cửa.
- Plugin AutoCAD không build được trên Linux (cần Windows Desktop SDK); phần sửa của plugin chỉ đổi cách đặt tên lớp/kiểu, cần anh build thử.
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
- Chưa tính: giằng tường BTCT, lanh tô, cầu thang (hoàn thiện, lan can), vỉa hè, rãnh, ram dốc, điện nước, chống sét; má cửa; trát cột/dầm BTCT lộ ra; sàn tầng 2 văn phòng (kết cấu).
- Ống thoát nước giả định chạy thẳng từ miệng máng xuống cốt sân + 0,5 m; chưa tính ống ngang, cút theo tuyến thực.
- Cát đắp nền: cấu tạo chỉ ghi "từng lớp 200" nên lấy 300 mm (cấu hình được qua cấu tạo nền `dày …`); kỹ sư sửa theo cao độ san nền.
- `NhaXuong.Drawing` (luồng A, từ mốc 3) build đích net48 báo lỗi `System.Index` ở `BanVe/MatCat.cs` dòng 348 (`tuong[^1]` không có trong .NET Framework 4.8), nên `dotnet build` cả solution lỗi; đích net8.0 và mọi test chạy bình thường. Luồng A sửa (thay bằng `tuong[tuong.Count - 1]`).

## Mốc 10: Dự toán tổng hợp kiểu G8 (`nhaxuong dutoan --toanbo`), hoàn thành, chờ kỹ sư dự toán soát

### Nhánh
- Gốc: `claude/project-thread-10izzh` (PR 14, bộ hồ sơ KC mốc 8). Đã gộp `claude/project-thread-5lg4wn` (PR 8: dự toán KT mốc 5, kèm công bố giá mốc 2B và định mức mốc 3B) ở commit "Tích hợp mốc 10"; xung đột ở `NhaXuong.sln`, `NhaXuong.Cli.csproj`, `Program.cs`, README, TIEN_DO đã gộp hai phía. Làm tiếp trên `claude/project-thread-nhyh2m`.

### Đã làm
- **Bóc khối lượng kết cấu từ mô hình đã thiết kế** (`BocKhoiLuongKetCau`, đọc `ketCau.daThietKe`), mỗi dòng có diễn giải kiểu G8:
  - Đất: đào hố móng thành đứng (mở rộng 300 mm, sâu từ cốt đất tự nhiên đến đáy lót), rãnh giằng móng; 90 % máy + 10 % thủ công; đắp K95 = đào − kết cấu chiếm chỗ; vận chuyển đất thừa.
  - Cọc (mẫu 2): ép trước cọc BTCT 30×30 theo chiều dài khai báo, đập đầu cọc.
  - Bê tông lót, bê tông móng (đế, sườn băng, cổ), giằng móng (chiều dài tim–tim trừ cổ móng), ván khuôn kim loại; cột, dầm khung, dầm và sàn văn phòng BTCT (mẫu 3) với ván khuôn công nghiệp.
  - Cốt thép theo **bảng thống kê thép bản vẽ KC** (nhóm Móng/Cột/Dầm/Sàn × đường kính), khớp bảng thống kê đến 0,001 t ở cả 3 mẫu.
  - Thép hình theo thống kê thép hình: sản xuất + lắp dựng cột (kèm vai, bản đế), kèo (khẩu độ theo nhịp), dầm cầu trục, ray, giằng, thanh chống, xà gồ; bu lông neo (cái); bản mã, chi tiết liên kết tạm cộng 8 % (cấu hình); sơn chống gỉ + phủ theo chu vi tiết diện (`ChuViSon`).
- **Chia phần** I. Kết cấu, II. Kiến trúc, III. Mái và bao che (cơ điện: dòng "chưa lập", mô hình chưa có dữ liệu), hạng mục đánh chữ lại trong từng phần, dòng "CỘNG PHẦN".
- **Bù giá**: `--ky-goc <kỳ> --bang-gia-goc <tệp>` lập đơn giá theo giá kỳ gốc rồi bù chênh lệch vật liệu (CLVL = Σ KL vật tư × (giá hiện hành − giá gốc)), cộng vào T. `BangGiaVatTu.Doc` lọc được theo kỳ.
- **Excel kiểu G8** thêm sheet *Tong hop theo phan* (VL/NC/M → T, C, TT, TL, G, GTGT, Gxd, tỷ trọng cho từng phần) và *Bu gia*; sheet *Tong hop* tự thêm dòng CLVL. Toàn bộ là công thức: LibreOffice tính lại 1.544 / 1.571 / 1.853 công thức, 0 lỗi. Tệp nhập G8 có dòng phần I/II/III trước hạng mục.
- Bảng tra bổ sung (ghi "mốc 10"): `AC.26212/26221/26222/26232` (ép cọc, CHƯA đối chiếu), `TT.PHADAUCOC`, `TT.RAY`; vật tư `RAY.CAUTRUC`; đơn giá nhân công 3,7/7, máy ép cọc 150 T, búa căn **giả lập**.
- Cấu hình `ketCau` trong `du_toan_kien_truc.json`: cấp đất, gầu máy, tỷ lệ đào thủ công, mở rộng hố đào, độ chặt đắp, cự ly đổ đất, cách đổ bê tông, mác lót, loại ván khuôn, tỷ lệ bản mã, sơn xà gồ hay không, đoạn đập đầu cọc.
- **Test**: `DuToanTongHopTests` 16 test (thép khớp bản vẽ ×3 mẫu, khối lượng móng/đất/ván khuôn mẫu 1 và cột/sàn mẫu 3 tính tay, cọc mẫu 2, gán mã, chia phần, bù giá, lọc kỳ, chu vi sơn, Excel đủ sheet, tệp G8, mô hình chưa thiết kế ghi "SƠ BỘ"). DuToan.MoHinh 43, DuToan 253, Structural 93, Core 181: đều đạt.

### Kết quả 3 mẫu (`mau/ket_qua/du_toan_tong_hop/`, giá GIẢ LẬP, bù giá từ kỳ gốc 2026-07)
| Mẫu | Dòng | Gán chắc / CẦN CHỌN / THIẾU MÃ | THIẾU GIÁ | KC / KT / Mái (T) | Gxd | Gxd/m² |
|---|---|---|---|---|---|---|
| 1. Thép 24 × 72, cầu trục 5T | 52 | 32 / 20 / 0 | 2 | 2,27 / 1,50 / 0,67 tỷ | 5,73 tỷ | 3,32 tr |
| 2. Thép 2 × 30 × 120, 2 cầu trục 10T | 53 | 33 / 20 / 0 | 1 | 15,12 / 4,77 / 4,17 tỷ | 30,87 tỷ | 4,29 tr |
| 3. BTCT 18 × 54 + VP 2 tầng | 65 | 47 / 18 / 0 | 0 | 1,12 / 1,50 / 0,39 tỷ | 3,85 tỷ | 3,96 tr |

**Đối chiếu** (`mau/ket_qua/du_toan_tong_hop/DOI_CHIEU.md`): dự án **không có dự toán G8 xưởng thật**, nên so với suất vốn đầu tư QĐ 425/QĐ-BXD (30/3/2026, Bảng 45 nhà sản xuất, chi phí XD 4,7–8,5 tr/m²): các mẫu thấp hơn 26–50 %, chủ yếu vì chưa có cơ điện, giá giả lập, dòng tạm tính, chưa nhân Ktg/Kkv. Khối lượng kết cấu khớp bảng thống kê bản vẽ; 9 dòng kiểm tay mẫu 1 đều khớp.

### Quyết định
1. Khối lượng thép lấy **đúng bảng thống kê bản vẽ** (cùng hàm `ThongKeCotThep`/`ThongKeThepHinh`), nên dự toán và bản vẽ không thể lệch nhau; phần không có trong mô hình (bản mã) tách dòng riêng, ghi là ước tính.
2. Nền nhà xưởng vẫn để ở phần kiến trúc như mốc 5; phần mái và bao che tách riêng (mái, vách, máng, ống).
3. Ray cầu trục, bu lông neo, đập đầu cọc chưa có mã định mức riêng: dùng mã tạm tính, đánh dấu CẦN CHỌN.
4. Giá kỳ gốc 2026-07 là bảng giả lập (giá chung × hệ số 0,95–0,98) để chạy thử bù giá.

### Hạn chế / việc còn lại
- **Cần 1 dự toán G8 thật** của xưởng tương tự để đối chiếu từng hạng mục, và thử nhập `_nhap_G8.xlsx` vào G8.
- Cần công bố giá, đơn giá nhân công, giá ca máy thật; mã AC.262xx và phần lớn mã KC CHƯA đối chiếu văn bản định mức.
- Chưa tính: cơ điện, san nền, sơn chống cháy, cọc thử/nén tĩnh, mối nối cọc, cầu thang BTCT, chi tiết liên kết thật (đang 8 %), trừ đào trùng giữa hai hố móng gần nhau.
## Mốc 9 – Luồng A: Xuất IFC4 (hoàn thành, chờ anh mở thử bằng Revit)

Nhánh gốc: `claude/project-thread-10izzh` (nhánh PR 14, commit `4e29f33`, đã có mô hình KT + KC đã thiết kế). Không gộp PR 15 (ETABS) vì IFC không phụ thuộc.
Luồng A làm chủ Core: mô hình 3D trung lập dùng chung cho IFC (luồng A) và add-in Revit (luồng B).

### Đã làm
- **Mô hình 3D trung lập** (`NhaXuong.Core/MoHinh3D`, netstandard2.0): `DungMoHinh3D.Dung(MoHinhDaDung)` → `MoHinh3D` gồm `Truc3D` (lưới trục, cả trục phụ),
  `CaoDo3D` (MONG, T1, T2…, VAI, MAI), `Thanh3D` (cột, kèo, dầm cầu trục, dầm sàn VP, giằng móng, xà gồ mái / tường, giằng, thanh chống: hai đầu trên
  đường trọng tâm, véc tơ chiều cao tiết diện, tiết diện đầu / cuối, độ lệch nách), `Tuong3D` (tim, dày, chân, đường đỉnh (S, Z), lỗ), `San3D` (đa giác, lỗ),
  `MatMai3D`, `Mong3D` (đế, cổ móng từng cột, sườn móng băng), `Coc3D`, `Cua3D`. Không tính lại gì: toạ độ, tiết diện lấy từ mô hình đã dựng nên
  khớp bản vẽ và thuyết minh. Mỗi phần tử có `Ma` duy nhất, ổn định (vd `COT/2-A`, `KEO/K-2/K-A-B-1`, `TUONG/TB-A-1/XAY`) – Revit và IFC trùng mã.
  - Kèo cắt tại mặt cột; nách vát giữ mặt trên phẳng với kèo (tiết diện dời xuống (h nách − h kèo)/2).
  - Tường bao tách **phần xây** và **phần tấm** (mép ngoài phẳng); phần tấm lên tới mặt dưới lớp mái, tường hồi theo dốc mái (điểm gãy tại nóc / máng),
    tường dọc có sênô lên tới đỉnh sênô; tường văn phòng, vách ngăn theo cao độ tầng.
  - Cửa: tường chủ là phần chứa bậu; cửa cao đi qua cả phần tấm thì mọi phần bị khoét lỗ. Sàn văn phòng có lỗ ô thang.
- **Bộ ghi IFC4** (`src/NhaXuong.Ifc`, netstandard2.0, không thư viện ngoài): `BoGhiStep` (ISO 10303-21, chuỗi tiếng Việt `\X2\…\X0\`,
  GlobalId tất định từ mã phần tử theo quy ước nén 22 ký tự của IFC), `GhiIfc`:
  - Không gian: IfcProject → IfcSite → IfcBuilding → IfcBuildingStorey; IfcGrid (UAxes 1, 2…, VAxes A, B…) trong tầng 1.
  - Lớp: IfcColumn, IfcBeam (kèo, dầm cầu trục, dầm sàn, giằng móng), IfcMember (PURLIN, BRACE, STRUT, MEMBER), IfcWall (SOLIDWALL,
    ELEMENTEDWALL cho tấm, PARTITIONING), IfcOpeningElement + IfcDoor (DOOR / GATE, ROLLINGUP, SLIDING…) / IfcWindow, IfcSlab (BASESLAB, FLOOR, ROOF trong IfcRoof),
    IfcFooting (PAD_FOOTING, PILE_CAP, STRIP_FOOTING, có cổ móng), IfcPile.
  - Hình học: khối quét theo tiết diện tham số (`IfcIShapeProfileDef`, `IfcCShapeProfileDef`, `IfcZShapeProfileDef`, `IfcLShapeProfileDef`,
    `IfcCircle(Hollow)ProfileDef`, `IfcRectangleProfileDef`); nách vát là `IfcFacetedBrep` đúng hình (thử `IfcExtrudedAreaSolidTapered` trước:
    IfcOpenShell dựng được nhưng in cảnh báo mặt; đổi sang đa diện để Revit / mọi viewer đọc chắc chắn); tường là khối quét đa giác mặt đứng;
    biểu diễn `Axis` cho thanh. Màu theo vật liệu (IfcSurfaceStyle).
  - Thuộc tính: IfcMaterial theo vật liệu (Thép CCT38, Bê tông B20, Gạch…), `Pset_*Common` (Reference = tiết diện, LoadBearing, IsExternal),
    Pset `NhaXuong_ThongTin` (Ma, KyHieu, Nhom, ViTri, VatLieu, TietDien, NguonTietDien, liên kết chân / kèo, cốt thép sàn, kích thước móng…),
    `BaseQuantities` (Length, Width, Height, NetVolume, NetWeight thép).
- **Lệnh** `nhaxuong ifc <tep.json> --xuat <ten.ifc> [--kiem-tra] [--tac-gia] [--ngay] [--quy-tac*]` (`Cli/LenhIfc.cs`): in số đối tượng theo lớp,
  cao độ, phần chưa xuất; `--kiem-tra` ghi `<ten>_KIEM-TRA-IFC.json` (giá trị kỳ vọng tính thẳng từ mô hình) và chạy `tools/kiem_tra_ifc.py`
  → `<ten>_BAO-CAO-KIEM-TRA-IFC.md`; mã thoát 3 nếu kiểm tra không đạt.
- **Kiểm tra độc lập bằng IfcOpenShell** (`tools/kiem_tra_ifc.py`, IfcOpenShell 0.9): schema IFC4 + `ifcopenshell.validate` kèm luật WHERE;
  GlobalId duy nhất; mọi phần tử trong đúng một tầng; cao độ, lưới trục đúng toạ độ; số lượng theo lớp = mô hình; từng phần tử đúng lớp,
  PredefinedType, tầng, vật liệu; **hộp bao hình học do IfcOpenShell dựng khớp hộp bao kỳ vọng ≤ 1 mm**; cột đứng trên cổ móng, đầu kèo tại mặt cột,
  cửa lấp lỗ của đúng tường chủ, nền ±0.000, mặt mái thuộc IfcRoof, xà gồ tựa mặt trên kèo. Đã thử tệp hỏng (sai PredefinedType, thiếu
  LastModifiedDate) → báo KHÔNG ĐẠT đúng mục. `tools/ve_ifc_png.py` render ảnh 3D từ IFC để soát bằng mắt.
- **Test**: 12 test mới (`IfcTests`: nén GlobalId đối chiếu ifcopenshell.guid, mã hoá chuỗi, 3 mẫu đủ phần tử so mô hình kết cấu, cột đúng tâm / cao độ /
  hướng, kèo cắt tại mặt cột + nách lệch đúng, tường hồi theo dốc mái, phần xây / tấm phẳng mép ngoài, cửa nằm trong lỗ tường chủ, sàn có lỗ thang,
  móng – cọc, tệp IFC tham chiếu đủ, GlobalId duy nhất, xuất hai lần giống hệt, sửa mô hình vẫn giữ GlobalId). Tổng 193 + 93 test đạt.

### Kết quả 3 mẫu (`mau/ket_qua_moc9/`: IFC + giá trị kỳ vọng + báo cáo kiểm tra + nhật ký + ảnh 3D; [báo cáo tổng hợp](mau/ket_qua_moc9/BAO_CAO_KIEM_TRA_IFC.md))
| Mẫu (từ `_DA-THIET-KE.json` mốc 8) | Tệp | Cột | IfcBeam | IfcMember | Tường | Cửa đi / sổ | Móng / cọc | Kiểm tra IfcOpenShell |
|---|---|---:|---:|---:|---:|---|---|---|
| 1. Thép 1 nhịp 24×72 | 835 KB | 32 | 112 | 138 | 9 | 11 / 22 | 32 / 0 | ĐẠT, lệch hộp bao ≤ 0,005 mm |
| 2. Thép 2 nhịp 2×30×120 | 3,2 MB | 78 | 340 | 374 | 6 | 12 / 44 | 75 / 552 | ĐẠT, ≤ 0,004 mm |
| 3. BTCT 18×54 + văn phòng | 729 KB | 30 | 63 | 127 | 27 | 18 / 29 | 26 / 0 | ĐẠT, ≤ 0,005 mm |

### Quyết định
1. **Mô hình 3D trung lập trong Core** thay vì cho IFC và Revit mỗi bên tự đọc `MoHinhDaDung`: hai đầu ra trùng từng phần tử (cùng `Ma`),
   add-in Revit (.NET 8) nạp thẳng Core netstandard2.0.
2. **Tự viết STEP**, không dùng thư viện IFC (xBIM, GeometryGym): Core/Ifc giữ netstandard2.0, không phụ thuộc ngoài; kiểm tra đúng sai giao cho IfcOpenShell.
3. Khung nhìn tham chiếu (ReferenceView), hình học khối quét tham số – Revit đọc được tiết diện; nách vát dùng đa diện (xem trên).
4. GlobalId tất định (MD5 của tên công trình + mã hồ sơ + mã phần tử): xuất lại sau khi sửa, Revit *Reload link* giữ được phần tử, ghi chú.
5. Cao độ "VAI CỘT", "ĐỈNH CỘT" là IfcBuildingStorey để Revit có Level tương ứng; kèo, xà gồ, mái thuộc ĐỈNH CỘT; móng, cọc, giằng móng thuộc MÓNG.

### Hạn chế đã biết
- **Chưa mở thử bằng Revit / Navisworks thật** (môi trường đám mây không có): anh mở 3 tệp mẫu (Link IFC hoặc Open IFC) để xác nhận.
- Chưa xuất: máng xối, sênô, ống thoát nước; cửa trời; cầu thang (chỉ có lỗ sàn); ray, vai cột, cầu trục; bản mã, bu lông, bản đế; cốt thép
  (chỉ ghi thuộc tính). Tôn mái là tấm phẳng dày quy ước (phần trên xà gồ, 50–150 mm), không có sóng.
- Tường bao một tấm liền mỗi đoạn (chưa chia theo bước cột / tấm panel); vai cột không dựng hình (dầm cầu trục gác đúng cao độ vai).
- Giằng `2L…` xuất như một thép góc đơn (tên giữ "2L…", khối lượng đúng theo mô hình).

## Mốc 9 – Luồng B: Add-in Revit (`NhaXuong.Revit`)

### Đã làm
- **`src/NhaXuong.Revit.KeHoach`** (netstandard2.0, không phụ thuộc Revit, kiểm thử được trên đám mây): `LapKeHoach` đọc `MoHinh3D`
  của luồng A (cùng nguồn với IFC) → `KeHoachRevit`: Level, trục, loại (family type + kích thước), cột, thanh (kèo, dầm cầu trục, xà gồ,
  giằng, thanh chống, giằng móng, dầm sàn VP), móng + cổ móng, cọc, tường (phần xây / phần tấm, biên mặt đứng cho tường hồi theo dốc mái),
  cửa (gắn tường chủ) và lỗ mở, sàn (có lỗ thang), mái. `KiemTraKeHoach` tự kiểm tra trước khi dựng: trục, level, loại, mã không trùng,
  **mọi phần tử của mô hình 3D (IFC) đều có trong kế hoạch theo mã**, đầu kèo tựa mặt cột, cột có móng, tường bao không vượt mái,
  cửa nằm trong tường chủ, mái phủ kín và đúng độ dốc. `TuyChonKeHoach` bật / tắt từng nhóm. `LuuKeHoach` ghi / đọc JSON kế hoạch.
- **Chọn family** (`CauHinhFamily`, `CauHinh/nhaxuong_revit.json` nhúng sẵn, thay được bằng tệp cạnh dll hoặc `%APPDATA%\NhaXuong`):
  family công ty trước → thư viện Revit 2026 metric (`M_W-Wide Flange-Column`, `M_Concrete-Rectangular-Column`, `M_Footing-Rectangular`…)
  → family đã nạp cùng category có đủ tham số → DirectShape đúng tiết diện (cửa: lỗ mở). Ánh xạ tên tham số theo từng family.
- **`src/NhaXuong.Revit`** (net8.0-windows, Revit 2026 API qua NuGet Nice3point – build được không cần cài Revit): tab ribbon "Nhà xưởng",
  lệnh *Dựng mô hình* (chọn JSON mô hình hoặc JSON kế hoạch, hộp thoại tuỳ chọn) và *Xoá phần tử NX*. Dựng bằng phần tử thật: `Level` + mặt bằng,
  `Grid`, cột / dầm / giằng / móng là `FamilyInstance` kết cấu (căn mặt trên kèo, góc xoay tiết diện xà gồ), `Wall` hệ thống (tường hồi
  theo biên mặt đứng, không nối đầu, mặt ngoài quay ra ngoài), cửa gắn tường chủ, `Floor`, mái `FootPrintRoof` theo độ dốc.
  Mỗi phần tử ghi `Mark` = mã và `Comments` = `NX:<mã>` để dựng lại / xoá đúng phần đã dựng. Mỗi pha một transaction trong
  TransactionGroup, cảnh báo được nuốt và ghi nhật ký `<ten>_REVIT_NHAT_KY.txt`; kế hoạch ghi `<ten>_KE-HOACH-REVIT.json` cạnh tệp vào.
- **Hướng dẫn** build / cài / dùng / cấu hình family / danh sách thử trên máy: `src/NhaXuong.Revit/HUONG_DAN.md`.
- Solution riêng `NhaXuong.Revit.sln` (không sửa `NhaXuong.sln`, không sửa Core). **Test**: `tests/NhaXuong.Revit.Tests` 67 test đạt
  (tự kiểm tra đạt cả 3 mẫu thô và đã thiết kế, mã trùng IFC, cao độ trùng IfcBuildingStorey, kèo / xà gồ / móng / tường / cửa / mái, cấu hình family,
  đường bao tiết diện). Add-in build 0 cảnh báo, 0 lỗi.

### Kết quả 3 mẫu (`mau/ket_qua_moc9/revit/`: JSON kế hoạch + [báo cáo](mau/ket_qua_moc9/revit/BAO_CAO_KE_HOACH_REVIT.md))
| Mẫu (`_DA-THIET-KE.json` mốc 8) | Level | Trục | Loại | Cột (+cổ móng, cọc) | Thanh | Móng | Tường | Cửa / lỗ | Sàn | Mái | Khớp IFC theo mã | Tự kiểm tra |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|---:|---|---|
| 1. Thép 1 nhịp 24×72 | 4 | 15 | 22 | 64 | 226 | 32 | 9 | 33 / 10 | 1 | 2 | 335/335 | ĐẠT |
| 2. Thép 2 nhịp 2×30×120 | 4 | 24 | 25 | 708 (552 cọc) | 634 | 75 | 6 | 56 / 8 | 1 | 4 | 1406/1406 | ĐẠT |
| 3. BTCT 18×54 + văn phòng | 4 | 14 | 28 | 56 | 172 | 26 | 27 | 47 / 24 | 2 | 2 | 306/306 | ĐẠT |

### Quyết định
1. **Tách lập kế hoạch / dựng**: mọi tính toán hình học nằm ở KeHoach (netstandard2.0, có test); lớp Revit chỉ gọi API theo kế hoạch.
2. **Đọc `MoHinh3D` của luồng A** thay vì tự đọc `MoHinhDaDung`: phần tử Revit và IFC trùng mã, trùng vị trí.
3. Tham chiếu Revit API bằng NuGet Nice3point (ExcludeAssets runtime) để build trên máy không cài Revit; WinForms qua FrameworkReference.
4. Kèo có nách: dùng tiết diện lớn hơn, đường định vị mặt trên (nách ghi chú, chưa dựng hình vát). Tôn mái / tường tấm: tường, mái hệ thống
   dày tối thiểu 1 mm giữ mặt ngoài.
5. Thiếu family → DirectShape đúng tiết diện (vẫn có mã, category), không bỏ phần tử.

### Hạn chế đã biết
- **Chưa chạy trong Revit thật** (đám mây không có Revit): anh build và thử theo danh sách trong `HUONG_DAN.md`; cần xác nhận chiều xoay
  tiết diện xà gồ, hướng lật cửa, tên tệp family thư viện Revit 2026 trên máy.
- Chưa dựng: nách vát, cầu thang (chỉ lỗ sàn), cửa trời, máng xối / sênô, ống thoát nước, bản mã, bu lông, cốt thép.
## Mốc 8 – Luồng B: Xuất ETABS `.e2k` (hoàn thành, chờ người dùng mở thử trong ETABS và kỹ sư kiểm tra)

Nhánh gốc: `claude/project-thread-10izzh` (nhánh tích hợp của luồng A, gồm cả commit `4e29f33`); luồng B đẩy lên `claude/project-thread-i7q9hg`.

### Đã làm
- **Lệnh** `nhaxuong etabs <tep.json> --xuat <ten.e2k> [--pham-vi khong-gian|khung-phang] [--khung-phang] [--ngay dd/MM/yyyy]`
  (`Cli/LenhEtabs.cs`): ghi `.e2k` + `<ten>_KY-VONG.json` (giá trị kỳ vọng) + `<ten>_BANG-TEN.csv` (phần tử sơ đồ ↔ tên thanh ETABS);
  `--khung-phang` ghi thêm bản khung phẳng `<ten>_KHUNG-PHANG.e2k`. Tự đọc lại tệp vừa ghi để kiểm tra cấu trúc; mã thoát 3 khi có lỗi.
- **Mô hình ETABS** (`Structural/Etabs/`): `DungMoHinhEtabs` dựng từ đúng `SoDoTinh` của bộ giải mốc 6 (mọi khung ngang, cùng tiết diện,
  khớp, tải) – nên số liệu trong ETABS và phần mềm cùng một sơ đồ. Bản **không gian** thêm dầm cầu trục, xà gồ mái, xà gồ tường (dọc nhà
  và tường hồi), thanh chống, giằng mái, giằng cột, dầm dọc văn phòng (tiết diện lấy từ `ketCau`, khớp hai đầu, gắn vào nút/thanh gần nhất,
  thanh khung tự chia tại điểm gắn). Bản **khung phẳng** khóa UX, RY, RZ từng nút = sơ đồ 2D của mốc 6.
- **Ghi tệp** (`GhiE2k`): lưới trục, tầng theo cao độ nút (gộp 0,1 mm, toạ độ giữ chính xác), vật liệu CCT38 / bê tông tra theo E,
  tiết diện I (đoạn vát chia nhiều I), C, ống, thép góc / đôi góc, chữ nhật BTCT; gối; giải phóng liên kết; tải phân bố đều / hình thang theo
  phương tổng thể, tải nút; load pattern + load case theo trường hợp tải (giá trị tiêu chuẩn, `SELFWEIGHT 0` vì TT1 đã gồm bản thân);
  toàn bộ tổ hợp mốc 6 + bao `BAO-TTGH1`, `BAO-TTGH2`. Tệp chỉ dùng ASCII, giả thiết ghi thành chú thích `$` đầu tệp.
- **Kiểm tra cấu trúc** (`KiemTraE2k`, bộ đọc riêng): mục bắt buộc, tham chiếu, tầng, trùng lặp, ký tự, dựng lại toạ độ, tổng tải từng pattern.
- **Kiểm chứng chéo** (`tools/kiem_chung_e2k.py`): đọc chính tệp `.e2k`, giải bằng **PyNite** (độc lập), so với KY-VONG (nội lực đầu thanh,
  chuyển vị, phản lực, cân bằng); `--thiet-ke` so nội lực đã dùng thiết kế mốc 7 (thép: KIEM-CHUNG-THEP.json; BTCT: TIET-DIEN-BTCT.xlsx);
  `--mo-hinh` so tiết diện đã chọn; `--bang-etabs` in bảng giá trị khung điển hình để so tay trong ETABS; `--bao-cao` ghi Markdown.
- Kiểm thử: thêm 13 test `EtabsTests` (cấu trúc + đọc lại + toạ độ 3 mẫu × 2 phạm vi, tổng tải tệp = tổng tải sơ đồ, cấu kiện phụ khớp và
  đúng tiết diện, số xà gồ, gối/ANG/khớp cột hồi bản phẳng, BTCT B20 + khớp đỉnh cột, KY-VONG nhất quán, tên ASCII, gộp tầng, chuỗi TRAPF). Tổng 181 + 106 test đạt.

### Kết quả 3 mẫu (`mau/ket_qua_moc8/etabs/`: .e2k không gian + khung phẳng, KY-VONG.json, BANG-TEN.csv, nhật ký, `BAO_CAO_KIEM_CHUNG_ETABS.md`)
Đầu vào: `mau/ket_qua_moc8/<mẫu>_KC_A1_DA-THIET-KE.json` (tiết diện đã tính của luồng A).

| Mẫu | Không gian | Khung phẳng | PyNite khung phẳng (sai số tương đối lớn nhất) | Nội lực thiết kế mốc 7 | Tiết diện |
|---|---|---|---|---|---|
| 1 – thép 24×72 | 1318 thanh, 36 tầng, 594 tổ hợp | 374 thanh | ≤ 8e-9, ĐẠT | 430 bộ, ≤ 4,4e-5, ĐẠT | ĐẠT |
| 2 – thép 2×30×120 | 4320 thanh, 55 tầng, 8142 tổ hợp | 1340 thanh | ≤ 3e-8, ĐẠT | 874 bộ, ≤ 4,7e-5, ĐẠT | ĐẠT |
| 3 – BTCT 18×54 + VP | 892 thanh, 29 tầng, 192 tổ hợp | 211 thanh | ≤ 1e-8, ĐẠT | 3 bộ, lệch ≤ 0,45 (làm tròn bảng), ĐẠT | ĐẠT |

Bản không gian: ổn định, cân bằng ≤ 6e-8; khung điển hình trùng sơ đồ phẳng (lệch 0,0 %); khung đầu hồi / cạnh khe nhiệt lệch lớn hơn
do làm việc không gian (xà gồ tường hồi, giằng mái nối khung; tải cầu trục đặt mọi khung) – đã ghi trong báo cáo.

### Quyết định
- Hai bản: **khung phẳng** để đối chiếu đúng số liệu phần mềm, **không gian** để xem tổng thể; cả hai cùng một sơ đồ tải.
- Tải ghi giá trị tiêu chuẩn theo trường hợp, hệ số nằm trong tổ hợp (giống mốc 4/6), để kỹ sư sửa tổ hợp trong ETABS dễ dàng.
- Mỗi cao độ nút là một "tầng" ETABS – đơn giản, chính xác hình học; không dùng kết quả theo tầng.
- Giá trị kỳ vọng lấy từ chính bộ giải mốc 6 và được kiểm lại bằng bộ giải độc lập, không tự đặt.

### Hạn chế đã biết
- **Chưa mở thử trong ETABS thật** (đám mây không có ETABS, không lấy được tệp mẫu chính thức): cú pháp viết theo tài liệu; ít chắc nhất là
  `Double Angle` (DIS), `Channel` không mép, dòng phiên bản. Người dùng mở thử và gửi lại thông báo lỗi (nếu có).
- Không xuất: thanh chống xà gồ, sàn/tấm, móng, giằng "chỉ chịu kéo", động đất. Tải cầu trục đặt đồng thời mọi khung như sơ đồ phẳng.
- Tệp mẫu 2 lớn (7,7 MB, 8142 tổ hợp) – ETABS nhập có thể chậm.

## Mốc 11 – Kết nối ETABS API hai chiều (mã xong, chờ chạy trên ETABS thật)

Nhánh gốc: `claude/project-thread-i7q9hg` (PR 15 – xuất `.e2k`, nền PR 14). **Không gộp PR 18** (dự toán): không liên quan tới kết cấu/ETABS,
và so với nhánh gốc này PR 18 xoá nhiều tệp – gộp sẽ gây xung đột không cần thiết.

### Đã làm
- **Lớp giao tiếp tách biệt** `NhaXuong.Structural/Etabs/Api/`: `IEtabsApi` (hàm nghiệp vụ tiếng Việt, không phụ thuộc ETABS) và
  `OApiPhanChieu` (cài đặt bằng CSI OAPI qua phản chiếu: nạp `ETABSv1.dll` theo đường dẫn lúc chạy, gọi hàm theo **tên tham số**, có tên hàm
  thay thế, đổi số → enum, cảnh báo khi hàm tuỳ chọn không có). Không biên dịch phụ thuộc ETABS → đổi phiên bản chỉ cần sửa
  `CauHinh/etabs.json` (đường dẫn DLL/EXE, ProgID, tiêu chuẩn thiết kế, ngưỡng so sánh) hoặc `--cau-hinh-etabs`.
- **Dựng mô hình qua API** (`DayMoHinhEtabs`, không qua `.e2k`): tầng theo cao độ nút, vật liệu, tiết diện I/hộp/chữ nhật BTCT + khai báo cốt
  thép, nút, thanh, gối, khớp, góc xoay, trường hợp tải, tải phân bố/hình thang/tập trung, tổ hợp + bao `BAO-TTGH1/2`; phát hiện ETABS đảo đầu
  I–J của cột và đổi khớp/tải tương ứng; tuỳ chọn bỏ biến dạng trượt (As×1000) cho trùng sơ đồ phần mềm.
- **Chạy phân tích, đọc kết quả**: nội lực đầu thanh, chuyển vị nút, phản lực; thiết kế thép (AISC/EC3 theo cấu hình – ETABS không có TCVN
  5575) với danh sách **tự chọn** từ thư viện I của phần mềm và lặp phân tích–thiết kế; thiết kế BTCT (thép yêu cầu As).
- **So sánh và đồng bộ** (`SoSanhEtabs`, `DongBoTietDien`): nội lực/chuyển vị/phản lực theo khung phẳng của phần mềm, mức TRÙNG / CHÊNH /
  LỆCH NHIỀU; tiết diện ETABS chọn so với tiết diện phần mềm theo nhóm (cột biên, cột giữa, kèo…), tỉ số ETABS so hệ số TCVN, As BTCT;
  đánh dấu cấu kiện lệch nhiều; `--cap-nhat` ghi `_ETABS-CAP-NHAT.json` (tiết diện theo ETABS, nách giữ tỉ lệ, đặt lại cờ đã thiết kế).
  Nhóm không có đủ tải trong mô hình (cột hồi, dầm cầu trục, xà gồ) chỉ để THAM KHẢO.
- **Lệnh** `nhaxuong etabs-run <file.json>` (mở/gắn ETABS, dựng, chạy, lấy kết quả, báo cáo `_ETABS-BAO-CAO.md`, CSV nội lực / đồng bộ /
  thanh lệch, JSON kết quả). Mã thoát 0 đạt, 3 có lệch nhiều, 4 lỗi ETABS.
- **Bộ giả lập** `src/NhaXuong.EtabsGiaLap` (biên dịch thành `ETABSv1.dll`, cùng tên lớp/hàm/tham số): có bộ giải khung không gian riêng để
  kiểm thử toàn chuỗi trên đám mây (`--gia-lap`).
- **Bàn giao**: `HUONG_DAN_ETABS_API.md` (cài đặt, cấu hình phiên bản, quy trình chạy thử B0–B2, lỗi thường gặp),
  `tools/chay_thu_etabs.ps1` (chạy thử một lệnh, gom nhật ký), `mau/ket_qua_moc11/BAO_CAO_CHAY_THU_ETABS.md`.
- Kiểm thử: thêm 13 test `EtabsApiTests` (cấu hình, nối kết, gán tham số theo tên, khung phẳng trùng < 1e-6, khung không gian, đảo cột có
  lời giải tay, tự chọn – đồng bộ – cập nhật JSON, BTCT, báo cáo). Tổng 181 + 119 test đạt.

### Kết quả với bộ giả lập (`mau/ket_qua_moc11/gia_lap/`)
| Mẫu | Khung phẳng (sai số lớn nhất) | Không gian – khung điển hình | Thời gian |
|---|---|---|---|
| 1 – thép 24×72 | 2,8e-10 – TRÙNG | 6,2e-9 – TRÙNG | 7 s |
| 2 – thép 2×30×120 | – | 9,4e-8 – TRÙNG | 25 s |
| 3 – BTCT 18×54 + VP | 9,4e-8 – TRÙNG | 5,7e-8 – TRÙNG | 3 s |

### Quyết định
- Gọi OAPI qua phản chiếu thay vì tham chiếu biên dịch: không cần ETABS để build, một mã chạy nhiều phiên bản, lỗi chữ ký báo rõ tên hàm.
- Chỉ hỗ trợ ETABS 22 trở lên (`ETABSv1.dll` .NET Standard 2.0 dùng được từ .NET 8); ETABS ≤ 21 chỉ có COM (.NET Framework) – ghi trong hướng dẫn.
- Tự chọn tiết diện ETABS chỉ cho nhóm có đủ tải trong mô hình (mặc định cột biên, cột giữa, kèo).

### Hạn chế đã biết
- **Chưa chạy trên ETABS thật** (đám mây không có ETABS): tên hàm/tham số viết theo tài liệu CSI OAPI; chênh lệch phiên bản sẽ hiện rõ trong
  nhật ký. Người dùng chạy `tools\chay_thu_etabs.ps1` và gửi lại thư mục kết quả.
- Không dựng lưới trục (cần DatabaseTables), sàn/tấm, móng, động đất. ETABS không có TCVN 5575 nên tỉ số thép chỉ để đối chiếu.


## Kiểm thử toàn quy trình trên 5 mẫu (hoàn thành, chờ anh quyết 2 mục mở)

Nhánh `claude/project-thread-zemtxz` = PR 23 + gộp tạm PR 2, 4, 8, 18 (dự toán), 15, 19 (ETABS), 16, 17 (IFC, Revit).
Chạy `tools/kiem_thu_toan_quy_trinh.py` trên 5 mẫu (thép không cầu trục, thép 30 m cầu trục 10 T, thép 2 nhịp + VP 3 tầng, BTCT cầu trục,
nhập bằng chữ): 15 bước mỗi mẫu từ nhập tới kế hoạch Revit + đối chiếu chéo đầu ra. Lần cuối 74/75 bước đạt; 10 lỗi đã sửa
(nghiêm trọng nhất: tiết diện đã tính làm cầu trục chạm dầm mái mà vẫn báo ĐẠT → nay tự hạ ray / tăng λ và thiết kế lại).
Lệnh mới `nhaxuong revit`. 712/712 test đạt. Chi tiết, mục còn mở: [mau/ket_qua_kiem_thu/BAO_CAO_KIEM_THU.md](mau/ket_qua_kiem_thu/BAO_CAO_KIEM_THU.md).

## Xưởng nhiều tầng + lối lên cao (hoàn thành, chờ anh duyệt)

### Đã làm
- Khai báo `khoiNha.nhieuTang` (schema 1.5): số tầng, chiều cao tầng, hoạt tải/tĩnh tải sàn, loại sàn, dầm phụ, liên kết dầm–cột; `loiLenCao`: dốc xe (mặt, đến tầng, làn, độ dốc, sân đỗ, hoạt tải), số thang thoát nạn, vế thang, hạng nguy hiểm cháy, thang máy hàng. Nhập nhanh: "xưởng 3 tầng … cao tầng 6m tải sàn 5 có dốc xe"; mẫu thư viện `T3x24-7.5-19-3T`; tệp mẫu `mau/mau4_thep_3tang_70x180.json`.
- Kiến trúc: sàn tầng có lỗ buồng thang; dốc xe BTCT ngoài nhà dọc trục biên (QCVN 13:2018: làn ≥ 3,5 m, dốc thiết kế 10 %, tự tăng tới 15 % kèm cảnh báo khi nhà ngắn), sân đỗ + cửa cuốn mỗi tầng; buồng thang bộ kín (QCVN 06:2022) số lượng theo khoảng cách thoát nạn F5, không đặt sau cửa xe.
- Kết cấu: dầm sàn chính/phụ, tải sàn (HT_SX), khung nhiều tầng chân ngàm, tự chọn tiết diện cột lớn, giằng phân tải theo tầng; khung BTCT đỡ dốc. Mẫu 70 × 180 m: mọi cấu kiện Đạt.
- Bản vẽ: MB kiến trúc từng tầng (KT-02.t), mặt đứng/mặt cắt có sàn và dốc xe, sơ đồ khung có sàn, KC-MB-SAN (mặt bằng kết cấu sàn tầng), chi tiết thang thoát nạn nhiều tầng (bảng bậc 3 cột).
- ETABS, IFC (IfcSlab/IfcBeam sàn, bản dốc), Revit, dự toán (thép dầm sàn, bê tông sàn + dốc) khớp khối lượng; rà soát TN-01/TN-06 cho từng tầng trên.

### Hạn chế đã biết
- Dầm phụ sàn chưa xuất riêng sang ETABS (tải sàn quy về dầm chính).
- Hoạt tải sàn mặc định 5 kN/m² là giá trị cấu hình; phải thay bằng tải dây chuyền thực.

## Chiều cao tường theo loại (hoàn thành, chờ anh duyệt)

### Đã làm
- Trang nhập "Tường": một ô chiều cao cho mỗi loại, `kienTruc.chieuCaoTuong`: tường bao (phần xây, trên là tôn tới mái), tường ngăn xưởng, tường ngăn văn phòng, tường chắn mái văn phòng, buồng thang, tường thấp, lan can, tường thu hồi. Trống = tự tính (tới đáy sàn trên, tới mái). Tường nào nhập `cao` riêng thì lấy số riêng.
- `vachNgan[].loai`: vách ngăn, tường thấp, lan can, thu hồi. Tường vẽ thêm trong CAD lấy chiều cao theo loại.
- Một số liệu dùng chung cho mặt đứng, mặt cắt, ghi chú mặt bằng, khối lượng xây và tường trong tệp IFC (có thuộc tính `ChieuCaoTuong`). Tường cao hơn mái được cắt theo dốc mái.
- Tên công trình mặc định ("Nhà xưởng rộng × dài m") tự đổi khi đổi kích thước nhà; tên tự gõ giữ nguyên.

### Thay đổi so với trước
- Vách ngăn ở tầng trên đặt từ sàn tầng đó (trước đây khi không có khối văn phòng thì mô hình 3D đặt từ nền).
- Tường ngăn văn phòng cao tới đáy sàn trên (trừ bản 120), không còn xuyên sàn.

### Hạn chế đã biết
- Chưa mở thử trong AutoCAD và chưa nhập thử tệp IFC vào SketchUp.
- Phương án đã lưu từ trước với tên lệch kích thước giữ nguyên tên trong tệp, vì không phân biệt được với tên tự gõ.

## Nóc gió theo bản mẫu (24/12/2026)

- Loại mới `NocGio` (mặc định của `kienTruc.mai.cuaTroi.loai`) theo bản vẽ mẫu "KC NHA XUONG, mặt cắt khung K3": trụ và kèo nóc chữ I vuông góc / song song mái chính,
  mặt trên kèo nóc cao hơn mặt trên kèo chính 1330, họng 2400, mái nóc rộng 3900, đoạn treo 600, xà gồ C180 đỡ tôn diềm và tôn chân so le.
- Hình lấy ở một chỗ (`Core/QuyTac/HinhNocGio.cs`), dùng cho mặt cắt, mặt đứng, tờ sơ đồ khung KC và SketchUp.
- Trang gọn có ô "Nóc gió trên đỉnh mái: Có / Không". Mẫu trong thư viện và nhà dựng nhanh mặc định có; tệp cũ giữ nguyên lựa chọn đã lưu.
  Tệp cũ chỉ ghi `khoiNha.cuaTroi: true` (không ghi loại) nay ra nóc gió; muốn lá chớp như trước thì chọn loại `CuaTroi`.
- Nóc gió dừng cách trục đầu hồi 1500 mỗi đầu (`nocGioCachDauHoi` trong `kien_truc.json`, sửa từng nhà ở ô "Nóc gió cách đầu hồi", 0 = chạy sát đầu hồi). Đầu nào khai trục thì theo trục. Tệp cũ mở lại cũng theo mặc định này.
  Đầu nóc gió không trùng kèo thì có khung đầu đứng trên hai dầm phụ H150x150x7x10 (gió mạnh hoặc bước khung trên 7,5 m: H200x200x8x12) gác giữa hai kèo, chi tiết 14, có kiểm tra bền.
  Khi giải khung ngang, cả hai kèo đỡ dầm phụ đều tính nóc gió trên trọn dải tải của mình.
- Tải trọng và sơ đồ tính dùng đúng vị trí trụ; dự toán tính tôn mái nóc, diềm, tôn chân.
- Thép: bản mẫu vẽ I160 nhưng cỡ này ít bán sẵn, dùng I150x75x5x7; gió mạnh hoặc bước khung lớn tự lên H148x100x6x9 (`ThepNocGio.Chon`). Xà gồ C180 đỡ tôn: cánh 50 / 65 / 75, dày 2 / 2,5 / 3 theo gió và nhịp. Nhà khung BTCT có nóc gió: xà gồ mái cũng được chọn theo tải như nhà khung thép.
- Kiểm tra bền theo tải công trình (`ThietKeNocGio.cs`): trụ, kèo nóc, đoạn treo, bu lông, bản thép, đường hàn, góc trụ, xà gồ, giằng dọc; ghi vào thuyết minh thép hoặc BTCT, không đủ thì báo KHÔNG ĐẠT.
- Giằng dọc: giằng chéo Φ16 ở cả hai hàng trụ, khoang đầu, khoang cuối, cách nhau không quá 48 m.
- Giả thiết: chân trụ khớp; hệ số gió của nóc gió lấy trong `tai_trong.json` (tiêu chuẩn không có dạng này); bản thép chịu uốn tính theo EN 1993-1-8; bu lông 4.6 theo TCVN 5575:2012; bê tông quanh bu lông hoá chất chỉ ước lượng.
- Hạn chế: gió mạnh kèm bước khung lớn (ví dụ vùng III, bước 9 m) thì xà gồ mái và xà gồ nóc gió không đạt, phần mềm báo rõ.
- Tờ `KC-CT-NOC-GIO`: khung nóc gió, chi tiết 9 (chân trụ), 10 (đỉnh kèo nóc), 11 (xà gồ đỡ tôn), 12 (góc trụ – kèo nóc), 13 (giằng dọc), bảng thép một khung. Nguồn số liệu: `NocGioKc.cs`.
- Thép nóc gió (thanh, bản, xà gồ, bu lông) vào bảng thống kê KC và dự toán; bu lông không tách dòng riêng trong dự toán.
- IFC và kế hoạch Revit có khung, xà gồ, tôn nóc gió (mã `NOCGIO/…`); mặt mái chính khoét họng. Kế hoạch Revit mới tự kiểm tra trên máy, chưa dựng thử trong Revit.

## Cầu trục theo bản mẫu (24/12/2026)

- Mặt cắt ngang vẽ cầu trục theo khối "DAM CAU TRUC" của tệp mẫu 241206_TSL.NX2.dxf: dầm chính, hai đầu dầm, xe con, pa lăng, cáp, móc, tay bấm, ray. Số liệu nét ở `HinhCauTruc.Mau.cs`, co giãn ở `HinhCauTruc.cs`.
- Kích thước lấy từ mô hình: cả cụm theo Hk, dầm kéo theo Lk, mép ngoài đúng B1. Móc cách sàn ít nhất 2,0 m, tay bấm 1,0 m (mặc định của phần mềm).
- Mặt cắt dọc vẽ cầu trục nhìn đầu theo mẫu (hai dầm, xe con, móc), đặt giữa khoang; bánh xe là phần thêm, mẫu không có.
- Mỗi cỡ cầu trục là một khối `NX_CAUTRUC_…`, sửa một lần trong CAD là đổi mọi chỗ.

## Nút "Xuất khối lượng" – khối lượng + dự toán G8 (25/12/2026, chờ anh duyệt)

Gốc: nhánh PR 46 (`claude/project-thread-7a69is`, gồm bản 0.17.2 và trang trí mặt tiền). Làm trên `claude/project-thread-nhyh2m`.

- **Nút "Xuất khối lượng…"** trên hộp thoại (cạnh "Xuất SketchUp…"), ô **Bảng giá (.csv)** ở chế độ đầy đủ. Ghi Excel dự toán G8 +
  tệp nhập G8 + danh sách cần chọn mã + báo cáo; lệnh `dutoan` và nút dùng chung `XuatDuToanMoHinh`.
- **Sheet "Dien giai khoi luong"** trong Excel: dòng công việc = tổng diễn giải (công thức), hệ số đổi đơn vị định mức; sheet dự toán
  chi tiết lấy khối lượng từ đây (không lặp dòng diễn giải nữa).
- **Kết cấu sơ bộ**: mô hình chưa thiết kế vẫn bóc đủ (đào đắp, móng, giằng, cột, kèo, xà gồ, giằng, sàn tầng, dốc xe, sơn), có cảnh báo.
  Cốt thép sàn xưởng tầng, dốc xe, cầu thang theo hàm lượng (100 / 160 / 180 / 110 kg/m³, cấu hình được).
- **Bóc thêm (kiến trúc)**: cầu thang BTCT (bê tông bản theo mặt dốc + bậc + chiếu nghỉ, ván khuôn, cốt thép – phần kết cấu; lát đá bậc,
  trát mặt dưới, lan can theo đường lan can của mô hình, đoạn trên vế nhân hệ số dốc), cầu thang thép (limông + bậc thép tấm, sơ bộ),
  tam cấp (xây bậc, lát đá), thiết bị vệ sinh (xí, tiểu, lavabo, chậu, phễu thu sàn – đếm theo mặt bằng), bàn đá lavabo, vách compact
  (vách + cửa buồng), **trang trí mặt tiền PR 46** (khung cổng alu mặt viền + mặt nhô, nền tối lòng khung, dải ốp, vạch màu, lam nhôm, logo –
  lấy từ chính hình `MatTien` của bản vẽ). Tường chắn mái đã có từ trước.
- Bảng tra thêm 11 mã **tạm tính** (TT.LAT.BAC, TT.LANCAN, TT.XAY.BAC, TT.TBVS.XI/TIEU/LAVABO/CHAU, TT.BANDA, TT.VACH.COMPACT, TT.LAM.NHOM,
  TT.LOGO) và vật tư tương ứng; hao phí ước tính, giá mẫu trong `mau/du_toan_moc10/bao_gia_bo_sung_gia_lap.csv` là **giả lập**.
- Test: DuToan.MoHinh 48 (thêm 5: xuất không bảng giá, sheet diễn giải, thiết bị vệ sinh, cầu thang tính tay, hàm lượng sàn tầng),
  DuToan 253, Core/Drawing 551: đều đạt. Excel 3 mẫu tính lại bằng LibreOffice: 1.682 / 2.308 / 2.454 công thức, 0 lỗi.
- Chưa: chưa chạy thử nút trên AutoCAD thật (ClosedXML/OpenXml lần đầu vào gói plugin); phần cơ điện; dầm chiếu nghỉ, limông BTCT tách riêng.
## Add-in Revit: giữ nguyên thuộc tính, thêm thang, lan can, WC, phòng (trên bản 0.17.2)

Yêu cầu: chuyển sang Revit mà giữ nguyên thuộc tính, không đi qua IFC.

### Đã làm
- **Thuộc tính `NX_…`**: kế hoạch có bảng thuộc tính cho từng phần tử (`KeHoachRevit.ThuocTinh`, mã → tham số → giá trị): mã, mã gốc, nhóm, loại,
  tên, ký hiệu, tầng, vị trí, vật liệu, chịu lực, bên ngoài, tiết diện, chiều dài, nguồn tiết diện và **mọi thuộc tính của mô hình 3D**
  (liên kết chân, liên kết kèo, cao độ mặt ray, chiều cao tường theo loại, kích thước móng, cốt thép sàn, các lớp mái / nền, hoạt tải…), cửa có
  mã cửa, kích thước, cao độ bậu, số cánh, bản lề, tường chủ. Add-in (`ThamSoChiaSe.cs`) tạo tham số chia sẻ nhóm "NhaXuong" (GUID cố định theo tên,
  trả lại tệp tham số chia sẻ của người dùng), gắn vào 13 category, ghi giá trị lên đúng phần tử; Project Information nhận tên công trình,
  địa điểm, chủ đầu tư, mã hồ sơ, hạng mục.
- **Cầu thang**: `Stairs` thật (StairsEditScope + StairsRun thẳng theo tim vế, đúng số bậc / h / b / bề rộng vế, chiếu nghỉ tự động, loại thang riêng);
  thang xoắn hoặc khi Revit từ chối thì DirectShape category Stairs. **Lan can**: dọc vế gắn vào thang, mép lỗ sàn là lan can phẳng theo đường mặt bằng.
- **Vệ sinh**: xí, tiểu, lavabo là family Plumbing Fixtures (nhóm cấu hình mới `XiBet`, `TieuNam`, `Lavabo`), thiếu / gắn tường thì hình khối đúng cỡ;
  phễu thu, chậu giặt, cửa buồng compact là hình khối; vách compact là tường hệ thống `NX Compact 12` (cao 1900, hở chân 150).
- **Phòng**: Room tại tâm mỗi phòng, tên + số phòng; diện tích thiết kế ở `NX_DienTichThietKe`.
- Nóc gió (khung, xà gồ, mái nóc, mái chính chừa họng), tường chắn mái, chiều cao tường theo loại đã theo mô hình 3D chung với IFC từ các bản trước.
- Hộp thoại thêm ô: cầu thang, lan can, vệ sinh, phòng, ghi thuộc tính. Tự kiểm tra thêm: vế thang khớp số bậc / chiều dài / cao độ, đủ thiết bị và vách WC,
  mọi phần tử có bảng thuộc tính; kiểm tra đỉnh tường bao chỉ so với mái xưởng trong phạm vi nền xưởng (văn phòng ngoài xưởng có mái riêng).
- Test: 108 (thêm 39), chạy trên 7 mẫu kể cả xưởng nhiều tầng và văn phòng ngoài; add-in build 0 lỗi với Revit 2026 API.

### Kết quả 3 mẫu đã thiết kế (`mau/ket_qua_moc9/revit/BAO_CAO_KE_HOACH_REVIT.md`, có bảng thuộc tính mẫu của một cột, một cửa, một tường)
| Mẫu | Cầu thang (vế / lan can) | Thiết bị WC | Vách WC | Phòng | Phần tử có thuộc tính | Số tham số NX_ |
|---|---|---:|---:|---:|---:|---:|
| 1. Thép 1 nhịp 24×72 | 1 (2 / 3) | 0 | 0 | 0 | 391 | 39 |
| 2. Thép 2 nhịp 2×30×120 | 2 (3 / 4) | 0 | 0 | 0 | 1562 | 41 |
| 3. BTCT 18×54 + văn phòng | 2 (4 / 4) | 34 | 30 | 14 | 426 | 42 |

### Hạn chế
- Chưa chạy trong Revit thật: cần thử theo mục 6 của `src/NhaXuong.Revit/HUONG_DAN.md` (thang, lan can, WC, tham số NX_ là phần mới).
- Lan can dọc vế do Revit tự đặt hai bên vế (không theo từng đường lan can của bản vẽ); tên tệp family thiết bị vệ sinh thư viện Revit là dự đoán,
  khai báo family công ty trong `nhaxuong_revit.json` nếu không thấy family.
- Tham số `NX_…` là dạng chữ (giữ nguyên cách ghi của mô hình, kèm đơn vị); số đo dạng số vẫn nằm ở tham số kích thước của family.

### Sửa sau lần thử Revit 2026 thật (mẫu 3, template Metric Multi-discipline)
- Nền, sàn văn phòng lỗi "wrong EndCap condition": loại sàn / mái / tường NX giờ sửa lớp trên bản sao kết cấu của loại gốc (giữ EndCap), loại NX lỗi
  của lần trước được sửa lại chiều dày.
- Mái "Value cannot be null": mái theo đường bao kiểm tra từng bước; lỗi thì mái đùn (Extrusion Roof), rồi hình khối Roofs. Nhật ký ghi loại lỗi và hàm lỗi.
- Cầu thang: Revit tạo được thang nhưng tự sinh lan can, bước tạo lan can lỗi làm thang mất đánh dấu và sinh thêm hình khối. Giờ dùng lại lan can tự sinh
  (đổi sang loại NX), đánh dấu thang và lan can ở hai transaction riêng, không dựng hình khối khi thang đã có.
- Tấm tôn tường hồi theo biên "Failed to create the wall": làm sạch biên, thử đảo chiều biên / pháp tuyến, cuối cùng hình khối Walls.
- Cửa cuốn: đặt rộng / cao vào tham số instance nếu family không có tham số loại. Xà gồ C dùng `M_C-Channel` (h→d, b→bf, t→tw, tf).
  Thanh tròn không còn lấy nhầm thép chữ C. Cửa 2 cánh, cửa thoát hiểm, louver, tiểu nam, thanh tròn tìm thêm theo cụm tên trong thư viện (`timTheo`).
- Khung nhìn **NX 3D**: nhà giữa khung, hộp cắt ôm nhà, mở sẵn sau khi dựng; 9 bộ lọc theo bước dựng + 9 khung nhìn dựng dần (móng → … → thiết bị) để ẩn hiện
  và quay video. Nút ribbon có biểu tượng.
- Test 117 (thêm 9). Việc "tab Nhà xưởng phải bấm đúp" là chế độ ribbon thu gọn của Revit, không do add-in.

### Sửa sau lần thử 2 (f8bb623: dựng trọn mẫu 3 và nhà 24 × 72 m 2 tầng, không lỗi)
- Khung nhìn NX 3D: hộp cắt ôm sát nhà (nới 300 mm), ẩn scope box của template, level, lưới trục, mặt phẳng tham chiếu để Zoom to Fit đặt nhà giữa khung.
- Mái theo đường bao lỗi ArgumentNullException ở mọi mái: mảng ánh xạ cạnh (ModelCurveArray) phải khởi tạo trước khi truyền vào NewFootPrintRoof. Mái đùn còn làm dự phòng.
- Tấm tôn tường hồi Revit từ chối dựng theo biên: dựng tường chữ nhật tới mép mái rồi gắn đỉnh tường vào mái (Attach Top), ra tường thật thay hình khối.
- Cửa cuốn: tìm tham số rộng / cao theo tên gần đúng (Door Width, Opening Height…) trên loại rồi trên instance; nhật ký liệt kê tham số của family nếu vẫn thiếu.
- Family tìm theo cụm ưu tiên thư viện metric, tệp English-Imperial xếp sau. Test 119.

## Tường bao mặc định: xây 1100 + panel (25/12/2026)

- Mặc định mới (`tuongBaoMacDinh` trong `kien_truc.json`): phần xây cao 1100, phía trên là panel EPS dày 50 tới mái. Trước đây xây 1500, phía trên tôn 0,45.
- Áp dụng cho nhà mới, mẫu thư viện, mô tả bằng chữ và mặt tường thêm riêng. Phương án đã lưu có ghi số tường thì giữ số đó; tệp cũ để trống ô tường bao thì theo mặc định mới.
- Cửa sổ dọc nhà tự bố trí hạ theo đỉnh tường xây (bậu 1100); nhà cao 8 m nay đủ chỗ cho thêm hàng louver giữa hai hàng cửa sổ, giống bản mẫu.
- SketchUp: tường panel nằm ở tag "Panel tường" (tường tôn vẫn là "Tôn tường"). Đã soát 14 mẫu thư viện: bản vẽ, SketchUp, dự toán đều ghi panel; tôn chỉ còn ở mái, nóc gió, diềm, úp nóc và máng.

## Dự toán nhà 3 tầng khung bê tông: giá mẫu vật liệu, sửa mã dầm sàn (25/12/2026)

- Nguyên nhân thiếu giá vật liệu ở `B3T_du_toan.xlsx`: tệp xuất khi máy chưa có bảng giá nào (`du_lieu/gia/bang_gia_chung.csv`),
  phần mềm để trống mọi đơn giá vật liệu; nhân công, máy có bảng giả lập nhúng sẵn nên vẫn có tiền.
- Thêm `gia_vat_lieu_mau.csv` nhúng sẵn (DuToan.MoHinh/CauHinh): lấp vật tư còn thiếu giá, ghi rõ GIÁ MẪU ở cột Nguồn, ô tô vàng,
  sheet Thong so; bảng giá thật luôn được ưu tiên. `--khong-gia-mau` để tắt; `--xuat-cau-hinh` xuất kèm tệp giá mẫu để sửa.
- Diễn giải bê tông đã kiểm: móng, giằng, cột theo tầng, dầm khung, dầm các tầng (trừ cột, trừ dầm chính, trừ bản sàn), sàn đã trừ lỗ thang,
  cầu thang, cốt thép theo bảng thống kê, đủ dòng diễn giải. Mã dầm sàn (AF.323xx) và tách ván khuôn trên 16 m đã sửa ở PR 61; thêm test khoá lại.
- Còn lại: ván khuôn dầm mái cao >16 m chưa có mã ván công nghiệp trong bảng tra (đang tạm tính mã gỗ AF.81141, CẦN CHỌN);
  hai dòng THIẾU MÃ (trụ mặt tiền ốp đá, hộp thu nước mái).
- Mẫu: `/mnt/project-files/mat-tien/nha-3-tang-be-tong/B3T_mau1_du_toan.xlsx`, `B3T_mau2_du_toan.xlsx`: 0 dòng thiếu giá,
  LibreOffice tính lại 2687 công thức không lỗi, Gxd khớp C# (lệch 526 đồng do làm tròn).

## Mặt cắt đủ cột sau buồng thang, mặt đứng tô màu vật liệu (26/12/2026)

- Mặt cắt ngang qua buồng thang trước bỏ cột nằm sau vách thang nên đầu kèo treo lơ lửng; nay vẽ đủ cột, bản đế, ngắt sau vế thang và chiếu nghỉ.
- Mặt đứng (và cửa nhìn thấy trên mặt cắt) có nền màu vật liệu: tấm tường hai màu, kính, ốp, viền, chân tường, mái, cửa cuốn, biển tên. Màu người dùng ghi được ưu tiên,
  mảng rộng pha nhạt để chữ đè lên vẫn đọc được. Bảng màu ở `CauHinh/MauMatNgoai.cs`.
- Nền màu nằm ở lớp riêng `KT-MD-MAU` (tệp CAD: `9.DTC-MAU-VAT-LIEU`), tắt lớp là về nét trơn. Mặt bằng tô nhạt nền phòng theo loại (làm việc, sảnh, họp, vệ sinh, thang, ram…) ở lớp `KT-MB-MAU`
  (tệp CAD: `9.DTC-MAU-PHONG`); nền xưởng để trống vì mảng quá rộng, chói trên nền đen của AutoCAD. Chọn in đen trắng thì không vẽ nền màu. Nhập CAD đã sửa bỏ qua hai lớp này.

## Khu vệ sinh theo số người: bỏ chậu giặt đứng giữa tường WC nữ (26/12/2026)

- Chậu lau sàn (kích thước 365 trên tờ chi tiết WC) và vách ngắn cạnh nó bỏ khỏi mô hình: cạnh dãy lavabo và dãy buồng xí đều kín chỗ, để giữa tường thì chắn lối đi.
  Mặt bằng, chi tiết, 3D, Revit, khối lượng đọc chung mô hình nên cùng hết. Khu vệ sinh khai tay và WC văn phòng vẫn có chậu liền dãy lavabo.

## Xe, cây thật và lối vào từ trên cao cho chữa cháy (26/12/2026)

- Cảnh quan SketchUp có lại cây, xe con dựng từ mẫu 3D có ảnh (`src/NhaXuong.SketchUp/mau`, nguồn và giấy phép ở `NGUON.md`); bỏ xe tải trước cổng. Đăng công khai phải ghi nguồn mẫu xe theo CC BY 4.0.
- Nhà nhiều tầng có lối vào từ trên cao theo QCVN 06:2022/BXD, 6.3 (`BoTriKienTruc.LoiVaoTrenCao.cs`): tầng 2 trở lên, dọc bãi đỗ xe chữa cháy, tim cách nhau không quá 20 m, mép dưới cách sàn 1050, ô giữa mở quay.
  Tránh buồng thang, khu vệ sinh, văn phòng, dốc xe, giằng cột. Không đạt 20 m thì cảnh báo nêu trục, tầng, khoảng cách.
- Khu vệ sinh theo số người nằm liền buồng thang làm khoảng cách quá 20 m thì tự dời ra một gian.
- Tam giác đỏ 300 và biển 470×170 có ở 3D, mặt bằng, mặt đứng, chi tiết cửa, hình "Biển lối vào từ trên cao". Chiều dài bãi đỗ lấy cột không sprinkler của Bảng 16.
- Mặt bằng tổng thể, khối lượng, dự toán sân đường, mái đón: xem mục dưới.

## Mặt bằng tổng thể, khối lượng và dự toán sân đường, mái đón (26/12/2026)

- Hình học sân đường nằm ở `Drawing/BanVe/SanDuongDinhVi.cs`, dùng chung cho SketchUp, bản vẽ, khối lượng. 3D của 5 mẫu nhà giống hệt trước khi gom.
- Tờ "Mặt bằng tổng thể" (`MB-TONG-THE`) đứng đầu bộ kiến trúc, chỉ có khi tích ô "Sân đường, cảnh quan quanh nhà": ranh đất, hàng rào, đường, bãi đỗ xe chữa cháy, cây, kích thước, bảng diện tích sử dụng đất. Ranh đất, đường ngoài là giả định.
- Khối lượng ở `SanDuongDinhVi.DienTich.cs` và `KhoiLuongNgoaiThat.cs`; hạng mục "SÂN ĐƯỜNG, HÀNG RÀO, CÂY XANH", phần "HẠ TẦNG NGOÀI NHÀ". Kết cấu áo đường tạm tính 25+15 cm cấp phối, 7+5 cm bê tông nhựa. Mái đón, thanh treo vào "TRANG TRÍ MẶT TIỀN".
- Mã TT.SD.* và hao phí là ước tính. Giá mẫu chỉ có cho vật liệu phổ thông; mười mục trọn gói (cột cờ, ba loại cây, nhà để xe, nhà bảo vệ, hàng rào, cổng xếp, biển cổng, cổng phụ) để THIẾU GIÁ chờ báo giá.
- Tiến độ lấy khối lượng thật cho việc "Sân đường, thoát nước ngoài nhà, cảnh quan" (mẫu 60×90: 30 ngày). Tiến độ trong video vẫn ước theo diện tích nền, không đổi.
- Chưa có: cấp thoát nước, điện, san nền ngoài nhà; dải sân sát tường và dốc xe chưa có khối lượng; chữ và mũi tên sơn trên đường; sân đường trong Revit.

## Trần từng phòng, bố trí đèn theo độ rọi (26/12/2026)

- Ba loại trần: thạch cao thả 600×600, thạch cao khung chìm, panel; phòng vệ sinh mặc định trần chống ẩm. Chọn chung hoặc riêng từng phòng, dùng cho nhà văn phòng và khu văn phòng trong xưởng.
- Đèn tự đặt theo độ rọi từng loại phòng (TCVN 7114-1:2008, QCVN 22:2016/BYT, lấy số cao hơn), thẳng ô tấm, tránh cột.
- Hồ sơ thêm tờ "MẶT BẰNG TRẦN, ĐÈN" và "THỐNG KÊ TRẦN, ĐÈN"; mặt cắt có đường trần và đèn; SketchUp có tag "Trần", "Đèn"; dự toán có hạng mục TRẦN, ĐÈN CHIẾU SÁNG; tiến độ có hai việc tương ứng.
- Mã, hao phí, giá trần và đèn trong dự toán là tạm tính, giá mẫu. Trần, đèn trong IFC và Revit, đèn khu sản xuất, buồng thang: xem mục dưới.

## Đèn khu sản xuất, buồng thang; trần, đèn trong IFC và Revit (26/12/2026)

- Khu sản xuất chọn theo công việc hoặc nhập lux; mặc định thiết kế mới là lắp ráp, gia công trung bình 300 lux. Buồng thang 150 lux.
- Nhà vệ sinh, hành lang, kho nâng lên 300 lux theo yêu cầu; bảng thống kê thêm cột mức tối thiểu của tiêu chuẩn.
- Hồ sơ thêm tờ "MẶT BẰNG ĐÈN KHU SẢN XUẤT" có kích thước hàng đèn. IFC: `IfcCovering`, `IfcLightFixture`. Revit: Ceiling và khối Lighting Fixtures, tắt được bằng ô "Trần, đèn".
- Kiểm bằng IfcOpenShell trên mẫu 3, mẫu 5: trần, đèn khớp vị trí. Mục hộp bao của xà gồ mái lệch 28 mm đã có từ trước, không do phần này. Add-in Revit đã biên dịch, chưa chạy trong Revit thật.
- Còn lại: đèn sự cố và thoát nạn, đèn ngoài nhà, dây và tủ điện.

## Nhà cỡ khác nhau: lỗi dừng giữa chừng, tự tăng cỡ thép (26/12/2026)

Thử 148 phương án cỡ nhà rồi sửa. Không đổi điều kiện kiểm tra của tiêu chuẩn: chỗ không đạt thì tăng vật liệu, hết cỡ vẫn báo KHÔNG ĐẠT.

- Nhà cao 12,5–13,5 m có nóc gió làm phần mềm dừng: điểm đặt tải rơi cách nút vài mm sinh thanh cực ngắn. Nay điểm tải trong 20 mm nhập vào nút có sẵn, giữ tổng tải (`DungSoDoTinh.GopDiemTai`). `SoDoBienHinhException` nay là `InvalidOperationException` nên lệnh vẽ báo lỗi thay vì văng.
- Chân cột nhà có cầu trục: móng nông không đủ chỗ chôn bu lông neo thì tự hạ đáy móng, tối đa 3 m, có cảnh báo. Người dùng đã nhập chiều sâu thì giữ và nói cần sâu bao nhiêu.
- Nóc gió, trụ và xà gồ tường chắn mái, giằng mái, giằng cột tự lên cỡ kế tiếp khi không đạt. Cỡ đã tăng nằm ở `ketCau.tuChon` (ẩn trong hộp thoại), mỗi lần thiết kế tính lại từ đầu.
- Xà gồ mái chính được xếp dày tới 0,6 m (trước 0,8 m) khi bước khung lớn.
- Số nhập vô lý bị chặn: cạnh nhà ngoài 3–600 m, hoạt tải sàn ≤ 0 hoặc trên 50 kN/m², số tầng dưới 1, chiều rộng âm, R âm. Cầu trục trên 50 tấn hoặc quá 4 cái một nhịp thì cảnh báo.

## Nút Xuất ETABS, Xuất Revit trên hộp thoại (27/12/2026)

- Hai nút cạnh Xuất SketchUp. Lõi ở `UngDung/XuatMoHinhTinh.cs`: thiết kế tiết diện một lần, bấm nút thứ hai trên cùng phương án không tính lại.
- Add-in Revit chọn sẵn tệp vừa xuất (`TepRevitGanNhat`, ghi nhớ ở `%LOCALAPPDATA%\NhaXuong\revit_gan_nhat.txt`).
- Tệp .e2k qua tự kiểm tra cấu trúc trên 5 mẫu. Chưa mở tệp của nút này bằng ETABS thật, chưa dựng trong Revit thật.
