using System;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Kích thước và block CAD của từng loại cửa (kienTruc.mauCua), nhãn chịu lửa và chiếu sáng buồng thang.</summary>
    public sealed class CuaBlockTests : IDisposable
    {
        private readonly string _tep = Path.Combine(Path.GetTempPath(), "nhaxuong_block_" + Guid.NewGuid().ToString("N") + ".dxf");

        public CuaBlockTests()
        {
            var d = new DxfDocument();
            Block B(string ten, params EntityObject[] e) => new(ten, e);
            Line L(double x0, double y0, double x1, double y1) => new(new Vector2(x0, y0), new Vector2(x1, y1));
            // Cửa đi 1 cánh 1000: khuôn 50 hai bên nằm trong tường 200, cánh 900 mở lên trên.
            d.Blocks.Add(B("DI-1", L(0, 0, 0, -200), L(50, 0, 50, -200), L(950, 0, 950, -200), L(1000, 0, 1000, -200),
                L(50, 0, 50, 900), new Arc(new Vector2(50, 0), 900, 0, 90)));
            // Cửa đi 2 cánh 1800.
            d.Blocks.Add(B("DI-2", L(0, 0, 0, -200), L(1800, 0, 1800, -200), L(0, 0, 0, 900), L(1800, 0, 1800, 900),
                new Arc(new Vector2(0, 0), 900, 0, 90), new Arc(new Vector2(1800, 0), 900, 90, 180)));
            d.Blocks.Add(B("SO", L(0, 0, 2400, 0), L(0, 200, 2400, 200), L(0, 100, 2400, 100), L(0, 0, 0, 200), L(2400, 0, 2400, 200)));
            // Cửa cuốn 5000, kèm mũi tên vẽ cách tường 1 m.
            d.Blocks.Add(B("CUON", L(0, 0, 5000, 0), L(0, 80, 5000, 80), L(2000, -1200, 3000, -1200), L(2500, -1200, 2500, -900)));
            d.Save(_tep);
        }

        public void Dispose() { if (File.Exists(_tep)) File.Delete(_tep); }

        private static CongTrinh Doc(string tep) => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
        private static MauCuaKhaiBao Mau(CongTrinh ct) => (ct.KienTruc ??= new KienTruc()).MauCua;

        [Theory]
        [InlineData("DI-1", LoaiCua.CuaDi1Canh, 1000, 1)]
        [InlineData("DI-2", LoaiCua.CuaDi1Canh, 1800, 2)]
        [InlineData("SO", LoaiCua.CuaSo, 2400, 0)]
        [InlineData("CUON", LoaiCua.CuaCuon, 5000, 0)]
        public void DoBlock_RaBeRongLoCua(string khoi, LoaiCua loai, double rong, int soCanh)
        {
            var b = BlockCua.Doc(_tep, khoi, loai);
            Assert.Equal(rong, b.Rong, 1);
            Assert.Equal(soCanh, b.SoCanh);
        }

        [Fact]
        public void BlockCuon_BoMuiTenNgoaiTuong() => Assert.Equal(2, BlockCua.Doc(_tep, "CUON", LoaiCua.CuaCuon).Hinh.Count);

        [Fact]
        public void ChonBlock_LoTrenTuongMoTheoBeRongDo()
        {
            var ct = Doc("mau5_btct_2tang_78x33.json"); var m = Mau(ct);
            m.CuaDi.TepBlock = m.CuaSo.TepBlock = m.CuaCuon.TepBlock = _tep;
            m.CuaDi.TenBlock = "DI-1"; m.CuaSo.TenBlock = "SO"; m.CuaCuon.TenBlock = "CUON";
            var tb = new DanhSachThongBao();
            BlockCua.DienKichThuoc(ct, tb);
            Assert.DoesNotContain(tb, t => t.MucDo != MucDo.ThongTin);
            var mo = DungMoHinh.Dung(ct).MoHinh!;
            var cua = mo.KienTruc.Cua;
            Assert.All(cua.Where(c => c.Loai is LoaiCua.CuaDi1Canh or LoaiCua.CuaThoatHiem), c => Assert.Equal(1000, c.Rong));
            Assert.All(cua.Where(c => c.Loai == LoaiCua.CuaSo), c => Assert.Equal(2400, c.Rong));
            Assert.Contains(cua, c => c.Loai == LoaiCua.CuaCuon && c.Rong == 5000);
            // Khối cửa trên mặt bằng: hai má lỗ cửa đúng bề rộng.
            var th = mo.KienTruc.ThongKeCua.First(n => n.Loai == LoaiCua.CuaThoatHiem);
            var hinh = BlockCua.Doc(_tep, "DI-1", LoaiCua.CuaDi1Canh).Dung(th.Rong, 200, "KT-CUA", false).OfType<DuongThang>().Take(2).ToList();
            Assert.Equal(1000, Math.Abs(hinh[1].Dau.X - hinh[0].Dau.X), 3);
        }

        [Fact]
        public void NhapKichThuocKhacBlock_LayONhap_BlockCoGian()
        {
            var ct = Doc("mau5_btct_2tang_78x33.json"); var m = Mau(ct).CuaDi;
            m.TepBlock = _tep; m.TenBlock = "DI-2"; m.Rong = 1400; m.Cao = 2300;
            var tb = new DanhSachThongBao();
            BlockCua.DienKichThuoc(ct, tb);
            Assert.Equal(1400, m.Rong);
            Assert.Contains(tb, t => t.NoiDung.Contains("lấy theo ô nhập"));
            var n = DungMoHinh.Dung(ct).MoHinh!.KienTruc.ThongKeCua.First(x => x.Loai == LoaiCua.CuaThoatHiem);
            Assert.Equal((1400.0, 2300.0), (n.Rong, n.Cao));
            Assert.EndsWith("2 cánh", BangThongKeCua.TenLoai(n));
            var x = BlockCua.Doc(_tep, "DI-2", LoaiCua.CuaDi1Canh).Dung(1400, 200, "L", false).OfType<DuongThang>().SelectMany(d => new[] { d.Dau.X, d.Cuoi.X }).ToList();
            Assert.Equal(-700, x.Min(), 3); Assert.Equal(700, x.Max(), 3);
        }

        [Fact]
        public void TepLoi_CanhBao_VanDungBlockMau()
        {
            var ct = Doc("mau5_btct_2tang_78x33.json"); Mau(ct).CuaSo.TepBlock = _tep + ".khong-co.dxf";
            var tb = new DanhSachThongBao();
            BlockCua.DienKichThuoc(ct, tb);
            Assert.Contains(tb, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.mauCua.cuaSo.tepBlock");
            Assert.True(DungMoHinh.Dung(ct).ThanhCong);
        }

        [Fact]
        public void LouverDauHoi_ThuocDungTangChuaNo()
        {
            var mo = DungMoHinh.Dung(Doc("mau5_btct_2tang_78x33.json")).MoHinh!;
            var lv = mo.KienTruc.Cua.Where(c => c.Loai == LoaiCua.Louver).ToList();
            Assert.NotEmpty(lv);
            Assert.All(lv, c => { Assert.Equal(2, c.Tang); Assert.InRange(c.CaoDoBau, 0, 7000); });
        }

        [Fact]
        public void ChieuNghi_GocNha_KeoSatTuongHoi()
        {
            var mo = DungMoHinh.Dung(Doc("mau5_btct_2tang_78x33.json")).MoHinh!;
            var b = mo.KienTruc.NhieuTang!.Buong.OrderByDescending(x => x.X1).First();
            var cn = mo.KienTruc.CauThang.First(c => c.Ma == b.Ma).ChieuNghi;
            Assert.Equal(b.X1, cn.SelectMany(c => c.Bien).Max(p => p.X), 0);
        }

        [Fact]
        public void PhamViCungTron_ChiTinhPhanCoVe()
        {
            var to = new ToBanVe { TyLe = 1, HeSoGiay = 1 };
            to.Them(new CungTron("KT-CUA", new Diem(100, 100), 50, 180, 270));
            var h = NhaXuong.Drawing.BoCuc.PhamViNoiDung.HopGiay(to)!.Value;
            Assert.Equal(100, h.XMax, 3); Assert.Equal(100, h.YMax, 3); Assert.Equal(50, h.XMin, 3);
        }

        [Fact]
        public void CuaCuon_MacDinh6x6_ThuChoLotCotVaDam()
        {
            var cc = DungMoHinh.Dung(Doc("mau5_btct_2tang_78x33.json")).MoHinh!.KienTruc.Cua.Where(c => c.Loai == LoaiCua.CuaCuon).ToList();
            Assert.NotEmpty(cc);
            Assert.All(cc, c => { Assert.InRange(c.Rong, 2000, 6000); Assert.InRange(c.Cao, 2000, 6000); Assert.True(c.Cao < 6000 - 400, "đỉnh cửa phải dưới dầm sàn tầng 2 (+6,0 m)"); });
            var ct = Doc("mau5_btct_2tang_78x33.json"); Mau(ct).CuaCuon.Rong = 3500; Mau(ct).CuaCuon.Cao = 4000;
            Assert.All(DungMoHinh.Dung(ct).MoHinh!.KienTruc.Cua.Where(c => c.Loai == LoaiCua.CuaCuon), c => Assert.Equal((3500.0, 4000.0), (c.Rong, c.Cao)));
        }

        [Fact]
        public void BuongThang_CoCuaSoMoiTang_CuaTrongNhaGhiEI60()
        {
            var kt = DungMoHinh.Dung(Doc("mau5_btct_2tang_78x33.json")).MoHinh!.KienTruc;
            var buong = kt.NhieuTang!.Buong.Where(b => !b.LaThangMay).ToList();
            Assert.Equal(2, buong.Count);
            foreach (var b in buong)
                for (int t = 1; t <= kt.NhieuTang.SoTang; t++)
                {
                    var trong = kt.Cua.Where(c => c.Tang == t && c.Tam.X > b.X0 && c.Tam.X < b.X1 && c.Tam.Y > b.Y0 - 600 && c.Tam.Y < b.Y1 + 600).ToList();
                    Assert.True(trong.Where(c => c.Loai == LoaiCua.CuaSo).Sum(c => c.Rong * c.Cao) / 1e6 * QuyTacNhieuTang.TyLeKinhCuaSo >= QuyTacNhieuTang.KinhBuongThangToiThieu);
                    Assert.Single(trong, c => c.ChiuLua == "EI60");
                }
        }

        [Fact]
        public void TrenMatBang_TuongMoDungBeRongBlock()
        {
            var ct = Doc("mau5_btct_2tang_78x33.json");
            Mau(ct).CuaDi.TepBlock = _tep; Mau(ct).CuaDi.TenBlock = "DI-1"; Mau(ct).CuaCuon.TepBlock = _tep; Mau(ct).CuaCuon.TenBlock = "CUON";
            BlockCua.DienKichThuoc(ct, new DanhSachThongBao());
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var to = new MatBangKienTruc(m, ChuanBanVe.MacDinh(), new TuyChonMatBang()).Tao();
            var tuong = to.ThucThe.OfType<ToMau>().Where(h => h.Lop == "KT-TUONG-HATCH").Select(h => NhaXuong.Drawing.BoCuc.Hop.BaoQuanh(h.Bien)).ToList();
            var cua = m.KienTruc.Cua.Where(c => c.Tang == 1 && c.Tuong is { Loai: LoaiTuong.BaoChe } && c.Loai is LoaiCua.CuaThoatHiem or LoaiCua.CuaCuon).ToList();
            Assert.NotEmpty(cua);
            foreach (var c in cua)
            {
                bool ngang = c.Tuong!.Ngang; double s = ngang ? c.Tam.X : c.Tam.Y, k = ngang ? c.Tam.Y : c.Tam.X;
                var cung = tuong.Where(h => (ngang ? h.YMin : h.XMin) <= k + 1 && (ngang ? h.YMax : h.XMax) >= k - 1).Select(h => ngang ? (A: h.XMin, B: h.XMax) : (A: h.YMin, B: h.YMax)).ToList();
                double trai = cung.Where(h => h.B <= s).Max(h => h.B), phai = cung.Where(h => h.A >= s).Min(h => h.A);
                Assert.Equal(c.Rong, phai - trai, 0);
                if (c.Loai != LoaiCua.CuaCuon) Assert.Equal(1000, c.Rong);
            }
            Assert.Contains(cua, c => c.Loai == LoaiCua.CuaCuon && c.Rong == 5000);   // ô hẹp hơn thì thu cho lọt giữa hai cột
        }

        [Fact]
        public void DanhSachBlock_BoBlockVoDanh()
        {
            var d = new DxfDocument();
            foreach (var t in new[] { "CUA-A", "A$C1B2C3D4", "a$c0099" }) d.Blocks.Add(new Block(t, new EntityObject[] { new Line(new Vector2(0, 0), new Vector2(1000, 0)) }));
            string tep = _tep.Replace(".dxf", "_2.dxf"); d.Save(tep);
            try { Assert.Equal(new[] { "CUA-A" }, DocHinhCad.CacKhoi(tep)); } finally { File.Delete(tep); }
        }

        [Fact]
        public void HopThoai_CoOKichThuocVaBlockChoTungLoai()
        {
            var ct = new CongTrinh(); Mau(ct).CuaDi.SoCanhBlock = 2;
            Assert.DoesNotContain("soCanhBlock", JsonTuyChon.Ghi(ct));
            var nhan = NhanTruong.MacDinh();
            var o = NutTruong.Goc(ct, nhan).TatCa().Select(n => n.DuongDan).ToList();
            foreach (var l in new[] { "cuaDi", "cuaSo", "cuaCuon" })
                foreach (var k in new[] { "rong", "cao", "tepBlock", "tenBlock" }) Assert.Contains($"kienTruc.mauCua.{l}.{k}", o);
            Assert.DoesNotContain(o, x => x.EndsWith("soCanhBlock"));
            Assert.Contains(nhan.Trang, t => t.Ten == "Cửa" && t.Nhom.Any(g => g.ChiGom!.Contains("mauCua") && g.HienSan));
        }
    }
}
