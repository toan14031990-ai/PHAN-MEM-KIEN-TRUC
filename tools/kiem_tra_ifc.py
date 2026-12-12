#!/usr/bin/env python3
"""Kiểm tra độc lập tệp IFC do `nhaxuong ifc` xuất, bằng IfcOpenShell (không dùng mã C#).

Mở lại tệp IFC, dựng hình học bằng nhân hình học của IfcOpenShell rồi so với bảng giá trị kỳ vọng
<ten>_KIEM-TRA-IFC.json (tính trực tiếp từ mô hình, không qua placement IFC):
  1. Tệp đúng schema IFC4, qua bộ kiểm tra ifcopenshell.validate (kiểu thuộc tính, số lượng, quan hệ);
  2. GlobalId duy nhất, đủ 22 ký tự; mọi phần tử nằm trong đúng một tầng (hoặc thuộc IfcRoof);
  3. Cao độ (IfcBuildingStorey): Elevation và placement khớp; lưới trục IfcGrid đủ trục, đúng toạ độ;
  4. Đủ đối tượng: số lượng theo lớp IFC; từng phần tử đúng lớp, PredefinedType, tầng, vật liệu;
  5. Đúng vị trí: hộp bao hình học IfcOpenShell của từng phần tử khớp hộp bao kỳ vọng (sai số 1 mm);
  6. Liên hệ hình học: cột đứng trên cổ móng, kèo gối đúng mặt cột, cửa nằm trong lỗ của tường chủ,
     nền ±0.000, mặt mái thuộc IfcRoof, xà gồ nằm trên kèo.

Cách dùng: python3 tools/kiem_tra_ifc.py <tep.ifc> <tep_KIEM-TRA-IFC.json> [--bao-cao <tep.md>]
Mã thoát: 0 đạt; 1 có mục không đạt; 2 thiếu ifcopenshell.
"""
import sys, json, argparse, math, time
from collections import Counter, defaultdict

try:
    import numpy as np
    import ifcopenshell, ifcopenshell.geom, ifcopenshell.validate
    import ifcopenshell.util.element as uel
    import ifcopenshell.util.placement as upl
except ImportError as ex:  # pragma: no cover
    print("Cần python3 + ifcopenshell + numpy:", ex)
    sys.exit(2)

DUNG_SAI = 1.0  # mm


class KetQua:
    def __init__(self):
        self.muc = []  # (ten, dat, chi_tiet)

    def them(self, ten, dat, chi_tiet=""):
        self.muc.append((ten, bool(dat), chi_tiet))
        return dat

    @property
    def dat(self):
        return all(d for _, d, _ in self.muc)


