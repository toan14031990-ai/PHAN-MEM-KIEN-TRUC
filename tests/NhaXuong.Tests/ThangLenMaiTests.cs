using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Thang thép lên mái: mặc định ở góc nhà, có trên mặt bằng mọi tầng, kéo sang tường nào thì xoay theo tường đó.</summary>
    public class ThangLenMaiTests
    {
        private static readonly ChuanBanVe C = ChuanBanVe.MacDinh();

        /// <summary>Nhà trong ảnh anh Toản gửi: 18 × 48 m, 2 tầng.</summary>
        private static CongTrinh Nha18x48() => DocGhiMoHinh.DocChuoi("""
            {"schemaVersion":"1.6","thongTin":{"ten":"Thử"},"khoiNha":{"chieuRong":18000,"chiaBuoc":{"chieuDaiTong":48000,"buocMongMuon":8000},
             "baoChe":{"mepNgoaiDenTruc":220,"tinhPhuBi":true},"caoDoDinhCot":14000,"doDocMai":10,"nhieuTang":{"soTang":2,"chieuCaoTang":[7000,7000]}}}
            """).CongTrinh!;
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct); Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }
        private static CongTrinh LuuMo(CongTrinh ct) => DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!;
        private static double CachGoc(MoHinhDaDung m, ThangMaiDinhVi t)
        {
            var n = m.KienTruc.Nen;
            return t.TheoX ? Math.Min(t.Tam.X - n.XMin, n.XMax - t.Tam.X) : Math.Min(t.Tam.Y - n.YMin, n.YMax - t.Tam.Y);
        }
        private static ChenKhoi Khoi(ToBanVe to, string ten) => to.ThucThe.OfType<ChenKhoi>().Single(k => k.TenKhoi.StartsWith(PhuKienMau.KhoiThangMai + ten));

        public static IEnumerable<object[]> TepMau() => Directory.GetFiles(TroGiup.ThuMucMau, "*.json").Select(t => new object[] { Path.GetFileName(t) });

        private static void KhongVuong(MoHinhDaDung m, ThangMaiDinhVi t)
        {
            var k = new ChoThangMai(m, C).Khung(t); double S(Diem2 p) => t.TheoX ? p.X : p.Y; double a = t.TheoX ? k.X0 : k.Y0, b = t.TheoX ? k.X1 : k.Y1;
            Assert.DoesNotContain(m.KienTruc.Cua, c => c.Tuong?.Loai == LoaiTuong.BaoChe && c.Tuong.Ngang == t.TheoX && Math.Abs((c.Tam - t.Tam).Nhan(t.Ra)) < 700 && S(c.Tam) + c.Rong / 2 > a && S(c.Tam) - c.Rong / 2 < b);
            Assert.DoesNotContain(m.KienTruc.Mai.Ong, o => !o.TrongNha && k.Chua(new Diem2(o.X, o.Y), o.DuongKinh / 2));
            Assert.DoesNotContain(PhuKienMau.Canopy(m, C), c => c.PhapTuyen.Nhan(t.Ra) > 0.9 && S(c.Tam) + c.Dai / 2 > a && S(c.Tam) - c.Dai / 2 < b);
        }

        [Theory]
        [MemberData(nameof(TepMau))]
        public void NhaMau_ThangOGoc_KhongVuong(string tep)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh; if (ct == null) return;
            var kq = DungMoHinh.Dung(ct); if (!kq.ThanhCong) return;
            var t = PhuKienMau.ThangLenMai(kq.MoHinh!, C); Assert.NotNull(t);
            KhongVuong(kq.MoHinh!, t!);
            Assert.True(CachGoc(kq.MoHinh!, t!) <= 3500, $"{tep}: cách góc {CachGoc(kq.MoHinh!, t!):0}");
        }

        [Fact]
        public void MatBangMoiTang_CoThang_CungChoVoiMatDungVaMai()
        {
            var m = Dung(Nha18x48()); var t = PhuKienMau.ThangLenMai(m, C)!;
            Assert.InRange(CachGoc(m, t), 0, 3500);
            foreach (int tang in new[] { 1, 2 })
                foreach (bool gon in new[] { false, true })
                {
                    var to = new MatBangKienTruc(m, C, new TuyChonMatBang { Gon = gon }) { TangXuong = tang }.Tao(); var k = Khoi(to, "MB_TANG");
                    Assert.Equal((t.Tam.X, t.Tam.Y, t.Goc), (k.ViTri.X, k.ViTri.Y, k.Goc));
                    Assert.Contains(to.ThucThe.OfType<Chu>(), x => x.NoiDung == "THANG LÊN MÁI");
                    if (!gon) Assert.Empty(KiemTraBanVe.KiemTra(to, C));
                }
            var mai = Khoi(new MatBangMai(m, C).Tao(), "MB");
            Assert.Equal((t.Tam.X, t.Tam.Y, t.Goc), (mai.ViTri.X, mai.ViTri.Y, mai.Goc));
        }

        /// <summary>Kéo sang từng mặt tường: thang vuông góc với tường đó, mặt đứng của đúng mặt đó thấy thang nhìn thẳng, lưu rồi mở lại vẫn còn.</summary>
        [Fact]
        public void KeoSangBonMatTuong_TuXoay_MatDungTheo()
        {
            // Mặt tiền có khung trang trí kín cả mặt thì không treo thang được, nên bỏ khung để thử đủ bốn mặt.
            static CongTrinh Nha() { var c = Nha18x48(); (c.KienTruc ??= new KienTruc()).TrangTriMatTien = false; return c; }
            var goc = Dung(Nha()); var n = goc.KienTruc.Nen; double x = (n.XMin + n.XMax) / 2, y = (n.YMin + n.YMax) / 2;
            foreach (var (ra, xoay) in new[] { (new Diem2(0, 1), 0.0), (new Diem2(0, -1), -180), (new Diem2(1, 0), -90), (new Diem2(-1, 0), 90) })
            {
                var ct = Nha(); var m = Dung(ct); var cho = new ChoThangMai(m, C); var t = cho.Tim()!; var bam = t.Tam + t.Ra * 500;
                // Rải điểm thả dọc tường, lấy chỗ trống đầu tiên cách xa góc.
                Diem2 Tha(double k) => ra.X != 0 ? new Diem2(ra.X > 0 ? n.XMax : n.XMin, n.YMin + k * (n.YMax - n.YMin)) : new Diem2(n.XMin + k * (n.XMax - n.XMin), ra.Y > 0 ? n.YMax : n.YMin);
                double k0 = Enumerable.Range(4, 33).Select(i => i / 40.0).First(k => cho.XemCho(t, bam, Tha(k)).Thang != null);
                var bong = cho.XemCho(t, bam, Tha(k0)).Thang!;
                var kq = cho.Doi(ct, t, bam, Tha(k0)); Assert.True(kq.ThanhCong, kq.ThongDiep);
                var m2 = Dung(LuuMo(ct)); var t2 = PhuKienMau.ThangLenMai(m2, C)!;
                Assert.Equal(bong, t2); Assert.Equal((ra.X, ra.Y), (t2.Ra.X, t2.Ra.Y));
                Assert.Equal(0, (xoay - t2.Goc) % 360);
                Assert.Equal(m2.KienTruc.Mai.ZDinhTuong(m2.KienTruc.Mai.Zs(Math.Max(0, Math.Min(m2.LuoiTruc.ChieuRong, t2.Tam.Y)))) + 1100, t2.ZDinh, 0);
                KhongVuong(m2, t2);
                var dung = Enumerable.Range(0, 4).Select(i => new MatDung(m2, C, null, i).Tao()).ToList();
                var thay = dung.Where(to => to.ThucThe.OfType<ChenKhoi>().Any(q => q.TenKhoi.StartsWith("NX_THANGMAI_DUNG_"))).ToList();
                Assert.Same(dung[m2.KienTruc.MatDung.FindIndex(q => q.HuongNhin.Nhan(ra) < -0.9)], Assert.Single(thay));
                Assert.All(dung, to => Assert.Empty(KiemTraBanVe.KiemTra(to, C)));
                Assert.Empty(KiemTraBanVe.KiemTra(new MatBangKienTruc(m2, C).Tao(), C));
            }
        }

        [Fact]
        public void KeoVaoCuaCuon_HoacXaTuong_GiuChoCu_NeuLyDo()
        {
            var ct = Nha18x48(); var m = Dung(ct); var cho = new ChoThangMai(m, C); var t = cho.Tim()!; string truoc = JsonTuyChon.Ghi(ct);
            var xe = m.KienTruc.Cua.First(c => c.LaCuaXe && c.Tang == 1); var ra = xe.PhapTuyenTrong * -1;
            var kq = cho.Doi(ct, t, t.Tam, xe.Tam + ra * 300);
            Assert.False(kq.ThanhCong); Assert.Contains("vướng", kq.ThongDiep);
            kq = cho.Doi(ct, t, t.Tam, new Diem2(24000, 60000));
            Assert.False(kq.ThanhCong); Assert.Contains("mặt ngoài tường", kq.ThongDiep);
            Assert.Equal(truoc, JsonTuyChon.Ghi(ct));
        }

        [Fact]
        public void RutNganNha_GianDaChonKhongCon_BaoVaVeGoc()
        {
            var ct = Nha18x48(); (ct.KienTruc ??= new KienTruc()).DoiThangMai = new DoiThangMaiKhaiBao { SangTruc = "A", SangTuTruc = "30", Cach = 1000 };
            var kq = DungMoHinh.Dung(ct); Assert.True(kq.ThanhCong);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.doiThangMai");
            Assert.Equal(PhuKienMau.ThangLenMai(Dung(Nha18x48()), C), PhuKienMau.ThangLenMai(kq.MoHinh!, C));
        }

        [Fact]
        public void KhoiLuong_ThepVaSon_KhopTinhTay()
        {
            // Thang cao 10 m, rộng 750: 32 bậc, 4 cao độ bản đỡ, 11 đai, 7 thanh lồng dài 7,5 m.
            double dai = 2 * Enumerable.Range(0, 4).Sum(i => { double a = Math.PI * i / 8, b = Math.PI * (i + 1) / 8; return Math.Sqrt(Math.Pow(0.375 * (Math.Cos(a) - Math.Cos(b)), 2) + Math.Pow(0.69 * (Math.Sin(b) - Math.Sin(a)), 2)); });
            double kg = 7850 * (2 * 10 * 0.0006 + 32 * 0.75 * Math.PI * 0.0001 + 8 * 0.35 * 0.0006 + 11 * dai * 0.00025 + 7 * 7.5 * 0.00018);
            double son = 2 * 10 * 0.14 + 32 * 0.75 * Math.PI * 0.02 + 8 * 0.35 * 0.14 + 11 * dai * 0.11 + 7 * 7.5 * 0.072;
            var kl = new CauTaoThangMai(10000, 750).KhoiLuong();
            Assert.Equal(new[] { "tấn", "m2" }, kl.Select(q => q.DonVi));
            Assert.Equal(kg / 1000, kl[0].GiaTri, 6); Assert.Equal(son, kl[1].GiaTri, 6);
            Assert.DoesNotContain("lồng", string.Join(" ", new CauTaoThangMai(2400, 750).KhoiLuong().Select(q => q.DienGiai)));
        }

        [Fact]
        public void BangKhoiLuong_CoThangDungChieuCao_TatThangThiKhongCo()
        {
            var m = Dung(Nha18x48()); var t = PhuKienMau.ThangLenMai(m, C)!; var mong = new CauTaoThangMai(t.ZDinh, C.MatDung.ThangRong).KhoiLuong();
            Assert.Equal(mong, KhoiLuongNgoaiThat.MatTienMaiDon(m, C).Where(q => q.MoTa.Contains("lên mái")));
            var tat = ChuanBanVe.MacDinh(); tat.MatDung.ThangLenMai = false;
            Assert.DoesNotContain(KhoiLuongNgoaiThat.MatTienMaiDon(m, tat), q => q.MoTa.Contains("lên mái"));
        }
    }
}
