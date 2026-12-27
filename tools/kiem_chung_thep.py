#!/usr/bin/env python3
"""KIỂM CHỨNG TÍNH TAY ĐỘC LẬP – thiết kế kết cấu thép (mốc 7, luồng A).

Đọc <ten>_KIEM-CHUNG-THEP.json do `nhaxuong thietke` xuất (kích thước tiết diện, chiều dài tính toán,
nội lực các tổ hợp nguy hiểm tại các điểm của cấu kiện quyết định mỗi nhóm + số liệu bánh xe dầm cầu trục),
TÍNH LẠI TỪ ĐẦU theo công thức TCVN 5575 (viết lại độc lập, không gọi mã C#):
  - đặc trưng tiết diện, σ, τ, σtđ; độ mảnh và [λ];
  - ổn định trong mặt phẳng: φe tính bằng phương pháp Ježek cài đặt riêng (thớ mịn hơn, quét độ cong bằng numpy,
    độ cong ban đầu hiệu chỉnh để φe(m = 0) = φ) cho ĐÚNG tiết diện thực – đồng thời kiểm chứng bảng φe nội suy của phần mềm;
  - ổn định ngoài mặt phẳng (c, φy, φb), ổn định tổng thể khi uốn, ổn định cục bộ cánh / bụng;
  - dầm cầu trục: tự dò vị trí bánh xe bất lợi (đường ảnh hưởng), σ, τ, σloc, φb, độ võng.
So sánh với giá trị phần mềm, in bảng và ghi báo cáo Markdown. Mã thoát 0 khi mọi sai lệch trong ngưỡng.

Dùng: python3 tools/kiem_chung_thep.py <KIEM-CHUNG-THEP.json> [--md bao_cao.md]
"""
import json
import math
import sys

import numpy as np

NGUONG = 0.01        # 1 % cho công thức trực tiếp
NGUONG_PHIE = 0.03   # 3 % cho φe (bảng nội suy của phần mềm so với Ježek trực tiếp trên tiết diện thực)

# ───────────────────────── tiết diện ─────────────────────────


class I:
    def __init__(self, h, b, tw, tf):
        self.h, self.b, self.tw, self.tf = h, b, tw, tf
        self.hw = h - 2 * tf
        self.A = 2 * b * tf + self.hw * tw
        # Ix tính theo định lý trục song song (khác cách viết của phần mềm: hiệu hai hình chữ nhật)
        self.Ix = 2 * (b * tf ** 3 / 12 + b * tf * ((h - tf) / 2) ** 2) + tw * self.hw ** 3 / 12
        self.Iy = 2 * tf * b ** 3 / 12 + self.hw * tw ** 3 / 12
        self.Wx = self.Ix / (h / 2)
        self.ix = math.sqrt(self.Ix / self.A)
        self.iy = math.sqrt(self.Iy / self.A)
        self.Sf = b * tf * (h - tf) / 2
        self.S = self.Sf + tw * self.hw ** 2 / 8
        self.It = (2 * b * tf ** 3 + self.hw * tw ** 3) / 3

    def ten(self):
        return f"I{self.h:g}x{self.b:g}x{self.tw:g}x{self.tf:g}"


def noi_suy(nach, than, s):
    """Tiết diện vát tại tham số s (0 = nách, 1 = thân): h, b nội suy tuyến tính; tw, tf như nách."""
    if nach is None or s >= 1 - 1e-9:
        return than
    return I(nach.h + (than.h - nach.h) * s, nach.b + (than.b - nach.b) * s, nach.tw, nach.tf)


def f_theo_day(vl, t):
    for b in sorted(vl["f"], key=lambda x: x["toiDa"]):
        if t <= b["toiDa"]:
            return b["day"]
    return sorted(vl["f"], key=lambda x: x["toiDa"])[-1]["day"]


# ───────────────────────── hệ số ổn định ─────────────────────────

DUONG_CONG = {"a": (0.03, 0.06), "b": (0.04, 0.09), "c": (0.04, 0.14)}


