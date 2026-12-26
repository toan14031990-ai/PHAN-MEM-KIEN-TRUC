# ARCHITECTURAL DESIGN - NT dùng với AutoCAD – hướng dẫn build, cài đặt, sử dụng (mốc 13)

Lệnh **NHAXUONG** trong AutoCAD mở hộp thoại nhập liệu tiếng Việt, rồi vẽ thẳng **bộ hồ sơ kiến trúc** (và tuỳ chọn **bộ kết cấu**)
vào bản vẽ đang mở: hình ở model space đúng kích thước thật, mỗi tờ một layout khổ giấy thật có khung tên và viewport đúng tỷ lệ.
Bộ bản vẽ sinh từ cùng mô hình và cùng mã với lệnh dòng lệnh `nhaxuong xuat` / `hosokc`, nên khớp với PDF / DXF.

> Kết quả là hồ sơ hỗ trợ thiết kế. Kỹ sư có chứng chỉ kiểm tra và ký trước khi phát hành.

## 1. Phiên bản AutoCAD mục tiêu

| AutoCAD | Mã | .NET | Gói build | Trạng thái |
|---|---|---|---|---|
| **2025** | R25.0 | .NET 8 | `build.ps1` (mặc định, gói NuGet `AutoCAD.NET` 25.0.1) | **mục tiêu chính** |
| 2026 | R25.1 | .NET 8 (bản cập nhật có .NET 10) | dùng chung gói 2025, hoặc `build.ps1 -AutoCAD 2026` | nạp được (cùng dòng R25) |
| 2027 | R26.0 | .NET 10 | dùng chung gói 2025, hoặc `build.ps1 -AutoCAD 2027` (cần .NET SDK 10) | Autodesk cho nạp plugin .NET 8; **chưa thử** |
| 2024 trở về trước | ≤ R24.3 | .NET Framework 4.8 | không hỗ trợ ở mốc này | – |

Kho NhaPho (để lấy phiên bản mặc định "như NhaPho") không có trong dự án, nên chọn AutoCAD 2025 / .NET 8: bản thấp nhất chạy .NET mới,
và cùng một DLL nạp được trên 2025–2027. Nếu NhaPho nhắm bản khác, đổi tham số `-AutoCAD` của `build.ps1`.

## 2. Build (trên máy Windows, không cần cài AutoCAD)

