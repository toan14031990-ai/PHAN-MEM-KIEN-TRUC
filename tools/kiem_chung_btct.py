#!/usr/bin/env python3
"""Kiểm chứng thiết kế BTCT & móng (mốc 7 – luồng B): LỜI GIẢI TAY độc lập so với phần mềm.

Cách dùng:
    nhaxuong thietke-btct --kiem-chung <thu_muc>      # phần mềm ghi KIEM_CHUNG_BTCT_PHAN_MEM.json
    python3 tools/kiem_chung_btct.py <thu_muc>        # tính tay, ghi BAO_CAO_KIEM_CHUNG_BTCT.md

Lời giải tay viết lại từ công thức tiêu chuẩn (TCVN 5574:2018, TCVN 9362:2012, TCVN 10304:2014) và
sách tra (Timoshenko – Theory of Plates and Shells, bảng 8, 35, 47), KHÔNG gọi mã C# của phần mềm.
Ở những chỗ có thể, lời giải tay dùng cách tính khác phần mềm để kiểm tra chéo:
  - cột nén lệch tâm bé: giải x bằng công thức đóng (σs tuyến tính theo x) thay vì chia đôi;
  - lún: ứng suất σz tích phân số nghiệm Boussinesq lực tập trung trên diện chịu tải thay vì công thức góc;
  - cắt: tìm c nguy hiểm bằng giải tích (cực trị) thay vì dò lưới.
"""
import json
import math
import sys
from pathlib import Path

# ── vật liệu (TCVN 5574:2018 bảng 7, 8, 10, 13) ──
RB, RBT, RBSER, RBTSER, EB = 11.5, 0.90, 15.0, 1.35, 27500.0          # B20, MPa
RS4, RSC4, ES = 350.0, 350.0, 200000.0                                 # CB400-V
RSW2 = 170.0                                                           # CB240-T (đai)
RS2 = 210.0
XI_R4 = 0.8 / (1 + RS4 / (ES * 0.0035))


def A(n, d):
    return n * math.pi * d * d / 4


def cot(N, M, NL, ML, b, h, a, As, l, l0):
    """Nén lệch tâm cốt đối xứng (N, kN; M, kNm; kích thước mm). Trả về dict."""
    N *= 1e3; M *= 1e6; NL *= 1e3; ML *= 1e6
    h0 = h - a; zs = h0 - a
    ea = max(l / 600, h / 30, 10)
    e0 = max(M / N, ea)
    if l0 / h > 4:
        M1 = M + N * zs / 2
        M1L = ML + NL * zs / 2
        phiL = min(2.0, 1 + M1L / M1)
        de = min(1.5, max(0.15, e0 / h))
        kb = 0.15 / (phiL * (0.3 + de))
        I = b * h ** 3 / 12
        Is = 2 * As * (h / 2 - a) ** 2
        D = kb * EB * I + 0.7 * ES * Is
        Ncr = math.pi ** 2 * D / l0 ** 2
        eta = 1 / (1 - N / Ncr)
    else:
        eta = 1.0
    e = eta * e0 + zs / 2
    # giả thiết nén lệch tâm lớn: σs = Rs → N = Rb·b·x (cốt đối xứng, Rs = Rsc)
    x = N / (RB * b)
    if x / h0 <= XI_R4:
        if x < 2 * a:
            e1 = eta * e0 - zs / 2
            Ne, Mgh = N * e1, RS4 * As * zs
            sig = RS4
        else:
            Ne, Mgh = N * e, RB * b * x * (h0 - x / 2) + RSC4 * As * zs
            sig = RS4
    else:
        # nén lệch tâm bé: σs = Rs·(2(1 − ξ)/(1 − ξR) − 1) – tuyến tính theo x → giải đóng
        c1 = 2 * RS4 / (h0 * (1 - XI_R4))
        x = (N - RSC4 * As + As * RS4 * (2 / (1 - XI_R4) - 1)) / (RB * b + As * c1)
        sig = RS4 * (2 * (1 - x / h0) / (1 - XI_R4) - 1)
        Ne, Mgh = N * e, RB * b * x * (h0 - x / 2) + RSC4 * As * zs
    return {"eta": eta, "x": x, "sigmaS": sig, "Ne": Ne / 1e6, "Mgh": Mgh / 1e6, "heSo": Ne / Mgh}