def phi(lb, loai):
    """φ nén đúng tâm TCVN 5575:2024 (SP16 công thức 8): δ = 9,87(1 − α + βλ̄) + λ̄², φ = 0,5(δ − √(δ² − 39,48λ̄²))/λ̄²."""
    if lb < 1e-9:
        return 1.0
    a, b = DUONG_CONG[loai]
    d = 9.87 * (1 - a + b * lb) + lb * lb
    p = 0.5 * (d - math.sqrt(d * d - 39.48 * lb * lb)) / (lb * lb)
    if lb > 3.8:
        p = min(p, 7.6 / lb ** 2)
    return min(1.0, p)


def tho(t, nf=10, nw=60):
    """Thớ tiết diện (toạ độ y, diện tích) – lưới mịn hơn phần mềm."""
    ys, a = [], []
    for i in range(nf):
        y = t.h / 2 - t.tf * (i + 0.5) / nf
        ys += [y, -y]
        a += [t.b * t.tf / nf] * 2
    for i in range(nw):
        ys.append(-t.hw / 2 + t.hw * (i + 0.5) / nw)
        a.append(t.tw * t.hw / nw)
    return np.array(ys), np.array(a)


def m_noi(y, a, n, kap, f, E):
    """Mô men trong tại các độ cong kap (mảng) khi lực nén n: tìm biến dạng dọc trục bằng chia đôi (vector hoá)."""
    kap = np.asarray(kap)[:, None]
    lo = np.full((kap.shape[0], 1), -50 * f / E)
    hi = np.full((kap.shape[0], 1), 50 * f / E)
    for _ in range(60):
        mid = (lo + hi) / 2
        s = np.clip(E * (mid + kap * y), -f, f)
        luc = (s * a).sum(axis=1, keepdims=True)
        lo = np.where(luc < n, mid, lo)
        hi = np.where(luc < n, hi, mid)
    eps = (lo + hi) / 2
    s = np.clip(E * (eps + kap * y), -f, f)
    return (s * a * y).sum(axis=1)


def n_gioi_han(t, l, e, f, E, y=None, a=None):
    """Ježek: N lớn nhất để tồn tại độ cong κ giữa nhịp sao cho M_trong(N, κ) ≥ N(e + κl²/π²)."""
    if y is None:
        y, a = tho(t)
    kmax = 40 * f / E / (t.h / 2)
    kap = np.concatenate([[0.0], kmax * np.linspace(0, 1, 160)[1:] ** 2])
    np_ = t.A * f

    def du(n):
        g = m_noi(y, a, n, kap, f, E) - n * (e + kap * l * l / math.pi ** 2)
        return g.max() >= 0

    lo, hi = 0.0, np_
    for _ in range(36):
        mid = (lo + hi) / 2
        if du(mid):
            lo = mid
        else:
            hi = mid
    return lo


_E0 = {}


def phi_e(t, l, e, f, E):
    """φe độc lập: độ cong ban đầu e0 hiệu chỉnh để N(e = 0)/(A f) = φ(λ̄x, đường cong b)."""
    y, a = tho(t)
    lb = l / t.ix * math.sqrt(f / E)
    p0 = phi(lb, "b")
    k = (round(t.h, 1), round(t.b, 1), t.tw, t.tf, round(l), f)
    if k not in _E0:
        lo, hi = 0.0, max(t.h, l / 50)
        while n_gioi_han(t, l, hi, f, E, y, a) / (t.A * f) > p0:
            hi *= 2
        for _ in range(30):
            mid = (lo + hi) / 2
            if n_gioi_han(t, l, mid, f, E, y, a) / (t.A * f) > p0:
                lo = mid
            else:
                hi = mid
        _E0[k] = (lo + hi) / 2
    return min(p0, n_gioi_han(t, l, abs(e) + _E0[k], f, E, y, a) / (t.A * f))


def phi_b(t, lo, f, E, truong_hop):
    """φb dầm I tổ hợp hàn hai trục đối xứng (TCVN 5575 phụ lục φb / SP16 Ж)."""
    al = 8 * (lo * t.tf / (t.h * t.b)) ** 2 * (1 + 0.5 * t.h * t.tw ** 3 / (t.b * t.tf ** 3))
    a2 = min(40, max(0.1, al))
    psi = {"tap_trung": 1.75 + 0.09 * a2, "phan_bo": 1.6 + 0.08 * a2, "hai_giang": 2.25 + 0.07 * a2}[truong_hop]
    p1 = psi * (t.Iy / t.Ix) * (t.h / lo) ** 2 * E / f
    return (p1 if p1 <= 0.85 else min(1.0, 0.68 + 0.21 * p1)), p1, psi, al


