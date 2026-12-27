#!/usr/bin/env python3
"""Kiểm chứng chéo tệp ETABS .e2k do `nhaxuong etabs` xuất – KHÔNG dùng mã C# của phần mềm.

1. Đọc tệp .e2k bằng bộ đọc riêng (chỉ dựa vào văn bản): tầng, điểm, đường (cột / dầm / xiên, số tầng vượt), tiết diện (dạng + kích thước),
   vật liệu, gối, khớp, góc xoay trục, load pattern, tải nút, tải thanh (đều / hình thang), tổ hợp.
2. Dựng lại mô hình 3D trong PyNite (PTHH mã nguồn mở) theo đúng quy ước trục địa phương của ETABS (trục 3 = trục mạnh, cột xoay ANG),
   tính đặc trưng tiết diện từ kích thước, giải tuyến tính từng load pattern.
3. So với <ten>_KY-VONG.json (bộ giải khung phẳng của phần mềm, mốc 6, trên chính sơ đồ đã xuất):
   chuyển vị nút uY, uZ (có dấu), phản lực RY, RZ, M (có dấu), lực dọc N (có dấu, kéo +), lực cắt V và mô men M trong mặt phẳng khung
   tại hai đầu mọi thanh khung (trị tuyệt đối vì dấu M, V phụ thuộc trục địa phương), tổng phản lực = tổng tải.
4. (tuỳ chọn --thiet-ke) So nội lực tổ hợp mà thiết kế mốc 7 đã dùng (KIEM-CHUNG-THEP.json của thép, cột "Chi phối" của bảng
   TIET-DIEN-BTCT.xlsx) với tổ hợp tính lại từ kết quả PyNite của tệp .e2k.
5. (tuỳ chọn --mo-hinh) So tiết diện trong tệp .e2k với tiết diện đã chọn ghi trong tệp mô hình (ketCau).

Phạm vi KHUNG PHẲNG phải trùng (sai số làm tròn). Phạm vi KHÔNG GIAN: cấu kiện dọc nhà (xà gồ, giằng…) phân phối lại một phần lực
giữa các khung nên có lệch – báo cáo ghi độ lệch để kỹ sư biết khi đối chiếu trong ETABS.

Cách dùng: python3 tools/kiem_chung_e2k.py <tep.e2k> [--ky-vong <tep_KY-VONG.json>] [--thiet-ke <tep>] [--mo-hinh <tep.json>]
                                          [--bao-cao <tep.md>] [--nguong 1e-6]
Cần: pip install PyNiteFEA scipy openpyxl
"""
import argparse
import json
import math
import os
import re
import sys
import time

import numpy as np
from Pynite import FEModel3D


# ───────────────────────────── đọc .e2k ─────────────────────────────

def tach(dong):
    r, i, n = [], 0, len(dong)
    while i < n:
        while i < n and dong[i].isspace():
            i += 1
        if i >= n:
            break
        if dong[i] == '"':
            j = dong.find('"', i + 1)
            j = n if j < 0 else j
            r.append(dong[i + 1:j]); i = j + 1
        else:
            j = i
            while j < n and not dong[j].isspace():
                j += 1
            r.append(dong[i:j]); i = j
    return r


def gt(t, k, mac_dinh=None):
    for i in range(len(t) - 1):
        if t[i] == k:
            return t[i + 1]
    return mac_dinh


