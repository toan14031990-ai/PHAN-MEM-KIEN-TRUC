"""Đo tỷ lệ in thực tế trên PDF hồ sơ: lấy tâm hai đầu trục (chữ ký hiệu trục trong vòng tròn) trên một trang,
đổi khoảng cách trên giấy (pt → mm) nhân mẫu số tỷ lệ, so với khoảng cách thật giữa hai trục.

  python tools/do_ty_le.py <file.pdf> <trang (đếm từ 1)> <mẫu số tỷ lệ> <trục1> <trục2> <khoảng cách thật mm>
  vd: python tools/do_ty_le.py KT.pdf 5 150 1 2 6000

In sai số (mm thật và %); mã thoát 1 nếu sai lệch > 0,5 %.
"""
import sys
import pymupdf as fitz

def tam_chu(trang, nhan):
    """Tâm các chữ đúng bằng `nhan` (đầu trục) có cỡ chữ lớn nhất trên trang."""
    ds = []
    for b in trang.get_text("dict")["blocks"]:
        for l in b.get("lines", []):
            for s in l["spans"]:
                if s["text"].strip() == nhan:
                    x0, y0, x1, y1 = s["bbox"]
                    ds.append((s["size"], (x0 + x1) / 2, (y0 + y1) / 2))
    if not ds:
        return []
    co = max(d[0] for d in ds)
    return [(x, y) for c, x, y in ds if abs(c - co) < 0.01]

def main():
    pdf, so_trang, mau, t1, t2, that = sys.argv[1], int(sys.argv[2]), float(sys.argv[3]), sys.argv[4], sys.argv[5], float(sys.argv[6])
    trang = fitz.open(pdf)[so_trang - 1]
    a, b = tam_chu(trang, t1), tam_chu(trang, t2)
    if not a or not b:
        print(f"Không tìm thấy đầu trục {t1}/{t2} trên trang {so_trang}."); sys.exit(2)
    # Cặp đầu trục cùng hàng (hoặc cùng cột) gần nhau nhất.
    tot = None
    for p in a:
        for q in b:
            dx, dy = abs(p[0] - q[0]), abs(p[1] - q[1])
            d = max(dx, dy) if min(dx, dy) < 1 else None
            if d is not None and (tot is None or d < tot):
                tot = d
    if tot is None:
        print("Không có cặp đầu trục cùng hàng/cột."); sys.exit(2)
    mm_giay = tot * 25.4 / 72
    do = mm_giay * mau
    sai = (do - that) / that * 100
    print(f"Trang {so_trang}: trục {t1}–{t2} trên giấy {mm_giay:.2f} mm × {mau:g} = {do:.0f} mm (thật {that:.0f} mm, sai {sai:+.2f} %)")
    sys.exit(0 if abs(sai) <= 0.5 else 1)

if __name__ == "__main__":
    main()