def he_so_c(t, mx, lam_y, phi_y, phib, f, E, ex_h):
    lc = 3.14 * math.sqrt(E / f)
    phic = phi(lc * math.sqrt(f / E), "c")
    beta = 1.0 if lam_y <= lc else math.sqrt(phic / phi_y)

    def c5(m):
        return beta / (1 + (0.7 if m <= 1 else 0.65 + 0.05 * m) * m)

    def c10(m):
        return 1 / (1 + m * phi_y / phib)

    c = c5(mx) if mx <= 5 else c10(mx) if mx >= 10 else c5(5) * (2 - 0.2 * mx) + c10(10) * (0.2 * mx - 1)
    h = t.h - t.tf
    rho = (t.Ix + t.Iy) / (t.A * h * h)
    mu = 8 + 0.156 * t.It / (t.A * h * h) * lam_y ** 2
    d = 4 * rho / mu
    cmax = 2 / (1 + d + math.sqrt((1 - d) ** 2 + 16 / mu * ex_h ** 2))
    return min(c, cmax)


def gh_canh_nen(lb, f, E):
    return (0.36 + 0.1 * min(4, max(0.8, lb))) * math.sqrt(E / f)


def gh_bung_nen_uon(lb, sig, sig1, tau, f, E):
    luw = 1.3 + 0.15 * lb * lb if lb < 2 else min(2.3, 1.2 + 0.35 * lb)
    g05 = luw * math.sqrt(E / f)
    if sig <= 1e-9:
        return 3.8 * math.sqrt(E / f)
    al = (sig - sig1) / sig

    def g1(a):
        be = 1.4 * (2 * a - 1) * tau / sig
        return min(4.35 * math.sqrt((2 * a - 1) * E / (sig * (2 - a + math.sqrt(a * a + 4 * be * be)))), 3.8 * math.sqrt(E / f))

    if al <= 0.5:
        return g05
    if al >= 1:
        return max(g05, g1(al))
    return g05 + (max(g05, g1(1)) - g05) * (al - 0.5) / 0.5


def ccr(delta):
    d = [0.8, 1.0, 2.0, 4.0, 6.0, 10.0, 30.0]
    c = [30.0, 31.5, 33.3, 34.6, 34.8, 35.1, 35.5]
    if delta <= d[0]:
        return c[0]
    for i in range(1, len(d)):
        if delta <= d[i]:
            return c[i - 1] + (c[i] - c[i - 1]) * (delta - d[i - 1]) / (d[i] - d[i - 1])
    return c[-1]


# ───────────────────────── cấu kiện chữ I ─────────────────────────


