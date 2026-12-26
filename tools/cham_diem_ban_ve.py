#!/usr/bin/env python3
"""Chấm điểm độ chi tiết và dò lỗi bộ bản vẽ kết cấu thép (DXF), so với bộ mẫu chuẩn KC1.

Cách dùng:
  python3 tools/cham_diem_ban_ve.py <tệp.dxf | thư mục> ... [--do-loi] [--json ket_qua.json]
  python3 tools/cham_diem_ban_ve.py KC1.dxf --so-to 181 --tao-chuan tools/chuan_kc1.json   (lập chuẩn một lần)

ĐIỂM CHI TIẾT (0–100) gồm các chỉ số tính trên mỗi tờ, so với chỉ số của bộ mẫu chuẩn (tools/chuan_kc1.json):
  - Kích thước (DIMENSION) / tờ
  - Bu lông thể hiện (lỗ, ký hiệu, khối bu lông) / tờ
  - Ghi quy cách (PL20x400x600, M20x70, I600x250x8x12 …) / tờ
  - Hình có tên (MẶT CẮT, MẶT ĐỨNG, MẶT BÍCH, CHI TIẾT …) / tờ
  - Ghi chú + đường dẫn / tờ
  - Độ phủ tờ chi tiết cấu kiện: tỷ lệ tên cấu kiện (C-A, K-A-B.1, SC6-3 …) có tờ "CHI TIẾT …" riêng
Mỗi chỉ số được điểm = trọng số × min(1, giá trị / giá trị chuẩn).

DÒ LỖI (--do-loi): chữ chồng chữ, chữ in quá nhỏ, đối tượng dài 0, đường trùng nhau, đối tượng ở lớp 0,
kích thước trùng nhau / bằng 0, chữ ra ngoài khung tên, tờ chi tiết không có kích thước, cấu kiện thiếu tờ chi tiết.
ĐIỂM SẠCH LỖI = 100 − 5 × số LỖI − 1 × số CẢNH BÁO (không âm). ĐIỂM TỔNG = 0,8 × chi tiết + 0,2 × sạch lỗi.

Mã thoát: 0 bình thường; 3 khi --do-loi tìm thấy LỖI.
Cần: pip install ezdxf
"""
import argparse
import json
import math
import os
import re
import sys
from collections import Counter, defaultdict

import ezdxf

TRONG_SO = {
    "kich_thuoc_to": 25,
    "bu_long_to": 15,
    "quy_cach_to": 15,
    "hinh_to": 10,
    "ghi_chu_to": 10,
    "do_phu_chi_tiet": 25,
}
TEN_CHI_SO = {
    "kich_thuoc_to": "Kích thước / tờ",
    "bu_long_to": "Bu lông thể hiện / tờ",
    "quy_cach_to": "Ghi quy cách / tờ",
    "hinh_to": "Hình có tên / tờ",
    "ghi_chu_to": "Ghi chú + đường dẫn / tờ",
    "do_phu_chi_tiet": "Độ phủ tờ chi tiết cấu kiện",
}

RE_LOP_BU_LONG = re.compile(r"(?i)bolt|bu\s*l[oô]ng|^bl$")
RE_KHOI_BU_LONG = re.compile(r"(?i)^(bl|bolt|bu\s*l[oô]ng)")
RE_QUY_CACH = re.compile(r"\d+\s*[xX×]\s*\d+")
RE_HINH = re.compile(r"^(?:%%[uU])?\s*(M[ẶA]T\s+(C[ẮA]T|Đ[ỨU]NG|B[ẰA]NG|B[ÍI]CH|C[ÁA]NH)|CHI\s+TI[ẾE]T|B[ẢA]N\s+Đ[ẾE]|S[ƠO]\s+Đ[ỒO]|KHUNG\s)")
RE_TIEU_DE_CT = re.compile(r"(?i)^(?:%%u)?\s*chi\s+ti[eế]t\s+(?:c[aấ]u\s+ki[eệ]n|c[oộ]t|k[eè]o|d[aầ]m)?\s*(.*)$")
RE_TEN_CK = re.compile(r"^[A-Z]{1,4}\d*(?:[-.][A-Z0-9]+)+$")
RE_TOKEN_CK = re.compile(r"[A-Z]{1,4}\d*(?:[-.][A-Z0-9]+)+")
RE_TO_KHUNG = re.compile(r"^(?:%%[uU])?\s*(M[ẶA]T\s+Đ[ỨU]NG\s+TRI[ỂE]N\s+KHAI|S[ƠO]\s+Đ[ỒO]\s+(T[ÍI]NH\s+)?KHUNG|KHUNG\s+K)")
RE_MA_TO = re.compile(r"^[A-Z]{1,3}-\d+$|(^|-)KC-\d+$")  # số tờ KC-05 … hoặc mã khung K-2 trên mặt bằng: không phải cấu kiện
RE_GHI_CHU_LOP = re.compile(r"(?i)ghi\s*ch|note|chi$|_chi|leader")
KHO_A1 = 841.0
# Lớp khung tờ: "20.DTC-KHUNG", "KCS_BORDER" … (không lấy lớp kèo KCS_FRAME hay khung tên DTC-KHUNGTEN)
RE_LOP_KHUNG = re.compile(r"(?i)(^|[-_. ])(khung|border)$")