def dam(M, b, h0, As, AsN, aN, Q, dai, Mtc, MtcL, h, a):
    out = {}
    am = M * 1e6 / (RB * b * h0 ** 2)
    xi = 1 - math.sqrt(1 - 2 * am)
    out["alphaM"] = am
    out["AsYc"] = RB * b * xi * h0 / RS4
    x = (RS4 * As - RSC4 * AsN) / (RB * b)
    assert x >= 2 * aN
    out["Mgh"] = (RB * b * x * (h0 - x / 2) + RSC4 * AsN * (h0 - aN)) / 1e6
    # cắt: Qb = 1,5Rbt·b·h0²/c (0,5…2,5 Rbt b h0), Qsw = 0,75 qsw c0, c0 = min(c, 2h0); h0 ≤ c ≤ 3h0
    nhanh, d, s = dai
    qsw = RSW2 * nhanh * math.pi * d * d / 4 / s
    assert qsw >= 0.25 * RBT * b
    def f(c):
        qb = min(2.5 * RBT * b * h0, max(0.5 * RBT * b * h0, 1.5 * RBT * b * h0 ** 2 / c))
        return qb, 0.75 * qsw * min(c, 2 * h0)
    ung_vien = [h0, 2 * h0, 3 * h0, math.sqrt(2 * RBT * b * h0 ** 2 / qsw)]  # đầu mút + điểm dừng của 1,5Rbt b h0²/c + 0,75 qsw c
    ung_vien = [c for c in ung_vien if h0 <= c <= 3 * h0]
    c = min(ung_vien, key=lambda c: sum(f(c)))
    qb, qs = f(c)
    out["Qb"], out["Qsw"], out["Qgh"] = qb / 1e3, qs / 1e3, (qb + qs) / 1e3
    # nứt: tiết diện quy đổi có nứt, αs = Es/Eb,red, Eb,red = Rb,ser/εb1,red (0,0015)
    al = ES / (RBSER / 0.0015)
    # b x²/2 + α As'(x − a') = α As (h0 − x)
    qa, qb_, qc = b / 2, al * AsN + al * As, -(al * AsN * aN + al * As * h0)
    x = (-qb_ + math.sqrt(qb_ ** 2 - 4 * qa * qc)) / (2 * qa)
    I = b * x ** 3 / 3 + al * As * (h0 - x) ** 2 + al * AsN * (x - aN) ** 2
    sL = al * MtcL * 1e6 * (h0 - x) / I
    sT = al * Mtc * 1e6 * (h0 - x) / I
    ds = 28
    yt = min(0.5 * h, max(2 * a, h - x))
    ls = 0.5 * b * yt / As * ds
    ls = min(max(ls, 10 * ds, 100), 40 * ds, 400)
    a1 = 1.4 * 0.5 * sL / ES * ls
    a2 = 1.0 * 0.5 * sT / ES * ls
    a3 = 1.0 * 0.5 * sL / ES * ls
    out.update({"sigmaSL": sL, "sigmaS": sT, "acrc1": a1, "acrc": a1 + a2 - a3})
    return out


def sigma_z_tam(q, L, B, z, n=240):
    """σz dưới tâm diện chữ nhật L×B tải đều q: tích phân số nghiệm Boussinesq (điểm giữa, n×n ô)."""
    if z <= 0:
        return q
    dx, dy = L / n, B / n
    s = 0.0
    for i in range(n):
        x = -L / 2 + (i + 0.5) * dx
        for j in range(n):
            y = -B / 2 + (j + 0.5) * dy
            R2 = x * x + y * y + z * z
            s += 3 * z ** 3 / (2 * math.pi * R2 ** 2.5)
    return q * s * dx * dy


def mong(L, B, H, coL, coB, D, R, E0, gam, tc, tt):
    out = {}
    F, W, g = L * B, B * L * L / 6, 20 * D
    out["ptb"] = max(N / F + g for N, M in tc)
    out["pmax"] = max(N / F + g + abs(M) / W for N, M in tc)
    out["pmin"] = min(N / F + g - abs(M) / W for N, M in tc)
    sgl = out["ptb"] - gam * D
    hi = max(0.2, round(0.2 * B, 2))
    S, z = 0.0, 0.0
    while True:
        zm = z + hi / 2
        sz = sigma_z_tam(sgl, L, B, zm)
        if sz <= 0.2 * gam * (D + zm):
            break
        S += 0.8 * sz * hi / E0
        z += hi
    out["S"] = S * 1000
    # chọc thủng (TCVN 5574:2018 8.1.6.3): F/Fb,ult + M/Mb,ult ≤ 1, M/Mb,ult ≤ F/Fb,ult
    rbt = RBT * 1000
    h0 = H - 0.05 - 0.007
    Lx, Ly = coL + h0, coB + h0
    Fb = rbt * 2 * (Lx + Ly) * h0
    Mb = rbt * (Lx * Lx / 3 + Lx * Ly) * h0
    best = 0
    for N, M in tt:
        Fp = N - N / F * (coL + 2 * h0) * (coB + 2 * h0)
        best = max(best, Fp / Fb + min(abs(M) / Mb, Fp / Fb))
    out["chocThung"] = best
    # thép phương L: MI = B·l²(2pmax + p1)/6 tại mép cổ; As = MI/(0,9·Rs·h0); không nhỏ hơn μmin = 0,1 %
    l1 = (L - coL) / 2
    mI = 0
    for N, M in tt:
        pmax, pmin = N / F + abs(M) / W, N / F - abs(M) / W
        p1 = pmin + (pmax - pmin) * (L - l1) / L
        mI = max(mI, B * l1 * l1 * (2 * pmax + p1) / 6)
    out["AsL"] = max(mI / (0.9 * RS4 * 1000 * h0), 0.001 * B * h0) * 1e6
    return out


