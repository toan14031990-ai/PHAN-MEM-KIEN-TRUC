# PHẦN MỀM THIẾT KẾ KIẾN TRÚC – NHÀ XƯỞNG

Phần mềm hỗ trợ thiết kế nhà xưởng công nghiệp (khung thép tiền chế, khung BTCT, có cầu trục, có thể kèm khối văn phòng).
Người dùng mô tả công trình bằng một tệp JSON; phần mềm dựng **một mô hình công trình trung tâm** rồi sinh mọi đầu ra từ đó,
nên bản vẽ, tính toán, mô hình ETABS/Revit và khối lượng luôn khớp nhau.

> Kết quả là công cụ hỗ trợ thiết kế. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.

**Mốc 1:** mô hình trung tâm, lưới trục, định vị cột, xuất tờ A1 *MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT* ra DXF.
**Mốc 2 – mặt bằng kiến trúc:** tường bao, vách, cửa (tự bố trí + kiểm tra), khối văn phòng nhiều tầng, nền và ngoài nhà;
xuất bộ tờ *MẶT BẰNG KIẾN TRÚC*, *MẶT BẰNG TẦNG n KHỐI VĂN PHÒNG*, *THỐNG KÊ CỬA*.
**Mốc 3 – mái, mặt đứng, mặt cắt:** mái (dạng, độ dốc, vươn mái/sênô, cửa trời, tấm lấy sáng, vật liệu), máng xối và ống thoát nước
tự bố trí, cao độ tự tính, kiểm tra khe hở cầu trục; xuất *MẶT BẰNG MÁI*, 4 *MẶT ĐỨNG*, *MẶT CẮT 1-1* (ngang) và *2-2* (dọc).
Xem [TIEN_DO.md](TIEN_DO.md) để biết đã làm gì và việc còn lại.

## Cài đặt

- .NET SDK 8 (Windows, Linux, macOS).
- Tuỳ chọn, để render ảnh PNG kiểm tra bản vẽ: Python 3 và `pip install ezdxf matplotlib`
  (trên Linux nên cài thêm `fonts-liberation` để chữ có số đo giống Arial).

```bash
dotnet build
dotnet test
```

## Cách chạy

```bash
# Kiểm tra dữ liệu nhập
dotnet run --project src/NhaXuong.Cli -- kiemtra mau/mau1_thep_1nhip_24x72.json

# Xuất bản vẽ DXF (và ảnh PNG để tự kiểm tra)
dotnet run --project src/NhaXuong.Cli -- ve mau/mau1_thep_1nhip_24x72.json -o ket_qua --png
```

Sau khi `dotnet publish src/NhaXuong.Cli -c Release -o publish`, lệnh rút gọn là `nhaxuong ve <file.json> -o <thu_muc>`.

| Tuỳ chọn | Ý nghĩa |
|---|---|
| `-o <thu_muc>` | Thư mục ghi tệp DXF |
| `--ty-le 200` | Cố định tỷ lệ; bỏ trống thì tự chọn 1:100 hoặc 1:200 (mặt cắt thử 1:50 trước; tỷ lệ dự phòng 1:250, 1:500 kèm cảnh báo) |
| `--kho A1` | Khổ giấy (A0…A3 theo cấu hình) |
| `--chuan-ban-ve <tep.json>` | Thay chuẩn layer, chữ, kích thước, khung tên bằng chuẩn công ty |
| `--quy-tac <tep.json>` | Thay cấu hình quy tắc thiết kế (bước quy chuẩn, giới hạn khe nhiệt…) |
| `--quy-tac-kien-truc <tep.json>` | Thay cấu hình kiến trúc (tường mặc định, tự bố trí cửa, giới hạn cửa, văn phòng, nền) |
| `--thu-vien-cua <tep.json>` | Thay thư viện block cửa (dùng block DXF của công ty) |
| `--png` | Gọi `tools/ve_png.py` render ảnh PNG cạnh tệp DXF, đúng khổ giấy của từng tờ |
| `--ngay dd/MM/yyyy` | Ngày ghi trong khung tên |