def doc_e2k(duong):
    m = dict(tang=[], diem={}, duong={}, gan={}, td={}, vl={}, goi={}, pattern=[], tai_nut=[], tai_thanh=[], to_hop={})
    for d in open(duong, encoding="ascii"):
        s = d.strip()
        if not s or s.startswith("$"):
            continue
        t = tach(s)
        k = t[0]
        if k == "STORY":
            m["tang"].append((t[1], float(gt(t, "HEIGHT", "nan")), float(gt(t, "ELEV", "nan"))))
        elif k == "MATERIAL":
            v = m["vl"].setdefault(t[1], {})
            if gt(t, "E"): v["E"] = float(gt(t, "E")); v["U"] = float(gt(t, "U"))
            if gt(t, "TYPE"): v["loai"] = gt(t, "TYPE")
        elif k == "FRAMESECTION" and gt(t, "MATERIAL") is None:
            m["td"][t[1]]["hs"] = tuple(float(gt(t, kk, "1")) for kk in ("AMOD", "I3MOD", "I2MOD"))
        elif k == "FRAMESECTION":
            m["td"][t[1]] = dict(vl=gt(t, "MATERIAL"), dang=gt(t, "SHAPE"),
                                 **{kk: float(gt(t, kk)) for kk in ("D", "B", "TF", "TW", "T", "DIS") if gt(t, kk) is not None})
        elif k == "POINT":
            m["diem"][t[1]] = (float(t[2]), float(t[3]))
        elif k == "LINE":
            m["duong"][t[1]] = (t[2], t[3], t[4], int(t[5]))
        elif k == "POINTASSIGN" and gt(t, "RESTRAINT") is not None:
            m["goi"][(t[1], t[2])] = gt(t, "RESTRAINT").split()
        elif k == "LINEASSIGN":
            m["gan"][t[1]] = dict(tang=t[2], td=gt(t, "SECTION"), goc=float(gt(t, "ANG", "0")), kh=(gt(t, "RELEASE", "") or "").split())
        elif k == "LOADPATTERN":
            m["pattern"].append(t[1])
        elif k == "POINTLOAD":
            m["tai_nut"].append((t[1], t[2], gt(t, "LC"), float(gt(t, "FX", "0")), float(gt(t, "FY", "0")), float(gt(t, "FZ", "0")),
                                 float(gt(t, "MX", "0")), float(gt(t, "MY", "0")), float(gt(t, "MZ", "0"))))
        elif k == "LINELOAD":
            loai = gt(t, "TYPE")
            if loai == "UNIFF":
                f1 = f2 = float(gt(t, "FVAL")); r1, r2 = 0.0, 1.0
            elif loai == "TRAPF":
                f1, f2 = float(gt(t, "FSTART")), float(gt(t, "FEND")); r1, r2 = float(gt(t, "RDSTART")), float(gt(t, "RDEND"))
            else:
                raise ValueError("Loại tải thanh chưa hỗ trợ: " + s)
            m["tai_thanh"].append((t[1], gt(t, "LC"), gt(t, "DIR"), f1, f2, r1, r2))
        elif k == "COMBO":
            c = m["to_hop"].setdefault(t[1], dict(loai=None, tp=[]))
            if gt(t, "TYPE"):
                c["loai"] = gt(t, "TYPE")
            elif gt(t, "LOADCASE"):
                c["tp"].append(("CASE", gt(t, "LOADCASE"), float(gt(t, "SF"))))
            elif gt(t, "LOADCOMBO"):
                c["tp"].append(("COMBO", gt(t, "LOADCOMBO"), float(gt(t, "SF"))))
    # cao độ tầng (khai từ trên xuống, tầng đáy có ELEV)
    z = m["tang"][-1][2]
    cao = {m["tang"][-1][0]: z}
    for ten, h, _ in reversed(m["tang"][:-1]):
        z += h
        cao[ten] = z
    m["cao"] = cao
    m["thu_tu"] = [k for k, _ in sorted(cao.items(), key=lambda kv: kv[1])]
    return m


def dac_trung(td):
    """A, I33 (quanh trục 3 – trục mạnh), I22, J từ dạng + kích thước (m)."""
    d = td["dang"]
    if d == "I/Wide Flange":
        h, b, tf, tw = td["D"], td["B"], td["TF"], td["TW"]
        hw = h - 2 * tf
        A = 2 * b * tf + hw * tw
        return A, (b * h ** 3 - (b - tw) * hw ** 3) / 12, (2 * tf * b ** 3 + hw * tw ** 3) / 12, (2 * b * tf ** 3 + hw * tw ** 3) / 3
    if d == "Concrete Rectangular":
        h, b = td["D"], td["B"]
        a, c = max(h, b), min(h, b)
        J = a * c ** 3 * (1 / 3 - 0.21 * c / a * (1 - c ** 4 / (12 * a ** 4)))
        return b * h, b * h ** 3 / 12, h * b ** 3 / 12, J
    if d == "Channel":
        h, b, tf, tw = td["D"], td["B"], td["TF"], td["TW"]
        hw = h - 2 * tf
        A = 2 * b * tf + hw * tw
        xc = (2 * b * tf * b / 2 + hw * tw * tw / 2) / A
        I22 = 2 * (tf * b ** 3 / 12 + b * tf * (b / 2 - xc) ** 2) + hw * tw ** 3 / 12 + hw * tw * (xc - tw / 2) ** 2
        return A, (b * h ** 3 - (b - tw) * hw ** 3) / 12, I22, (2 * b * tf ** 3 + h * tw ** 3) / 3
    if d == "Circle":
        D = td["D"]
        return math.pi * D * D / 4, math.pi * D ** 4 / 64, math.pi * D ** 4 / 64, math.pi * D ** 4 / 32
    if d == "Pipe":
        D, t = td["D"], td["T"]
        di = D - 2 * t
        I = math.pi * (D ** 4 - di ** 4) / 64
        return math.pi * (D * D - di * di) / 4, I, I, 2 * I
    if d in ("Angle", "Double Angle"):
        b, t = td["D"], td["TW"]
        a1 = (2 * b - t) * t
        yc = (b * t * t / 2 + (b - t) * t * (t + (b - t) / 2)) / a1
        ix = t * b ** 3 / 3 + (b - t) * t ** 3 / 3 - a1 * yc * yc
        n = 2 if d == "Double Angle" else 1
        return n * a1, n * ix, n * ix, n * (2 * b - t) * t ** 3 / 3
    raise ValueError("Dạng tiết diện chưa hỗ trợ: " + d)