Cần: Windows 10/11 x64, [.NET SDK 8](https://dotnet.microsoft.com/download) (hoặc mới hơn). Mở PowerShell tại thư mục kho:

```powershell
.\build.ps1              # build Release cho AutoCAD 2025, đóng gói dist\NhaXuong.bundle + dist\NhaXuongHopThoai
.\build.ps1 -KiemThu     # chạy toàn bộ test (NhaXuong.Tests + NhaXuong.Structural.Tests) trước khi đóng gói
.\build.ps1 -AutoCAD 2027
.\build.ps1 -AcadDir "C:\Program Files\Autodesk\AutoCAD 2025"   # biên dịch với DLL của AutoCAD đã cài thay cho gói NuGet
```

Nếu PowerShell chặn script: `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned` (một lần), hoặc chạy
`powershell -ExecutionPolicy Bypass -File .\build.ps1`.

Kết quả:

```
dist\NhaXuong.bundle\PackageContents.xml          gói tự nạp (Autoloader) cho R25.0–R26.0
dist\NhaXuong.bundle\Contents\<bản>\R21 | R25\NhaXuong.AutoCAD.dll   plugin + thư viện (Core, Drawing, Structural, UngDung, GiaoDien, netDxf, PDFsharp…)
dist\NhaXuongHopThoai\NhaXuongHopThoai.exe        hộp thoại chạy độc lập (không cần AutoCAD), xuất bộ DXF
```

Gói **không** chứa DLL của AutoCAD (chỉ tham chiếu khi biên dịch).

## 3. Cài đặt / gỡ

Đóng AutoCAD rồi chạy:

```powershell
.\caidat.ps1                    # cho người dùng hiện tại: %APPDATA%\Autodesk\ApplicationPlugins\NhaXuong.bundle
.\caidat.ps1 -TatCaNguoiDung    # cho mọi người dùng (PowerShell "Run as administrator"): %ProgramData%\Autodesk\ApplicationPlugins
.\caidat.ps1 -GoBo              # gỡ
```

Mở AutoCAD: dòng lệnh in *"ARCHITECTURAL DESIGN - NT … đã nạp…"*. Cài cho người dùng hiện tại thì lần đầu AutoCAD có thể hỏi về tệp chưa tin cậy
(SECURELOAD) – chọn **Always load**. Cài cho mọi người dùng thì thư mục `%ProgramData%\Autodesk\ApplicationPlugins` là thư mục tin cậy sẵn.

Không muốn cài: gõ `NETLOAD` và chọn `dist\NhaXuong.bundle\Contents\<bản>\R21\NhaXuong.AutoCAD.dll` (AutoCAD 2025 trở lên: `R25`). Nạp kiểu này thì không tự cập nhật.

### Bộ cài gửi cho người khác và tự cập nhật

Người dùng chỉ cần `NhaXuong_CaiDat.exe` (một tệp, không cần quyền quản trị, không cần .NET SDK): bấm **Cài đặt**, mở AutoCAD, gõ `NHAXUONG`.
Gỡ trong *Settings → Apps* của Windows.

- Mở AutoCAD là plugin đọc `latest.json` ở <https://github.com/toan14031990-ai/an-update/tree/main/nhaxuong> (sau đó 6 giờ hỏi lại một lần). Có bản mới
  thì tải ngầm, đối chiếu SHA-256, đặt vào `Contents\<bản mới>` cạnh bản đang chạy. Khi AutoCAD đóng, `PackageContents.xml` được thay để trỏ sang bản
  mới; lần mở sau chạy bản mới. Tải lỗi hay tệp hỏng thì bản cũ giữ nguyên.
- Kho `an-update` là kho công khai dùng chung với ANDROMEDA, nên kho mã nguồn để Private vẫn cập nhật được. Ai có đường dẫn cũng tải được bộ cài, nhưng
  phải đăng nhập mới dùng được.
- Bộ cài và plugin thêm đúng thư mục `NhaXuong.bundle` vào danh sách tin cậy của AutoCAD (`TRUSTEDPATHS`), để AutoCAD không hỏi lại sau mỗi lần cập nhật.
- Máy có Revit 2026 thì add-in Revit được cài và cập nhật theo cùng gói (`Contents\<bản>\Revit2026`); máy không có Revit thì bỏ qua. Revit hỏi add-in chưa ký số thì chọn **Always Load**.
- Bộ cài chưa ký số: Windows có thể hiện *Windows protected your PC*, bấm **More info → Run anyway**.

**Phát hành bản mới** (máy có .NET SDK 8, `ma_ung_dung.txt` ở thư mục gốc, và bản clone của `an-update`):

```powershell
.\phathanh.ps1 -PhienBan 0.15.0 -GhiChu "Có gì mới" -KhoPhatHanh ..\an-update        # chạy test, đóng gói, chưa đẩy lên
.\phathanh.ps1 -PhienBan 0.15.0 -GhiChu "Có gì mới" -KhoPhatHanh ..\an-update -Day   # phát hành: các máy bắt đầu nhận bản mới
```

Máy chỉ nhận bản có số lớn hơn. Lỡ phát hành bản lỗi thì phát hành lại mã cũ với số mới lớn hơn. Bản lỗi tới mức AutoCAD không nạp được plugin thì
máy đó không tự sửa được, phải chạy lại bộ cài; vì vậy cài thử trên một máy trước khi thêm `-Day`.

## 4. Sử dụng

| Lệnh | Việc |
|---|---|
| `NHAXUONG` | Hộp thoại → vẽ bộ bản vẽ vào bản vẽ đang mở |
| `TRICHCHITIET` (gõ tắt `TCT`) | Khoanh một chỗ trên bản vẽ → vẽ thêm tờ chi tiết của chỗ đó |
| `NHAXUONG_TAIKHOAN` | Xem tài khoản đang dùng, hạn dùng, đăng xuất |
| `NHAXUONG_CAPNHAT` | Xem phiên bản đang dùng, hỏi bản mới ngay |
| `NHAXUONG_DWG` | Hộp thoại → ghi mỗi bộ ra một tệp DWG riêng (không đụng bản vẽ đang mở) |
| `NHAXUONG_CHUAN` | Chỉ nạp layer, kiểu nét, kiểu chữ, kiểu kích thước theo chuẩn trình bày vào bản vẽ đang mở |

### Đăng nhập

Lần đầu gõ lệnh, phần mềm hỏi đăng nhập bằng tài khoản Google (trang mở bằng Google Chrome; máy chưa có Chrome thì phần mềm hỏi cài hoặc dùng trình duyệt khác), sau đó máy nhớ. Máy chủ và danh sách người dùng chung với
ANDROMEDA: người mới có 10 ngày dùng thử; gia hạn, khoá từng người ở <https://an-proxy.toan14031990.workers.dev/admin>.

- Khoá có tác dụng trong vòng 1 giờ (AutoCAD đang mở hỏi lại máy chủ mỗi giờ khi gõ lệnh). Mất mạng thì dùng tiếp được tối đa 3 ngày từ lần xác nhận cuối.
- Phiên lưu ở `%APPDATA%\NhaXuong\tai_khoan.dat`, mã hoá theo tài khoản Windows.
- Trước khi build phải có `ma_ung_dung.txt` ở thư mục gốc (giá trị `APP_TOKEN` trong `may_chu/wrangler.toml` của kho andromeda). Tệp này không đưa lên kho.

### Hộp thoại

![Giao diện gọn](mau/ket_qua_moc13/00_giao_dien_gon.png)

Mở lên là **giao diện gọn**: một trang với các số cơ bản của nhà xưởng (kích thước, số tầng, lưới cột, mái, tường, cửa). Ô cửa, ô nhịp để trống thì
phần mềm tự chọn và ghi cỡ đang dùng bên cạnh. Nút **Thông số đầy đủ…** mở mọi trang mô tả dưới đây, **Về giao diện gọn** để quay lại; số đã nhập giữ nguyên.

Bên phải là **tờ tổng hợp**: mặt bằng, mặt đứng dọc, mặt đứng đầu hồi và mặt cắt ngang trên cùng một tờ. Sửa số ở bên trái là cả bốn hình vẽ lại.
Nhà nhiều tầng: chọn mặt bằng từng tầng ở ô **Xem trước**; các hình riêng lẻ khác (mặt cắt dọc, mặt bằng mái…) cũng ở đó.

**Tường bao ngoài**: nhập chiều dày × chiều cao phần xây (mặc định 220 × 1100), rồi chọn phía trên là **Tôn** hoặc **Panel** (mặc định panel EPS dày 50).

![Hộp thoại](mau/ket_qua_moc13/01_mau_mo_ta.png)

- **Mẫu & mô tả**: chọn một trong 13 mẫu xưởng (nhấp đúp để nạp), hoặc viết mô tả bằng chữ, ví dụ
  *"xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi"* → **Đọc mô tả → điền các ô**. Ô kết quả cho biết mỗi ô
  lấy từ đoạn chữ nào, ô nào là mặc định; phần chưa hiểu được báo "CHƯA HIỂU", phần mềm không đoán. Đánh dấu "Bắt đầu từ mẫu đang chọn"
  để mô tả chỉ ghi đè các ô được nhắc tới.
- **Công trình, Khối nhà, Cầu trục, Văn phòng, Kiến trúc, Mái, Cầu thang, Kết cấu, Rà soát**: **mọi thông số** của tệp mô hình,
  nhãn tiếng Việt, đơn vị, gợi ý (rê chuột lên ô để xem cả tên ô trong JSON). Ô nền vàng nhạt là ô *được để trống* – phần mềm tự chọn
  theo cấu hình. Nhóm có ô **"Có khai báo"**: bỏ đánh dấu = để phần mềm tự bố trí. Danh sách (cầu trục, cửa, vách, cầu thang, phòng,
  móng…) có nút Thêm / Sao chép / Xoá mục. Số nhập dấu phẩy hay dấu chấm đều được; danh sách nhịp, bước: `24000; 24000` hoặc `24000 + 30000`.
- **Xem trước** (bên phải): mặt bằng định vị, kiến trúc, từng tầng văn phòng, mái, mặt đứng, mặt cắt – vẽ lại sau mỗi lần sửa
  (lăn chuột phóng, kéo dời, nhấp đúp vừa khung). Dưới là **kết quả kiểm tra**: tóm tắt mô hình, lỗi / cảnh báo; nhấp đúp một dòng lỗi
  để nhảy tới ô cần sửa (ô lỗi tô hồng). Còn lỗi thì nút vẽ bị khoá.
- **Mới / Mở… / Lưu / Lưu thành…** (Ctrl+O, Ctrl+S): phương án là tệp mô hình `.json` – đúng tệp của dòng lệnh `nhaxuong`, nên mở được
  mọi tệp trong `mau/`, và tệp lưu từ hộp thoại dùng được cho `nhaxuong xuat / hosokc / rasoat / ...`. F5: kiểm tra lại.
- **Tuỳ chọn vẽ** (dưới cùng): bộ kiến trúc / bộ kết cấu (có thể thiết kế tiết diện TCVN 5575 / 5574 trước, như `hosokc`), khổ giấy,
  mỗi tờ một layout, giữ định nghĩa có sẵn, ghi đè layout trùng tên, tệp chuẩn trình bày và thư viện block cửa của công ty.

Nhấn **Vẽ vào bản vẽ** → chọn điểm đặt (Enter = (0,0) với bản vẽ trống, hoặc bên phải phần đã vẽ) → AutoCAD vẽ, tạo layout
`KT-01…` (`KC-01…`), in tóm tắt, kết quả tự kiểm tra trình bày, rồi ZOOM E. Bộ kết cấu đặt bên dưới bộ kiến trúc trong model space.
Phương án và tuỳ chọn được giữ trong phiên AutoCAD: gõ lại NHAXUONG thấy đúng thông số lần trước.

### Dời cửa đi, thang bộ ngay trên khung xem

Trên mặt bằng tầng 1, bấm giữ cửa cuốn, kéo sang gian khác rồi thả. Cửa tự cân giữa hai trục của gian; cửa sổ, mái hiên, ram dốc, mặt đứng,
mặt cắt vẽ lại theo. Gian không đặt được thì có dòng báo và cửa giữ chỗ cũ. Nút **Trả về chỗ cũ** bỏ mọi chỗ đã kéo.

- **Cửa đi thường**: kéo dọc tường hoặc sang mặt khác. Thả gần giữa gian thì cửa vào đúng giữa hai trục, thả lệch thì cửa đứng ở chỗ thả.
- **Thang bộ**: kéo cả buồng thang sang gian khác ở hai mặt dọc nhà, trên mặt bằng tầng nào cũng được. Cửa và cửa sổ của thang theo ở mọi tầng.
  Hai thang quá gần nhau hoặc vượt khoảng cách thoát nạn thì phần mềm vẫn dời và nhắc.
- **Mặt cắt**: A-A (cắt dọc), B-B (cắt ngang) tự đi qua thang bộ, cửa cuốn. Kéo ký hiệu chữ A, B ở mép ngoài mặt bằng để dời đường cắt;
  đã dời thì đường cắt đứng ở đó, không tự chạy theo thang nữa. Nút **Thêm mặt cắt**: chọn cắt ngang hay cắt dọc nhà, bấm vào chỗ cần cắt
  trên mặt bằng; C-C, D-D… hiện ngay trên tờ tổng hợp và có tờ riêng khi xuất. Bấm (không kéo) vào ký hiệu để xem riêng, đổi hướng nhìn, xoá.
- **Cửa sổ** không kéo được, tự bố trí lại theo cửa và thang.

### Trích chi tiết

Trong AutoCAD, sau khi đã vẽ bộ bản vẽ bằng `NHAXUONG`:

1. Gõ `TCT`. Bấm hai góc của khung quanh chỗ cần chi tiết; muốn khoanh tròn thì gõ `T` rồi bấm tâm và bán kính.
2. Khoanh được trên mọi hình gắn với vị trí thật của nhà, ở tab Model hoặc ngay trên layout: mặt bằng, mặt đứng, mặt cắt, mái, trần đèn, tổng thể, khu vệ sinh; mặt bằng móng, cột, sàn, mái và khung ngang, hệ giằng của bộ kết cấu. Tờ chi tiết điển hình, sơ đồ tính, bảng và phần tự vẽ thêm thì không. Vùng khoanh từ 200 mm đến 15 m.
3. Phần mềm đặt ký hiệu ở chỗ khoanh và vẽ thêm tờ `CT-01` gồm mặt bằng, mặt đứng, mặt cắt. Gõ `U` để bỏ.

Bản vẽ do phiên bản cũ vẽ chưa mang dữ liệu công trình: vẽ lại một lần bằng `NHAXUONG` rồi trích.

Trên hộp thoại: bấm **Trích chi tiết**, chọn khung hay vòng tròn, kéo chuột quanh chỗ cần chi tiết. Chi tiết nằm trong phương án, bộ bản vẽ vẽ ra có luôn tờ này. Muốn bỏ: mở chi tiết đó trong ô xem trước, bấm **Trích chi tiết**, chọn Xoá.

### Nhập lại bản vẽ đã sửa tay

Sửa mặt bằng, mặt đứng hoặc mặt cắt trong AutoCAD, lưu tệp, mở lại đúng phương án đã dùng để xuất rồi nhấn **Nhập CAD đã sửa tay…**
và chọn tệp **DWG hoặc DXF**. Phần mềm liệt kê các chỗ sửa đọc được; bỏ dấu chọn chỗ không muốn nhận, nhấn **Áp dụng**. Mọi hình
vẽ lại từ cùng một mô hình nên mặt bằng, mặt đứng, mặt cắt khớp nhau. **Khối lượng, dự toán, tiến độ, kết cấu cũng tính lại theo bản vẽ đã sửa**
ở lần xuất sau đó.

- Nhận được: dời, thêm, xoá, đổi kích thước **cửa** (mặt bằng và mặt đứng); dời, thêm, xoá **cột**; **vách ngăn** kẻ thêm, dời, xoá;
  dời **trục**; sửa **cao độ** trên mặt đứng, mặt cắt.
- Hai hình sửa cùng một chỗ mà khác nhau: vị trí trên mặt bằng lấy theo mặt bằng, chiều cao lấy theo mặt đứng, và có dòng báo.
- Nét phần mềm chưa hiểu (chữ ghi thêm, hình vẽ tự do…) được liệt kê kèm toạ độ. Bản vẽ xuất lại **không có** các nét này.
- Kéo trục (STRETCH) ở xưởng nhiều tầng: thang thoát nạn giữ nguyên ô, cửa của tầng đã kéo giữ đúng chỗ trên bản vẽ. Dời vách buồng thang
  trên một tầng thì thang bên trong và mọi tầng đổi theo; vách dời hẹp quá (vế thang dưới 1200 hoặc thang không còn lọt) thì giữ như cũ và có cảnh báo.
- Nên lưu bản vẽ mới ra tệp khác, giữ lại tệp đã sửa tay.
- Kéo **nhịp**: cột đầu hồi giữ đúng chỗ, đúng số lượng trên bản vẽ; nhịp cầu trục đổi theo. Vách, cửa khai theo trục đi theo trục.
- Phương án đã thiết kế tiết diện mà sửa trục, cao độ, cột hoặc vách buồng thang: phần mềm tự tính lại tiết diện, móng khi nhấn **Áp dụng** và báo
  nếu còn cấu kiện không đạt.
- Không nhận: cỡ cột, tường bao dời riêng, vách kính, số kích thước gõ đè, sửa trên bản vẽ kết cấu.
- Bản vẽ xuất kèm *Thiết kế tiết diện trước* mà mở lại phần mềm mới nhập thì phải tính lại tiết diện; xưởng nhiều tầng lớn có thể mất vài phút.

Dòng lệnh: `nhaxuong dongbo <phuong_an.json> --cad <tep.dwg|dxf> -o <moi.json> [--ve <thu_muc>] [--chi-xem] [--bo 1,3]`.

### Chuẩn công ty (layer, kiểu chữ, kiểu dim, block)

- Layer, kiểu nét, kiểu chữ (Arial TTF, hệ số rộng), kiểu kích thước (`NX_KT`, `NX_KT_200`… DIMSCALE = mẫu số tỷ lệ, mũi tên
  ArchTick), khung tên: tệp `chuan_ban_ve.json` (mặc định nhúng trong phần mềm; chọn tệp của công ty ở ô *Chuẩn trình bày công ty*).
- **Bản vẽ tạo từ mẫu DWT của công ty**: để đánh dấu *"Giữ layer / kiểu chữ / kiểu dim / block có sẵn"* (mặc định) thì định nghĩa
  trùng tên đã có trong bản vẽ được giữ nguyên (màu, nét, font, kiểu dim, block cửa…), phần mềm chỉ thêm cái còn thiếu. Bỏ đánh dấu
  thì phần mềm đặt lại theo chuẩn trình bày.
- Block cửa của công ty: ô *Thư viện block cửa* (như `--thu-vien-cua` của dòng lệnh) – tệp `thu_vien_cua.json` trỏ tới tệp chứa block
  (lấy một block theo tên, hoặc cả tệp). Plugin AutoCAD đọc được cả **DWG và DXF** (`WblockCloneObjects` / `Database.Insert`);
  bộ ghi DXF và chương trình độc lập chỉ đọc DXF.
- Layout: máy in *DWG To PDF.pc3*, khổ *ISO full bleed* theo khổ giấy, mm, *monochrome.ctb*; viewport khoá tỷ lệ (Display locked), layer
  `KT-VIEWPORT` không in.

## 5. Chạy hộp thoại không cần AutoCAD

`dist\NhaXuongHopThoai\NhaXuongHopThoai.exe [phuong_an.json]`: cùng hộp thoại; nút **Xuất bộ DXF…** ghi mỗi bộ một tệp DXF nhiều layout
(mở bằng AutoCAD và lưu DWG). Dùng để soạn phương án trên máy chưa có AutoCAD.

## 6. Kiến trúc mã

```
NhaXuong.Core/GiaoDien      NutTruong (cây ô dựng bằng phản chiếu trên CongTrinh), NhanTruong + CauHinh/nhan_truong.json
                            (nhãn tiếng Việt mọi ô, nhãn lựa chọn, chia trang), PhuongAnNhap (mở / lưu / mẫu / mô tả / kiểm tra)
NhaXuong.Drawing/BoGhi      IBeMatVe (giao diện mặt vẽ chung), TrinhPhatVe (đi qua tờ / bộ hồ sơ, phát lệnh vẽ),
                            BeMatDxf (netDxf), BeMatGhiLai (kiểm thử)
NhaXuong.UngDung            LapBoBanVe (phương án → bộ KT / KC như lệnh xuat / hosokc), XemTruoc
NhaXuong.GiaoDien           HopThoaiNhaXuong (WinForms), TrinhDungO (dựng ô từ cây), KhungXemTruoc + BeMatGdi (xem trước GDI+)
NhaXuong.AutoCAD            LenhNhaXuong (NHAXUONG, NHAXUONG_DWG, NHAXUONG_CHUAN), LenhTrichChiTiet (TRICHCHITIET, TCT), BeMatAutoCad (mặt vẽ AutoCAD .NET API),
                            BoGhiAutoCad (IBoGhiBanVe → DWG), PackageContents.xml
NhaXuong.HopThoai           NhaXuongHopThoai.exe (hộp thoại độc lập)
```

Bộ ghi DXF, lớp vẽ AutoCAD và khung xem trước dùng **cùng** `TrinhPhatVe` → `IBeMatVe`. Test `TrinhPhatVe_QuaMatVeDxf_GiongBoGhiDxfCu`
và `TrinhPhatVe_BoHoSo_GiongBoGhiHoSoDxfGop` chứng minh: phát qua giao diện chung ra tệp DXF giống hệt bộ ghi cũ (cùng số thực thể theo
từng loại, layer, layout, block, kiểu kích thước) – nên AutoCAD nhận đúng bộ lệnh vẽ mà DXF đang dùng.

## 7. Khi gặp lỗi

| Hiện tượng | Cách xử lý |
|---|---|
| Gõ NHAXUONG báo *Unknown command* | Plugin chưa nạp: kiểm tra thư mục `ApplicationPlugins\NhaXuong.bundle`, hoặc NETLOAD tệp DLL. AutoCAD ≤ 2024 không nạp được. |
| *Could not load file or assembly* khi NETLOAD | Chạy `caidat.ps1` (có Unblock-File), hoặc chuột phải từng DLL → Properties → Unblock. |
| Layout có khung tên nhưng viewport trống | Mở layout một lần (AutoCAD khởi tạo khung nhìn), REGEN. Ghi lại phiên bản AutoCAD và gửi nhóm phát triển. |
| Khổ giấy layout không đúng | Máy in DWG To PDF thiếu khổ ISO full bleed tương ứng: dòng lệnh báo, khổ giữ mặc định; chỉnh trong Page Setup. |
| Chữ tiếng Việt lỗi font | Kiểu chữ NX_CHU dùng arial.ttf; nếu bản vẽ mẫu công ty có NX_CHU dùng font SHX, bỏ "Giữ … có sẵn" hoặc sửa kiểu chữ. |

Báo lỗi kèm: phiên bản AutoCAD, nội dung dòng lệnh sau khi vẽ, tệp phương án `.json`.