def van_ban(e):
    try:
        if e.dxftype() == "MTEXT":
            return e.plain_text().strip()
        return (e.dxf.text or "").strip()
    except Exception:
        return ""


def doc_tep(duong_dan):
    doc = ezdxf.readfile(duong_dan)
    return doc, doc.modelspace()


def cac_chu(msp):
    """(chuỗi, đối tượng) của TEXT/MTEXT và thuộc tính ATTRIB trong khối."""
    out = []
    for e in msp.query("TEXT MTEXT"):
        out.append((van_ban(e), e))
    for ins in msp.query("INSERT"):
        for a in getattr(ins, "attribs", []):
            out.append(((a.dxf.text or "").strip(), a))
    return out


def ty_le_to(msp):
    """Tỷ lệ giữa đơn vị bản vẽ và mm giấy, suy từ khung tờ (lớp khung) nếu có; mặc định 1."""
    try:
        from ezdxf import bbox
        khung = [e for e in msp if RE_LOP_KHUNG.search(e.dxf.layer or "") and e.dxftype() in ("LWPOLYLINE", "LINE", "POLYLINE")]
        if not khung:
            return 1.0, None
        bb = bbox.extents(khung)
        w = bb.size.x
        if w <= 0:
            return 1.0, None
        # Khổ A0..A4 theo chiều ngang: chọn khổ gần nhất với tỷ lệ tròn
        # Khung tờ là mép giấy hoặc khung trong (lề trái 20 + phải 10): thử cả hai, lấy tỷ lệ nguyên khớp nhất
        ung = []
        for kho in (1189, 841, 594, 420, 297):
            for r in (kho, kho - 30):
                k = w / r
                if round(k) >= 1:
                    ung.append((abs(k - round(k)) / k, float(round(k))))
        sai, k = min(ung)
        if sai < 0.002:
            return k, bb
        return w / KHO_A1, bb
    except Exception:
        return 1.0, None


def dem_bu_long(msp):
    n = 0
    for ins in msp.query("INSERT"):
        if RE_KHOI_BU_LONG.match(ins.dxf.name or "") or RE_LOP_BU_LONG.search(ins.dxf.layer or ""):
            n += 1
    tam = set()
    pl = 0
    for e in msp:
        if not RE_LOP_BU_LONG.search(e.dxf.layer or ""):
            continue
        t = e.dxftype()
        if t == "CIRCLE":
            c = e.dxf.center
            tam.add((round(c.x, 0), round(c.y, 0)))
        elif t == "LWPOLYLINE":
            pl += 1
    # Hình chiếu cạnh bu lông = thân + 2 đai ốc (3 đa tuyến) → một bu lông
    return n + len(tam) + pl // 3


