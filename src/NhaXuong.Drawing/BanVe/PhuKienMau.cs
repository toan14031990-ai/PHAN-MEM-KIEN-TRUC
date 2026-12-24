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
            foreach (var cua in m.KienTruc.Cua.Where(x => x.LaCuaXe && x.Tang == 1 && x.Tuong?.Loai == LoaiTuong.BaoChe))
                kq.Add(new CanopyDinhVi(cua.Tam, cua.Rong + 2 * md.CanopyVuotCua, cua.PhapTuyenTrong * -1, cua.CaoDoBau + cua.Cao + md.CanopyCachCua));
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
            foreach (bool dau in new[] { true, false })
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