Lệnh `ve` xuất cả bộ tờ: `<ten>_MB-DINH-VI.dxf`, `<ten>_MB-KIEN-TRUC.dxf`, `<ten>_MB-VP-TANG-<n>.dxf` (khi có văn phòng),
`<ten>_MB-MAI.dxf`, `<ten>_MAT-DUNG-1…4.dxf`, `<ten>_MAT-CAT-1-1.dxf`, `<ten>_MAT-CAT-2-2.dxf`, `<ten>_CT-THANG-<ma>.dxf` (mỗi cầu thang một tờ chi tiết), `<ten>_THONG-KE-CUA.dxf`.
Cầu thang vẽ trên mặt bằng kiến trúc / mặt bằng từng tầng văn phòng (bậc, đường cắt, LÊN/XUỐNG, cao độ) và trỏ sang tờ chi tiết.
Vị trí mặt cắt và hướng nhìn mặt đứng lấy đúng ký hiệu đặt trên mặt bằng kiến trúc; mọi cao độ đọc từ cùng một mô hình mái.

Mã thoát: `0` thành công · `1` sai cú pháp lệnh · `2` dữ liệu nhập có lỗi (thông báo chỉ rõ ô sai, ví dụ `khoiNha.nhip[1]`) · `3` đã xuất nhưng bước tự kiểm tra trình bày còn vấn đề.

## Tệp mô hình JSON

Đơn vị mm, cao độ so với ±0.000. Ví dụ rút gọn:

