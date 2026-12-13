#!/usr/bin/env python3
"""Kiểm thử toàn quy trình trên nhiều mẫu xưởng:
nhập (mẫu / mô tả) → vẽ KT (ve, xuat PDF) → vẽ KC (ketcau) → tính toán + thuyết minh (hosokc) → rà soát
→ dự toán (dutoan --toanbo) → ETABS (.e2k + kiểm chứng PyNite) → IFC (+ IfcOpenShell) → kế hoạch Revit.

Dùng:  python3 tools/kiem_thu_toan_quy_trinh.py --nx <đường dẫn nhaxuong> --ra <thư mục> [--mau MA ...] [--chi STT]
Ghi <ra>/BAO_CAO_KIEM_THU.md (bảng bước × mẫu, mã thoát, thời gian, dòng cảnh báo/lỗi) và <ra>/<mẫu>/<bước>.log.
"""
import argparse, json, os, re, subprocess, sys, time
from pathlib import Path

GOC = Path(__file__).resolve().parent.parent

MAU = [
    ("TK18", "mau", "TK18-6-7", "Thép 1 nhịp 18 m, không cầu trục (kho)"),
    ("T30-10T", "mau", "T30-7.5-10-10T", "Thép 1 nhịp 30 m, bước 7,5 m, cầu trục 10 T"),
    ("T2x24-VP3", "mau", "T2x24-7.5-10.5-5T-VP3", "Thép 2 nhịp 24 m, cầu trục 5 T nhịp 2, văn phòng 3 tầng"),
    ("B24-5T", "mau", "B24-6-9-5T", "BTCT 1 nhịp 24 m, cầu trục 5 T"),
    ("MOTA-48x96", "mota", "xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi",
     "Nhập bằng chữ: thép 2 nhịp 24 m, cầu trục 10 T, văn phòng 2 tầng"),
    ("T3x24-3T", "mau", "T3x24-7.5-19-3T", "Thép 3 nhịp, xưởng 3 tầng, dốc xe lên cao + thang thoát nạn"),
]

# Dòng đáng ghi vào báo cáo
MAU_DONG = re.compile(r"(KHÔNG THẤY|THIẾU TỆP|ĐIỀU CHỈNH|LỖI|Lỗi|lỗi:|KHÔNG ĐẠT|CẢNH BÁO|Cảnh báo|\[TỰ KIỂM TRA\] \d+ vấn đề|Exception|Unhandled|Traceback|FAIL|THIẾU MÃ|THIẾU GIÁ|vượt|không đạt)")