def chi_so(tep_list, so_to=None):
    """Đếm chỉ số chi tiết cho một tập tệp DXF (mỗi tệp một tờ, hoặc một tệp gộp nhiều tờ với --so-to)."""
    tong = Counter()
    ten_ck = set()        # tên cấu kiện xuất hiện đứng riêng (ô tên trên mặt đứng khung, sơ đồ)
    ten_ct = set()        # tên cấu kiện có tiêu đề "CHI TIẾT …"
    to_ct = 0
    for f in tep_list:
        doc, msp = doc_tep(f)
        # Đếm cả model và các layout giấy (hồ sơ xuất mỗi tờ một layout có khung nhìn)
        loai = Counter(e.dxftype() for lo in doc.layouts for e in lo)
        tong["kich_thuoc"] += loai["DIMENSION"]
        tong["duong_dan"] += loai["LEADER"] + loai["MULTILEADER"]
        tong["bu_long"] += sum(dem_bu_long(lo) for lo in doc.layouts)
        co_ct = False
        chu = [x for lo in doc.layouts for x in cac_chu(lo)]
        la_to_khung = any(s and RE_TO_KHUNG.match(s.upper()) for s, _ in chu)
        for s, e in chu:
            if not s:
                continue
            tong["chu"] += 1
            if RE_QUY_CACH.search(s):
                tong["quy_cach"] += 1
            if RE_HINH.match(s.upper()):
                tong["hinh"] += 1
            if RE_GHI_CHU_LOP.search(e.dxf.layer or "") or len(s) > 25:
                tong["ghi_chu"] += 1
            if la_to_khung and RE_TEN_CK.match(s) and not RE_MA_TO.search(s) and re.search(r"[-\d]", s):
                ten_ck.add(s)
            m = RE_TIEU_DE_CT.match(s)
            if m:
                tk = RE_TOKEN_CK.findall(m.group(1).upper())
                if tk:
                    co_ct = True
                    ten_ct.update(tk)
        if co_ct:
            # Tờ chi tiết: mọi mã cấu kiện đứng riêng trên tờ (sơ đồ vị trí, bóng tên) đều được coi là đã có chi tiết
            ten_ct.update(s for s, _ in chu if s and RE_TEN_CK.match(s))
        to_ct += 1 if co_ct else 0
    n = so_to or max(1, len(tep_list))
    phu = len(ten_ck & ten_ct) / len(ten_ck) if ten_ck else (1.0 if ten_ct else 0.0)
    return {
        "so_to": n,
        "so_to_chi_tiet_cau_kien": to_ct,
        "so_cau_kien": len(ten_ck),
        "so_cau_kien_co_chi_tiet": len(ten_ck & ten_ct),
        "cau_kien_thieu_chi_tiet": sorted(ten_ck - ten_ct),
        "tong": dict(tong),
        "kich_thuoc_to": tong["kich_thuoc"] / n,
        "bu_long_to": tong["bu_long"] / n,
        "quy_cach_to": tong["quy_cach"] / n,
        "hinh_to": tong["hinh"] / n,
        "ghi_chu_to": (tong["ghi_chu"] + tong["duong_dan"]) / n,
        "do_phu_chi_tiet": phu,
    }


def cham(cs, chuan):
    diem = {}
    for k, w in TRONG_SO.items():
        c = chuan.get(k) or 0
        r = 1.0 if c <= 0 else min(1.0, cs[k] / c)
        diem[k] = round(w * r, 1)
    return diem, round(sum(diem.values()), 1)


# ----------------------------------------------------------------- DÒ LỖI
def hop_chu(e, s):
    """Hộp chữ nhật (4 đỉnh) gần đúng của TEXT/MTEXT/ATTRIB trong toạ độ bản vẽ."""
    h = e.dxf.get("height", None) or e.dxf.get("char_height", None) or 2.5
    if e.dxftype() == "MTEXT":
        dong = s.split("\n")
        w = max(len(x) for x in dong) * h * 0.62
        hh = h * 1.5 * len(dong)
        p = e.dxf.insert
        ap = e.dxf.get("attachment_point", 1)
        cot = (ap - 1) % 3
        hang = (ap - 1) // 3
        dx = -w * cot / 2
        dy = -hh if hang == 0 else (-hh / 2 if hang == 1 else 0)
        dy = {0: -hh, 1: -hh / 2, 2: 0}[hang]
        goc = math.radians(e.dxf.get("rotation", 0) or 0)
    else:
        w = len(s) * h * 0.62 * (e.dxf.get("width", 1) or 1)
        hh = h
        hal = e.dxf.get("halign", 0)
        val = e.dxf.get("valign", 0)
        p = e.dxf.align_point if (hal or val) and e.dxf.hasattr("align_point") else e.dxf.insert
        dx = {0: 0, 1: -w / 2, 2: -w, 4: -w / 2}.get(hal, 0)
        dy = {0: 0, 1: 0, 2: -hh / 2, 3: -hh}.get(val, 0)
        goc = math.radians(e.dxf.get("rotation", 0) or 0)
    c, sn = math.cos(goc), math.sin(goc)
    pts = []
    for u, v in ((dx, dy), (dx + w, dy), (dx + w, dy + hh), (dx, dy + hh)):
        pts.append((p.x + u * c - v * sn, p.y + u * sn + v * c))
    return pts, h