```json
{
  "schemaVersion": "1.3",
  "thongTin": { "ten": "Xưởng cơ khí", "maHoSo": "NX01",
                "diaDiem": { "ten": "Bắc Ninh", "vungGio": "II-B", "dangDiaHinh": "B" } },
  "khoiNha": {
    "loaiKhung": "ThepTienChe",               // hoặc "Btct" (+ "phuongPhapThiCong": "LapGhep" | "ToanKhoi")
    "moiTruongNhiet": "KhongSuoi",            // "CoSuoi" | "HoNgoaiTroi" – dùng cho giới hạn khe nhiệt
    "nhip": [24000],                          // nhịp giữa các trục dọc A, B, C…
    "chiaBuoc": { "chieuDaiTong": 72000, "buocMongMuon": 6000 },   // hoặc "buocCot": [6000, 6000, …]
    "caoDoDinhCot": 8000, "doDocMai": 10, "cuaTroi": false,
    "trucPhu": [ { "phuong": "Doc", "sauTruc": "A", "khoangCach": 6000 } ],  // sinh trục A'
    "kheNhiet": { "cheDo": "TuDong" },        // "TheoKhaiBao" + "taiTruc": ["11"] | "Khong"
    "baoChe": { "mepNgoaiDenTruc": 200 }
  },
  "cauTruc": [ { "nhip": 1, "sucNang": 5, "nhipCauTruc": 22000, "caoDoDinhRay": 5500, "timRayDenTruc": 1000,
                 "chieuCaoGabarit": 1200, "b1": 200 } ],   // Hk, B1 bỏ trống thì tra bảng theo sức nâng (cấu hình cauTruc)
  "khoiVanPhong": { "tuTrucNgang": "1", "denTrucNgang": "3", "tuTrucDoc": "A", "denTrucDoc": "B",
                    "soTang": 2, "chieuCaoTang": [3600],
                    "phong": [ { "ten": "Phòng họp", "tang": 2, "dienTich": 36 }, { "ten": "WC nam", "tang": 1, "dienTich": 12, "laWc": true } ] },
  "kienTruc": {
    "tuDongBoTriCua": true,                   // tự thêm cửa cuốn đầu hồi, thoát hiểm, cửa sổ, louver vào chỗ còn trống
    "tuongBao": [ { "truc": "A", "phanXay": { "cao": 1500, "day": 200, "vatLieu": "GachRong" },
                    "phanTren": { "loai": "PanelPu", "day": 50 } } ],      // mặt không khai báo lấy mặc định
    "vachNgan": [ { "truc": "11", "tuTruc": "A", "denTruc": "B", "vatLieu": "GachRong", "day": 200, "cao": 3000 } ],
    "cua": [ { "loai": "CuaCuon", "rong": 4000, "cao": 4500, "truc": "B", "tuTruc": "9" },          // giữa ô 9–10
             { "loai": "CuaTruot", "rong": 3000, "cao": 2800, "truc": "11", "tuTruc": "A", "khoangCach": 12000, "ma": "CT-A" } ],
    "nen": { "rongViaHe": 1000, "rongRanh": 300, "kheCoGianX": 6000, "kheCoGianY": 6000 },
    "huongBac": 0,                             // góc mũi tên Bắc, độ, ngược chiều kim đồng hồ
    "mai": {                                   // mốc 3; mọi ô bỏ trống thì lấy cấu hình mục "mai"
      "dang": "HaiMaiDoc",                     // "MotMaiDoc" (+ "phiaThap": "Dau" | "Cuoi") | "NhieuNhipMangXoiGiua" | "RangCua"
      "doDoc": 10,                             // %, bỏ trống = khoiNha.doDocMai; cảnh báo nếu nhỏ hơn tối thiểu của loại tôn
      "diemMai": "VuonMai", "vuonMai": 300,    // hoặc "Seno" + "caoSeno": 900
      "ton": { "loai": "SongVuong", "day": 0.47, "mauSac": "xanh ngọc", "maMau": "BS-XN01" },   // SongTron | KlipLok | SeamLock
      "cachNhiet": { "loai": "BongThuyTinh", "day": 50 }, "luoi": true,                         // PU | Eps | Khong
      "cuaTroi": { "loai": "CuaTroi", "rong": 3000, "cao": 1000 },                              // hoặc "ThongGioNoc"
      "tamLaySang": { "tyLe": 5 }              // hoặc "viTri": [ { "tuTruc": "2", "denTruc": "10" } ], "soTamMoiO": 1
    },
    "mangXoi": { "rong": 300, "sau": 200, "doDoc": 0.5, "vatLieu": "Máng xối tôn mạ kẽm dày 0,8 mm" },  // "mangXoiGiua" tương tự
    "ongThoatNuoc": { "duongKinh": 114, "dienTichToiDa": 200, "khoangCachToiDa": 24000 },       // m² mái mỗi ống, mm giữa hai ống
    "opTrangTri": [ { "truc": "A", "tuTruc": "5", "denTruc": "8", "tuCao": 6800, "denCao": 8000, "vatLieu": "Tấm ốp alu", "maMau": "AL-W01" } ],
    "cauTaoNen": [ "Bê tông B20 dày 200…", "…" ],  // bỏ trống thì lấy cấu hình cauTao.nen
    "cauThang": [                              // mốc 4; văn phòng ≥ 2 tầng không khai báo thì tự đặt thang 2 vế BTCT trong ô thang
      { "ma": "T1", "loai": "HaiVe",           // "MotVe" | "BaVeChuU" | "Xoan" | "ThepDocDung"
        "vatLieu": "ThepBan",                  // "Btct" | "ThepXuongCa"
        "moTa": "Thang thép lên sàn thao tác +3.000",
        "goc": { "x": 800, "y": 1600 }, "huong": "YDuong", "quay": "Phai",   // chân thang, hướng lên, phía quay vế 2
        "caoDoChan": 0, "caoDoDinh": 3000,
        "rongVe": 900,                         // bỏ trống: soBac, chieuCaoBac, rongMatBac tự tính theo 2h + b (cấu hình cauThang)
        "chieuNghi": { "sau": 1200 },
        "lanCan": { "kieu": "ThanhNgang", "cao": 1100, "khoangCach": 500, "tayVin": "Ống thép D42×2,5" } }
      // { "trongOThangVanPhong": true, "tuTang": 1, "denTang": 2, "loai": "HaiVe", "vatLieu": "Btct" }
    ]
  }
}
```

