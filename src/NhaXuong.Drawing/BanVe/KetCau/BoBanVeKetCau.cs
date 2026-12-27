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
        /// <summary>Một tờ KC. <c>TyLeGhi</c>: tỷ lệ ghi khung tên/danh mục – null = theo tỷ lệ tờ, "NHƯ HÌNH" (nhiều hình), "—" (chỉ bảng).</summary>
        public sealed record MucTo(string Duoi, string Ten, Func<ToBanVe> Tao, string? TyLeGhi = null);

        private static string? TyLeGhi(string duoi) => duoi switch
        {
            "KC-MB-MONG" or "KC-MB-COT" or "KC-MB-MAI" or "KC-MB-SAN" => null,
            "KC-THONG-KE" => "—",
            _ => "NHƯ HÌNH",
        };

        private static string CT(Dictionary<string, string> kh) => kh.TryGetValue("KC-CT-LIEN-KET", out var t) ? t : "--";

        /// <param name="kyHieuTo">Ký hiệu tờ theo mã tờ (KC-CT-LIEN-KET…) khi bộ KC nằm trong bộ hồ sơ có bìa / danh mục (số tờ do bộ xếp quyết định);
        /// null = đánh số KC-01… liên tục như lệnh ketcau.</param>
        public static List<MucTo> Lap(MoHinhDaDung m, ChuanBanVe chuan, TuyChonMatBang tuyChon, Func<string, string>? kyHieuTo = null)
        {
            var kc = m.KetCau;
            string tienTo = string.IsNullOrWhiteSpace(m.CongTrinh.ThongTin.MaHoSo) ? "" : m.CongTrinh.ThongTin.MaHoSo + "-";
            var ds = new List<(string Duoi, string Ten, Func<TuyChonMatBang, Dictionary<string, string>, ToBanVe> Tao)>
            {
                ("KC-MB-MONG", MatBangMongKc.TenBanVe, (tc, _) => new MatBangMongKc(m, chuan, tc).Tao()),
                ("KC-CT-MONG", ChiTietMongKc.TenBanVe, (tc, _) => new ChiTietMongKc(m, chuan, tc).Tao()),
                ("KC-MB-COT", MatBangCotKc.TenBanVe, (tc, kh) => new MatBangCotKc(m, chuan, tc, CT(kh)).Tao()),
                ("KC-KHUNG-NGANG", SoDoKhungNgang.TenBanVe, (tc, kh) => new SoDoKhungNgang(m, chuan, tc, CT(kh), kh.TryGetValue("KC-CT-NOC-GIO", out var ng) ? ng : "").Tao()),
            };
            if (ChiTietCoMongKc.CanLap(kc)) ds.Insert(2, ("KC-CT-CO-MONG", ChiTietCoMongKc.TenBanVe, (tc, _) => new ChiTietCoMongKc(m, chuan, tc).Tao()));
            int soToTk = KhungTrienKhaiKc.SoTo(kc);
            for (int j = 0; j < soToTk; j++)
            {
                int nhip = j;
                ds.Add(($"KC-KHUNG-TK-{j + 1}", KhungTrienKhaiKc.TenBanVe, (tc, kh) => new KhungTrienKhaiKc(m, chuan, tc, nhip, CT(kh)).Tao()));
            }
            int soCk = ChiTietCauKienKc.SoTo(m);
            for (int j = 0; j < soCk; j++)
            {
                int so = j;
                ds.Add(($"KC-CK-{j + 1}", ChiTietCauKienKc.TenBanVe, (tc, kh) => new ChiTietCauKienKc(m, chuan, tc, so, kh.TryGetValue("KC-KHUNG-TK-1", out var t) ? t : "--").Tao()));
            }
            ds.AddRange(new List<(string Duoi, string Ten, Func<TuyChonMatBang, Dictionary<string, string>, ToBanVe> Tao)>
            {
                ("KC-MB-MAI", MatBangMaiKc.TenBanVe, (tc, kh) => new MatBangMaiKc(m, chuan, tc, CT(kh)).Tao()),
                ("KC-GIANG-COT", HeGiangCotKc.TenBanVe, (tc, _) => new HeGiangCotKc(m, chuan, tc).Tao()),
                ("KC-CT-LIEN-KET", ChiTietLienKetKc.TenBanVe, (tc, _) => new ChiTietLienKetKc(m, chuan, tc).Tao()),
            });
            int soToGiang = HeGiangCotKc.SoTo(m, chuan);
            for (int j = 1; j < soToGiang; j++)
            {
                int so = j;
                ds.Insert(ds.FindIndex(d => d.Duoi == "KC-CT-LIEN-KET"), ($"KC-GIANG-COT-{j + 1}", HeGiangCotKc.TenBanVe, (tc, _) => new HeGiangCotKc(m, chuan, tc, so).Tao()));
            }
            if (ChiTietXaGoKc.CanLap(kc)) ds.Add(("KC-CT-XA-GO", ChiTietXaGoKc.TenBanVe, (tc, _) => new ChiTietXaGoKc(m, chuan, tc).Tao()));
            if (ChiTietNocGioKc.CanLap(kc)) ds.Add(("KC-CT-NOC-GIO", ChiTietNocGioKc.TenBanVe, (tc, kh) => new ChiTietNocGioKc(m, chuan, tc, CT(kh)).Tao()));
            if (MatBangSanKc.CanLap(kc)) ds.Insert(ds.FindIndex(d => d.Duoi == "KC-MB-MAI"), ("KC-MB-SAN", MatBangSanKc.TenBanVe, (tc, _) => new MatBangSanKc(m, chuan, tc).Tao()));
            if (ThepBtctKc.CanLap(kc)) ds.Add(("KC-THEP-BTCT", ThepBtctKc.TenBanVe, (tc, _) => new ThepBtctKc(m, chuan, tc).Tao()));
            if (ThepCotKc.CanLap(kc)) ds.Add(("KC-THEP-COT", ThepCotKc.TenBanVe, (tc, _) => new ThepCotKc(m, chuan, tc).Tao()));
            if (ThepSanKc.CoSanTang(kc)) ds.Add(("KC-THEP-SAN", ThepSanKc.Ten(kc, false), (tc, _) => new ThepSanKc(m, chuan, tc, false).Tao()));
            if (ThepSanKc.CoVanPhong(kc)) ds.Add(("KC-THEP-SAN-VP", ThepSanKc.Ten(kc, true), (tc, _) => new ThepSanKc(m, chuan, tc, true).Tao()));
            if (ThepThangTo.CanLap(kc)) ds.Add(("KC-THEP-THANG", ThepThangTo.TenBanVe, (tc, _) => new ThepThangTo(m, chuan, tc).Tao()));
            if (LanhToTo.CanLap(kc)) ds.Add(("KC-CT-LANH-TO", LanhToTo.TenBanVe, (tc, _) => new LanhToTo(m, chuan, tc).Tao()));
            if (QuyDinhThepKc.CanLap(kc)) ds.Add(("KC-QUY-DINH-THEP", QuyDinhThepKc.TenBanVe, (tc, _) => new QuyDinhThepKc(m, chuan, tc).Tao()));
            foreach (int phan in ThongKeKc.CacPhan(kc))
                ds.Add((phan <= 1 ? "KC-THONG-KE" : $"KC-THONG-KE-{phan}", phan == 0 ? ThongKeKc.TenBanVe : phan == 1 ? ThongKeKc.TenThepHinh : ThongKeKc.TenCotThep, (tc, _) => new ThongKeKc(m, chuan, tc, phan).Tao()));
            var kyHieu = new Dictionary<string, string>();
            for (int i = 0; i < ds.Count; i++) kyHieu[ds[i].Duoi] = kyHieuTo?.Invoke(ds[i].Duoi) ?? $"{tienTo}KC-{i + 1:00}";
            return ds.Select((d, i) => new MucTo(d.Duoi, d.Ten, () => d.Tao(new TuyChonMatBang
            {
                KhoGiay = tuyChon.KhoGiay, TyLe = tuyChon.TyLe, Ngay = tuyChon.Ngay, SoTo = $"{i + 1:00}/{ds.Count:00}", KyHieu = kyHieu[d.Duoi],
            }, kyHieu), TyLeGhi(d.Duoi))).ToList();
        }
    }
}
