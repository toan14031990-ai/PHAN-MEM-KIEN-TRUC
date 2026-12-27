using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.Etabs.Api;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.ThietKeThep;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Cột biên vát: sơ đồ tính, chọn tiết diện chân – đầu, kiểm tra tại từng điểm, ETABS.</summary>
    public class CotVatTests
    {
        private static readonly string TepMau1 = Path.Combine(AppContext.BaseDirectory, "mau", "mau1_thep_1nhip_24x72.json");

        /// <summary>Tờ chi tiết xà gồ vẽ thanh chống xiên đúng khoảng cách mà bài tính khung giả thiết.</summary>
        [Fact]
        public void ThanhChongXien_BanVeKhopGiaThietTinh() =>
            Assert.Equal(CauHinhThietKeThep.MacDinh().ChieuDaiTinhToan.ChongXienMoiNXaGo, NhaXuong.Drawing.BanVe.KetCau.ChiTietXaGoKc.ChongXienMoiNXaGo);

        private static CongTrinh Mau1(KieuCotThep kieu)
        {
            var ct = DocGhiMoHinh.DocTep(TepMau1).CongTrinh!;
            ct.CauTruc.Clear();
            ct.KhoiNha.KieuCotThep = kieu;
            return ct;
        }

        private static KetQuaThietKeThep ThietKe(KieuCotThep kieu) =>
            new ThietKeKhungThep(null, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(TepMau1), CauHinhNoiLuc.MacDinh(), KhaiBaoNoiLuc.DocTuMoHinh(TepMau1)).ThietKe(Mau1(kieu));

        [Fact]
        public void ThietKe_ChonCapChanDau_DatVaNheHonCotDeu()
        {
            var vat = ThietKe(KieuCotThep.Vat); var deu = ThietKe(KieuCotThep.ToHop);
            Assert.True(vat.HoiTu);
            var n = vat.Nhom.Single(x => x.Loai == LoaiCauKien.CotBien);
            Assert.NotNull(n.Nach);
            Assert.InRange(n.Nach!.H, CotVat.ChanNhoNhat, n.TietDien.H - 1);
            Assert.InRange(n.HeSoMax, 0.5, 1.0);
            Assert.True(n.KhoiLuongKg < deu.Nhom.Single(x => x.Loai == LoaiCauKien.CotBien).KhoiLuongKg);
            // mô hình đã ghi đúng cặp chân – đầu
            var kc = DungMoHinh.Dung(vat.CongTrinh).MoHinh!.KetCau;
            Assert.Equal(n.Nach.H, kc.CotBienChan!.H);
            Assert.Equal(n.TietDien.Ten, kc.CotBien.Ten);
            // tỉ lệ khối lượng theo sơ đồ tính trên thống kê bản vẽ: cột vát cũng như cột đều (cùng cách tính chiều dài)
            double TyLe(KetQuaThietKeThep k)
            {
                var m = DungMoHinh.Dung(k.CongTrinh).MoHinh!.KetCau;
                return k.Nhom.Single(x => x.Loai == LoaiCauKien.CotBien).KhoiLuongKg / m.ThongKeThepHinh.Single(d => d.TietDien == m.TenCotBien).TongKg;
            }
            double rv = TyLe(vat), rd = TyLe(deu);
            Assert.True(Math.Abs(rv - rd) < 0.01, $"vát {rv}, đều {rd}");
        }

        [Fact]
        public void KiemTra_TungDiemDungTietDienCuaDiem_CungCoThiNhuCotDeu()
        {
            var kt = new KiemTraCauKienI(CauHinhThietKeThep.MacDinh());
            var dau = TietDienKc.ChuI(600, 300, 8, 12); var chan = TietDienKc.ChuI(300, 300, 8, 12);
            CauKienKhung Ck() => new()
            {
                Ma = "C", Loai = LoaiCauKien.CotBien, ChieuDai = 8, Lx = 16, ToHop = { "TH1" },
                Diem = Enumerable.Range(0, 9).Select(i => new DiemCauKien { S = i, ThamSoVat = i / 8.0, NoiLuc = new[] { new NoiLucDiem(-100, 40.0 * i, 40) } }).ToList(),
            };
            double Hs(KetQuaCauKien k, string ten) => k.Muc.Single(m => m.Ten == ten).HeSo;
            var vat = kt.KiemTra(Ck(), dau, chan); var deu = kt.KiemTra(Ck(), dau, null);
            Assert.Equal(Hs(deu, "Ứng suất pháp"), Hs(vat, "Ứng suất pháp"), 9);          // quyết định ở đỉnh cột: cùng tiết diện
            Assert.True(Hs(vat, "Ứng suất tiếp") > 1.8 * Hs(deu, "Ứng suất tiếp"));        // lực cắt tại chân: bụng chỉ còn một nửa
            Assert.True(Hs(vat, "Độ mảnh trong mặt phẳng λx") > Hs(deu, "Độ mảnh trong mặt phẳng λx"));
            // dò nhanh và kiểm tra đầy đủ cho cùng hệ số
            Assert.Equal(vat.HeSoMax, kt.HeSoNhanh(Ck(), dau, chan), 9);
            // chân bằng đầu (vát 0 mm): trong mặt phẳng, bền, độ mảnh trùng cột đều
            var bang = kt.KiemTra(Ck(), dau, TietDienKc.ChuI(600, 300, 8, 12));
            foreach (var ten in new[] { "Ứng suất pháp", "Ứng suất tiếp", "Độ mảnh trong mặt phẳng λx", "Ổn định trong mặt phẳng (nén – uốn)", "Ổn định tổng thể khi uốn (φb)" })
                Assert.Equal(Hs(deu, ten), Hs(bang, ten), 6);
        }

        [Theory]
        [InlineData(1000, 78)]   // vừa khít khe nhiệt 1 m: hai đài riêng
        [InlineData(1100, 76)]   // rộng hơn: hai cặp cột đôi ở khe nhiệt thành đài ghép
        public void DaiCocThietKeRongHonKheNhiet_ThanhDaiGhep_KhongChongNhau(double bx, int soMong)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(AppContext.BaseDirectory, "mau", "mau2_thep_2nhip_2x30x120.json")).CongTrinh!;
            ct.CauTruc.Clear();
            ct.KetCau!.Mong = new List<MongKhaiBao> { new() { LoaiCot = NhaXuong.Core.CauHinh.LoaiCot.Bien, Loai = LoaiMong.Coc, Bx = bx, By = 1500, H = 500, SoCoc = 2 } };
            var kc = DungMoHinh.Dung(ct).MoHinh!.KetCau;
            Assert.Equal(soMong, kc.Mong.Count);
            for (int i = 0; i < kc.Mong.Count; i++)
                for (int j = i + 1; j < kc.Mong.Count; j++)
                {
                    var (a, b) = (kc.Mong[i], kc.Mong[j]); var (ta, tb) = (kc.TimLoaiMong(a.Ma)!, kc.TimLoaiMong(b.Ma)!);
                    Assert.False(Math.Abs(a.X - b.X) < (ta.Bx + tb.Bx) / 2 - 1 && Math.Abs(a.Y - b.Y) < (ta.By + tb.By) / 2 - 1, $"{a.Ma} ({a.X}, {a.Y}) chồng {b.Ma} ({b.X}, {b.Y})");
                }
        }

        private static CongTrinh HaiTang()
        {
            var ct = Mau1(KieuCotThep.Vat);
            ct.KienTruc = null; ct.KhoiVanPhong = null;
            ct.KhoiNha.Nhip = new List<double> { 18000 };
            ct.KhoiNha.CaoDoDinhCot = 14000;
            ct.KhoiNha.NhieuTang = new NhieuTangKhaiBao { SoTang = 2, ChieuCaoTang = new List<double> { 7000 } };
            return ct;
        }

        [Fact]
        public void NhieuTang_ThietKe_TangDuoiDungTietDienDeu_TangTrenVat()
        {
            var kq = new ThietKeKhungThep().ThietKe(HaiTang());
            Assert.True(kq.HoiTu);
            var n = kq.Nhom.Single(x => x.Loai == LoaiCauKien.CotBien);
            Assert.NotNull(n.Nach);
            Assert.InRange(n.HeSoMax, 0.5, 1.0);
            Assert.All(n.CauKien.Where(c => c.CauKien.Ma.EndsWith("/T1")), c => Assert.Null(c.Nach));
            var tren = n.CauKien.Where(c => c.CauKien.Ma.EndsWith("/T2")).ToList();
            Assert.NotEmpty(tren);
            foreach (var c in tren)
            {
                Assert.Equal(n.Nach!.H, c.Nach!.H);
                // tại chỗ giật cấp có một điểm tiết diện đầy đủ và một điểm tiết diện chân đoạn vát
                var giat = c.CauKien.Diem.Where(d => d.ViTri.EndsWith("z = 7 m")).Select(d => Math.Round(d.ThamSoVat, 9)).OrderBy(x => x).ToList();
                Assert.Equal(new[] { 0.0, 1.0 }, giat);
            }
        }

        [Fact]
        public void NhieuTang_GiatCap_MoMenNhayDungBangLucDocNhanDoLechTim_EtabsTrungBoGiai()
        {
            var ct = HaiTang();
            ct.KetCau!.CotBien = new TietDienIKhaiBao { H = 900, B = 450, Tw = 16, Tf = 20 }; ct.KetCau.CotBienHChan = 450;
            var m0 = DungMoHinh.Dung(ct).MoHinh!;
            var l = new LapTaiTrong(m0, CauHinhTaiTrong.MacDinh(), new KhaiBaoTaiTrong());
            var tai = l.Lap();
            var dsd = new DungSoDoTinh(l, CauHinhNoiLuc.MacDinh(), new KhaiBaoNoiLuc());
            var kn = tai.Khung.First(k => !k.KhungDau); var sk = dsd.Dung(kn.Ten); var sd = sk.SoDo;
            var noi = sd.Thanh.Where(t => t.Loai == DungSoDoTinh.LoaiNoiGiatCap).ToList();
            Assert.Equal(2, noi.Count);
            Assert.All(noi, t => Assert.Equal(0.225, sd.ChieuDai(t), 6));
            var pt = new PhanTichNoiLuc(sk);
            foreach (var th in pt.Giai.KetQua)
            {
                var goi = th.PhanLuc.Values.Sum(r => r[1]);
                var dat = sd.LayTruongHop(th.Ma);
                Assert.Equal(-(dat.Nut.Sum(q => q.FZ) + dat.Thanh.Sum(q => (q.QZ1 + q.QZ2) / 2 * sd.ChieuDai(sd.Thanh[q.Thanh]))), goi, 1e-4);
                if (th.Ma == "TT1") Assert.InRange(goi / Math.Abs(kn.TongDung("TT1")), 0.999, 1.001);
                foreach (var t in noi)
                {
                    var tren = sd.Thanh.Single(x => x.Loai == "Cot" && x.NutDau == t.NutCuoi); var duoi = sd.Thanh.Single(x => x.Loai == "Cot" && x.NutCuoi == t.NutDau);
                    var a = GiaiKhung.NoiLucTai(th, tren.So, 0, sd.ChieuDai(tren)); var b = GiaiKhung.NoiLucTai(th, duoi.So, sd.ChieuDai(duoi), sd.ChieuDai(duoi));
                    // lực đứng của đoạn trên (đoạn vát nghiêng nhẹ) bằng lực dọc đoạn dưới khi không có tải đặt tại nút
                    Assert.Equal(Math.Abs(b.N) * 0.225, Math.Abs(a.M - b.M), 0.01);
                }
            }
            var bd = new DungMoHinhEtabs(l, dsd, tai);
            var m = bd.Dung(PhamViEtabs.KhungPhang);
            string edb = Path.Combine(Path.GetTempPath(), $"nx_v_{Guid.NewGuid():N}.edb");
            try
            {
                var ch = CauHinhEtabs.MacDinh();
                using var api = OApiPhanChieu.KetNoi(ch, Path.Combine(AppContext.BaseDirectory, "ETABSv1.dll"));
                var r = ChayEtabs.Chay(api, m, bd.Khung, ct.KetCau, ch, CauHinhThietKeThep.MacDinh().ThuVien.I, new Dictionary<string, KetQuaNhomPhanMem>(),
                    new TuyChonChayEtabs { ThietKe = false, TuChon = false, TepLuu = edb }, dsd.KhungDienHinh());
                Assert.True(r.SoSanh.SaiSoNoiLucMax < 1e-6, $"nội lực lệch {r.SoSanh.SaiSoNoiLucMax}");
                Assert.True(r.SoSanh.SaiSoChuyenViMax < 1e-6, $"chuyển vị lệch {r.SoSanh.SaiSoChuyenViMax}");
                var nhom = DongBoTietDien.TietDienChinh(m, ct.KetCau);
                Assert.Contains("cotVat", nhom.Keys); Assert.Equal("I900x450x16x20", nhom["cotBien"]);
            }
            finally { if (File.Exists(edb)) File.Delete(edb); }
        }

        [Fact]
        public void SoDoTinh_TimNghieng_CanBangTai_EtabsTrungBoGiai()
        {
            var ct = Mau1(KieuCotThep.Vat);
            ct.KetCau!.CotBien = new TietDienIKhaiBao { H = 650, B = 300, Tw = 6, Tf = 12 }; ct.KetCau.CotBienHChan = 300;
            var m0 = DungMoHinh.Dung(ct).MoHinh!;
            var l = new LapTaiTrong(m0, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(TepMau1));
            var tai = l.Lap();
            var dsd = new DungSoDoTinh(l, CauHinhNoiLuc.MacDinh(), KhaiBaoNoiLuc.DocTuMoHinh(TepMau1));
            var kn = tai.Khung.First(k => !k.KhungDau); var sk = dsd.Dung(kn.Ten); var sd = sk.SoDo;
            var c = m0.KetCau.Cot.First(x => x.TietDienChan != null && x.Cot.Y < 12000);
            var goi = sd.Nut.Where(n => n.Goi != LoaiGoi.Khong).OrderBy(n => n.Y).First();
            Assert.Equal(c.YChan / 1000, goi.Y, 6);
            Assert.True(sd.Thanh.Where(t => t.Loai == "Cot").Select(t => t.TietDien.Ten).Distinct().Count() >= 4);
            // tổng phản lực đứng của tĩnh tải bằng tổng tải đứng đã lập
            var pt = new PhanTichNoiLuc(sk);
            var tt = pt.Giai.KetQua.First(k => k.Ma == "TT1");
            Assert.InRange(tt.PhanLuc.Values.Sum(r => r[1]) / Math.Abs(kn.TongDung("TT1")), 0.999, 1.001);

            var bd = new DungMoHinhEtabs(l, dsd, tai);
            var m = bd.Dung(PhamViEtabs.KhungPhang);
            string edb = Path.Combine(Path.GetTempPath(), $"nx_v_{Guid.NewGuid():N}.edb");
            try
            {
                var ch = CauHinhEtabs.MacDinh();
                using var api = OApiPhanChieu.KetNoi(ch, Path.Combine(AppContext.BaseDirectory, "ETABSv1.dll"));
                var r = ChayEtabs.Chay(api, m, bd.Khung, ct.KetCau, ch, CauHinhThietKeThep.MacDinh().ThuVien.I, new Dictionary<string, KetQuaNhomPhanMem>(),
                    new TuyChonChayEtabs { ThietKe = false, TuChon = false, TepLuu = edb }, dsd.KhungDienHinh());
                Assert.True(r.SoSanh.SaiSoNoiLucMax < 1e-6, $"nội lực lệch {r.SoSanh.SaiSoNoiLucMax}");
                Assert.True(r.SoSanh.SaiSoChuyenViMax < 1e-6, $"chuyển vị lệch {r.SoSanh.SaiSoChuyenViMax}");
                var nhom = DongBoTietDien.TietDienChinh(m, ct.KetCau);
                Assert.Contains("cotVat", nhom.Keys); Assert.Equal("I650x300x6x12", nhom["cotBien"]);
            }
            finally { if (File.Exists(edb)) File.Delete(edb); }
        }
    }
}
