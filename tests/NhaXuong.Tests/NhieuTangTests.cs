using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.RaSoat;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BanVe.KetCau;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.Core.MoHinh3D;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Xưởng nhiều tầng: sàn tầng, dốc xe lên cao (QCVN 13:2018), buồng thang thoát nạn (QCVN 06:2022) và các đầu ra đi kèm.</summary>
    public class NhieuTangTests
    {
        private const string Mau = "mau4_thep_3tang_70x180.json";

        private static CongTrinh Doc() => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, Mau)).CongTrinh!;

        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Where(t => t.MucDo == MucDo.Loi)));
            return kq.MoHinh!;
        }

        private static MoHinhDaDung? _m;
        private static MoHinhDaDung M => _m ??= Dung(Doc());

        [Fact]
        public void BoTri_SanTang_DocXe_BuongThang_TheoQuyChuan()
        {
            var nt = M.KienTruc.NhieuTang!;
            Assert.Equal(3, nt.SoTang);
            Assert.Equal(new[] { 6000.0, 12000.0 }, nt.San.OrderBy(s => s.Tang).Select(s => s.Z));

            // Dốc xe: lên tới sàn tầng 3, mỗi đoạn dốc ≤ 15 %, làn ≥ 3,5 m, có sân đỗ ở cả tầng 2 và 3.
            var d = nt.DocXe!;
            Assert.All(d.Doan.Where(s => !s.LaSan), s => Assert.True(s.DoDoc <= QuyTacNhieuTang.DoDocToiDa + 1e-6, $"dốc {s.DoDoc:0.0} %"));
            Assert.True(d.RongLanXe >= QuyTacNhieuTang.RongLanXeToiThieu);
            Assert.Equal(new[] { 2, 3 }, d.Doan.Where(s => s.LaSan).Select(s => s.TangSan).OrderBy(t => t));
            Assert.Equal(12000, d.Doan.Max(s => Math.Max(s.Z0, s.Z1)), 0);
            Assert.All(d.KiemTra, k => Assert.True(k.Dat, k.NoiDung));

            // Cửa cuốn xe ở sân đỗ tầng 2 và 3; không buồng thang nào chắn sau cửa xe.
            var cuaXe = M.KienTruc.Cua.Where(c => c.Loai == LoaiCua.CuaCuon && c.Tang >= 2).ToList();
            Assert.Equal(new[] { 2, 3 }, cuaXe.Select(c => c.Tang).Distinct().OrderBy(t => t));
            foreach (var s in d.Doan.Where(s => s.LaSan))
                Assert.DoesNotContain(nt.Buong, b => b.X0 < Math.Max(s.X0, s.X1) && b.X1 > Math.Min(s.X0, s.X1) && Math.Min(Math.Abs(b.Y0 - d.YTrong), Math.Abs(b.Y1 - d.YTrong)) < 3000);

            // ≥ 2 buồng thang, mỗi tầng trên đo khoảng cách thoát nạn ≤ giới hạn; sàn có lỗ buồng thang.
            Assert.True(nt.Buong.Count(b => !b.LaThangMay) >= 2);
            Assert.All(nt.KhoangCachThoatNan, k => Assert.True(k.DoDuoc <= nt.KhoangCachGioiHan + 1e-6, $"tầng {k.Tang}: {k.DoDuoc:0.0} m"));
            Assert.All(nt.San, s => Assert.Contains(s.Lo, l => l.Ten.StartsWith("buồng thang")));
            Assert.Contains(M.KienTruc.CauThang, c => c.Ma == "TN1" && c.ZDinh >= 12000 - 1);
        }

        [Fact]
        public void KetCau_DamSan_OSan_CotDocXe()
        {
            var kc = M.KetCau;
            Assert.True(kc.NhieuTang);
            Assert.Equal(2, kc.SanXuong.Count);
            Assert.NotEmpty(kc.DamSanChinh);
            Assert.NotEmpty(kc.DamSanPhu);
            Assert.Equal(new[] { 2, 3 }, kc.OSanXuong.Select(o => o.Tang).Distinct().OrderBy(t => t));
            Assert.NotEmpty(kc.CotDocXe);
            Assert.NotEmpty(kc.DamDocXe);
        }

        [Fact]
        public void BanVe_MatBangTangTren_VaMatBangKetCauSan()
        {
            var c = ChuanBanVe.MacDinh();
            var to = new MatBangKienTruc(M, c, new TuyChonMatBang { Ngay = "01/01/2027" }) { TangXuong = 2 }.Tao();
            Assert.Contains("TẦNG 2", to.Ten);
            Assert.Contains(to.ThucThe.OfType<Chu>(), t => t.NoiDung.Contains("SÂN ĐỖ TẦNG 2"));
            Assert.Empty(KiemTraBanVe.KiemTra(to, c).Where(l => l.Contains("tràn")));

            var ds = BoBanVeKetCau.Lap(M, c, new TuyChonMatBang { Ngay = "01/01/2027" });
            var san = ds.Single(d => d.Duoi == "KC-MB-SAN");
            Assert.True(ds.FindIndex(d => d.Duoi == "KC-MB-SAN") < ds.FindIndex(d => d.Duoi == "KC-MB-MAI"));
            var toSan = san.Tao();
            var loi = KiemTraBanVe.KiemTra(toSan, c);
            Assert.True(loi.Count == 0, string.Join("\n", loi));
        }

        [Fact]
        public void MoHinh3D_CoSanTang_BanDoc_DamSan()
        {
            var m3 = DungMoHinh3D.Dung(M);
            Assert.Equal(2, m3.TheoNhom(NhomPhanTu.SanXuong).Count());
            Assert.NotEmpty(m3.TheoNhom(NhomPhanTu.BanDocXe));
            Assert.NotEmpty(m3.TheoNhom(NhomPhanTu.DamSanXuong));
            Assert.NotEmpty(m3.TheoNhom(NhomPhanTu.CotDocXe));
        }

        [Fact]
        public void RaSoat_TangTren_CoTn01VaTn06()
        {
            var kq = RaSoatTieuChuan.Chay(M);
            // Nhà bậc IV, 3 tầng, sàn lớn hơn 1400 m²: chỉ vượt diện tích khoang cháy (Bảng H.9), thoát nạn đạt.
            Assert.All(kq.Loi, x => Assert.Equal("PC-01", x.Ma)); Assert.NotEmpty(kq.Loi);
            foreach (var t in new[] { "Tầng 2", "Tầng 3" })
            {
                Assert.Contains(kq.Muc, x => x.Ma == "TN-01" && x.Tang == t && x.KetLuan == KetLuan.Dat);
                Assert.Contains(kq.Muc, x => x.Ma == "TN-06" && x.Tang == t && x.KetLuan == KetLuan.Dat);
            }
        }

        [Fact]
        public void MoTa_XuongBaTang_CoDocXe()
        {
            var kq = DocMoTa.Doc("xưởng 3 tầng 72x120m nhịp 24 bước 7.5 cao 19m cao tầng 6m tải sàn 5 có dốc xe");
            Assert.Equal(3, kq.ThongSo.SoTangXuong);
            Assert.Equal(6000, kq.ThongSo.ChieuCaoTangXuong);
            Assert.Equal(5, kq.ThongSo.HoatTaiSan);
            Assert.True(kq.ThongSo.DocXe);
            var ct = DungTuThongSo.Dung(kq.ThongSo).CongTrinh;
            Assert.Equal(3, ct.KhoiNha.NhieuTang!.SoTang);
            Assert.Equal(6000, ct.KhoiNha.NhieuTang.CaoTang(1));
            var m = Dung(ct);
            Assert.NotNull(m.KienTruc.NhieuTang!.DocXe);

            Assert.Null(DocMoTa.Doc("xưởng 48x96m nhịp 24 bước 8 cao 9m").ThongSo.SoTangXuong);
            Assert.False(DocMoTa.Doc("xưởng 2 tầng 48x96m nhịp 24 bước 8 cao 12m không dốc xe").ThongSo.DocXe);
        }

        [Fact]
        public void DocXe_MacDinhKhongCo_KhongQuaDaiThiBoVaCanhBao()
        {
            var ct = Doc();
            ct.KhoiNha.NhieuTang!.LoiLenCao = null;
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong);
            Assert.Null(kq.MoHinh!.KienTruc.NhieuTang!.DocXe);
            ct.KhoiNha.NhieuTang!.LoiLenCao = new LoiLenCaoKhaiBao { DocXe = true, DaiSanTang = 400000 };
            kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Where(t => t.MucDo == MucDo.Loi)));
            Assert.Null(kq.MoHinh!.KienTruc.NhieuTang!.DocXe);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.NoiDung.Contains("BỎ dốc xe"));
        }

        [Theory]
        [InlineData(7000)]
        [InlineData(9500)]
        [InlineData(12000)]
        public void ThangThoatNan_TangCao_TuChiaVe_MoiVeKhongQua16Bac(double cao)
        {
            var ct = Doc();
            ct.KhoiNha.NhieuTang!.SoTang = 2;
            ct.KhoiNha.NhieuTang.ChieuCaoTang = new() { cao };
            ct.KhoiNha.CaoDoDinhCot = cao + 7000;
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Where(t => t.MucDo == MucDo.Loi)));
            var ds = kq.MoHinh!.KienTruc.CauThang.Where(c => c.Ma.StartsWith("TN")).ToList();
            Assert.NotEmpty(ds);
            Assert.All(ds, c => Assert.All(c.Ve, v => Assert.InRange(v.SoBac, 2, 16)));
            Assert.All(ds, c => Assert.Equal(c.SoBac, c.Ve.Sum(v => v.SoBac)));
        }

        [Fact]
        public void DocXeQuaDai_TuTangDoDoc_CoCanhBao()
        {
            var ct = Doc();
            ct.KhoiNha.NhieuTang!.LoiLenCao = new LoiLenCaoKhaiBao { DocXe = true, DaiSanTang = 40000 };
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Where(t => t.MucDo == MucDo.Loi)));
            var d = kq.MoHinh!.KienTruc.NhieuTang!.DocXe!;
            Assert.True(d.DoDoc > QuyTacNhieuTang.DoDoc && d.DoDoc <= QuyTacNhieuTang.DoDocToiDa + 1e-6, $"{d.DoDoc}");
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.NoiDung.Contains("dốc"));
        }
            [Fact]
        public void KetCau_TrienKhaiKhung_CoDamSanVaLienKet_TenToKhongTran()
        {
            var m = M;
            var hh = new HinhHocKhungKc(m);
            Assert.NotEmpty(hh.DamSans);
            var ds = BoBanVeKetCau.Lap(m, ChuanBanVe.MacDinh(), new TuyChonMatBang { Ngay = "01/01/2027" });
            Assert.Contains(ds, d => d.Duoi == "KC-MB-SAN");
            // Mặt đứng triển khai: dầm sàn có tên đoạn, bản bích + bu lông liên kết dầm – cột, dòng bu lông dầm sàn trong bảng
            foreach (var muc in ds.Where(d => d.Duoi.StartsWith("KC-KHUNG-TK-")))
            {
                var to = muc.Tao();
                var chu = to.ThucThe.OfType<Chu>().Select(x => x.NoiDung).ToList();
                Assert.Contains(chu, x => x.StartsWith("DS2-"));
                Assert.Contains(chu, x => x.StartsWith("Dầm sàn tầng 2 – cột"));
                Assert.Contains(chu, x => x.StartsWith("MẶT BÍCH B4"));
            }
            // Mỗi đoạn dầm sàn có tờ chi tiết; cột có lỗ liên kết dầm sàn trên cánh; tên tờ gọn
            var ck = hh.DanhSachCauKien();
            Assert.Contains(ck, x => x.Loai == "DẦM SÀN");
            var maDam = hh.DamSans.SelectMany(hh.DoanDam).Select(d => d.Ma).ToHashSet();
            Assert.Subset(ck.SelectMany(x => x.Ma).ToHashSet(), maDam);
            foreach (var c in ck.Where(x => x.Cot != null))
                Assert.True(c.Tam.Where(t => t.Ma is "1" or "2").Sum(t => t.SoLo) > 2 * 14, $"{c.Ma[0]}: thiếu lỗ liên kết dầm sàn");
            foreach (var muc in ds.Where(d => d.Duoi.StartsWith("KC-CK-")))
            {
                var to = muc.Tao();
                Assert.True(to.Ten.Length <= 48, $"{muc.Duoi}: tên tờ quá dài {to.Ten}");
                Assert.DoesNotContain(to.ThucThe.OfType<Chu>(), x => x.NoiDung.StartsWith("BẢNG CHI TIẾT") && x.NoiDung.Length > 48);
            }
        }
            /// <summary>Xưởng 3 tầng 90 × 150 m, cột cao 19 m, 6 nhịp: hồ sơ KC (khổ hồ sơ có dải khung tên) không hình nào tràn sang bảng,
        /// tờ chi tiết cột vẫn vừa (mặt đứng cột cắt ngắn từng đoạn giữa các tầng).</summary>
        [Theory]
        [InlineData(DangMai.NhieuNhipMangXoiGiua)]
        [InlineData(DangMai.HaiMaiDoc)] // một nóc: mỗi hàng cột cao một khác, tờ hệ giằng cột tách làm hai
        public void HoSoKetCau_90x150_TuKiemTraSach(DangMai dang)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau5_thep_3tang_90x150.json")).CongTrinh!;
            ((ct.KienTruc ??= new KienTruc()).Mai ??= new MaiKhaiBaoKt()).Dang = dang;
            var m = Dung(ct);
            var c = ChuanBanVe.MacDinh();
            var xep = new NhaXuong.Drawing.HoSo.XepHoSo(m, c, NhaXuong.Drawing.CauHinh.CauHinhHoSo.MacDinhKetCau(), null, "01/01/2027", ketCau: true);
            var bo = xep.Tao();
            var loi = NhaXuong.Drawing.BoCuc.KiemTraHoSo.KiemTra(bo, c, xep.VungDung, xep.OKhungTen);
            Assert.True(loi.Count == 0, string.Join("\n", loi.Take(10)));
            foreach (var muc in BoBanVeKetCau.Lap(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }).Where(d => d.Duoi.StartsWith("KC-CK-")))
                Assert.Empty(muc.Tao().GhiChuBoCuc);
        }

        [Fact]
        public void ThongKeBuLong_90x150_DuMoiLienKet_KhopBuLongNeo()
        {
            var m = Dung(DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau5_thep_3tang_90x150.json")).CongTrinh!);
            var ds = new NhaXuong.Drawing.BanVe.KetCau.HinhHocKhungKc(m).ThongKeBuLong();
            foreach (var hm in new[] { "Cột – kèo", "Đỉnh nóc", "Dầm sàn chính – cột", "Xà gồ mái", "Xà gồ tường", "Giằng cột", "Thanh chống", "Dầm phụ sàn", "Bu lông neo" })
                Assert.Contains(ds, d => d.HangMuc.StartsWith(hm) && d.SoLuong > 0);
            // Bu lông neo khớp bảng thép hình (cùng loại móng, cùng số lượng)
            int neoTh = m.KetCau.ThongKeThepHinh.Where(d => d.CauKien.StartsWith("Bu lông neo")).Sum(d => d.SoLuong);
            Assert.Equal(neoTh, ds.Where(d => d.HangMuc.StartsWith("Bu lông neo")).Sum(d => d.SoLuong));
        }
    }
}