def _truc(poly):
    out = []
    for i in range(4):
        x1, y1 = poly[i]
        x2, y2 = poly[(i + 1) % 4]
        out.append((-(y2 - y1), x2 - x1))
    return out


def giao_sat(a, b, bien=0.0):
    """Hai đa giác lồi (4 đỉnh) chồng nhau thật sự (thu nhỏ biên để bỏ chạm mép)."""
    for ax in _truc(a)[:2] + _truc(b)[:2]:
        l = math.hypot(*ax) or 1
        ax = (ax[0] / l, ax[1] / l)
        pa = [x * ax[0] + y * ax[1] for x, y in a]
        pb = [x * ax[0] + y * ax[1] for x, y in b]
        if max(pa) - bien <= min(pb) or max(pb) - bien <= min(pa):
            return False
    return True


def do_loi_tep(f, gioi_han=30):
    loi = []

    def them(muc, ma, nd, xy=None):
        loi.append({"muc": muc, "ma": ma, "tep": os.path.basename(f), "noi_dung": nd,
                    "xy": [round(xy[0]), round(xy[1])] if xy else None})

    _, msp = doc_tep(f)
    k, khung = ty_le_to(msp)

    # 1. Chữ: hộp, cỡ in, ra ngoài khung
    hop = []
    nho = 0
    for s, e in cac_chu(msp):
        if not s or e.dxftype() == "ATTRIB" and e.is_invisible:
            continue
        try:
            pts, h = hop_chu(e, s)
        except Exception:
            continue
        if h / k < 1.8 - 1e-6:
            nho += 1
            if nho <= 3:
                them("CẢNH BÁO", "CHU_NHO", f"Chữ in cao {h / k:.1f} mm (< 1,8 mm): '{s[:40]}'", pts[0])
        if khung is not None:
            x0, y0, x1, y1 = khung.extmin.x, khung.extmin.y, khung.extmax.x, khung.extmax.y
            if any(px < x0 - 1 or px > x1 + 1 or py < y0 - 1 or py > y1 + 1 for px, py in pts):
                them("LỖI", "CHU_NGOAI_KHUNG", f"Chữ ra ngoài khung tờ: '{s[:40]}'", pts[0])
        hop.append((pts, h, s))
    if nho > 3:
        them("CẢNH BÁO", "CHU_NHO", f"… tổng {nho} chữ in nhỏ hơn 1,8 mm")
    # Chữ số kích thước cũng tham gia kiểm tra chồng (hình tràn sang bảng: số kích thước đè chữ trong bảng)
    for e in msp.query("DIMENSION"):
        try:
            ds = e.dimstyle
            h = (e.get_dim_style().get("dimtxt") or ds.dxf.get("dimtxt", 2.5)) * (ds.dxf.get("dimscale", 1) or 1)
            p = e.dxf.text_midpoint
            nd = e.dxf.text if e.dxf.text not in ("", "<>") else f"{e.get_measurement():.0f}"
            w = len(nd) * h * 0.62
            goc = math.radians(e.dxf.get("text_rotation", None) or e.dxf.get("angle", 0) or 0)
            c, sn = math.cos(goc), math.sin(goc)
            pts = [(p.x + u * c - v * sn, p.y + u * sn + v * c) for u, v in ((-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2))]
            hop.append((pts, h, "KT " + nd))
        except Exception:
            continue

    # Chữ chồng chữ: lưới không gian
    o = defaultdict(list)
    cau = 0
    for i, (pts, h, s) in enumerate(hop):
        xs = [p[0] for p in pts]
        ys = [p[1] for p in pts]
        hop[i] = (pts, h, s, (min(xs), min(ys), max(xs), max(ys)))
    if hop:
        buoc = max(1.0, 20 * sorted(x[1] for x in hop)[len(hop) // 2])
        for i, (_, _, _, bb) in enumerate(hop):
            for gx in range(int(bb[0] // buoc), int(bb[2] // buoc) + 1):
                for gy in range(int(bb[1] // buoc), int(bb[3] // buoc) + 1):
                    o[(gx, gy)].append(i)
        da = set()
        for ds in o.values():
            for a in range(len(ds)):
                for b in range(a + 1, len(ds)):
                    i, j = ds[a], ds[b]
                    if (i, j) in da:
                        continue
                    da.add((i, j))
                    A, B = hop[i], hop[j]
                    ba, bb = A[3], B[3]
                    if ba[2] <= bb[0] or bb[2] <= ba[0] or ba[3] <= bb[1] or bb[3] <= ba[1]:
                        continue
                    if A[2] == B[2] and abs(ba[0] - bb[0]) < 1e-3 and abs(ba[1] - bb[1]) < 1e-3:
                        cau += 1
                        if cau <= gioi_han:
                            them("LỖI", "CHU_TRUNG", f"Hai chữ trùng khít: '{A[2][:30]}'", A[0][0])
                        continue
                    bien = 0.2 * min(A[1], B[1])
                    if giao_sat(A[0], B[0], bien):
                        cau += 1
                        if cau <= gioi_han:
                            them("LỖI", "CHU_CHONG", f"Chữ chồng chữ: '{A[2][:30]}' ↔ '{B[2][:30]}'", A[0][0])
        if cau > gioi_han:
            them("LỖI", "CHU_CHONG", f"… tổng {cau} cặp chữ chồng nhau")

    # 2. Hình học: dài 0, trùng nhau, lớp 0
    seen = Counter()
    zero = 0
    lop0 = 0
    for e in msp:
        t = e.dxftype()
        if (e.dxf.layer or "0") == "0" and t not in ("VIEWPORT",):
            lop0 += 1
        if t == "LINE":
            a, b = e.dxf.start, e.dxf.end
            if (a - b).magnitude < 1e-6:
                zero += 1
                continue
            key = tuple(sorted([(round(a.x, 1), round(a.y, 1)), (round(b.x, 1), round(b.y, 1))])) + (e.dxf.layer,)
            seen[("L",) + key] += 1
        elif t == "CIRCLE":
            if e.dxf.radius <= 1e-9:
                zero += 1
                continue
            c = e.dxf.center
            seen[("C", round(c.x, 1), round(c.y, 1), round(e.dxf.radius, 1), e.dxf.layer)] += 1
        elif t == "DIMENSION":
            try:
                d1, d2 = e.dxf.defpoint2, e.dxf.defpoint3
                if (d1 - d2).magnitude < 1e-6:
                    zero += 1
                    them("LỖI", "KT_BANG_0", "Kích thước đo bằng 0", (d1.x, d1.y))
                    continue
                p = e.dxf.defpoint
                key = tuple(sorted([(round(d1.x), round(d1.y)), (round(d2.x), round(d2.y))])) + (round(p.x), round(p.y))
                seen[("D",) + key] += 1
            except Exception:
                pass
    if zero:
        them("CẢNH BÁO", "DAI_0", f"{zero} đối tượng có chiều dài / bán kính bằng 0")
    trung = sum(v - 1 for kk, v in seen.items() if v > 1 and kk[0] in ("L", "C"))
    if trung:
        them("CẢNH BÁO", "TRUNG_HINH", f"{trung} đường / vòng tròn vẽ trùng lên nhau")
    trung_kt = sum(v - 1 for kk, v in seen.items() if v > 1 and kk[0] == "D")
    if trung_kt:
        them("LỖI", "KT_TRUNG", f"{trung_kt} đường kích thước bị ghi trùng")
    if lop0:
        them("CẢNH BÁO", "LOP_0", f"{lop0} đối tượng nằm ở lớp 0 (nên đưa về lớp có tên)")

    # 3. Tờ chi tiết không có kích thước
    so_kt = sum(1 for _ in msp.query("DIMENSION"))
    la_ct = any(RE_TIEU_DE_CT.match(s) for s, _ in cac_chu(msp) if s)
    if la_ct and so_kt == 0:
        them("LỖI", "TO_KHONG_KT", "Tờ chi tiết không có đường kích thước nào")
    return loi


def tim_tep(dau_vao):
    out = []
    for p in dau_vao:
        if os.path.isdir(p):
            for r, _, fs in os.walk(p):
                out += [os.path.join(r, x) for x in fs if x.lower().endswith(".dxf")]
        elif p.lower().endswith(".dxf"):
            out.append(p)
    return sorted(out)


def main():
    ap = argparse.ArgumentParser(description="Chấm điểm + dò lỗi bản vẽ kết cấu DXF so với chuẩn KC1")
    ap.add_argument("vao", nargs="+", help="Tệp DXF hoặc thư mục chứa DXF (mỗi tệp một tờ)")
    ap.add_argument("--chuan", default=os.path.join(os.path.dirname(os.path.abspath(__file__)), "chuan_kc1.json"))
    ap.add_argument("--so-to", type=int, help="Số tờ (khi một tệp DXF gộp nhiều tờ)")
    ap.add_argument("--tao-chuan", help="Ghi chỉ số của bộ này thành tệp chuẩn")
    ap.add_argument("--do-phu-chuan", type=float, help="Ghi đè độ phủ chi tiết của chuẩn (KC1: 1.0, mọi cột/kèo/dầm có tờ chi tiết)")
    ap.add_argument("--do-loi", action="store_true", help="Chạy bộ dò lỗi")
    ap.add_argument("--chi", default="", help="Chỉ lấy các tệp có tên chứa chuỗi này (vd KC-)")
    ap.add_argument("--json", help="Ghi kết quả JSON")
    a = ap.parse_args()

    tep = [f for f in tim_tep(a.vao) if a.chi in os.path.basename(f)]
    if not tep:
        print("Không có tệp DXF nào.")
        return 1
    cs = chi_so(tep, a.so_to)
    if a.tao_chuan:
        chuan = {k: cs[k] for k in TRONG_SO}
        chuan["so_to"] = cs["so_to"]
        if a.do_phu_chuan is not None:
            chuan["do_phu_chi_tiet"] = a.do_phu_chuan
        chuan["nguon"] = " + ".join(os.path.basename(x) for x in tep)
        with open(a.tao_chuan, "w", encoding="utf-8") as fo:
            json.dump(chuan, fo, ensure_ascii=False, indent=2)
        print(f"Đã ghi chuẩn {a.tao_chuan}: " + ", ".join(f"{k}={chuan[k]:.2f}" for k in TRONG_SO))
        return 0

    chuan = json.load(open(a.chuan, encoding="utf-8")) if os.path.exists(a.chuan) else {}
    diem, tong = cham(cs, chuan)
    print(f"=== CHẤM ĐIỂM BẢN VẼ ({len(tep)} tệp, {cs['so_to']} tờ; chuẩn: {chuan.get('nguon', '—')}) ===")
    print(f"{'Chỉ số':34}{'Bộ này':>10}{'Chuẩn':>10}{'Điểm':>8}{'/Tối đa':>9}")
    for k, w in TRONG_SO.items():
        print(f"{TEN_CHI_SO[k]:34}{cs[k]:>10.2f}{(chuan.get(k) or 0):>10.2f}{diem[k]:>8.1f}{w:>9}")
    print(f"Số tờ chi tiết cấu kiện: {cs['so_to_chi_tiet_cau_kien']}; cấu kiện có chi tiết {cs['so_cau_kien_co_chi_tiet']}/{cs['so_cau_kien']}")
    if cs["cau_kien_thieu_chi_tiet"]:
        print("Cấu kiện chưa có tờ chi tiết: " + ", ".join(cs["cau_kien_thieu_chi_tiet"][:40]))
    print(f"ĐIỂM CHI TIẾT: {tong:.1f}/100")
    kq = {"chi_so": cs, "diem": diem, "diem_chi_tiet": tong}
    ma = 0
    if a.do_loi:
        loi = []
        for f in tep:
            loi += do_loi_tep(f)
        for ck in cs["cau_kien_thieu_chi_tiet"]:
            loi.append({"muc": "CẢNH BÁO", "ma": "THIEU_TO_CT", "tep": "*", "noi_dung": f"Cấu kiện {ck} chưa có tờ chi tiết", "xy": None})
        nl = sum(1 for x in loi if x["muc"] == "LỖI")
        nc = sum(1 for x in loi if x["muc"] == "CẢNH BÁO")
        sach = max(0.0, 100 - 5 * nl - nc)
        print(f"\n=== DÒ LỖI: {nl} lỗi, {nc} cảnh báo ===")
        for x in loi[:200]:
            xy = f" @({x['xy'][0]},{x['xy'][1]})" if x["xy"] else ""
            print(f"  [{x['muc']}] {x['tep']}: {x['noi_dung']}{xy}")
        tong_all = round(0.8 * tong + 0.2 * sach, 1)
        print(f"ĐIỂM SẠCH LỖI: {sach:.0f}/100")
        print(f"ĐIỂM TỔNG: {tong_all:.1f}/100")
        kq.update({"loi": loi, "diem_sach_loi": sach, "diem_tong": tong_all})
        ma = 3 if nl else 0
    if a.json:
        with open(a.json, "w", encoding="utf-8") as fo:
            json.dump(kq, fo, ensure_ascii=False, indent=2)
    return ma


if __name__ == "__main__":
    sys.exit(main())
