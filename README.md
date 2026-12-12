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
**Mốc 4 – tải trọng và tổ hợp (luồng B):** dự án `NhaXuong.Structural` lập tĩnh tải, hoạt tải, gió, cầu trục lên từng khung ngang
và tổ hợp tải trọng theo TCVN 2737:2023 (chưa giải khung); lệnh `nhaxuong taitrong` xuất Excel + CSV để kiểm tra tay.
**Mốc 6 – bộ giải nội lực khung phẳng (luồng B):** dựng sơ đồ tính khung ngang 2D từ mô hình, giải PTHH thanh (ma trận độ cứng)
cho mọi trường hợp tải, tổ hợp, bao nội lực M/N/V, chuyển vị, phản lực; lệnh `nhaxuong noiluc` xuất Excel + biểu đồ DXF/PNG.
Đã kiểm chứng với lời giải tay và với PyNite ([báo cáo](mau/ket_qua/noi_luc/BAO_CAO_KIEM_CHUNG.md)). Tiết diện mốc này là SƠ BỘ.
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
`<ten>_MB-MAI.dxf`, `<ten>_MAT-DUNG-1…4.dxf`, `<ten>_MAT-CAT-1-1.dxf`, `<ten>_MAT-CAT-2-2.dxf`, `<ten>_THONG-KE-CUA.dxf`.
Vị trí mặt cắt và hướng nhìn mặt đứng lấy đúng ký hiệu đặt trên mặt bằng kiến trúc; mọi cao độ đọc từ cùng một mô hình mái.

Mã thoát: `0` thành công · `1` sai cú pháp lệnh · `2` dữ liệu nhập có lỗi (thông báo chỉ rõ ô sai, ví dụ `khoiNha.nhip[1]`) · `3` đã xuất nhưng bước tự kiểm tra trình bày còn vấn đề.

## Tải trọng và tổ hợp

```bash
dotnet run --project src/NhaXuong.Cli -- taitrong mau/mau1_thep_1nhip_24x72.json --xuat ket_qua/
```

Xuất `ket_qua/<ten>_TAI-TRONG.xlsx` (mỗi bảng một trang: ThongSo, TinhTai, HoatTai, Gio, CauTruc, TruongHopTai, HinhHocKhung,
TaiKhung, ToHop, CanCu; các ô diễn giải có công thức Excel để kiểm tra tay) và thư mục `<ten>_TAI-TRONG_csv/` cùng nội dung.

| Tuỳ chọn | Ý nghĩa |
|---|---|
| `--xuat <tep.xlsx\|thu_muc>` | Tệp Excel đầu ra hoặc thư mục |
| `--dinh-dang xlsx\|csv\|ca-hai` | Mặc định `ca-hai` |
| `--cau-hinh-tai <tep.json>` | Thay bảng hệ số `src/NhaXuong.Structural/CauHinh/tai_trong.json` (mỗi hệ số ghi căn cứ điều khoản) |
| `--tai-trong <tep.json>` | Khai báo tải riêng, thay cho mục `taiTrong` trong tệp mô hình |

Mục tuỳ chọn `taiTrong` trong tệp mô hình (bỏ trống thì tự tính từ mô hình và cấu hình):

```json
"taiTrong": {
  "gio": { "w0": 0.83, "ciDuong": 0.8, "ciAm": -0.5, "cachLayZe": "TheoCaoDo" },
  "hoatTaiMai": 0.3,
  "tinhTaiMaiThem": 0.15,
  "cauTruc": [ { "pMax": 72, "pMin": 28, "xeCon": 21, "beRong": 5000, "khoangCachBanh": 3500, "hang": "catalogue hãng X" } ],
  "sanThaoTac": [ { "ten": "Sàn kỹ thuật", "tuTrucNgang": "2", "denTrucNgang": "4", "tuTrucDoc": "A", "denTrucDoc": "B", "caoDo": 4500, "hoatTai": 5 } ],
  "dacBiet": [ { "ten": "Xe nâng va vào cột", "phanTu": "C-A", "huong": "Ngang", "viTri": 1000, "giaTri": 50 } ]
}
```

