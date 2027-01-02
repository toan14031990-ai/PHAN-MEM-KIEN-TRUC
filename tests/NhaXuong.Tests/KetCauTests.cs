using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BanVe.KetCau;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using Xunit;

namespace NhaXuong.Tests
{
    public class KetCauTests
    {
        private const string Mau1 = "mau1_thep_1nhip_24x72.json", Mau2 = "mau2_thep_2nhip_2x30x120.json", Mau3 = "mau3_btct_18x54_van_phong.json";

        private static CongTrinh Doc(string tep) => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }
        private static MoHinhDaDung Dung(string tep) => Dung(Doc(tep));

        // ───────────── Đọc khai báo (schema 1.4) ─────────────

        [Fact]
        public void Schema14_DocKhaiBaoKetCau()
        {
            var ct = Doc(Mau2);
            Assert.Contains("\"schemaVersion\": \"1.4\"", File.ReadAllText(Path.Combine(TroGiup.ThuMucMau, Mau2)));
            Assert.Equal(PhienBanSchema.HienTai, ct.SchemaVersion); // đọc xong được nâng lên bản hiện tại
            Assert.Equal(70, ct.KetCau!.DiaChat!.SucChiuTai);
            Assert.Equal(300, ct.KetCau.Coc!.Canh);
            Assert.Equal(LoaiMong.Bang, Doc(Mau3).KetCau!.LoaiMongVanPhong);
        }

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        [InlineData(Mau3)]
        public void Mau_MoiMucKiemTraKetCauDat(string tep)
        {
            var kc = Dung(tep).KetCau;
            Assert.NotEmpty(kc.KiemTra);
            Assert.All(kc.KiemTra, k => Assert.True(k.Dat, k.NoiDung));
        }