def tinh_cau_kien(ck, sl, log):
    vl, E = sl["vatLieu"], sl["vatLieu"]["E"]
    than = I(**{k: ck["tietDien"][k] for k in ("h", "b", "tw", "tf")})
    nach = I(**{k: ck["nach"][k] for k in ("h", "b", "tw", "tf")}) if ck.get("nach") else None
    la_keo = ck["loai"] == "Keo"
    gc = sl["gammaC"]["keo" if la_keo else "cot"]
    tmax = max(than.tf, than.tw, nach.tf if nach else 0, nach.tw if nach else 0)
    f = f_theo_day(vl, tmax)
    fv = vl["heSoCat"] * f
    L = ck["chieuDai_m"]
    th = ck["toHop"]
    diem = ck["diem"]
    mg = ck["mGioHoi_kNm"]
    kq = {}

    def ghi(ten, gt, gh, ghi_chu=""):
        if ten not in kq or gt / gh > kq[ten][0] / kq[ten][1]:
            kq[ten] = (gt, gh, ghi_chu)

    def m_them(s):
        return mg * 4 * (s / L) * (1 - s / L) if mg > 0 else 0.0

    log.append(f"Tiết diện thân {than.ten()}: A = {than.A:.0f} mm², Ix = {than.Ix:.4e} mm⁴, Iy = {than.Iy:.4e} mm⁴, "
               f"Wx = {than.Wx:.0f} mm³, ix = {than.ix:.1f}, iy = {than.iy:.1f} mm; f = {f:g} MPa, fv = {fv:.1f} MPa, γc = {gc:g}"
               + (f"; nách {nach.ten()}" if nach else ""))
    # 1. Bền
    for d in diem:
        t = noi_suy(nach, than, d["thamSoVat"])
        for k, (N, M, V) in enumerate(d["noiLuc_N_M_V"]):
            n, m, v = abs(N) * 1e3, (abs(M) + m_them(d["s_m"])) * 1e6, abs(V) * 1e3
            ghi("Ứng suất pháp", n / t.A + m / t.Wx, f * gc, f"{th[k]} {d['viTri']}: N = {N:.1f} kN, M = {M:.1f} kNm")
            ghi("Ứng suất tiếp", v * t.S / (t.Ix * t.tw), fv * gc, f"{th[k]} {d['viTri']}: V = {V:.1f} kN")
            s1 = n / t.A + m * (t.hw / 2) / t.Ix
            t1 = v * t.Sf / (t.Ix * t.tw)
            ghi("Ứng suất tương đương (mép bụng)", math.sqrt(s1 * s1 + 3 * t1 * t1), 1.15 * f * gc, f"{th[k]} {d['viTri']}")
    # 2. Độ mảnh. Cột vát ("nach" là tiết diện chân, thấp hơn đầu cột): độ mảnh theo tiết diện giữa chân và đầu,
    #    ổn định tổng thể kiểm tra tại từng điểm với tiết diện của điểm.
    cot_vat = not la_keo and nach is not None
    dau = than
    if cot_vat:
        than = noi_suy(nach, dau, 0.5)
        log.append(f"cột vát: chân {nach.ten()}, đầu {dau.ten()}; tiết diện giữa h = {than.h:g} mm dùng cho độ mảnh")
    lx = ck["lx_m"] * 1000
    if ck["tongIsTrenLs_mm3"] > 0:
        n_kc = ck["tongIsTrenLs_mm3"] / (than.Ix / (L * 1000))
        mu = math.sqrt((n_kc + 0.56) / (n_kc + 0.14)) if ck["chanNgam"] else 2 * math.sqrt(1 + 0.38 / n_kc)
        lx_tay = mu * L * 1000
        log.append(f"μ cột khung: n = Σ(Is/ls)/(Ic/lc) = {n_kc:.3f} → μ = {mu:.3f}, lx = {lx_tay:.0f} mm (phần mềm {lx:.0f} mm)")
        kq["Chiều dài tính toán lx (mm)"] = (lx_tay, lx, "so trực tiếp")
        lx = lx_tay
    if la_keo:
        doan = None
        ly_max = max(ck["lyCanhTren_m"], ck["lyCanhDuoi_m"]) * 1000
    else:
        g = sorted(set([0.0, L] + ck["diemGiang_m"]))
        doan = [(g[i], g[i + 1]) for i in range(len(g) - 1) if g[i + 1] - g[i] > 1e-3]
        ly_max = max(b - a for a, b in doan) * 1000
    lam_x, lam_y = lx / than.ix, ly_max / than.iy
    lbx, lby = lam_x * math.sqrt(f / E), lam_y * math.sqrt(f / E)
    phx, phy = phi(lbx, "b"), phi(lby, "c")
    nmax = max(-p[0] for d in diem for p in d["noiLuc_N_M_V"])
    alpha = max(0.5, nmax * 1e3 / (min(phx, phy) * than.A * f * gc))
    lam_gh = max(sl["doManh"]["cotNhoNhat"], 180 - 60 * min(1, alpha))
    ghi("Độ mảnh trong mặt phẳng λx", lam_x, lam_gh)
    ghi("Độ mảnh ngoài mặt phẳng λy", lam_y, lam_gh)
    log.append(f"λx = {lx:.0f}/{than.ix:.1f} = {lam_x:.1f} (λ̄ = {lbx:.3f}, φx = {phx:.3f}); λy = {ly_max:.0f}/{than.iy:.1f} = {lam_y:.1f} (λ̄ = {lby:.3f}, φy = {phy:.3f}); [λ] = {lam_gh:.1f}")
    # 3. Ổn định tổng thể
    t = than
    sig_lon = 0.0
    if cot_vat:
        for d in diem:
            tt = noi_suy(nach, dau, d["thamSoVat"])
            sig_lon = max([sig_lon] + [-N * 1e3 / tt.A + abs(M) * 1e6 / tt.Wx for N, M, _ in d["noiLuc_N_M_V"] if N < 0])
    for k in range(len(th)):
        n = max(-d["noiLuc_N_M_V"][k][0] for d in diem)
        if la_keo:
            mod = max([abs(d["noiLuc_N_M_V"][k][1]) for d in diem if d["thamSoVat"] >= 1 - 1e-9] or [0])
        else:
            mod = max(abs(d["noiLuc_N_M_V"][k][1]) + m_them(d["s_m"]) for d in diem)
        nN = n * 1e3
        if cot_vat:
            for d in diem:
                N, M, _ = d["noiLuc_N_M_V"][k]
                tt, nD = noi_suy(nach, dau, d["thamSoVat"]), -N * 1e3
                if nD <= 1e-3 * tt.A * f:
                    continue
                e = abs(M) * 1e6 / nD
                # Ježek chậm: chỉ tính các điểm có cận dưới đủ lớn (σ = N/A + M/W) để thành điểm quyết định
                if nD / tt.A + abs(M) * 1e6 / tt.Wx < 0.6 * sig_lon:
                    continue
                pe = phi_e(tt, lam_x * tt.ix, e, f, E)
                ghi("Ổn định trong mặt phẳng (nén – uốn)", nD / (pe * tt.A), f * gc, f"{th[k]} {d['viTri']}: h = {tt.h:.0f}, N = {-N:.1f} kN, M = {abs(M):.1f} kNm, φe (Ježek trực tiếp) = {pe:.4f}")
        elif nN > 1e-3 * t.A * f:
            e = mod * 1e6 / nN
            pe = phi_e(t, lx, e, f, E)
            ghi("Ổn định trong mặt phẳng (nén – uốn)", nN / (pe * t.A), f * gc, f"{th[k]}: N = {n:.1f} kN, M = {mod:.1f} kNm, e = {e:.0f} mm, m = {e * t.A / t.Wx:.3f}, φe (Ježek trực tiếp) = {pe:.4f}")
        if la_keo:
            cac_doan = [(0, L, ck["lyCanhTren_m"] * 1000, "hai_giang", True), (0, L, ck["lyCanhDuoi_m"] * 1000, "hai_giang", False)]
        else:
            cac_doan = [(a, b, (b - a) * 1000, "phan_bo", None) for a, b in doan]
        for a, b, ly, psi_th, tren in cac_doan:
            pts = [d for d in diem if a - 1e-6 <= d["s_m"] <= b + 1e-6]
            if la_keo:
                pts = [d for d in pts if d["thamSoVat"] >= 1 - 1e-9 and ((d["noiLuc_N_M_V"][k][1] >= 0) if tren else (d["noiLuc_N_M_V"][k][1] < 0))]
            if not pts:
                continue

            def mm(d):
                return abs(d["noiLuc_N_M_V"][k][1]) + m_them(d["s_m"])
            mseg = max(mm(d) for d in pts)
            if la_keo:
                mgiua = mseg
            else:
                l3a, l3b = a + (b - a) / 3, b - (b - a) / 3
                giua = [mm(d) for d in pts if l3a - 1e-6 <= d["s_m"] <= l3b + 1e-6]
                mgiua = max(0.5 * mseg, max(giua) if giua else mseg)
            nseg = max(0.0, max(-d["noiLuc_N_M_V"][k][0] for d in pts)) * 1e3
            truong_hop = [(t, mgiua, mseg)]
            if cot_vat:
                l3a, l3b = a + (b - a) / 3, b - (b - a) / 3
                truong_hop = [(noi_suy(nach, dau, d["thamSoVat"]), mm(d) if l3a - 1e-6 <= d["s_m"] <= l3b + 1e-6 else 0.5 * mm(d), mm(d)) for d in pts]
            for tt, mg3, md in truong_hop:
                lys = ly / tt.iy
                phys = phi(lys * math.sqrt(f / E), "c")
                pb = phi_b(tt, ly, f, E, psi_th)
                if nseg > 1e-3 * tt.A * f:
                    mx = mg3 * 1e6 / nseg * tt.A / tt.Wx
                    c = he_so_c(tt, mx, lys, phys, pb[0], f, E, mg3 * 1e6 / (nseg * tt.h))
                    ghi("Ổn định ngoài mặt phẳng", nseg / (c * phys * tt.A), f * gc, f"{th[k]} đoạn {a:.2f}–{b:.2f} m: mx = {mx:.3f}, φy = {phys:.3f}, φb = {pb[0]:.3f}, c = {c:.3f}")
                if md > 1e-6:
                    ghi("Ổn định tổng thể khi uốn (φb)", md * 1e6 / (pb[0] * tt.Wx) + nseg / tt.A, f * gc, f"{th[k]}: φ1 = {pb[1]:.3f}, ψ = {pb[2]:.3f}, α = {pb[3]:.2f}, φb = {pb[0]:.3f}")
    # 4. Ổn định cục bộ
    for d in diem:
        t = noi_suy(nach, dau, d["thamSoVat"])
        b0 = (t.b - t.tw) / 2
        ghi("Bản cánh b0/tf", b0 / t.tf, 0.5 * math.sqrt(E / f) if la_keo else gh_canh_nen(max(lbx, lby), f, E))
        lw = t.hw / t.tw * math.sqrt(f / E)
        if la_keo:
            if lw <= 3.5:
                ghi("Bản bụng λ̄w", lw, 3.5)
            else:
                ghi("Bản bụng λ̄w (cấu tạo)", lw, sl["suonBung"]["lamDaMax"])
                a_s = sl["suonBung"]["khoangCachTheoHw"] * t.hw
                delta = 0.8 * (t.b / t.hw) * (t.tf / t.tw) ** 3
                scr = ccr(delta) * f / lw ** 2
                dn = min(a_s, t.hw)
                mu_o = max(a_s, t.hw) / dn
                ld = dn / t.tw * math.sqrt(f / E)
                tcr = 10.3 * (1 + 0.76 / mu_o ** 2) * fv / ld ** 2
                for k, (N, M, V) in enumerate(d["noiLuc_N_M_V"]):
                    sig = abs(N) * 1e3 / t.A + abs(M) * 1e6 * (t.hw / 2) / t.Ix
                    tau = abs(V) * 1e3 / (t.tw * t.hw)
                    ghi("Ổn định ô bản bụng (có sườn)", math.sqrt((sig / scr) ** 2 + (tau / tcr) ** 2), gc, f"{th[k]} {d['viTri']}")
        else:
            for k, (N, M, V) in enumerate(d["noiLuc_N_M_V"]):
                n, m = -N * 1e3, abs(M) * 1e6
                sig = n / t.A + m * (t.hw / 2) / t.Ix
                sig1 = n / t.A - m * (t.hw / 2) / t.Ix
                tau = abs(V) * 1e3 / (t.tw * t.hw)
                ghi("Bản bụng hw/tw", t.hw / t.tw, gh_bung_nen_uon(max(lbx, lby), max(sig, 1e-6), sig1, tau, f, E), f"{th[k]} {d['viTri']}")
    return kq