Ba tệp mẫu đầy đủ nằm trong [`mau/`](mau), kết quả DXF + PNG của chúng trong [`mau/ket_qua/`](mau/ket_qua).

## Công bố giá vật liệu (`nhaxuong gia`)

Nhập tệp công bố giá của Sở Xây dựng (Excel .xlsx/.xls, CSV, hoặc PDF có lớp chữ), chuẩn hoá về một bảng chung và khớp với danh mục vật tư định mức.

```bash
# Nhập (kỳ tự đọc từ tiêu đề tệp nếu bỏ --ky)
dotnet run --project src/NhaXuong.Cli -- gia nhap cong_bo_gia_T10_2026.xlsx --tinh "Bắc Ninh" --ky 10/2026

# Tìm giá (không phân biệt dấu; mặc định kỳ mới nhất của mỗi tỉnh)
dotnet run --project src/NhaXuong.Cli -- gia tim "xi mang pcb40"
dotnet run --project src/NhaXuong.Cli -- gia tim thep d16 --tinh "Bắc Ninh" --lich-su

# Điền cột chon_ma trong tệp *_can_chon.csv (mã vật tư, hoặc "-" nếu không thuộc danh mục) rồi áp dụng
dotnet run --project src/NhaXuong.Cli -- gia chon du_lieu/gia/bac-ninh/2026-10_can_chon.csv
```

| Tuỳ chọn | Ý nghĩa |
|---|---|
| `--tinh <tên>` | Tỉnh của tệp công bố (bắt buộc khi nhập) |
| `--ky <kỳ>` | `10/2026`, `T10/2026`, `Q3/2026`, `quý III/2026`, `2026` |
| `--kho <thư mục>` | Kho giá, mặc định `du_lieu/gia` |
| `--danh-muc <tệp.csv>` | Danh mục vật tư thay cho `src/NhaXuong.DuToan/CauHinh/vat_tu_dinh_muc.csv` |
| `--lich-su` / `--tat-ca` | Khi tìm: xem mọi kỳ / in hết kết quả |

### Tự cập nhật hằng tháng (Bắc Ninh)

```bash
# Dò trang Sở Xây dựng, tải công bố giá kỳ mới (chưa có trong kho), nhập vào kho; chạy lại không sao
nhaxuong gia cap-nhat --tinh "Bắc Ninh"
nhaxuong gia cap-nhat --tinh "Bắc Ninh" --chi-xem          # chỉ liệt kê các tệp tìm thấy
nhaxuong gia cap-nhat --tinh "Bắc Ninh" --url <địa chỉ tệp> # tải đúng một tệp
```

Trang dò và từ khoá nằm trong `src/NhaXuong.DuToan/CauHinh/nguon_cong_bo_gia.json`; sửa bản sao rồi dùng `--nguon <tệp.json>`.
Nên đặt `trangBatDau` đúng trang chuyên mục "Công bố giá" của Sở. Mã thoát: `0` không có kỳ mới, `10` đã nhập kỳ mới, `11` kỳ mới có dòng cần chọn mã, `2` lỗi.
PDF dạng ảnh scan được OCR bằng `ocrmypdf` (cài `pip install ocrmypdf` và Tesseract có gói tiếng Việt `vie`).

Đặt lịch trên Windows (chạy 8:30 ngày 5, 15, 25 hằng tháng; có kỳ mới thì hiện hộp thông báo, có dòng cần chọn mã thì mở luôn tệp `_can_chon.csv`):

```powershell
dotnet publish src/NhaXuong.Cli -c Release -o publish
powershell -ExecutionPolicy Bypass -File tools\dat_lich_cap_nhat_gia.ps1 -Tinh "Bắc Ninh"
schtasks /Run /TN "NhaXuong - Cap nhat cong bo gia"        # chạy thử ngay
```

