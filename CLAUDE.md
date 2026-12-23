# Quy tắc của phần mềm

- **Mở trang web bằng Google Chrome** (anh Toản chốt 23/12/2026). Mọi trang phần mềm mở ra, kể cả đăng nhập, đều qua `TrinhDuyet.MoBangChrome` (`src/NhaXuong.UngDung/TrinhDuyet.cs`), không theo trình duyệt mặc định của máy. Máy không có Chrome thì báo cho người dùng chọn. Test `TrinhDuyetTests` chặn mã mở web ở chỗ khác.
