using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.ThietKeThep;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Thiết kế kết cấu thép (mốc 7 luồng A): công thức TCVN 5575 có lời giải tay, bảng φe, vòng chọn tiết diện, thuyết minh.</summary>
    public class ThietKeThepTests
    {
        private static string Mau(string ten) => Path.Combine(AppContext.BaseDirectory, "mau", ten + ".json");
        private const string M1 = "mau1_thep_1nhip_24x72";

        private static ThietKeKhungThep Tk(string ten, bool tuChon = true) => new(null, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(Mau(ten)), CauHinhNoiLuc.MacDinh(), KhaiBaoNoiLuc.DocTuMoHinh(Mau(ten))) { TuChon = tuChon };

        private static readonly Lazy<KetQuaThietKeThep> _kq1 = new(() => Tk(M1).ThietKe(DocGhiMoHinh.DocTep(Mau(M1)).CongTrinh!));

        // ───────────────────────────── công thức (lời giải tay) ─────────────────────────────

        [Fact]
        public void Phi_NenDungTam_LoiGiaiTay()
        {
            // λ̄ = 1, đường cong b: δ = 9,87·(1 − 0,04 + 0,09) + 1 = 11,3635; φ = 0,5·(11,3635 − √(11,3635² − 39,48)) = 0,9476
            Assert.Equal(0.9476, TieuChuanThep.Phi(1, LoaiDuongCong.B), 3);
            // λ̄ = 4 > 3,8: φ ≤ 7,6/λ̄² = 0,475
            Assert.True(TieuChuanThep.Phi(4, LoaiDuongCong.C) <= 7.6 / 16 + 1e-12);
            Assert.Equal(1, TieuChuanThep.Phi(0, LoaiDuongCong.A));
        }

        [Fact]
        public void PhiB_Mu_DoanTai_LoiGiaiTay()
        {
            // I400×250×6×12, lo = 5250: α = 8(5250·12/(400·250))²(1 + 0,5·400·6³/(250·12³)) = 3,49; ψ = 1,6 + 0,08α = 1,879; φ1 = ψ(Iy/Ix)(h/lo)²E/f = 1,233 → φb = 0,68 + 0,21φ1 = 0,939
            var t = TietDienKc.ChuI(400, 250, 6, 12);
            var pb = TieuChuanThep.PhiB(t, 5250, 230, 210000, TruongHopPsi.PhanBoCanhTren);
            Assert.Equal(3.49, pb.Alpha, 2);
            Assert.Equal(1.879, pb.Psi, 3);
            Assert.Equal(1.233, pb.Phi1, 3);
            Assert.Equal(0.939, pb.PhiB, 3);
            // μ cột chân ngàm: n = 0,32 → √(0,88/0,46) = 1,3831
            Assert.Equal(1.3831, TieuChuanThep.MuCotKhung(0.32, true), 4);
            // hai bánh xe P = 1 cách 3,5 m trên nhịp 6 m: M = 2P(L/2 − a/4)²/L = 1,5052 (lớn hơn một bánh PL/4 = 1,5)
            var (m, v, _) = ThietKePhu.DoanTai(6, new[] { 0.0, 3.5 }, 1);
            Assert.Equal(1.5052, m, 3);
            Assert.Equal(1 + 2.5 / 6, v, 2);   // dò bước rời rạc
        }

        [Fact]
        public void PhiE_BangNoiSuy_KhopJezekTrucTiep()
        {
            // bảng nhúng (tiết diện chuẩn, nội suy λ̄, m, ρ) so với Ježek trực tiếp trên tiết diện thực: lệch ≤ 3 %
            var t = TietDienKc.ChuI(400, 250, 6, 12);
            foreach (var (l, e) in new[] { (11056.0, 1441.0), (8000.0, 300.0), (11056.0, 7948.0) })
            {
                double bang = TieuChuanThep.PhiE(t, l, e, 230, 210000), jezek = TieuChuanThep.PhiEJezek(t, l, e, 230, 210000);
                Assert.InRange(bang / jezek, 0.97, 1.03);
            }
            // φe(m = 0) = φ (đường cong b) và φe giảm khi m tăng
            Assert.Equal(TieuChuanThep.Phi(1, LoaiDuongCong.B), TieuChuanThep.PhiEBang(1, 0, 0.5), 3);
            Assert.True(TieuChuanThep.PhiEBang(1.5, 2, 0.5) < TieuChuanThep.PhiEBang(1.5, 1, 0.5));
        }

        [Fact]
        public void GioiHanCucBo_LoiGiaiTay()
        {
            // cánh nén – uốn: (0,36 + 0,1·2,82)·√(210000/230) = 19,40
            Assert.Equal(19.40, TieuChuanThep.GioiHanCanhNen(2.824, 230, 210000), 1);
            // cánh dầm: 0,5·√(E/f) = 15,11
            Assert.Equal(15.11, TieuChuanThep.GioiHanCanhDam(230, 210000), 2);
        }

        // ───────────────────────────── vòng thiết kế ─────────────────────────────

        [Fact]
        public void Mau1_ChonTietDien_HoiTu_DatVaHeSoHopLy()
        {
            var kq = _kq1.Value;
            Assert.True(kq.HoiTu);
            Assert.Contains(kq.Nhom, n => n.Loai == LoaiCauKien.CotBien);
            Assert.Contains(kq.Nhom, n => n.Loai == LoaiCauKien.Keo);
            foreach (var n in kq.Nhom)
            {
                Assert.True(n.Dat, n.Ten);
                Assert.True(n.HeSoMax <= kq.CauHinh.HeSoSuDung.ToiDa + 0.01, $"{n.Ten} {n.HeSoMax}");
                // hoặc trong khoảng hợp lý, hoặc có ghi lý do
                Assert.True(n.HeSoMax >= kq.CauHinh.HeSoSuDung.HopLyTu || n.GhiChu != "", n.Ten);
            }
            Assert.All(kq.Phu!.TatCa, p => Assert.True(p.Dat, p.Ten));
            // tiết diện đã chọn ghi vào mô hình
            Assert.Equal(kq.Nhom.First(n => n.Loai == LoaiCauKien.CotBien).TietDien.H, kq.CongTrinh.KetCau!.CotBien!.H);
            Assert.Equal(kq.Nhom.First(n => n.Loai == LoaiCauKien.Keo).TietDien.H, kq.CongTrinh.KetCau.Keo!.H);
            Assert.NotNull(kq.CongTrinh.KetCau.XaGoMai);
            Assert.False(string.IsNullOrEmpty(kq.CongTrinh.KetCau.GiangMai));
            // mỗi cấu kiện có đủ nhóm điều kiện
            var cot = kq.Nhom.First(n => n.Loai == LoaiCauKien.CotBien).CauKien.First();
            foreach (var nh in new[] { NhomKiemTra.Ben, NhomKiemTra.OnDinhTongThe, NhomKiemTra.OnDinhCucBo, NhomKiemTra.DoManh })
                Assert.Contains(cot.Muc, m => m.Nhom == nh);
            Assert.Contains(kq.Nhom.SelectMany(n => n.BienDang), b => b.Ten.StartsWith("Độ võng kèo"));
            Assert.Contains(kq.Nhom.SelectMany(n => n.BienDang), b => b.Ten.StartsWith("Chuyển vị ngang đỉnh cột"));
        }

        [Fact]
        public void CotKhungGiapVanPhong_SanLaDiemGiangNgoaiMatPhang()
        {
            // Văn phòng 3 tầng (tầng 3,3 m) ở trục 1–3, A–B: cột khung trục 2 được sàn văn phòng giằng ngoài mặt phẳng tại mỗi cao độ sàn,
            // không lấy ly = cả chiều cao cột (lỗi cũ: hệ số ổn định ngoài mặt phẳng ≈ 7).
            string tep = Path.Combine(AppContext.BaseDirectory, "mau", "thu_vien_mau", "T2x24-7.5-10.5-5T-VP3.json");
            var tk = new ThietKeKhungThep(null, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(tep), CauHinhNoiLuc.MacDinh(), KhaiBaoNoiLuc.DocTuMoHinh(tep)) { TuChon = false };
            var kq = tk.ThietKe(DocGhiMoHinh.DocTep(tep).CongTrinh!);
            var ck = kq.Nhom.SelectMany(n => n.CauKien).ToList();
            var r2 = ck.Single(c => c.CauKien.Khung == "K-2" && c.CauKien.Ma == "C-A");
            var cA2 = r2.CauKien;
            Assert.True(cA2.DiemGiang.Count >= 2, string.Join("; ", cA2.DiemGiang));
            // các đoạn giằng ≤ tầng cao + cổ móng, không còn đoạn dài bằng cả cột
            var dg = cA2.DiemGiang.Append(0).Append(cA2.ChieuDai).OrderBy(z => z).ToList();
            Assert.True(dg.Zip(dg.Skip(1), (a, b) => b - a).Take(3).All(l => l < 4.0), string.Join("; ", dg));
            var oDinh = r2.Muc.Where(m => m.Ten == "Ổn định ngoài mặt phẳng").ToList();
            Assert.NotEmpty(oDinh);
            // khung xa văn phòng: không có điểm giằng do sàn
            var xa = ck.Where(c => c.CauKien.Ma == "C-A" && c.CauKien.Khung is not ("K-1" or "K-2" or "K-3")).ToList();
            Assert.NotEmpty(xa);
            Assert.All(xa, c => Assert.Empty(c.CauKien.DiemGiang));
        }

        [Fact]
        public void Mau1_ChiKiemTraMoHinhDaChon_CungHeSo()
        {
            var kq = _kq1.Value;
            var kt = Tk(M1, false).ThietKe(kq.CongTrinh);
            foreach (var n in kq.Nhom)
            {
                var m = kt.Nhom.First(x => x.Loai == n.Loai);
                Assert.Equal(n.TietDien.Ten, m.TietDien.Ten);
                Assert.Equal(n.HeSoMax, m.HeSoMax, 3);
            }
        }

        [Fact]
        public void KhungBtct_TuChoi()
        {
            var ct = DocGhiMoHinh.DocTep(Mau("mau3_btct_18x54_van_phong")).CongTrinh!;
            Assert.Throws<ArgumentException>(() => new ThietKeKhungThep().ThietKe(ct));
        }

        [Fact]
        public void ThuyetMinh_Docx_CoCanhBao_TungCauKien_BangTomTat()
        {
            var kq = _kq1.Value;
            var tl = ThuyetMinhThep.Tao(kq, "12/12/2026");
            string tep = Path.Combine(Path.GetTempPath(), "tm_thep_" + Guid.NewGuid().ToString("N") + ".docx");
            GhiDocx.Ghi(tl, tep);
            using (var z = ZipFile.OpenRead(tep))
            {
                using var r = new StreamReader(z.GetEntry("word/document.xml")!.Open());
                var x = r.ReadToEnd();
                Assert.Contains("CÔNG CỤ HỖ TRỢ THIẾT KẾ", x);
                Assert.Contains("BẢNG TIẾT DIỆN ĐÃ CHỌN", x.ToUpperInvariant());
                foreach (var ck in kq.Nhom.SelectMany(n => n.CauKien)) Assert.Contains($"Khung {ck.CauKien.Khung} – {ck.CauKien.Ma}", x);
                Assert.Contains("Kết luận", x);
            }
            File.Delete(tep);
            var bang = ThuyetMinhThep.TaoBang(kq);
            Assert.Equal(new[] { "TIET-DIEN", "KIEM-TRA", "BIEN-DANG" }, bang.Select(b => b.Ten));
            Assert.Equal(kq.Nhom.Count + kq.Phu!.TatCa.Count(), bang[0].Hang.Count);
        }
    }
}