def chay(cmd, cwd, log, timeout=1800):
    t = time.time()
    try:
        p = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True, timeout=timeout)
        out, rc = p.stdout + ("\n[stderr]\n" + p.stderr if p.stderr.strip() else ""), p.returncode
    except subprocess.TimeoutExpired as e:
        out, rc = (e.stdout or "") if isinstance(e.stdout, str) else "", -9
    dt = time.time() - t
    Path(log).write_text("$ " + " ".join(map(str, cmd)) + "\n\n" + out, encoding="utf-8")
    dong = [l.strip() for l in out.splitlines() if MAU_DONG.search(l)]
    return rc, dt, dong, out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--nx", default=str(GOC / "src/NhaXuong.Cli/bin/Release/net8.0/nhaxuong"))
    ap.add_argument("--ra", default=str(GOC / "mau/ket_qua_kiem_thu"))
    ap.add_argument("--chi", nargs="*", help="Chỉ chạy các mẫu có tên ngắn này")
    ap.add_argument("--ngay", default="12/12/2026")
    a = ap.parse_args()
    nx = os.path.abspath(a.nx)
    ra = Path(a.ra).resolve(); ra.mkdir(parents=True, exist_ok=True)
    gia = GOC / "mau/dinh_muc/bang_gia_chung_gia_lap.csv"
    gia_goc = GOC / "mau/du_toan_moc10/bang_gia_ky_goc_2026-07_gia_lap.csv"
    gia_bs = GOC / "mau/du_toan_moc10/bao_gia_bo_sung_gia_lap.csv"
    ket_qua = {}
    for ten, kieu, nguon, mo_ta in MAU:
        if a.chi and ten not in a.chi:
            continue
        d = ra / ten; d.mkdir(exist_ok=True)
        tep = d / f"{ten}.json"
        da = d / "KC" / f"{ten}_KC_DA-THIET-KE.json"
        buoc = [
            ("1 Nhập", [nx, "mau", nguon, "-o", tep.name] if kieu == "mau" else [nx, "mota", nguon, "-o", tep.name]),
            ("2a Vẽ KT (DXF)", [nx, "ve", tep.name, "-o", "KT_DXF", "--ngay", a.ngay]),
            ("2b Hồ sơ KT (PDF)", [nx, "xuat", tep.name, "--pdf", f"KT/{ten}_KT.pdf", "--ngay", a.ngay]),
            ("3 Vẽ KC sơ bộ", [nx, "ketcau", tep.name, "-o", "KC_SO_BO", "--ngay", a.ngay]),
            ("4a Tải trọng", [nx, "taitrong", tep.name, "--xuat", f"TINH/{ten}_TAI-TRONG.xlsx"]),
            ("4b Nội lực", [nx, "noiluc", tep.name, "--xuat", f"TINH/{ten}_NOI-LUC.xlsx"]),
            ("5 Tính + thuyết minh + KC (hosokc)", [nx, "hosokc", tep.name, "--pdf", f"KC/{ten}_KC.pdf", "--ngay", a.ngay]),
            ("5b Hồ sơ KT cập nhật (từ mô hình đã thiết kế)", [nx, "xuat", str(da.relative_to(d)), "--pdf", f"KT_CAP_NHAT/{ten}_KT.pdf", "--ngay", a.ngay]),
            ("6 Rà soát", [nx, "rasoat", tep.name, "--xuat", "RA_SOAT"]),
            ("7 Dự toán", [nx, "dutoan", str(da.relative_to(d)), "--toanbo", "--xuat", f"DU_TOAN/{ten}_DU-TOAN.xlsx",
                           "--bang-gia", str(gia), "--ky-goc", "2026-07", "--bang-gia-goc", str(gia_goc), "--gia-bo-sung", str(gia_bs)]),
            ("8 ETABS .e2k", [nx, "etabs", str(da.relative_to(d)), "--xuat", f"ETABS/{ten}.e2k", "--khung-phang", "--ngay", a.ngay]),
            ("8b Kiểm chứng e2k (PyNite)", [sys.executable, str(GOC / "tools/kiem_chung_e2k.py"), f"ETABS/{ten}_KHUNG-PHANG.e2k"]),
            ("9 IFC (+IfcOpenShell)", [nx, "ifc", str(da.relative_to(d)), "--xuat", f"IFC/{ten}.ifc", "--kiem-tra", "--ngay", a.ngay]),
            ("10 Kế hoạch Revit", [nx, "revit", str(da.relative_to(d)), "--xuat", f"REVIT/{ten}_KE-HOACH-REVIT.json"]),
            ("11 Đối chiếu chéo đầu ra", [sys.executable, str(GOC / "tools/doi_chieu_dau_ra.py"), str(d), ten]),
        ]
        kq = []
        for nhan, cmd in buoc:
            for i, x in enumerate(cmd):
                if i > 0 and cmd[i - 1] in ("--pdf", "--xuat", "-o"):
                    (d / x).parent.mkdir(parents=True, exist_ok=True)
            log = d / (re.sub(r"[^0-9A-Za-z]+", "_", nhan.split(" ")[0] + "_" + nhan) + ".log")
            rc, dt, dong, _ = chay(cmd, d, log)
            print(f"[{ten}] {nhan}: mã {rc}, {dt:.1f} s, {len(dong)} dòng đáng chú ý", flush=True)
            kq.append({"buoc": nhan, "rc": rc, "giay": round(dt, 1), "dong": dong[:40], "log": log.name})
        ket_qua[ten] = {"mo_ta": mo_ta, "nguon": nguon, "buoc": kq}
    (ra / "ket_qua_kiem_thu.json").write_text(json.dumps(ket_qua, ensure_ascii=False, indent=1), encoding="utf-8")
    # Bảng tổng hợp
    L = ["# Kiểm thử toàn quy trình – bảng mã thoát", "",
         "Mã thoát: 0 đạt; 3 đã xuất nhưng tự kiểm tra có mục cần xem; 1/2 lỗi lệnh/dữ liệu; khác: lỗi chương trình.", ""]
    ten_ds = list(ket_qua)
    if ten_ds:
        L.append("| Bước | " + " | ".join(ten_ds) + " |")
        L.append("|---|" + "---|" * len(ten_ds))
        for i, b in enumerate(ket_qua[ten_ds[0]]["buoc"]):
            L.append(f"| {b['buoc']} | " + " | ".join(f"{ket_qua[t]['buoc'][i]['rc']} ({ket_qua[t]['buoc'][i]['giay']} s)" for t in ten_ds) + " |")
        L.append("")
        for t in ten_ds:
            L.append(f"## {t} – {ket_qua[t]['mo_ta']}")
            L.append(f"Nguồn: `{ket_qua[t]['nguon']}`")
            L.append("")
            for b in ket_qua[t]["buoc"]:
                if b["rc"] != 0 or b["dong"]:
                    L.append(f"- **{b['buoc']}** (mã {b['rc']}, `{b['log']}`)")
                    for x in b["dong"][:12]:
                        L.append(f"  - {x}")
            L.append("")
    (ra / "BANG_MA_THOAT.md").write_text("\n".join(L), encoding="utf-8")
    print("Đã ghi", ra / "BANG_MA_THOAT.md")


if __name__ == "__main__":
    main()