def truc_etabs(p1, p2, goc_do):
    """Trục địa phương 1, 2, 3 theo quy ước ETABS: cột (đứng) trục 2 = +X; thanh khác trục 2 nằm trong mặt phẳng đứng chứa thanh, hướng lên;
    trục 3 = 1 × 2; xoay trục 2, 3 quanh trục 1 một góc ANG."""
    e1 = np.array(p2) - np.array(p1)
    e1 /= np.linalg.norm(e1)
    if abs(e1[2]) > 1 - 1e-9:
        e2 = np.array([1.0, 0, 0])
    else:
        z = np.array([0, 0, 1.0])
        e2 = z - np.dot(z, e1) * e1
        e2 /= np.linalg.norm(e2)
    e3 = np.cross(e1, e2)
    a = math.radians(goc_do)
    e2r = math.cos(a) * e2 + math.sin(a) * e3
    e3r = np.cross(e1, e2r)
    return e1, e2r, e3r


# ───────────────────────────── dựng PyNite ─────────────────────────────

def dung_pynite(m):
    mo = FEModel3D()
    cao, thu_tu = m["cao"], m["thu_tu"]
    chi_so = {t: i for i, t in enumerate(thu_tu)}
    nut = {}

    def them_nut(diem, tang):
        ten = f"{diem}@{tang}"
        if ten not in nut:
            x, y = m["diem"][diem]
            nut[ten] = (x, y, cao[tang])
            mo.add_node(ten, x, y, cao[tang])
        return ten

    for ten, v in m["vl"].items():
        mo.add_material(ten, v["E"], v["E"] / (2 * (1 + v["U"])), v["U"], 0.0)
    thanh = {}
    for ten, (loai, di, dj, n) in m["duong"].items():
        g = m["gan"][ten]
        tj = g["tang"]
        ti = thu_tu[chi_so[tj] - n]
        a, b = them_nut(di, ti), them_nut(dj, tj)
        td = m["td"][g["td"]]
        A, I33, I22, J = dac_trung(td)
        hA, h3, h2 = td.get("hs", (1, 1, 1))  # hệ số nhân của thép hình cán nóng (góc lượn)
        A, I33, I22 = A * hA, I33 * h3, I22 * h2
        e1, e2, e3 = truc_etabs(nut[a], nut[b], g["goc"])
        tenTd = f"S_{ten}"
        mo.add_section(tenTd, A, 1.0, 1.0, J)  # Iy, Iz gán sau khi biết trục PyNite
        mo.add_member(ten, a, b, td["vl"], tenTd)
        mb = mo.members[ten]
        T = mb.T()[:3, :3]
        ly, lz = T[1], T[2]
        # trục 3 ETABS song song trục y hay z của PyNite?
        if abs(np.dot(e3, lz)) >= abs(np.dot(e3, ly)):
            mo.sections[tenTd].Iz, mo.sections[tenTd].Iy, truc3 = I33, I22, "z"
        else:
            mo.sections[tenTd].Iy, mo.sections[tenTd].Iz, truc3 = I33, I22, "y"
        kh = set(g["kh"])
        r3, r2 = ("Rz", "Ry") if truc3 == "z" else ("Ry", "Rz")
        rel = {}
        for dau in ("I", "J"):
            s = dau.lower()
            if f"M3{dau}" in kh: rel[f"{r3}{s}"] = True
            if f"M2{dau}" in kh: rel[f"{r2}{s}"] = True
            if f"T{dau}" in kh: rel[f"Rx{s}"] = True
        if rel:
            mo.def_releases(ten, **rel)
        thanh[ten] = dict(i=a, j=b, truc3=truc3, L=float(np.linalg.norm(np.array(nut[b]) - np.array(nut[a]))))
    for (diem, tang), r in m["goi"].items():
        ten = them_nut(diem, tang)
        mo.def_support(ten, "UX" in r, "UY" in r, "UZ" in r, "RX" in r, "RY" in r, "RZ" in r)
    for (diem, tang, lc, fx, fy, fz, mx, my, mz) in m["tai_nut"]:
        ten = them_nut(diem, tang)
        for k, v in (("FX", fx), ("FY", fy), ("FZ", fz), ("MX", mx), ("MY", my), ("MZ", mz)):
            if v:
                mo.add_node_load(ten, k, v, case=lc)
    for (d, lc, huong, f1, f2, r1, r2) in m["tai_thanh"]:
        L = thanh[d]["L"]
        if huong == "GRAV":
            k, f1, f2 = "FZ", -f1, -f2
        elif huong in ("X", "Y", "Z"):
            k = "F" + huong
        else:
            raise ValueError("Phương tải chưa hỗ trợ: " + huong)
        mo.add_member_dist_load(d, k, f1, f2, r1 * L, r2 * L, case=lc)
    for p in m["pattern"]:
        mo.add_load_combo(p, {p: 1.0})
    return mo, nut, thanh


