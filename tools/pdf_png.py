#!/usr/bin/env python3
"""Render từng trang PDF bộ hồ sơ ra PNG để soát bố cục (chồng hình, tràn khung, cỡ chữ).

Cách dùng: python3 tools/pdf_png.py <ho_so.pdf> <thu_muc_png> [--dpi 100]
Cần: pip install pymupdf
"""
import argparse
import os
import sys

import pymupdf as fitz


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("pdf")
    ap.add_argument("thu_muc")
    ap.add_argument("--dpi", type=int, default=100)
    a = ap.parse_args()
    os.makedirs(a.thu_muc, exist_ok=True)
    doc = fitz.open(a.pdf)
    goc = os.path.splitext(os.path.basename(a.pdf))[0]
    for i, trang in enumerate(doc):
        pix = trang.get_pixmap(dpi=a.dpi)
        ra = os.path.join(a.thu_muc, f"{goc}_trang{i + 1:02d}.png")
        pix.save(ra)
        print(f"OK {ra} ({trang.rect.width / 72 * 25.4:.0f} x {trang.rect.height / 72 * 25.4:.0f} mm)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
