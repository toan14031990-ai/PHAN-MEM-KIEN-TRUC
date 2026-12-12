using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.Xuat;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Bộ giải nội lực khung phẳng: bài mẫu có lời giải tay, cân bằng, đối xứng, liên kết, dựng sơ đồ từ 3 mẫu.</summary>
    public class NoiLucTests
    {
        private static string Mau(string ten) => Path.Combine(AppContext.BaseDirectory, "mau", ten + ".json");
        private const string M1 = "mau1_thep_1nhip_24x72", M2 = "mau2_thep_2nhip_2x30x120", M3 = "mau3_btct_18x54_van_phong";

        private static LapTaiTrong Lap(string ten)
        {
            var d = DocGhiMoHinh.DocTep(Mau(ten));
            var kq = DungMoHinh.Dung(d.CongTrinh!);
            Assert.True(kq.ThanhCong);
            var l = new LapTaiTrong(kq.MoHinh!, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(Mau(ten)));
            l.Lap();
            return l;
        }

        private static SoDoKhung SoDo(string ten, string? khung = null, KhaiBaoNoiLuc? kb = null)
        {
            var d = new DungSoDoTinh(Lap(ten), CauHinhNoiLuc.MacDinh(), kb);
            return d.Dung(khung ?? d.KhungDienHinh());
        }

        private static TietDienTinh Td(double i = 2e-4, double a = 1e4) => new() { E = 2.1e8, A = a, I = i };

        // ───────────────────────────── lời giải tay ─────────────────────────────

        [Fact]
        public void BaiMau_CoLoiGiaiTay_SaiSoRatNho()
        {
            var ds = KiemChung.Chay();
            Assert.True(ds.Count >= 45);
            foreach (var d in ds) Assert.True(d.SaiSoTuongDoi < 1e-6, $"{d.Bai} – {d.DaiLuong}: đáp án {d.DapAn}, phần mềm {d.PhanMem}");
        }

        [Fact]
        public void DamDonGian_TaiDeu_SoTinhTay()
        {
            // L = 8 m, q = 5 kN/m: M giữa = 5·64/8 = 40 kNm; R = 20 kN; một thanh duy nhất, M lấy trong thân thanh.
            var s = new SoDoTinh();
            int a = s.ThemNut(0, 0, LoaiGoi.Khop), b = s.ThemNut(8, 0, LoaiGoi.Truot);
            int t = s.ThemThanh(a, b, Td());
            s.LayTruongHop("q").Thanh.Add(new TaiThanh(t, 0, -5, 0, -5));
            var g = GiaiKhung.Giai(s);
            Assert.Equal(40, g.NoiLucTai("q", t, 4).M, 9);
            Assert.Equal(20, g.LayKetQua("q").PhanLuc[a][1], 9);
            Assert.Equal(0, g.NoiLucTai("q", t, 4).V, 9);
        }

        [Fact]
        public void DamNghieng_TaiNgang_LucDocVaCat()
        {
            // Thanh nghiêng 3-4-5 (dài 5 m), ngàm chân, lực ngang P = 10 kN ở đầu tự do (+Y).
            // Hình chiếu lên trục thanh (0,6; 0,8): N đầu = 6 kN kéo; V = 10·0,8 = 8 kN (dương: lực gối theo +y địa phương); M ngàm = −P·z = −10·4 = −40 → thớ căng phía +y.
            var s = new SoDoTinh();
            int a = s.ThemNut(0, 0, LoaiGoi.Ngam), b = s.ThemNut(3, 4);
            int t = s.ThemThanh(a, b, Td(2e-4, 1e-2));
            s.LayTruongHop("P").Nut.Add(new TaiNut(b, 10, 0, 0));
            var g = GiaiKhung.Giai(s);
            var nl = g.NoiLucTai("P", t, 0);
            Assert.Equal(6, nl.N, 9);
            Assert.Equal(8, nl.V, 9);
            Assert.Equal(40, Math.Abs(nl.M), 9);
            Assert.Equal(-10, g.LayKetQua("P").PhanLuc[a][0], 9);
            Assert.Equal(40, g.LayKetQua("P").PhanLuc[a][2], 9);
        }

        [Fact]
        public void SoDoBienHinh_BaoLoi()
        {
            // Cột chân khớp, đỉnh tự do: biến hình (xoay quanh chân).
            var s = new SoDoTinh();
            int a = s.ThemNut(0, 0, LoaiGoi.Khop), b = s.ThemNut(0, 5);
            s.ThemThanh(a, b, Td());
            s.LayTruongHop("P").Nut.Add(new TaiNut(b, 1, 0, 0));
            var ex = Assert.Throws<SoDoBienHinhException>(() => GiaiKhung.Giai(s));
            Assert.Contains("biến hình", ex.Message);
        }

        [Fact]
        public void NutMoiThanhDeuKhop_GiuXoayThem_KhongAnhHuongNoiLuc()
        {
            // Khung 3 khớp: nút nóc có hai thanh đều khớp → phần mềm giữ xoay nút; H = qL²/(8(h+f)).
            var ds = KiemChung.Chay().Where(d => d.Bai == "B12").ToList();
            Assert.Equal(4, ds.Count);
            Assert.All(ds, d => Assert.True(d.SaiSoTuongDoi < 1e-6));
        }

        // ───────────────────────────── dựng sơ đồ từ mô hình ─────────────────────────────

        [Theory]
        [InlineData(M1, null)]
        [InlineData(M2, null)]
        [InlineData(M3, null)]
        [InlineData(M3, "2")]
        public void BaMau_CanBang_VaTongTaiDungKhopBangTai(string mau, string? khung)
        {
            var k = SoDo(mau, khung);
            var pt = new PhanTichNoiLuc(k);
            foreach (var kq in pt.Giai.KetQua)
            {
                double quy = Math.Max(1, Math.Abs(kq.TongTai.FZ) + Math.Abs(kq.TongTai.FY));
                Assert.True(Math.Abs(kq.DuCanBang.FY) < 1e-8 * quy && Math.Abs(kq.DuCanBang.FZ) < 1e-8 * quy, $"{kq.Ma}: dư {kq.DuCanBang}");
                // Tổng tải đứng của sơ đồ tính = tổng tải đứng của bảng tải mốc 4 (không mất, không nhân đôi tải khi chia thanh / nắn hình học)
                Assert.Equal(k.Khung.TongDung(kq.Ma), -kq.TongTai.FZ - TaiDungTuGioVaPhapTuyen(k, kq.Ma), 6);
            }
        }

        /// <summary>Phần thành phần đứng của tải pháp tuyến (gió mái) – bảng tải TongDung chỉ cộng tải hướng "Dung".</summary>
        private static double TaiDungTuGioVaPhapTuyen(SoDoKhung k, string th)
        {
            double tong = 0;
            foreach (var t in k.Khung.Tai.Where(t => t.TruongHop == th && t.Huong == HuongTai.PhapTuyen))
            {
                var p = k.Khung.Tim(t.PhanTu)!;
                double dy = Math.Abs(p.Y1 - p.Y0), l = Math.Sqrt((p.Y1 - p.Y0) * (p.Y1 - p.Y0) + (p.Z1 - p.Z0) * (p.Z1 - p.Z0));
                // pháp tuyến hướng vào mặt mái: thành phần đứng = −cos α; hợp lực = q · L_thật
                tong += t.HopLuc(p) * dy / l;
            }
            return tong;
        }

        [Fact]
        public void Mau1_KhungDoiXung_TinhTaiChoNoiLucDoiXung()
        {
            var k = SoDo(M1);
            var pt = new PhanTichNoiLuc(k);
            var g = pt.Giai;
            var ca = k.Tim("C-A")!; var cb = k.Tim("C-B")!;
            var ma = g.NoiLucTai("TT1", ca.Thanh.First(), 0);
            var mb = g.NoiLucTai("TT1", cb.Thanh.First(), 0);
            Assert.Equal(ma.M, -mb.M, 6); // đối xứng gương: mô men chân ngược dấu theo quy ước cột đi lên
            Assert.Equal(ma.N, mb.N, 6);
            Assert.True(ma.N < 0); // cột chịu nén
            var nutA = k.SoDo.Nut[k.SoDo.Thanh[ca.Thanh.Last()].NutCuoi];
            var nutB = k.SoDo.Nut[k.SoDo.Thanh[cb.Thanh.Last()].NutCuoi];
            Assert.Equal(g.ChuyenViNut("TT1", nutA.So).UY, -g.ChuyenViNut("TT1", nutB.So).UY, 9);
        }

        [Fact]
        public void Mau1_LienKet_ChanNgamVaKeoNoiCung_CoNach()
        {
            var k = SoDo(M1);
            Assert.Equal(2, k.SoDo.Nut.Count(n => n.Goi == LoaiGoi.Ngam));
            Assert.DoesNotContain(k.SoDo.Thanh, t => t.KhopDau || t.KhopCuoi);
            Assert.Contains(k.SoDo.Thanh, t => t.TietDien.Ten.StartsWith("Nách"));
            // đỉnh cột trùng một nút của kèo (kèo liên tục qua đỉnh cột, có đoạn vươn mái)
            var dinh = k.SoDo.Thanh[k.Tim("C-A")!.Thanh.Last()].NutCuoi;
            Assert.Contains(k.Tim("K1")!.Thanh, t => k.SoDo.Thanh[t].NutDau == dinh || k.SoDo.Thanh[t].NutCuoi == dinh);
        }

        [Fact]
        public void KhaiBaoChanCotKhop_MomenChanBangKhong()
        {
            var k = SoDo(M1, null, new KhaiBaoNoiLuc { ChanCot = "Khop" });
            Assert.Equal(2, k.SoDo.Nut.Count(n => n.Goi == LoaiGoi.Khop));
            var pt = new PhanTichNoiLuc(k);
            foreach (var th in pt.Giai.KetQua.Select(x => x.Ma))
                Assert.Equal(0, pt.Giai.NoiLucTai(th, k.Tim("C-A")!.Thanh.First(), 0).M, 6);
        }

        [Fact]
        public void Mau2_DoCuaTroiNoiVaoKeo_ChanKhop()
        {
            var k = SoDo(M2);
            foreach (var p in k.PhanTu.Where(p => p.Loai == "CuaTroiDung"))
            {
                var t0 = k.SoDo.Thanh[p.Thanh.First()];
                Assert.True(t0.KhopDau);
                // nút chân đố là nút của một thanh kèo
                Assert.Contains(k.PhanTu.Where(x => x.Loai == "Keo").SelectMany(x => x.Thanh), t => k.SoDo.Thanh[t].NutDau == t0.NutDau || k.SoDo.Thanh[t].NutCuoi == t0.NutDau);
            }
            Assert.Equal(3, k.SoDo.Nut.Count(n => n.Goi == LoaiGoi.Ngam));
        }

        [Fact]
        public void Mau3_BtctLapGhep_KeoKhopDauCot_VanPhongCoCotVaDamSan()
        {
            var k = SoDo(M3);
            Assert.True(k.SoDo.Thanh[k.Tim("C-A")!.Thanh.Last()].KhopCuoi);
            var pt = new PhanTichNoiLuc(k);
            foreach (var th in pt.Giai.KetQua.Select(x => x.Ma))
                Assert.Equal(0, pt.Giai.NoiLucTai(th, k.Tim("C-A")!.Thanh.Last(), k.SoDo.ChieuDai(k.SoDo.Thanh[k.Tim("C-A")!.Thanh.Last()])).M, 6);

            var vp = SoDo(M3, "2");
            Assert.Equal(2, vp.PhanTu.Count(p => p.Loai == "CotVanPhong"));
            Assert.Equal(4, vp.SoDo.Nut.Count(n => n.Goi == LoaiGoi.Ngam));
            var s2 = vp.Tim("S2")!;
            Assert.Equal(2, s2.Thanh.Count(t => vp.SoDo.Thanh[t].KhopDau || vp.SoDo.Thanh[t].KhopCuoi));
        }

        // ───────────────────────────── bộ chuyển mô hình kết cấu → sơ đồ tính ─────────────────────────────

        [Theory]
        [InlineData(M1)]
        [InlineData(M2)]
        [InlineData(M3)]
        public void SoDoTuMoHinhKetCau_TrungNutVaTenThanh(string mau)
        {
            var l = Lap(mau);
            var d = new DungSoDoTinh(l);
            foreach (var ten in d.TenKhung)
            {
                var k = d.Dung(ten);
                Assert.NotNull(k.KhungKc);
                // mọi nút của khung kết cấu có nút sơ đồ tính trùng (sai lệch < 0,1 mm – làm tròn toạ độ 0,1 mm của mô hình kết cấu)
                Assert.True(DungSoDoTinh.DoLechHinhHoc(k) < 0.1, $"{ten}: lệch {DungSoDoTinh.DoLechHinhHoc(k)} mm");
                // mọi thanh của khung kết cấu xuất hiện trong sơ đồ tính dưới đúng tên
                var maSd = k.SoDo.Thanh.Select(t => t.MaKc).ToHashSet();
                foreach (var t in k.KhungKc!.Thanh) Assert.Contains(t.Ma, maSd);
                // tiết diện + E của thanh cột = tiết diện mô hình kết cấu
                foreach (var t in k.SoDo.Thanh.Where(t => t.Loai == "Cot"))
                {
                    var tk = k.KhungKc.Thanh.First(x => x.Ma == t.MaKc).TietDienDau;
                    Assert.Equal(tk.E * 1000, t.TietDien.E, 6);
                    Assert.Equal(tk.Ix / 1e12, t.TietDien.I, 12);
                }
                // chân cột tại mặt móng của mô hình kết cấu
                double zMong = l.M.KetCau.ZMatMong / 1000;
                Assert.Contains(k.SoDo.Nut, n => n.Goi != LoaiGoi.Khong && Math.Abs(n.Z - zMong) < 1e-6);
            }
        }

        [Fact]
        public void SoDoTuMoHinhKetCau_EBeTongMotNguon_CotHoiKhop_NachVat()
        {
            // BTCT: E của cột, dầm mái = E của mô hình kết cấu (ket_cau.json, B20 = 27 500 MPa); noi_luc.json cũng B20
            var k3 = SoDo(M3);
            Assert.All(k3.SoDo.Thanh.Where(t => t.Loai is "Cot" or "Keo"), t => Assert.Equal(27500e3, t.TietDien.E, 3));
            Assert.Equal(27500, CauHinhNoiLuc.MacDinh().VatLieu["btct"].E);
            // khung đầu hồi thép: cột hồi có trong sơ đồ, chân khớp, đầu khớp với kèo
            var d1 = new DungSoDoTinh(Lap(M1));
            var dh = d1.Dung(d1.TenKhung.First());
            var ch = dh.PhanTu.Where(p => p.Loai == "CotHoi").ToList();
            Assert.NotEmpty(ch);
            foreach (var p in ch)
            {
                Assert.Equal(LoaiGoi.Khop, dh.SoDo.Nut[dh.SoDo.Thanh[p.Thanh.First()].NutDau].Goi);
                Assert.True(dh.SoDo.Thanh[p.Thanh.Last()].KhopCuoi);
            }
            new PhanTichNoiLuc(dh); // giải được (không biến hình)
            // nách vát: chia nhiều đoạn, h giảm dần từ mặt cột
            var k1 = SoDo(M1);
            var nach = k1.SoDo.Thanh.Where(t => t.TietDien.Ten.StartsWith("Nách") && t.MaKc == "K-A-B-1").Select(t => t.TietDien.I).ToList();
            Assert.True(nach.Count >= 4);
            for (int i = 1; i < nach.Count; i++) Assert.True(nach[i] < nach[i - 1]);
        }

        [Fact]
        public void ToHop_BaoChuaMoiToHop()
        {
            var pt = new PhanTichNoiLuc(SoDo(M1));
            var rnd = new Random(1);
            for (int n = 0; n < 50; n++)
            {
                var th = pt.ToHopTinhToan[rnd.Next(pt.ToHopTinhToan.Count)];
                int i = rnd.Next(pt.Diem.Count);
                var v = pt.TheoToHop(th, i);
                Assert.True(v.M <= pt.Bao[i].M.Max + 1e-9 && v.M >= pt.Bao[i].M.Min - 1e-9);
                Assert.True(v.N <= pt.Bao[i].N.Max + 1e-9 && v.N >= pt.Bao[i].N.Min - 1e-9);
                // tổ hợp = Σ hệ số × trường hợp
                double m = th.HeSo.Sum(kv => kv.Value * pt.TheoTruongHopMa(kv.Key, i).M);
                Assert.Equal(m, v.M, 9);
            }
        }

        [Fact]
        public void XuatBang_VaSoDoJson()
        {
            var pt = new PhanTichNoiLuc(SoDo(M1));
            var bang = pt.TaoBang("Thử");
            Assert.Contains(bang, b => b.Ten == "BaoNoiLuc" && b.Hang.Count > 0);
            Assert.Contains(bang, b => b.Ten == "PhanLuc" && b.Hang.Count > 0);
            var dir = Path.Combine(Path.GetTempPath(), "nx_noiluc_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            GhiBang.GhiXlsx(bang, Path.Combine(dir, "a.xlsx"));
            GhiSoDoTinh.Ghi(pt, Path.Combine(dir, "a.json"));
            Assert.True(new FileInfo(Path.Combine(dir, "a.xlsx")).Length > 1000);
            Assert.Contains("\"lucDauThanh\"", File.ReadAllText(Path.Combine(dir, "a.json")));
            Directory.Delete(dir, true);
        }
    }
}
