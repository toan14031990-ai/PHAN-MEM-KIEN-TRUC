using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Xuất ETABS .e2k (mốc 8 luồng B): cấu trúc tệp, tham chiếu, toạ độ dựng lại, tổng tải đọc lại từ tệp = tổng tải sơ đồ,
    /// gối, khớp, tiết diện, tổ hợp, giá trị kỳ vọng. Giải lại bằng PyNite ở tools/kiem_chung_e2k.py.</summary>
    public class EtabsTests
    {
        private static string Mau(string ten) => Path.Combine(AppContext.BaseDirectory, "mau", ten + ".json");
        private const string M1 = "mau1_thep_1nhip_24x72", M2 = "mau2_thep_2nhip_2x30x120", M3 = "mau3_btct_18x54_van_phong";

        private sealed record Bo(LapTaiTrong Lap, KetQuaTaiTrong Kq, DungSoDoTinh Dsd);

        private static Bo Chuan(string ten)
        {
            var d = DocGhiMoHinh.DocTep(Mau(ten));
            var kq = DungMoHinh.Dung(d.CongTrinh!);
            Assert.True(kq.ThanhCong);
            var l = new LapTaiTrong(kq.MoHinh!, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(Mau(ten)));
            var kqt = l.Lap();
            return new Bo(l, kqt, new DungSoDoTinh(l, CauHinhNoiLuc.MacDinh(), KhaiBaoNoiLuc.DocTuMoHinh(Mau(ten))));
        }

        private static (MoHinhEtabs M, DungMoHinhEtabs Bd, string Tep, ThongKeE2k Tk, Bo B) Xuat(string ten, PhamViEtabs pv)
        {
            var b = Chuan(ten);
            var bd = new DungMoHinhEtabs(b.Lap, b.Dsd, b.Kq);
            var m = bd.Dung(pv);
            string tep = Path.Combine(Path.GetTempPath(), $"nx_etabs_{ten}_{pv}_{Guid.NewGuid():N}.e2k");
            var tk = GhiE2k.Ghi(m, tep, "01/01/2027");
            return (m, bd, tep, tk, b);
        }

        /// <summary>
        /// Máy Windows định dạng số kiểu Việt (dấu phẩy thập phân): tệp .e2k và thông báo kiểm tra
        /// vẫn phải dùng dấu chấm, đọc lại vẫn đạt.
        /// </summary>
        [Fact]
        public void TepE2k_MayDinhDangViVN_VanDungDauCham()
        {
            var cu = System.Globalization.CultureInfo.CurrentCulture;
            var cuUi = System.Globalization.CultureInfo.CurrentUICulture;
            var vi = new System.Globalization.CultureInfo("vi-VN");
            Assert.Equal(",", vi.NumberFormat.NumberDecimalSeparator);
            System.Globalization.CultureInfo.CurrentCulture = vi;
            System.Globalization.CultureInfo.CurrentUICulture = vi;
            try
            {
                var (m, _, tep, _, _) = Xuat(M1, PhamViEtabs.KhongGian);
                try
                {
                    var kt = KiemTraE2k.Doc(tep, m);
                    Assert.True(kt.Dat, string.Join("\n", kt.Loi.Take(20)));
                    Assert.Contains(kt.ThongTin, t => t.Contains("lệch lớn nhất 0.000 mm"));
                    Assert.DoesNotContain(kt.ThongTin, t => t.Contains("0,000 mm"));
                }
                finally { File.Delete(tep); }
            }
            finally
            {
                System.Globalization.CultureInfo.CurrentCulture = cu;
                System.Globalization.CultureInfo.CurrentUICulture = cuUi;
            }
        }

        [Theory]
        [InlineData(M1, PhamViEtabs.KhongGian)]
        [InlineData(M1, PhamViEtabs.KhungPhang)]
        [InlineData(M2, PhamViEtabs.KhongGian)]
        [InlineData(M3, PhamViEtabs.KhongGian)]
        [InlineData(M3, PhamViEtabs.KhungPhang)]
        public void TepE2k_DocLaiDatCauTruc_ToaDoTrungMoHinh(string ten, PhamViEtabs pv)
        {
            var (m, _, tep, tk, b) = Xuat(ten, pv);
            try
            {
                var kt = KiemTraE2k.Doc(tep, m);
                Assert.True(kt.Dat, string.Join("\n", kt.Loi.Take(20)));
                Assert.Equal(m.Thanh.Count, kt.Duong.Count);
                Assert.Equal(m.TietDien.Count, kt.TietDien.Count);
                Assert.Equal(b.Kq.TruongHop.Count, kt.Pattern.Count);
                Assert.Equal(b.Kq.ToHop.Count + 2, kt.ToHop.Count); // + BAO-TTGH1, BAO-TTGH2
                Assert.Contains(kt.ThongTin, t => t.Contains("lệch lớn nhất 0.000 mm"));
                Assert.True(tk.LechCaoDoMax < 1e-4);
                // Mỗi thanh của sơ đồ khung phẳng có mặt (một hoặc nhiều đoạn), đủ mọi khung
                Assert.Equal(b.Dsd.TenKhung.Count(), m.AnhXa.Select(a => a.Khung).Distinct().Count());
                Assert.All(m.AnhXa, a => Assert.NotEmpty(a.Thanh3D));
                Assert.All(File.ReadAllLines(tep), d => Assert.True(d.All(c => c < 128), d));
            }
            finally { File.Delete(tep); }
        }

        /// <summary>Tổng lực mỗi load pattern tính lại từ VĂN BẢN tệp .e2k (tải nút + hợp lực tải thanh × chiều dài dựng lại) bằng tổng tải
        /// của các sơ đồ khung phẳng mà bộ giải dùng (kiểm tra cả chia đoạn, đảo chiều, gộp tải, dấu GRAV).</summary>
        [Theory]
        [InlineData(M1, PhamViEtabs.KhongGian)]
        [InlineData(M2, PhamViEtabs.KhungPhang)]
        [InlineData(M3, PhamViEtabs.KhongGian)]
        public void TongTaiDocLaiTuTep_BangTongTaiSoDoTinh(string ten, PhamViEtabs pv)
        {
            var (m, bd, tep, _, _) = Xuat(ten, pv);
            try
            {
                var kt = KiemTraE2k.Doc(tep);
                Assert.True(kt.Dat, string.Join("\n", kt.Loi.Take(10)));
                var tong = new Dictionary<string, (double FY, double FZ)>();
                foreach (var (_, _, sk) in bd.Khung)
                {
                    var g = GiaiKhung.Giai(sk.SoDo);
                    for (int i = 0; i < sk.SoDo.TruongHop.Count; i++)
                    {
                        var ma = DungMoHinhEtabs.TenAscii(sk.SoDo.TruongHop[i].Ma);
                        var t = g.KetQua[i].TongTai;
                        tong[ma] = tong.TryGetValue(ma, out var v) ? (v.FY + t.FY, v.FZ + t.FZ) : (t.FY, t.FZ);
                    }
                }
                foreach (var kv in tong)
                {
                    var f = kt.TongTai[kv.Key];
                    Assert.True(Math.Abs(f.FY - kv.Value.FY) < 1e-6 * Math.Max(1, Math.Abs(kv.Value.FY)), $"{kv.Key}: FY tệp {f.FY} ≠ sơ đồ {kv.Value.FY}");
                    Assert.True(Math.Abs(f.FZ - kv.Value.FZ) < 1e-6 * Math.Max(1, Math.Abs(kv.Value.FZ)), $"{kv.Key}: FZ tệp {f.FZ} ≠ sơ đồ {kv.Value.FZ}");
                    Assert.Equal(0, f.FX, 9);
                }
            }
            finally { File.Delete(tep); }
        }

        [Fact]
        public void KhongGian_CoDuCauKienDocNha_KhopHaiDau_TietDienTuMoHinhKetCau()
        {
            var (m, _, tep, _, b) = Xuat(M1, PhamViEtabs.KhongGian);
            File.Delete(tep);
            var kc = b.Lap.M.KetCau;
            foreach (var nhom in new[] { "XaGoMai", "XaGoTuong", "ThanhChong", "GiangMai", "GiangCot", "DamCauTruc" })
                Assert.Contains(m.Thanh, t => t.Nhom == nhom);
            Assert.DoesNotContain(m.CanhBao, c => c.StartsWith("Bỏ qua"));
            foreach (var t in m.Thanh.Where(t => t.Thanh2D < 0))
                Assert.True(t.M2I && t.M3I && t.M2J && t.M3J && t.TI, $"{t.Nhom} {t.MaKc} phải khớp hai đầu");
            Assert.Contains(m.TietDien, t => t.Ten == DungMoHinhEtabs.TenAscii(kc.XaGoMai.Ten));
            Assert.Contains(m.TietDien, t => t.Ten == DungMoHinhEtabs.TenAscii(kc.CotBien.Ten));
            Assert.Contains(m.TietDien, t => t.Ten == DungMoHinhEtabs.TenAscii(kc.DamCauTruc!.Ten));
            // Số khoang xà gồ = số hàng xà gồ × số khoang giữa khung (13 khung, bước 6 m)
            Assert.Equal(kc.XaGoMaiDs.Count * 12, m.Thanh.Count(t => t.Nhom == "XaGoMai"));
            // Dầm cầu trục: mỗi khoang mỗi ray một dầm
            Assert.Equal(kc.DamCauTrucDs.Count, m.Thanh.Count(t => t.Nhom == "DamCauTruc"));
            // Mọi đầu cấu kiện dọc nhà nằm trên một khung (X của khung)
            var xs = m.Thanh.Where(t => t.Thanh2D >= 0).SelectMany(t => new[] { m.Nut[t.NutI].X }).Distinct().ToList();
            foreach (var t in m.Thanh.Where(t => t.Thanh2D < 0))
                Assert.Contains(xs, x => Math.Abs(x - m.Nut[t.NutI].X) < 1e-9);
        }

        [Fact]
        public void KhungPhang_MoiNutGiuNgoaiMatPhang_GoiDungLienKet()
        {
            var (m, _, tep, _, b) = Xuat(M1, PhamViEtabs.KhungPhang);
            File.Delete(tep);
            Assert.All(m.Nut, n => Assert.True(n.UX && n.RY && n.RZ));
            Assert.DoesNotContain(m.Thanh, t => t.Thanh2D < 0);
            // Mẫu 1 có cầu trục: chân cột khung ngàm (đủ 6 bậc), chân cột hồi khớp (không giữ RX)
            var sd = b.Dsd.Dung(b.Dsd.KhungDienHinh()).SoDo;
            int soNgam = sd.Nut.Count(n => n.Goi == LoaiGoi.Ngam);
            Assert.True(soNgam >= 2);
            var chan = m.Nut.Where(n => n.UY && n.UZ).ToList();
            Assert.Contains(chan, n => n.RX);
            Assert.Contains(m.Nut, n => n.UY && n.UZ && !n.RX); // chân cột hồi khung đầu hồi
            // Cột khung xoay 90° (trục mạnh trong mặt phẳng khung), kèo không xoay
            Assert.All(m.Thanh.Where(t => t.Nhom == "Cot"), t => Assert.Equal(90, t.Goc));
            Assert.All(m.Thanh.Where(t => t.Nhom == "Keo"), t => Assert.Equal(0, t.Goc));
            // Cột hồi khớp đầu trên cả trong và ngoài mặt phẳng
            Assert.Contains(m.Thanh, t => t.Nhom == "CotHoi" && t.M3J && t.M2J);
        }

        [Fact]
        public void Btct_KeoGacKhop_KhongCoNutBienHinhXoay_VatLieuBeTongTheoE()
        {
            var (m, _, tep, _, _) = Xuat(M3, PhamViEtabs.KhungPhang);
            var kt = KiemTraE2k.Doc(tep, m);
            File.Delete(tep);
            Assert.True(kt.Dat);
            Assert.Contains(m.VatLieu, v => v.Ten == "B20" && !v.Thep && Math.Abs(v.E - 2.75e7) < 1);
            Assert.All(m.TietDien.Where(t => t.Dang == Core.KetCau.DangTietDien.ChuNhat), t => Assert.StartsWith("BT", t.Ten));
            // Kèo BTCT gác khớp lên cột: khớp M3 ở đỉnh cột khung (sơ đồ mốc 6 đặt khớp ở đầu cột, kèo liên tục)
            Assert.Contains(m.Thanh, t => t.Nhom == "Cot" && t.M3J);
            // Không nút nào mà mọi thanh nối vào đều khớp M3 (nút biến hình xoay)
            foreach (var n in m.Nut.Where(n => !n.RX))
            {
                var noi = m.Thanh.Where(t => t.NutI == n.Id || t.NutJ == n.Id).ToList();
                if (noi.Count == 0) continue;
                Assert.False(noi.All(t => t.NutI == n.Id ? t.M3I : t.M3J), $"Nút {n.Id} ({n.GhiChu}) mọi thanh đều khớp");
            }
        }

        [Fact]
        public void KyVong_DuKhungThanhTruongHop_ChieuVaNhanKhopTep()
        {
            var (m, bd, tep, _, b) = Xuat(M1, PhamViEtabs.KhongGian);
            string js = Path.ChangeExtension(tep, ".json");
            try
            {
                var kv = KyVongEtabs.Ghi(m, bd.Khung, js, b.Dsd.KhungDienHinh());
                Assert.True(kv.DuCanBangMax < 1e-6);
                foreach (var c in kv.TongTai.Keys)
                {
                    Assert.Equal(-kv.TongTai[c].FY, kv.TongPhanLuc[c].RY, 6);
                    Assert.Equal(-kv.TongTai[c].FZ, kv.TongPhanLuc[c].RZ, 6);
                }
                using var d = JsonDocument.Parse(File.ReadAllText(js));
                var r = d.RootElement;
                Assert.Equal(b.Dsd.TenKhung.Count(), r.GetProperty("khung").GetArrayLength());
                int soTh = r.GetProperty("truongHop").GetArrayLength();
                var nhan = new HashSet<string>(m.Thanh.Select(t => t.Nhan));
                foreach (var k in r.GetProperty("khung").EnumerateArray())
                    foreach (var t in k.GetProperty("thanh").EnumerateArray())
                    {
                        Assert.Equal(soTh, t.GetProperty("noiLuc").GetArrayLength());
                        foreach (var dg in t.GetProperty("duong").EnumerateArray()) Assert.Contains(dg.GetString()!, nhan);
                    }
                // Bao TTGH I có ở thanh khung
                Assert.Contains(r.GetProperty("khung")[0].GetProperty("thanh").EnumerateArray(), t => t.GetProperty("baoTTGH1").TryGetProperty("Mdau", out _));
            }
            finally { File.Delete(tep); File.Delete(js); }
        }

        [Fact]
        public void TenAscii_TenTang_GopCaoDo()
        {
            Assert.Equal("I400x250x6x12", DungMoHinhEtabs.TenAscii("I400×250×6×12"));
            Assert.Equal("D28", DungMoHinhEtabs.TenAscii("Φ28"));
            Assert.Equal("ONG-D114x4", DungMoHinhEtabs.TenAscii("Ống D114x4"));
            Assert.Equal("C200x65x20x2.5", DungMoHinhEtabs.TenAscii("C200x65x20x2,5"));
            Assert.Equal("Gio doc nha, ci = -0,2", DungMoHinhEtabs.BoDau("Gió dọc nhà, ci = −0,2"));
            Assert.Equal("Z8923_6", GhiE2k.TenTang(8.92362));
            Assert.Equal("Z-250", GhiE2k.TenTang(-0.25));
            Assert.Equal("Z0", GhiE2k.TenTang(0));

            // Hai nút cùng điểm mặt bằng, cao độ lệch 0,05 mm: gộp một tầng, cột vẫn hợp lệ
            var m = new MoHinhEtabs { Ten = "thu" };
            m.TrucX.Add(("1", 0)); m.TrucY.Add(("A", 0));
            m.VatLieu.Add(new VatLieuE { Ten = "CCT38", Thep = true, E = 2.1e8, U = 0.3, Gamma = 78.5, HeSoNhiet = 1.2e-5, Fy = 240000, Fu = 380000 });
            m.TietDien.Add(new TietDienE { Ten = "I1", VatLieu = "CCT38", Dang = Core.KetCau.DangTietDien.I, D = 0.3, B = 0.15, Tf = 0.008, Tw = 0.006 });
            m.Nut.Add(new NutE { Id = 0, X = 0, Y = 0, Z = 0, UX = true, UY = true, UZ = true, RX = true, RY = true, RZ = true });
            m.Nut.Add(new NutE { Id = 1, X = 0, Y = 0, Z = 3 });
            m.Nut.Add(new NutE { Id = 2, X = 0, Y = 5, Z = 3.00005 });
            m.Thanh.Add(new ThanhE { Id = 0, NutI = 1, NutJ = 0, TietDien = "I1", Nhom = "Cot", Goc = 90 }); // đầu I ở trên: bộ ghi phải đảo
            m.Thanh.Add(new ThanhE { Id = 1, NutI = 1, NutJ = 2, TietDien = "I1", Nhom = "Keo", M3J = true });
            m.TruongHop.Add(new TruongHopE { Ma = "TT1", Ten = "tĩnh tải", Loai = "Dead" });
            m.TaiThanh.Add(new TaiThanhE(1, "TT1", 'Z', -2, -4));
            m.TaiThanh.Add(new TaiThanhE(0, "TT1", 'Y', 1, 3));
            m.ToHop.Add(new ToHopE { Ma = "TH1", HeSo = { ("TT1", 1.1) } });
            string tep = Path.Combine(Path.GetTempPath(), $"nx_e2k_{Guid.NewGuid():N}.e2k");
            try
            {
                var tk = GhiE2k.Ghi(m, tep, "x");
                Assert.Equal(2, tk.Tang);
                Assert.True(tk.LechCaoDoMax < 1e-4);
                var kt = KiemTraE2k.Doc(tep, m);
                Assert.True(kt.Dat, string.Join("\n", kt.Loi));
                Assert.Equal(("COLUMN", 1), (kt.Duong["C1"].Loai, kt.Duong["C1"].N));
                Assert.Equal("BEAM", kt.Duong["B1"].Loai);
                // Tổng tải: GRAV ghi dương xuống; cột đảo chiều nên FSTART/FEND đảo theo
                Assert.Equal(-15, kt.TongTai["TT1"].FZ, 6);
                Assert.Equal(6, kt.TongTai["TT1"].FY, 6);
                var txt = File.ReadAllText(tep);
                Assert.Contains("TYPE \"TRAPF\"  DIR \"GRAV\"  LC \"TT1\"  FSTART 2  FEND 4", txt);
                Assert.Contains("TYPE \"TRAPF\"  DIR \"Y\"  LC \"TT1\"  FSTART 3  FEND 1", txt);
                Assert.Contains("RELEASE \"M3J\"", txt);
                Assert.Contains("POINTASSIGN  \"1\"  \"Base\"  RESTRAINT \"UX UY UZ RX RY RZ\"", txt);
            }
            finally { File.Delete(tep); }
        }
    }
}
