#!/usr/bin/env python3
"""Tạo dữ liệu kiểm tra chính tả tiếng Việt cho CapPhep (src/CapPhep.Core/ChinhTa/du_lieu_chinh_ta.txt.gz).

Nguồn: chính các văn bản pháp luật đã lưu trong tai-lieu/phap-ly (.md, .txt, .docx) + danh mục địa danh
(cong-cu/dia_danh.txt). Không dùng từ điển có bản quyền bên ngoài.
Đầu ra: dòng "1<TAB>âm tiết<TAB>số lần" và "2<TAB>âm tiết 1<TAB>âm tiết 2<TAB>số lần" (cặp liền nhau, giữ cặp ≥ 2 lần).
Chạy lại khi thêm văn bản:  python3 cong-cu/tao_tu_dien_chinh_ta.py
"""
import collections, gzip, pathlib, re, unicodedata, zipfile, html

GOC = pathlib.Path(__file__).resolve().parent.parent
CHU = "a-zàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ"
TU = re.compile(f"[{CHU}]+")

def van_ban():
    for p in sorted((GOC / "tai-lieu").rglob("*")):
        if p.suffix in (".md", ".txt"):
            yield p.read_text(encoding="utf-8", errors="ignore")
        elif p.suffix == ".docx":
            try:
                with zipfile.ZipFile(p) as z:
                    x = z.read("word/document.xml").decode("utf-8", "ignore")
                x = re.sub(r"</w:p>", "\n", x)
                yield html.unescape(re.sub(r"<[^>]+>", "", x))
            except Exception:
                pass
    dd = GOC / "cong-cu" / "dia_danh.txt"
    for _ in range(20):  # địa danh: tăng trọng số
        yield dd.read_text(encoding="utf-8")

def main():
    don = collections.Counter(); cap = collections.Counter()
    for vb in van_ban():
        vb = unicodedata.normalize("NFC", vb).lower()
        for dong in vb.split("\n"):
            # tách thành cụm liền nhau (dấu câu cắt cụm)
            for cum in re.split(r"[^\w\s]|\d|_", dong):
                ds = TU.findall(cum)
                don.update(ds)
                cap.update(zip(ds, ds[1:]))
    ra = GOC / "src" / "CapPhep.Core" / "ChinhTa" / "du_lieu_chinh_ta.txt.gz"
    ra.parent.mkdir(parents=True, exist_ok=True)
    with gzip.open(ra, "wt", encoding="utf-8") as f:
        for w, n in sorted(don.items()):
            if n >= 1: f.write(f"1\t{w}\t{n}\n")
        for (a, b), n in sorted(cap.items()):
            if n >= 2: f.write(f"2\t{a}\t{b}\t{n}\n")
    print(f"{len(don)} âm tiết, {sum(1 for n in cap.values() if n >= 2)} cặp → {ra} ({ra.stat().st_size // 1024} KB)")

if __name__ == "__main__":
    main()