# ───────────────────────────── so sánh ─────────────────────────────

def noi_luc_dau(mo, thanh, ten, vt_nut, combo):
    """N (kéo +), V, M trong mặt phẳng uốn chính tại đầu thanh trùng nút vt_nut."""
    tt = thanh[ten]
    mb = mo.members[ten]
    x = 0.0 if tt["i"] == vt_nut else tt["L"]
    if tt["i"] != vt_nut and tt["j"] != vt_nut:
        raise KeyError(f"{ten} không nối {vt_nut}")
    N = -mb.axial(x, combo)
    if tt["truc3"] == "z":
        V, M = mb.shear("Fy", x, combo), mb.moment("Mz", x, combo)
    else:
        V, M = mb.shear("Fz", x, combo), mb.moment("My", x, combo)
    return N, V, M


class Thong:
    def __init__(self):
        self.max = {}

    def xet(self, khoa, lech, tham_chieu):
        e = abs(lech) / max(1.0, abs(tham_chieu))
        cu = self.max.get(khoa)
        if cu is None or e > cu[0]:
            self.max[khoa] = (e, lech, tham_chieu)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("e2k")
    ap.add_argument("--ky-vong")
    ap.add_argument("--thiet-ke")
    ap.add_argument("--mo-hinh")
    ap.add_argument("--bao-cao")
    ap.add_argument("--bang-etabs", action="store_true", help="in bảng giá trị để so tay khi mở tệp trong ETABS (khung điển hình)")
    ap.add_argument("--nguong", type=float, default=1e-6, help="sai số tương đối cho phép (phạm vi khung phẳng)")
    a = ap.parse_args()
    kv_duong = a.ky_vong or re.sub(r"\.e2k$", "", a.e2k, flags=re.I) + "_KY-VONG.json"
    kv = json.load(open(kv_duong, encoding="utf-8"))
    pham_vi = kv["phamVi"]
    t0 = time.time()
    m = doc_e2k(a.e2k)
    mo, nut, thanh = dung_pynite(m)
    dong = []
    p = lambda s="": dong.append(s)
    p(f"### `{os.path.basename(a.e2k)}` – phạm vi {'KHUNG PHẲNG' if pham_vi == 'KhungPhang' else 'KHÔNG GIAN'}")
    p()
    p(f"Đọc lại tệp: {len(m['cao'])} tầng, {len(m['diem'])} điểm, {len(nut)} nút, {len(m['duong'])} thanh, {len(m['td'])} tiết diện, "
      f"{len(m['goi'])} nút có gối/ràng buộc, {len(m['pattern'])} load pattern, {len(m['tai_nut'])} tải nút, {len(m['tai_thanh'])} tải thanh, "
      f"{len(m['to_hop'])} tổ hợp.")
    on_dinh = True
    try:
        mo.analyze_linear(check_stability=True, check_statics=False)
    except Exception as ex:  # PyNite báo mô hình không ổn định
        on_dinh = False
        p(f"**PyNite báo lỗi khi giải: {ex}** – thử giải không kiểm tra ổn định.")
        mo.analyze_linear(check_stability=False, check_statics=False)
    p(f"Giải PyNite {len(m['pattern'])} trường hợp: {time.time() - t0:.1f} s; kiểm tra ổn định (ma trận độ cứng): {'đạt' if on_dinh else 'KHÔNG ĐẠT'}.")
    p()

    cases = kv["truongHop"]
    st = Thong()
    # 1. Tổng phản lực = tổng tải
    goi_nut = [f"{d}@{t}" for (d, t) in m["goi"]]
    for c in cases:
        ry = sum(mo.nodes[n].RxnFY.get(c, 0) for n in goi_nut)
        rz = sum(mo.nodes[n].RxnFZ.get(c, 0) for n in goi_nut)
        fy, fz = kv["tongTai"][c]
        # phạm vi khung phẳng: ràng buộc UX RY RZ ở mọi nút không nhận lực trong mặt phẳng nên tổng RY, RZ vẫn phải bằng tải
        st.xet("Cân bằng tổng thể ΣR + ΣF (kN)", ry + fy, max(abs(fy), 1)); st.xet("Cân bằng tổng thể ΣR + ΣF (kN)", rz + fz, max(abs(fz), 1))

    # 2. Chuyển vị, phản lực, nội lực đầu thanh khung
    so_so = 0
    chuan = []  # (khung, case, đại lượng, |lệch|, max|đại lượng| của khung trong trường hợp đó)
    for k in kv["khung"]:
        gom = {}
        for n in k["nut"]:
            vt = n["vt"]
            for ci, c in enumerate(cases):
                uy, uz, _ = n["u"][ci]
                st.xet("Chuyển vị nút uY (mm)", (mo.nodes[vt].DY[c] - uy) * 1000, uy * 1000)
                st.xet("Chuyển vị nút uZ (mm)", (mo.nodes[vt].DZ[c] - uz) * 1000, uz * 1000)
                gom.setdefault((c, "u"), []).append((math.hypot(mo.nodes[vt].DY[c] - uy, mo.nodes[vt].DZ[c] - uz), math.hypot(uy, uz)))
                if "phanLuc" in n:
                    ry, rz, mm = n["phanLuc"][ci]
                    nd = mo.nodes[vt]
                    st.xet("Phản lực RY (kN)", nd.RxnFY[c] - ry, ry)
                    st.xet("Phản lực RZ (kN)", nd.RxnFZ[c] - rz, rz)
                    if "RX" in m["goi"].get(tuple(vt.split("@")), []) and pham_vi == "KhungPhang" or abs(mm) > 1e-9:
                        st.xet("Phản lực M (kNm)", nd.RxnMX[c] - mm, mm)
        for t in k["thanh"]:
            dau_d, cuoi_d = t["duong"][0], t["duong"][-1]
            for ci, c in enumerate(cases):
                vals = t["noiLuc"][ci]
                for (ten_d, vt, kyvong) in ((dau_d, t["dau"], vals[0:3]), (cuoi_d, t["cuoi"], vals[3:6])):
                    N, V, M = noi_luc_dau(mo, thanh, ten_d, vt, c)
                    st.xet("Lực dọc N (kN)", N - kyvong[0], kyvong[0])
                    st.xet("|Lực cắt V| (kN)", abs(V) - abs(kyvong[1]), kyvong[1])
                    st.xet("|Mô men M| (kNm)", abs(M) - abs(kyvong[2]), kyvong[2])
                    gom.setdefault((c, "M"), []).append((abs(abs(M) - abs(kyvong[2])), abs(kyvong[2])))
                    gom.setdefault((c, "N"), []).append((abs(N - kyvong[0]), abs(kyvong[0])))
                    so_so += 1
        for (c, q), ls in gom.items():
            mx = max(v for _, v in ls)
            if mx > 1e-6:
                chuan.append((k["ten"], c, q, max(d for d, _ in ls), mx))
    p(f"So {so_so} cặp đầu thanh × trường hợp, {sum(len(k['nut']) for k in kv['khung'])} nút khung × {len(cases)} trường hợp:")
    p()
    p("| Đại lượng | Sai số tương đối lớn nhất | Lệch tại đó | Giá trị kỳ vọng tại đó |")
    p("|---|---|---|---|")
    dat = True
    for khoa, (e, lech, tc) in st.max.items():
        p(f"| {khoa} | {e:.2e} | {lech:+.4f} | {tc:.4f} |")
        if e > a.nguong:
            dat = False
    p()
    if pham_vi == "KhungPhang":
        p(f"**Kết luận: {'ĐẠT' if dat and on_dinh else 'KHÔNG ĐẠT'}** – ngưỡng sai số tương đối {a.nguong:g} (so với max(1, |giá trị|)).")
    else:
        p("Phạm vi không gian: lệch là ảnh hưởng không gian thật (xà gồ, thanh chống, giằng nối các khung) – không phải lỗi tệp; "
          "cân bằng tổng thể phải đạt. Bảng trên chia cho max(1, |giá trị|) nên phóng đại lệch ở giá trị nhỏ; bảng dưới chia cho giá trị lớn nhất "
          "của cùng đại lượng trong cùng khung, cùng trường hợp (|Δ| / max|·|):")
        p()
        dh = kv.get("khungDienHinh")
        ten_q = {"M": "Mô men M", "N": "Lực dọc N", "u": "Chuyển vị nút"}
        p("| Đại lượng | Khung điển hình " + str(dh) + " – lớn nhất | Mọi khung – trung vị | Mọi khung – lớn nhất (khung, trường hợp) |")
        p("|---|---|---|---|")
        for q in ("M", "N", "u"):
            ds = [(d / mx, kh, c) for (kh, c, qq, d, mx) in chuan if qq == q]
            if not ds:
                continue
            ds_dh = [x for x in ds if x[1] == dh]
            ds.sort()
            lon = ds[-1]
            p(f"| {ten_q[q]} | {max(ds_dh)[0] * 100 if ds_dh else float('nan'):.1f} % | {ds[len(ds) // 2][0] * 100:.1f} % | {lon[0] * 100:.1f} % ({lon[1]}, {lon[2]}) |")
        p()
        e_cb = st.max.get("Cân bằng tổng thể ΣR + ΣF (kN)", (0,))[0]
        dat = e_cb < 1e-6 and on_dinh
        p(f"**Kết luận: {'ĐẠT' if dat else 'KHÔNG ĐẠT'}** – mô hình ổn định, cân bằng tổng thể sai số {e_cb:.1e}.")
    p()

    # 3. Đối chiếu nội lực thiết kế mốc 7
    if a.thiet_ke:
        dat = doi_chieu_thiet_ke(a.thiet_ke, kv, m, mo, thanh, p, pham_vi) and dat

    # 4. Tiết diện
    if a.mo_hinh:
        dat = doi_chieu_tiet_dien(a.mo_hinh, m, p, pham_vi) and dat

    if a.bang_etabs:
        bang_etabs(kv, m, p)

    bc = "\n".join(dong) + "\n"
    print(bc)
    if a.bao_cao:
        with open(a.bao_cao, "a", encoding="utf-8") as f:
            f.write(bc + "\n")
    return 0 if dat else 3