Đơn vị: kN, m (cao độ, kích thước khai báo vẫn là mm như phần còn lại của mô hình). Tải trong trường hợp tải là giá trị tiêu chuẩn;
hệ số tổ hợp đã gồm γf × ψ. Đối chiếu với tính tay và ví dụ IBST: [mau/ket_qua/tai_trong/DOI_CHIEU.md](mau/ket_qua/tai_trong/DOI_CHIEU.md).
`python3 -I tools/kiem_tra_xlsx.py <tep.xlsx>` tính lại mọi công thức trong tệp Excel bằng LibreOffice và so với giá trị phần mềm.

## Tệp mô hình JSON

Đơn vị mm, cao độ so với ±0.000. Ví dụ rút gọn:

```json
{
  "schemaVersion": "1.2",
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
    "cauTaoNen": [ "Bê tông B20 dày 200…", "…" ]   // bỏ trống thì lấy cấu hình cauTao.nen
  }
}
```

Ba tệp mẫu đầy đủ nằm trong [`mau/`](mau), kết quả DXF + PNG của chúng trong [`mau/ket_qua/`](mau/ket_qua).

## Nội lực khung phẳng

```bash
dotnet run --project src/NhaXuong.Cli -- noiluc mau/mau1_thep_1nhip_24x72.json --xuat ket_qua/bang_noi_luc.xlsx --bieudo M,N,V --png
dotnet run --project src/NhaXuong.Cli -- noiluc --kiem-chung ket_qua/   # chạy bài mẫu có lời giải tay
```

Mặc định giải **khung điển hình** (bề rộng nhận tải lớn nhất, gần giữa nhà); `--khung 2` hoặc `--khung tat-ca` để chọn khác.
Excel gồm: ThongSo (giả thiết, liên kết, quy ước dấu), Nut, Thanh (tiết diện sơ bộ, E, A, I, khớp), NoiLucTH (N, V, M từng trường hợp
tải tại đầu/giữa/cuối mỗi thanh), BaoNoiLuc (Mmax/Mmin/Nmax/Nmin/|V|max kèm nội lực tương ứng và mã tổ hợp – TTGH I), CucTri
(cực trị theo phần tử kể cả trong thân thanh), ChuyenVi, BaoChuyenVi (TTGH II), PhanLuc (từng trường hợp + bao cho móng), CanBang.
Biểu đồ: mỗi đại lượng một tờ A1 `<ten>_BIEU-DO-M_K<khung>.dxf` – hình lớn là bao TTGH I, các hình nhỏ là từng trường hợp tải.
`--so-do` ghi thêm `<ten>_SO-DO-TINH_K<khung>.json`; `python3 tools/doi_chieu_pynite.py <tep.json>` giải lại bằng PyNite và so.

Liên kết mặc định theo loại khung trong `src/NhaXuong.Structural/CauHinh/noi_luc.json` (thép có cầu trục: chân ngàm, cột–kèo cứng;
BTCT lắp ghép: chân ngàm, kèo gác khớp; đố cửa trời chân khớp; dầm sàn văn phòng gác khớp lên cột khung). Đổi riêng trong tệp mô hình:

```json
"noiLuc": { "chanCot": "Khop", "keoCot": "Cung", "dinhCotGiua": "Khop", "damSanCotKhung": "Cung", "khung": "4" }
```

