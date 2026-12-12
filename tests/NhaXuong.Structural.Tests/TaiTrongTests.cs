using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.Xuat;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Số liệu tính tay viết sẵn trong chú thích từng test (không gọi lại hàm của phần mềm để ra số mong đợi).</summary>
    public class TaiTrongTests
    {
        private static readonly CauHinhTaiTrong Ch = CauHinhTaiTrong.MacDinh();
        private static string Mau(string ten) => Path.Combine(AppContext.BaseDirectory, "mau", ten + ".json");

        private static MoHinhDaDung Dung(string ten)
        {
            var d = DocGhiMoHinh.DocTep(Mau(ten));
            var kq = DungMoHinh.Dung(d.CongTrinh!);
            Assert.True(kq.ThanhCong);
            return kq.MoHinh!;
        }

        private static readonly Dictionary<string, KetQuaTaiTrong> _cache = new();
        private static KetQuaTaiTrong Lap(string ten)
        {
            lock (_cache)
            {
                if (!_cache.TryGetValue(ten, out var kq)) _cache[ten] = kq = LapTaiTrong.Lap(Dung(ten), Ch, KhaiBaoTaiTrong.DocTuMoHinh(Mau(ten)));
                return kq;
            }
        }

        /// <summary>Công trình thử: thép 1 nhịp 24 m, 12 bước 6 m, đỉnh cột 8 m, dốc 10 %, vùng II-B, địa hình B, không cầu trục.</summary>
        private static MoHinhDaDung XuongThu(Action<CongTrinh>? sua = null)
        {
            var ct = new CongTrinh
            {
                ThongTin = new ThongTinCongTrinh { Ten = "Thử", DiaDiem = new DiaDiem { VungGio = "II-B", DangDiaHinh = DangDiaHinh.B } },
                KhoiNha = new KhoiNha { LoaiKhung = LoaiKhung.ThepTienChe, Nhip = new() { 24000 }, BuocCot = Enumerable.Repeat(6000.0, 12).ToList(), CaoDoDinhCot = 8000, DoDocMai = 10 },
            };
            sua?.Invoke(ct);
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return kq.MoHinh!;
        }

        // ───────────────────────────── gió ─────────────────────────────

        [Theory]
        // k = 2,01 (z/zg)^(2/α):
        // B, z = 10: 2,01 × (10/274,32)^(2/9,5) = 2,01 × 0,49797 = 1,0009
        // B, z = 3 < zmin = 4,57: 2,01 × (4,57/274,32)^(0,21053) = 0,8488
        // A, z = 10: 2,01 × (10/213,36)^(2/11,5) = 1,1804
        // C, z = 10: 2,01 × (10/365,76)^(2/7) = 0,7187
        [InlineData("B", 10, 1.0009)]
        [InlineData("B", 3, 0.8488)]
        [InlineData("A", 10, 1.1804)]
        [InlineData("C", 10, 0.7187)]
        public void HeSoK_KhopTinhTay(string dh, double z, double k) =>
            Assert.Equal(k, TinhGio.HeSoK(Ch.Gio.DiaHinh[dh], z), 3);

        [Fact]
        public void W0_TieuVungA_Giam()
        {
            // II-A: 0,95 − 0,12 = 0,83; III-B: 1,25
            Assert.Equal(0.83, Ch.Gio.LayW0("II-A", out _), 6);
            Assert.Equal(1.25, Ch.Gio.LayW0("III-B", out _), 6);
            Assert.Throws<ArgumentException>(() => Ch.Gio.LayW0("VII", out _));
        }

        [Fact]
        public void HeSoKhiDong_NoiSuyTheoGocDoc()
        {
            // β = arctan(0,1) = 5,7106°, t = (5,7106 − 5)/10 = 0,07106
            // G: −1,2 + (−0,8 + 1,2) t = −1,1716; H: −0,6 + 0,3 t = −0,5787; J: −0,6 − 0,4 t = −0,6284
            double b = Math.Atan(0.1) * 180 / Math.PI;
            Assert.Equal(-1.1716, TinhGio.NoiSuyMai(Ch.Gio.MaiTheta0, b, "G")[0], 3);
            Assert.Equal(-0.5787, TinhGio.NoiSuyMai(Ch.Gio.MaiTheta0, b, "H")[0], 3);
            Assert.Equal(-0.6284, TinhGio.NoiSuyMai(Ch.Gio.MaiTheta0, b, "J")[0], 3);
            // Góc nhỏ hơn 5° lấy hàng 5°
            Assert.Equal(-1.7, TinhGio.NoiSuyMai(Ch.Gio.MaiTheta0, 2, "F")[0], 6);
            // Tường: h/d = 9,401/24,4 = 0,3853 → D = 0,7 + 0,1 (0,1353/0,75) = 0,7180; E = −0,3 − 0,2 (0,1803) = −0,3361
            var (d, e) = TinhGio.HeSoTuong(Ch.Gio.TuongDE, 9.401 / 24.4);
            Assert.Equal(0.7180, d, 3);
            Assert.Equal(-0.3361, e, 3);
        }

        /// <summary>Đối chiếu Ví dụ 12, Hướng dẫn TCVN 2737:2023 Phần 2 (IBST): nhà công nghiệp 36 × 100 m, h = 10,2 m, mái dốc 8,5°,
        /// gió thổi vào đầu hồi 36 m. Hình 49 in: mái −1,5 / −1,3 / −0,67 / −0,57; tường −1,2 / −0,8 / −0,5 / +0,7 / −0,3.</summary>
        [Fact]
        public void HeSoKhiDong_KhopViDu12HuongDanIbst()
        {
            Assert.Equal(-1.5, TinhGio.NoiSuyMai(Ch.Gio.MaiTheta90, 8.5, "F")[0], 0.006);
            Assert.Equal(-1.3, TinhGio.NoiSuyMai(Ch.Gio.MaiTheta90, 8.5, "G")[0], 0.006);
            Assert.Equal(-0.67, TinhGio.NoiSuyMai(Ch.Gio.MaiTheta90, 8.5, "H")[0], 0.006);
            Assert.Equal(-0.57, TinhGio.NoiSuyMai(Ch.Gio.MaiTheta90, 8.5, "I")[0], 0.006);
            var (d, e) = TinhGio.HeSoTuong(Ch.Gio.TuongDE, 10.2 / 100);
            Assert.Equal(0.7, d, 6);
            Assert.Equal(-0.3, e, 6);
            Assert.Equal(-1.2, Ch.Gio.TuongABC["A"]);
            Assert.Equal(-0.8, Ch.Gio.TuongABC["B"]);
            Assert.Equal(-0.5, Ch.Gio.TuongABC["C"]);
        }

        [Fact]
        public void TichPhanVung_DungRanhGioi()
        {
            // Dải 3…9 m, vùng A đến 3,56 (−1,2), B sau đó (−0,8): (0,56 × −1,2 + 5,44 × −0,8) / 6 = −0,8373
            double tp = TinhGio.TichPhan(3, 9, new[] { 3.56, 18.6 }, x => x < 3.56 ? -1.2 : x < 18.6 ? -0.8 : -0.5);
            Assert.Equal(-0.8373, tp / 6, 3);
        }

        [Fact]
        public void Gio_XuongThu_KhopTinhTay()
        {
            var kq = LapTaiTrong.Lap(XuongThu(), Ch);
            var g = kq.Gio!;
            // W3s,10 = 0,852 × 0,95 = 0,8094; h = 8 + 0,1 × 12,2 (đến mép mái) + lớp mái… = đỉnh mái mô hình
            Assert.Equal(0.8094, g.W3s10, 4);
            double k = 2.01 * Math.Pow(g.H / 274.32, 2 / 9.5);
            Assert.Equal(k, g.K, 6);
            Assert.Equal(0.8094 * k * 0.85, g.WDonVi, 6);
            // Khung giữa (trục 7), gió trái → phải, ci = +0,2: tường đón gió q = (D − 0,2) × Wk/c × 6
            var kh = kq.Khung.First(x => x.Ten == "7");
            var t = kh.Tai.First(x => x.TruongHop == "GIO1" && x.PhanTu == "C-A" && x.Kieu == KieuTai.PhanBo);
            Assert.Equal((g.CeD0 - 0.2) * g.WDonVi * 6, t.Q1, 6);
            Assert.True(t.Q1 > 0, "Tường đón gió ở trục A phải đẩy theo +Y");
            // Tường khuất gió (trục B) bị hút ra ngoài → cũng theo +Y
            var tB = kh.Tai.First(x => x.TruongHop == "GIO1" && x.PhanTu == "C-B" && x.Kieu == KieuTai.PhanBo);
            Assert.Equal(-(g.CeE0 - 0.2), tB.Q1 / (g.WDonVi * 6), 6);
            // Mái đón gió vùng H: (−0,5787 − 0,2) × Wk/c × 6 (hút, âm)
            var h = kh.Tai.Where(x => x.TruongHop == "GIO1" && x.PhanTu == "K1").OrderBy(x => x.A).Last();
            Assert.Equal((-0.5787 - 0.2) * g.WDonVi * 6, h.Q1, 2);
        }

        [Fact]
        public void Gio_DocNha_KhungDauHoiLayVungA_B()
        {
            var kq = LapTaiTrong.Lap(XuongThu(), Ch);
            var g = kq.Gio!;
            // e90 = min(B; 2h) = min(24,4; 2h); khung trục 2 nhận dải 3…9 m (toạ độ trục), mép tường x0 = −0,2
            // (cột biên đầu hồi lệch tâm nên khung 1 ở x = b/2, dải khung 2 bắt đầu sau 3 m một chút)
            double e = Math.Min(24.4, 2 * g.H), xA = -0.2 + e / 5, xB = -0.2 + e;
            var kh = kq.Khung.First(x => x.Ten == "2");
            double a = kh.XTrai, b = kh.XPhai;
            Assert.True(a > 3 && a < 3.1 && b == 9);
            double ceTb = ((xA - a) * -1.2 + (b - xA) * (b < xB ? -0.8 : -0.5)) / (b - a);
            var t = kh.Tai.First(x => x.TruongHop == "GIO5" && x.PhanTu == "C-A" && x.Kieu == KieuTai.PhanBo);
            Assert.Equal((ceTb - 0.2) * g.WDonVi * (b - a), t.Q1, 4);
        }

        [Fact]
        public void Gio_CuaTroi_CoTaiTrenDoVaMaiCuaTroi()
        {
            var kq = Lap("mau2_thep_2nhip_2x30x120");
            var kh = kq.Khung.First(x => x.Ten == "9");
            Assert.NotNull(kh.Tim("CTD1-T"));
            var g = kq.Gio!;
            var don = kh.Tai.First(x => x.TruongHop == "GIO1" && x.PhanTu == "CTD1-T");
            Assert.Equal((0.7 - 0.2) * g.WDonVi * kh.BeRongTai, don.Q1, 6);
            var khuat = kh.Tai.First(x => x.TruongHop == "GIO1" && x.PhanTu == "CTD1-P");
            Assert.Equal((0.6 + 0.2) * g.WDonVi * kh.BeRongTai, khuat.Q1, 6);
            Assert.Contains(kh.Tai, x => x.TruongHop == "GIO1" && x.PhanTu == "CTM1-T" && x.Q1 < 0);
            // Phần mái chính dưới cửa trời không nhận gió
            var lo = (13.5, 16.5);
            Assert.DoesNotContain(kh.Tai, x => x.TruongHop == "GIO1" && x.PhanTu.StartsWith("K") && x.A < lo.Item2 - 1e-6 && x.B > lo.Item1 + 1e-6);
            // Nhịp sau lấy ce cấu hình
            Assert.Contains(kh.Tai, x => x.TruongHop == "GIO1" && x.PhanTu == "K3" && Math.Abs(x.Q1 - (-0.6 - 0.2) * g.WDonVi * 6) < 1e-6);
        }

        // ───────────────────────────── cầu trục ─────────────────────────────

        [Fact]
        public void CauTruc_TongTungDo_MotVaHaiCauTruc()
        {
            // Bước 6 m hai bên, K = 3,5: một cầu trục Σy = 1 + (1 − 3,5/6) = 1,4167
            Assert.Equal(1.4167, TinhCauTruc.TongTungDo(6, 6, TinhCauTruc.ViTriBanh(1, 2, 5, 3.5)), 4);
            // Hai cầu trục B = 5, K = 3,5: bánh 0; 3,5; 5; 8,5 → đặt bánh 5 tại gối: 0,1667 + 0,75 + 1 + 0,4167 = 2,3333
            Assert.Equal(2.3333, TinhCauTruc.TongTungDo(6, 6, TinhCauTruc.ViTriBanh(2, 2, 5, 3.5)), 4);
            // Khung đầu (chỉ một bên): 1 + (1 − 3,5/6) = 1,4167 vẫn đạt khi cả hai bánh cùng phía
            Assert.Equal(1.4167, TinhCauTruc.TongTungDo(0, 6, TinhCauTruc.ViTriBanh(1, 2, 5, 3.5)), 4);
        }

        [Fact]
        public void CauTruc_ApLucBanh_KhopTinhTay()
        {
            // Q = 5 T = 49,05 kN; G = 14,667 T = 143,88 kN; Gxe = 21,582 kN; Lk = 22; l = 1; n0 = 2
            // Pmax = [(143,88 − 21,582)/2 + (49,05 + 21,582) × 21/22] / 2 = 64,285 kN
            // Pmin = (49,05 + 143,88)/2 − 64,285 = 32,180 kN
            var (pmax, pmin) = TinhCauTruc.ApLucBanh(49.05, 143.88, 21.582, 22, 1, 2);
            Assert.Equal(64.285, pmax, 0.005);
            Assert.Equal(32.180, pmin, 0.005);
        }

        [Fact]
        public void CauTruc_Mau1_DmaxDminT()
        {
            var kq = Lap("mau1_thep_1nhip_24x72");
            var c = Assert.Single(kq.CauTruc);
            // Dmax = 64,285 × 1,4167 = 91,07; Dmin = 32,180 × 1,4167 = 45,59; T1 = 0,05 (49,05 + 21,582)/2 = 1,7658; T = 2,5016
            Assert.Equal(91.07, c.DMax, 1);
            Assert.Equal(45.59, c.DMin, 1);
            Assert.Equal(1.7658, c.T1, 3);
            Assert.Equal(2.5016, c.T, 2);
            // Đặt lên khung: Dmax tại tim ray (λ = 1 m), cột C1 h = 600 → e = 1 − 0,3 = 0,7 m; M = −91,07 × 0,7
            var kh = kq.Khung.First(x => x.Ten == "7");
            var m = kh.Tai.First(x => x.TruongHop == "CT1-DT" && x.PhanTu == "C-A" && x.Kieu == KieuTai.MoMen);
            Assert.Equal(-91.07 * 0.7, m.Q1, 0);
            // Lực hãm dọc: 0,1 × Pmax × 1 bánh hãm = 6,43 kN
            Assert.Equal(6.43, c.TDoc, 1);
        }

        [Fact]
        public void CauTruc_KhaiBaoCatalogue_ThayGiaTriThamKhao()
        {
            var kb = new KhaiBaoTaiTrong { CauTruc = { new KhaiBaoCauTruc { PMax = 70, PMin = 25, XeCon = 20, BeRong = 5000, KhoangCachBanh = 3500 } } };
            var kq = LapTaiTrong.Lap(Dung("mau1_thep_1nhip_24x72"), Ch, kb);
            var c = Assert.Single(kq.CauTruc);
            Assert.Equal(70, c.PMax);
            Assert.Equal(70 * 1.4167, c.DMax, 1);
            Assert.DoesNotContain(kq.ThongBao, t => t.DuongDan == "taiTrong.cauTruc[0]");
        }

        [Fact]
        public void CauTruc_HaiNhip_HeSoHaiCauTruc085()
        {
            var kq = Lap("mau2_thep_2nhip_2x30x120");
            var td = kq.TacDong.First(t => t.Ma == "CAU_TRUC");
            // Mỗi nhịp 4 phương án (Dmax trái/phải × T ±) + hai nhịp cùng hoạt động 4 vị trí × 2 nhịp chịu T × 2 chiều = 16
            Assert.Equal(4 + 4 + 16, td.BienThe.Count);
            var hai = td.BienThe.First(b => b.ThanhPhan.Count == 3);
            Assert.Equal(0.85, hai.ThanhPhan[0].HeSo, 6);
            Assert.Equal(0.85, hai.ThanhPhan[1].HeSo, 6);
            Assert.Equal(1.0, Math.Abs(hai.ThanhPhan[2].HeSo), 6);
        }

        // ───────────────────────────── tĩnh tải, hoạt tải ─────────────────────────────

        [Fact]
        public void TinhTai_LopMai_KhopTinhTay()
        {
            var m = Dung("mau1_thep_1nhip_24x72");
            var l = new LapTaiTrong(m, Ch);
            var lop = TinhTinhTai.LopMai(l);
            // Tôn 0,47: 78,5 × 0,00047 × 1,15 = 0,042429; bông thuỷ tinh 50 mm × 24 kg/m³ = 1,2 kg/m² = 0,011772; lưới 0,01; xà gồ 0,07
            Assert.Equal(0.042429, lop[0].G, 5);
            Assert.Equal(0.011772, lop[1].G, 5);
            Assert.Equal(0.042429 + 0.011772 + 0.01 + 0.07, lop.Sum(x => x.G), 5);
        }

        [Fact]
        public void TietDienISoBo_DienTich()
        {
            var l = new LapTaiTrong(Dung("mau1_thep_1nhip_24x72"), Ch);
            // Tiết diện có trong mô hình kết cấu (cột biên I600×250 của mốc 6) → lấy đúng diện tích của mô hình kết cấu (một nguồn)
            var cot = l.M.KetCau.CotBien;
            Assert.Equal(600, cot.H); Assert.Equal(250, cot.B);
            Assert.Equal(cot.A / 1e6, TinhTinhTai.DienTichI(l, 600, 250).A, 9);
            // Tiết diện không có trong mô hình: quy tắc sơ bộ tai_trong.json. I700×300: tw = max(6; 700/100) = 7, tf = max(8; 300/25) = 12:
            // A = 2·300·12 + 676·7 = 11932 mm²
            Assert.Equal(11932e-6, TinhTinhTai.DienTichI(l, 700, 300).A, 9);
        }

        [Fact]
        public void TinhTai_TongTrenKhungGiua_BangDienTichNhanTai()
        {
            var kq = Lap("mau1_thep_1nhip_24x72");
            var kh = kq.Khung.First(x => x.Ten == "7");
            // Lớp mái (theo hình chiếu bằng) × 6 m × bề rộng mái 25 m (mép mái −0,5 … 24,5)
            double gMai = (0.042429 + 0.011772 + 0.01 + 0.07) * 6 * 25.0 / (1 / Math.Sqrt(1 + 0.01));
            double tong = kh.Tai.Where(t => t.TruongHop.StartsWith("TT") && t.PhanTu.StartsWith("K") && t.Kieu == KieuTai.PhanBo && !t.DienGiai.StartsWith("Bản thân")).Sum(t => t.HopLuc());
            Assert.Equal(gMai, tong, 1);
        }

        [Fact]
        public void HoatTaiMai_MoiNhipMotTruongHop()
        {
            var kq = Lap("mau2_thep_2nhip_2x30x120");
            Assert.NotNull(kq.TimTruongHop("HTM1"));
            Assert.NotNull(kq.TimTruongHop("HTM2"));
            var td = kq.TacDong.First(t => t.Ma == "HT_MAI");
            Assert.Equal(3, td.BienThe.Count); // nhịp 1, nhịp 2, toàn mái
            // Khung 9, nhịp 1: 0,3 × 6 × (0,5 + 30 − 3 m lỗ cửa trời) = 49,5 kN + mái cửa trời 0,3 × 6 × 3,6 = 6,48
            var kh = kq.Khung.First(x => x.Ten == "9");
            Assert.Equal(0.3 * 6 * (30.5 - 3) + 0.3 * 6 * 3.6, kh.TongDung("HTM1"), 1);
        }

        [Fact]
        public void HoatTaiSan_TheoCongNangPhong()
        {
            var kq = Lap("mau3_btct_18x54_van_phong");
            Assert.NotNull(kq.TimTruongHop("HTS"));
            var kh = kq.Khung.First(x => x.Ten == "2");
            Assert.Contains(kh.Tai, t => t.TruongHop == "HTS" && t.DienGiai.StartsWith("Hành lang: B4 3"));
            Assert.Contains(kh.Tai, t => t.TruongHop == "HTS" && t.DienGiai.Contains("Phòng họp: C1 3"));
            // Sàn tầng 2 tại +3,6 m, bản 120 mm: 25 × 0,12 = 3 kN/m²
            var san = kh.Tai.First(t => t.TruongHop == "TT2" && t.PhanTu == "S2");
            Assert.Equal(3.0 * kh.BeRongTai, san.Q1, 1);
            Assert.Equal(3.6, kh.Tim("S2")!.Z0, 6);
            Assert.Equal("HTS", kq.TacDong.First(t => t.Ma == "HT_SAN").BienThe[0].ThanhPhan[0].Ma);
        }

        [Fact]
        public void TenPhong_KhongDau()
        {
            Assert.Equal("phong hop", TinhHoatTai.KhongDau("Phòng họp"));
            Assert.Equal("dau", TinhHoatTai.KhongDau("Đầu"));
        }

        // ───────────────────────────── tổ hợp ─────────────────────────────

        [Fact]
        public void ToHop_HeSoPsi_TheoThuTu()
        {
            var kq = Lap("mau1_thep_1nhip_24x72");
            // TT + gió chủ đạo + hoạt tải mái thứ hai: GIO1 = 2,1 × 1,0; HTM = 1,3 × 0,9 = 1,17; TT1 = 1,05
            var th = kq.ToHop.FirstOrDefault(t => t.Loai == LoaiToHop.CoBan && t.HeSo.TryGetValue("GIO1", out var g) && Math.Abs(g - 2.1) < 1e-9
                && t.HeSo.TryGetValue("HTM", out var h) && Math.Abs(h - 1.17) < 1e-9 && !t.HeSo.Keys.Any(k => k.StartsWith("CT")));
            Assert.NotNull(th);
            Assert.Equal(1.05, th!.HeSo["TT1"], 9);
            // Ba tác động: thứ ba lấy 0,7: cầu trục Dmax trái 1,2 × 0,7 = 0,84
            Assert.Contains(kq.ToHop, t => t.Loai == LoaiToHop.CoBan && t.HeSo.TryGetValue("CT1-DT", out var c) && Math.Abs(c - 0.84) < 1e-9 && t.HeSo.ContainsKey("GIO1") && t.HeSo.ContainsKey("HTM"));
            // Tiêu chuẩn: tĩnh tải ×1
            Assert.All(kq.ToHop.Where(t => t.Loai == LoaiToHop.TieuChuan), t => Assert.Equal(1.0, t.HeSo["TT1"], 9));
            // Có lợi: 0,9 × TT + 2,1 × gió
            var cl = kq.ToHop.Where(t => t.Loai == LoaiToHop.CoBanTinhTaiCoLoi).ToList();
            Assert.Equal(kq.TacDong.First(t => t.Ma == "GIO").BienThe.Count, cl.Count);
            Assert.All(cl, t => Assert.Equal(0.9, t.HeSo["TT1"], 9));
        }

        [Fact]
        public void ToHop_KhongTrungVaMoiTacDongMotPhuongAn()
        {
            var kq = Lap("mau1_thep_1nhip_24x72");
            var khoa = kq.ToHop.Select(t => (t.Loai, string.Join(";", t.HeSo.OrderBy(x => x.Key).Select(x => $"{x.Key}={x.Value:0.0000}")))).ToList();
            Assert.Equal(khoa.Count, khoa.Distinct().Count());
            var gio = kq.TruongHop.Where(t => t.TacDong == "GIO").Select(t => t.Ma).ToHashSet();
            Assert.All(kq.ToHop, t => Assert.True(t.HeSo.Keys.Count(gio.Contains) <= 1));
        }

        [Fact]
        public void ToHop_DacBiet_KhiCoKhaiBao()
        {
            var kb = new KhaiBaoTaiTrong { DacBiet = { new KhaiBaoTaiDacBiet { Ten = "Va xe nâng vào cột", PhanTu = "C-A", Huong = "Ngang", ViTri = 1000, GiaTri = 50 } } };
            var kq = LapTaiTrong.Lap(XuongThu(), Ch, kb);
            var db = kq.ToHop.Where(t => t.Loai == LoaiToHop.DacBiet).ToList();
            Assert.NotEmpty(db);
            // TT ×1, tải đặc biệt ×1, gió chủ đạo 0,5 × 2,1 = 1,05
            Assert.Contains(db, t => t.HeSo["DB1"] == 1.0 && t.HeSo.TryGetValue("GIO1", out var g) && Math.Abs(g - 1.05) < 1e-9 && t.HeSo["TT1"] == 1.0);
            Assert.Equal(13, kq.Khung.Count(k => k.Tai.Any(t => t.TruongHop == "DB1")));
        }

        // ───────────────────────────── xuất bảng ─────────────────────────────

        [Fact]
        public void CongThuc_ThayHang()
        {
            Assert.Equal("=C5*D5", GhiBang.CongThucTaiHang("=C{r}*D{r}", 5));
            Assert.Equal("=C3*C9", GhiBang.CongThucTaiHang("=C{r-2}*C{r+4}", 5));
            Assert.Equal("AA", GhiBang.TenCot(26));
        }

        [Fact]
        public void XuatXlsxCsv_DuTrang()
        {
            var kq = Lap("mau1_thep_1nhip_24x72");
            var thu = Path.Combine(Path.GetTempPath(), "nx_tt_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(thu);
            var tep = Path.Combine(thu, "a.xlsx");
            GhiBang.GhiXlsx(kq.Bang, tep);
            using (var z = ZipFile.OpenRead(tep))
            {
                Assert.Contains(z.Entries, e => e.FullName == "xl/workbook.xml");
                Assert.Equal(kq.Bang.Count, z.Entries.Count(e => e.FullName.StartsWith("xl/worksheets/sheet")));
                using var r = new StreamReader(z.GetEntry("xl/workbook.xml")!.Open());
                var wb = r.ReadToEnd();
                foreach (var t in new[] { "TinhTai", "HoatTai", "Gio", "CauTruc", "TaiKhung", "ToHop", "CanCu" }) Assert.Contains($"name=\"{t}\"", wb);
            }
            foreach (var b in kq.Bang) GhiBang.GhiCsv(b, Path.Combine(thu, b.Ten + ".csv"));
            var dong = File.ReadAllLines(Path.Combine(thu, "ToHop.csv"));
            Assert.Equal(kq.ToHop.Count + 1, dong.Length);
            Directory.Delete(thu, true);
        }

        [Fact]
        public void BaMau_LapDuTaiMoiKhung()
        {
            foreach (var ten in new[] { "mau1_thep_1nhip_24x72", "mau2_thep_2nhip_2x30x120", "mau3_btct_18x54_van_phong" })
            {
                var kq = Lap(ten);
                Assert.False(kq.ThongBao.CoLoi, ten);
                Assert.All(kq.Khung, k =>
                {
                    Assert.Contains(k.Tai, t => t.TruongHop == "TT1");
                    Assert.Contains(k.Tai, t => t.TruongHop == "GIO1");
                    Assert.True(k.TongDung("TT1") > 0);
                });
                // Mọi trường hợp tải xuất hiện trong ít nhất một tổ hợp
                Assert.All(kq.TruongHop, t => Assert.Contains(kq.ToHop, h => h.HeSo.ContainsKey(t.Ma)));
                // Mọi hệ số cấu hình có căn cứ
                Assert.All(kq.TruongHop, t => Assert.False(string.IsNullOrWhiteSpace(t.CanCu), t.Ma));
            }
        }
    }
}