def bang_etabs(kv, m, p):
    """Bảng giá trị kỳ vọng tại hai đầu mỗi cấu kiện của khung điển hình – để kỹ sư so trong ETABS (Display → Frame Forces / Tables)."""
    dh = kv["khungDienHinh"]
    k = next(x for x in kv["khung"] if x["ten"] == dh)
    cases = kv["truongHop"]
    c0 = cases[0]
    gio = next((c for c in cases if c.startswith("GIO")), cases[-1])
    p(f"**Giá trị để so khi mở trong ETABS – khung điển hình trục {dh}** (bộ giải phần mềm; N kéo +, kN; M trong mặt phẳng khung, kNm, "
      f"so trị tuyệt đối với M3 của ETABS vì dấu phụ thuộc trục địa phương). Đường ETABS và đầu thanh tra theo nhãn trong tệp; "
      f"\"I\" là đầu dưới (cột) / đầu có Y nhỏ hơn hoặc thấp hơn (kèo).")
    p()
    p(f"| Cấu kiện | Đường ETABS | Đầu | N {c0} | M {c0} | N {gio} | M {gio} | Bao TTGH I: M max (tổ hợp) | M min (tổ hợp) |")
    p("|---|---|---|---|---|---|---|---|---|")
    ci0, cig = cases.index(c0), cases.index(gio)
    nhom = {}
    for t in k["thanh"]:
        nhom.setdefault(t["maKc"], []).append(t)
    for ma, ds in nhom.items():
        ds.sort(key=lambda t: t["xDau"])
        for (t, dau) in ((ds[0], True), (ds[-1], False)):
            off = 0 if dau else 3
            d = t["duong"][0] if dau else t["duong"][-1]
            bao = t["baoTTGH1"].get("Mdau" if dau else "Mcuoi")
            v0, vg = t["noiLuc"][ci0], t["noiLuc"][cig]
            vt = t["dau"] if dau else t["cuoi"]
            p(f"| {ma} | {d} | {vt} | {v0[off]:.2f} | {v0[off + 2]:.2f} | {vg[off]:.2f} | {vg[off + 2]:.2f} | "
              f"{(f'{bao[0]:.2f} ({bao[1]})' if bao else '–')} | {(f'{bao[2]:.2f} ({bao[3]})' if bao else '–')} |")
    p()


