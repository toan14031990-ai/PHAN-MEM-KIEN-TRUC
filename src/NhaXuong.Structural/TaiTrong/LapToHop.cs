using System;
using System.Collections.Generic;
using System.Linq;
using static NhaXuong.Structural.TaiTrong.LapTaiTrong;

namespace NhaXuong.Structural.TaiTrong
{
    /// <summary>Lập tổ hợp tải trọng theo TCVN 2737:2023 mục 6:
    /// cơ bản = Σ γf·TT + Σ ψi·γf·(tải ngắn hạn i), ψ = 1,0 / 0,9 / 0,7 cho tải chủ đạo / thứ hai / còn lại;
    /// đặc biệt = TT + tải đặc biệt + 0,5 / 0,3 tải ngắn hạn. Hệ số ghi trong tổ hợp đã gồm γf × ψ × hệ số phương án (nhiều cầu trục, chiều lực hãm).</summary>
    internal sealed class LapToHop
    {
        private readonly LapTaiTrong _l;
        public LapToHop(LapTaiTrong l) { _l = l; }

        private double Gamma(string ma) => _l.Kq.TimTruongHop(ma)?.GammaF ?? 1;

        public void Lap()
        {
            var kq = _l.Kq; var ch = _l.Ch.ToHop;
            var tt = kq.TruongHop.Where(t => t.Loai == LoaiTacDong.ThuongXuyen).ToList();
            var ngan = kq.TacDong.Where(t => t.Loai == LoaiTacDong.TamThoiNganHan && t.BienThe.Count > 0).ToList();
            var dacBiet = kq.TacDong.Where(t => t.Loai == LoaiTacDong.DacBiet).ToList();
            var psi = ch.PsiNganHan;
            double Psi(int vt) => psi[Math.Min(vt, psi.Count - 1)];
            var daCo = new HashSet<string>();
            int dem = 0;

            void Them(LoaiToHop loai, string tienTo, Dictionary<string, double> hs, string moTa)
            {
                string khoa = (int)loai + "|" + string.Join(";", hs.Where(x => Math.Abs(x.Value) > 1e-9).OrderBy(x => x.Key).Select(x => $"{x.Key}={x.Value:0.0000}"));
                if (!daCo.Add(khoa)) return;
                dem++;
                kq.ToHop.Add(new ToHop { Ma = $"{tienTo}{kq.ToHop.Count(t => t.Loai == loai) + 1:000}", Loai = loai, HeSo = hs, MoTa = moTa });
            }

            Dictionary<string, double> CoSo(bool tinhToan, bool coLoi = false) =>
                tt.ToDictionary(t => t.Ma, t => !tinhToan ? 1.0 : coLoi ? t.GammaFCoLoi : t.GammaF);

            foreach (bool tinhToan in ch.LapToHopTieuChuan ? new[] { true, false } : new[] { true })
            {
                var loai = tinhToan ? LoaiToHop.CoBan : LoaiToHop.TieuChuan;
                string tienTo = tinhToan ? "THCB" : "THTC";
                for (int r = 1; r <= Math.Min(ch.SoTacDongToiDa, ngan.Count); r++)
                    foreach (var thuTu in SapXep(ngan, r))
                        foreach (var bt in TichBienThe(thuTu))
                        {
                            var hs = CoSo(tinhToan);
                            var moTa = new List<string> { "TT" };
                            for (int i = 0; i < thuTu.Count; i++)
                            {
                                double p = Psi(i);
                                foreach (var (ma, h) in bt[i].ThanhPhan) Cong(hs, ma, (tinhToan ? Gamma(ma) : 1) * p * h);
                                moTa.Add($"{So(p, "0.0#")}×[{bt[i].Ten}]");
                            }
                            Them(loai, tienTo, hs, string.Join(" + ", moTa));
                        }
            }
            // Tĩnh tải có lợi + gió (nhổ, lật)
            var gio = ngan.FirstOrDefault(t => t.Ma == "GIO");
            if (ch.XetTinhTaiCoLoi && gio != null && tt.Any(t => t.GammaFCoLoi > 0))
                foreach (var bt in gio.BienThe)
                {
                    var hs = CoSo(true, coLoi: true);
                    foreach (var (ma, h) in bt.ThanhPhan) Cong(hs, ma, Gamma(ma) * h);
                    Them(LoaiToHop.CoBanTinhTaiCoLoi, "THCL", hs, $"{So(_l.Ch.TinhTai.HeSoCoLoi.GiaTri)}×TT (có lợi) + [{bt.Ten}]");
                }
            // Đặc biệt
            var pdb = ch.PsiDacBiet;
            foreach (var db in dacBiet)
                foreach (var bdb in db.BienThe)
                    for (int r = 0; r <= Math.Min(2, ngan.Count); r++)
                        foreach (var thuTu in r == 0 ? new List<List<TacDong>> { new() } : SapXep(ngan, r).ToList())
                            foreach (var bt in r == 0 ? new List<List<BienThe>> { new() } : TichBienThe(thuTu).ToList())
                            {
                                var hs = CoSo(false);
                                foreach (var (ma, h) in bdb.ThanhPhan) Cong(hs, ma, h);
                                var moTa = new List<string> { "TT", $"[{bdb.Ten}]" };
                                for (int i = 0; i < thuTu.Count; i++)
                                {
                                    double p = pdb[Math.Min(i, pdb.Count - 1)];
                                    foreach (var (ma, h) in bt[i].ThanhPhan) Cong(hs, ma, Gamma(ma) * p * h);
                                    moTa.Add($"{So(p, "0.0#")}×[{bt[i].Ten}]");
                                }
                                Them(LoaiToHop.DacBiet, "THDB", hs, string.Join(" + ", moTa));
                            }
            if (dacBiet.Count == 0)
                _l.Tb.ThongTin("taiTrong.dacBiet", "Không có tải trọng đặc biệt trong mô hình nên chưa lập tổ hợp đặc biệt (động đất theo TCVN 9386 làm ở mốc sau; va chạm, cháy nổ khai báo ở taiTrong.dacBiet).");
            _l.Tb.ThongTin("", $"Đã lập {kq.TruongHop.Count} trường hợp tải và {kq.ToHop.Count} tổ hợp ({string.Join(", ", kq.ToHop.GroupBy(t => t.Loai).Select(g => $"{g.Count()} {TenLoaiToHop(g.Key)}"))}).");
        }

        private static void Cong(Dictionary<string, double> hs, string ma, double v) => hs[ma] = (hs.TryGetValue(ma, out var c) ? c : 0) + v;

        /// <summary>Chọn r tác động, phân biệt tác động chủ đạo và thứ hai (ψ khác nhau); các tác động còn lại không phân thứ tự.</summary>
        internal static IEnumerable<List<TacDong>> SapXep(List<TacDong> ds, int r)
        {
            foreach (var tap in ToHopCon(ds, r))
            {
                if (r == 1) { yield return tap; continue; }
                foreach (var a in tap)
                    foreach (var b in tap.Where(x => x != a))
                    {
                        var con = new List<TacDong> { a, b };
                        con.AddRange(tap.Where(x => x != a && x != b));
                        yield return con;
                    }
            }
        }

        private static IEnumerable<List<T>> ToHopCon<T>(List<T> ds, int r, int batDau = 0)
        {
            if (r == 0) { yield return new List<T>(); yield break; }
            for (int i = batDau; i <= ds.Count - r; i++)
                foreach (var con in ToHopCon(ds, r - 1, i + 1))
                {
                    con.Insert(0, ds[i]);
                    yield return con;
                }
        }

        private static IEnumerable<List<BienThe>> TichBienThe(List<TacDong> ds, int i = 0)
        {
            if (i == ds.Count) { yield return new List<BienThe>(); yield break; }
            foreach (var b in ds[i].BienThe)
                foreach (var con in TichBienThe(ds, i + 1))
                {
                    con.Insert(0, b);
                    yield return con;
                }
        }

        internal static BangTinh BangToHop(KetQuaTaiTrong kq)
        {
            var b = new BangTinh { Ten = "ToHop", TieuDe = "TỔ HỢP TẢI TRỌNG – hệ số nhân với giá trị tiêu chuẩn của từng trường hợp tải (đã gồm γf × ψ)" };
            b.Cot.AddRange(new[] { "Mã", "Loại", "Mô tả" });
            b.DoRong.AddRange(new double[] { 10, 22, 70 });
            foreach (var t in kq.TruongHop) { b.Cot.Add(t.Ma); b.DoRong.Add(8); }
            foreach (var th in kq.ToHop)
            {
                var hang = new object?[3 + kq.TruongHop.Count];
                hang[0] = th.Ma; hang[1] = TenLoaiToHop(th.Loai); hang[2] = th.MoTa;
                for (int i = 0; i < kq.TruongHop.Count; i++)
                    if (th.HeSo.TryGetValue(kq.TruongHop[i].Ma, out var v) && Math.Abs(v) > 1e-9) hang[3 + i] = Math.Round(v, 4);
                b.Hang.Add(hang);
            }
            b.GhiChu.Add("[…] là phương án của một tác động (xem trang TruongHopTai). Mỗi tác động chỉ xuất hiện một phương án trong một tổ hợp; các tổ hợp trùng hệ số đã được bỏ.");
            b.GhiChu.Add("THCB: cơ bản (TTGH I); THCL: tĩnh tải có lợi γf = 0,9 + gió (kiểm tra nhổ chân cột, lật); THTC: tiêu chuẩn (TTGH II, γf = 1); THDB: đặc biệt.");
            return b;
        }
    }
}