# ───────────────────────── dầm cầu trục ─────────────────────────


def doan_tai(L, banh, p=1.0, buoc=0.005):
    """Dò đoàn bánh xe trên dầm đơn giản: M lớn nhất (dưới một bánh) và phản lực gối lớn nhất."""
    mmax, vmax = 0.0, 0.0
    x0 = -max(banh)
    while x0 <= L:
        xs = [x0 + b for b in banh if 0 <= x0 + b <= L]
        if xs:
            ra = sum(p * (L - x) / L for x in xs)
            vmax = max(vmax, ra, sum(p * x / L for x in xs))
            for xi in xs:
                m = ra * xi - sum(p * (xi - x) for x in xs if x < xi)
                mmax = max(mmax, m)
        x0 += buoc
    return mmax, vmax


def tinh_dct(d, sl, log):
    ts, td = d["thamSo"], d["tietDien"]
    t = I(td["h"], td["b"], td["tw"], td["tf"])
    E = sl["vatLieu"]["E"]
    f = f_theo_day(sl["vatLieu"], max(t.tf, t.tw))
    fv = sl["vatLieu"]["heSoCat"] * f
    gc = sl["gammaC"]["damCauTruc"]
    L = ts["L_m"]
    m1, v1 = doan_tai(L, ts["banh_m"])
    m_mot, _ = doan_tai(L, ts["banh_m"][: int(ts["soBanhMotBen"])])
    kgm = t.A * 1e-6 * 7850
    g = (kgm + ts["rayKgM"]) * 9.81e-3 * 1.05
    p = ts["Pmax_kN"] * ts["gammaF"] * ts["kd"] * ts["psi"]
    mx = p * m1 + 1.05 * g * L * L / 8
    v = p * v1 + 1.05 * g * L / 2
    my = ts["T1_kN"] * ts["gammaF"] * ts["psi"] * m1
    wyf = t.tf * t.b ** 2 / 6
    kq = {}
    kq["Ứng suất pháp (cánh trên)"] = (mx * 1e6 / t.Wx + my * 1e6 / wyf, f * gc, f"ΣM(P=1) = {m1:.3f} m; Mx = {mx:.1f}, My = {my:.2f} kNm")
    kq["Ứng suất tiếp (gối)"] = (v * 1e3 * t.S / (t.Ix * t.tw), fv * gc, f"ΣR(P=1) = {v1:.3f}; V = {v:.1f} kN")
    lef = ts["lefHeSo"] * (t.b * t.tf ** 3 / 12 / t.tw) ** (1 / 3)
    kq["Ứng suất cục bộ dưới bánh xe"] = (ts["gammaF1"] * ts["Pmax_kN"] * ts["gammaF"] * ts["kd"] * 1e3 / (t.tw * lef), f * gc, f"lef = {lef:.0f} mm")
    pb = phi_b(t, L * 1000, f, E, "tap_trung")
    kq["Ổn định tổng thể (không có dàn hãm)"] = (mx * 1e6 / (pb[0] * t.Wx) + my * 1e6 / wyf, f * gc, f"φb = {pb[0]:.3f}")
    kq["Bản cánh b0/tf"] = ((t.b - t.tw) / 2 / t.tf, 0.5 * math.sqrt(E / f), "")
    kq["Bản bụng λ̄w (có ứng suất cục bộ)"] = (t.hw / t.tw * math.sqrt(f / E), 2.5, "")
    # độ võng: dầm đơn giản, tải tập trung một cầu trục – tích phân số đường đàn hồi (độc lập với công thức gần đúng M·L²/(10EI))
    mtc_banh = ts["Pmax_kN"]
    vmax = 0.0
    n = 400
    xs = np.linspace(0, L * 1000, n + 1)
    banh1 = ts["banh_m"][: int(ts["soBanhMotBen"])]
    for x0 in np.linspace(-max(banh1) * 1000, L * 1000, 300):
        tai = [x0 + b * 1000 for b in banh1 if 0 <= x0 + b * 1000 <= L * 1000]
        if not tai:
            continue
        # độ võng giữa nhịp và cực đại bằng công thức đóng cho từng lực P tại a: y(x) theo dầm đơn giản
        y = np.zeros_like(xs)
        for a in tai:
            b = L * 1000 - a
            P = mtc_banh * 1e3
            y += np.where(xs <= a, P * b * xs * ((L * 1000) ** 2 - b * b - xs * xs), P * a * (L * 1000 - xs) * ((L * 1000) ** 2 - a * a - (L * 1000 - xs) ** 2)) / (6 * E * t.Ix * L * 1000)
        q = (kgm + ts["rayKgM"]) * 9.81e-3
        y += q * xs * ((L * 1000) ** 3 - 2 * L * 1000 * xs ** 2 + xs ** 3) / (24 * E * t.Ix)
        vmax = max(vmax, y.max())
    kq["Độ võng (1 cầu trục, tiêu chuẩn)"] = (vmax, L * 1000 / sl["bienDang"]["damCauTrucVong"], "chồng nghiệm đường đàn hồi dầm đơn giản, dò vị trí đoàn bánh (numpy)")
    log.append(f"Dầm cầu trục {t.ten()}: L = {L} m, bánh xe {ts['banh_m']}, Pmax = {ts['Pmax_kN']:.2f} kN; ΣM(P = 1) = {m1:.3f}, ΣR = {v1:.3f}")
    return kq


