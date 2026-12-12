# Báo cáo kiểm thử toàn quy trình – 5 mẫu xưởng (12/12/2026)

**Phạm vi:** nhập (mẫu thư viện / mô tả bằng chữ) → vẽ kiến trúc → vẽ kết cấu → tải trọng, nội lực → thiết kế + thuyết minh (`hosokc`)
→ hồ sơ KT cập nhật từ mô hình đã thiết kế → rà soát tiêu chuẩn → dự toán G8 → ETABS `.e2k` (+ giải lại bằng PyNite)
→ IFC4 (+ IfcOpenShell) → kế hoạch dựng Revit → **đối chiếu chéo các đầu ra**.

**Nhánh kiểm thử:** PR 23 (đã gồm PR 1, 3, 5, 6, 7, 9–14, 20–22) + gộp tạm PR 2, 4, 8, 18 (dự toán), 15, 19 (ETABS), 16, 17 (IFC, Revit)
+ 1 commit sửa `MatCat` cho net48. ETABS và Revit chỉ kiểm được tới bước xuất tệp và kiểm tra cấu trúc (máy đám mây không có ETABS/Revit).

**Chạy lại:** `python3 tools/kiem_thu_toan_quy_trinh.py --ra <thư mục>` (cần .NET 8, python3 + ezdxf, pymupdf, ifcopenshell, PyNiteFEA).
Bảng mã thoát từng bước: [BANG_MA_THOAT.md](BANG_MA_THOAT.md); nhật ký từng bước (`*.log`) ở thư mục dự án `kiem_thu_toan_quy_trinh/<mẫu>/`.

## 1. Năm mẫu

| Mẫu | Nguồn | Loại | Kết cấu sau thiết kế | Thép hình | Gxd (giá giả lập) |
|---|---|---|---|---:|---:|
| TK18 | `TK18-6-7` | Thép 1 nhịp 18 × 48 m, không cầu trục | cột I400x280x6x12, kèo I550x150x5x8 | 28,2 t | 2,82 tỷ |
| T30-10T | `T30-7.5-10-10T` | Thép 1 nhịp 30 × 90 m, bước 7,5 m, cầu trục 10 T | cột I650x300x10x12, kèo I750x220x6x8 | 123,0 t | 9,56 tỷ |
| T2x24-VP3 | `T2x24-7.5-10.5-5T-VP3` | Thép 2 nhịp 24 m, cầu trục 5 T nhịp 2, văn phòng 3 tầng | cột I500x400x10x25, kèo I550x220x5x8 | 193,9 t | 17,89 tỷ |
| B24-5T | `B24-6-9-5T` | **BTCT** 1 nhịp 24 × 72 m, cầu trục 5 T, khe nhiệt | cột 350x850, dầm mái 350x1400 | 30,6 t (+29,1 t cốt thép) | 5,64 tỷ |
| MOTA-48x96 | mô tả *"xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi"* | Thép 2 nhịp, cầu trục 10 T mỗi nhịp, VP 2 tầng | cột I600x350x10x12, kèo I550x180x5x10 | 196,3 t | 17,38 tỷ |

Suất thép 33–46 kg/m² sàn xưởng, trong khoảng thường gặp của nhà khung thép tiền chế có / không cầu trục.

## 2. Kết quả lần chạy cuối (sau khi sửa)

**74/75 bước mã thoát 0**, không bước nào đổ vỡ. Bước duy nhất mã 3 là rà soát của mẫu MOTA-48x96 (lỗi có thật trong dữ liệu nhập, xem mục 4).

- **Bản vẽ KT/KC:** cả 5 mẫu tự kiểm tra trình bày sạch (DXF lẻ, hồ sơ PDF, hồ sơ KT cập nhật, hồ sơ KC). Thêm: 13/13 mẫu thư viện
  + câu mô tả ví dụ đều qua tự kiểm tra hồ sơ KT (test mới).
- **Tính toán:** mọi cấu kiện ĐẠT; thuyết minh PDF + Word có mục lục.
- **ETABS:** 10 tệp `.e2k` qua kiểm tra cấu trúc; bản khung phẳng giải lại bằng PyNite khớp nội lực, chuyển vị, phản lực với phần mềm (sai số ≤ 1e-6).
- **IFC:** 5 tệp qua `ifcopenshell.validate` (0 lỗi), đủ phần tử, đúng lớp, tầng, lưới trục, GlobalId duy nhất.
- **Revit:** 5 kế hoạch dựng, tự kiểm tra ĐẠT mọi mục (mọi phần tử IFC có trong kế hoạch theo mã, cột có móng, cửa trong tường chủ, mái phủ kín).
- **Dự toán:** 0 dòng thiếu mã, 0 dòng thiếu giá; thép hình dự toán khớp bảng thống kê bản vẽ KC (lệch 0,00 %).
- **Đối chiếu chéo (bước 11, mới):** tiết diện cột biên / kèo / dầm cầu trục của mô hình đã thiết kế có mặt đúng trong bản vẽ KC, thuyết minh,
  `.e2k`, IFC, kế hoạch Revit, dự toán; đỉnh ray cầu trục khớp giữa bản vẽ KC và mặt cắt KT cập nhật – **KHỚP cả 5 mẫu**.

