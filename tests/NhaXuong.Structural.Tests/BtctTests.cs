using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.Btct;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Mốc 7 – luồng B: thiết kế BTCT & móng. Giá trị "tay" dưới đây là kết quả của tools/kiem_chung_btct.py
    /// (lời giải tay viết độc lập, không gọi mã C#) và bảng Timoshenko.</summary>
    public class BtctTests
    {
        private static string Mau(string ten) => Path.Combine(AppContext.BaseDirectory, "mau", ten + ".json");

        [Theory]
        [InlineData("C1", "eta", 1.0784)]
        [InlineData("C1", "Ne", 106.5983)]
        [InlineData("C1", "Mgh", 109.0145)]
        [InlineData("C2", "x", 294.1257)]
        [InlineData("C2", "sigmaS", -75.5237)]
        [InlineData("C2", "Ne", 307.7831)]
        [InlineData("C2", "Mgh", 343.7991)]
        [InlineData("D1", "AsYc", 1287.0357)]
        [InlineData("D1", "Mgh", 559.8488)]
        [InlineData("D1", "Qgh", 188.2517)]
        [InlineData("D1", "sigmaSL", 178.9742)]
        [InlineData("D1", "acrc", 0.2958)]
        [InlineData("M1", "ptb", 95.5652)]
        [InlineData("M1", "pmax", 127.3333)]
        [InlineData("M1", "S", 7.8111)]
        [InlineData("M1", "chocThung", 0.2526)]
        [InlineData("M1", "AsL", 552.897)]
        [InlineData("MC", "Pmax", 310.2292)]
        [InlineData("MC", "n", 4)]
        public void KiemChung_PhanMem_KhopTinhTay(string ck, string ma, double tay)
        {
            var g = KiemChungBtct.TinhPhanMem().Single(x => x.CauKien.StartsWith(ck + " ") && x.Ma == ma);
            Assert.True(Math.Abs(g.GiaTri - tay) <= 0.005 * Math.Abs(tay) + 1e-4, $"{ck}.{ma}: phần mềm {g.GiaTri}, tay {tay}");
        }

        [Theory]
        [InlineData("vuongKhop", 0.0479)]
        [InlineData("vuongKhopW", 0.00406)]
        [InlineData("vuongNgam", 0.0231)]
        [InlineData("vuongNgamMep", -0.0513)]
        [InlineData("chuNhat2", 0.1017)]
        public void TamKirchhoff_KhopBangTimoshenko(string ma, double sach)
        {
            var g = KiemChungBtct.TinhPhanMem().Single(x => x.CauKien.StartsWith("S1") && x.Ma == ma);
            Assert.True(Math.Abs(g.GiaTri - sach) <= 0.01 * Math.Abs(sach), $"{ma}: {g.GiaTri} so với {sach}");
        }

        [Fact]
        public void DamChiuUon_HamLuongVaCotThepDoi()
        {
            var ch = CauHinhBtct.MacDinh();
            var bt = ch.LayBeTong("B20"); var th = ch.LayThep("CB400-V");
            // αm > αR → cần cốt nén
            var u = TinhTietDien.Uon(400e6, 200, 450, 40, bt, th);
            Assert.True(u.CanThepNen);
            Assert.True(u.AsNenYc > 0);
            // khả năng với cốt thép yêu cầu ≥ M
            var (mgh, _) = TinhTietDien.MGh(200, 450, u.AsYc, u.AsNenYc, 40, bt, th);
            Assert.True(mgh >= 400e6 * 0.999);
        }

        [Fact]
        public void Mau3_ThietKe_HoiTu_DatVaGhiVaoMoHinh()
        {
            string tep = Mau("mau3_btct_18x54_van_phong");
            var doc = DocGhiMoHinh.DocTep(tep);
            var tk = new ThietKeBtct(doc.CongTrinh!, null, KhaiBaoBtct.DocTuMoHinh(tep), kbTai: KhaiBaoTaiTrong.DocTuMoHinh(tep), kbNl: KhaiBaoNoiLuc.DocTuMoHinh(tep));
            var kq = tk.Chay();
            Assert.True(kq.HoiTu);
            Assert.True(kq.Dat, string.Join("; ", kq.Bang.Where(b => b.KetLuan != "ĐẠT").Select(b => b.Ma)));
            foreach (var n in new[] { "CotBien", "Keo", "CotVanPhong", "DamVanPhong" }) Assert.True(kq.TietDien.ContainsKey(n), n);
            Assert.All(kq.Bang, b => Assert.InRange(b.HeSo, 0.05, 1.0 + 1e-9));
            Assert.True(kq.SanDay >= 80);

            // ghi vào mô hình và đọc lại: tiết diện + móng đã thiết kế được Core dùng cho bản vẽ
            var mong = tk.KhaiBaoMong();
            string json = XuatThietKeBtct.CapNhatJson(File.ReadAllText(tep), kq, doc.CongTrinh!.KetCau, mong);
            var doc2 = DocGhiMoHinh.DocChuoi(json);
            Assert.NotNull(doc2.CongTrinh);
            var kc = doc2.CongTrinh!.KetCau!;
            Assert.Equal(kq.TietDien["CotBien"].H, kc.CotBien!.H);
            Assert.Equal(kq.TietDien["Keo"].H, kc.Keo!.H);
            Assert.Equal(kq.TietDien["DamVanPhong"].H, kc.VanPhong!.DamH);
            Assert.Equal(kq.SanDay, kc.VanPhong!.SanDay);
            var dung = DungMoHinh.Dung(doc2.CongTrinh!);
            Assert.True(dung.ThanhCong);
            var mh = dung.MoHinh!.KetCau;
            Assert.Equal(kq.TietDien["CotBien"].H, mh.CotBien.H);
            var kb = mong.First(m => m.LoaiCot == LoaiCot.Bien);
            var lm = mh.LoaiMong.First(l => mh.Mong.Any(m => m.Ma == l.Ma && m.LoaiCot == LoaiCot.Bien));
            Assert.Equal(kb.Bx, lm.Bx);
            Assert.Equal(kb.By, lm.By);
            Assert.Equal(kb.H, lm.H);

            // thuyết minh: cảnh báo công cụ hỗ trợ + mục kết luận
            var t = XuatThietKeBtct.TaoThuyetMinh(kq, CauHinhBtct.MacDinh().CanhBao, "01/01/2027");
            Assert.Contains("kỹ sư", t.CanhBaoDau, StringComparison.OrdinalIgnoreCase);
            Assert.Contains(t.Khoi, k => k.Chu.Contains("KẾT LUẬN"));
            Assert.Equal(3, XuatThietKeBtct.TaoBang(kq).Count);
        }

        /// <summary>Nền một lớp, cọc dài: phải ra đúng hệ số A0 = 2,441; B0 = 1,621; C0 = 1,751 của phụ lục A.</summary>
        [Fact]
        public void CocChiuNgang_NenMotLop_KhopHeSoPhuLucA()
        {
            const double ei = 13800, k = 6000;
            var lop = new[] { new CocChiuNgang.Lop(100, k, null) };
            var tuDo = new CocChiuNgang(300, 24, ei, lop, ngam: false);
            var ngam = new CocChiuNgang(300, 24, ei, lop);
            double al = System.Math.Pow(k * 0.95 / (3 * ei), 0.2), dv = 1 / (al * al * al * ei);
            Assert.Equal(al, ngam.Alpha, 9);
            Assert.InRange(tuDo.Y0 / dv, 2.441 * 0.99, 2.441 * 1.01);
            Assert.InRange(ngam.Y0 / dv, 0.940 * 0.98, 0.940 * 1.02);   // A0 − B0²/C0
            Assert.InRange(ngam.MDau * al, 0.926 * 0.98, 0.926 * 1.02); // B0/C0
            Assert.InRange(tuDo.MDau, 0, 1e-6);
            Assert.InRange(tuDo.MMax * al, 0.75, 0.79);
        }

        [Theory]
        [InlineData(1, 1.75)] [InlineData(5, 1.75)] [InlineData(6, 1.65)] [InlineData(12, 1.55)] [InlineData(21, 1.4)]
        public void GammaKNho_TheoSoCoc(int n, double g) => Assert.Equal(g, NhaXuong.Core.QuyTac.NenDat.GammaKNho(n));

        [Fact]
        public void Mau2_KhungThep_ChiThietKeMongCoc_SoCocHopLy()
        {
            string tep = Mau("mau2_thep_2nhip_2x30x120");
            var doc = DocGhiMoHinh.DocTep(tep);
            var tk = new ThietKeBtct(doc.CongTrinh!, null, KhaiBaoBtct.DocTuMoHinh(tep), kbTai: KhaiBaoTaiTrong.DocTuMoHinh(tep), kbNl: KhaiBaoNoiLuc.DocTuMoHinh(tep));
            var kq = tk.Chay();
            Assert.Empty(kq.CauKien);
            Assert.NotEmpty(kq.Mong);
            Assert.All(kq.Mong, m => { Assert.True(m.LaCoc); Assert.InRange(m.SoCoc, 2, 9); Assert.True(m.Tm.Dat); });
            // khung thép: không ghi đè tiết diện cột/kèo thép
            string json = XuatThietKeBtct.CapNhatJson(File.ReadAllText(tep), kq, doc.CongTrinh!.KetCau, tk.KhaiBaoMong());
            var kc = DocGhiMoHinh.DocChuoi(json).CongTrinh!.KetCau!;
            Assert.Null(kc.CotBien);
            Assert.Equal(kq.Mong.Count, kc.Mong!.Count);
        }
    }
}
