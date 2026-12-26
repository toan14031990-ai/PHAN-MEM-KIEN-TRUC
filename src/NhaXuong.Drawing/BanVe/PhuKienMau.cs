using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Mái canopy trên một cửa xe: tâm trên mặt tường, chiều dài dọc tường, hướng ra ngoài nhà, cao độ đáy.</summary>
    public sealed record CanopyDinhVi(Diem2 Tam, double Dai, Diem2 PhapTuyen, double ZDay);

    /// <summary>Thang thép lên mái: hoành độ trên mặt dọc nhà, phía trục đầu hay trục cuối, cao độ đỉnh thang.</summary>
    public sealed record ThangMaiDinhVi(double X, bool PhiaDau, double ZDinh);

    /// <summary>Phụ kiện có trong bản vẽ mẫu mà mô hình chưa khai báo. Tính một chỗ để mặt bằng, mặt bằng mái, mặt đứng khớp nhau.</summary>
    public static class PhuKienMau
    {
        /// <summary>Đầu tên các block thang thép lên mái: …MB (mặt bằng mái), …DUNG_cao (nhìn thẳng), …BEN_cao (nhìn nghiêng).</summary>
        public const string KhoiThangMai = "NX_THANGMAI_";
        public const string LopThangMai = "KT-THANGSAT";

        /// <summary>Chèn thang lên mái: mỗi hướng nhìn một block, trong CAD sửa hoặc thay một lần là đổi ở mọi tờ có nó.</summary>
        internal static void ChenThangMai(ToBanVe to, string ten, Diem viTri, Action<List<ThucThe>> ve, bool latX = false, bool latY = false)
        {
            ten = KhoiThangMai + ten;
            if (!to.Khoi.ContainsKey(ten)) { var k = new KhoiVe { Ten = ten }; ve(k.ThucThe); to.Khoi[ten] = k; }
            to.Them(new ChenKhoi { Lop = LopThangMai, TenKhoi = ten, ViTri = viTri, LatX = latX, LatY = latY });
        }

        public static List<CanopyDinhVi> Canopy(MoHinhDaDung m, ChuanBanVe c)
        {
            var md = c.MatDung; var kq = new List<CanopyDinhVi>();
            if (!md.Canopy) return kq;
            var mt = MatTien.Dung(m, c);
            var loiVao = m.KienTruc.GopLoiVao();
            foreach (var cua in m.KienTruc.Cua.Where(x => x.LaCuaXe && x.Tang == 1 && x.Tuong?.Loai == LoaiTuong.BaoChe).Concat(loiVao != null ? new[] { loiVao } : Array.Empty<CuaDinhVi>()))
            {
                double z = cua.CaoDoBau + cua.Cao + md.CanopyCachCua, nua = cua.Rong / 2 + md.CanopyVuotCua, toiThieu = cua.Rong / 2 + 300;
                var ra = cua.PhapTuyenTrong * -1;
                var nen = m.KienTruc.Nen;
                if (nen.XMax > nen.XMin) nua = Math.Min(nua, ra.X != 0 ? Math.Min(cua.Tam.Y - nen.YMin, nen.YMax - cua.Tam.Y) : Math.Min(cua.Tam.X - nen.XMin, nen.XMax - cua.Tam.X)); // không thò quá góc nhà
                double S(Diem2 p) => (p - cua.Tam).Nhan(cua.Huong);
                if (mt != null && ra.Nhan(mt.Ra) > 0.9)
                {
                    // Cửa trong khung cổng: mái hiên chạy hết lòng khung; cửa ngoài khung: dừng trước chân khung.
                    double Sm(double s) => S(mt.Ra.X != 0 ? new Diem2(cua.Tam.X, s) : new Diem2(s, cua.Tam.Y));
                    // Chân chéo: xét cả hai cao độ đáy và đỉnh mái hiên.
                    var t0 = new[] { mt.Chan(-1, z), mt.Chan(-1, z + md.CanopyCao) }; var p0 = new[] { mt.Chan(1, z), mt.Chan(1, z + md.CanopyCao) };
                    double a = Sm(t0.Min(q => q.S0)), b = Sm(p0.Max(q => q.S1)), at = Sm(t0.Max(q => q.S1)), bt = Sm(p0.Min(q => q.S0));
                    if (a > b) (a, b, at, bt) = (b, a, bt, at);
                    double long_ = Math.Min(-at, bt) - 20;
                    nua = a < 0 && b > 0 ? (mt.Mau == MauMatTien.VachKinh ? Math.Min(nua, long_) : long_ + 20) : Math.Min(nua, a >= 0 ? a - 200 : -b - 200);
                }
                // Không phủ lên ô chớp, cửa sổ cùng cao độ ở hai bên.
                foreach (var q in m.KienTruc.Cua.Where(q => q != cua && !(cua.LaLoiVao && q.LaLoiVao) && q.Tuong == cua.Tuong && q.Tang == 1 && q.CaoDoBau < z + md.CanopyCao && q.CaoDoBau + q.Cao > z))
                    nua = Math.Min(nua, Math.Abs(S(q.Tam)) - q.Rong / 2 - 150);
                kq.Add(new CanopyDinhVi(cua.Tam, 2 * Math.Max(nua, toiThieu), ra, z));
            }
            return kq;
        }

        /// <summary>Đặt tại trục ngang gần 3/4 chiều dài nhà, mặt trục A trước; tránh cửa, canopy và văn phòng.</summary>
        public static ThangMaiDinhVi? ThangLenMai(MoHinhDaDung m, ChuanBanVe c)
        {
            if (!c.MatDung.ThangLenMai) return null;
            var kt = m.KienTruc; double b = m.LuoiTruc.TrucDocChinh.Last().ToaDo, dai = m.LuoiTruc.TrucNgangChinh.Last().ToaDo;
            var canopy = Canopy(m, c);
            double r = c.MatDung.ThangRong / 2 + 200;
            const double canhOng = 900; // trục có ống thoát nước: thang dời sang cạnh ống, không vẽ chồng lên nhau
            // Nhà văn phòng: thang ở mặt sau, không treo trên mặt tiền có sảnh.
            foreach (bool dau in m.CongTrinh.LaNhaVanPhong ? new[] { false, true } : new[] { true, false })
            {
                double y = dau ? 0 : b;
                if (kt.NhieuTang?.DocXe is { } dx && dx.Truc == (dau ? m.LuoiTruc.TrucDocChinh.First().Ten : m.LuoiTruc.TrucDocChinh.Last().Ten)) continue;
                bool VuongOng(double x) => kt.Mai.Ong.Any(o => !o.TrongNha && Math.Abs(o.Y - y) < 1500 && Math.Abs(o.X - x) < r + o.DuongKinh);
                foreach (var x in m.LuoiTruc.TrucNgangChinh.Select(t => t.ToaDo).Where(x => x > 1 && x < dai - 1).OrderBy(x => Math.Abs(x - 0.75 * dai)).SelectMany(x => new[] { x, x - canhOng, x + canhOng }))
                {
                    if (VuongOng(x)) continue;
                    if (kt.Cua.Any(q => q.Tuong?.Loai == LoaiTuong.BaoChe && Math.Abs(q.Tam.Y - y) < 1000 && Math.Abs(q.Tam.X - x) < q.Rong / 2 + r)) continue;
                    if (canopy.Any(q => Math.Abs(q.Tam.Y - y) < 1000 && Math.Abs(q.Tam.X - x) < q.Dai / 2 + r)) continue;
                    if (kt.VanPhong is var (x0, y0, x1, y1) && x > x0 - r && x < x1 + r && y > y0 - 2000 && y < y1 + 2000) continue;
                    return new ThangMaiDinhVi(x, dau, (kt.Mai.ChanMai?.ZDinh ?? kt.Mai.Zs(dau ? 0 : b)) + 1100);
                }
            }
            return null;
        }
    }
}
