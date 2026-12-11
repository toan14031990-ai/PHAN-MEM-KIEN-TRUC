# PHẦN MỀM THIẾT KẾ KIẾN TRÚC – NHÀ XƯỞNG

Phần mềm hỗ trợ thiết kế nhà xưởng công nghiệp (khung thép tiền chế, khung BTCT, có cầu trục, có thể kèm khối văn phòng).
Người dùng mô tả công trình bằng một tệp JSON; phần mềm dựng **một mô hình công trình trung tâm** rồi sinh mọi đầu ra từ đó,
nên bản vẽ, tính toán, mô hình ETABS/Revit và khối lượng luôn khớp nhau.

> Kết quả là công cụ hỗ trợ thiết kế. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.

**Mốc 1 (hiện tại):** mô hình trung tâm, lưới trục, định vị cột, xuất tờ A1 *MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT* ra DXF.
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
| `--ty-le 200` | Cố định tỷ lệ; bỏ trống thì tự chọn 1:100 hoặc 1:200 (tỷ lệ dự phòng 1:250, 1:500 kèm cảnh báo) |
| `--kho A1` | Khổ giấy (A0…A3 theo cấu hình) |
| `--chuan-ban-ve <tep.json>` | Thay chuẩn layer, chữ, kích thước, khung tên bằng chuẩn công ty |
| `--quy-tac <tep.json>` | Thay cấu hình quy tắc thiết kế (bước quy chuẩn, giới hạn khe nhiệt…) |
| `--png` | Gọi `tools/ve_png.py` render ảnh PNG cạnh tệp DXF |
| `--ngay dd/MM/yyyy` | Ngày ghi trong khung tên |

Mã thoát: `0` thành công · `1` sai cú pháp lệnh · `2` dữ liệu nhập có lỗi (thông báo chỉ rõ ô sai, ví dụ `khoiNha.nhip[1]`) · `3` đã xuất nhưng bước tự kiểm tra trình bày còn vấn đề.

## Tệp mô hình JSON

Đơn vị mm, cao độ so với ±0.000. Ví dụ rút gọn:

```json
{
  "schemaVersion": "1.0",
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
  "cauTruc": [ { "nhip": 1, "sucNang": 5, "nhipCauTruc": 22500, "caoDoDinhRay": 6000, "cheDoLamViec": "TrungBinh" } ],
  "khoiVanPhong": { "tuTrucNgang": "1", "denTrucNgang": "3", "tuTrucDoc": "A", "denTrucDoc": "B",
                    "soTang": 2, "chieuCaoTang": [3600] }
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

## Cấu trúc solution

```
NhaXuong.sln
├─ src/NhaXuong.Core        netstandard2.0 – nạp được trong AutoCAD đời cũ (.NET Framework 4.8) và AutoCAD/Revit 2025+ (.NET 8)
│  ├─ MoHinh/               Lớp dữ liệu: CongTrinh, KhoiNha, CauTruc, KhoiVanPhong, CauKien (cột, dầm, kèo, sàn, tường, cửa, mái)
│  ├─ QuyTac/               Đặt tên trục, chia bước, dựng lưới, khe nhiệt, bố trí cột, DungMoHinh (điểm vào)
│  ├─ KiemTra/              Kiểm tra dữ liệu nhập, thông báo tiếng Việt kèm đường dẫn ô
│  ├─ LuuTru/               Đọc/ghi JSON có phiên bản schema
│  └─ CauHinh/              quy_tac_thiet_ke.json (nhúng sẵn): bước quy chuẩn, giới hạn khe nhiệt kèm nguồn TCVN, kích thước ký hiệu cột
├─ src/NhaXuong.Drawing     net48 + net8.0 (netDxf chỉ phát hành cho net48/net6+)
│  ├─ TrungGian/            Lớp vẽ trung gian: đường, đa tuyến, chữ, kích thước, tô, block, tờ giấy
│  ├─ BoGhi/                IBoGhiBanVe + BoGhiDxf (netDxf). Bộ ghi AutoCAD API sau này dùng cùng giao diện
│  ├─ BoCuc/                Đo chữ theo số đo Arial, tự kiểm tra chồng chữ/đè kích thước/tràn khung
│  ├─ BanVe/                ToGiay (khung, khung tên, bảng), MatBangDinhVi (tờ mặt bằng định vị)
│  └─ CauHinh/              chuan_ban_ve.json (nhúng sẵn): layer, kiểu nét, kiểu chữ, cỡ chữ, kiểu dim, khổ giấy, khung tên
├─ src/NhaXuong.DuToan      netstandard2.0 – Gia/: đọc công bố giá (Excel, CSV, PDF), nhận diện bảng, khớp vật tư định mức, kho giá nhiều kỳ
│  ├─ DinhMuc/              Bảng tra mã định mức, đọc thuộc tính công việc, gán mã, hao phí + đơn giá vật liệu, đối chiếu G8, nhập định mức
│  └─ CauHinh/              vat_tu_dinh_muc.csv (danh mục vật tư + luật từ khoá), ma_dinh_muc.csv, hao_phi_dinh_muc.csv, cap_phoi_vua.csv
├─ src/NhaXuong.Cli         net8.0 – lệnh `nhaxuong`
├─ tests/NhaXuong.Tests     xUnit – chia trục, đặt tên trục, kiểm tra dữ liệu, bố trí cột, khe nhiệt, bản vẽ
├─ tests/NhaXuong.DuToan.Tests  xUnit – nhập công bố giá, gán mã định mức; TepMau/ chứa tệp giả lập (công bố giá, dự toán G8, định mức)
├─ mau/                     3 mô hình mẫu + ket_qua/ (DXF, PNG); dinh_muc/: bảng công việc mẫu, dự toán G8 giả lập, ket_qua/ gán mã
└─ tools/ve_png.py          Render DXF → PNG để soát bản vẽ
```

Các mốc sau dự kiến thêm `NhaXuong.Structural`, `NhaXuong.Etabs`, `NhaXuong.Revit`, `NhaXuong.AutoCAD`.

## Thay chuẩn công ty

Sao chép `src/NhaXuong.Drawing/CauHinh/chuan_ban_ve.json`, sửa tên layer, màu, kiểu nét, cỡ chữ, thông tin công ty và người ký trong `khungTen`,
rồi chạy với `--chuan-ban-ve <tep_cua_ban.json>`. Tương tự với `src/NhaXuong.Core/CauHinh/quy_tac_thiet_ke.json` và `--quy-tac`.
