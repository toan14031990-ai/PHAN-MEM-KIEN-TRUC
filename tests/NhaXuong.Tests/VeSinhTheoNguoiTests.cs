using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Khu vệ sinh tính theo số người: số thiết bị, chỗ đặt, lặp mọi tầng, kéo trên mặt bằng, bản vẽ.</summary>
    public class VeSinhTheoNguoiTests
    {
        private static CongTrinh Nha(int nam, int nu, int tang = 3, double dai = 90000, double rong = 50000, double buoc = 10000, double nhip = 10000, MauVeSinh mau = MauVeSinh.TieuVachGiua)
        {
            var ct = TroGiup.XuongThep();
            var k = ct.KhoiNha;
            k.BuocCot = null; k.ChiaBuoc = new ChiaBuocTuDong { ChieuDaiTong = dai, BuocMongMuon = buoc };
            k.Nhip = new List<double>(); k.ChieuRong = rong; k.NhipMongMuon = nhip;
            ct.CauTruc.Clear(); ct.KhoiVanPhong = null;
            if (tang > 1) { k.NhieuTang = new NhieuTangKhaiBao { SoTang = tang, ChieuCaoTang = Enumerable.Repeat(6000.0, tang - 1).ToList() }; k.CaoDoDinhCot = 6000 * tang; }
            ct.KienTruc = new KienTruc { VeSinhTheoNguoi = new VeSinhTheoNguoiKhaiBao { SoNam = nam, SoNu = nu, Mau = mau } };
            return ct;
        }

        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("; ", kq.ThongBao.Where(t => t.MucDo == MucDo.Loi).Select(t => t.NoiDung)));
            return kq.MoHinh!;
        }

        /// <summary>Mẫu vách che: đứng ngoài nhìn qua cửa không thấy tiểu nam: mọi tia từ khoảng mở của cửa tới tiểu nam đều bị vách che chặn. Cánh mở áp vào tường bên.</summary>
        [Theory]
        [InlineData(160, 120)]
        [InlineData(60, 40)]
        [InlineData(30, 0)]
        [InlineData(0, 25)]
        public void MauVachChe_DungNgoaiKhongNhinThayTieuNam(int nam, int nu)
        {
            var kt = Dung(Nha(nam, nu, mau: MauVeSinh.VachChe)).KienTruc;
            foreach (var p in kt.Phong.Where(p => p.ThietBiWc != null))
            {
                bool Trong(Diem2 q) => q.X > p.X0 && q.X < p.X1 && q.Y > p.Y0 && q.Y < p.Y1;
                var (x0, _, x1, _) = BoTriKienTruc.LongThongThuy(p, kt.Tuong);
                var cua = kt.Cua.Single(c => c.LaCuaDi && c.Tang == p.Tang && c.Tam.X > p.X0 && c.Tam.X < p.X1 && Math.Min(Math.Abs(c.Tam.Y - p.Y0), Math.Abs(c.Tam.Y - p.Y1)) < 300);
                var che = kt.VachVs.Where(v => v.Tang == p.Tang && !v.ChanTieu && Trong((v.Dau + v.Cuoi) * 0.5) && Math.Abs(v.Dau.Y - v.Cuoi.Y) < 1).OrderBy(v => Math.Abs(v.Dau.Y - cua.Tam.Y)).First();
                double c0 = Math.Min(che.Dau.X, che.Cuoi.X), c1 = Math.Max(che.Dau.X, che.Cuoi.X);
                foreach (var t in kt.ThietBiVs.Where(t => t.Tang == p.Tang && t.Loai == LoaiThietBiVs.TieuNam && Trong(t.Goc)))
                    foreach (double dx in new[] { -cua.Rong / 2, 0, cua.Rong / 2 })
                        foreach (var q in new[] { t.Goc, t.Goc + t.Huong * 300 })
                        {
                            var a = new Diem2(cua.Tam.X + dx, cua.Tam.Y);
                            double x = a.X + (q.X - a.X) * (che.Dau.Y - a.Y) / (q.Y - a.Y);
                            Assert.InRange(x, c0 - 1, c1 + 1);
                        }
                // Bản lề ở phía tường bên gần nhất, còn lối vào bên kia vách che ít nhất 900.
                double xBanLe = cua.Tam.X + (cua.BanLe == BanLeCua.Trai ? -1 : 1) * cua.Huong.X * cua.Rong / 2;
                Assert.InRange(Math.Min(Math.Abs(xBanLe - x0), Math.Abs(xBanLe - x1)), 50, 150);
                // Lavabo áp tường có cửa, ngay cạnh cửa, trước vách che; đứng rửa tay vẫn còn lối đi.
                var lav = kt.ThietBiVs.Where(t => t.Tang == p.Tang && t.Loai == LoaiThietBiVs.Lavabo && Trong(t.Goc)).ToList();
                Assert.Equal(p.ThietBiWc!.Voi, lav.Count);
                Assert.All(lav, l => Assert.InRange(Math.Abs(l.Goc.Y - cua.Tam.Y), 50, 150));
                Assert.True(Math.Abs(che.Dau.Y - lav[0].Goc.Y) - BoTriKienTruc.SauBanLavabo >= 1200);
                Assert.True(Math.Max(c0 - x0, x1 - c1) >= 900);
            }
        }

        /// <summary>Mẫu tiểu vách giữa: tiểu nam ở tường bên kia cửa, ngăn đầu dãy ngắn bằng các ngăn khác, còn chỗ đứng rửa tay;
        /// đứng chính giữa cửa, cách mặt ngoài tường 1 m thì khuôn cửa che hết tiểu nam. Đứng chéo ngoài cửa vẫn có thể thấy.</summary>
        [Theory]
        [InlineData(160, 120)]
        [InlineData(60, 40)]
        [InlineData(20, 10)]
        [InlineData(30, 0)]
        public void MauTieuVachGiua_TieuBenKiaCua_NganDauNgan(int nam, int nu)
        {
            var kt = Dung(Nha(nam, nu)).KienTruc;
            foreach (var p in kt.Phong.Where(p => p.ThietBiWc is { Tieu: > 0 }))
            {
                bool Trong(Diem2 q) => q.X > p.X0 && q.X < p.X1 && q.Y > p.Y0 && q.Y < p.Y1;
                var (x0, _, x1, _) = BoTriKienTruc.LongThongThuy(p, kt.Tuong);
                var cua = kt.Cua.Single(c => c.LaCuaDi && c.Tang == p.Tang && c.Tam.X > p.X0 && c.Tam.X < p.X1 && Math.Min(Math.Abs(c.Tam.Y - p.Y0), Math.Abs(c.Tam.Y - p.Y1)) < 300);
                var tieu = kt.ThietBiVs.Where(t => t.Tang == p.Tang && t.Loai == LoaiThietBiVs.TieuNam && Trong(t.Goc)).ToList();
                Assert.Equal(p.ThietBiWc!.Tieu, tieu.Count);
                double xTuong = cua.Tam.X < (x0 + x1) / 2 ? x1 : x0, vao = Math.Sign(p.Tam.Y - cua.Tam.Y);
                Assert.All(tieu, t => Assert.Equal(xTuong, t.Goc.X, 0));
                Assert.All(kt.VachVs.Where(v => v.Tang == p.Tang && Trong((v.Dau + v.Cuoi) * 0.5) && Math.Abs(v.Dau.Y - v.Cuoi.Y) < 1 && Math.Abs(v.Dau.X - xTuong) < 1 && Math.Abs(v.Dau.Y - cua.Tam.Y) < Math.Abs(tieu.Max(t => Math.Abs(t.Goc.Y - cua.Tam.Y))) + 500),
                    v => Assert.True((v.Cuoi - v.Dau).DoDai <= BoTriKienTruc.SauChanTieu + 1));
                var lav = kt.ThietBiVs.Where(t => t.Tang == p.Tang && t.Loai == LoaiThietBiVs.Lavabo && Trong(t.Goc)).ToList();
                Assert.Equal(p.ThietBiWc!.Voi, lav.Count);
                double sauDau = tieu.Min(t => Math.Abs(t.Goc.Y - cua.Tam.Y)) - 100 - 385;
                Assert.True(sauDau - BoTriKienTruc.SauBanLavabo >= 799);
                // Tia từ mắt qua mép khuôn cửa (mặt trong tường) về phía tiểu nam.
                foreach (var t in tieu)
                {
                    double d = Math.Abs(t.Goc.Y - cua.Tam.Y) + 100 + 1000, thay = cua.Rong / 2 * d / 1200;
                    Assert.True(Math.Abs(t.Goc.X - cua.Tam.X) - 350 > thay, $"{p.Ten}: nhìn thấy tiểu cách cửa {d:0}");
                }
            }
        }

        /// <summary>Mẫu rửa tay chung: lavabo ở khoang ngoài, lối vào ở giữa không vướng; phòng nam, nữ có cửa riêng ở tường trong.</summary>
        [Theory]
        [InlineData(160, 120)]
        [InlineData(60, 40)]
        [InlineData(20, 10)]
        public void MauRuaTayChung_LavaboONgoai_LoiVaoThong(int nam, int nu)
        {
            var m = Dung(Nha(nam, nu, mau: MauVeSinh.RuaTayChung)); var kt = m.KienTruc;
            var khoang = kt.Phong.Where(p => p.Ten == "RỬA TAY").ToList();
            Assert.Equal(3 * kt.KhuVeSinh.Count, khoang.Count);
            Assert.All(kt.ThietBiVs.Where(t => t.Loai == LoaiThietBiVs.Lavabo), l => Assert.Equal("RỬA TAY", l.Phong));
            foreach (var p in khoang)
            {
                var (x0, y0, x1, y1) = BoTriKienTruc.LongThongThuy(p, kt.Tuong);
                Assert.Equal(BoTriKienTruc.SauRuaTayWc, y1 - y0, 0);
                var truoc = kt.Tuong.Where(w => w.CoTang(p.Tang) && w.Ngang && w.Nguon == "kienTruc.veSinhTheoNguoi" && !kt.Cua.Any(c => c.Tuong == w) && w.Dau.X > x0 - 300 && w.Cuoi.X < x1 + 300 && Math.Abs(w.Dau.Y - p.Tam.Y) < 1300).OrderBy(w => w.Dau.X).ToList();
                Assert.Equal(2, truoc.Count);
                Assert.Equal(BoTriKienTruc.RongLoiVaoWc, truoc[1].Dau.X - truoc[0].Cuoi.X, 0);
                var lav = kt.ThietBiVs.Where(t => t.Tang == p.Tang && t.Loai == LoaiThietBiVs.Lavabo && t.Goc.X > x0 && t.Goc.X < x1 && t.Goc.Y > y0 - 1 && t.Goc.Y < y1 + 1).ToList();
                Assert.Equal(p.ThietBiWc!.Voi, lav.Count);
                Assert.All(lav, l => { Assert.Equal(truoc[0].Dau.Y, l.Goc.Y + Math.Sign(truoc[0].Dau.Y - p.Tam.Y) * 100, 0); Assert.True(l.Goc.X + l.Dai / 2 <= truoc[0].Cuoi.X - 49 || l.Goc.X - l.Dai / 2 >= truoc[1].Dau.X + 49); });
                Assert.Equal(2, kt.Cua.Count(c => c.LaCuaDi && c.Tang == p.Tang && c.Tuong!.Ngang && c.Tuong.Nguon == "kienTruc.veSinhTheoNguoi" && c.Tam.X > x0 && c.Tam.X < x1 && Math.Min(Math.Abs(c.Tam.Y - y0), Math.Abs(c.Tam.Y - y1)) < 150));
            }
        }

        /// <summary>Chỉ có nam hoặc chỉ có nữ thì không có gì để dùng chung: vẽ theo mẫu 1 và báo.</summary>
        /// <summary>Mẫu khoảng đệm: hai cửa hai cánh đối nhau qua khoảng đệm 2000 × 1200, cánh mở không quệt lavabo, tiểu nam, vách buồng xí.</summary>
        [Theory]
        [InlineData(20, 10)]
        [InlineData(40, 30)]
        [InlineData(60, 40)]
        [InlineData(160, 120)]
        public void MauKhoangDem_HaiCuaDoiNhau_KhongVuong(int nam, int nu)
        {
            var kt = Dung(Nha(nam, nu, mau: MauVeSinh.KhoangDem)).KienTruc;
            foreach (var g in kt.Phong.Where(p => p.ThietBiWc != null).GroupBy(p => (p.Tang, p.ThietBiWc!.XUot)))
            {
                Assert.Equal(new[] { "WC NAM", "WC NỮ" }, g.Select(p => p.Ten).OrderBy(x => x));
                double x = g.Key.XUot;
                var cua = kt.Cua.Where(c => c.LaCuaDi && c.Tang == g.Key.Tang && c.Nguon.Contains("(cửa WC") && Math.Abs(c.Tam.X - x) < 1200).ToList();
                Assert.Equal(2, cua.Count);
                Assert.True(cua.All(c => c.HaiCanh && !c.Tuong!.Ngang && Math.Abs(Math.Abs(c.Tam.X - x) - 1055) < 1) && Math.Abs(cua[0].Tam.Y - cua[1].Tam.Y) < 1);
                foreach (var p in g)
                {
                    var c = cua.Single(q => q.Tam.X > p.X0 && q.Tam.X < p.X1);
                    int ra = Math.Sign(c.Tam.X - x);
                    var quet = new Hop(Math.Min(c.Tam.X, c.Tam.X + ra * 555), c.Tam.Y - 500, Math.Max(c.Tam.X, c.Tam.X + ra * 555), c.Tam.Y + 500);
                    var phong = new MoHinhKienTruc { ThietBiVs = kt.ThietBiVs.Where(t => t.Phong == p.Ten).ToList(), VachVs = kt.VachVs };
                    Assert.DoesNotContain(HinhThietBiVs.CacHop(phong, p.Tang), h => h.Cat(quet));
                    // Diện tích đã trừ nửa khoảng đệm.
                    var (x0, y0, x1, y1) = BoTriKienTruc.LongThongThuy(p, kt.Tuong);
                    Assert.Equal((x1 - x0) * (y1 - y0) / 1e6 - 1.01 * 1.31, p.DienTich, 2);
                }
            }
        }

        [Theory]
        [InlineData(MauVeSinh.KhoangDem)]
        [InlineData(MauVeSinh.RuaTayChung)]
        public void MauCanHaiPhong_ChiMotPhong_VeTheoMau1(MauVeSinh mau)
        {
            var kq = DungMoHinh.Dung(Nha(0, 25, mau: mau));
            Assert.All(kq.MoHinh!.KienTruc.Phong.Where(p => p.ThietBiWc != null), p => Assert.Equal(MauVeSinh.TieuVachGiua, p.ThietBiWc!.Mau));
            Assert.Contains(kq.ThongBao, t => t.DuongDan.EndsWith("veSinhTheoNguoi.mau"));
        }

        [Fact]
        public void MauRuaTayChung_MotPhong_VeTheoMau1()
        {
            var kq = DungMoHinh.Dung(Nha(30, 0, mau: MauVeSinh.RuaTayChung));
            Assert.DoesNotContain(kq.MoHinh!.KienTruc.Phong, p => p.Ten == "RỬA TAY");
            Assert.Contains(kq.ThongBao, t => t.DuongDan.EndsWith("veSinhTheoNguoi.mau"));
        }

        /// <summary>Mẫu một dãy với 2 xí nam, 2 tiểu, 3 xí nữ, 4 vòi phải ra đúng kích thước lòng của bản vẽ gốc A-X2-20: sâu 3410, phòng nam 3500, buồng 1000, tim tiểu 850.</summary>
        [Fact]
        public void MauMotDay_DungKichThuocBanVeGoc()
        {
            var kt = Dung(Nha(40, 30, mau: MauVeSinh.MotDay)).KienTruc;
            Assert.Single(kt.KhuVeSinh);
            var nam = kt.Phong.Single(p => p.Tang == 1 && p.Ten == "WC NAM"); var nu = kt.Phong.Single(p => p.Tang == 1 && p.Ten == "WC NỮ");
            var a = BoTriKienTruc.LongThongThuy(nam, kt.Tuong); var b = BoTriKienTruc.LongThongThuy(nu, kt.Tuong);
            Assert.Equal(3410, a.Y1 - a.Y0, 0); Assert.Equal(3500, a.X1 - a.X0, 0); Assert.Equal(3000 + 270 + 110, b.X1 - b.X0, 0);
            Assert.Equal(3.38 * 3.41 - 0.38 * 1.5, nu.DienTich, 2);
            var tb = kt.ThietBiVs.Where(t => t.Tang == 1).ToList();
            var tieu = tb.Where(t => t.Loai == LoaiThietBiVs.TieuNam).OrderByDescending(t => t.Goc.X).ToList();
            Assert.Equal(new[] { 325.0, 1175 }, tieu.Select(t => Math.Round(a.X1 - t.Goc.X)));
            Assert.Single(kt.VachVs, v => v.Tang == 1 && v.ChanTieu);
            Assert.Equal(5, tb.Count(t => t.Loai == LoaiThietBiVs.XiBet)); Assert.Equal(4, tb.Count(t => t.Loai == LoaiThietBiVs.Lavabo));
            // Xí và tiểu cùng áp tường ngoài; hai cửa ở hai bên vách chung; buồng xí nữ không chạm hộp kỹ thuật.
            Assert.Single(tb.Where(t => t.Loai is LoaiThietBiVs.XiBet or LoaiThietBiVs.TieuNam).Select(t => Math.Round(t.Goc.Y)).Distinct());
            var cua = kt.Cua.Where(c => c.Tang == 1 && c.LaCuaDi && c.ViTri.Contains("khu vệ sinh WC")).ToList();
            Assert.Equal(2, cua.Count); Assert.All(cua, c => Assert.InRange(Math.Abs(c.Tam.X - nam.X1), 100 + 550 - 1, 100 + 550 + 1));
            Assert.Equal(6, kt.Tuong.Count(w => w.LaHopKyThuat)); // hai vách mỗi tầng
            Assert.All(tb.Where(t => t.Phong == "WC NỮ" && t.Loai == LoaiThietBiVs.XiBet), t => Assert.True(t.Goc.X - b.X0 >= 380 + 450));
        }

        /// <summary>Tiểu nam nào cũng có vách chắn hai bên, kể cả hai đầu dãy; cả khu vệ sinh khai báo tay.</summary>
        [Fact]
        public void TieuNamCoChanHaiBen()
        {
            var tay = TroGiup.XuongThep();
            tay.KienTruc = new KienTruc { KhuVeSinh = { new KhuVeSinhKhaiBao { TuTrucNgang = "1", TuTrucDoc = "A", Dai = 6000, Rong = 4000 } } };
            foreach (var kt in new[] { Dung(Nha(160, 120)).KienTruc, Dung(Nha(160, 120, mau: MauVeSinh.RuaTayChung)).KienTruc, Dung(Nha(160, 120, mau: MauVeSinh.VachChe)).KienTruc, Dung(tay).KienTruc })
            {
                var tieu = kt.ThietBiVs.Where(t => t.Loai == LoaiThietBiVs.TieuNam).ToList();
                Assert.NotEmpty(tieu);
                foreach (var t in tieu)
                    foreach (int ben in new[] { -1, 1 })
                    {
                        var g = t.Goc + t.Huong.DonVi.Xoay90 * (385 * ben);
                        Assert.Contains(kt.VachVs, v => v.Tang == t.Tang && (v.Dau - g).DoDai < 2 && (v.Cuoi - v.Dau).Nhan(t.Huong.DonVi) >= 449);
                    }
            }
        }

        /// <summary>Phễu thu sàn ở rìa phòng, sát tường, không đè lên thiết bị khác.</summary>
        [Theory]
        [InlineData(160, 120, MauVeSinh.TieuVachGiua)]
        [InlineData(20, 10, MauVeSinh.TieuVachGiua)]
        [InlineData(160, 120, MauVeSinh.RuaTayChung)]
        [InlineData(20, 10, MauVeSinh.RuaTayChung)]
        [InlineData(160, 120, MauVeSinh.VachChe)]
        [InlineData(20, 10, MauVeSinh.VachChe)]
        [InlineData(160, 120, MauVeSinh.MotDay)]
        [InlineData(20, 10, MauVeSinh.MotDay)]
        [InlineData(160, 120, MauVeSinh.KhoangDem)]
        [InlineData(20, 10, MauVeSinh.KhoangDem)]
        public void PheuThuSatTuong(int nam, int nu, MauVeSinh mau)
        {
            var kt = Dung(Nha(nam, nu, mau: mau)).KienTruc;
            foreach (var p in kt.Phong.Where(p => p.ThietBiWc != null))
            {
                var tb = kt.ThietBiVs.Where(t => t.Tang == p.Tang && t.Goc.X > p.X0 && t.Goc.X < p.X1 && t.Goc.Y > p.Y0 && t.Goc.Y < p.Y1).ToList();
                var f = Assert.Single(tb, t => t.Loai == LoaiThietBiVs.PheuThu);
                Assert.InRange(new[] { f.Goc.X - p.X0, p.X1 - f.Goc.X, f.Goc.Y - p.Y0, p.Y1 - f.Goc.Y }.Min(), 100, 250);
                Assert.DoesNotContain(tb, t => t.Loai == LoaiThietBiVs.ChauGiat); // đứng giữa tường chắn lối đi
                Assert.All(tb.Where(t => t != f && t.Loai != LoaiThietBiVs.XiBet), t => Assert.True((t.Goc - f.Goc).DoDai > 400));
            }
        }

        /// <summary>Cửa mở vào phòng không quệt bàn đá lavabo sâu 600.</summary>
        [Theory]
        [InlineData(160, 120, MauVeSinh.TieuVachGiua)]
        [InlineData(60, 40, MauVeSinh.TieuVachGiua)]
        [InlineData(20, 10, MauVeSinh.TieuVachGiua)]
        [InlineData(60, 40, MauVeSinh.VachChe)]
        [InlineData(160, 120, MauVeSinh.MotDay)]
        [InlineData(20, 10, MauVeSinh.MotDay)]
        [InlineData(0, 25, MauVeSinh.MotDay)]
        public void CuaPhongKhongVuongBanLavabo(int nam, int nu, MauVeSinh mau)
        {
            var kt = Dung(Nha(nam, nu, mau: mau)).KienTruc;
            var phong = kt.Phong.Where(p => p.ThietBiWc != null).ToList();
            Assert.NotEmpty(phong);
            foreach (var p in phong)
            {
                var cua = kt.Cua.Single(c => c.LaCuaDi && c.Tang == p.Tang && c.Tam.X > p.X0 && c.Tam.X < p.X1 && Math.Min(Math.Abs(c.Tam.Y - p.Y0), Math.Abs(c.Tam.Y - p.Y1)) < 300);
                foreach (var l in kt.ThietBiVs.Where(x => x.Loai == LoaiThietBiVs.Lavabo && x.Tang == p.Tang && x.Phong == p.Ten && x.Goc.X > p.X0 - 1 && x.Goc.X < p.X1 + 1))
                    Assert.True(Math.Abs(cua.Tam.X - l.Goc.X) - (cua.Rong + l.Dai) / 2 >= 49, $"{p.Ten}: cửa sát bàn lavabo");
            }
        }

        [Theory]
        [InlineData(60, 40, 3, 3, 4, 5)]
        [InlineData(20, 30, 1, 1, 2, 3)]
        [InlineData(21, 31, 2, 2, 3, 4)]
        [InlineData(200, 150, 6, 6, 7, 11)]
        [InlineData(0, 30, 0, 0, 1, 2)]
        [InlineData(160, 5, 8, 8, 1, 9)] // rất ít nữ: không ép nhiều hơn nam
        [InlineData(20, 100, 1, 1, 4, 6)]
        public void SoThietBi_TheoThongTu58(int nam, int nu, int xiNam, int tieu, int xiNu, int voi)
        {
            var s = SoThietBiVeSinh.Tinh(nam, nu);
            Assert.Equal((xiNam, tieu, xiNu, voi), (s.XiNam, s.TieuNam, s.XiNu, s.VoiNam + s.VoiNu));
        }

        [Fact]
        public void DeTrong_KhongVe()
        {
            var ct = Nha(0, 0); ct.KienTruc!.VeSinhTheoNguoi = new VeSinhTheoNguoiKhaiBao();
            var m = Dung(ct);
            Assert.Empty(m.KienTruc.KhuVeSinh); Assert.Empty(m.KienTruc.ThietBiVs);
        }

        [Theory]
        [InlineData(60, 40, 3, 90000, 50000, 10000, 10000, MauVeSinh.TieuVachGiua)]
        [InlineData(60, 40, 3, 90000, 50000, 10000, 10000, MauVeSinh.RuaTayChung)]
        [InlineData(60, 40, 3, 90000, 50000, 10000, 10000, MauVeSinh.VachChe)]
        [InlineData(60, 40, 3, 90000, 50000, 10000, 10000, MauVeSinh.MotDay)]
        [InlineData(60, 40, 3, 90000, 50000, 10000, 10000, MauVeSinh.KhoangDem)]
        [InlineData(160, 120, 3, 90000, 50000, 10000, 10000, MauVeSinh.TieuVachGiua)]
        [InlineData(160, 120, 3, 90000, 50000, 10000, 10000, MauVeSinh.RuaTayChung)]
        [InlineData(160, 120, 3, 90000, 50000, 10000, 10000, MauVeSinh.VachChe)]
        [InlineData(160, 120, 3, 90000, 50000, 10000, 10000, MauVeSinh.MotDay)]
        [InlineData(160, 120, 3, 90000, 50000, 10000, 10000, MauVeSinh.KhoangDem)]
        [InlineData(30, 0, 2, 60000, 30000, 10000, 15000, MauVeSinh.TieuVachGiua)]
        [InlineData(30, 0, 2, 60000, 30000, 10000, 15000, MauVeSinh.VachChe)]
        [InlineData(30, 0, 2, 60000, 30000, 10000, 15000, MauVeSinh.MotDay)]
        [InlineData(0, 25, 2, 60000, 30000, 10000, 15000, MauVeSinh.TieuVachGiua)]
        [InlineData(0, 25, 2, 60000, 30000, 10000, 15000, MauVeSinh.VachChe)]
        [InlineData(0, 25, 2, 60000, 30000, 10000, 15000, MauVeSinh.MotDay)]
        [InlineData(60, 40, 1, 72000, 30000, 6000, 15000, MauVeSinh.TieuVachGiua)]
        [InlineData(60, 40, 1, 72000, 30000, 6000, 15000, MauVeSinh.RuaTayChung)]
        [InlineData(60, 40, 1, 72000, 30000, 6000, 15000, MauVeSinh.VachChe)]
        [InlineData(60, 40, 1, 72000, 30000, 6000, 15000, MauVeSinh.MotDay)]
        [InlineData(60, 40, 1, 72000, 30000, 6000, 15000, MauVeSinh.KhoangDem)]
        [InlineData(400, 300, 2, 120000, 60000, 10000, 20000, MauVeSinh.TieuVachGiua)]
        [InlineData(400, 300, 2, 120000, 60000, 10000, 20000, MauVeSinh.RuaTayChung)]
        [InlineData(400, 300, 2, 120000, 60000, 10000, 20000, MauVeSinh.VachChe)]
        [InlineData(400, 300, 2, 120000, 60000, 10000, 20000, MauVeSinh.MotDay)]
        [InlineData(400, 300, 2, 120000, 60000, 10000, 20000, MauVeSinh.KhoangDem)]
        public void MoiTangDuThietBi_KhongVuongGi(int nam, int nu, int tang, double dai, double rong, double buoc, double nhip, MauVeSinh mau)
        {
            var m = Dung(Nha(nam, nu, tang, dai, rong, buoc, nhip, mau)); var kt = m.KienTruc;
            var s = SoThietBiVeSinh.Tinh(nam, nu);
            Assert.NotEmpty(kt.KhuVeSinh);
            for (int t = 1; t <= tang; t++)
            {
                int Dem(LoaiThietBiVs l, string? phong = null) => kt.ThietBiVs.Count(x => x.Tang == t && x.Loai == l && (phong == null || x.Phong == phong));
                Assert.True(Dem(LoaiThietBiVs.XiBet, "WC NAM") >= s.XiNam && Dem(LoaiThietBiVs.XiBet, "WC NỮ") >= s.XiNu);
                Assert.True(Dem(LoaiThietBiVs.TieuNam) >= s.TieuNam && Dem(LoaiThietBiVs.Lavabo) >= s.VoiNam + s.VoiNu);
                if (nam > 0 && nu > 0) Assert.True(Dem(LoaiThietBiVs.XiBet, "WC NỮ") > Dem(LoaiThietBiVs.XiBet, "WC NAM"));
                Assert.Equal((nam > 0 ? 1 : 0) * kt.KhuVeSinh.Count, kt.Phong.Count(p => p.Tang == t && p.Ten == "WC NAM"));
                Assert.Equal((nu > 0 ? 1 : 0) * kt.KhuVeSinh.Count, kt.Phong.Count(p => p.Tang == t && p.Ten == "WC NỮ"));
            }
            // Mỗi thiết bị nằm trong lòng một phòng, các thiết bị trong phòng không chồng nhau.
            foreach (var t in kt.ThietBiVs)
                Assert.Contains(kt.Phong.Where(p => p.Tang == t.Tang && p.Ten == t.Phong), p => { var l = BoTriKienTruc.LongThongThuy(p, kt.Tuong); return t.Goc.X > l.X0 - 1 && t.Goc.X < l.X1 + 1 && t.Goc.Y > l.Y0 - 1 && t.Goc.Y < l.Y1 + 1; });
            // Hộp cuối là thiết bị, hộp đầu là vách compact.
            int soVach = kt.VachVs.Count(v => v.Tang == 1);
            var hop = HinhThietBiVs.CacHop(kt, 1).Skip(soVach).ToList();
            for (int i = 0; i < hop.Count; i++) for (int j = i + 1; j < hop.Count; j++) Assert.False(hop[i].No(-5).Cat(hop[j].No(-5)), $"thiết bị {i} chồng {j}");
            foreach (var k in kt.KhuVeSinh)
            {
                bool Cham(double x0, double y0, double x1, double y1) => x1 > k.X0 + 1 && x0 < k.X1 - 1 && y1 > k.Y0 + 1 && y0 < k.Y1 - 1;
                Assert.DoesNotContain(m.Cot, c => Cham(c.X - c.KichThuocX / 2, c.Y - c.KichThuocY / 2, c.X + c.KichThuocX / 2, c.Y + c.KichThuocY / 2));
                Assert.DoesNotContain(kt.NhieuTang?.Buong ?? new List<BuongThangDinhVi>(), b => Cham(b.X0, b.Y0, b.X1, b.Y1));
                Assert.DoesNotContain(kt.Cua.Where(c => c.Tuong!.Loai == LoaiTuong.BaoChe), c => c.Tuong!.Truc == k.Truc && c.CaoDoBau < 3000 && !c.Nguon.EndsWith("(ô thoáng)") && c.Tam.X + c.Rong / 2 > k.X0 + 1 && c.Tam.X - c.Rong / 2 < k.X1 - 1);
                Assert.DoesNotContain(kt.KhuVeSinh.Where(q => q != k), q => Cham(q.X0, q.Y0, q.X1, q.Y1));
            }
        }

        [Fact]
        public void MoiPhongCoOThoangTrenCao_MoiTang()
        {
            var kt = Dung(Nha(160, 120)).KienTruc;
            foreach (var p in kt.Phong.Where(p => p.LaWc))
            {
                var o = kt.Cua.Where(c => c.Tang == p.Tang && c.Tuong!.Loai == LoaiTuong.BaoChe && c.Tam.X > p.X0 && c.Tam.X < p.X1 && Math.Abs(c.Tam.Y - (p.Y0 + p.Y1) / 2) < 5000).ToList();
                Assert.NotEmpty(o);
                Assert.All(o, c => { Assert.Equal(LoaiCua.Louver, c.Loai); Assert.True(c.CaoDoBau >= 2000); Assert.True(c.Tam.X - c.Rong / 2 > p.X0 + 99 && c.Tam.X + c.Rong / 2 < p.X1 - 99); });
            }
            Assert.Empty(Dung(Nha(0, 0)).KienTruc.Cua.Where(c => c.Nguon.Contains("ô thoáng")));
        }

        [Fact]
        public void KhuDauTien_NamCanhThang()
        {
            var kt = Dung(Nha(60, 40)).KienTruc;
            var k = Assert.Single(kt.KhuVeSinh);
            double cach = kt.NhieuTang!.Buong.Where(b => Math.Abs(b.Y0 - k.Y0) < 6000).Min(b => Math.Max(b.X0 - k.X1, k.X0 - b.X1));
            Assert.InRange(cach, -1, 3500); // ngay gian bên cạnh thang
        }

        /// <summary>Khu vệ sinh đứng ngay cạnh buồng thang, kể cả khi chia nhiều khu và khi gian cạnh thang vốn có cửa đi tự bố trí (nhà 24 × 72 m, 2 tầng 4,5 m: lỗi gặp ở bản 0.17.0).</summary>
        [Theory]
        [InlineData(72000, 24000, 9000, 9000, 2)]
        [InlineData(78000, 33000, 6000, 0, 2)]
        [InlineData(90000, 50000, 10000, 10000, 3)]
        [InlineData(60000, 30000, 10000, 15000, 2)]
        [InlineData(120000, 48000, 8000, 12000, 2)]
        [InlineData(54000, 24000, 9000, 12000, 3)]
        public void KhuVeSinhSatThang_MoiMau(double dai, double rong, double buoc, double nhip, int tang)
        {
            foreach (var mau in new[] { MauVeSinh.TieuVachGiua, MauVeSinh.RuaTayChung, MauVeSinh.VachChe, MauVeSinh.MotDay, MauVeSinh.KhoangDem })
            {
                var ct = Nha(60, 40, tang, dai, rong, buoc, nhip, mau);
                if (nhip == 0) ct.KhoiNha.NhipMongMuon = null;
                if (tang == 2) { ct.KhoiNha.NhieuTang!.ChieuCaoTang = new List<double> { 4500 }; ct.KhoiNha.CaoDoDinhCot = 9000; }
                var kt = Dung(ct).KienTruc;
                Assert.NotEmpty(kt.KhuVeSinh);
                foreach (var k in kt.KhuVeSinh)
                {
                    double Cach(BuongThangDinhVi b) => Math.Max(b.X0 - k.X1, k.X0 - b.X1);
                    var thang = kt.NhieuTang!.Buong.Where(b => Math.Abs((b.Y0 + b.Y1) - (k.Y0 + k.Y1)) / 2 < rong / 2).OrderBy(Cach).First();
                    double cach = Cach(thang);
                    // Thang ở gian góc nhà áp tường hồi: phần thừa của gian góc nằm giữa thang và cột, khu vệ sinh ngay bên kia cột.
                    double thua = thang.X0 < 1000 || thang.X1 > dai - 1000 ? buoc - (thang.X1 - thang.X0) : 0;
                    Assert.True(cach > -1 && cach <= Math.Max(1500, thua + 500), $"{dai / 1000}×{rong / 1000}, {mau}: WC{k.Thu} cách thang {cach:0}");
                }
            }
        }

        /// <summary>Cửa đi tự bố trí có thể nhường gian cạnh thang cho khu vệ sinh, nhưng không mất cửa nào và không cách nhau quá 33 m (giới hạn 30 m nới 10%); cửa xe và cửa người dùng đã kéo đứng yên.</summary>
        [Theory]
        [InlineData(60, 40, 90000, 50000, 10000, 10000, MauVeSinh.TieuVachGiua)]
        [InlineData(160, 120, 90000, 50000, 10000, 10000, MauVeSinh.MotDay)]
        [InlineData(60, 40, 72000, 24000, 9000, 9000, MauVeSinh.MotDay)]
        [InlineData(60, 40, 72000, 24000, 9000, 9000, MauVeSinh.TieuVachGiua)]
        public void CuaDiNhuongCho_VanDuVaKhongQuaXa(int nam, int nu, double dai, double rong, double buoc, double nhip, MauVeSinh mau)
        {
            var ct = Nha(nam, nu, 3, dai, rong, buoc, nhip, mau); var co = Dung(ct).KienTruc;
            ct.KienTruc!.VeSinhTheoNguoi = new VeSinhTheoNguoiKhaiBao(); var khong = Dung(ct).KienTruc;
            static List<string> Xe(MoHinhKienTruc k) => k.Cua.Where(c => c.LaCuaXe).Select(c => $"{c.Tuong!.Truc} {c.Tam.X:0} {c.Tam.Y:0} {c.Rong}").OrderBy(x => x).ToList();
            static List<CuaDinhVi> Thoat(MoHinhKienTruc k) => k.Cua.Where(c => c.SoThuTu != null && c.Loai == LoaiCua.CuaThoatHiem).OrderBy(c => c.Tam.X).ToList();
            Assert.Equal(Xe(khong), Xe(co)); Assert.Equal(Thoat(khong).Count, Thoat(co).Count);
            foreach (var g in Thoat(co).GroupBy(c => c.Tuong!.Truc))
            {
                var x = g.Select(c => c.Tam.X).ToList(); var cu = Thoat(khong).Where(c => c.Tuong!.Truc == g.Key).Select(c => c.Tam.X).ToList();
                double Xa(List<double> d) => d.Zip(d.Skip(1), (a, b) => b - a).DefaultIfEmpty(0).Max();
                Assert.True(Xa(x) <= Math.Max(33000, Xa(cu)) + 1);
                Assert.All(g, c => Assert.DoesNotContain(co.KhuVeSinh.Where(k => k.Truc == g.Key), k => k.X1 > c.Tam.X - c.Rong / 2 - 299 && k.X0 < c.Tam.X + c.Rong / 2 + 299));
            }
        }

        [Fact]
        public void CuaDiNguoiDungDaKeo_KhuVeSinhKhongDay()
        {
            var ct = Nha(60, 40, 2, 72000, 24000, 9000, 9000, MauVeSinh.MotDay);
            var truoc = Dung(ct); var trucA = truoc.LuoiTruc.TrucDocChinh.First().Ten;
            ct.KienTruc!.DoiCuaDi.Add(new DoiCuaDiKhaiBao { Truc = trucA, Thu = 3, SangTruc = trucA, SangTuTruc = "7" });
            var kt = Dung(ct).KienTruc;
            var c = kt.Cua.Single(x => x.SoThuTu == (trucA, 3));
            Assert.InRange(c.Tam.X, 54000, 63000);
            Assert.DoesNotContain(kt.KhuVeSinh.Where(k => k.Truc == trucA), k => k.X1 > c.Tam.X - 600 && k.X0 < c.Tam.X + 600);
        }

        private static (VatKeo V, ChoTha? Cho) Keo(MoHinhDaDung m, double x, double y, int tang = 1)
        {
            var v = DoiCuaXuong.CacVat(m, tang).First(q => q.Vat is KhuVeSinhDinhVi);
            var tam = new Diem2((v.Khung.X0 + v.Khung.X1) / 2, (v.Khung.Y0 + v.Khung.Y1) / 2);
            return (v, DoiCuaXuong.XemCho(m, v, tam, new Diem2(x, y)));
        }

        [Theory]
        [InlineData(MauVeSinh.TieuVachGiua)]
        [InlineData(MauVeSinh.RuaTayChung)]
        [InlineData(MauVeSinh.VachChe)]
        [InlineData(MauVeSinh.MotDay)]
        [InlineData(MauVeSinh.KhoangDem)]
        public void KeoSangGianKhac_MoiTangCungDoi_LuuDocLaiVanDung(MauVeSinh mau)
        {
            var ct = Nha(40, 30, mau: mau); var m = Dung(ct);
            var (v, cho) = Keo(m, 35000, 48000, 2);
            var kq = DoiCuaXuong.Doi(ct, m, v, cho!);
            Assert.True(kq.ThanhCong, kq.ThongDiep);
            var lai = NhaXuong.Core.LuuTru.JsonTuyChon.Doc<CongTrinh>(NhaXuong.Core.LuuTru.JsonTuyChon.Ghi(ct));
            Assert.Equal(mau, lai.KienTruc!.VeSinhTheoNguoi.Mau);
            var kt = Dung(lai).KienTruc; var k = Assert.Single(kt.KhuVeSinh);
            Assert.Equal(cho!.Bong.X0, k.X0, 0); Assert.Equal(m.LuoiTruc.TrucDocChinh.Last().Ten, k.Truc);
            for (int t = 1; t <= 3; t++) Assert.Equal(mau == MauVeSinh.RuaTayChung ? 3 : 2, kt.Phong.Count(p => p.LaWc && p.Tang == t && p.X0 >= k.X0 && p.X1 <= k.X1));
        }

        [Fact]
        public void ThaVaoChoThang_BaoVaGiuNguyen()
        {
            var ct = Nha(60, 40); var m = Dung(ct);
            var thang = m.KienTruc.NhieuTang!.Buong.OrderBy(b => Math.Abs(b.Y0 - m.KienTruc.KhuVeSinh[0].Y0)).Last();
            var (v, cho) = Keo(m, (thang.X0 + thang.X1) / 2, (thang.Y0 + thang.Y1) / 2);
            var kq = DoiCuaXuong.Doi(ct, m, v, cho!);
            Assert.False(kq.ThanhCong); Assert.Contains("buồng thang", kq.ThongDiep);
            Assert.Empty(ct.KienTruc!.VeSinhTheoNguoi.Doi);
            Assert.Null(Keo(m, 45000, 25000).Cho); // giữa nhà: không áp tường
        }

        [Fact]
        public void KhongDuCho_BaoChuKhongLoi()
        {
            var ct = Nha(60, 40, 1, 24000, 12000, 4000, 12000);
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong);
            Assert.Empty(kq.MoHinh!.KienTruc.KhuVeSinh);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.veSinhTheoNguoi");
        }

        [Fact]
        public void BanVe_ThietBiLaBlock_ChiTietDuKhu()
        {
            var m = Dung(Nha(160, 120)); var c = ChuanBanVe.MacDinh();
            var to = new MatBangKienTruc(m, c).Tao();
            int xi = to.ThucThe.OfType<ChenKhoi>().Count(k => k.TenKhoi == "NX_VS_XIBET");
            Assert.Equal(m.KienTruc.ThietBiVs.Count(t => t.Tang == 1 && t.Loai == LoaiThietBiVs.XiBet), xi);
            Assert.All(to.ThucThe.OfType<ChenKhoi>(), k => Assert.True(to.Khoi.ContainsKey(k.TenKhoi)));
            Assert.Equal(m.KienTruc.KhuVeSinh.Count, new ChiTietWc(m, c).TaoTatCa().Count); // ba tầng giống nhau chỉ vẽ một lần
            Assert.Equal("MẶT BẰNG BỐ TRÍ THIẾT BỊ VỆ SINH", NhaXuong.Drawing.HoSo.XepHoSo.TenTo(new ChiTietWc(m, c).TaoTatCa().Select(t => t.Ten).ToList()));
            Assert.StartsWith("→ mỗi tầng: 8 xí nam", KichThuocCoBan.ThietBiVeSinh(m));
        }
    }
}
