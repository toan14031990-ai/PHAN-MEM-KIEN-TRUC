#!/usr/bin/env python3
"""Đối chiếu chéo các đầu ra sinh từ cùng một mô hình đã thiết kế (<goc>_DA-THIET-KE.json):
tiết diện cột biên / kèo / dầm cầu trục và đỉnh ray phải có mặt trong bản vẽ KC (DXF), thuyết minh (.docx),
ETABS (.e2k), IFC, kế hoạch Revit, dự toán (.xlsx) và hồ sơ kiến trúc cập nhật (mặt cắt).

Dùng: python3 tools/doi_chieu_dau_ra.py <thư mục mẫu> <tên mẫu>   (cấu trúc thư mục do kiem_thu_toan_quy_trinh.py tạo)
Mã thoát 0: khớp; 3: có mục không tìm thấy.
"""
import glob, json, re, sys, zipfile
from pathlib import Path


def chu_dxf(tep):
    import ezdxf
    d = ezdxf.readfile(tep)
    out = []
    for lay in [d.modelspace()] + [l for l in d.layouts if l.name != "Model"]:
        for e in lay.query("TEXT MTEXT"):
            out.append(e.dxf.text if e.dxftype() == "TEXT" else e.plain_text())
    for b in d.blocks:
        for e in b.query("TEXT MTEXT"):
            out.append(e.dxf.text if e.dxftype() == "TEXT" else e.plain_text())
    return "\n".join(out)


def chu_zip(tep, mau):
    with zipfile.ZipFile(tep) as z:
        return "\n".join(re.sub(r"<[^>]+>", " ", z.read(n).decode("utf-8", "ignore")) for n in z.namelist() if re.search(mau, n))


def ten_tiet_dien(x):
    if not x:
        return None
    if "tw" in x and "tf" in x:
        return f"I{x['h']:g}x{x['b']:g}x{x['tw']:g}x{x['tf']:g}"
    if "b" in x and "h" in x:
        return f"{x['b']:g}x{x['h']:g}"
    return None


def main():
    d, ten = Path(sys.argv[1]), sys.argv[2]
    mh = json.loads((d / "KC" / f"{ten}_KC_DA-THIET-KE.json").read_text(encoding="utf-8"))
    kc = mh.get("ketCau", {})
    can = {}
    for k, nhan in (("cotBien", "cột biên"), ("keo", "kèo / dầm mái"), ("damCauTruc", "dầm cầu trục")):
        t = ten_tiet_dien(kc.get(k))
        if t:
            can[f"Tiết diện {nhan} {t}"] = [t, t.replace("x", "×")]
    for i, c in enumerate(mh.get("cauTruc") or []):
        r = c["caoDoDinhRay"] / 1000
        can[f"Đỉnh ray cầu trục {i + 1} +{r:.3f}"] = [f"+{r:.3f}", f"+{r:.3f}".replace(".", ",")]
    nguon = {
        "Bản vẽ KC (DXF)": lambda: "\n".join(chu_dxf(f) for f in glob.glob(str(d / "KC" / "*_DXF" / "*.dxf"))),
        "Thuyết minh (.docx)": lambda: chu_zip(next(iter(glob.glob(str(d / "KC" / "*_THUYET-MINH.docx")))), r"word/document\.xml"),
        "ETABS (.e2k)": lambda: (d / "ETABS" / f"{ten}.e2k").read_text(encoding="utf-8", errors="ignore"),
        "IFC": lambda: (d / "IFC" / f"{ten}.ifc").read_text(encoding="utf-8", errors="ignore"),
        "Kế hoạch Revit": lambda: (d / "REVIT" / f"{ten}_KE-HOACH-REVIT.json").read_text(encoding="utf-8"),
        "Dự toán (.xlsx)": lambda: chu_zip(d / "DU_TOAN" / f"{ten}_DU-TOAN.xlsx", r"sharedStrings\.xml|sheet\d+\.xml"),
        "Hồ sơ KT cập nhật (DXF)": lambda: "\n".join(chu_dxf(f) for f in glob.glob(str(d / "KT_CAP_NHAT" / "*_DXF" / "*.dxf"))),
    }
    # Mục nào không áp dụng cho nguồn nào (ETABS/IFC/Revit dùng toạ độ, không ghi cao độ ray dạng chữ; KT không ghi tiết diện)
    bo_qua = {
        "ETABS (.e2k)": ("Đỉnh ray",), "IFC": ("Đỉnh ray",), "Kế hoạch Revit": ("Đỉnh ray",), "Dự toán (.xlsx)": ("Đỉnh ray",),
        "Hồ sơ KT cập nhật (DXF)": ("Tiết diện",), "Thuyết minh (.docx)": ("Đỉnh ray",),
    }
    thieu = 0
    print(f"ĐỐI CHIẾU ĐẦU RA – {ten}")
    for ng, doc in nguon.items():
        try:
            txt = doc()
        except (StopIteration, FileNotFoundError) as e:
            print(f"  [THIẾU TỆP] {ng}: {e}")
            thieu += 1
            continue
        for muc, mau in can.items():
            if any(muc.startswith(b) for b in bo_qua.get(ng, ())):
                continue
            ok = any(m in txt for m in mau)
            if not ok:
                thieu += 1
            print(f"  [{'KHỚP' if ok else 'KHÔNG THẤY'}] {ng}: {muc}")
    print("=> Đối chiếu: KHỚP." if thieu == 0 else f"=> Đối chiếu: {thieu} mục KHÔNG THẤY.")
    return 0 if thieu == 0 else 3


if __name__ == "__main__":
    sys.exit(main())