Kho giá: `bang_gia_chung.csv` (mọi tỉnh, mọi kỳ), `<tinh>/<ky>.csv|.json`, `<tinh>/<ky>_can_chon.csv`, `<tinh>/<ky>_bao_cao.txt`, `tu_dien_khop.csv`.
Cột bảng giá: tỉnh, kỳ, mã nội bộ, tên chuẩn, tên gốc, quy cách, đơn vị, giá trước thuế, giá sau thuế, khu vực, nhóm, ghi chú, trạng thái khớp, điểm, đơn vị định mức, giá quy đổi, nguồn.

## Mã hiệu định mức (`nhaxuong dinhmuc`)

Bảng tra **loại công việc → mã hiệu định mức** cho nhà xưởng (đào đắp, bê tông, cốt thép, ván khuôn, kết cấu thép, mái/vách tôn,
xây, trát, sơn, nền, cửa, máng xối, ống thoát nước), kèm hao phí vật liệu/nhân công/máy và liên kết vật liệu sang bảng giá đã nhập bằng `nhaxuong gia`.
Bộ định mức hiện hành là **TT 38/2026/TT-BXD** (hiệu lực 01/7/2026, thay TT 12/2021, 09/2024, 08/2025); hệ mã AB/AE/AF/AI/AK giữ như trước.

> Mỗi mã ghi rõ mức đối chiếu: *đã trích văn bản* (cần soát toàn văn), *CHƯA đối chiếu* (theo hiểu biết chung về hệ mã), *tạm tính* (định mức không có mã riêng).
> Phần lớn hao phí hiện là **số ước tính**: thay bằng số liệu văn bản bằng `dinhmuc nhap` trước khi dùng cho hồ sơ.

```bash
# Tra một mã / gán theo mô tả (in hao phí và đơn giá vật liệu nếu đủ thông tin)
dotnet run --project src/NhaXuong.Cli -- dinhmuc tim "Bê tông móng thương phẩm đổ bằng bơm, rộng ≤250cm, mác 300"

# Gán mã cho cả bảng khối lượng (.csv/.xlsx): ghi _dinh_muc.csv, _can_chon.csv, _bao_cao.txt
dotnet run --project src/NhaXuong.Cli -- dinhmuc gan mau/dinh_muc/cong_viec_mau1_thep_24x72.csv -o ket_qua

# Điền cột chon_ma cho dòng CẦN CHỌN rồi lưu vào từ điển (lần sau cùng mô tả tự nhận mã)
dotnet run --project src/NhaXuong.Cli -- dinhmuc chon ket_qua/cong_viec_mau1_thep_24x72_can_chon.csv

# Vật tư trong định mức chưa có giá trong bảng giá
dotnet run --project src/NhaXuong.Cli -- dinhmuc kiemtra --ra vat_tu_chua_co_gia.csv

# Đối chiếu với một dự toán G8 mẫu; --hoc ghi mã G8 vào từ điển
dotnet run --project src/NhaXuong.Cli -- dinhmuc doichieu du_toan_mau.xlsx --hoc

# Thay hao phí bằng số liệu từ tệp định mức thật (cột Mã hiệu | Thành phần hao phí | Đơn vị | Định mức)
dotnet run --project src/NhaXuong.Cli -- dinhmuc nhap trich_dinh_muc_TT38.xlsx

# Xuất 3 tệp bảng tra để sửa, rồi dùng bằng --bang-tra <thư mục>
dotnet run --project src/NhaXuong.Cli -- dinhmuc xuat du_lieu/dinh_muc/bang_tra
```

