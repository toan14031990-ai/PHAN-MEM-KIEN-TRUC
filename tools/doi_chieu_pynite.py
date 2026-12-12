#!/usr/bin/env python3
"""Đối chiếu bộ giải khung phẳng của phần mềm với PyNite (chương trình PTHH mã nguồn mở, độc lập).

Đọc tệp <ten>_SO-DO-TINH.json do lệnh `nhaxuong noiluc ... --so-do` ghi ra (nút, thanh, tiết diện, khớp, gối, tải từng trường hợp
và kết quả của phần mềm), dựng lại đúng mô hình đó trong PyNite, giải từng trường hợp tải và so:
  - chuyển vị nút uY, uZ, θ;
  - phản lực gối RY, RZ, M;
  - mô men, lực cắt, lực dọc ở hai đầu mỗi thanh (so trị tuyệt đối vì quy ước dấu của PyNite khác).

Cách dùng: python3 tools/doi_chieu_pynite.py <tep_SO-DO-TINH.json> [--bao-cao <tep.md>]
Cần: pip install PyNiteFEA
"""
import argparse
import json
import math
import sys

from Pynite import FEModel3D


def dung_mo_hinh(sd):
    m = FEModel3D()
    for n in sd["nut"]:
        m.add_node(f"N{n['so']}", n["y"], n["z"], 0.0)
    for t in sd["thanh"]:
        ten = f"T{t['so']}"
        m.add_material(f"VL{t['so']}", t["E"], t["E"] / 2.6, 0.3, 0.0)
        m.add_section(f"TD{t['so']}", t["A"], t["I"], t["I"], 2 * t["I"])
        m.add_member(ten, f"N{t['dau']}", f"N{t['cuoi']}", f"VL{t['so']}", f"TD{t['so']}")
        if t["khopDau"] or t["khopCuoi"]:
            m.def_releases(ten, Rzi=t["khopDau"], Rzj=t["khopCuoi"])
    # Nút mà mọi thanh nối vào đều khớp: giữ xoay (như phần mềm)
    noi = {}
    for t in sd["thanh"]:
        noi.setdefault(t["dau"], []).append(t["khopDau"])
        noi.setdefault(t["cuoi"], []).append(t["khopCuoi"])
    for n in sd["nut"]:
        g = n["goi"]
        giu_xoay = g == "Ngam" or all(noi.get(n["so"], [False]))
        m.def_support(f"N{n['so']}", support_DX=g in ("Khop", "Ngam"), support_DY=g in ("Khop", "Ngam", "Truot"),
                      support_DZ=True, support_RX=True, support_RY=True, support_RZ=giu_xoay)
    for th in sd["truongHop"]:
        c = th["ma"]
        for (nut, fy, fz, mo) in th["taiNut"]:
            if fy: m.add_node_load(f"N{nut}", "FX", fy, case=c)
            if fz: m.add_node_load(f"N{nut}", "FY", fz, case=c)
            if mo: m.add_node_load(f"N{nut}", "MZ", mo, case=c)
        for (thanh, qy1, qz1, qy2, qz2) in th["taiThanh"]:
            if qy1 or qy2: m.add_member_dist_load(f"T{thanh}", "FX", qy1, qy2, case=c)
            if qz1 or qz2: m.add_member_dist_load(f"T{thanh}", "FY", qz1, qz2, case=c)
        m.add_load_combo(c, {c: 1.0})
    return m


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("json")
    ap.add_argument("--bao-cao")
    a = ap.parse_args()
    sd = json.load(open(a.json, encoding="utf-8"))
    m = dung_mo_hinh(sd)
    m.analyze_linear(check_statics=False)

    max_cv = max_pl = max_nl = 0.0
    ref_cv = ref_pl = ref_nl = 1e-9
    dong = []
    for th in sd["truongHop"]:
        c = th["ma"]
        d = th["chuyenVi"]
        e_cv = e_pl = e_nl = 0.0
        for n in sd["nut"]:
            node = m.nodes[f"N{n['so']}"]
            p = [node.DX[c], node.DY[c], node.RZ[c]]
            for k in range(3):
                e_cv = max(e_cv, abs(p[k] - d[3 * n["so"] + k]))
                ref_cv = max(ref_cv, abs(d[3 * n["so"] + k]))
        for so, r in th["phanLuc"].items():
            node = m.nodes[f"N{so}"]
            p = [node.RxnFX[c], node.RxnFY[c], node.RxnMZ[c]]
            for k in range(3):
                e_pl = max(e_pl, abs(p[k] - r[k]))
                ref_pl = max(ref_pl, abs(r[k]))
        for t in sd["thanh"]:
            mem = m.members[f"T{t['so']}"]
            L = mem.L()
            f = th["lucDauThanh"][t["so"]]
            # phần mềm: [Nđ, Vđ, Mđ, Nc, Vc, Mc] là lực nút tác dụng lên thanh; nội lực tiết diện: M(0) = −Mđ, M(L) = Mc, |N| = |Nđ|, |V| = |Vđ|
            ss = {"M0": abs(f[2]), "ML": abs(f[5]), "N0": abs(f[0]), "V0": abs(f[1]), "VL": abs(f[4])}
            pn = {"M0": abs(mem.moment("Mz", 0, c)), "ML": abs(mem.moment("Mz", L, c)), "N0": abs(mem.axial(0, c)),
                  "V0": abs(mem.shear("Fy", 0, c)), "VL": abs(mem.shear("Fy", L, c))}
            for k in ss:
                e_nl = max(e_nl, abs(ss[k] - pn[k]))
                ref_nl = max(ref_nl, ss[k])
        dong.append((c, e_cv, e_pl, e_nl))
        max_cv, max_pl, max_nl = max(max_cv, e_cv), max(max_pl, e_pl), max(max_nl, e_nl)

    out = []
    out.append(f"Đối chiếu PyNite – {sd['ten']} ({len(sd['nut'])} nút, {len(sd['thanh'])} thanh, {len(sd['truongHop'])} trường hợp tải)")
    out.append("")
    out.append("| Trường hợp | Lệch chuyển vị lớn nhất (mm hoặc mrad) | Lệch phản lực lớn nhất (kN, kNm) | Lệch nội lực đầu thanh lớn nhất (kN, kNm) |")
    out.append("|---|---:|---:|---:|")
    for c, e1, e2, e3 in dong:
        out.append(f"| {c} | {e1 * 1000:.2e} | {e2:.2e} | {e3:.2e} |")
    out.append("")
    out.append(f"Lệch tương đối lớn nhất: chuyển vị {max_cv / ref_cv:.1e}, phản lực {max_pl / ref_pl:.1e}, nội lực đầu thanh {max_nl / ref_nl:.1e} "
               f"(so với giá trị lớn nhất tương ứng: {ref_cv * 1000:.2f} mm, {ref_pl:.2f} kN, {ref_nl:.2f} kN·m).")
    txt = "\n".join(out)
    print(txt)
    if a.bao_cao:
        open(a.bao_cao, "w", encoding="utf-8").write(txt + "\n")
    ok = max_cv / ref_cv < 1e-6 and max_pl / ref_pl < 1e-6 and max_nl / ref_nl < 1e-6
    sys.exit(0 if ok else 1)


if __name__ == "__main__":
    main()
