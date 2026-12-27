using System;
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
    /// <summary>Cột thép hình H cán nóng: bảng cỡ, tính toán chỉ chọn cỡ trong bảng, ETABS (.e2k và API) dùng đúng A, Ix, Iy có góc lượn.</summary>
    public class ThepHinhHTests
    {
        private static readonly string TepMau1 = Path.Combine(AppContext.BaseDirectory, "mau", "mau1_thep_1nhip_24x72.json");

        private static CongTrinh Mau1H()
        {
            var ct = DocGhiMoHinh.DocTep(TepMau1).CongTrinh!;
            ct.KhoiNha.KieuCotThep = KieuCotThep.HCanNong;
            return ct;
        }

        private static bool TrongBang(TietDienKc t) => ThepHinhH.Bang.Any(x => x.H == t.H && x.B == t.B && x.Tw == t.Tw && x.Tf == t.Tf);

        // A (cm²), Ix, Iy (cm⁴) theo bảng JIS G 3192
        [Theory]
        [InlineData(150, 150, 39.65, 1620, 563)]
        [InlineData(200, 200, 63.53, 4720, 1600)]
        [InlineData(250, 250, 91.43, 10700, 3650)]
        [InlineData(300, 300, 118.4, 20200, 6750)]
        [InlineData(350, 350, 171.9, 39800, 13600)]
        [InlineData(390, 300, 133.3, 37900, 7200)]
        [InlineData(400, 400, 218.7, 66600, 22400)]
        [InlineData(488, 300, 159.2, 68900, 8110)]
        [InlineData(588, 300, 187.2, 114000, 9010)]
        [InlineData(700, 300, 231.5, 197000, 10800)]
        [InlineData(800, 300, 263.5, 286000, 11700)]
        [InlineData(900, 300, 305.8, 404000, 12600)]
        public void DacTrung_KhopBangNhaSanXuat(double h, double b, double a, double ix, double iy)
        {
            var t = ThepHinhH.Bang.Single(x => x.H == h && x.B == b);
            Assert.InRange(t.A / 100 / a, 0.999, 1.001);
            Assert.InRange(t.Ix / 1e4 / ix, 0.995, 1.005);
            Assert.InRange(t.Iy / 1e4 / iy, 0.995, 1.005);
        }

        [Fact]
        public void ThietKe_ChiChonCoTrongBang_KeoVanToHop_ThuyetMinhNeuRo()
        {
            var tk = new ThietKeKhungThep(null, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(TepMau1), CauHinhNoiLuc.MacDinh(), KhaiBaoNoiLuc.DocTuMoHinh(TepMau1));
            var kq = tk.ThietKe(Mau1H());
            foreach (var n in kq.Nhom.Where(n => n.Loai is LoaiCauKien.CotBien or LoaiCauKien.CotGiua or LoaiCauKien.CotHoi))
            {
                Assert.True(TrongBang(n.TietDien), n.TietDien.Ten);
                Assert.True(n.TietDien.CanNong);
                Assert.InRange(n.HeSoMax, 0.01, 1.0);
            }
            Assert.False(kq.Nhom.Single(n => n.Loai == LoaiCauKien.Keo).TietDien.CanNong);
            // mô hình đã ghi tiết diện, dựng lại vẫn là thép hình có góc lượn
            var kc = DungMoHinh.Dung(kq.CongTrinh).MoHinh!.KetCau;
            Assert.True(kc.CotBien.CanNong);
            Assert.Equal(kq.Nhom.Single(n => n.Loai == LoaiCauKien.CotBien).TietDien.A, kc.CotBien.A, 6);
        }

        [Fact]
        public void Etabs_E2kCoHeSoGocLuon_ApiTrungBoGiaiPhanMem()
        {
            var ct = Mau1H();
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong);
            var l = new LapTaiTrong(kq.MoHinh!, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(TepMau1));
            var kqt = l.Lap();
            var dsd = new DungSoDoTinh(l, CauHinhNoiLuc.MacDinh(), KhaiBaoNoiLuc.DocTuMoHinh(TepMau1));
            var bd = new DungMoHinhEtabs(l, dsd, kqt);
            var m = bd.Dung(PhamViEtabs.KhungPhang);
            string goc = Path.Combine(Path.GetTempPath(), $"nx_h_{Guid.NewGuid():N}");
            try
            {
                GhiE2k.Ghi(m, goc + ".e2k", "01/01/2027");
                var dong = File.ReadAllLines(goc + ".e2k").Where(x => x.Contains("AMOD")).ToList();
                Assert.NotEmpty(dong);
                Assert.All(dong, x => Assert.Contains("\"H", x));

                var ch = CauHinhEtabs.MacDinh();
                using var api = OApiPhanChieu.KetNoi(ch, Path.Combine(AppContext.BaseDirectory, "ETABSv1.dll"));
                var r = ChayEtabs.Chay(api, m, bd.Khung, ct.KetCau, ch, CauHinhThietKeThep.MacDinh().ThuVien.I, new System.Collections.Generic.Dictionary<string, KetQuaNhomPhanMem>(),
                    new TuyChonChayEtabs { ThietKe = false, TuChon = false, TepLuu = goc + ".edb" }, dsd.KhungDienHinh());
                Assert.True(r.SoSanh.SaiSoNoiLucMax < 1e-6, $"nội lực lệch {r.SoSanh.SaiSoNoiLucMax}");
                Assert.True(r.SoSanh.SaiSoChuyenViMax < 1e-6, $"chuyển vị lệch {r.SoSanh.SaiSoChuyenViMax}");
                Assert.Empty(r.CanhBao);
            }
            finally { foreach (var d in new[] { ".e2k", ".edb" }) if (File.Exists(goc + d)) File.Delete(goc + d); }
        }
    }
}
