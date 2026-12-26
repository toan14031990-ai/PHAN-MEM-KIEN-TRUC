using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Chỗ đổi trên một cửa đi; ô trống là giữ nguyên.</summary>
    public sealed record DoiKieuCua(SoCanhCua? SoCanh = null, ChatLieuCua? ChatLieu = null, HuongMoCua? HuongMo = null, BanLeCua? BanLe = null, double? Rong = null, double? Cao = null);

    /// <summary>Đổi số cánh, vật liệu, chiều mở, bản lề của cửa đi ngay trên mặt bằng.</summary>
    public static partial class DoiCuaXuong
    {
        /// <summary>Cửa đi không kéo được (cửa phòng, WC, buồng thang, văn phòng, các tầng trên) nhưng vẫn bấm vào để đổi kiểu được.</summary>
        public static List<VatKeo> CacCuaChiBam(MoHinhDaDung m, int tang)
        {
            var daCo = new HashSet<object>(CacVat(m, tang).Select(v => v.Vat));
            return m.KienTruc.Cua.Where(c => c.Tang == tang && c.Tuong != null && DoiKieuDuoc(c) && !daCo.Contains(c))
                .Select(c => new VatKeo(c, Hinh4.QuanhTuong(c.Tuong!.Ngang, c.Tam, c.Rong, 400))).ToList();
        }

        /// <summary>Cửa đi trên mặt bằng riêng của khối văn phòng: bấm vào để đổi kiểu.</summary>
        public static List<VatKeo> CacCuaVanPhong(MoHinhDaDung m, int tang) => m.KienTruc.VanPhong is not { } vp ? new List<VatKeo>()
            : m.KienTruc.Cua.Where(c => c.Tang == tang && c.Tuong != null && DoiKieuDuoc(c) && c.Tam.X >= vp.X0 - 500 && c.Tam.X <= vp.X1 + 500 && c.Tam.Y >= vp.Y0 - 500 && c.Tam.Y <= vp.Y1 + 500)
                .Select(c => new VatKeo(c, Hinh4.QuanhTuong(c.Tuong!.Ngang, c.Tam, c.Rong, 400))).ToList();

        public static bool DoiKieuDuoc(CuaDinhVi c) => c.MoQuay && (c.Khoa != "" || ChiSoKhaiBao(c) != null || ChiSoSuaTay(c) != null);

        /// <summary>Cửa chỉnh được rộng, cao trên khung xem: mọi cửa đi và cửa cuốn; trừ cửa kính lối vào vì nằm trong cụm vách kính.</summary>
        public static bool DoiCoDuoc(CuaDinhVi c) => !c.LaLoiVao && (DoiKieuDuoc(c) || LaCuaXuong(c));

        /// <summary>Đổi rộng, cao một cửa, mm. Không đặt được thì cửa giữ như cũ và kết quả nêu lý do.</summary>
        public static KetQuaDoiCua DoiKichThuoc(CongTrinh ct, MoHinhDaDung m, CuaDinhVi c, double rong, double cao)
        {
            if (!DoiCoDuoc(c)) return new KetQuaDoiCua(false, "Cửa này không đổi kích thước riêng được.");
            var (r0, r1, h0) = c.LaCuaXe ? (2000, 12000, 2000) : (600, 4000, 1800);
            if (!(rong >= r0 && rong <= r1)) return new KetQuaDoiCua(false, $"Bề rộng {(c.LaCuaXe ? "cửa cuốn" : "cửa đi")} nhập từ {r0} đến {r1} mm.");
            if (!(cao >= h0 && cao <= 12000)) return new KetQuaDoiCua(false, $"Chiều cao {(c.LaCuaXe ? "cửa cuốn" : "cửa đi")} nhập từ {h0} đến 12000 mm.");
            if (Math.Abs(rong - c.Rong) < 1 && Math.Abs(cao - c.Cao) < 1) return new KetQuaDoiCua(true, "");
            return GhiKieu(ct, new List<CuaDinhVi> { c }, new DoiKieuCua(Rong: Math.Round(rong), Cao: Math.Round(cao)), "");
        }

        /// <summary>Cửa đang mang kiểu người dùng chọn riêng (chỉ với cửa tự bố trí).</summary>
        public static bool CoKieuRieng(CongTrinh ct, CuaDinhVi c) => c.Khoa != "" && ct.KienTruc?.KieuCua.Any(k => k.Cua == c.Khoa) == true;

        /// <summary>Câu tóm tắt kiểu cửa, ví dụ "Cửa C2 rộng 900 cao 2100, 1 cánh: cửa thép sơn tĩnh điện thoát hiểm, tay đẩy, mở ra ngoài".</summary>
        public static string MoTaKieu(CuaDinhVi c)
        {
            string vl = c.VatLieu == "" ? "" : ": " + char.ToLowerInvariant(c.VatLieu[0]) + c.VatLieu.Substring(1);
            return $"Cửa {c.Ma} rộng {c.Rong:0} cao {c.Cao:0}{(c.MoQuay ? c.HaiCanh ? ", 2 cánh" : ", 1 cánh" : "")}{vl}";
        }

        /// <summary>Các cửa tự bố trí cùng công dụng (cửa thoát của xưởng, cửa buồng thang, cửa phòng, cửa WC…), kể cả cửa này.</summary>
        public static List<CuaDinhVi> CungNhom(MoHinhDaDung m, CuaDinhVi c)
        {
            static string Nhom(CuaDinhVi x) => x.GianGoc != null ? "cuon" : x.SoThuTu != null ? "thoat" : x.GanBuongThang ? x.Nguon : x.LaLoiVao ? "loiVao" : x.Nguon.Split(new[] { " (" }, StringSplitOptions.None)[0];
            return c.Khoa == "" ? new List<CuaDinhVi> { c } : m.KienTruc.Cua.Where(x => x.Khoa != "" && Nhom(x) == Nhom(c)).ToList();
        }

        public static KetQuaDoiCua DoiKieu(CongTrinh ct, MoHinhDaDung m, CuaDinhVi c, DoiKieuCua d) => GhiKieu(ct, new List<CuaDinhVi> { c }, d, "");

        /// <summary>Chép số cánh, vật liệu, chiều mở và kích thước đã chỉnh riêng của cửa này cho mọi cửa cùng nhóm. Bên bản lề tuỳ chỗ từng cửa nên không chép.</summary>
        public static KetQuaDoiCua ChepKieuCaNhom(CongTrinh ct, MoHinhDaDung m, CuaDinhVi c)
        {
            var ds = CungNhom(m, c);
            bool coRieng = ct.KienTruc?.KieuCua.FirstOrDefault(k => k.Cua == c.Khoa) is { } r && (r.Rong != null || r.Cao != null);
            double? rong = coRieng ? c.Rong : null, cao = coRieng ? c.Cao : null;
            return GhiKieu(ct, ds, c.MoQuay ? new DoiKieuCua(c.HaiCanh ? SoCanhCua.HaiCanh : SoCanhCua.MotCanh, c.ChatLieu, c.HuongMo, null, rong, cao) : new DoiKieuCua(Rong: c.Rong, Cao: c.Cao), $"Đã áp cho {ds.Count} cửa. ");
        }

        /// <summary>Bỏ kiểu chọn riêng, cửa về kiểu chung của nhà.</summary>
        public static KetQuaDoiCua BoKieu(CongTrinh ct, CuaDinhVi c)
        {
            if (!CoKieuRieng(ct, c)) return new KetQuaDoiCua(true, "");
            ct.KienTruc!.KieuCua = ct.KienTruc.KieuCua.Where(k => k.Cua != c.Khoa).ToList();
            return new KetQuaDoiCua(true, "Cửa đã về kiểu chung của nhà.");
        }

        private static KetQuaDoiCua GhiKieu(CongTrinh ct, List<CuaDinhVi> ds, DoiKieuCua d, string dau)
        {
            static string Khoa(ThongBao t) => t.DuongDan + "|" + t.NoiDung;
            var kqCu = DungMoHinh.Dung(ct); var baoCu = new HashSet<string>(kqCu.ThongBao.Select(Khoa));
            var ktCu = ct.KienTruc; var kt = ct.KienTruc ??= new KienTruc();
            var traLai = new List<Action> { () => ct.KienTruc = ktCu };
            var kieuCu = kt.KieuCua; traLai.Add(() => kt.KieuCua = kieuCu);
            var c = ds[0];
            foreach (var x in ds)
            {
                if (x.Khoa != "")
                {
                    var cu = kt.KieuCua.FirstOrDefault(k => k.Cua == x.Khoa);
                    kt.KieuCua = kt.KieuCua.Where(k => k != cu).Append(new KieuCuaKhaiBao
                    {
                        Cua = x.Khoa, SoCanh = d.SoCanh ?? cu?.SoCanh, ChatLieu = d.ChatLieu ?? cu?.ChatLieu, HuongMo = d.HuongMo ?? cu?.HuongMo, BanLe = d.BanLe ?? cu?.BanLe,
                        Rong = d.Rong ?? cu?.Rong, Cao = d.Cao ?? cu?.Cao,
                    }).ToList();
                }
                else if (ChiSoKhaiBao(x) is int kb && kt.Cua.ElementAtOrDefault(kb) is { } k)
                {
                    var (sc, cl, hm, bl) = (k.SoCanh, k.ChatLieu, k.HuongMo, k.BanLe);
                    (k.SoCanh, k.ChatLieu, k.HuongMo, k.BanLe) = (d.SoCanh ?? sc, d.ChatLieu ?? cl, d.HuongMo ?? hm, d.BanLe ?? bl);
                    var (rc, hc) = (k.Rong, k.Cao); (k.Rong, k.Cao) = (d.Rong ?? rc, d.Cao ?? hc);
                    traLai.Add(() => (k.Rong, k.Cao) = (rc, hc));
                    traLai.Add(() => (k.SoCanh, k.ChatLieu, k.HuongMo, k.BanLe) = (sc, cl, hm, bl));
                }
                else if (ChiSoSuaTay(x) is int st && kt.SuaTay?.Cua.ElementAtOrDefault(st)?.Moi is { } s)
                {
                    var (sc, cl, hm, bl) = (s.SoCanh, s.ChatLieu, s.HuongMo, s.BanLe);
                    (s.SoCanh, s.ChatLieu, s.HuongMo, s.BanLe) = (d.SoCanh ?? sc, d.ChatLieu ?? cl, d.HuongMo ?? hm, d.BanLe ?? bl);
                    var (rc, hc) = (s.Rong, s.Cao); (s.Rong, s.Cao) = (d.Rong ?? rc, d.Cao ?? hc);
                    traLai.Add(() => (s.Rong, s.Cao) = (rc, hc));
                    traLai.Add(() => (s.SoCanh, s.ChatLieu, s.HuongMo, s.BanLe) = (sc, cl, hm, bl));
                }
                else { traLai.ForEach(a => a()); return new KetQuaDoiCua(false, "Cửa này không đổi kiểu được."); }
            }
            var kq = DungMoHinh.Dung(ct);
            CuaDinhVi? Tim(MoHinhDaDung? mh, CuaDinhVi c0) => mh?.KienTruc.Cua.FirstOrDefault(x => c0.Khoa != "" ? x.Khoa == c0.Khoa : x.Nguon == c0.Nguon);
            var moi = Tim(kq.MoHinh, c);
            if (!kq.ThanhCong || moi == null)
            {
                string lyDo = kq.ThongBao.FirstOrDefault(t => t.MucDo == MucDo.Loi)?.NoiDung ?? "chỗ này không đặt được cửa";
                traLai.ForEach(a => a());
                return new KetQuaDoiCua(false, $"Không đổi được kiểu cửa: {lyDo.TrimEnd('.')}. Cửa giữ như cũ.");
            }
            var them = new List<string>();
            if (d.Rong != null || d.Cao != null)
            {
                foreach (var x in ds)
                    if (LyDoKhongLot(x, Tim(kqCu.MoHinh, x) ?? x, Tim(kq.MoHinh, x)) is string lyDo)
                    {
                        traLai.ForEach(a => a());
                        return new KetQuaDoiCua(false, $"Không đổi được kích thước cửa{(ds.Count > 1 ? $" {x.Ma} ({x.ViTri})" : "")}: {lyDo}. {(ds.Count > 1 ? "Các cửa" : "Cửa")} giữ như cũ.");
                    }
                double dich = (moi.Tam - c.Tam).DoDai;
                if (dich > 1 && ds.Count == 1) them.Add($"Tim cửa dịch {dich:0} mm cho vừa chỗ.");
                static int CuaSo(MoHinhDaDung? x) => x?.KienTruc.Cua.Count(q => q.Loai is LoaiCua.CuaSo or LoaiCua.Louver) ?? 0;
                if (CuaSo(kqCu.MoHinh) - CuaSo(kq.MoHinh) is var bot and > 0) them.Add($"Chỗ này không còn đủ rộng cho cửa sổ nên bớt {bot} cửa sổ.");
            }

            // Các câu báo gắn với đúng cửa này trong một lần dựng: vướng cột, vượt trục, chồng cửa khác.
            string? LyDoKhongLot(CuaDinhVi x, CuaDinhVi cu, CuaDinhVi? n)
            {
                if (n == null || (n.Tam - x.Tam).DoDai > 3000) return "chỗ này không đủ rộng";
                if (d.Rong is double r && Math.Abs(n.Rong - r) > 1 || d.Cao is double h && Math.Abs(n.Cao - h) > 1) return $"chỗ này chỉ lọt tối đa rộng {n.Rong:0} cao {n.Cao:0}";
                static bool Vuong(KetQuaDung k, CuaDinhVi q, string loai) => k.ThongBao.Any(t => t.MucDo == MucDo.CanhBao && t.NoiDung.Contains(loai) && t.NoiDung.Contains($"ửa {q.Ma} ({q.ViTri})"));
                foreach (var (loai, noi) in new[] { ("trùng cột", "vướng cột"), ("chồng lên cửa", "chồng lên cửa hoặc cửa sổ bên cạnh"), ("vượt bước cột", "cửa rộng hơn khoảng giữa hai trục"), ("vượt ra ngoài đoạn tường", "cửa rộng hơn đoạn tường"), ("cao hơn đỉnh cột", "cửa cao hơn đỉnh cột") })
                    if (Vuong(kq, n, loai) && !Vuong(kqCu, cu, loai)) return noi;
                return null;
            }
            var chuY = kq.ThongBao.Where(t => t.MucDo != MucDo.Loi && !baoCu.Contains(Khoa(t)) && (t.DuongDan.StartsWith("kienTruc.kieuCua", StringComparison.Ordinal) || t.DuongDan == moi.Nguon)).Select(t => t.NoiDung).Distinct().ToList();
            chuY.InsertRange(0, them);
            return new KetQuaDoiCua(true, $"{dau}{MoTaKieu(moi)}." + (chuY.Count > 0 ? " Lưu ý: " + string.Join(" ", chuY) : ""), chuY.Count > 0);
        }
    }
}
