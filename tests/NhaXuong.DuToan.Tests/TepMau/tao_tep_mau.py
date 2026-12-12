"""Sinh tệp công bố giá GIẢ LẬP để test bộ nhập giá (số liệu minh hoạ, không phải giá thật).

Bố cục mô phỏng hai kiểu công bố giá thường gặp của Sở Xây dựng:
  kieu_a: tiêu đề 2 dòng, cột giá chia theo khu vực (ô gộp "Giá bán đến chân công trình tại"), dòng đánh số cột,
          nhóm cấp 1 số La Mã + chữ hoa, nhóm cấp 2 có tên hãng, dòng con chỉ ghi quy cách ("- D10").
  kieu_b: một khu vực, hai cột "Giá chưa VAT" / "Giá có VAT", số ghi dạng chữ "1.250.000", nhóm 1./2.,
          có dòng "Liên hệ", dòng ghi chú cuối bảng.
Chạy:  python3 tao_tep_mau.py   (cần openpyxl; LibreOffice để xuất thêm .xls và .pdf)
"""
import os
import subprocess
import sys

from openpyxl import Workbook
from openpyxl.styles import Alignment, Font

THU_MUC = os.path.dirname(os.path.abspath(__file__))


def kieu_a():
    wb = Workbook()
    ws = wb.active
    ws.title = "Bang gia"
    ws["A1"] = "CÔNG BỐ GIÁ VẬT LIỆU XÂY DỰNG THÁNG 10 NĂM 2026 TRÊN ĐỊA BÀN TỈNH (GIẢ LẬP)"
    ws.merge_cells("A1:H1")
    ws["A2"] = "(Kèm theo Công bố số 999/CB-SXD; giá chưa bao gồm thuế giá trị gia tăng)"
    ws.merge_cells("A2:H2")
    hd = ["STT", "Tên vật liệu", "Quy cách, tiêu chuẩn kỹ thuật", "Đơn vị tính",
          "Giá bán đến chân công trình tại (đồng)", None, None, "Ghi chú"]
    for i, v in enumerate(hd):
        ws.cell(row=4, column=i + 1, value=v)
    ws.merge_cells("E4:G4")
    for c in "ABCDH":
        ws.merge_cells(f"{c}4:{c}5")
    ws["E5"], ws["F5"], ws["G5"] = "TP. Bắc Ninh", "TX. Từ Sơn", "H. Yên Phong"
    for i in range(8):
        ws.cell(row=6, column=i + 1, value=f"({i + 1})")
    rows = [
        ("I", "XI MĂNG", None, None, None, None, None, None),
        (1, "Xi măng Bỉm Sơn", None, None, None, None, None, None),
        (None, "- PCB30", "TCVN 6260:2020", "tấn", 1450000, 1460000, 1470000, "Bao 50kg"),
        (None, "- PCB40", "TCVN 6260:2020", "tấn", 1580000, 1590000, 1600000, "Bao 50kg"),
        (2, "Xi măng trắng Thái Bình", "TCVN 5691", "kg", 4200, 4250, 4300, None),
        ("II", "CÁT, ĐÁ, SỎI", None, None, None, None, None, None),
        (1, "Cát vàng", "Mô đun độ lớn > 2,0", "m3", 420000, 430000, 445000, None),
        (2, "Cát đen xây trát", None, "m³", 250000, 255000, 265000, None),
        (3, "Cát đen san lấp", None, "m3", 150000, 155000, 160000, None),
        (4, "Đá dăm 1x2", "TCVN 7570", "m3", 380000, 385000, 395000, "Mỏ Kiện Khê"),
        (5, "Đá 4 x 6", "TCVN 7570", "m3", 330000, 335000, 340000, None),
        (6, "Cấp phối đá dăm loại 1", "Dmax 25", "m3", 310000, 315000, 320000, None),
        ("III", "THÉP XÂY DỰNG", None, None, None, None, None, None),
        (1, "Thép Hòa Phát CB300-V", None, None, None, None, None, None),
        (None, "- Thép cuộn Ø6, Ø8", "CB240-T", "kg", 15200, 15250, 15300, None),
        (None, "- Ø10", "CB300-V", "kg", 15400, 15450, 15500, None),
        (None, "- Ø12", "CB300-V", "kg", 15300, 15350, 15400, None),
        (None, "- Ø16 - Ø22", "CB300-V", "kg", 15250, 15300, 15350, None),
        (2, "Thép hình I200x100", "SS400", "kg", 18500, 18550, 18600, None),
        (3, "Xà gồ C200x50x20x2,0 mạ kẽm", "Z275", "kg", 21500, 21550, 21600, None),
        ("IV", "GẠCH XÂY", None, None, None, None, None, None),
        (1, "Gạch đặc tuynel", "220x105x60", "viên", 1350, 1380, 1400, None),
        (2, "Gạch rỗng 2 lỗ tuynel", "220x105x60", "1.000 viên", 1150000, 1170000, 1190000, None),
        (3, "Gạch bê tông không nung", "390x190x190", "viên", 9800, 9900, 10000, None),
        ("V", "TÔN LỢP, PANEL", None, None, None, None, None, None),
        (1, "Tôn mạ màu Hoa Sen sóng vuông", "dày 0,45mm", "m2", 118000, 119000, 120000, None),
        (2, "Tôn mạ màu dày 0,40 mm", None, "m2", 105000, 106000, 107000, None),
        (3, "Tấm panel EPS dày 50mm", "tôn 2 mặt 0,4mm", "m2", 265000, 268000, 270000, None),
        ("VI", "VẬT LIỆU KHÁC", None, None, None, None, None, None),
        (1, "Bê tông thương phẩm mác 250", "Độ sụt 12±2", "m3", 1150000, 1160000, 1180000, None),
        (2, "Sơn chống rỉ Đại Bàng", None, "kg", 62000, 62000, 62000, None),
        (3, "Ống nhựa uPVC D110", "PN6", "m", 98000, 98000, 98000, None),
        (4, "Bồn cầu một khối", "Inax AC-959", "bộ", 6500000, 6500000, 6500000, None),
        (5, "Thép tròn trơn D10", "CB240", "kg", "Liên hệ", None, None, None),
    ]
    for r, row in enumerate(rows, start=7):
        for c, v in enumerate(row, start=1):
            ws.cell(row=r, column=c, value=v)
    for c in "ABCDEFGH":
        ws.column_dimensions[c].width = 14
    ws.column_dimensions["B"].width = 34
    ws.column_dimensions["C"].width = 24
    wb.save(os.path.join(THU_MUC, "cbg_gia_lap_kieu_a.xlsx"))