        // ───────────── Hình học khớp kiến trúc ─────────────

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        [InlineData(Mau3)]
        public void KhungNgang_KhopTrucCaoDoKienTruc(string tep)
        {
            var m = Dung(tep);
            var kc = m.KetCau; var mai = m.KienTruc.Mai;
            // Mỗi trục ngang chính có một khung (khe nhiệt: hai khung a/b)
            var truc = m.LuoiTruc.TrucNgangChinh.Select(t => t.Ten).ToList();
            Assert.Equal(truc.Count + m.KheNhiet.Count, kc.KhungNgang.Count);
            Assert.All(truc, t => Assert.Contains(kc.KhungNgang, k => k.Truc == t));
            foreach (var k in kc.KhungNgang)
            {
                // Chân cột ở mặt móng, gối đúng sơ đồ
                var chan = k.Nut.Where(n => n.Goi != null).ToList();
                Assert.All(chan, n => Assert.Equal(kc.ZMatMong, n.Z, 0));
                // Tim cột khung trùng vị trí cột định vị
                foreach (var t in k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot))
                {
                    var n = k.TimNut(t.NutDau);
                    Assert.Contains(m.Cot, c => c.Loai != LoaiCot.Hoi && Math.Abs(c.Y - n.Y) < 1 && Math.Abs(c.X - k.X) < 1);
                }
                // Thanh nối kín: mọi nút đều được thanh dùng
                Assert.All(k.Nut, n => Assert.Contains(k.Thanh, t => t.NutDau == n.So || t.NutCuoi == n.So));
            }
            // Đỉnh kèo tại trục biên = cao độ đỉnh cột kiến trúc
            Assert.Equal(mai.CaoDoDinhCot, Math.Min(mai.Zt(0), mai.Zt(m.LuoiTruc.ChieuRong)), 0);
        }

        [Fact]
        public void CauTruc_VaiCotDamRayKhopCaoDoRay()
        {
            var m = Dung(Mau1);
            var ct = m.CongTrinh.CauTruc[0];
            var k = m.KetCau.KhungDienHinh;
            Assert.Equal(2, k.Vai.Count);
            double hRay = m.QuyTacKienTruc.CauTruc.ChieuCaoRay;
            foreach (var v in k.Vai)
            {
                Assert.Equal(ct.CaoDoDinhRay, v.ZVai + m.KetCau.DamCauTruc!.H + hRay, 0);
                var truc = m.LuoiTruc.TrucDoc.First(t => t.Ten == v.TrucDoc).ToaDo;
                Assert.Equal(ct.TimRayDenTruc, Math.Abs(v.YRay - truc), 0);
            }
            // Dầm cầu trục phủ suốt chiều dài nhà trên mỗi đường ray
            foreach (var g in m.KetCau.DamCauTrucDs.GroupBy(d => d.Y0))
                Assert.True(g.Sum(d => d.ChieuDai) >= m.LuoiTruc.ChieuDai - 2 * m.KetCau.CotBien.B, $"dầm cầu trục dài {g.Sum(d => d.ChieuDai)}");
        }

        [Fact]
        public void ChanCot_ThepKhongCauTrucLaKhop_CoCauTrucLaNgam()
        {
            Assert.Equal(LienKetGoi.Ngam, Dung(Mau1).KetCau.ChanCot);
            var ct = Doc(Mau1);
            ct.CauTruc.Clear();
            var kc = Dung(ct).KetCau;
            Assert.Equal(LienKetGoi.Khop, kc.ChanCot);
            Assert.All(kc.KhungNgang.SelectMany(k => k.Nut).Where(n => n.Goi != null), n => Assert.Equal(LienKetGoi.Khop, n.Goi));
            Assert.Empty(kc.DamCauTrucDs);
            // Người dùng ép ngàm
            ct.KetCau!.ChanCot = LienKetChanCot.Ngam;
            Assert.Equal(LienKetGoi.Ngam, Dung(ct).KetCau.ChanCot);
        }

        [Fact]
        public void Btct_DamMaiGacKhopLenCot()
        {
            var kc = Dung(Mau3).KetCau;
            Assert.Equal(VatLieuKc.Btct, kc.VatLieuKhung);
            var keo = kc.KhungDienHinh.Thanh.Where(t => t.Loai == LoaiThanhKhung.Keo).ToList();
            Assert.True(keo.First().KhopDau && keo.Last().KhopCuoi);
            Assert.All(kc.KhungNgang.SelectMany(k => k.Thanh), t => Assert.True(t.TietDienDau.E > 20000 && t.TietDienDau.E < 40000));
        }

        // ───────────── Bố trí xà gồ ─────────────

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        [InlineData(Mau3)]
        public void XaGoMai_KhoangCachTheoMatDocKhongVuotGioiHan(string tep)
        {
            var m = Dung(tep);
            var kc = m.KetCau; var mai = m.KienTruc.Mai;
            foreach (var g in kc.XaGoMaiDs.GroupBy(x => x.Mat))
            {
                var ds = g.OrderBy(x => x.Y).ToList();
                Assert.True(ds.Count >= 2);
                for (int i = 1; i < ds.Count; i++)
                {
                    double dy = ds[i].Y - ds[i - 1].Y, dz = ds[i].Z - ds[i - 1].Z;
                    Assert.True(Math.Sqrt(dy * dy + dz * dz) <= kc.KhoangCachXaGoMai + 1, $"{tep}: khoảng xà gồ {Math.Sqrt(dy * dy + dz * dz):0}");
                }
                // Xà gồ nằm trên mặt mái
                Assert.All(ds, x => Assert.Equal(mai.Zt(x.Y), x.Z, 1.0));
                // Mỗi nóc có xà gồ hai bên, cách nóc ≤ khoảng cách nóc theo cấu hình
                foreach (var noc in mai.Noc.Where(n => n > 0 && n < m.LuoiTruc.ChieuRong))
                    Assert.Contains(kc.XaGoMaiDs, x => Math.Abs(x.Y - noc) <= m.QuyTacKetCau.XaGo.CachNoc + 1);
            }
            // Xà gồ chạy suốt chiều dài nhà (gồm bao che)
            Assert.All(kc.XaGoMaiDs, x => Assert.True(x.X0 <= 0 && x.X1 >= m.LuoiTruc.ChieuDai));
        }

        [Fact]
        public void XaGoMai_KhoangCachTheoLoaiTon()
        {
            var ct = Doc(Mau1);
            int soSongVuong = Dung(ct).KetCau.XaGoMaiDs.Count;
            ct.KienTruc ??= new();
            ct.KienTruc.Mai ??= new();
            ct.KienTruc.Mai.Ton = new TonMaiKhaiBao { Loai = LoaiTonMai.KlipLok };
            var kc = Dung(ct).KetCau;
            Assert.Equal(1500, kc.KhoangCachXaGoMai);
            Assert.True(kc.XaGoMaiDs.Count < soSongVuong);
        }

        [Fact]
        public void ThanhChongXaGo_SoHangTheoBuocCot()
        {
            var kc = Dung(Mau1).KetCau; // bước 6 m → 1 hàng mỗi mặt mái mỗi bước
            int soBuoc = 12, soMat = kc.XaGoMaiDs.Select(x => x.Mat).Distinct().Count();
            Assert.Equal(soBuoc * soMat, kc.ThanhChongXaGoDs.Count);
            var kc2 = Dung(TroGiup.XuongThep(24000, 8, 7500)).KetCau;
            Assert.Equal(8 * 2 * soMat, kc2.ThanhChongXaGoDs.Count);
        }

        [Fact]
        public void XaGoTuong_KhongVuotDinhCotVaCachDeu()
        {
            var m = Dung(Mau1);
            var kc = m.KetCau;
            foreach (var g in kc.XaGoTuongDs.Where(x => x.DocNha).GroupBy(x => x.Mat))
            {
                var z = g.Select(x => x.Z).OrderBy(v => v).ToList();
                Assert.True(z.Last() + kc.XaGoTuong.H <= m.KienTruc.Mai.CaoDoDinhCot + 1);
                for (int i = 1; i < z.Count; i++) Assert.True(z[i] - z[i - 1] <= m.QuyTacKetCau.XaGo.KhoangCachTuong + 1);
            }
        }

        // ───────────── Giằng ─────────────

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        [InlineData(Mau3)]
        public void Giang_MoiKhoiNhietCoKhoangGiangVaChuThapDayDu(string tep)
        {
            var m = Dung(tep);
            var kc = m.KetCau;
            Assert.NotEmpty(kc.KhoangGiang);
            // Khối nhiệt độ: giữa các khe nhiệt
            var bien = new List<double> { 0 };
            bien.AddRange(m.KheNhiet.Select(k => k.X));
            bien.Add(m.LuoiTruc.ChieuDai);
            for (int i = 0; i + 1 < bien.Count; i++)
                Assert.Contains(kc.KhoangGiang, g => g.X0 >= bien[i] - 1 && g.X1 <= bien[i + 1] + 1);
            // Mỗi khoang giằng: giằng mái chữ thập (số thanh chẵn) và giằng cột trên mỗi hàng cột dọc (trừ khoang trong văn phòng)
            foreach (var (x0, x1) in kc.KhoangGiang)
            {
                var gm = kc.GiangMaiDs.Where(g => Math.Min(g.X0, g.X1) >= x0 - 1 && Math.Max(g.X0, g.X1) <= x1 + 1).ToList();
                Assert.NotEmpty(gm);
                Assert.Equal(0, gm.Count % 2);
                foreach (var t in m.LuoiTruc.TrucDocChinh)
                {
                    bool trongVp = m.KienTruc.VanPhong is (double v0, double vy0, double v1, double vy1) && x0 >= Math.Min(v0, v1) - 1 && x1 <= Math.Max(v0, v1) + 1 && t.ToaDo >= Math.Min(vy0, vy1) - 1 && t.ToaDo <= Math.Max(vy0, vy1) + 1;
                    if (trongVp) continue;
                    var gc = kc.GiangCotDs.Where(g => g.Mat == t.Ten && g.X0 >= x0 - 1 && g.X1 <= x1 + 1).ToList();
                    Assert.True(gc.Count >= 2 && gc.Count % 2 == 0, $"{tep}: thiếu giằng cột trục {t.Ten} khoang {x0}-{x1}");
                }
            }
            // Khoảng cách giữa hai khoang giằng liên tiếp ≤ giới hạn
            var kg = kc.KhoangGiang.OrderBy(k => k.X0).ToList();
            for (int i = 1; i < kg.Count; i++) Assert.True(kg[i].X0 - kg[i - 1].X1 <= m.QuyTacKetCau.Giang.KhoangCachKhoangGiangToiDa + 1);
        }

        [Fact]
        public void Giang_CoCauTruc_GiangDuoiVaiTietDienLon()
        {
            var kc = Dung(Mau2).KetCau;
            Assert.NotNull(kc.GiangCotDuoi);
            Assert.Contains(kc.GiangCotDs, g => g.TietDien.Ten == kc.GiangCotDuoi!.Ten);
            Assert.Contains(kc.GiangCotDs, g => g.TietDien.Ten == kc.GiangCot.Ten);
            // Thanh chống đỉnh cột chạy suốt nhà trên mỗi hàng cột biên
            foreach (var g in kc.ThanhChongDs.Where(t => t.Ma == "CD").GroupBy(t => t.Y0))
                Assert.True(g.Sum(t => t.ChieuDai) >= Dung(Mau2).LuoiTruc.ChieuDai - 2000);
        }

        // ───────────── Định vị móng ─────────────

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        [InlineData(Mau3)]
        public void Mong_MoiCotCoMong_KhongChong_ApLucDat(string tep)
        {
            var m = Dung(tep);
            var kc = m.KetCau;
            foreach (var c in m.Cot)
            {
                var ms = kc.Mong.Where(x => { var t = kc.TimLoaiMong(x.Ma)!; return Math.Abs(c.X - x.X) <= t.Bx / 2 + 1 && Math.Abs(c.Y - x.Y) <= t.By / 2 + 1; }).ToList();
                Assert.True(ms.Count == 1, $"{tep}: cột {c.ViTri} nằm trên {ms.Count} móng");
                var lm = kc.TimLoaiMong(ms[0].Ma)!;
                // Cột đơn: tâm móng trùng tâm cột
                if (lm.CotTren.Count == 1 && lm.Loai != LoaiMongDinhVi.Bang) { Assert.Equal(c.X, ms[0].X, 0); Assert.Equal(c.Y, ms[0].Y, 0); }
            }
            for (int i = 0; i < kc.Mong.Count; i++)
                for (int j = i + 1; j < kc.Mong.Count; j++)
                {
                    var a = kc.Mong[i]; var b = kc.Mong[j];
                    var ta = kc.TimLoaiMong(a.Ma)!; var tb = kc.TimLoaiMong(b.Ma)!;
                    bool chong = Math.Abs(a.X - b.X) < (ta.Bx + tb.Bx) / 2 - 1 && Math.Abs(a.Y - b.Y) < (ta.By + tb.By) / 2 - 1;
                    Assert.False(chong, $"{tep}: móng {a.Ma}@{a.X},{a.Y} chồng {b.Ma}@{b.X},{b.Y}");
                }
            foreach (var t in kc.LoaiMong.Where(t => t.Loai != LoaiMongDinhVi.Coc))
            {
                Assert.True(t.ApLucTb <= kc.SucChiuTai + 0.5, $"{t.Ma}: p_tb {t.ApLucTb}");
                Assert.True(t.ApLucMax <= 1.2 * kc.SucChiuTai + 0.5, $"{t.Ma}: p_max {t.ApLucMax}");
            }
            Assert.Equal(kc.Mong.Count, kc.LoaiMong.Sum(t => t.SoLuong));
        }

        [Fact]
        public void Mong_NenYeuChuyenSangCoc_NenTotMongDon()
        {
            Assert.All(Dung(Mau2).KetCau.LoaiMong, t => Assert.Equal(LoaiMongDinhVi.Coc, t.Loai)); // R = 70 < 80
            Assert.All(Dung(Mau1).KetCau.LoaiMong, t => Assert.Equal(LoaiMongDinhVi.Don, t.Loai));
            var ct = Doc(Mau1);
            ct.KetCau!.DiaChat!.SucChiuTai = 60;
            var kc = Dung(ct).KetCau;
            Assert.All(kc.LoaiMong, t => Assert.Equal(LoaiMongDinhVi.Coc, t.Loai));
            // Cọc nằm trong đài, cách mép ≥ 1d
            foreach (var t in kc.LoaiMong)
                Assert.All(t.Coc, p => Assert.True(Math.Abs(p.X) + t.CanhCoc / 2 <= t.Bx / 2 + 1 && Math.Abs(p.Y) + t.CanhCoc / 2 <= t.By / 2 + 1));
        }

        [Fact]
        public void Mong_VanPhongMongBang_GiangMongNoiCacMong()
        {
            var kc = Dung(Mau3).KetCau;
            Assert.Contains(kc.LoaiMong, t => t.Loai == LoaiMongDinhVi.Bang);
            Assert.NotEmpty(kc.GiangMong);
            // Hai đầu giằng móng nằm trong phạm vi một móng (gối lên cổ móng / đài)
            bool TrongMong(double x, double y) => kc.Mong.Any(mg => { var t = kc.TimLoaiMong(mg.Ma)!; return Math.Abs(x - mg.X) <= t.Bx / 2 + 1 && Math.Abs(y - mg.Y) <= t.By / 2 + 1; });
            Assert.All(kc.GiangMong, g => Assert.True(TrongMong(g.X0, g.Y0) && TrongMong(g.X1, g.Y1), $"{g.Ma} {g.X0},{g.Y0}→{g.X1},{g.Y1}"));
        }

        // ───────────── Bản vẽ ─────────────

        [Theory]
        [InlineData(Mau1, 15)]
        [InlineData(Mau2, 19)]
        [InlineData(Mau3, 15)]
        public void BoBanVeKetCau_DuToVaTuKiemTraSach(string tep, int soTo)
        {
            var m = Dung(tep);
            var c = ChuanBanVe.MacDinh();
            var ds = BoBanVeKetCau.Lap(m, c, new TuyChonMatBang { Ngay = "01/01/2027" });
            Assert.Equal(soTo, ds.Count);
            foreach (var muc in ds)
            {
                var to = muc.Tao();
                Assert.Empty(to.GhiChuBoCuc);
                var loi = KiemTraBanVe.KiemTra(to, c);
                Assert.True(loi.Count == 0, $"{muc.Duoi}:\n" + string.Join("\n", loi));
            }
            Assert.Contains(ds, d => d.Duoi == "KC-CT-LIEN-KET");
        }

        /// <summary>Tờ chi tiết xà gồ, giằng: tổng số thanh cắt ra đúng bằng số hàng × số khoang, lỗ nằm trong thanh; số thanh chống xiên theo giả thiết tính khung.</summary>
        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        [InlineData(Mau3)]
        public void ChiTietXaGo_SoThanhVaLoKhopMoHinh(string tep)
        {
            var m = Dung(tep); var kc = m.KetCau;
            var mai = ChiTietXaGoKc.LietKeXaGoMai(m);
            var xs = kc.KhungNgang.Select(k => k.X).OrderBy(x => x).ToList();
            int khoang = xs.Skip(1).Where((x, i) => x - xs[i] >= 1500).Count();
            Assert.Equal(kc.XaGoMaiDs.Count * khoang, mai.Sum(t => t.SoThanh));
            foreach (var t in mai.Concat(ChiTietXaGoKc.LietKeXaGoTuong(m)))
            {
                Assert.True(t.LoGoi.Count >= 2, t.Ma);
                Assert.All(t.LoGoi.Concat(t.LoGiang), v => Assert.InRange(v, ChiTietXaGoKc.VuotTim - 1, t.Dai - ChiTietXaGoKc.VuotTim + 1));
            }
            // Mỗi khoang có thanh giằng thì mỗi thanh xà gồ có lỗ giằng
            Assert.All(mai, t => Assert.InRange(t.LoGiang.Count, 1, 2));
            // Thanh chống xiên: chỉ khung thép; thống kê thép hình và bu lông cùng số thanh
            Assert.Equal(kc.VatLieuKhung == VatLieuKc.Thep, kc.ChongXien != null);
            int soChong = kc.ChongXien?.SoThanh ?? 0;
            Assert.Equal(soChong, kc.ThongKeThepHinh.Where(d => d.CauKien == "Thanh chống xiên ở kèo").Sum(d => d.SoLuong));
            Assert.Equal(2 * soChong, new HinhHocKhungKc(m).ThongKeBuLong().Where(d => d.HangMuc == "Thanh chống xiên ở kèo").Sum(d => d.SoLuong));
        }

        /// <summary>Bốn tờ thép văn phòng: chữ trên tờ khớp mô hình và bảng thống kê cốt thép; thép thang, lanh tô đủ diện tích yêu cầu.</summary>
        [Theory]
        [InlineData("mau3_btct_18x54_van_phong.json", true, false)]
        [InlineData("mau5_btct_2tang_78x33.json", false, true)]
        [InlineData("xuong_55x98_van_phong_ngoai.json", true, false)]
        public void ThepVanPhong_KhopThongKe(string tep, bool vanPhong, bool sanTang)
        {
            var m = Dung(tep); var kc = m.KetCau; var chuan = ChuanBanVe.MacDinh();
            var ds = BoBanVeKetCau.Lap(m, chuan, new TuyChonMatBang { Ngay = "01/01/2027" });
            Assert.Equal(vanPhong, ds.Any(d => d.Duoi == "KC-THEP-SAN-VP")); Assert.Equal(sanTang, ds.Any(d => d.Duoi == "KC-THEP-SAN"));
            List<string> Chu(string duoi)
            {
                var to = ds.First(d => d.Duoi == duoi).Tao();
                Assert.Empty(to.GhiChuBoCuc); Assert.Empty(KiemTraBanVe.KiemTra(to, chuan));
                return to.ThucThe.OfType<NhaXuong.Drawing.TrungGian.Chu>().Select(x => x.NoiDung).ToList();
            }
            // Sàn: mỗi số hiệu trên mặt bằng có dòng cùng số, cùng đường kính và bước trong bảng thống kê
            var dongSan = kc.ThongKeCotThep.Where(d => d.CauKien.StartsWith(vanPhong ? "Sàn VP" : "Sàn tầng")).ToList();
            var nhan = Chu(vanPhong ? "KC-THEP-SAN-VP" : "KC-THEP-SAN").Where(x => x.StartsWith("(")).ToList();
            Assert.True(nhan.Count >= 4);
            foreach (var x in nhan) Assert.Contains(dongSan, d => x.StartsWith($"({d.SoHieu}) Φ{d.Phi:0}a") && d.HinhDang.Contains(x.Split(' ')[1]));

            // Cột
            var cot = Chu("KC-THEP-COT");
            foreach (var g in kc.Cot.Where(c => c.TietDien.VatLieu == VatLieuKc.Btct && kc.ThepTietDien.ContainsKey("COT-" + c.Ma)).GroupBy(c => c.Ma))
            {
                var t = kc.ThepTietDien["COT-" + g.Key];
                Assert.Contains(cot, x => x == g.Key); Assert.Contains(cot, x => x == $"Φ{t.PhiDai:0}a{t.BuocDaiDau:0} / a{t.BuocDaiGiua:0}");
            }

            // Thang: đủ As, có đủ chín số hiệu trong bảng thống kê, nhãn đúng thép
            Assert.NotEmpty(kc.ThepThang); var thang = Chu("KC-THEP-THANG");
            foreach (var t in kc.ThepThang)
            {
                Assert.True(t.Dat);
                Assert.True(VatLieuBtct.DienTich(t.ThepBan.Phi) * 1000 / t.ThepBan.Buoc >= t.AsYeuCau.Ban);
                Assert.True(t.DamDuoi.So * VatLieuBtct.DienTich(t.DamDuoi.Phi) >= t.AsYeuCau.Dam);
                Assert.Contains(thang, x => x.StartsWith($"(1) Φ{t.ThepBan.Phi:0}a{t.ThepBan.Buoc:0}"));
                Assert.Contains(thang, x => x == $"(7) {t.DamDuoi.So}Φ{t.DamDuoi.Phi:0}");
            }
            Assert.Equal(kc.ThepThang.Sum(t => t.Thanh().Count()), kc.ThongKeCotThep.Count(d => d.CauKien.StartsWith("Cầu thang ")));

            // Lanh tô: mỗi cửa thuộc đúng một kiểu, không rộng hơn kiểu đó
            Assert.NotEmpty(kc.LanhTo); var lt = Chu("KC-CT-LANH-TO");
            foreach (var l in kc.LanhTo) { Assert.True(l.Dat); Assert.Contains(lt, x => x == l.Ma); Assert.All(l.Cua, c => Assert.True(c.Rong <= l.RongMax + 1)); }
            Assert.Equal(kc.LanhTo.Sum(l => l.Cua.Count), kc.LanhTo.SelectMany(l => l.Cua).Distinct().Count());
        }

        /// <summary>Uốn bản thang mẫu 3 đối chiếu tính tay: q, M = qL²/8 và phương trình cân bằng Rs·As·(h0 − x/2) = M.</summary>
        [Fact]
        public void ThepThang_KhopTinhTay()
        {
            var m = Dung("mau3_btct_18x54_van_phong.json"); var t = m.KetCau.ThepThang[0]; var g = t.Thang; var q = m.QuyTacKetCau;
            Assert.Equal(t.QBan * t.NhipBan * t.NhipBan / 8e6, t.MBan, 3);
            var (rb, _) = VatLieuBtct.LayBeTong(q.Thep.CapBeTong); var (rs, _) = VatLieuBtct.LayThep(q.CotThep.MacThepChu);
            double h0 = g.DayBanThang - 26, x = rs * t.AsYeuCau.Ban / (rb * 1000);
            Assert.Equal(t.MBan, rs * t.AsYeuCau.Ban * (h0 - x / 2) / 1e6, 2);
        }

        /// <summary>Tờ cổ móng, giằng móng và tờ quy định chung ghi đúng thép, bu lông của mô hình, không ghi số của công trình khác.</summary>
        [Fact]
        public void ChiTietCoMong_QuyDinhThep_GhiTheoMoHinh()
        {
            var m = Dung(Mau1); var kc = m.KetCau;
            var ds = BoBanVeKetCau.Lap(m, ChuanBanVe.MacDinh(), new TuyChonMatBang { Ngay = "01/01/2027" });
            List<string> Chu(string duoi) => ds.First(d => d.Duoi == duoi).Tao().ThucThe.OfType<NhaXuong.Drawing.TrungGian.Chu>().Select(x => x.NoiDung).ToList();
            var co = Chu("KC-CT-CO-MONG"); var qd = Chu("KC-QUY-DINH-THEP");
            foreach (var t in kc.LoaiMong.Where(t => t.Loai != LoaiMongDinhVi.Bang)) Assert.Contains(co, x => x.StartsWith($"(3) {t.ThepCo.So}Φ{t.ThepCo.Phi:0}"));
            Assert.Contains(co, x => x == "MẶT CẮT DỌC GIẰNG MÓNG DGM");
            foreach (var c in kc.Cot.Where(c => c.ChanCot != null).Select(c => c.ChanCot!)) Assert.Contains(qd, x => x == $"{c.SoBuLong} bu lông neo M{c.DuongKinh:0}, L = {c.DaiThanhNeo:0}");
            Assert.Equal(kc.Cot.Where(c => c.ChanCot != null).Sum(c => c.ChanCot!.SoBuLong), kc.Mong.Sum(g => kc.TimLoaiMong(g.Ma)!.ChanCot is { } cc ? cc.SoBuLong * kc.TimLoaiMong(g.Ma)!.CotTren.Count : 0));
        }
    
        [Theory]
        [InlineData(Mau1, 1)]
        [InlineData(Mau2, 2)]
        public void KhungTrienKhai_MoiNhipMotTo_DuBuLongVaTenCauKien(string tep, int soNhip)
        {
            var m = Dung(tep);
            var c = ChuanBanVe.MacDinh();
            var ds = BoBanVeKetCau.Lap(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }).Where(d => d.Duoi.StartsWith("KC-KHUNG-TK-")).ToList();
            Assert.Equal(soNhip, ds.Count);
            Assert.Equal(soNhip, KhungTrienKhaiKc.SoTo(m.KetCau));
            foreach (var muc in ds)
            {
                var to = muc.Tao();
                var chu = to.ThucThe.OfType<NhaXuong.Drawing.TrungGian.Chu>().Select(x => x.NoiDung).ToList();
                Assert.Contains(chu, x => x.StartsWith("C-"));
                Assert.Contains(chu, x => x.StartsWith("K-") && x.Contains('.'));
                Assert.Contains(chu, x => x.StartsWith("BẢNG BU LÔNG"));
                Assert.Contains(chu, x => x.StartsWith("MẶT BÍCH B1"));
                // Liên kết cột – kèo hai đầu nhịp: mỗi bu lông nhìn cạnh = 1 thân + 2 đai ốc; mặt bích = 2 vòng mỗi lỗ
                var bl = to.ThucThe.Where(e => e.Lop == "KC-BULONG").ToList();
                Assert.True(bl.OfType<NhaXuong.Drawing.TrungGian.DaTuyen>().Count() >= 3 * 2 * 4, $"{muc.Duoi}: quá ít bu lông");
                Assert.True(bl.OfType<NhaXuong.Drawing.TrungGian.DuongTron>().Count() >= 2 * 2 * 4, $"{muc.Duoi}: thiếu lỗ bu lông trên mặt bích");
                // Ô số lượng bu lông cột – kèo trong bảng = 2 dãy × số hàng (cùng hàm với tờ chi tiết)
                Assert.Contains(chu, x => x.StartsWith("Cột ") && x.EndsWith("(CT2)"));
            }
        }

        [Fact]
        public void CauTaoLienKet_HangBuLong_DoiXungQuanhCanhVaChieuDaiBuLong()
        {
            var h = CauTaoLienKetKc.HangBuLong(0, -600, 10, 20, false);
            Assert.Equal(-60, h[0], 6);                 // trong cánh trên: tf + 2,5d
            Assert.Equal(-600 - 50, h[^1], 6);          // ngoài cánh dưới: 2,5d
            Assert.All(h.Zip(h.Skip(1)), p => Assert.True(p.First - p.Second <= 160));
            Assert.Equal(80, CauTaoLienKetKc.ChieuDaiBuLong(40, 20));
            Assert.Equal(140, CauTaoLienKetKc.KhoangCachDay(280));
        }
        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        public void ChiTietCauKien_MoiCauKienMotTo_LoKhopBuLong(string tep)
        {
            var m = Dung(tep);
            var c = ChuanBanVe.MacDinh();
            var hh = new HinhHocKhungKc(m);
            var ck = hh.DanhSachCauKien();
            var ds = BoBanVeKetCau.Lap(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }).Where(d => d.Duoi.StartsWith("KC-CK-")).ToList();
            Assert.Equal(ck.Count, ds.Count);
            // Mọi cấu kiện trên mặt đứng triển khai khung đều có tờ chi tiết (cùng mã)
            var maCk = ck.SelectMany(x => x.Ma).ToHashSet();
            var tk = BoBanVeKetCau.Lap(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }).Where(d => d.Duoi.StartsWith("KC-KHUNG-TK-")).ToList();
            foreach (var muc in tk)
                foreach (var nd in muc.Tao().ThucThe.OfType<NhaXuong.Drawing.TrungGian.Chu>().Select(x => x.NoiDung).Where(x => x.StartsWith("C-") || x.StartsWith("K-")))
                    if (System.Text.RegularExpressions.Regex.IsMatch(nd, @"^[CK]-[A-Z0-9.\-]+$")) Assert.Contains(nd, maCk);
            foreach (var x in ck)
            {
                // Lỗ khoan trên bản thép (toạ độ) khớp số lỗ khai báo, nằm trong tấm
                foreach (var t in x.Tam.Where(t => t.Lo.Count > 0))
                {
                    Assert.Equal(t.SoLo, t.Lo.Count);
                    Assert.All(t.Lo, p => Assert.True(p.X > 0 && p.X < t.Rong && p.Y > 0 && p.Y < t.Dai, $"{x.Ma[0]} chi tiết {t.Ma}: lỗ ra ngoài tấm"));
                }
                // Kèo: số bu lông liên kết đầu cột = số lỗ bản bích đầu cột
                if (x.Doan != null)
                    foreach (var b in x.BuLong.Where(b => b.ViTri.Contains("cột")))
                        Assert.Contains(x.Tam, t => t.Ten.Contains("cột") && t.SoLo == b.SL);
            }
            foreach (var muc in ds)
            {
                var to = muc.Tao();
                var chu = to.ThucThe.OfType<NhaXuong.Drawing.TrungGian.Chu>().Select(x => x.NoiDung).ToList();
                Assert.Contains(chu, x => x.StartsWith("BẢNG CHI TIẾT"));
                Assert.Contains(chu, x => x.StartsWith("CHI TIẾT ") && x.Contains("– PL"));
                Assert.True(to.ThucThe.OfType<NhaXuong.Drawing.TrungGian.KichThuocThang>().Count() >= 30, $"{muc.Duoi}: quá ít kích thước");
            }
        }
}
}
