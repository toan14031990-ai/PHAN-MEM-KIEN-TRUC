#!/usr/bin/env python3
"""Render tệp DXF ra ảnh PNG để tự xem lại bản vẽ (chữ chồng, dim đè, đầu trục).

Cách dùng: python3 tools/ve_png.py <tep.dxf> <tep.png> [--dpi 200] [--vung x0,y0,x1,y1]
Cần: pip install ezdxf matplotlib
"""
import sys
import argparse

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import ezdxf
from ezdxf.addons.drawing import RenderContext, Frontend
from ezdxf.addons.drawing.matplotlib import MatplotlibBackend
from ezdxf.addons.drawing.config import Configuration, BackgroundPolicy, ColorPolicy, LineweightPolicy


KHO = {"A0": (1189, 841), "A1": (841, 594), "A2": (594, 420), "A3": (420, 297), "A4": (297, 210)}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("dxf")
    ap.add_argument("png")
    ap.add_argument("--dpi", type=int, default=150)
    ap.add_argument("--kho", default="A1", choices=list(KHO), help="Khổ giấy của tờ (ảnh theo đúng kích thước giấy)")
    ap.add_argument("--vung", help="Chỉ render một vùng (toạ độ mô hình): x0,y0,x1,y1")
    a = ap.parse_args()

    doc = ezdxf.readfile(a.dxf)
    # Trên Linux không có Arial: thay bằng Liberation Sans (cùng số đo chữ) chỉ trong bộ nhớ để ảnh sát với AutoCAD.
    thay = {"arial.ttf": "LiberationSans-Regular.ttf", "arialbd.ttf": "LiberationSans-Bold.ttf"}
    for st in doc.styles:
        f = (st.dxf.get("font", "") or "").lower()
        if f in thay:
            st.dxf.font = thay[f]
    msp = doc.modelspace()
    cfg = Configuration(
        background_policy=BackgroundPolicy.WHITE,
        color_policy=ColorPolicy.BLACK,
        lineweight_policy=LineweightPolicy.ABSOLUTE,
        lineweight_scaling=0.6,
    )
    # Khổ ảnh bằng khổ giấy thật của tờ (mặc định A1 841 x 594 mm), 150 dpi để đọc được chữ 2 mm
    rong, cao = KHO[a.kho]
    fig = plt.figure(figsize=(rong / 25.4, cao / 25.4))
    ax = fig.add_axes([0, 0, 1, 1])
    ctx = RenderContext(doc)
    Frontend(ctx, MatplotlibBackend(ax), config=cfg).draw_layout(msp, finalize=True)
    if a.vung:
        x0, y0, x1, y1 = map(float, a.vung.split(","))
        ax.set_xlim(x0, x1)
        ax.set_ylim(y0, y1)
    fig.set_size_inches(rong / 25.4, cao / 25.4)  # bộ vẽ ezdxf có thể đổi khổ hình, đặt lại trước khi lưu
    fig.savefig(a.png, dpi=a.dpi, facecolor="white")
    print("OK", a.png)


if __name__ == "__main__":
    sys.exit(main())