def kieu_b():
    wb = Workbook()
    ws = wb.active
    ws.title = "PL1"
    ws["A1"] = "PHỤ LỤC: GIÁ VẬT LIỆU XÂY DỰNG QUÝ III/2026 (GIẢ LẬP)"
    ws["A1"].font = Font(bold=True)
    hd = ["TT", "Tên vật liệu", "Quy cách", "ĐVT", "Giá chưa VAT", "Giá có VAT", "Nhà sản xuất"]
    for i, v in enumerate(hd):
        ws.cell(row=3, column=i + 1, value=v).alignment = Alignment(wrap_text=True)
    rows = [
        ("A", "VẬT LIỆU XÂY DỰNG CƠ BẢN", None, None, None, None, None),
        ("1", "Xi măng PCB40 Nghi Sơn", "Bao 50kg", "kg", "1.720", "1.892", "Nghi Sơn"),
        ("2", "Cát vàng bê tông", None, "m3", "385.000", "423.500", None),
        ("3", "Đá dăm 2x4", None, "M3", "310.000", "341.000", None),
        ("4", "Gạch block xi măng cốt liệu", "390x190x130", "Viên", "7.500", "8.250", None),
        ("B", "THÉP", None, None, None, None, None),
        ("1", "Thép thanh vằn D14", "CB400-V", "Tấn", "15.150.000", "16.665.000", "Việt Ý"),
        ("2", "Thép tấm SS400 dày 10mm", None, "kg", "17.800", "19.580", None),
        ("3", "Thép hộp mạ kẽm 50x100x1,8", None, "kg", "21.000", "23.100", None),
        ("4", "Bu lông neo M24", "Cấp bền 5.6", "cái", "45.000", "49.500", None),
        ("5", "Que hàn N46 Việt Đức", "D3.2", "kg", "38.000", "41.800", None),
        ("C", "HOÀN THIỆN", None, None, None, None, None),
        ("1", "Sơn nước ngoại thất Jotun", "Jotashield", "lít", "285.000", "313.500", None),
        ("2", "Cửa cuốn khe thoáng", "Austdoor", "m2", "1.950.000", "2.145.000", None),
        ("3", "Kính cường lực 10mm", None, "m2", "520.000", "572.000", None),
        ("4", "Đèn LED highbay 150W", None, "bộ", "2.300.000", "2.530.000", None),
    ]
    for r, row in enumerate(rows, start=4):
        for c, v in enumerate(row, start=1):
            ws.cell(row=r, column=c, value=v)
    ws.cell(row=4 + len(rows) + 1, column=1, value="Ghi chú: Giá trên là giá bán tại nơi sản xuất.")
    ws.column_dimensions["B"].width = 34
    ws.column_dimensions["C"].width = 18
    for c in "DEFG":
        ws.column_dimensions[c].width = 13
    ws.page_setup.orientation = "landscape"
    ws.sheet_properties.pageSetUpPr.fitToPage = True
    ws.page_setup.fitToWidth = 1
    ws.page_setup.fitToHeight = 0
    p = os.path.join(THU_MUC, "cbg_gia_lap_kieu_b.xlsx")
    wb.save(p)
    return p


def xuat_libreoffice(tep, dinh_dang):
    try:
        subprocess.run(["soffice", "--headless", "--convert-to", dinh_dang, "--outdir", THU_MUC, tep],
                       check=True, capture_output=True, timeout=120)
    except (OSError, subprocess.SubprocessError) as e:
        print(f"Bỏ qua xuất {dinh_dang}: {e}", file=sys.stderr)


if __name__ == "__main__":
    kieu_a()
    b = kieu_b()
    xuat_libreoffice(os.path.join(THU_MUC, "cbg_gia_lap_kieu_a.xlsx"), "xls")
    xuat_libreoffice(b, "pdf")
    print("Đã sinh tệp mẫu trong", THU_MUC)
