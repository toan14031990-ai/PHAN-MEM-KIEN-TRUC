using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.SketchUp;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Mô hình cho SketchUp: khối kín, component dùng chung, kính trong, có thang và vách WC. Chưa thay được việc mở thử trong SketchUp thật.</summary>
    public class SketchUpTests
    {
        private const string Mau2Tang = "mau5_btct_2tang_78x33.json";
        private static MoHinhDaDung Dung(string tep, Action<CongTrinh>? sua = null)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
            sua?.Invoke(ct);
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong);
            return kq.MoHinh!;
        }
        private static (double X0, double X1, double Y0, double Y1, double Z0, double Z1) Hop(BanSaoSk b, KhoiSk h)
        {
            var v = h.Mat.SelectMany(f => f.Vong).Select(b.Ra).ToList();
            return (v.Min(p => p.X), v.Max(p => p.X), v.Min(p => p.Y), v.Max(p => p.Y), v.Min(p => p.Z), v.Max(p => p.Z));
        }
        private static bool PhuTim(BanSaoSk b, KhoiSk h, Diem3 p) { var v = Hop(b, h); return p.X > v.X0 && p.X < v.X1 && p.Y > v.Y0 && p.Y < v.Y1; }
        private static void ThemWc(CongTrinh ct) => (ct.KienTruc ??= new()).VeSinhTheoNguoi = new VeSinhTheoNguoiKhaiBao { SoNam = 60, SoNu = 60 };
        private static CanhSketchUp Canh(string tep) => DungCanh.Dung(Dung(tep));
        private static CanhSketchUp CanhCoWc() => DungCanh.Dung(Dung(Mau2Tang, ThemWc));
        private static IEnumerable<BanSaoSk> MoiBanSao(CanhSketchUp c) => c.BanSao.Concat(c.Khuon.SelectMany(k => k.Con));

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau3_btct_18x54_van_phong.json")]
        [InlineData("mau4_thep_3tang_70x180.json")]
        [InlineData("xuong_55x98_van_phong_ngoai.json")]
        [InlineData(Mau2Tang)]
        public void Moi_khoi_kin_mat_phang_phap_tuyen_ra_ngoai(string tep)
        {
            foreach (var k in Canh(tep).Khuon)
                foreach (var h in k.Khoi)
                {
                    var canh = new Dictionary<((double, double, double), (double, double, double)), int>();
                    double theTich = 0;
                    static (double, double, double) M(Diem3 p) => (Math.Round(p.X, 2) + 0.0, Math.Round(p.Y, 2) + 0.0, Math.Round(p.Z, 2) + 0.0);
                    foreach (var m in h.Mat)
                    {
                        var n = m.PhapTuyen; var g = m.Vong[0];
                        foreach (var vong in new[] { m.Vong }.Concat(m.Lo))
                            for (int i = 0; i < vong.Count; i++)
                            {
                                var a = vong[i]; var b = vong[(i + 1) % vong.Count];
                                Assert.True(Math.Abs((a - g).Nhan(n)) < 0.05, $"{k.Ten}/{h.Ten}: mặt không phẳng");
                                canh[(M(a), M(b))] = canh.TryGetValue((M(a), M(b)), out var c) ? c + 1 : 1;
                                theTich += (a - g).Cheo(b - g).Nhan(n) * g.Nhan(n) / 6;
                            }
                    }
                    // Kín: mỗi cạnh có đúng một mặt đi xuôi và một mặt đi ngược.
                    Assert.True(canh.All(c => c.Value == 1 && canh.ContainsKey((c.Key.Item2, c.Key.Item1))), $"{k.Ten}/{h.Ten}: khối hở");
                    Assert.True(theTich > 0, $"{k.Ten}/{h.Ten}: mặt lộn trong ra ngoài");
                }
        }

        [Fact]
        public void Ban_sao_la_he_truc_thuan_khong_bi_soi_guong()
        {
            foreach (var b in MoiBanSao(CanhCoWc()))
            {
                Assert.True((b.X.Cheo(b.Y) - b.Z).DoDai < 1e-6, b.Ten);
                Assert.Equal(1, b.X.DoDai, 6); Assert.Equal(1, b.Y.DoDai, 6);
            }
        }

        [Fact]
        public void Cau_kien_giong_nhau_dung_chung_component()
        {
            var m = Dung(Mau2Tang); var c = DungCanh.Dung(m);
            // Cùng ký hiệu, cùng loại tường thì cùng một component; số component cửa không vượt số cửa.
            var cua = c.BanSao.Where(b => b.Nhan.StartsWith("Cửa", StringComparison.Ordinal)).ToList();
            Assert.True(cua.Count >= m.KienTruc.Cua.Count);
            Assert.True(cua.Select(b => b.Khuon).Distinct().Count() < cua.Count / 2);
            var cot = c.BanSao.Where(b => b.Nhan == "Cột").ToList();
            Assert.True(cot.Select(b => b.Khuon).Distinct().Count() <= cot.Count / 3);
            Assert.Equal(c.Khuon.Count, c.Khuon.Select(k => k.Ten).Distinct().Count());
        }

        [Fact]
        public void Kinh_trong_va_moi_vat_lieu_duoc_khai_bao()
        {
            var c = CanhCoWc();
            var kinh = c.VatLieu.Values.Where(v => v.Ten.StartsWith("Kính", StringComparison.Ordinal)).ToList();
            Assert.NotEmpty(kinh);
            Assert.All(kinh, v => Assert.InRange(v.Duc, 0.1, 0.7));
            Assert.All(c.Khuon.SelectMany(k => k.Khoi), h => Assert.True(c.VatLieu.ContainsKey(h.VatLieu), h.VatLieu));
        }

        [Fact]
        public void Co_cau_thang_vach_ngan_va_cua_buong_WC()
        {
            var m = Dung(Mau2Tang, ThemWc);
            var c = DungCanh.Dung(m);
            Assert.Equal(m.KienTruc.CauThang.Count, c.BanSao.Count(b => b.Nhan == "Cầu thang"));
            Assert.NotEmpty(m.KienTruc.CuaBuong);
            Assert.Equal(m.KienTruc.CuaBuong.Count, c.BanSao.Count(b => b.Ten.StartsWith("Cửa buồng WC", StringComparison.Ordinal)));
            Assert.Contains(c.BanSao, b => b.Ten.StartsWith("Vách WC", StringComparison.Ordinal));
            Assert.Contains(c.ChuaXuat, s => s.Contains("Thiết bị vệ sinh"));
        }

        [Fact]
        public void Thang_nhieu_dot_ve_nao_cung_co_tay_vin()
        {
            var m = Dung(Mau2Tang);
            var c = DungCanh.Dung(m);
            var thang = m.KienTruc.CauThang.First(t => t.Ve.Count >= 4);
            var k = c.BanSao.First(b => b.Nhan == "Cầu thang" && b.Ten.StartsWith(thang.Ma + " ", StringComparison.Ordinal)).Khuon;
            var tayVin = k.Khoi.Where(h => h.Ten == "Tay vịn").Select(h => (Min: h.Mat.SelectMany(q => q.Vong).Min(p => p.Z), Max: h.Mat.SelectMany(q => q.Vong).Max(p => p.Z))).ToList();
            foreach (var v in thang.Ve)
            {
                // Tay vịn cao đúng CaoLanCan tính từ mũi bậc đầu và mũi bậc cuối của chính vế đó.
                double dau = v.ZBac[0] - thang.ZChan + thang.CaoLanCan, cuoi = v.Z1 - thang.ZChan + thang.CaoLanCan;
                Assert.Contains(tayVin, t => Math.Abs(t.Min - dau) < 80 && Math.Abs(t.Max - cuoi) < 80);
            }
        }

        [Fact]
        public void Tep_dae_dung_cu_phap_va_dung_chung_khuon()
        {
            var c = CanhCoWc();
            var x = XDocument.Parse(GhiDae.Ghi(c, new DateTime(2026, 1, 1)));
            XNamespace ns = "http://www.collada.org/2005/11/COLLADASchema";
            Assert.Equal("Z_UP", x.Descendants(ns + "up_axis").Single().Value);
            var ma = new HashSet<string>(x.Descendants().Attributes("id").Select(a => a.Value));
            Assert.Equal(x.Descendants().Attributes("id").Count(), ma.Count);
            Assert.All(x.Descendants().Attributes("url").Concat(x.Descendants().Attributes("target")).Where(a => a.Value.StartsWith("#", StringComparison.Ordinal)), a => Assert.Contains(a.Value.Substring(1), ma));
            Assert.Equal(c.Khuon.Count, x.Descendants(ns + "library_nodes").Single().Elements(ns + "node").Count());
            foreach (var p in x.Descendants(ns + "polylist"))
            {
                int dinh = p.Element(ns + "vcount")!.Value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Sum(int.Parse);
                Assert.Equal(dinh, p.Element(ns + "p")!.Value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length);
            }
        }

        [Fact]
        public void Tep_dae_san_duong_co_it_bong_va_kinh_sang_de_render()
        {
            var c = DungCanh.Dung(Dung(Mau2Tang, ct => (ct.KienTruc ??= new()).CanhQuan = true));
            var x = XDocument.Parse(GhiDae.Ghi(c)); XNamespace ns = "http://www.collada.org/2005/11/COLLADASchema";
            double[] So(string vl, string muc)
            {
                string e = x.Descendants(ns + "material").Single(m => (string)m.Attribute("name")! == vl).Element(ns + "instance_effect")!.Attribute("url")!.Value.Substring(1);
                return x.Descendants(ns + "effect").Single(f => (string)f.Attribute("id")! == e).Descendants(ns + muc).Single().Value.Split(' ').Select(s => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            }
            foreach (var t in new[] { "Sân, đường nội bộ", "Đường nhựa", "Cỏ" }) { Assert.InRange(So(t, "specular")[0], 0, 0.1); Assert.InRange(So(t, "shininess")[0], 0, 10); }
            var kinh = c.VatLieu.Values.Where(v => v.Duc < 1 && v.Ten.StartsWith("Kính", StringComparison.Ordinal)).ToList();
            Assert.NotEmpty(kinh);
            Assert.All(kinh, v => { Assert.True(So(v.Ten, "diffuse")[0] * 255 > v.R + 5); Assert.True(So(v.Ten, "transparency")[0] <= 0.45); Assert.True(So(v.Ten, "specular")[0] > 0.4); });
        }

        [Fact]
        public void Mat_co_lo_chia_thanh_manh_loi_du_dien_tich()
        {
            var bien = new Diem3[] { new(0, 0, 0), new(6000, 0, 0), new(6000, 0, 3500), new(3000, 0, 4000), new(0, 0, 3500) };
            var lo = new Diem3[] { new(1000, 0, 900), new(2500, 0, 900), new(2500, 0, 2100), new(1000, 0, 2100) };
            var k = CanhSketchUp.Keo("Tường", "x", bien, new Diem3(0, 200, 0), new[] { lo });
            static double S(List<Diem3> v) { double s = 0; for (int i = 1; i + 1 < v.Count; i++) s += (v[i] - v[0]).Cheo(v[i + 1] - v[0]).DoDai / 2; return s; }
            foreach (var m in k.Mat.Take(2))
            {
                var manh = CanhSketchUp.ChiaLoi(m);
                Assert.Equal(6000 * 3500 + 6000 * 500 / 2 - 1500 * 1200, manh.Sum(S), 0);
                Assert.All(manh, v => Assert.True(CanhSketchUp.PhapTuyen(v).Nhan(m.PhapTuyen) > 0.999));
            }
        }

        [Fact]
        public void Tep_ruby_va_bat()
        {
            string rb = GhiRuby.Ghi(CanhCoWc());
            Assert.Contains("Cầu thang", rb);
            string bat = GhiRuby.GhiBat("nha_mau");
            Assert.All(bat, ch => Assert.True(ch < 128));
            Assert.Contains("nha_mau.rb", bat);
        }

        [Theory]
        [InlineData(MauVeSinh.TieuVachGiua)]
        [InlineData(MauVeSinh.RuaTayChung)]
        [InlineData(MauVeSinh.VachChe)]
        public void Vach_WC_theo_mau_bo_tri_dang_chon(MauVeSinh mau)
        {
            var m = Dung(Mau2Tang, ct => { ThemWc(ct); ct.KienTruc!.VeSinhTheoNguoi.Mau = mau; });
            Assert.Equal(mau, m.CongTrinh.KienTruc!.VeSinhTheoNguoi.Mau);
            var c = DungCanh.Dung(m); var kt = m.KienTruc;
            // Mỗi vách ngăn, cửa buồng trên mặt bằng có đúng một bản sao đặt ở đầu vách, ở bản lề.
            var goc = c.BanSao.Where(b => b.Nhan == "Vách WC").ToList();
            Assert.Equal(kt.VachVs.Count(v => (v.Cuoi - v.Dau).DoDai >= 20) + kt.CuaBuong.Count, goc.Count);
            Assert.All(kt.VachVs.Where(v => (v.Cuoi - v.Dau).DoDai >= 20), v => Assert.Contains(goc, b => Math.Abs(b.Goc.X - v.Dau.X) < 1 && Math.Abs(b.Goc.Y - v.Dau.Y) < 1));
        }

        [Fact]
        public void Phoi_mau_doi_rieng_tung_mau_va_mau_trong_phuong_an_duoc_uu_tien()
        {
            string tep = Path.Combine(Path.GetTempPath(), "nx_mau_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                File.WriteAllText(tep, "{ \"kinhOp\": \"#102030\", \"tonMai\": \"#405060\" }");
                var mau = PhoiMau.DocTep(tep);
                Assert.Equal((0x10, 0x20, 0x30), mau["kinhOp"]);
                Assert.Equal(PhoiMau.MacDinh()["tonTuong"], mau["tonTuong"]);
                bool Co(CanhSketchUp c, (int, int, int) m) => c.VatLieu.Values.Any(v => (v.R, v.G, v.B) == m);
                var m2 = Dung(Mau2Tang);
                Assert.True(Co(DungCanh.Dung(m2, null, mau), (0x10, 0x20, 0x30)));
                Assert.False(Co(DungCanh.Dung(m2), (0x10, 0x20, 0x30)));
                // mau3 khai mái đỏ: bộ phối màu không được đè lên.
                Assert.False(Co(DungCanh.Dung(Dung("mau3_btct_18x54_van_phong.json"), null, mau), (0x40, 0x50, 0x60)));
                File.WriteAllText(tep, "{ \"mauLa\": \"#102030\" }");
                Assert.Contains("mauLa", Assert.Throws<InvalidDataException>(() => PhoiMau.DocTep(tep)).Message);
                File.WriteAllText(tep, "{ \"diem\": \"xanh\" }");
                Assert.Contains("#RRGGBB", Assert.Throws<InvalidDataException>(() => PhoiMau.DocTep(tep)).Message);
            }
            finally { File.Delete(tep); }
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau4_thep_3tang_70x180.json")]
        [InlineData("xuong_55x98_van_phong_ngoai.json")]
        [InlineData(Mau2Tang)]
        public void Tam_op_mat_ngoai_khong_che_cua(string tep)
        {
            var m = Dung(tep); var c = DungCanh.Dung(m);
            var op = c.BanSao.Where(b => b.Nhan == "Ốp mặt ngoài" && b.Ten is not ("Logo" or "Khung cổng")).ToList(); // khung cổng rỗng giữa, chân khung kiểm ở MatTienTests
            Assert.NotEmpty(op);
            foreach (var cua in DungMoHinh3D.Dung(m).PhanTu.OfType<Cua3D>().Where(x => x.BenNgoai))
                foreach (double t in new[] { -0.45, 0, 0.45 })
                {
                    var p = new Diem3(cua.Tam.X + cua.HuongTuong.X * cua.Rong * t, cua.Tam.Y + cua.HuongTuong.Y * cua.Rong * t, cua.ZBau + cua.Cao / 2);
                    foreach (var b in op)
                    {
                        // Cùng mặt tường với tấm ốp mới xét.
                        if (Math.Abs(b.Y.X * cua.PhapTuyenTrong.X + b.Y.Y * cua.PhapTuyenTrong.Y) < 0.9 || Math.Abs((p - b.Goc).Nhan(b.Y)) > 600) continue;
                        double x = (p - b.Goc).Nhan(b.X), z = (p - b.Goc).Nhan(b.Z);
                        foreach (var k in b.Khuon.Khoi)
                        {
                            var d = k.Mat.SelectMany(q => q.Vong).ToList();
                            Assert.False(x > d.Min(q => q.X) + 1 && x < d.Max(q => q.X) - 1 && z > d.Min(q => q.Z) + 1 && z < d.Max(q => q.Z) - 1, $"{b.Ten} che cửa {cua.Ma}");
                        }
                    }
                }
        }

        [Fact]
        public void Chi_co_xuong_co_goc_nhin_san_va_khong_do_bong()
        {
            var c = DungCanh.Dung(Dung(Mau2Tang));
            Assert.Equal(9 + (c.BanSao.Any(b => b.Nhan == "Chân cột, bu lông neo") ? 1 : 0), c.GocNhin.Count);
            // Không góc nào giấu kèo, dầm, xà gồ; có góc bỏ lớp bao che để thấy khung.
            Assert.All(c.GocNhin, g => Assert.DoesNotContain(g.AnNhan, n => n is "Kèo, dầm mái" or "Dầm sàn" or "Xà gồ" or "Cột" or "Giằng"));
            Assert.Contains(c.GocNhin, g => g.AnNhan.Contains("Tôn mái") && g.AnNhan.Contains("Panel tường"));
            // Tường mặc định là panel: không còn tag hay vật liệu nào ghi tôn tường.
            Assert.DoesNotContain(c.BanSao, b => b.Nhan == "Tôn tường");
            foreach (var n in new[] { "Kèo, dầm mái", "Dầm sàn", "Xà gồ" }) Assert.Contains(c.BanSao, b => b.Nhan == n);
            Assert.Equal(c.GocNhin.Count, c.GocNhin.Select(g => g.Ten).Distinct().Count());
            // Góc nhìn tắt tag nào thì tag đó phải có thật.
            var nhan = c.BanSao.Select(b => b.Nhan).ToHashSet();
            Assert.All(c.GocNhin.SelectMany(g => g.AnNhan), n => Assert.Contains(n, nhan));
            // Hình cắt chỉ bật ở góc nhìn chân cột; móng không bị tắt sẵn; tệp .dae không có hình cắt vì trùng chỗ với nền thật.
            Assert.DoesNotContain("Móng", c.NhanTatSan);
            // Bu lông neo không bao giờ hiện mà thiếu móng.
            if (nhan.Contains("Chân cột, bu lông neo")) Assert.All(c.GocNhin, g => Assert.Equal(g.AnNhan.Contains("Móng"), g.AnNhan.Contains("Chân cột, bu lông neo")));
            Assert.All(c.GocNhin.SelectMany(g => g.HienNhan), n => Assert.Contains(n, c.NhanTatSan));
            Assert.DoesNotContain("name=\"Nền cắt tại chân cột\"><matrix>", GhiDae.Ghi(c));
            Assert.Contains(c.BanSao, b => b.Ten == "Logo");
            Assert.DoesNotContain(nhan, n => n.StartsWith("Cảnh", StringComparison.Ordinal));
            Assert.Contains("'DisplayShadows' => false", GhiRuby.Ghi(c));
            // Sóng tôn, nan cửa cuốn dày nét: ẩn nét để nhìn xa không đen.
            Assert.All(c.Khuon.SelectMany(k => k.Khoi).Where(h => h.Ten is "Sóng" or "Nan" or "Lá chớp"), h => Assert.True(h.AnNet));
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau2_thep_2nhip_2x30x120.json")]
        [InlineData("mau4_thep_3tang_70x180.json")]
        public void Chan_cot_thep_du_bu_long_dung_so_lieu_ban_ve(string tep)
        {
            var m = Dung(tep); var c = DungCanh.Dung(m); var kc = m.KetCau;
            var cot = kc.Cot.Where(k => k.TietDien.VatLieu == VatLieuKc.Thep && k.Cot.Loai != NhaXuong.Core.CauHinh.LoaiCot.VanPhong).ToList();
            var chan = c.BanSao.Where(b => b.Nhan == "Chân cột, bu lông neo").ToList();
            Assert.Equal(cot.Count, chan.Count);
            Assert.True(chan.Select(b => b.Khuon).Distinct().Count() <= 6);
            foreach (var k in cot)
            {
                var b = chan.Single(q => Math.Abs(q.Goc.X - k.Cot.X) < 1 && Math.Abs(q.Goc.Y - k.Cot.Y) < 1);
                bool hoi = k.Cot.Loai == NhaXuong.Core.CauHinh.LoaiCot.Hoi;
                var de = b.Khuon.Khoi.Single(h => h.Ten == "Bản đế").Mat.SelectMany(f => f.Vong).ToList();
                // Bản đế phủ hết tiết diện cột, đỉnh bản đế đúng chân cột.
                Assert.True(de.Max(p => p.X) >= (hoi ? k.TietDien.H : k.TietDien.B) / 2 && de.Max(p => p.Y) >= (hoi ? k.TietDien.B : k.TietDien.H) / 2, $"{k.Ma}: bản đế nhỏ hơn cột");
                var than = c.BanSao.Single(q => q.Nhan == "Cột" && Math.Abs(q.Goc.X - k.Cot.X) < 1 && Math.Abs(q.Goc.Y - k.Cot.Y) < 1 && q.Goc.Z < 0);
                Assert.Equal(b.Goc.Z + de.Max(p => p.Z), than.Goc.Z, 3);
                // Bản đế nằm trọn trên mặt cổ móng, bu lông neo (kể cả móc) nằm trọn trong bê tông móng, đỉnh bu lông dưới mặt nền.
                var mg = c.BanSao.Single(q => q.Nhan == "Móng" && q.Khuon.Khoi.Any(h => h.Ten == "Cổ móng" && PhuTim(q, h, b.Goc)));
                var bt = mg.Khuon.Khoi.Select(h => Hop(mg, h)).ToList();
                var co = Hop(mg, mg.Khuon.Khoi.Single(h => h.Ten == "Cổ móng" && PhuTim(mg, h, b.Goc)));
                Assert.Equal(co.Z1, b.Goc.Z, 3);
                Assert.True(b.Goc.X - de.Max(p => p.X) >= co.X0 && b.Goc.X + de.Max(p => p.X) <= co.X1 && b.Goc.Y - de.Max(p => p.Y) >= co.Y0 && b.Goc.Y + de.Max(p => p.Y) <= co.Y1, $"{k.Ma}: bản đế ra ngoài cổ móng");
                foreach (var bl in b.Khuon.Con)
                    foreach (var p in bl.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Select(p => b.Ra(bl.Ra(p))))
                    {
                        if (p.Z < co.Z1 - 0.1) Assert.True(bt.Any(h => p.X >= h.X0 && p.X <= h.X1 && p.Y >= h.Y0 && p.Y <= h.Y1 && p.Z >= h.Z0 && p.Z <= h.Z1), $"{k.Ma}: bu lông neo lòi ra ngoài móng");
                        Assert.True(p.Z < 0, $"{k.Ma}: bu lông nhô khỏi mặt nền");
                    }
                // Long đen nằm trọn trên bản đế, không đè sườn đế hay cánh cột.
                Assert.Equal(k.ChanCot!.SoBuLong, b.Khuon.Con.Count);
                foreach (var bl in b.Khuon.Con)
                {
                    double r = bl.Khuon.Khoi.Single(h => h.Ten == "Long đen").Mat.SelectMany(f => f.Vong).Max(p => p.X);
                    Assert.True(Math.Abs(bl.Goc.X) + r <= de.Max(p => p.X) + 0.1 && Math.Abs(bl.Goc.Y) + r <= de.Max(p => p.Y) + 0.1, $"{k.Ma}: bu lông ra ngoài bản đế");
                    foreach (var s in b.Khuon.Khoi.Where(h => h.Ten is "Sườn đế" or "Sườn bụng"))
                    {
                        var v = s.Mat.SelectMany(f => f.Vong).ToList();
                        Assert.False(bl.Goc.X + r > v.Min(p => p.X) && bl.Goc.X - r < v.Max(p => p.X) && bl.Goc.Y + r > v.Min(p => p.Y) && bl.Goc.Y - r < v.Max(p => p.Y), $"{k.Ma}: bu lông đè sườn đế");
                    }
                }
            }
        }

        [Fact]
        public void Chan_cot_da_tinh_dung_suon_bung_va_chot_chiu_cat()
        {
            var tinh = new ChanCotKhaiBao { LoaiCot = NhaXuong.Core.CauHinh.LoaiCot.Bien, BanDeB = 450, BanDeH = 900, BanDeDay = 45, SoBuLong = 6, DuongKinh = 36, ChieuDaiNeo = 1100, BuLongCachTim = 380, BuLongCachMep = 70, SuonDay = 18, SuonCao = 300, SoSuonBung = 2, ChotRong = 210, ChotCao = 110, ChotDay = 32 };
            var m = Dung("mau1_thep_1nhip_24x72.json", ct => (ct.KetCau ??= new()).ChanCotThep = new() { tinh });
            var c = DungCanh.Dung(m);
            var k = m.KetCau.Cot.First(q => q.Cot.Loai == NhaXuong.Core.CauHinh.LoaiCot.Bien);
            var khoi = c.BanSao.Single(b => b.Nhan == "Chân cột, bu lông neo" && Math.Abs(b.Goc.X - k.Cot.X) < 1 && Math.Abs(b.Goc.Y - k.Cot.Y) < 1).Khuon.Khoi;
            (double X, double Y, double Z, double DaY) Bao(KhoiSk h) { var v = h.Mat.SelectMany(f => f.Vong).ToList(); return (v.Max(p => p.X) - v.Min(p => p.X), v.Max(p => p.Y) - v.Min(p => p.Y), v.Max(p => p.Z) - v.Min(p => p.Z), v.Min(p => p.Z)); }
            var de = Bao(khoi.Single(h => h.Ten == "Bản đế"));
            Assert.Equal(450, de.X, 3); Assert.Equal(900, de.Y, 3); Assert.Equal(45, de.Z, 3);
            Assert.Equal(2 * k.ChanCot!.SuonNgang.Count, khoi.Count(h => h.Ten == "Sườn đế"));
            Assert.All(khoi.Where(h => h.Ten == "Sườn đế"), h => { Assert.Equal(18, Bao(h).X, 3); Assert.Equal(300, Bao(h).Z, 3); });
            // Hai sườn mỗi bên bụng, từ mặt bụng ra mép cánh.
            var bung = khoi.Where(h => h.Ten == "Sườn bụng").ToList();
            Assert.Equal(4, bung.Count);
            Assert.All(bung, h => { Assert.Equal((k.TietDien.B - k.TietDien.Tw) / 2, Bao(h).X, 3); Assert.Equal(18, Bao(h).Y, 3); });
            // Chiều cao chốt tính từ mặt dưới bản đế, xuyên qua lớp vữa.
            var chot = Bao(khoi.Single(h => h.Ten == "Chốt chịu cắt"));
            Assert.Equal(210, chot.X, 3); Assert.Equal(32, chot.Y, 3); Assert.Equal(110, chot.Z, 3); Assert.Equal(de.DaY - 110, chot.DaY, 3);
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json", false)]
        [InlineData("mau3_btct_18x54_van_phong.json", false)]
        [InlineData("mau4_thep_3tang_70x180.json", true)]
        [InlineData(Mau2Tang, true)]
        public void Quay_video_ca_vong_thay_tron_nha_va_dung_dan_du_tag(string tep, bool canhQuan)
        {
            var c = DungCanh.Dung(Dung(tep, ct => (ct.KienTruc ??= new()).CanhQuan = canhQuan));
            var q = c.QuayVideo!;
            var nha = c.BanSao.Where(b => b.Nhan is "Tôn mái" or "Tôn tường" or "Tường bao" or "Cột").SelectMany(b => b.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Select(b.Ra)).Where(p => p.Z >= -200).ToList();
            for (int i = 0; i < 36; i++) Assert.True(DungCanh.ThayTron(q, i / 36.0, nha), $"góc {i * 10}: nhà ra ngoài khung hình");
            Assert.True((q.May(0).Mat - q.May(1).Mat).DoDai < 1);
            // Máy đi đều, không giật: hai đoạn liền nhau lệch nhau không quá 15 %.
            var buoc = q.Mau.Zip(q.Mau.Skip(1), (a, b) => (b.Mat - a.Mat).DoDai).ToList();
            for (int i = 1; i < buoc.Count; i++) Assert.InRange(buoc[i] / buoc[i - 1], 0.85, 1.15);
            // Hố móng rộng và sâu hơn mọi móng, tắt sẵn, hiện từ bước đầu tới lúc có nền.
            var ho = c.BanSao.Single(b => b.Nhan == "Hố móng");
            Assert.Contains("Hố móng", c.NhanTatSan);
            var lo = ho.Khuon.Khoi.Single(h => h.Ten == "Bờ đất").Mat.First(m => m.Lo.Count > 0).Lo[0];
            var mong = c.BanSao.Where(b => b.Nhan == "Móng").SelectMany(b => b.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Select(b.Ra)).ToList();
            Assert.All(mong, p => Assert.True(p.X > lo.Min(l => l.X) && p.X < lo.Max(l => l.X) && p.Y > lo.Min(l => l.Y) && p.Y < lo.Max(l => l.Y)));
            Assert.Contains("Hố móng", c.BuocDung[0].Them);
            Assert.Contains("Hố móng", c.BuocDung.Single(b => b.Them.Contains("Nền")).Bot);
            // Mỗi tag hiện ở đúng một bước; hết các bước thì chỉ còn phần chìm và hình cắt là tắt.
            var tag = c.BanSao.Select(b => b.Nhan).Distinct().Where(t => t != "Cọc" && (t == "Hố móng" || !c.NhanTatSan.Contains(t))).ToList();
            var them = c.BuocDung.SelectMany(b => b.Them).ToList();
            Assert.Equal(tag.OrderBy(t => t, StringComparer.Ordinal), them.OrderBy(t => t, StringComparer.Ordinal));
            Assert.All(c.BuocDung.SelectMany(b => b.Bot), t => Assert.True(t is "Móng" or "Chân cột, bu lông neo" or "Cọc" or "Hố móng"));
            // Cọc không bao giờ hiện khi quay và ở các góc nhìn sẵn.
            if (c.BanSao.Any(b => b.Nhan == "Cọc")) { Assert.Contains("Cọc", c.BuocDung[0].Bot); Assert.All(c.GocNhin, g => Assert.Contains("Cọc", g.AnNhan)); }
            // Tệp .dae (đưa sang D5) không có tag để tắt nên không được chứa cọc và hố móng.
            var dae = XDocument.Parse(GhiDae.Ghi(c));
            var canh = dae.Descendants().Single(e => e.Name.LocalName == "visual_scene").Elements().Select(e => (string)e.Attribute("name")!).ToList();
            Assert.Equal(c.BanSao.Count(b => !c.NhanTatSan.Contains(b.Nhan)), canh.Count);
            Assert.All(c.BanSao.Where(b => b.Nhan is "Cọc" or "Hố móng"), b => Assert.DoesNotContain(b.Ten, canh));
            Assert.Equal("Móng", c.BuocDung[0].Ten);
            Assert.Contains("Tôn mái", c.BuocDung[c.BuocDung.Count - (canhQuan ? 2 : 1)].Them);
            string rb = GhiRuby.Ghi(c);
            Assert.True(rb.IndexOf("QuayVideo", StringComparison.Ordinal) < rb.LastIndexOf("UI.start_timer(1, false)", StringComparison.Ordinal));
        }

        [Fact]
        public void San_thap_hon_nen_200_va_ram_doc_len_dung_mat_nen()
        {
            var m = Dung(Mau2Tang); var c = DungCanh.Dung(m); var nen = m.KienTruc.Nen;
            Assert.Equal(-200, nen.CotNgoaiNha);
            Assert.NotEmpty(nen.Ram);
            var san = c.BanSao.Single(b => b.Ten == "Sân");
            Assert.Equal(-200, san.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Max(p => san.Ra(p).Z), 3);
            var ram = c.BanSao.Where(b => b.Ten == "Ram dốc").ToList();
            Assert.Equal(nen.Ram.Count, ram.Count);
            foreach (var r in ram)
            {
                var z = r.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Select(p => r.Ra(p).Z).ToList();
                Assert.Equal(-200, z.Min(), 3); Assert.Equal(0, z.Max(), 3);
            }
        }

        [Fact]
        public void Ten_tep_bo_dau_va_tim_SketchUp_moi_nhat()
        {
            Assert.Equal("Nha xuong Dong Nai 78x33", XuatSketchUp.TenTep("Nhà xưởng Đồng Nai 78x33"));
            Assert.Equal("a_b_c", XuatSketchUp.TenTep("a%b&c"));
            Assert.Equal("nha_xuong", XuatSketchUp.TenTep("???"));
            string tam = Path.Combine(Path.GetTempPath(), "nx_su_" + Guid.NewGuid().ToString("N"));
            try
            {
                Assert.Null(XuatSketchUp.TimSketchUp(tam));
                foreach (var d in new[] { "SketchUp 2023", Path.Combine("SketchUp 2025", "SketchUp") })
                {
                    Directory.CreateDirectory(Path.Combine(tam, "SketchUp", d));
                    File.WriteAllText(Path.Combine(tam, "SketchUp", d, "SketchUp.exe"), "");
                }
                Assert.Contains("SketchUp 2025", XuatSketchUp.TimSketchUp(tam));
                XuatSketchUp.Ghi(Dung(Mau2Tang), NhaXuong.Drawing.CauHinh.ChuanBanVe.MacDinh(), Path.Combine(tam, "thu"));
                Assert.All(new[] { ".rb", ".bat", ".dae" }, x => Assert.True(File.Exists(Path.Combine(tam, "thu" + x))));
                Assert.Contains("TEN_TEP = ", File.ReadAllText(Path.Combine(tam, "thu.rb")));
            }
            finally { if (Directory.Exists(tam)) Directory.Delete(tam, true); }
        }
    }
}
