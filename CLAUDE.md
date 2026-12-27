# Hướng dẫn cho Claude

Repo có hai phần mềm:

1. **Thiết kế nhà xưởng** (`src/NhaXuong.*`): xem [README.md](README.md) và tiến độ ở [TIEN_DO.md](TIEN_DO.md).
2. **Phân loại hồ sơ cấp phép xây dựng** (đang làm): đọc [CAP_PHEP.md](CAP_PHEP.md) trước mọi việc. Tệp đó ghi mục tiêu, kế hoạch đã chốt, văn bản pháp lý, tiến độ và việc còn lại. **Cập nhật CAP_PHEP.md sau mỗi bước.**

Quy ước chung:
- Trả lời và viết tài liệu bằng tiếng Việt; người dùng là anh Toản (kỹ sư/kiến trúc sư).
- Văn bản pháp lý nằm trong `tai-lieu/phap-ly/` (README ở đó liệt kê điều khoản dùng tới). Trích căn cứ phải ghi điều, khoản, đối chiếu bản gốc .docx.
- Ngưỡng, danh mục theo luật để trong tệp cấu hình JSON có ghi nguồn, không viết cứng trong code.
- .NET 8 SDK; `dotnet build`, `dotnet test`.
