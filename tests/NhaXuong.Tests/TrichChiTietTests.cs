using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.TrichChiTiet;
using NhaXuong.UngDung;

namespace NhaXuong.Tests
{
    /// <summary>Khoanh vùng trích chi tiết: tờ mặt bằng, mặt đứng, mặt cắt lấy từ mô hình, ký hiệu trên hình gốc, trích trên bản vẽ đã vẽ.</summary>
    public class TrichChiTietTests
    {
        private static readonly ChuanBanVe Chuan = ChuanBanVe.MacDinh();
        private static MoHinhDaDung Nha(string ten) => DungMoHinh.Dung(DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, ten)).CongTrinh!).MoHinh!;
        private const string NhaCoWc = "mau3_btct_18x54_van_phong.json";

        private static void KhongLoi(IEnumerable<string> loi) { string s = string.Join("\n", loi); Assert.True(s == "", s); }

        private static VungTrich Quanh(ToBanVe to, Diem2 tam, double nua, bool tron) =>
            (tron ? VungTrich.HinhTron(to.Hinh!, new Diem(tam.X, tam.Y), nua) : VungTrich.ChuNhat(to.Hinh!, new Diem(tam.X - nua, tam.Y - nua), new Diem(tam.X + nua, tam.Y + nua))) with { TenHinh = to.Ten };

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData(NhaCoWc)]
        public void KhoanhCua_VaCot_RaTo_BaHinh_CoKichThuoc_KhongLoiTrinhBay(string nha)
        {
            var m = Nha(nha); var to = XemTruoc.Tao(m, Chuan, XemTruoc.HinhKienTruc); var g = new NguonTrich(m, Chuan);
            var cua = m.KienTruc.Cua.First(c => c.Tang == 1); var cot = m.Cot[0];
            foreach (var v in new[] { Quanh(to, cua.Tam, Math.Max(1200, cua.Rong * 0.7), false), Quanh(to, new Diem2(cot.X, cot.Y), 800, true) })
            {
                var (bo, xep, cb) = BoTrich.Rieng(g, new[] { v }, "A3", "01/01/2027");
                Assert.Empty(cb);
                var t = Assert.Single(bo.To);
                Assert.EndsWith("CT-01", t.KyHieu);
                KhongLoi(KiemTraHoSo.KiemTra(bo, Chuan, xep.VungDung, xep.OKhungTen));
                var hinh = t.KhungNhin[0].Nguon; var chu = hinh.ThucThe.OfType<Chu>().Select(c => c.NoiDung).ToList();
                Assert.Contains("MẶT BẰNG", chu); Assert.Contains("MẶT CẮT 1-1", chu); Assert.Contains(chu, c => c.StartsWith("MẶT ĐỨNG"));
                Assert.True(hinh.ThucThe.OfType<KichThuocThang>().Count() >= 6);
                Assert.DoesNotContain(hinh.ThucThe.OfType<KichThuocThang>(), k => k.GiaTri < 1);
            }
        }

        [Fact]
        public void KhoanhLavabo_KichThuocTheoThietBi()
        {
            var m = Nha(NhaCoWc); var tb = m.KienTruc.ThietBiVs.First(t => t.Loai == LoaiThietBiVs.Lavabo && t.Tang == 1);
            var to = XemTruoc.Tao(m, Chuan, XemTruoc.HinhKienTruc);
            var hinh = XemTruoc.TaoChiTiet(m, Chuan, Quanh(to, tb.Goc + tb.Huong * 300, 900, false), 3, "A3");
            Assert.StartsWith("CHI TIẾT 3 – LAVABO", hinh.Ten);
            Assert.DoesNotContain(hinh.ThucThe.OfType<KichThuocThang>(), k => k.GiaTri < 1);
            Assert.Contains(hinh.ThucThe.OfType<Chu>(), c => c.NoiDung.StartsWith("Bàn đá lavabo"));
            // Mặt bàn sâu đúng như mặt bằng: có một kích thước bằng bề sâu bàn.
            Assert.Contains(hinh.ThucThe.OfType<KichThuocThang>(), k => Math.Abs((k.Goc == 0 ? Math.Abs(k.Diem2.X - k.Diem1.X) : Math.Abs(k.Diem2.Y - k.Diem1.Y)) - BoTriKienTruc.SauBanLavabo) < 1);
        }

        [Fact]
        public void VungKhongDungDuoc_BaoLyDo()
        {
            var m = Nha(NhaCoWc); var to = XemTruoc.Tao(m, Chuan, XemTruoc.HinhKienTruc);
            string Loi(VungTrich v) => Assert.Throws<InvalidOperationException>(() => XemTruoc.TaoChiTiet(m, Chuan, v, 1, "A3")).Message;
            Assert.Contains("quá nhỏ", Loi(Quanh(to, new Diem2(1000, 1000), 50, false)));
            Assert.Contains("quá lớn", Loi(Quanh(to, new Diem2(9000, 9000), 9000, true)));
            Assert.Contains("không có phần nào", Loi(Quanh(to, new Diem2(-60000, -60000), 1000, true)));
        }

        [Fact]
        public void VungGhiTrongPhuongAn_RaCungBoHoSo_VaKyHieuTrenHinhGoc()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, NhaCoWc)).CongTrinh!; var m = DungMoHinh.Dung(ct).MoHinh!;
            var mb = XemTruoc.Tao(m, Chuan, XemTruoc.HinhKienTruc); var md = XemTruoc.Tao(m, Chuan, "Mặt đứng 1");
            var cua = m.KienTruc.Cua.First(c => c.Tang == 1);
            ct.KienTruc ??= new KienTruc();
            ct.KienTruc.TrichChiTiet.Add(Quanh(mb, cua.Tam, 1500, true).KhaiBao());
            ct.KienTruc.TrichChiTiet.Add((VungTrich.ChuNhat(md.Hinh!, new Diem(3000, 200), new Diem(6000, 3000)) with { TenHinh = md.Ten }).KhaiBao());
            // Lưu rồi đọc lại vẫn còn nguyên.
            var doc = DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)); Assert.DoesNotContain(doc.ThongBao, t => t.MucDo != NhaXuong.Core.KiemTra.MucDo.ThongTin);
            ct = doc.CongTrinh!; Assert.Equal(new[] { true, false }, ct.KienTruc!.TrichChiTiet.Select(t => t.Tron));

            var kq = LapBoBanVe.Lap(ct, new TuyChonVe { Ngay = "01/01/2027" });
            Assert.True(kq.ThanhCong); KhongLoi(kq.Bo[0].LoiTuKiemTra);
            var cac = kq.Bo[0].Bo.To; var to1 = cac.Single(t => t.KhungNhin.Any(k => k.Nguon.Ten.StartsWith("CHI TIẾT 1 –"))); var to2 = cac.Single(t => t.KhungNhin.Any(k => k.Nguon.Ten.StartsWith("CHI TIẾT 2 –")));
            bool CoKyHieu(string ten, string soTo) => cac.SelectMany(t => t.KhungNhin).Any(k => k.Nguon.Ten == ten && k.Nguon.ThucThe.OfType<Chu>().Any(c => c.NoiDung == soTo));
            Assert.True(CoKyHieu(mb.Ten, to1.KyHieu)); Assert.True(CoKyHieu(md.Ten, to2.KyHieu));

            var m2 = kq.MoHinh!;
            Assert.Equal(new[] { "Chi tiết 1", "Chi tiết 2" }, XemTruoc.CacHinh(m2).Where(h => h.StartsWith(XemTruoc.ChiTiet)));
            Assert.StartsWith("CHI TIẾT 2 –", XemTruoc.Tao(m2, Chuan, "Chi tiết 2").Ten);
        }

        /// <summary>Đi hết đường của lệnh TRICHCHITIET trừ phần gọi AutoCAD: vẽ bộ, ghi sổ vào bản vẽ, đọc lại, hình bị dời, khoanh, ra tờ chi tiết.</summary>
        [Fact]
        public void TrichTrenBanVe_SauKhiMoLai_VaDoiHinh_VanDungCho()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, NhaCoWc)).CongTrinh!; var tc = new TuyChonVe { Ngay = "01/01/2027" };
            var kq = LapBoBanVe.Lap(ct, tc); var so = TrichTrenBanVe.SoMoi(kq, tc);
            var viTri = new Dictionary<string, Diem>(); int ma = 0;
            var phat = new TrinhPhatVe(new BeMatGhiSoRong()) { GocModel = new Diem(100000, 50000) };
            phat.DaPhatHinh = (to, doi) => so.Ghi(to, doi, Enumerable.Range(0, 5).Select(i =>
            {
                string h = (++ma).ToString("X"); viTri[h] = new Diem(doi.X + i * 10, doi.Y);
                return new MocVe { Ma = h, X = viTri[h].X, Y = viTri[h].Y };
            }).ToList());
            phat.PhatHoSo(kq.Bo[0].Bo, kq.Chuan);
            so = SoTrich.Mo(so.Dong())!;
            Assert.Null(SoTrich.Mo("không phải sổ"));
            Diem? ViTri(string h) => viTri.TryGetValue(h, out var p) ? p : null;

            var ten = XemTruoc.Tao(kq.MoHinh!, kq.Chuan, XemTruoc.HinhKienTruc).Ten; var mb = so.Hinh.Single(h => h.Ten == ten);
            // Dời cả mặt bằng 7 m, riêng một nét bị kéo đi chỗ khác.
            foreach (var c in mb.Moc) viTri[c.Ma] += new Diem(7000, -3000);
            viTri[mb.Moc[2].Ma] += new Diem(99, 0);
            var cua = kq.MoHinh!.KienTruc.Cua.First(c => c.Tang == 1);
            var tam = new Diem(cua.Tam.X + mb.DoiX + 7000, cua.Tam.Y + mb.DoiY - 3000);
            var (hinh, lech) = so.Tim(tam, ViTri)!.Value;
            Assert.Same(mb, hinh); Assert.Equal(7000, lech.X, 3); Assert.Equal(-3000, lech.Y, 3);

            var r = TrichTrenBanVe.Lap(so, hinh, lech, true, tam, tam + new Diem(1500, 0), 4, new[] { new Hop(tam.X, tam.Y - 9000, tam.X + 9000, tam.Y - 2000) });
            Assert.EndsWith("CT-04", r.To.KyHieu); Assert.Empty(r.CanhBao);
            Assert.Contains("CỬA", r.To.KhungNhin[0].Nguon.Ten);
            var vong = r.KyHieu.OfType<DuongTron>().First(); // ký hiệu đặt đúng chỗ đã khoanh
            Assert.Equal(tam.X, vong.Tam.X + r.Doi.X, 3); Assert.Equal(tam.Y, vong.Tam.Y + r.Doi.Y, 3); Assert.Equal(1500, vong.BanKinh, 3);

            foreach (var c in mb.Moc) viTri.Remove(c.Ma);
            Assert.NotSame(mb, so.Tim(tam, ViTri)?.Hinh); // hình đã xoá thì không nhận nữa
        }

        /// <summary>Hình của bộ kết cấu cũng trích được: nút khung thép có bản bích, bu lông; vai cột có ray; hình có tỷ lệ riêng trên tờ vẫn khoanh đúng chỗ.</summary>
        [Theory]
        [InlineData("KHUNG NGANG", 0, 9800, 1200, "LIÊN KẾT KÈO VỚI CỘT", "Bản bích")]
        [InlineData("KHUNG NGANG", 600, 6500, 1000, "VAI CỘT ĐỠ DẦM CẦU TRỤC", "Ray cầu trục")]
        [InlineData("MẶT BẰNG MÓNG", 0, 0, 1500, "", "móng")]
        public void HinhKetCau_TrichDuoc(string hinh, double x, double y, double nua, string ten, string ghiChu)
        {
            var g = _nhaCauTruc.Value;
            var kc = NhaXuong.Drawing.BanVe.KetCau.BoBanVeKetCau.Lap(g.MoHinh, Chuan, new NhaXuong.Drawing.BanVe.TuyChonMatBang { KhoGiay = "A1" }).Select(t => t.Tao()).ToList();
            var to = kc.First(t => SoTrich.CacHinh(t).Any(h => h.Ten.StartsWith(hinh))); var goc = SoTrich.CacHinh(to).First(h => h.Ten.StartsWith(hinh));
            // Qua đúng đường của AutoCAD: ghi sổ, bấm trên bản vẽ, đổi về toạ độ nhà.
            var so = new SoTrich { PhuongAn = JsonTuyChon.Ghi(g.MoHinh.CongTrinh) }; so.Ghi(to, new Diem(50000, 0), new[] { new MocVe { Ma = "A", X = 1, Y = 1 } });
            so = SoTrich.Mo(so.Dong())!; var h1 = so.Hinh.First(h => h.Ten == goc.Ten);
            Assert.Equal(goc.TyLe, h1.Phong); Assert.Equal(goc.Hinh.Sau, h1.Sau);
            Diem Tren(double a, double b) => new(a * h1.Phong + h1.DoiX, b * h1.Phong + h1.DoiY);
            Assert.Same(h1, so.Tim(Tren(x, y), _ => new Diem(1, 1))!.Value.Hinh);
            var r = TrichTrenBanVe.Lap(so, h1, new Diem(0, 0), true, Tren(x, y), Tren(x + nua, y), 1, Array.Empty<Hop>());
            Assert.Empty(r.CanhBao);
            Assert.Contains(ten, r.To.KhungNhin[0].Nguon.Ten);
            var chu = r.To.KhungNhin[0].Nguon.ThucThe.OfType<Chu>().Select(c => c.NoiDung).ToList();
            Assert.Contains(chu, c => c.IndexOf(ghiChu, StringComparison.OrdinalIgnoreCase) >= 0);
            Assert.Contains("MẶT BẰNG", chu); Assert.Contains("MẶT CẮT 1-1", chu);
        }
        private static readonly Lazy<NguonTrich> _nhaCauTruc = new(() => new NguonTrich(Nha("mau2_thep_2nhip_2x30x120.json"), Chuan));

        /// <summary>Mọi hình có vị trí thật trên bộ kiến trúc, kết cấu đều mang thông tin để trích; tờ điển hình, bảng thì không.</summary>
        [Theory]
        [InlineData("mau2_thep_2nhip_2x30x120.json")]
        [InlineData(NhaCoWc)]
        public void HinhCoViTriThat_DeuKhoanhDuoc(string nha)
        {
            var m = Nha(nha);
            var ten = NhaXuong.Drawing.BanVe.KetCau.BoBanVeKetCau.Lap(m, Chuan, new NhaXuong.Drawing.BanVe.TuyChonMatBang { KhoGiay = "A1" }).SelectMany(t => SoTrich.CacHinh(t.Tao())).Select(h => h.Ten)
                .Concat(XemTruoc.CacHinh(m).Where(h => !XemTruoc.LaTongHop(h)).SelectMany(h => SoTrich.CacHinh(XemTruoc.Tao(m, Chuan, h))).Select(h => h.Ten)).ToList();
            foreach (string dau in new[] { "MẶT BẰNG MÓNG", "KHUNG NGANG", "MẶT ĐỨNG", "MẶT CẮT", "MẶT BẰNG KIẾN TRÚC MÁI", "MẶT BẰNG KẾT CẤU MÁI" }) Assert.True(ten.Any(t => t.StartsWith(dau, StringComparison.OrdinalIgnoreCase)), dau + " không có trong: " + string.Join("; ", ten));
            Assert.DoesNotContain(ten, t => t.Contains("SƠ ĐỒ TÍNH") || t.StartsWith("BẢNG") || t.Contains("THỐNG KÊ"));
        }

        /// <summary>Mặt vẽ không ghi gì.</summary>
        private sealed class BeMatGhiSoRong : IBeMatVe
        {
            public void BatDau(ChuanBanVe chuan, double ltScale) { }
            public void TyLeNet(double tyLe) { }
            public string KieuKichThuoc(int tyLe, double? coChu = null) => "";
            public bool CoKhoi(string ten) => true;
            public void BatDauKhoi(string ten) { }
            public void ChenKhoiNgoai(NguonKhoiNgoai nguon) { }
            public void KetThucKhoi() { }
            public void BatDauLayout(string ten, string khoGiay, double rong, double cao) { }
            public void KhungNhin(Diem tamGiay, double rongGiay, double caoGiay, Diem tamModel, double caoModel, string lop) { }
            public void VeModel() { }
            public void Duong(string lop, Diem dau, Diem cuoi) { }
            public void DaTuyen(string lop, IReadOnlyList<Diem> dinh, bool kin) { }
            public void Tron(string lop, Diem tam, double banKinh) { }
            public void Cung(string lop, Diem tam, double banKinh, double gocDau, double gocCuoi) { }
            public void Chu(string lop, string noiDung, Diem viTri, double chieuCao, double goc, CanLe canLe, string kieuChu) { }
            public void KichThuoc(string lop, Diem d1, Diem d2, Diem dd, double goc, string? noiDung, Diem? viTriChu, string kieu) { }
            public void To(string lop, IReadOnlyList<Diem> bien, MauToMau mau, double tyLeMau) { }
            public void ToMauRieng(string lop, IReadOnlyList<Diem> bien, (byte R, byte G, byte B) mau) { }
            public void Chen(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY) { }
            public void DinhNghiaThuocTinh(Chu dn) { }
            public void ChenThuocTinh(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY, Chu chu) { }
            public void KetThuc() { }
        }
    }
}
