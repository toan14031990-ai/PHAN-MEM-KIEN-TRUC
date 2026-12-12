using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Danh mục bộ bản vẽ kết cấu (KC-01…): tên tệp, hàm dựng tờ. Số tờ, ký hiệu và tham chiếu chéo tính một lần ở đây.</summary>
    public static class BoBanVeKetCau
    {
        public sealed record MucTo(string Duoi, string Ten, Func<ToBanVe> Tao);

        public static List<MucTo> Lap(MoHinhDaDung m, ChuanBanVe chuan, TuyChonMatBang tuyChon)
        {
            var kc = m.KetCau;
            string tienTo = string.IsNullOrWhiteSpace(m.CongTrinh.ThongTin.MaHoSo) ? "" : m.CongTrinh.ThongTin.MaHoSo + "-";
            var ds = new List<(string Duoi, string Ten, Func<TuyChonMatBang, Dictionary<string, string>, ToBanVe> Tao)>
            {
                ("KC-MB-MONG", MatBangMongKc.TenBanVe, (tc, _) => new MatBangMongKc(m, chuan, tc).Tao()),
                ("KC-KHUNG-NGANG", SoDoKhungNgang.TenBanVe, (tc, kh) => new SoDoKhungNgang(m, chuan, tc, kh.TryGetValue("KC-CT-LIEN-KET", out var t) ? t : "--").Tao()),
            };
            var kyHieu = new Dictionary<string, string>();
            for (int i = 0; i < ds.Count; i++) kyHieu[ds[i].Duoi] = $"{tienTo}KC-{i + 1:00}";
            return ds.Select((d, i) => new MucTo(d.Duoi, d.Ten, () => d.Tao(new TuyChonMatBang
            {
                KhoGiay = tuyChon.KhoGiay, TyLe = tuyChon.TyLe, Ngay = tuyChon.Ngay, SoTo = $"{i + 1:00}/{ds.Count:00}", KyHieu = kyHieu[d.Duoi],
            }, kyHieu))).ToList();
        }
    }
}
