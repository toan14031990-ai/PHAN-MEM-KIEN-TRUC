#!/usr/bin/env python3
"""Render ảnh PNG phối cảnh trục đo của tệp IFC (IfcOpenShell + matplotlib) để soát mô hình bằng mắt.

Cách dùng: python3 tools/ve_ifc_png.py <tep.ifc> <anh.png> [--goc 35,-60] [--bo IfcSlab,IfcWall] [--cat-mai]
"""
import sys, argparse
import numpy as np
import ifcopenshell, ifcopenshell.geom
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from mpl_toolkits.mplot3d.art3d import Poly3DCollection

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("ifc"); ap.add_argument("png")
    ap.add_argument("--goc", default="28,-58", help="elev,azim")
    ap.add_argument("--bo", default="", help="lớp IFC bỏ qua, cách nhau dấu phẩy; dạng Lop:PredefinedType để bỏ riêng một loại, vd IfcSlab:BASESLAB")
    ap.add_argument("--tieu-de", default="")
    a = ap.parse_args()
    f = ifcopenshell.open(a.ifc)
    st = ifcopenshell.geom.settings()
    st.set("use-world-coords", True)
    bo = set(x.strip() for x in a.bo.split(",") if x.strip())
    polys, colors = [], []
    it = ifcopenshell.geom.iterator(st, f, include=None)
    if not it.initialize():
        print("Không dựng được hình học"); return 1
    while True:
        sh = it.get()
        e = f.by_id(sh.id)
        loai = f"{e.is_a()}:{getattr(e, 'PredefinedType', '')}"
        if e.is_a() not in bo and loai not in bo and not e.is_a("IfcOpeningElement"):
            v = np.array(sh.geometry.verts).reshape(-1, 3)  # IfcOpenShell trả về mét
            fa = np.array(sh.geometry.faces).reshape(-1, 3)
            mats = sh.geometry.materials
            mid = list(sh.geometry.material_ids)
            for k, tri in enumerate(fa):
                polys.append(v[tri])
                if mats and k < len(mid) and mid[k] >= 0:
                    m = mats[mid[k]]
                    d = m.diffuse
                    try: rgb = (d.r(), d.g(), d.b())
                    except Exception: rgb = tuple(d)[:3]
                    tr = m.transparency if m.transparency == m.transparency else 0
                    colors.append((*rgb, max(0.15, 1 - tr)))
                else:
                    colors.append((0.6, 0.6, 0.6, 1))
        if not it.next(): break
    fig = plt.figure(figsize=(16, 10), dpi=110)
    ax = fig.add_subplot(111, projection="3d")
    pc = Poly3DCollection(polys, facecolors=colors, edgecolors=(0, 0, 0, 0.08), linewidths=0.1)
    ax.add_collection3d(pc)
    allv = np.concatenate(polys)
    mn, mx = allv.min(0), allv.max(0)
    ax.set_xlim(mn[0], mx[0]); ax.set_ylim(mn[1], mx[1]); ax.set_zlim(mn[2], mx[2])
    ax.set_box_aspect(mx - mn)
    e, az = (float(x) for x in a.goc.split(","))
    ax.view_init(elev=e, azim=az)
    ax.set_xlabel("X (m)"); ax.set_ylabel("Y (m)"); ax.set_zlabel("Z (m)")
    ax.set_title(a.tieu_de or a.ifc.split("/")[-1])
    plt.tight_layout()
    plt.savefig(a.png)
    print("Đã render", a.png, len(polys), "tam giác")
    return 0

if __name__ == "__main__":
    sys.exit(main())