## 3. Lỗi tìm thấy và đã sửa

| # | Mức | Lỗi | Mẫu lộ lỗi | Sửa |
|---|---|---|---|---|
| 1 | **Nghiêm trọng** | Tiết diện đã tính (dầm mái BTCT 1400, cột trên rộng hơn) làm **cầu trục chạm dầm mái (−96 mm) và mặt cột (0 mm)**, nhưng `hosokc` vẫn báo "mọi cấu kiện ĐẠT" và phát hành bản vẽ; cảnh báo khe hở của mô hình cuối bị bỏ qua. | B24-5T | `ThietKeTongHop`: sau thiết kế dựng lại mô hình, nếu xuất hiện thiếu khe hở cầu trục mới thì tự hạ đỉnh ray (bước 100 mm) / tăng λ (bước 250 mm) và **thiết kế lại** (≤ 3 lần); ghi `[ĐIỀU CHỈNH]` ra màn hình, mục "Điều chỉnh vị trí ray cầu trục sau thiết kế" trong thuyết minh; nếu không tự sửa được thì cảnh báo và mã thoát 3. B24-5T: ray +6,600 → +6,400, λ 1000 → 1250 → khe hở đứng 142 mm, ngang 200 mm. |
| 2 | Nghiêm trọng | Sau điều chỉnh ở (1), hồ sơ KT (vẽ từ tệp nhập) và KC (vẽ từ mô hình đã thiết kế) lệch cao độ ray. | B24-5T | Plugin AutoCAD / hộp thoại: bộ KT vẽ **sau** thiết kế từ cùng mô hình cuối. Dòng lệnh: `hosokc` nhắc xuất lại KT từ `_DA-THIET-KE.json`; script kiểm thử có bước 5b và bước đối chiếu chéo. |
| 3 | Cao | Mẫu thư viện `T2x24-8-9-10T-VP2` đặt văn phòng 2 tầng (cao 7,2 m) **dưới đường chạy cầu trục 10 T** → rà soát báo LỖI CT-03 (−1100 mm). Thư viện phải là điểm khởi đầu đúng. | T2x24-8-9-10T-VP2 | Mẫu đổi thành cầu trục 10 T ở nhịp 2, văn phòng nhịp 1 (đổi tên, mô tả). Test thư viện chặn mọi mẫu có cảnh báo văn phòng dưới cầu trục. |
| 4 | Trung bình | Cảnh báo "văn phòng nằm dưới cầu trục" ghi **đỉnh ray cũ** (+5,9) trước khi phần mềm tự chọn ray (+6,1). | MOTA-48x96 | Kiểm tra chạy sau bước tự chọn ray; nội dung nói rõ mô hình chưa thể hiện ray dừng nên rà soát sẽ báo CT-03. |
| 5 | Trung bình | MB định vị: chữ "KHỐI VĂN PHÒNG n TẦNG" đè mã cột hồi C3. | T2x24-VP3, MOTA | Chữ đặt ở khoảng giữa hai trục không chạm đầu hồi khi có. |
| 6 | Trung bình | MB văn phòng: chuỗi kích thước trong nhà chạy xuyên ô thang, số 2700 đè số bậc "10"; tên phòng đè kích thước (văn phòng nhịp 24 m). | MOTA, T24-6-8-VP2 | Kích thước trong nhà vẽ trước tên phòng và được đăng ký là vật cản (tên phòng tự dời); chọn vị trí tránh ô thang, ô thang phủ hết dải thì ngắt chuỗi qua ô thang (kích thước ô thang có ở tờ chi tiết thang). |
| 7 | Trung bình | MB kiến trúc 1:200: tên + diện tích WC nông chồng sang phòng bên; lần sửa đầu làm chữ < 1,8 mm. | MOTA, T2x24-VP3 | Thu chữ theo chiều sâu phòng nhưng không dưới cỡ tối thiểu; không đủ chỗ thì gộp một dòng "WC NAM – S = 7,9 m²". |
| 8 | Trung bình | Mặt cắt: đường dẫn ghi chú vật liệu cắt qua ký hiệu chi tiết ②. | TK18, B24-5T, T2x24-VP3, MOTA | Sau khi xếp ghi chú, ký hiệu chi tiết nào bị đường dẫn cắt được đặt lại ở vị trí khác (thêm khoảng cách và hướng thử). |
| 9 | Thấp | Dự toán: thiếu giá ray cầu trục (mọi mẫu có cầu trục) và thép D32 (dầm BTCT) → dòng THIẾU GIÁ tính 0 đồng. | T30-10T, T2x24-VP3, B24-5T, MOTA | Thêm 2 dòng vào báo giá bổ sung **giả lập** `mau/du_toan_moc10/bao_gia_bo_sung_gia_lap.csv`. Khi dùng thật, cần báo giá ray và D32. |
| 10 | Thấp | Mặt cắt KT vẽ từ mô hình đã thiết kế vẫn ghi kèo "người dùng nhập". | mọi mẫu (bước 5b) | Ghi "tiết diện đã tính (h = …, thuyết minh kết cấu)". |

