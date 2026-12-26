# Trang quay video thi công

Mã nguồn của `src/NhaXuong.VideoThiCong/web/video.js`. Sửa ở đây rồi đóng gói lại, không sửa tay tệp đóng gói:

```bash
npm ci
npm run build
```

| Tệp | Việc |
| --- | --- |
| `src/chinh.js` | Đọc `canh.json`, quay từng khung hình, gửi MP4 về phần mềm |
| `src/lich.js` | Lúc nào làm việc gì, theo loại khung và số tầng; ngày lấy từ tiến độ |
| `src/nha.js` | Nhà, đất, vật liệu, nắng |
| `src/canh.js` | Máy, cốp pha, dàn giáo, thợ: đứng đâu, chạy lúc nào |
| `src/coc.js` | Ép cọc: xe chở, cẩu bốc, máy ép, hàn nối, đập đầu cọc; chỉ có khi nhà dùng móng cọc |
| `src/mau-that.js` | Xe, cây có ảnh thật: thay hình của bản sao có `[mã]` trong tên bằng tệp GLB |
| `src/lan-can.js` | Công trình lân cận tượng trưng, bóng của chúng, kiểm tra không che nhà chính |
| `src/may.js` | Hình dáng máy móc |
| `src/hinh.js` | Đường máy quay, bóng khe, tông màu |
| `src/chu.js` | Số ngày, tên việc trên hình |
| `src/ma-hoa.js` | Mã hoá H.264 (hoặc VP9) và ghi MP4 |

Xem thử không quay: chạy `nhaxuong video <tệp.json> --xuat thu.mp4 --khong-mo`, mở địa chỉ in ra kèm `?dung` ở cuối, rồi gõ `phim.ve(900)` trong bảng Console để xem khung hình 900.

Thư viện đóng gói kèm: three.js và mp4-muxer, đều theo giấy phép MIT; dòng bản quyền ở `src/NhaXuong.VideoThiCong/web/giay-phep.txt`.