Quy ước dấu: N dương kéo; M dương căng thớ dưới của kèo/dầm, căng thớ phải (+Y) của cột; biểu đồ M vẽ về phía thớ căng.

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
│  │                         MatBangMai, HinhDungCoSo (cao độ, ghi chú vật liệu, ký hiệu chi tiết), MatDung, MatCat,
│  │                         BieuDoNoiLuc (tờ biểu đồ M/N/V, dữ liệu trung lập không phụ thuộc Structural)
│  └─ CauHinh/              chuan_ban_ve.json, thu_vien_cua.json (nhúng sẵn): layer, chữ, dim, khổ giấy, khung tên, block cửa
├─ src/NhaXuong.Structural  netstandard2.0 – tải trọng và tổ hợp theo TCVN 2737:2023
│  ├─ TaiTrong/             LapTaiTrong (khung ngang, điểm vào), TinhTinhTaiHoatTai, TinhGio, TinhCauTruc, LapToHop, KhaiBaoTaiTrong
│  ├─ NoiLuc/               SoDoTinh (nút, thanh, gối, khớp), GiaiKhung (ma trận độ cứng), DungSoDoTinh (từ mô hình + tải mốc 4),
│  │                         PhanTichNoiLuc (tổ hợp, bao, bảng), KiemChung (bài mẫu có lời giải tay)
│  ├─ Xuat/                 GhiBang: Excel .xlsx (không cần thư viện ngoài, có công thức) và CSV; GhiSoDoTinh: JSON sơ đồ + kết quả
│  └─ CauHinh/              tai_trong.json, noi_luc.json (nhúng sẵn): hệ số tải kèm điều khoản; vật liệu E, liên kết mặc định
├─ src/NhaXuong.Cli         net8.0 – lệnh `nhaxuong`
├─ tests/NhaXuong.Tests     xUnit – chia trục, đặt tên trục, kiểm tra dữ liệu, bố trí cột, khe nhiệt, bản vẽ
├─ tests/NhaXuong.Structural.Tests  xUnit – từng loại tải với số liệu tính tay, đối chiếu ví dụ IBST, tổ hợp, xuất Excel;
│                                    bộ giải: bài mẫu lời giải tay, cân bằng, đối xứng, liên kết, dựng sơ đồ 3 mẫu, bao tổ hợp
├─ mau/                     3 mô hình mẫu + ket_qua/ (DXF, PNG; tai_trong/: Excel, CSV, đối chiếu; noi_luc/: nội lực, biểu đồ, kiểm chứng)
├─ tools/ve_png.py          Render DXF → PNG để soát bản vẽ
├─ tools/kiem_tra_xlsx.py   Tính lại công thức Excel bảng tải bằng LibreOffice
└─ tools/doi_chieu_pynite.py  Giải lại sơ đồ tính bằng PyNite (PTHH độc lập) và so chuyển vị, phản lực, nội lực
```

Các mốc sau dự kiến thêm chọn tiết diện (mốc 8) trong `NhaXuong.Structural`, `NhaXuong.Etabs`, `NhaXuong.Revit`, `NhaXuong.AutoCAD`.

## Thay chuẩn công ty

Sao chép `src/NhaXuong.Drawing/CauHinh/chuan_ban_ve.json`, sửa tên layer, màu, kiểu nét, cỡ chữ, thông tin công ty và người ký trong `khungTen`,
rồi chạy với `--chuan-ban-ve <tep_cua_ban.json>`. Tương tự với `src/NhaXuong.Core/CauHinh/quy_tac_thiet_ke.json` và `--quy-tac`,
`src/NhaXuong.Core/CauHinh/kien_truc.json` và `--quy-tac-kien-truc` (mốc 3 thêm các mục `mai` – độ dốc tối thiểu theo loại tôn,
`mangXoi` – căn cứ bố trí ống thoát nước, `cauTruc` – bảng Hk/B1 và khe hở tối thiểu, `tietDienSoBo` – tiết diện kèo vẽ sơ bộ,
`matDung` – hoàn thiện và màu mặc định, `cauTao` – các lớp nền/mái/tường, `matCat` – giằng cột, ghi chú chung).

**Block cửa của công ty:** sao chép `src/NhaXuong.Drawing/CauHinh/thu_vien_cua.json`, với loại cửa cần thay điền
`"tepDxf": "block_cua.dxf", "tenKhoi": "CUA_CUON", "rongGoc": 1000, "dayGoc": 200` (đường dẫn tương đối so với tệp cấu hình;
block vẽ với gốc tại tâm cửa trên tim tường, X dọc tường, Y về phía cánh mở), rồi chạy với `--thu-vien-cua <tep.json>`.
Mỗi mã cửa là một block `NX_CUA_<mã>`, sửa block đó trong AutoCAD là đổi tất cả cửa cùng mã.