def hop_bao_ifc(f):
    """Hộp bao (mm, toạ độ thế giới) của mọi phần tử có hình học, dựng bằng nhân hình học IfcOpenShell."""
    st = ifcopenshell.geom.settings()
    st.set("use-world-coords", True)
    st.set("disable-opening-subtractions", False)
    kq = {}
    it = ifcopenshell.geom.iterator(st, f, include=None)
    if it.initialize():
        while True:
            sh = it.get()
            v = np.array(sh.geometry.verts).reshape(-1, 3) * 1000.0
            if len(v):
                kq[sh.guid] = (v.min(0), v.max(0))
            if not it.next():
                break
    return kq


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("ifc"); ap.add_argument("bang")
    ap.add_argument("--bao-cao", default=None)
    a = ap.parse_args()
    t0 = time.time()
    bang = json.load(open(a.bang, encoding="utf-8"))
    f = ifcopenshell.open(a.ifc)
    kq = KetQua()

    # 1. schema + validate
    kq.them("Schema IFC4", f.schema == "IFC4", f.schema)
    log = ifcopenshell.validate.json_logger()
    ifcopenshell.validate.validate(f, log, express_rules=True)
    loi = [s for s in log.statements if str(s.get("level", "")).lower() == "error"]
    kq.them("ifcopenshell.validate: kiểu, số lượng, thuộc tính bắt buộc + luật WHERE của schema IFC4", len(loi) == 0,
            f"{len(loi)} lỗi" + ("" if not loi else ": " + "; ".join(str(x.get("message", x))[:160] for x in loi[:5])))

    # 2. GlobalId, chứa trong tầng
    gids = [e.GlobalId for e in f.by_type("IfcRoot")]
    trung = [g for g, n in Counter(gids).items() if n > 1]
    kq.them("GlobalId duy nhất, 22 ký tự", not trung and all(len(g) == 22 for g in gids), f"{len(gids)} GlobalId, trùng {len(trung)}")
    sp = [e for e in f.by_type("IfcElement") if not e.is_a("IfcOpeningElement") and not e.is_a("IfcFeatureElement")] + list(f.by_type("IfcGrid"))
    khong_tang = []
    for e in sp:
        n = len([r for r in getattr(e, "ContainedInStructure", []) or []])
        agg = [r for r in getattr(e, "Decomposes", []) or []]
        if not ((n == 1 and not agg) or (n == 0 and len(agg) == 1 and agg[0].RelatingObject.is_a("IfcRoof"))):
            khong_tang.append(e.GlobalId)
    kq.them("Mọi phần tử nằm trong đúng một tầng (mặt mái thuộc IfcRoof)", not khong_tang, f"{len(sp)} phần tử, lỗi {len(khong_tang)}")

    # 3. cao độ, lưới trục
    sai_tang = []
    for c in bang["caoDo"]:
        s = f.by_guid(c["gid"])
        z = upl.get_local_placement(s.ObjectPlacement)[2][3]
        if abs(s.Elevation - c["z"]) > 0.01 or abs(z - c["z"]) > 0.01:
            sai_tang.append(f'{c["ma"]}: {s.Elevation} / {z} ≠ {c["z"]}')
    kq.them(f'Cao độ: {len(bang["caoDo"])} IfcBuildingStorey đúng Elevation + placement', not sai_tang and len(f.by_type("IfcBuildingStorey")) == len(bang["caoDo"]), "; ".join(sai_tang))
    grids = f.by_type("IfcGrid")
    truc = {}
    for g in grids:
        M = upl.get_local_placement(g.ObjectPlacement)
        for ax in list(g.UAxes) + list(g.VAxes):
            p = [M @ np.array([*pt.Coordinates[:2], 0, 1]) for pt in ax.AxisCurve.Points]
            truc[ax.AxisTag] = (ax in g.UAxes, p[0][:3], p[-1][:3])
    sai_truc = []
    for t in bang["truc"]:
        if t["ten"] not in truc:
            sai_truc.append("thiếu " + t["ten"]); continue
        u, p0, p1 = truc[t["ten"]]
        if t["ngang"]:
            ok = u and abs(p0[0] - t["toaDo"]) < 0.01 and abs(p1[0] - t["toaDo"]) < 0.01 and abs(p0[1] - t["tu"]) < 0.01 and abs(p1[1] - t["den"]) < 0.01
        else:
            ok = (not u) and abs(p0[1] - t["toaDo"]) < 0.01 and abs(p1[1] - t["toaDo"]) < 0.01 and abs(p0[0] - t["tu"]) < 0.01 and abs(p1[0] - t["den"]) < 0.01
        if not ok:
            sai_truc.append(t["ten"])
    kq.them(f'Lưới trục: {len(bang["truc"])} trục, đúng tên + toạ độ', len(grids) == 1 and not sai_truc and len(truc) == len(bang["truc"]), ", ".join(sai_truc))

    # 4. đủ đối tượng
    dem_ifc = Counter(e.is_a() for e in f.by_type("IfcProduct") if not e.is_a("IfcSpatialStructureElement"))
    sai_dem = [f"{k}: IFC {dem_ifc.get(k, 0)} ≠ mô hình {v}" for k, v in bang["demLop"].items() if dem_ifc.get(k, 0) != v]
    dem_bang = Counter(p["lop"] for p in bang["phanTu"])
    sai_dem += [f"{k}: IFC {dem_ifc.get(k, 0)} ≠ bảng {v}" for k, v in dem_bang.items() if dem_ifc.get(k, 0) != v]
    kq.them("Số lượng theo lớp IFC = số phần tử mô hình", not sai_dem, "; ".join(sai_dem))
    sai_loai, sai_tang_pt, sai_vl = [], [], []
    tang_gid = {c["ma"]: c["gid"] for c in bang["caoDo"]}
    for p in bang["phanTu"]:
        e = f.by_guid(p["gid"])
        if not e.is_a(p["lop"]) or (getattr(e, "PredefinedType", None) or "") != p["kieu"]:
            sai_loai.append(f'{p["ma"]}: {e.is_a()}/{getattr(e, "PredefinedType", None)}')
        cont = uel.get_container(e) if p["lop"] != "IfcSlab" or p["kieu"] != "ROOF" else uel.get_container(e.Decomposes[0].RelatingObject)
        if cont is None or cont.GlobalId != tang_gid.get(p["tang"]):
            sai_tang_pt.append(p["ma"])
        mat = uel.get_material(e)
        if p["vatLieu"] and (mat is None or getattr(mat, "Name", None) != p["vatLieu"]):
            sai_vl.append(p["ma"])
    kq.them("Từng phần tử đúng lớp IFC + PredefinedType", not sai_loai, "; ".join(sai_loai[:8]))
    kq.them("Từng phần tử đúng tầng (IfcRelContainedInSpatialStructure)", not sai_tang_pt, ", ".join(sai_tang_pt[:8]))
    kq.them("Từng phần tử có vật liệu đúng (IfcRelAssociatesMaterial)", not sai_vl, ", ".join(sai_vl[:8]))

    # 5. vị trí: hộp bao
    hb = hop_bao_ifc(f)
    lech_max, sai_hb, thieu_hinh = 0.0, [], []
    theo_nhom = defaultdict(float)
    for p in bang["phanTu"]:
        if p["gid"] not in hb:
            thieu_hinh.append(p["ma"]); continue
        mn, mx = hb[p["gid"]]
        tol = DUNG_SAI + (0.03 * p.get("h", 0) if p.get("tron") else 0)
        d = max(np.abs(mn - np.array(p["min"])).max(), np.abs(mx - np.array(p["max"])).max())
        theo_nhom[p["nhom"]] = max(theo_nhom[p["nhom"]], d)
        if not p.get("tron"):
            lech_max = max(lech_max, d)
        if d > tol:
            sai_hb.append(f'{p["ma"]} lệch {d:.1f} mm')
    kq.them("Mọi phần tử dựng được hình học (IfcOpenShell)", not thieu_hinh, f"{len(hb)} hình; thiếu: " + ", ".join(thieu_hinh[:8]))
    kq.them(f"Hộp bao hình học khớp mô hình (≤ {DUNG_SAI:g} mm; thanh tròn theo đa giác hoá)", not sai_hb,
            f"lệch lớn nhất (trừ thanh tròn) {lech_max:.3f} mm" + ("; " + "; ".join(sai_hb[:8]) if sai_hb else ""))

    # 6. liên hệ hình học
    pt = {p["ma"]: p for p in bang["phanTu"]}
    cot = [p for p in bang["phanTu"] if p["lop"] == "IfcColumn"]
    mong = [p for p in bang["phanTu"] if p["lop"] == "IfcFooting"]
    # 6a. cột đứng trên cổ móng (dùng hình học IFC của móng)
    sai_mong = []
    for c in cot:
        if c["gid"] not in hb: continue
        cm, cx = hb[c["gid"]]
        x, y = (cm[0] + cx[0]) / 2, (cm[1] + cx[1]) / 2
        ok = False
        for m in mong:
            if m["gid"] not in hb: continue
            mm, mx = hb[m["gid"]]
            if abs(cm[2] - mx[2]) >= 0.5:
                continue
            for co in m["coMong"]:
                if abs(x - co[0]) <= co[2] / 2 + 0.5 and abs(y - co[1]) <= co[3] / 2 + 0.5:
                    ok = True
            # móng băng không có cổ (sườn lên tới mặt móng): cột đứng trên sườn
            if not m["coMong"] and mm[0] - 0.5 <= x <= mx[0] + 0.5 and mm[1] - 0.5 <= y <= mx[1] + 0.5:
                ok = True
        if not ok:
            sai_mong.append(c["ma"])
    kq.them(f"Cột đứng trên cổ móng (chân cột = mặt cổ móng, tâm cột trong cổ móng): {len(cot)} cột", not sai_mong, ", ".join(sai_mong[:8]))
    # 6b. kèo gối đúng mặt cột: gốc placement đầu kèo nằm ở mặt cột cùng khung
    keo = [p for p in bang["phanTu"] if p["nhom"] == "Keo"]
    cot_khung = [p for p in cot if p["nhom"] == "Cot"]
    sai_keo, dem_goi = [], 0
    for k in keo:
        e = f.by_guid(k["gid"])
        M = upl.get_local_placement(e.ObjectPlacement)
        o = M[:3, 3]
        truc = [r for r in e.Representation.Representations if r.RepresentationIdentifier == "Axis"][0]
        L = truc.Items[0].Points[-1].Coordinates[2]  # biểu diễn Axis: đường tim 0 → L theo z cục bộ
        cuoi = (M @ np.array([0, 0, L, 1]))[:3]
        for q in (o, cuoi):
            gan = [c for c in cot_khung if abs(c["dau"][0] - q[0]) < 1 and abs(abs(q[1] - c["dau"][1]) - c["h"] / 2) < 1 and c["dau"][2] < q[2] <= c["cuoi"][2] + 1]
            if gan:
                dem_goi += 1
            elif any(abs(c["dau"][0] - q[0]) < 1 and abs(q[1] - c["dau"][1]) < c["h"] / 2 + 5 and abs(q[2] - c["cuoi"][2]) < 1500 for c in cot_khung):
                sai_keo.append(k["ma"])
    so_dau_keo = 2 * len([c for c in cot_khung])  # tham khảo
    kq.them(f"Kèo gối đúng mặt cột (đầu kèo tại mặt cột, dưới đỉnh cột): {dem_goi} đầu kèo", not sai_keo and dem_goi > 0, ", ".join(sai_keo[:8]))
    # 6c. cửa trong lỗ của tường chủ
    sai_cua = []
    cua = [p for p in bang["phanTu"] if p["lop"] in ("IfcDoor", "IfcWindow")]
    for c in cua:
        e = f.by_guid(c["gid"])
        fills = e.FillsVoids
        if len(fills) != 1:
            sai_cua.append(c["ma"] + " (không lấp lỗ)"); continue
        lo = fills[0].RelatingOpeningElement
        tuong = lo.VoidsElements[0].RelatingBuildingElement
        if tuong.GlobalId != c["tuongGid"]:
            sai_cua.append(c["ma"] + " (sai tường)"); continue
        if c["gid"] in hb and tuong.GlobalId in hb:
            # cửa cao hơn phần xây đi qua cả phần tấm phía trên: so với hộp bao các phần của cùng tường gốc
            dm, dx = hb[c["gid"]]; tm, tx = c["hopTuong"]
            if any(dm[i] < tm[i] - 60 or dx[i] > tx[i] + 60 for i in range(2)) or dm[2] < tm[2] - 1 or dx[2] > tx[2] + 1:
                sai_cua.append(c["ma"] + " (ngoài tường)")
    kq.them(f"Cửa lấp lỗ của đúng tường chủ, nằm trong tường: {len(cua)} cửa, {len(f.by_type('IfcOpeningElement'))} lỗ", not sai_cua, ", ".join(sai_cua[:8]))
    # 6d. nền ±0.000, mái thuộc IfcRoof
    nen = [p for p in bang["phanTu"] if p["kieu"] == "BASESLAB"]
    kq.them("Nền xưởng: mặt trên ±0.000", all(p["gid"] in hb and abs(hb[p["gid"]][1][2]) < 0.5 for p in nen) and len(nen) == 1)
    roofs = f.by_type("IfcRoof")
    mai = [p for p in bang["phanTu"] if p["kieu"] == "ROOF"]
    con = {x.GlobalId for r in roofs for rel in r.IsDecomposedBy for x in rel.RelatedObjects}
    kq.them(f"Mặt mái ({len(mai)}) thuộc IfcRoof", len(roofs) == 1 and all(p["gid"] in con for p in mai))
    # 6e. xà gồ mái nằm trên kèo: đáy xà gồ (trong khung) không thấp hơn mặt trên kèo quá 1 mm
    xg = [p for p in bang["phanTu"] if p["nhom"] == "XaGoMai"]
    sai_xg = 0
    for x in xg:
        e = f.by_guid(x["gid"]); M = upl.get_local_placement(e.ObjectPlacement)
        o = M[:3, 3]
        for k in keo:
            if not (min(k["dau"][1], k["cuoi"][1]) - 1 <= o[1] <= max(k["dau"][1], k["cuoi"][1]) + 1): continue
            # mặt trên kèo tại y theo tim kèo + h/2 / cos
            y0, z0, y1, z1 = k["dau"][1], k["dau"][2], k["cuoi"][1], k["cuoi"][2]
            if abs(y1 - y0) < 1: continue
            zt = z0 + (z1 - z0) * (o[1] - y0) / (y1 - y0)
            cos = abs(y1 - y0) / math.hypot(y1 - y0, z1 - z0)
            mat_tren = zt + min(k["h"], k.get("hCuoi", k["h"])) / 2 / cos  # nách: đường nút là tim kèo
            day_xg = o[2] - x["h"] / 2 / cos
            if day_xg < mat_tren - 1 or day_xg > mat_tren + 1:
                sai_xg += 1
            break
    kq.them(f"Xà gồ mái tựa lên mặt trên kèo ({len(xg)} xà gồ)", sai_xg == 0, f"{sai_xg} xà gồ lệch")

    # báo cáo
    ten = bang.get("tep", a.ifc)
    dong = [f"### {ten}", "", f"Công trình: {bang.get('congTrinh','')} – khung {bang.get('vatLieuKhung','')}, tiết diện {'ĐÃ TÍNH' if bang.get('tietDienDaTinh') else 'SƠ BỘ'}; "
            f"IfcOpenShell {ifcopenshell.version}; {len(f.by_type('IfcRoot'))} đối tượng gốc; {time.time()-t0:.1f} s.", "",
            "| Lớp IFC | Số lượng |", "|---|---:|"]
    for k, v in sorted(dem_ifc.items()):
        dong.append(f"| {k} | {v} |")
    dong += ["", "| Kiểm tra | Kết quả | Chi tiết |", "|---|---|---|"]
    for t, d, c in kq.muc:
        dong.append(f"| {t} | {'ĐẠT' if d else '**KHÔNG ĐẠT**'} | {c} |")
    dong += ["", "Lệch hộp bao lớn nhất theo nhóm (mm): " + ", ".join(f"{k} {v:.3f}" for k, v in sorted(theo_nhom.items())), ""]
    if bang.get("chuaXuat"):
        dong += ["Chưa xuất sang IFC: " + " ".join(bang["chuaXuat"]), ""]
    txt = "\n".join(dong)
    print(txt)
    if a.bao_cao:
        open(a.bao_cao, "w", encoding="utf-8").write(txt + "\n")
    print("=> KẾT LUẬN:", "ĐẠT" if kq.dat else "KHÔNG ĐẠT")
    return 0 if kq.dat else 1


if __name__ == "__main__":
    sys.exit(main())