def to_hop_dau(mo, thanh, ten_d, vt, he_so):
    N = V = M = 0.0
    for c, k in he_so.items():
        n, v, mm = noi_luc_dau(mo, thanh, ten_d, vt, c)
        N += k * n; V += k * v; M += k * mm
    return N, V, M


def doi_chieu_thiet_ke(tep, kv, m, mo, thanh, p, pham_vi):
    """So nội lực tổ hợp dùng trong thiết kế mốc 7 với tổ hợp tính lại từ kết quả PyNite của tệp .e2k (tại đầu thanh)."""
    to_hop = kv["toHop"]
    tra = {}
    for k in kv["khung"]:
        for t in k["thanh"]:
            tra.setdefault((k["ten"], t["phanTu"]), []).append(t)
    ds = []  # (mô tả, kỳ vọng N, V, M, tính N, V, M)
    if tep.endswith(".json"):
        d = json.load(open(tep, encoding="utf-8"))
        bo_qua = set()
        for ck in d["cauKien"]:
            khung = ck["khung"][2:] if ck["khung"].startswith("K-") else ck["khung"]
            ds_t = tra.get((khung, ck["ma"]), [])
            if not ds_t:
                bo_qua.add(ck["ma"])
                continue
            lan = {}
            for diem in ck["diem"]:
                s = diem["s_m"]
                k_s = round(s, 6)
                lan[k_s] = lan.get(k_s, 0) + 1
                cuoi = [t for t in ds_t if abs(t["xCuoi"] - s) < 1e-6]
                dau = [t for t in ds_t if abs(t["xDau"] - s) < 1e-6]
                # điểm lặp tại nút: lần 1 = cuối thanh dưới, lần 2 = đầu thanh trên
                if cuoi and (lan[k_s] == 1 or not dau):
                    t = cuoi[0]; ten_d, vt = t["duong"][-1], t["cuoi"]
                elif dau:
                    t = dau[0]; ten_d, vt = t["duong"][0], t["dau"]
                else:
                    continue
                for th, (N, M, V) in zip(ck["toHop"], diem["noiLuc_N_M_V"]):
                    n2, v2, m2 = to_hop_dau(mo, thanh, ten_d, vt, to_hop[th]["heSo"])
                    ds.append((f"{ck['khung']} {ck['ma']} s={s:g} {th}", N, V, M, n2, v2, m2))
        nguon = "KIEM-CHUNG-THEP.json (mốc 7 luồng A: nội lực các tổ hợp nguy hiểm tại các điểm kiểm tra trùng đầu thanh)"
        if bo_qua:
            nguon += f"; bỏ qua {', '.join(sorted(bo_qua))} (thiết kế đánh vị trí theo cấu kiện gộp, không trùng đầu thanh sơ đồ – đã so qua nội lực đầu thanh ở bảng trên)"
    else:
        import openpyxl
        wb = openpyxl.load_workbook(tep, data_only=True)
        ws = wb.worksheets[0]
        mau = re.compile(r"^(\S+) (\S+) z=([\d.,-]+) m (\S+): N=(-?[\d.,]+) kN, M=(-?[\d.,]+) kNm")
        for r in ws.iter_rows(min_row=4, values_only=True):
            if not r or not isinstance(r[6], str):
                continue
            mm = mau.match(r[6])
            if not mm:
                continue
            truc, ma, z, th, N, M = mm.groups()
            z = float(z.replace(",", "."))
            N, M = float(N.replace(",", ".")), float(M.replace(",", "."))
            khung = truc
            cand = []
            for t in tra.get((khung, ma), []):
                for dau in (True, False):
                    x = t["xDau"] if dau else t["xCuoi"]
                    if abs(x - z) < 0.06:
                        cand.append((abs(x - z), not dau, t, dau))
            if not cand:
                continue
            _, _, t, dau = min(cand, key=lambda c: (c[0], c[1]))
            ten_d, vt = (t["duong"][0], t["dau"]) if dau else (t["duong"][-1], t["cuoi"])
            n2, v2, m2 = to_hop_dau(mo, thanh, ten_d, vt, to_hop[th]["heSo"])
            ds.append((f"K-{khung} {ma} z={z:g} {th}", -N, None, M, n2, v2, m2))  # bảng BTCT ghi N nén dương
        nguon = "TIET-DIEN-BTCT.xlsx cột \"Chi phối\" (mốc 7 luồng B, giá trị làm tròn 1 kN / 1 kNm)"
    if not ds:
        p(f"Không tìm thấy nội lực thiết kế để đối chiếu trong {os.path.basename(tep)}.")
        return True
    lam_tron = not tep.endswith(".json")
    emax, mo_ta = 0.0, ""
    for (mt, N, V, M, n2, v2, m2) in ds:
        cap = [("N", N, n2, False), ("M", M, m2, True)] + ([("V", V, v2, True)] if V is not None else [])
        for (ten_q, a_, b_, tri_tuyet_doi) in cap:
            lech = abs(abs(a_) - abs(b_)) if tri_tuyet_doi else abs(a_ - b_)
            e = lech if lam_tron else lech / max(1.0, abs(a_))
            if e > emax:
                emax, mo_ta = e, f"{mt}, {ten_q}: thiết kế {a_:.3f}, từ .e2k {b_:.3f}"
    nguong = 0.5 + 1e-6 if lam_tron else 1e-4
    p(f"**Đối chiếu nội lực thiết kế mốc 7** – nguồn: {nguon}.")
    p()
    p(f"{len(ds)} bộ (điểm × tổ hợp) – N, M{', V' if not lam_tron else ''} tính lại từ kết quả PyNite của tệp .e2k theo hệ số tổ hợp trong tệp: "
      f"{'lệch tuyệt đối lớn nhất ' + format(emax, '.3f') + ' kN / kNm' if lam_tron else 'sai số tương đối lớn nhất ' + format(emax, '.2e')} ({mo_ta}).")
    for (mt, N, V, M, n2, v2, m2) in ds[:3]:
        p(f"- {mt}: thiết kế N = {N:.2f} kN, M = {M:.2f} kNm → từ .e2k N = {n2:.2f} kN, M = {m2:.2f} kNm")
    if pham_vi != "KhungPhang":
        rel = sorted(abs(abs(M) - abs(m2)) / max(1.0, max(abs(x[3]) for x in ds)) for (mt, N, V, M, n2, v2, m2) in ds)
        p(f"- Phạm vi không gian (chỉ để biết): |ΔM| / max|M| của các điểm thiết kế: trung vị {rel[len(rel) // 2] * 100:.1f} %, lớn nhất {rel[-1] * 100:.1f} %. "
          "Thiết kế mốc 7 dùng khung phẳng; so sánh đúng là bản KHUNG PHẲNG.")
        p()
        return True
    ok = emax <= nguong
    p(f"- Ngưỡng {'0,5 kN / kNm (bảng thiết kế làm tròn tới 1 kN / 1 kNm)' if lam_tron else format(nguong, 'g') + ' (tương đối; số liệu thiết kế ghi 4 chữ số thập phân)'}: **{'ĐẠT' if ok else 'KHÔNG ĐẠT'}**")
    p()
    return ok if pham_vi == "KhungPhang" else True