# ───────────────────────── so sánh ─────────────────────────


def so_sanh(ten_ck, kq_tay, kq_pm, md, nguong_rieng=None):
    ok = True
    md.append(f"\n| Điều kiện | Tính tay | Giới hạn (tay) | Phần mềm | Giới hạn (PM) | Sai lệch | Kết quả |\n|---|---|---|---|---|---|---|")
    for ten, (gt, gh, ghi_chu) in kq_tay.items():
        pm = kq_pm.get(ten)
        if pm is None:
            md.append(f"| {ten} | {gt:.3f} | {gh:.3f} | – | – | – | (không có ở phần mềm) |")
            continue
        sl = abs(gt - pm["giaTri"]) / max(abs(pm["giaTri"]), 1e-9)
        slh = abs(gh - pm["gioiHan"]) / max(abs(pm["gioiHan"]), 1e-9)
        ng = (nguong_rieng or {}).get(ten, NGUONG)
        dat = sl <= ng and slh <= NGUONG
        ok &= dat
        md.append(f"| {ten} | {gt:.3f} | {gh:.3f} | {pm['giaTri']:.3f} | {pm['gioiHan']:.3f} | {100 * sl:.2f} % | {'KHỚP' if dat else 'LỆCH'} |")
        print(f"  {ten:42s} tay {gt:10.3f}/{gh:8.3f}  PM {pm['giaTri']:10.3f}/{pm['gioiHan']:8.3f}  sai lệch {100 * sl:6.2f} %  {'KHỚP' if dat else 'LỆCH'}  {ghi_chu}")
    return ok


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    sl = json.load(open(sys.argv[1], encoding="utf-8"))
    tep_md = sys.argv[sys.argv.index("--md") + 1] if "--md" in sys.argv else None
    md = [f"# Kiểm chứng tính tay độc lập – {sl['congTrinh']}",
          "",
          "Tính lại bằng `tools/kiem_chung_thep.py` (Python, viết độc lập theo công thức TCVN 5575, không gọi mã phần mềm) từ số liệu tiết diện và nội lực tổ hợp do phần mềm xuất. "
          f"Ngưỡng: {100 * NGUONG:g} % cho công thức trực tiếp; {100 * NGUONG_PHIE:g} % cho ổn định trong mặt phẳng (phần mềm tra bảng φe nội suy, tay tính Ježek trực tiếp trên tiết diện thực).",
          "",
          "> KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký."]
    tat_ca = True
    for ck in sl["cauKien"]:
        print(f"\n=== {ck['nhom']} – khung {ck['khung']} {ck['ma']} ===")
        log = []
        kq = tinh_cau_kien(ck, sl, log)
        for l in log:
            print("  " + l)
        pm = {r["ten"]: r for r in ck["ketQua"]}
        lx_tay = kq.pop("Chiều dài tính toán lx (mm)", None)
        md.append(f"\n## {ck['nhom']} – khung {ck['khung']}, {ck['ma']}\n")
        md += ["- " + l for l in log]
        if lx_tay:
            dat = abs(lx_tay[0] - lx_tay[1]) / lx_tay[1] <= NGUONG
            tat_ca &= dat
            md.append(f"- Chiều dài tính toán lx: tay {lx_tay[0]:.0f} mm, phần mềm {lx_tay[1]:.0f} mm → {'KHỚP' if dat else 'LỆCH'}")
        tat_ca &= so_sanh(ck["ma"], kq, pm, md, {"Ổn định trong mặt phẳng (nén – uốn)": NGUONG_PHIE})
        # φe: bảng của phần mềm so với Ježek trực tiếp
    for d in sl.get("damCauTruc") or []:
        print(f"\n=== {d['ten']} ===")
        log = []
        kq = tinh_dct(d, sl, log)
        for l in log:
            print("  " + l)
        md.append(f"\n## {d['ten']}\n")
        md += ["- " + l for l in log]
        tat_ca &= so_sanh(d["ten"], kq, {r["ten"]: r for r in d["ketQua"]}, md, {"Độ võng (1 cầu trục, tiêu chuẩn)": 0.02})
    md.append(f"\n**Kết luận: {'mọi giá trị khớp trong ngưỡng' if tat_ca else 'CÓ GIÁ TRỊ LỆCH NGOÀI NGƯỠNG – xem bảng'}.**")
    if tep_md:
        open(tep_md, "w", encoding="utf-8").write("\n".join(md) + "\n")
        print(f"\n=> Đã ghi {tep_md}")
    print("\nKẾT LUẬN:", "KHỚP" if tat_ca else "CÓ LỆCH")
    return 0 if tat_ca else 3


if __name__ == "__main__":
    sys.exit(main())