def coc(N, M, d, s, nl, nb, D, e=1.0):
    n = nl * nb
    L = (nl - 1) * s + 2 * e * d
    Bd = (nb - 1) * s + 2 * e * d
    G = 1.1 * 20 * L * Bd * D
    ys = [(i - (nl - 1) / 2) * s for i in range(nl) for _ in range(nb)]
    sy2 = sum(y * y for y in ys)
    ymax = max(abs(y) for y in ys)
    return {"n": n, "Pmax": (N + G) / n + M * ymax / sy2, "Pmin": (N + G) / n - M * ymax / sy2, "L": L * 1000, "B": Bd * 1000}


def tinh_tay():
    v = {}
    c1 = cot(60.3, 107.4, 78.8, 5.3, 300, 400, 47, A(4, 18), 7224, 10836)
    v["C1"] = {k: c1[k] for k in ("eta", "x", "Ne", "Mgh", "heSo")}
    c2 = cot(1500, 60, 1000, 30, 300, 400, 40, A(3, 22), 3600, 3600)
    v["C2"] = c2
    v["D1"] = dam(393.1, 250, 951, A(3, 28), A(2, 14), 42, 88.5, (2, 8, 300), 344.1, 274.7, 1000, 49)
    v["M1"] = mong(2.3, 1.5, 0.4, 0.6, 0.5, 1.5, 120, 10000, 18,
                   [(226.2, 16.1), (209.8, 48.3), (72.2, 63.2)], [(249.6, 66.5), (60.3, 136.5), (263.1, 18.3)])
    v["MC"] = coc(900, 120, 0.3, 0.9, 2, 2, 1.5)
    # Timoshenko, Theory of Plates and Shells (ν = 0,3): bảng 8 (tựa khớp), bảng 35 (ngàm 4 cạnh)
    v["S1"] = {"vuongKhop": 0.0479, "vuongKhopW": 0.00406, "vuongNgam": 0.0231, "vuongNgamMep": -0.0513, "chuNhat2": 0.1017}
    return v


MA_CK = {"C1": "C1 –", "C2": "C2 –", "D1": "D1 –", "M1": "M1 –", "MC": "MC –", "S1": "S1 –"}


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    tm = Path(sys.argv[1])
    pm = json.loads((tm / "KIEM_CHUNG_BTCT_PHAN_MEM.json").read_text(encoding="utf-8"))
    tay = tinh_tay()
    dong, sai_max, khong_dat = [], 0.0, 0
    nguong = {"S1": 0.01}
    for g in pm:
        ck = next(k for k, p in MA_CK.items() if g["cauKien"].startswith(p))
        if g["ma"] not in tay[ck]:
            continue
        t = tay[ck][g["ma"]]
        p = g["giaTri"]
        sai = abs(p - t) / max(abs(t), 1e-9)
        ng = nguong.get(ck, 0.005)
        ok = sai <= ng
        sai_max = max(sai_max, sai if ck != "S1" else 0)
        khong_dat += 0 if ok else 1
        dong.append((g["cauKien"], g["ten"], g["donVi"], p, t, sai, ok, ng))
    L = ["# Báo cáo kiểm chứng thiết kế BTCT & móng (mốc 7 – luồng B)", "",
         "Phần mềm (`nhaxuong thietke-btct --kiem-chung`) so với lời giải tay độc lập (`tools/kiem_chung_btct.py`).",
         "Số liệu cấu kiện C1, D1, M1 là cấu kiện chi phối của **mẫu 3** (khung BTCT 18 × 54 m), lấy đúng như in trong thuyết minh;",
         "C2 (cột nén lệch tâm bé) và MC (móng cọc) là bài tự lập để phủ nhánh tính còn lại; S1 so với bảng Timoshenko.", "",
         "| Cấu kiện | Đại lượng | Đơn vị | Phần mềm | Tính tay / sách | Sai số | Kết luận |", "|---|---|---|---:|---:|---:|---|"]
    for ck, ten, dv, p, t, sai, ok, ng in dong:
        L.append(f"| {ck} | {ten} | {dv} | {p:.4f} | {t:.4f} | {sai * 100:.4f} % | {'đạt (≤ ' + format(ng * 100, 'g') + ' %)' if ok else 'LỆCH'} |")
    L += ["", f"Sai số lớn nhất (trừ hệ số tấm so với bảng sách): **{sai_max * 100:.4f} %**; số đại lượng lệch quá ngưỡng: **{khong_dat}**.", ""]
    out = tm / "BAO_CAO_KIEM_CHUNG_BTCT.md"
    out.write_text("\n".join(L) + "\n", encoding="utf-8")
    print("\n".join(L))
    print(f"=> Đã ghi {out}")
    return 0 if khong_dat == 0 else 3


if __name__ == "__main__":
    sys.exit(main())
