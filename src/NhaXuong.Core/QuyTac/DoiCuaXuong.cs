using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Một ô tường bao có thể thả cửa vào: cả gian giữa hai trục, hoặc một phần gian đầu hồi giữa trục và cột hồi.</summary>
    public sealed record OTuongBao(string Truc, bool TheoX, double ToaDoTruc, string TuTruc, string DenTruc, int? O, double A, double B)
    {
        public string Ten => $"trục {Truc}, gian {TuTruc}–{DenTruc}";
        /// <summary>Điểm trên trục tường cách gốc toạ độ một đoạn <paramref name="s"/> dọc tường.</summary>
        public Diem2 Diem(double s) => TheoX ? new Diem2(s, ToaDoTruc) : new Diem2(ToaDoTruc, s);
    }

    /// <summary>Kết quả kéo một cửa. <see cref="CanChuY"/>: đã dời nhưng có điều người dùng cần biết.</summary>
    public sealed record KetQuaDoiCua(bool ThanhCong, string ThongDiep, bool CanChuY = false);

    /// <summary>Kéo cửa, buồng thang trên mặt bằng. Phần này: cửa xưởng (cửa cuốn, cửa trượt tầng 1) sang gian khác trên mặt bằng. Phương án chỉ ghi gian mới, vị trí trong gian luôn cân giữa hai trục;
    /// cửa sổ, mái hiên, ram dốc, mặt đứng dựng lại từ mô hình.</summary>
    public static partial class DoiCuaXuong
    {
        private static bool LaCuaXuong(CuaDinhVi c) =>
            c.Tang == 1 && c.LaCuaXe && c.Tuong?.Loai == LoaiTuong.BaoChe && (c.GianGoc != null || ChiSoKhaiBao(c) != null || ChiSoSuaTay(c) != null);

        private static int? ChiSo(CuaDinhVi c, string mau) => Regex.Match(c.Nguon, mau) is { Success: true } k ? int.Parse(k.Groups[1].Value) : null;
        internal static int? ChiSoKhaiBao(CuaDinhVi c) => ChiSo(c, @"^kienTruc\.cua\[(\d+)\]$");
        internal static int? ChiSoSuaTay(CuaDinhVi c) => ChiSo(c, @"^kienTruc\.suaTay\.cua\[(\d+)\]$");
        internal static int? ChiSoThem(CuaDinhVi c) => ChiSo(c, @"^kienTruc\.themCua\[(\d+)\]$");

        /// <summary>Chia một gian theo cột hồi (chỉ đầu hồi mới có).</summary>
        internal static List<(double A, double B)> ChiaO(IEnumerable<CotDinhVi> cot, string truc, bool theoX, double a, double b)
        {
            var moc = new List<double> { a, b };
            if (!theoX) moc.AddRange(cot.Where(c => c.Loai == LoaiCot.Hoi && c.TrucNgang == truc && c.Y > a + 1 && c.Y < b - 1).Select(c => c.Y));
            moc = moc.Distinct().OrderBy(y => y).ToList();
            return moc.Zip(moc.Skip(1), (x, y) => (x, y)).ToList();
        }

        /// <summary>Mọi ô tường trên bốn mặt nhà.</summary>
        public static List<OTuongBao> CacO(MoHinhDaDung m)
        {
            var kq = new List<OTuongBao>();
            var ngang = m.LuoiTruc.TrucNgangChinh.ToList(); var doc = m.LuoiTruc.TrucDocChinh.ToList();
            void Mat(Truc mat, bool theoX, List<Truc> t)
            {
                for (int i = 0; i + 1 < t.Count; i++)
                {
                    var o = ChiaO(m.Cot, mat.Ten, theoX, t[i].ToaDo, t[i + 1].ToaDo);
                    for (int k = 0; k < o.Count; k++) kq.Add(new OTuongBao(mat.Ten, theoX, mat.ToaDo, t[i].Ten, t[i + 1].Ten, o.Count > 1 ? k + 1 : null, o[k].A, o[k].B));
                }
            }
            Mat(doc[0], true, ngang); Mat(doc[doc.Count - 1], true, ngang);
            Mat(ngang[0], false, doc); Mat(ngang[ngang.Count - 1], false, doc);
            return kq;
        }

        /// <summary>Ô tường gần điểm <paramref name="p"/> nhất, trong vòng <paramref name="xa"/> mm; null khi điểm ở xa mọi mặt nhà.</summary>
        public static OTuongBao? TimO(MoHinhDaDung m, Diem2 p, double xa)
        {
            double Cach(OTuongBao o)
            {
                double s = o.TheoX ? p.X : p.Y, t = o.TheoX ? p.Y : p.X;
                double ds = Math.Max(0, Math.Max(o.A - s, s - o.B)), dt = t - o.ToaDoTruc;
                return Math.Sqrt(ds * ds + dt * dt);
            }
            var gan = CacO(m).OrderBy(Cach).First();
            return Cach(gan) <= xa ? gan : null;
        }

        /// <summary>Dời cửa xưởng sang ô tường, dựng thử để chắc là đặt được. Không đặt được thì phương án giữ nguyên và kết quả nêu lý do.</summary>
        public static KetQuaDoiCua Doi(CongTrinh ct, MoHinhDaDung m, CuaDinhVi c, OTuongBao o)
        {
            double S(CuaDinhVi x) => o.TheoX ? x.Tam.X : x.Tam.Y;
            bool TrongO(CuaDinhVi x) => x.Tuong?.Truc == o.Truc && S(x) > o.A && S(x) < o.B;
            if (TrongO(c) && c.GianGoc != null) return new KetQuaDoiCua(true, "");
            var ktCu = ct.KienTruc;
            var kt = ct.KienTruc ??= new KienTruc();
            Action traLai;
            if (ChiSoSuaTay(c) is int st && kt.SuaTay?.Cua.ElementAtOrDefault(st)?.Moi is { } moi)
            {
                var (x, y) = (moi.X, moi.Y); var p = o.Diem((o.A + o.B) / 2);
                (moi.X, moi.Y) = (p.X, p.Y);
                traLai = () => (moi.X, moi.Y) = (x, y);
            }
            else if (ChiSoKhaiBao(c) is int kb && kt.Cua.ElementAtOrDefault(kb) is { } cu)
            {
                var (truc, tu, kc) = (cu.Truc, cu.TuTruc, cu.KhoangCach);
                double dau = (o.TheoX ? m.LuoiTruc.TrucNgangChinh : m.LuoiTruc.TrucDocChinh).First(t => t.Ten == o.TuTruc).ToaDo;
                (cu.Truc, cu.TuTruc, cu.KhoangCach) = (o.Truc, o.TuTruc, Math.Round((o.A + o.B) / 2 - dau));
                traLai = () => (cu.Truc, cu.TuTruc, cu.KhoangCach) = (truc, tu, kc);
            }
            else if (c.GianGoc is { } goc)
            {
                var truoc = kt.DoiCuaCuon;
                var ds = truoc.Where(d => (d.Truc, d.TuTruc) != goc).ToList();
                if ((o.Truc, o.TuTruc) != goc || o.O != null) // về đúng gian ban đầu thì bỏ chỗ dời
                    ds.Add(new DoiCuaCuonKhaiBao { Truc = goc.Truc, TuTruc = goc.TuTruc, SangTruc = o.Truc, SangTuTruc = o.TuTruc, O = o.O });
                kt.DoiCuaCuon = ds;
                traLai = () => kt.DoiCuaCuon = truoc;
            }
            else { ct.KienTruc = ktCu; return new KetQuaDoiCua(false, "Cửa này không kéo được."); }

            var kq = DungMoHinh.Dung(ct);
            KetQuaDoiCua HuyDoi(string bao) { traLai(); ct.KienTruc = ktCu; return new KetQuaDoiCua(false, bao); }
            KetQuaDoiCua Hong(string lyDo) => HuyDoi($"Không dời được cửa sang {o.Ten}: {lyDo}. Cửa giữ ở chỗ cũ.");
            if (!kq.ThanhCong) return Hong(kq.ThongBao.First(t => t.MucDo == MucDo.Loi).NoiDung.TrimEnd('.'));
            if (kq.ThongBao.FirstOrDefault(t => t.MucDo == MucDo.CanhBao && c.GianGoc is { } g && t.DuongDan == $"kienTruc.doiCuaCuon[{kt.DoiCuaCuon.FindIndex(d => (d.Truc, d.TuTruc) == g)}]") is { } khong)
                return HuyDoi(khong.NoiDung);
            var n = kq.MoHinh!.KienTruc.Cua.FirstOrDefault(x => x.LaCuaXe && x.Tang == 1 && TrongO(x) && (c.GianGoc != null ? x.GianGoc == c.GianGoc : x.Nguon == c.Nguon));
            if (n == null) return Hong("chỗ này không đặt được cửa");
            var chong = kq.MoHinh.KienTruc.Cua.FirstOrDefault(x => x != n && x.Tang == 1 && x.Tuong == n.Tuong && Math.Abs(S(x) - S(n)) < (x.Rong + n.Rong) / 2 - 1 && x.CaoDoBau < n.CaoDoBau + n.Cao - 1);
            if (chong != null) return Hong($"chồng lên cửa {chong.Ma} ({chong.ViTri})");
            if (kq.ThongBao.Any(t => t.MucDo == MucDo.CanhBao && t.DuongDan == n.Nguon && t.NoiDung.StartsWith($"Cửa {n.Ma} ({n.ViTri})", StringComparison.Ordinal) && (t.NoiDung.Contains("vượt bước cột") || t.NoiDung.Contains("trùng cột"))))
                return Hong("cửa rộng quá, vướng cột");

            var chuY = new List<string>();
            var trucGian = (o.TheoX ? m.LuoiTruc.TrucNgangChinh : m.LuoiTruc.TrucDocChinh).ToList();
            double giua = (trucGian.First(t => t.Ten == o.TuTruc).ToaDo + trucGian.First(t => t.Ten == o.DenTruc).ToaDo) / 2;
            if (Math.Abs(S(n) - giua) > 1)
                chuY.Add(o.O != null ? "gian có cột hồi ở giữa nên cửa đặt cân trong khoảng trống giữa hai cột, không cân giữa hai trục được" : "gian vướng cột nên cửa không cân giữa hai trục được");
            if (n.Rong < c.Rong - 1) chuY.Add($"cửa thu còn rộng {n.Rong:0} cho lọt giữa hai cột");
            if (kq.MoHinh.KetCau.GiangCotDs.Any(g => g.Mat == o.Truc && Math.Min(g.X0, g.X1) < S(n) + n.Rong / 2 && Math.Max(g.X0, g.X1) > S(n) - n.Rong / 2) && o.TheoX)
                chuY.Add("gian này có giằng cột chữ X chắn lối cửa, nên chọn gian khác hoặc báo kỹ sư kết cấu dời giằng");
            return new KetQuaDoiCua(true, $"Đã dời cửa sang {o.Ten}" + (chuY.Count > 0 ? ". Lưu ý: " + string.Join("; ", chuY) + "." : ", cân giữa hai trục."), chuY.Count > 0);
        }
    }
}