def doi_chieu_tiet_dien(tep, m, p, pham_vi="KhongGian"):
    d = json.load(open(tep, encoding="utf-8"))
    kc = d.get("ketCau", {})
    dung = {g["td"] for g in m["gan"].values()}
    ten_td = set(m["td"])
    dong = []
    ok = True

    def ten_i(x):
        f = lambda v: ("%g" % v)
        return f"I{f(x['h'])}x{f(x['b'])}x{f(x['tw'])}x{f(x['tf'])}"

    loai_khung = d.get("khoiNha", {}).get("loaiKhung")
    for k, mo_ta in (("cotBien", "Cột biên"), ("cotGiua", "Cột giữa"), ("cotHoi", "Cột hồi"), ("keo", "Kèo"), ("nach", "Nách (đầu vát)"), ("damCauTruc", "Dầm cầu trục")):
        x = kc.get(k) or (d.get("cauTruc", [{}])[0].get("damCauTruc") if k == "damCauTruc" and d.get("cauTruc") else None)
        if not x or "h" not in x:
            continue
        if loai_khung == "Btct" and "tw" not in x:
            ten = f"BT{x['b']:g}x{x['h']:g}"
        elif "tw" in x:
            ten = ten_i(x)
        else:
            continue
        if k == "nach":
            # nách vát chia đoạn lăng trụ: h mỗi đoạn nằm giữa h kèo và h nách
            hk = kc["keo"]["h"]
            co = sorted({m["td"][t]["D"] * 1000 for t in dung if m["td"][t]["dang"] == "I/Wide Flange" and hk < m["td"][t]["D"] * 1000 <= x["h"] + 1e-6})
            dong.append(f"| {mo_ta} | {ten} | đoạn vát h = {', '.join('%g' % h for h in co)} mm (trong khoảng {hk:g}–{x['h']:g}) | {'ĐẠT' if co else 'KHÔNG ĐẠT'} |")
            ok = ok and bool(co)
            continue
        co = ten in ten_td and ten in dung
        if k == "damCauTruc" and pham_vi == "KhungPhang":
            dong.append(f"| {mo_ta} | {ten} | chỉ có trong bản không gian | – |")
            continue
        dong.append(f"| {mo_ta} | {ten} | {'có, được gán cho thanh' if co else 'KHÔNG CÓ'} | {'ĐẠT' if co else 'KHÔNG ĐẠT'} |")
        ok = ok and co
    vp = kc.get("vanPhong")
    if vp and "cotB" in vp:
        for ten, mo_ta in ((f"BT{vp['cotB']:g}x{vp['cotH']:g}", "Cột văn phòng"), (f"BT{vp['damB']:g}x{vp['damH']:g}", "Dầm văn phòng")):
            co = ten in dung
            dong.append(f"| {mo_ta} | {ten} | {'có, được gán cho thanh' if co else 'không có trong khung phẳng (chỉ ở bản không gian / dầm dọc)'} | {'ĐẠT' if co else '–'} |")
    p(f"**Đối chiếu tiết diện** với tiết diện đã chọn trong `{os.path.basename(tep)}` (mục ketCau):")
    p()
    p("| Cấu kiện | Tiết diện đã chọn | Trong tệp .e2k | Kết luận |")
    p("|---|---|---|---|")
    for x in dong:
        p(x)
    p()
    return ok


if __name__ == "__main__":
    sys.exit(main())