| Tệp (trong `src/NhaXuong.DuToan/CauHinh/`, nhúng sẵn) | Nội dung |
|---|---|
| `ma_dinh_muc.csv` | Mã hiệu, tên, đơn vị, nhóm, **từ khoá** nhận diện (cú pháp như danh mục vật tư), **điều kiện** thuộc tính (`cap_dat=2; rong<=6; thi_cong=bom`), mã gợi ý, mức đối chiếu, nguồn |
| `hao_phi_dinh_muc.csv` | Hao phí cho 1 đơn vị định mức: VL (mã vật tư, có mẫu `BT.M{mac:250}`, `TON.{ma_ton:045}`), NC, M; nguồn từng dòng |
| `cap_phoi_vua.csv` | Vữa xi măng / vữa bê tông theo mác → xi măng, cát, đá, nước (ước tính, cần đối chiếu Phụ lục VII) |

Cách gán: (1) từ điển người dùng; (2) luật từ khoá chọn họ công việc cụ thể nhất; (3) thuộc tính đọc từ mô tả (cấp đất, rộng, sâu, cao,
tiết diện, đường kính, chiều dày, mác, gầu, tải xe, cự ly, độ chặt, bơm/trộn tại chỗ, loại ván khuôn…) hoặc truyền từ mô hình lọc đúng lớp
(mô tả "≤6m" là lớp ≤6m). Còn nhiều mã, thiếu thông tin, mã tạm tính, hoặc chỉ khớp gần đúng → **CẦN CHỌN** kèm 2–3 mã gợi ý.
Mác bê tông/vữa, đường kính thép, độ dày tôn chọn **vật tư** trong hao phí, không đổi mã hiệu.
Mã thoát `doichieu`: 0 không có dòng khác mã, 3 có dòng KHÁC MÃ cần xem.

## Dự toán sơ bộ phần kiến trúc (`nhaxuong dutoan`)

Bóc khối lượng kiến trúc **từ chính mô hình** mà bản vẽ đọc (tường, cửa, phòng, nền, mái, máng, ống), gán mã bằng bảng tra định mức,
điền đơn giá từ công bố giá, tính VL/NC/M và tổng hợp chi phí theo TT 36/2026/TT-BXD. Phần kết cấu tính sau mốc 8 (khi có tiết diện).

```bash
dotnet run --project src/NhaXuong.Cli -- dutoan mau/mau1_thep_1nhip_24x72.json --phan kientruc --xuat ket_qua/mau1_DU-TOAN-KT.xlsx \
    --bang-gia du_lieu/gia/bang_gia_chung.csv --gia-bo-sung bao_gia_cong_ty.csv

# Xuất cấu hình (tỷ lệ chi phí, trát/bả/sơn, ốp WC, nền…) và bảng đơn giá nhân công/ca máy để sửa
dotnet run --project src/NhaXuong.Cli -- dutoan --xuat-cau-hinh du_lieu/du_toan
```

| Đầu ra | Nội dung |
|---|---|
| `<tên>.xlsx` | Sheet **Tong hop** (kinh phí: VL, NC, M, T, chi phí chung, không xác định KL, TL, G, GTGT, Gxd, nhà tạm, bằng chữ); **Du toan chi tiet** (mã hiệu, nội dung, đơn vị định mức, khối lượng, đơn giá, thành tiền, **dòng diễn giải** khối lượng, cột đánh dấu); **Don gia chi tiet** (phân tích đơn giá từng mã); **Phan tich vat tu**; **Tong hop vat tu** (giá nhập một chỗ, chữ xanh); **Can bo sung**; **Thong so** |
| `<tên>_nhap_G8.xlsx` | STT, Mã hiệu, Nội dung, Đơn vị (định mức), Khối lượng, diễn giải – để nhập khối lượng vào G8 |
| `<tên>_can_chon.csv` | Dòng CẦN CHỌN / THIẾU MÃ: điền `chon_ma` rồi `nhaxuong dinhmuc chon <tệp>`, chạy lại `dutoan` |
| `<tên>_bao_cao.txt` | Tóm tắt, dòng thiếu mã/giá, giả định bóc khối lượng |

