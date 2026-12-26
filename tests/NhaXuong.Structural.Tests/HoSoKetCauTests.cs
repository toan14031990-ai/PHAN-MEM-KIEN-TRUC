using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.ThuyetMinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.Structural.HoSo;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Mốc 8 – luồng A: chuỗi thiết kế tổng hợp → bộ hồ sơ KC theo tiết diện đã tính + thuyết minh gộp có mục lục.</summary>
    public class HoSoKetCauTests
    {
        private static readonly ConcurrentDictionary<string, KetQuaThietKeTongHop> _kq = new();
        private static string Mau(string ten) => Path.Combine(AppContext.BaseDirectory, "mau", ten + ".json");
        private static KetQuaThietKeTongHop Kq(string ten) => _kq.GetOrAdd(ten, t => ThietKeTongHop.Chay(Mau(t), "12/12/2026", "TM.pdf"));

        private static MoHinhDaDung MoHinhDaThietKe(string ten)
        {
            var ct = DocGhiMoHinh.DocChuoi(Kq(ten).JsonDaThietKe).CongTrinh!;
            var d = DungMoHinh.Dung(ct, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
            Assert.True(d.ThanhCong, string.Join("\n", d.ThongBao));
            return d.MoHinh!;
        }

        [Fact]
        public void Nha_van_phong_bon_tang_moi_cau_kien_dat()
        {
            var ct = NhaXuong.Core.NhapNhanh.DungTuThongSo.Dung(new NhaXuong.Core.NhapNhanh.ThongSoNhanh { NhaVanPhong = true, BeRong = 16000, ChieuDai = 42000, SoTangXuong = 4 }).CongTrinh;
            string tep = Path.Combine(Path.GetTempPath(), $"nvp_{Guid.NewGuid():N}.json");
            File.WriteAllText(tep, JsonTuyChon.Ghi(ct));
            try
            {
                var kq = ThietKeTongHop.Chay(tep, "12/12/2026", "TM.pdf");
                Assert.True(kq.Dat);
                Assert.Contains(kq.Tai.TacDong, t => t.Ma == "HT_SX" && !t.Ten.Contains("xưởng"));
            }
            finally { File.Delete(tep); }
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72", true)]
        [InlineData("mau3_btct_18x54_van_phong", false)]
        public void TongHop_Dat_GhiDaThietKeVaoMoHinh(string ten, bool thep)
        {
            var kq = Kq(ten);
            Assert.True(kq.Dat);
            Assert.Equal(thep, kq.Thep != null);
            var j = JsonNode.Parse(kq.JsonDaThietKe)!;
            var dtk = j["ketCau"]?["daThietKe"];
            Assert.NotNull(dtk);
            Assert.Equal(thep, (bool?)dtk!["thep"] ?? false);
            Assert.True((bool)dtk["mong"]!);
            Assert.Equal("12/12/2026", (string)dtk["ngay"]!);
            Assert.NotEmpty(j["ketCau"]!["mong"]!.AsArray());
            if (!thep)
            {
                Assert.True((bool)dtk["btct"]!);
                var ct = j["ketCau"]!["cotThep"]!.AsObject();
                Assert.True(ct.ContainsKey("cotBien") && ct.ContainsKey("keo"));
            }
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void MoHinhDaThietKe_TietDienVaMongLaDaTinh(string ten)
        {
            var kc = MoHinhDaThietKe(ten).KetCau;
            Assert.True(kc.TietDienDaTinh);
            Assert.True(kc.MongDaTinh);
            Assert.Contains("KẾT QUẢ TÍNH TOÁN", kc.GhiChuNguonTietDien.ToUpperInvariant());
            // Móng đơn / đài cọc (kể cả đài ghép) đã tính; móng băng và móng đơn ghép nhiều cột còn sơ bộ, có ghi rõ (hạn chế đã biết).
            foreach (var m in kc.LoaiMong.Where(m => m.Loai != LoaiMongDinhVi.Bang))
            {
                bool donGhep = m.CotTren.Count > 1 && m.Coc.Count == 0;
                if (donGhep) Assert.Contains("ghép", m.CanCu);
                else Assert.True(m.DaThietKe, m.Ma);
            }
            if (kc.VatLieuKhung == VatLieuKc.Btct)
                Assert.Contains(kc.ThepTietDien.Values, t => t.DaTinh && t.HeSoSuDung > 0);
        }

        [Fact]
        public void Mau2_DaiCocGhep_SoCocNhanSoCot()
        {
            var kq = Kq("mau2_thep_2nhip_2x30x120");
            Assert.True(kq.Dat);
            var kc = MoHinhDaThietKe("mau2_thep_2nhip_2x30x120").KetCau;
            var ghep = kc.LoaiMong.Where(m => m.CotTren.Count > 1 && m.Coc.Count > 0).ToList();
            Assert.NotEmpty(ghep);
            foreach (var m in ghep)
            {
                Assert.True(m.DaThietKe, m.Ma);
                Assert.Contains("ghép", m.CanCu);
                Assert.Equal(0, m.Coc.Count % m.CotTren.Count);
                Assert.True(m.Coc.Count >= 2 * m.CotTren.Count);
            }
        }

        [Fact]
        public void MoHinhSoBo_KhongGhiDaTinh()
        {
            var ct = DocGhiMoHinh.DocTep(Mau("mau1_thep_1nhip_24x72")).CongTrinh!;
            var kc = DungMoHinh.Dung(ct, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh()).MoHinh!.KetCau;
            Assert.False(kc.TietDienDaTinh);
            Assert.Contains("SƠ BỘ", kc.GhiChuNguonTietDien.ToUpperInvariant());
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void BoHoSoKc_TuKiemTraSach_CanhBaoMoiTo_DanhMucDu(string ten)
        {
            var m = MoHinhDaThietKe(ten);
            var c = ChuanBanVe.MacDinh();
            var ch = CauHinhHoSo.MacDinhKetCau();
            var xep = new XepHoSo(m, c, ch, null, "12/12/2026", ketCau: true);
            foreach (var b in Kq(ten).BangGhiChu) xep.BangThem.Add(new BangThemHoSo { TieuDe = b.TieuDe, Cot = b.Cot, Rong = b.Rong, Hang = b.Hang });
            var bo = xep.Tao();

            var loi = KiemTraHoSo.KiemTra(bo, c, xep.VungDung, xep.OKhungTen);
            Assert.True(loi.Count == 0, string.Join("\n", loi));
            Assert.Equal(LoaiToHoSo.Bia, bo.To[0].Loai);
            Assert.Contains(bo.To, t => t.Loai == LoaiToHoSo.DanhMuc);
            Assert.Contains(bo.To, t => t.Loai == LoaiToHoSo.GhiChuChung);

            var ds = bo.ToDanhSo.ToList();
            for (int i = 0; i < ds.Count; i++) Assert.EndsWith($"KC-{i + 1:00}", ds[i].KyHieu);
            var ma = ds.SelectMany(t => t.MaHinh).ToList();
            foreach (var p in new[] { "KC-MB-MONG", "KC-CT-MONG", "KC-MB-COT", "KC-KHUNG-NGANG", "KC-MB-MAI", "KC-THONG-KE" })
                Assert.Contains(ma, x => x.StartsWith(p));

            // Dải cảnh báo "tính theo … – kỹ sư kiểm tra và ký" in trên MỌI trang (kể cả bìa).
            foreach (var t in bo.To)
            {
                string chu = string.Join(" ", t.Giay.ThucThe.OfType<Chu>().Select(x => x.NoiDung)).ToUpperInvariant();
                Assert.True(chu.Contains("TÍNH THEO") && !chu.Contains("CAN_CU_TINH") && chu.Contains("KIỂM TRA VÀ KÝ"), $"Tờ {t.KyHieu} thiếu cảnh báo");
            }
            // Ghi chú chung có bảng vật liệu / tiết diện đã chọn.
            var gc = bo.To.First(t => t.Loai == LoaiToHoSo.GhiChuChung);
            string gcChu = string.Join(" ", gc.Giay.ThucThe.OfType<Chu>().Select(x => x.NoiDung)).ToUpperInvariant();
            Assert.Contains("VẬT LIỆU", gcChu);
            Assert.Contains("TIẾT DIỆN", gcChu);
        }

        [Fact]
        public void ThuyetMinhGop_CoMucLuc_SoTrangPdfTangDan_DocxCoTruongToc()
        {
            var tm = Kq("mau3_btct_18x54_van_phong").ThuyetMinh;
            Assert.NotNull(tm.Bia);
            var muc = tm.MucTrongMucLuc();
            Assert.Contains(muc, k => k.Chu.StartsWith("PHẦN 1."));
            Assert.Contains(muc, k => k.Chu.StartsWith("PHẦN 2."));
            Assert.Contains(muc, k => k.Chu.ToUpperInvariant().Contains("TẢI TRỌNG"));
            Assert.Contains(muc, k => k.Chu.ToUpperInvariant().Contains("MÓNG"));
            Assert.Contains(tm.Khoi, k => k.Loai == LoaiKhoi.CanhBao);

            string pdf = Path.Combine(Path.GetTempPath(), $"tm_{Guid.NewGuid():N}.pdf");
            try
            {
                var trang = GhiPdfThuyetMinh.Ghi(tm, pdf);
                Assert.Equal(muc.Count, trang.Count);
                Assert.All(trang, p => Assert.True(p >= 3, $"trang {p}"));   // sau bìa + mục lục
                for (int i = 1; i < trang.Count; i++) Assert.True(trang[i] >= trang[i - 1]);
                string xml = GhiDocx.TaoDocument(tm, trang);
                Assert.Contains("TOC \\o", xml);
                Assert.Contains(muc[0].Chu, xml);
            }
            finally { File.Delete(pdf); }
        }

        [Fact]
        public void ThemPhan_LuiCapVaDanhSoTheoPhan()
        {
            var con = new TaiLieu { TieuDe = "Con" };
            con.Muc(1, "1. Số liệu").Muc(2, "1.1. Vật liệu").Muc(3, "a) Bê tông").Doan("x");
            var gop = new TaiLieu { TieuDe = "Gộp" };
            gop.MucLuc();
            gop.ThemPhan(2, "THÉP", con);
            var m = gop.Khoi.Where(k => k.Loai == LoaiKhoi.Muc).Select(k => (k.CapDo, k.Chu)).ToList();
            Assert.Equal((1, "PHẦN 2. THÉP"), m[0]);
            Assert.Equal((2, "2.1. Số liệu"), m[1]);
            Assert.Equal((3, "2.1.1. Vật liệu"), m[2]);
            Assert.Equal((3, "a) Bê tông"), m[3]);
            Assert.Equal(2, gop.MucTrongMucLuc().Count);
        }
    
        /// <summary>Kiểm thử toàn quy trình: mẫu BTCT 24 m cầu trục 5 T đạt khe hở với tiết diện sơ bộ, nhưng dầm mái/cột đã tính
        /// làm cầu trục chạm kết cấu mái. Thiết kế tổng hợp phải tự hạ ray / tăng λ, thiết kế lại và mô hình cuối hết cảnh báo khe hở.</summary>
        [Fact]
        public void CauTruc_TietDienDaTinhLamThieuKheHo_TuHaRayVaThietKeLai()
        {
            var tep = Path.Combine(AppContext.BaseDirectory, "mau", "thu_vien_mau", "B24-6-9-5T.json");
            var kq = ThietKeTongHop.Chay(tep, "12/12/2026", "TM.pdf");
            Assert.NotEmpty(kq.DieuChinh);
            Assert.Empty(kq.CanhBaoKheHo);
            Assert.True(kq.Dat);
            var doc = DocGhiMoHinh.DocChuoi(kq.JsonDaThietKe);
            var dung = DungMoHinh.Dung(doc.CongTrinh!, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
            Assert.True(dung.ThanhCong);
            Assert.DoesNotContain(dung.ThongBao, t => t.MucDo == NhaXuong.Core.KiemTra.MucDo.CanhBao && t.DuongDan.StartsWith("cauTruc["));
            Assert.True(doc.CongTrinh!.CauTruc[0].CaoDoDinhRay < 6600);
            // Thuyết minh ghi rõ điều chỉnh.
            Assert.Contains(kq.ThuyetMinh.MucTrongMucLuc(), m => m.Chu.Contains("Điều chỉnh vị trí ray"));
        }
}
}
