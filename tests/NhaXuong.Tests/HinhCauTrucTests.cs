using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.LuuTru;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Cầu trục trên mặt cắt vẽ theo khối cầu trục của bản mẫu, chỉ đổi kích thước theo công trình.</summary>
    public class HinhCauTrucTests
    {
        private static Diem[] Diem(ThucThe t) => t switch
        {
            DuongThang a => new[] { a.Dau, a.Cuoi },
            DaTuyen a => a.Dinh.ToArray(),
            DuongTron a => new[] { a.Tam + new Diem(-a.BanKinh, -a.BanKinh), a.Tam + new Diem(a.BanKinh, a.BanKinh) },
            _ => Array.Empty<Diem>(),
        };

        private static MatCat Cat(CongTrinh ct, int i)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return new MatCat(kq.MoHinh!, ChuanBanVe.MacDinh(), new TuyChonMatBang(), i);
        }

        private static CongTrinh Mau(string tep) => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;

        [Theory]
        [InlineData(3, 9500, 1000, 180, 5000)]
        [InlineData(5, 22000, 1200, 200, 5500)]
        [InlineData(10, 28000, 1900, 230, 7000)]
        [InlineData(30, 28500, 2750, 300, 9000)]
        [InlineData(5, 6000, 1200, 90, 4000)] // nhịp ngắn, B1 nhỏ, ray thấp
        public void NhinThang_DungKichThuoc(double q, double lk, double hk, double b1, double caoRay)
        {
            var k = HinhCauTruc.NhinThang(q, lk, hk, b1, caoRay);
            var d = k.ThucThe.SelectMany(Diem).ToList();
            Assert.Equal(-b1, d.Min(p => p.X), 1);
            Assert.Equal(lk + b1, d.Max(p => p.X), 1);
            Assert.Equal(hk, d.Max(p => p.Y), 0);
            Assert.True(d.Min(p => p.Y) >= -caoRay + 999, $"tay bấm chạm sàn: {d.Min(p => p.Y)}");
            var cung = k.ThucThe.OfType<CungTron>().Where(c => c.Lop == HinhCauTruc.LopKhuat).ToList();
            Assert.True(cung.Min(c => c.Tam.Y - c.BanKinh) >= -caoRay + 1900, "móc quá thấp");
            Assert.Equal(17, k.ThucThe.OfType<DuongTron>().Count()); // đủ đường tròn như khối mẫu
        }

        [Fact]
        public void MatCatNgang_MoiNhipMotCauTruc_DatTrenRay()
        {
            var ct = Mau("mau2_thep_2nhip_2x30x120.json");
            var to = Cat(ct, 1).Tao();
            var ins = to.ThucThe.OfType<ChenKhoi>().Where(x => x.TenKhoi.StartsWith(HinhCauTruc.TenKhoiDung)).ToList();
            Assert.Equal(2, ins.Count);
            Assert.Single(ins.Select(x => x.TenKhoi).Distinct());
            Assert.Equal(30000, Math.Abs(ins[0].ViTri.X - ins[1].ViTri.X), 0);
            // Chữ không nằm trên cầu trục.
            var vung = ins.SelectMany(i => HinhCauTruc.VungTranh(to.Khoi[i.TenKhoi]).Select(h => new Hop(h.XMin + i.ViTri.X, h.YMin + i.ViTri.Y, h.XMax + i.ViTri.X, h.YMax + i.ViTri.Y))).ToList();
            Assert.DoesNotContain(to.ThucThe.OfType<Chu>().Where(c => c.NoiDung == "XƯỞNG SẢN XUẤT"), c => vung.Any(v => v.Cat(DoDacChu.HopBao(c))));
        }

        [Fact]
        public void MatCatDoc_CauTrucGiuaKhoang()
        {
            var ct = Mau("mau1_thep_1nhip_24x72.json");
            var to = Cat(ct, 0).Tao();
            var c = Assert.Single(to.ThucThe.OfType<ChenKhoi>(), x => x.TenKhoi.StartsWith(HinhCauTruc.TenKhoiBen));
            Assert.Contains(c.TenKhoi, to.Khoi.Keys);
        }

        /// <summary>Xưởng hai tầng: cầu trục ở tầng trên, móc và tay bấm treo trên sàn tầng 2.</summary>
        [Fact]
        public void HaiTang_MocTrenSanTang2()
        {
            var ct = Mau("mau5_btct_2tang_78x33.json");
            foreach (int n in new[] { 1, 2, 3 }) ct.CauTruc.Add(new CauTruc { Nhip = n, SucNang = 3, NhipCauTruc = 9500, TimRayDenTruc = 750, CaoDoDinhRay = 9800 });
            var to = Cat(ct, 1).Tao();
            var cau = to.ThucThe.OfType<ChenKhoi>().Where(x => x.TenKhoi.StartsWith(HinhCauTruc.TenKhoiDung)).ToList();
            Assert.Equal(3, cau.Count);
            foreach (var i in cau) Assert.True(9800 + to.Khoi[i.TenKhoi].ThucThe.SelectMany(Diem).Min(p => p.Y) >= 6000 + 999);
            Assert.Equal(2, to.ThucThe.OfType<Chu>().Count(c => c.NoiDung == "XƯỞNG SẢN XUẤT")); // mỗi tầng vẫn có tên
        }
    }
}