Mọi thành tiền trong Excel là **công thức**: sửa đơn giá ở `Tong hop vat tu` hoặc tỷ lệ ở `Tong hop` thì cả bảng tự tính lại.
Đánh dấu: **CẦN CHỌN MÃ** (ô vàng, đang tạm tính bằng mã tạm tính / gợi ý 1), **THIẾU MÃ** (ô đỏ, chưa tính tiền), **THIẾU GIÁ: <mã vật tư>** (ô đỏ, vật tư đó tính 0).

Tuỳ chọn: `--bang-gia`, `--tinh`, `--khu-vuc` (như `dinhmuc`), `--gia-bo-sung <csv: ma,ten,don_vi,gia,nguon>` (chỉ lấp vật tư công bố giá không có),
`--don-gia-nc-may <csv>` (mặc định bảng **giả lập** nhúng sẵn – thay bằng đơn giá nhân công, giá ca máy tỉnh công bố), `--cau-hinh <json>`, `--bang-tra`, `--du-lieu`.

## Cấu trúc solution

```
NhaXuong.sln
├─ src/NhaXuong.Core        netstandard2.0 – nạp được trong AutoCAD đời cũ (.NET Framework 4.8) và AutoCAD/Revit 2025+ (.NET 8)
│  ├─ MoHinh/               Lớp dữ liệu: CongTrinh, KhoiNha, CauTruc, KhoiVanPhong, CauKien (cột, dầm, kèo, sàn, tường, cửa, mái)
│  ├─ QuyTac/               Đặt tên trục, chia bước, dựng lưới, khe nhiệt, bố trí cột, DungMoHinh (điểm vào)
│  ├─ KiemTra/              Kiểm tra dữ liệu nhập, thông báo tiếng Việt kèm đường dẫn ô
│  ├─ LuuTru/               Đọc/ghi JSON có phiên bản schema
│  ├─ QuyTac/BoTriKienTruc*  Tường bao, vách, văn phòng, tự bố trí + kiểm tra cửa, mã cửa, nền, ký hiệu mặt cắt/đứng,
│  │                         mái (BoTriKienTruc.Mai: mặt mái, máng xối, ống thoát nước, cửa trời, tấm lấy sáng, cao độ, khe hở cầu trục)
│  └─ CauHinh/              quy_tac_thiet_ke.json, kien_truc.json (nhúng sẵn): bước quy chuẩn, giới hạn khe nhiệt kèm nguồn TCVN, quy tắc kiến trúc
├─ src/NhaXuong.Drawing     net48 + net8.0 (netDxf chỉ phát hành cho net48/net6+)
│  ├─ TrungGian/            Lớp vẽ trung gian: đường, đa tuyến, chữ, kích thước, tô, block, tờ giấy
│  ├─ BoGhi/                IBoGhiBanVe + BoGhiDxf (netDxf). Bộ ghi AutoCAD API sau này dùng cùng giao diện
│  ├─ BoCuc/                Đo chữ theo số đo Arial, tự kiểm tra chồng chữ/đè kích thước/tràn khung
│  ├─ BanVe/                ToGiay, MatBangCoSo, MatBangDinhVi, MatBangKienTruc (cả nhà / từng tầng văn phòng), BangThongKeCua,
│  │                         MatBangMai, HinhDungCoSo (cao độ, ghi chú vật liệu, ký hiệu chi tiết), MatDung, MatCat
│  └─ CauHinh/              chuan_ban_ve.json, thu_vien_cua.json (nhúng sẵn): layer, chữ, dim, khổ giấy, khung tên, block cửa
├─ src/NhaXuong.DuToan      netstandard2.0 – Gia/: đọc công bố giá (Excel, CSV, PDF), nhận diện bảng, khớp vật tư định mức, kho giá nhiều kỳ
│  ├─ DinhMuc/              Bảng tra mã định mức, đọc thuộc tính công việc, gán mã, hao phí + đơn giá vật liệu, đối chiếu G8, nhập định mức
│  └─ CauHinh/              vat_tu_dinh_muc.csv (danh mục vật tư + luật từ khoá), ma_dinh_muc.csv, hao_phi_dinh_muc.csv, cap_phoi_vua.csv
├─ src/NhaXuong.DuToan.MoHinh  netstandard2.0 – dự toán từ mô hình: BocKhoiLuong/ (bóc khối lượng kiến trúc + diễn giải), LapDuToan/ (gán mã,
│  │                         đơn giá VL/NC/M, tổng hợp chi phí), Xuat/ (Excel kiểu G8 bằng ClosedXML, tệp nhập G8)
│  └─ CauHinh/              du_toan_kien_truc.json (tỷ lệ chi phí TT 36/2026, hoàn thiện, nền, mái), don_gia_nhan_cong_may.csv (GIẢ LẬP)
├─ src/NhaXuong.Cli         net8.0 – lệnh `nhaxuong`
├─ tests/NhaXuong.Tests     xUnit – chia trục, đặt tên trục, kiểm tra dữ liệu, bố trí cột, khe nhiệt, bản vẽ
├─ tests/NhaXuong.DuToan.Tests  xUnit – nhập công bố giá, gán mã định mức; TepMau/ chứa tệp giả lập (công bố giá, dự toán G8, định mức)
├─ tests/NhaXuong.DuToan.MoHinh.Tests  xUnit – khối lượng kiểm tra bằng tính tay, gán mã theo thuộc tính mô hình, đơn giá, tổng hợp, Excel
├─ mau/                     3 mô hình mẫu + ket_qua/ (DXF, PNG; du_toan_kt/: dự toán KT 3 mẫu); dinh_muc/: bảng công việc mẫu,
│                            dự toán G8 giả lập, báo giá bổ sung giả lập, ket_qua/ gán mã
└─ tools/ve_png.py          Render DXF → PNG để soát bản vẽ
```

