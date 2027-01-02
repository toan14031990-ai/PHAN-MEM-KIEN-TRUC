# Quy tắc của phần mềm

- **Mở trang web bằng Google Chrome** (anh Toản chốt 23/12/2026). Mọi trang phần mềm mở ra, kể cả đăng nhập, đều qua `TrinhDuyet.MoBangChrome` (`src/NhaXuong.UngDung/TrinhDuyet.cs`), không theo trình duyệt mặc định của máy. Máy không có Chrome thì báo cho người dùng chọn. Test `TrinhDuyetTests` chặn mã mở web ở chỗ khác.
- **Nhãn hiệu của hãng khác** (anh Toản chốt 26/12/2026). Không ghép AutoCAD, DWG, Revit… vào tên phần mềm, tên bộ cài hay logo; chỉ nhắc kiểu "dùng với AutoCAD", "mở được tệp DWG". Không dùng logo của họ. Chú thích ở `TenPhanMem.NhanHieu` và `giay-phep/nhan-hieu.txt`. Test `NhanHieuTests` kiểm tra.