Bổ sung để kiểm thử được đủ chuỗi: lệnh mới **`nhaxuong revit <tep.json> --xuat <ke_hoach.json>`** (lập kế hoạch dựng Revit + tự kiểm tra,
không cần Revit; add-in đọc thẳng tệp này), `tools/kiem_thu_toan_quy_trinh.py`, `tools/doi_chieu_dau_ra.py`.

**Test:** thêm 3 test (tự hạ ray sau thiết kế – B24-6-9-5T; thư viện không có văn phòng dưới cầu trục + cảnh báo dùng ray cuối;
bộ hồ sơ KT của 13 mẫu thư viện + câu mô tả tự kiểm tra sạch), sửa 1 test dự toán theo giá giả lập mới. **712/712 test đạt**
(NhaXuong.Tests 249, Structural 120, DuToan 253, DuToan.MoHinh 43, Revit 67).

## 4. Còn mở – cần anh quyết

1. **Văn phòng nằm dưới cầu trục (mẫu MOTA-48x96, câu mô tả ví dụ trong README).** Khi mọi nhịp có cầu trục, văn phòng 2 tầng đầu hồi
   bắt buộc phải có ray dừng trước văn phòng, nhưng mô hình hiện cho ray chạy suốt nhà → rà soát báo LỖI CT-03 (đúng). Muốn hết lỗi cần
   tính năng mới "đoạn chạy cầu trục" (từ trục … đến trục …) xuyên suốt: mô hình, tải trọng, dầm cầu trục, bản vẽ, ETABS, IFC, Revit, dự toán.
   Đề xuất làm thành một mốc riêng. Trong lúc chờ: phần mềm cảnh báo ngay khi nhập và rà soát chặn.
2. **Thoát nạn văn phòng (T2x24-VP3, MOTA):** tầng 2–3 chỉ có 1 lối ra (TN-09) và khoảng cách thoát nạn 27,5–28 m > 25 m (TN-10, QCVN 06:2022).
   Bố trí văn phòng tự động chỉ đặt 1 thang; văn phòng sâu 24 m cần thang thứ hai hoặc lối ra ngoài. Đề xuất: bố trí tự động thêm thang 2
   khi tầng trên vượt giới hạn.
3. **Mặt cắt / MB định vị kiến trúc** vẽ cột theo **ký hiệu cột sơ bộ** (đã ghi rõ trên bản vẽ), không theo tiết diện đã tính như bản vẽ KC.
   Nếu anh muốn KT thể hiện đúng kích thước cột đã tính, cần sửa cả mặt bằng và mặt cắt cùng lúc.
4. Giá, đơn giá nhân công / ca máy trong dự toán là **giả lập**; số tiền ở bảng trên chỉ để kiểm tra chuỗi tính.
5. ETABS / Revit chưa mở trên máy thật trong lần kiểm thử này (đã có hướng dẫn chạy thử ở mốc 9, 11).

## 5. Tệp kết quả

Thư mục dự án `kiem_thu_toan_quy_trinh/`: mỗi mẫu một thư mục gồm tệp nhập, hồ sơ KT PDF, hồ sơ KC PDF + thuyết minh PDF/Word + Excel tiết diện,
dự toán Excel + tệp nhập G8, `.e2k`, `.ifc` + báo cáo kiểm tra IFC, kế hoạch Revit, báo cáo rà soát, nhật ký từng bước. DXF không chép (dựng lại bằng script).

KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ hành nghề kiểm tra và ký.