Các mốc sau dự kiến thêm `NhaXuong.Structural`, `NhaXuong.Etabs`, `NhaXuong.Revit`, `NhaXuong.AutoCAD`.

## Thay chuẩn công ty

Sao chép `src/NhaXuong.Drawing/CauHinh/chuan_ban_ve.json`, sửa tên layer, màu, kiểu nét, cỡ chữ, thông tin công ty và người ký trong `khungTen`,
rồi chạy với `--chuan-ban-ve <tep_cua_ban.json>`. Tương tự với `src/NhaXuong.Core/CauHinh/quy_tac_thiet_ke.json` và `--quy-tac`,
`src/NhaXuong.Core/CauHinh/kien_truc.json` và `--quy-tac-kien-truc` (mốc 3 thêm các mục `mai` – độ dốc tối thiểu theo loại tôn,
`mangXoi` – căn cứ bố trí ống thoát nước, `cauTruc` – bảng Hk/B1 và khe hở tối thiểu, `tietDienSoBo` – tiết diện kèo vẽ sơ bộ,
`matDung` – hoàn thiện và màu mặc định, `cauTao` – các lớp nền/mái/tường, `matCat` – giằng cột, ghi chú chung).
Mốc 4 thêm mục `cauThang`: giới hạn h, b, 2h + b, góc dốc, thông thuỷ, lan can theo 3 nhóm `VanPhong` / `CongNghiep` / `DocDung`
(kèm nguồn, kỹ sư đối chiếu), kích thước mặc định, tiết diện sơ bộ bản thang / dầm chiếu nghỉ / limông và ghi chú cấu tạo thang.

**Block cửa của công ty:** sao chép `src/NhaXuong.Drawing/CauHinh/thu_vien_cua.json`, với loại cửa cần thay điền
`"tepDxf": "block_cua.dxf", "tenKhoi": "CUA_CUON", "rongGoc": 1000, "dayGoc": 200` (đường dẫn tương đối so với tệp cấu hình;
block vẽ với gốc tại tâm cửa trên tim tường, X dọc tường, Y về phía cánh mở), rồi chạy với `--thu-vien-cua <tep.json>`.
Mỗi mã cửa là một block `NX_CUA_<mã>`, sửa block đó trong AutoCAD là đổi tất cả cửa cùng mã.
