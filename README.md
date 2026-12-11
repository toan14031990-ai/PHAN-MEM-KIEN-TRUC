# PHẦN MỀM THIẾT KẾ KIẾN TRÚC – NHÀ XƯỞNG

Phần mềm hỗ trợ thiết kế nhà xưởng công nghiệp (khung thép tiền chế, khung BTCT, có cầu trục, có thể kèm khối văn phòng).
Người dùng mô tả công trình bằng một tệp JSON; phần mềm dựng **một mô hình công trình trung tâm** rồi sinh mọi đầu ra từ đó,
nên bản vẽ, tính toán, mô hình ETABS/Revit và khối lượng luôn khớp nhau.

> Kết quả là công cụ hỗ trợ thiết kế. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.

**Mốc 1:** mô hình trung tâm, lưới trục, định vị cột, xuất tờ A1 *MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT* ra DXF.
**Mốc 2 – mặt bằng kiến trúc:** tường bao, vách, cửa (tự bố trí + kiểm tra), khối văn phòng nhiều tầng, nền và ngoài nhà;
xuất bộ tờ *MẶT BẰNG KIẾN TRÚC*, *MẶT BẰNG TẦNG n KHỐI VĂN PHÒNG*, *THỐNG KÊ CỬA*.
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
| `--quy-tac-kien-truc <tep.json>` | Thay cấu hình kiến trúc (tường mặc định, tự bố trí cửa, giới hạn cửa, văn phòng, nền) |
| `--thu-vien-cua <tep.json>` | Thay thư viện block cửa (dùng block DXF của công ty) |
| `--png` | Gọi `tools/ve_png.py` render ảnh PNG cạnh tệp DXF, đúng khổ giấy của từng tờ |
| `--ngay dd/MM/yyyy` | Ngày ghi trong khung tên |

Lệnh `ve` xuất cả bộ tờ: `<ten>_MB-DINH-VI.dxf`, `<ten>_MB-KIEN-TRUC.dxf`, `<ten>_MB-VP-TANG-<n>.dxf` (khi có văn phòng), `<ten>_THONG-KE-CUA.dxf`.

Mã thoát: `0` thành công · `1` sai cú pháp lệnh · `2` dữ liệu nhập có lỗi (thông báo chỉ rõ ô sai, ví dụ `khoiNha.nhip[1]`) · `3` đã xuất nhưng bước tự kiểm tra trình bày còn vấn đề.

## Tệp mô hình JSON

Đơn vị mm, cao độ so với ±0.000. Ví dụ rút gọn:

```json
{
  "schemaVersion": "1.1",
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
    "huongBac": 0                              // góc mũi tên Bắc, độ, ngược chiều kim đồng hồ
  }
}
```

Ba tệp mẫu đầy đủ nằm trong [`mau/`](mau), kết quả DXF + PNG của chúng trong [`mau/ket_qua/`](mau/ket_qua).

## Cấu trúc solution

```
NhaXuong.sln
├─ src/NhaXuong.Core        netstandard2.0 – nạp được trong AutoCAD đời cũ (.NET Framework 4.8) và AutoCAD/Revit 2025+ (.NET 8)
│  ├─ MoHinh/               Lớp dữ liệu: CongTrinh, KhoiNha, CauTruc, KhoiVanPhong, CauKien (cột, dầm, kèo, sàn, tường, cửa, mái)
│  ├─ QuyTac/               Đặt tên trục, chia bước, dựng lưới, khe nhiệt, bố trí cột, DungMoHinh (điểm vào)
│  ├─ KiemTra/              Kiểm tra dữ liệu nhập, thông báo tiếng Việt kèm đường dẫn ô
│  ├─ LuuTru/               Đọc/ghi JSON có phiên bản schema
│  ├─ QuyTac/BoTriKienTruc*  Tường bao, vách, văn phòng, tự bố trí + kiểm tra cửa, mã cửa, nền, ký hiệu mặt cắt/đứng
│  └─ CauHinh/              quy_tac_thiet_ke.json, kien_truc.json (nhúng sẵn): bước quy chuẩn, giới hạn khe nhiệt kèm nguồn TCVN, quy tắc kiến trúc
├─ src/NhaXuong.Drawing     net48 + net8.0 (netDxf chỉ phát hành cho net48/net6+)
│  ├─ TrungGian/            Lớp vẽ trung gian: đường, đa tuyến, chữ, kích thước, tô, block, tờ giấy
│  ├─ BoGhi/                IBoGhiBanVe + BoGhiDxf (netDxf). Bộ ghi AutoCAD API sau này dùng cùng giao diện
│  ├─ BoCuc/                Đo chữ theo số đo Arial, tự kiểm tra chồng chữ/đè kích thước/tràn khung
│  ├─ BanVe/                ToGiay, MatBangCoSo, MatBangDinhVi, MatBangKienTruc (cả nhà / từng tầng văn phòng), BangThongKeCua
│  └─ CauHinh/              chuan_ban_ve.json, thu_vien_cua.json (nhúng sẵn): layer, chữ, dim, khổ giấy, khung tên, block cửa
├─ src/NhaXuong.Cli         net8.0 – lệnh `nhaxuong`
├─ tests/NhaXuong.Tests     xUnit – chia trục, đặt tên trục, kiểm tra dữ liệu, bố trí cột, khe nhiệt, bản vẽ
├─ mau/                     3 mô hình mẫu + ket_qua/ (DXF, PNG)
└─ tools/ve_png.py          Render DXF → PNG để soát bản vẽ
```

Các mốc sau dự kiến thêm `NhaXuong.Structural`, `NhaXuong.Etabs`, `NhaXuong.Revit`, `NhaXuong.AutoCAD`.

## Thay chuẩn công ty

Sao chép `src/NhaXuong.Drawing/CauHinh/chuan_ban_ve.json`, sửa tên layer, màu, kiểu nét, cỡ chữ, thông tin công ty và người ký trong `khungTen`,
rồi chạy với `--chuan-ban-ve <tep_cua_ban.json>`. Tương tự với `src/NhaXuong.Core/CauHinh/quy_tac_thiet_ke.json` và `--quy-tac`,
`src/NhaXuong.Core/CauHinh/kien_truc.json` và `--quy-tac-kien-truc`.

**Block cửa của công ty:** sao chép `src/NhaXuong.Drawing/CauHinh/thu_vien_cua.json`, với loại cửa cần thay điền
`"tepDxf": "block_cua.dxf", "tenKhoi": "CUA_CUON", "rongGoc": 1000, "dayGoc": 200` (đường dẫn tương đối so với tệp cấu hình;
block vẽ với gốc tại tâm cửa trên tim tường, X dọc tường, Y về phía cánh mở), rồi chạy với `--thu-vien-cua <tep.json>`.
Mỗi mã cửa là một block `NX_CUA_<mã>`, sửa block đó trong AutoCAD là đổi tất cả cửa cùng mã.
