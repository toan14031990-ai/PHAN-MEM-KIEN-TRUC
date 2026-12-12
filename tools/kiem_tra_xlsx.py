"""Kiểm tra công thức trong tệp Excel do 'nhaxuong taitrong' xuất: tính lại bằng LibreOffice (headless)
và so với giá trị phần mềm đã ghi sẵn trong ô. Cách dùng: python3 -I tools/kiem_tra_xlsx.py <tep.xlsx> [...]
Cần: openpyxl, LibreOffice (soffice). Mã thoát 0 nếu mọi công thức khớp (sai số tương đối ≤ 1e-3)."""
import os
import shutil
import subprocess
import sys
import tempfile

import openpyxl


def kiem_tra(tep):
    with tempfile.TemporaryDirectory() as tmp:
        ban = os.path.join(tmp, "a.xlsx")
        shutil.copy(tep, ban)
        subprocess.run(["soffice", "--headless", "--convert-to", "xlsx:Calc MS Excel 2007 XML", "--outdir", os.path.join(tmp, "ra"), ban],
                       check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=300)
        goc = openpyxl.load_workbook(ban)
        ghi = openpyxl.load_workbook(ban, data_only=True)
        tinh = openpyxl.load_workbook(os.path.join(tmp, "ra", "a.xlsx"), data_only=True)
        n = sai = 0
        for ws in goc.worksheets:
            for hang in ws.iter_rows():
                for o in hang:
                    if isinstance(o.value, str) and o.value.startswith("="):
                        n += 1
                        a = ghi[ws.title][o.coordinate].value
                        b = tinh[ws.title][o.coordinate].value
                        if b is None or abs(a - b) > 1e-3 * max(1.0, abs(a)):
                            sai += 1
                            print(f"  {ws.title}!{o.coordinate}: {o.value} ghi {a} ≠ tính lại {b}")
        print(f"{os.path.basename(tep)}: {n} công thức, {sai} không khớp")
        return sai == 0


if __name__ == "__main__":
    ok = all([kiem_tra(t) for t in sys.argv[1:]])
    sys.exit(0 if ok else 1)
