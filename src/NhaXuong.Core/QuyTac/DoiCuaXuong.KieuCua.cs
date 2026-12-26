using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Chỗ đổi trên một cửa đi; ô trống là giữ nguyên.</summary>
    public sealed record DoiKieuCua(SoCanhCua? SoCanh = null, ChatLieuCua? ChatLieu = null, HuongMoCua? HuongMo = null, BanLeCua? BanLe = null);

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

        /// <summary>Cửa đang mang kiểu người dùng chọn riêng (chỉ với cửa tự bố trí).</summary>
        public static bool CoKieuRieng(CongTrinh ct, CuaDinhVi c) => c.Khoa != "" && ct.KienTruc?.KieuCua.Any(k => k.Cua == c.Khoa) == true;

        /// <summary>Câu tóm tắt kiểu cửa, ví dụ "Cửa C2, 1 cánh: cửa thép sơn tĩnh điện thoát hiểm, tay đẩy, mở ra ngoài".</summary>
        public static string MoTaKieu(CuaDinhVi c)
        {
            string vl = c.VatLieu == "" ? "" : ": " + char.ToLowerInvariant(c.VatLieu[0]) + c.VatLieu.Substring(1);
            return $"Cửa {c.Ma}, {(c.HaiCanh ? "2 cánh" : "1 cánh")}{vl}";
        }

        /// <summary>Các cửa tự bố trí cùng công dụng (cửa thoát của xưởng, cửa buồng thang, cửa phòng, cửa WC…), kể cả cửa này.</summary>
        public static List<CuaDinhVi> CungNhom(MoHinhDaDung m, CuaDinhVi c)
        {
            static string Nhom(CuaDinhVi x) => x.SoThuTu != null ? "thoat" : x.GanBuongThang ? x.Nguon : x.LaLoiVao ? "loiVao" : x.Nguon.Split(new[] { " (" }, StringSplitOptions.None)[0];
            return c.Khoa == "" ? new List<CuaDinhVi> { c } : m.KienTruc.Cua.Where(x => x.Khoa != "" && Nhom(x) == Nhom(c)).ToList();
        }

        public static KetQuaDoiCua DoiKieu(CongTrinh ct, MoHinhDaDung m, CuaDinhVi c, DoiKieuCua d) => GhiKieu(ct, new List<CuaDinhVi> { c }, d, "");

        /// <summary>Chép số cánh, vật liệu, chiều mở của cửa này cho mọi cửa cùng nhóm. Bên bản lề tuỳ chỗ từng cửa nên không chép.</summary>
        public static KetQuaDoiCua ChepKieuCaNhom(CongTrinh ct, MoHinhDaDung m, CuaDinhVi c)
        {
            var ds = CungNhom(m, c);
            return GhiKieu(ct, ds, new DoiKieuCua(c.HaiCanh ? SoCanhCua.HaiCanh : SoCanhCua.MotCanh, c.ChatLieu, c.HuongMo), $"Đã áp cho {ds.Count} cửa. ");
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
            var baoCu = new HashSet<string>(DungMoHinh.Dung(ct).ThongBao.Select(Khoa));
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
                    }).ToList();
                }
                else if (ChiSoKhaiBao(x) is int kb && kt.Cua.ElementAtOrDefault(kb) is { } k)
                {
                    var (sc, cl, hm, bl) = (k.SoCanh, k.ChatLieu, k.HuongMo, k.BanLe);
                    (k.SoCanh, k.ChatLieu, k.HuongMo, k.BanLe) = (d.SoCanh ?? sc, d.ChatLieu ?? cl, d.HuongMo ?? hm, d.BanLe ?? bl);
                    traLai.Add(() => (k.SoCanh, k.ChatLieu, k.HuongMo, k.BanLe) = (sc, cl, hm, bl));
                }
                else if (ChiSoSuaTay(x) is int st && kt.SuaTay?.Cua.ElementAtOrDefault(st)?.Moi is { } s)
                {
                    var (sc, cl, hm, bl) = (s.SoCanh, s.ChatLieu, s.HuongMo, s.BanLe);
                    (s.SoCanh, s.ChatLieu, s.HuongMo, s.BanLe) = (d.SoCanh ?? sc, d.ChatLieu ?? cl, d.HuongMo ?? hm, d.BanLe ?? bl);
                    traLai.Add(() => (s.SoCanh, s.ChatLieu, s.HuongMo, s.BanLe) = (sc, cl, hm, bl));
                }
                else { traLai.ForEach(a => a()); return new KetQuaDoiCua(false, "Cửa này không đổi kiểu được."); }
            }
            var kq = DungMoHinh.Dung(ct);
            var moi = kq.MoHinh?.KienTruc.Cua.FirstOrDefault(x => c.Khoa != "" ? x.Khoa == c.Khoa : x.Nguon == c.Nguon);
            if (!kq.ThanhCong || moi == null)
            {
                string lyDo = kq.ThongBao.FirstOrDefault(t => t.MucDo == MucDo.Loi)?.NoiDung ?? "chỗ này không đặt được cửa";
                traLai.ForEach(a => a());
                return new KetQuaDoiCua(false, $"Không đổi được kiểu cửa: {lyDo.TrimEnd('.')}. Cửa giữ như cũ.");
            }
            var chuY = kq.ThongBao.Where(t => t.MucDo != MucDo.Loi && !baoCu.Contains(Khoa(t)) && (t.DuongDan.StartsWith("kienTruc.kieuCua", StringComparison.Ordinal) || t.DuongDan == moi.Nguon)).Select(t => t.NoiDung).Distinct().ToList();
            return new KetQuaDoiCua(true, $"{dau}{MoTaKieu(moi)}." + (chuY.Count > 0 ? " Lưu ý: " + string.Join(" ", chuY) : ""), chuY.Count > 0);
        }
    }
}
