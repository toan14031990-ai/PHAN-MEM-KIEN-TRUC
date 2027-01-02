using System;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.CauHinh;
using NhaXuong.DuToan.MoHinh.LapDuToan;
using NhaXuong.DuToan.MoHinh.Xuat;
using Xunit;

namespace NhaXuong.DuToan.MoHinh.Tests
{
    public class DuToanKienTrucTests
    {
        public const string Mau1 = "mau1_thep_1nhip_24x72", Mau2 = "mau2_thep_2nhip_2x30x120", Mau3 = "mau3_btct_18x54_van_phong";

        internal static MoHinhDaDung Dung(string ten, int? soThang = null, LoaiTamBaoChe? tam = null)
        {
            var doc = DocGhiMoHinh.DocTep(Path.Combine(AppContext.BaseDirectory, "mau", ten + ".json"));
            if (soThang != null) doc.CongTrinh!.KhoiVanPhong!.SoThang = soThang;
            if (tam != null) (doc.CongTrinh!.KienTruc ??= new KienTruc()).ChieuCaoTuong.TamTuongBao = tam;
            var kq = DungMoHinh.Dung(doc.CongTrinh!);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return kq.MoHinh!;
        }

        internal static BangGiaVatTu GiaMau(bool boSung = true)
        {
            var g = BangGiaVatTu.Doc(Path.Combine(AppContext.BaseDirectory, "mau", "dinh_muc", "bang_gia_chung_gia_lap.csv"));
            if (boSung) BaoGiaBoSung.Gop(g, Path.Combine(AppContext.BaseDirectory, "mau", "dinh_muc", "bao_gia_bo_sung_gia_lap.csv"));
            return g;
        }

        internal static KetQuaDuToan Lap(string ten, BangGiaVatTu? gia = null, CauHinhDuToanKt? ch = null)
        {
            ch ??= CauHinhDuToanKt.MacDinh();
            var kl = BocKhoiLuongKienTruc.Boc(Dung(ten), ch);
            return LapDuToanKienTruc.Lap(kl, new GanMaDinhMuc(BangTraDinhMuc.MacDinh()), gia ?? GiaMau(), DonGiaNcMay.MacDinh(), ch);
        }

        private static DongKhoiLuong Dong(BangKhoiLuong b, string batDau) =>
            b.SapXep().Single(d => d.MoTa.StartsWith(batDau, StringComparison.Ordinal));

        // ───────────── khối lượng, kiểm tra bằng tính tay ─────────────

        [Fact]
        public void Nha_van_phong_co_ban_le_tan_va_khong_con_chu_xuong()
        {
            var ct = NhaXuong.Core.NhapNhanh.DungTuThongSo.Dung(new NhaXuong.Core.NhapNhanh.ThongSoNhanh { NhaVanPhong = true, BeRong = 16000, ChieuDai = 42000, SoTangXuong = 4 }).CongTrinh;
            var kl = BocKhoiLuongKienTruc.Boc(NhaXuong.Core.QuyTac.DungMoHinh.Dung(ct).MoHinh!);
            var ban = Assert.Single(kl.Dong, d => d.HangMuc == HangMucKt.NoiThat);
            Assert.Equal(3.6, ban.KhoiLuong, 3);
            Assert.DoesNotContain(kl.Dong, d => d.MoTa.IndexOf("xưởng", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        [Fact]
        public void Mau1_XayTuong_KhopTinhTay()
        {
            // Mặt A: 72,4 × 1,1 − (CT1 4×4 → phần dưới 1,1 m: 4×1,1 = 4,4) − (CTH1 3 cửa × 1,2×1,1 = 3,96) = 71,28 m² × 0,2 = 14,256 m³.
            // Mặt B tương tự (CC2 + 3 CTH1) = 14,256; hồi 1, 13: 24 × 1,1 − cửa cuốn 5,4×1,1 (6 m thu cho lọt cột hồi, chừa 100 mỗi bên) = 20,46 → 4,092 m³ mỗi mặt.
            // Vách trục 11: 24 × 3 − CT2 3×2,8 − 2 cột × 0,6 × 3 = 60 → 12 m³. Tổng 48,696 m³, trừ lanh tô trên CT2 (3,0 + 2 × 0,25) × 0,2 × 0,2 (khối xây còn lại trên cửa) = 0,14 → 48,556 m³.
            var b = BocKhoiLuongKienTruc.Boc(Dung(Mau1));
            var xay = Dong(b, "Xây tường thẳng gạch rỗng");
            Assert.Equal(48.556, xay.KhoiLuong, 3);
            Assert.Equal("m3", xay.DonVi);
            Assert.Contains(xay.DienGiai, d => d.GiaTri == 14.256 && d.NoiDung.Contains("trục A"));
            Assert.Equal(183.48, Dong(b, "Trát tường ngoài").KhoiLuong, 3);   // 71,28 × 2 + 20,46 × 2
            Assert.Equal(303.48, Dong(b, "Trát tường trong").KhoiLuong, 3);   // 183,48 + vách 60 × 2
        }

        [Fact]
        public void Mau1_Nen_TheoCauTaoVaKichThuocTrongNha()
        {
            // Hộp mép ngoài 72,4 × 24,4, trừ tường 0,2 hai bên → 72,0 × 24,0 = 1728 m².
            var b = BocKhoiLuongKienTruc.Boc(Dung(Mau1));
            Assert.Equal(1728 * 0.2, Dong(b, "Bê tông nền").KhoiLuong, 3);
            Assert.Equal(1728 * 0.15, Dong(b, "Làm lớp cấp phối đá dăm").KhoiLuong, 3);
            Assert.Equal(1728, Dong(b, "Trải lớp nilon").KhoiLuong, 3);
            // Lưới D10a200 một lớp: 2 × 5 × 0,617 × 1,05 = 6,479 kg/m².
            Assert.Equal(2 * 5 * 0.00617 * 100 * 1.05 * 1728 / 1000, Dong(b, "Sản xuất, lắp dựng cốt thép nền").KhoiLuong, 3);
            Assert.Contains(b.ThongBao, t => t.Contains("GIẢ ĐỊNH"));
        }

        [Fact]
        public void Mau1_Mai_TheoMatDoc()
        {
            var m = Dung(Mau1);
            var b = BocKhoiLuongKienTruc.Boc(m);
            double cos = 1 / Math.Sqrt(1 + 0.1 * 0.1);
            double tonMai = (25.0 * 72.8 - 95.0) / cos;   // mép mái 25 × 72,8, trừ 10 tấm lấy sáng 95 m²
            Assert.Equal(tonMai, Dong(b, "Lợp mái tôn").KhoiLuong, 2);
            Assert.Equal(95.0 / cos, Dong(b, "Lợp tấm lấy sáng").KhoiLuong, 2);
            Assert.Equal(72.8, Dong(b, "Sản xuất, lắp dựng tôn úp nóc").KhoiLuong, 3);
            Assert.Equal(2 * 25.0 / cos, Dong(b, "Sản xuất, lắp dựng tôn diềm").KhoiLuong, 2);
        }

        [Fact]
        public void Mau1_ThoatNuoc_TheoMangVaOng()
        {
            var m = Dung(Mau1);
            var b = BocKhoiLuongKienTruc.Boc(m);
            Assert.Equal(2 * 72.8, Dong(b, "Sản xuất, lắp dựng máng xối").KhoiLuong, 3);
            // 10 ống × (miệng máng +8,13 − sân −0,15 + 0,5 m cút/chân ống).
            var mang = m.KienTruc.Mai.MangXoi[0];
            double dai1 = (mang.CaoDoMieng - m.KienTruc.Nen.CotNgoaiNha) / 1000 + 0.5;
            Assert.Equal(m.KienTruc.Mai.Ong.Count * dai1, Dong(b, "Lắp đặt ống nhựa").KhoiLuong, 3);
            Assert.Equal(m.KienTruc.Mai.Ong.Count, Dong(b, "Lắp đặt phễu thu").KhoiLuong, 3);
        }

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        [InlineData(Mau3)]
        public void Cua_KhopThongKeCua(string ten)
        {
            var m = Dung(ten);
            var b = BocKhoiLuongKienTruc.Boc(m);
            double tk = m.KienTruc.ThongKeCua.Where(g => g.Loai != LoaiCua.CuaTroi).Sum(g => g.SoLuong * g.Rong * g.Cao / 1e6);
            double kl = b.SapXep().Where(d => d.HangMuc == HangMucKt.Cua).Sum(d => d.KhoiLuong);
            Assert.Equal(tk, kl, 3);
            Assert.Equal(m.KienTruc.ThongKeCua.Count(g => g.Loai != LoaiCua.CuaTroi), b.SapXep().Count(d => d.HangMuc == HangMucKt.Cua));
        }

        [Fact]
        public void Mau3_Seno_VaVanPhong()
        {
            // Số liệu tính tay theo bố cục một ô thang (khoiVanPhong.soThang = 1).
            var b = BocKhoiLuongKienTruc.Boc(Dung(Mau3, soThang: 1));
            var xay = Dong(b, "Xây tường thẳng gạch đặc 6,5x10,5x22, dày 22cm, chiều cao ≤6m");
            var seno = xay.DienGiai.Where(d => d.NoiDung.StartsWith("Tường sênô")).ToList();
            Assert.Equal(2, seno.Count);
            Assert.All(seno, d => Assert.Equal(54.84 * 0.9 * 0.22, d.GiaTri, 3));
            Assert.Equal(972 * 0.2, Dong(b, "Bê tông nền").KhoiLuong, 3);     // (54,44 − 0,44) × (18,44 − 0,44)
            // Ốp WC 4 phòng × (chu vi 17 × 1,8 − cửa 0,75 × 1,8) = 4 × 29,25 (WC mặc định 12 m², rộng hơn).
            Assert.Equal(4 * 29.25, Dong(b, "Ốp gạch").KhoiLuong, 3);
            // Vách văn phòng tự bố trí được bả + sơn (đã bả); phần ốp WC trừ khỏi bả/sơn.
            var ba = Dong(b, "Bả bằng bột bả");
            Assert.Contains(ba.DienGiai, d => d.NoiDung.StartsWith("VP-T1-"));
            Assert.Contains(ba.DienGiai, d => d.GiaTri < 0 && d.NoiDung.Contains("ốp"));
            // Lát nền = tổng diện tích thông thuỷ các phòng.
            var m = Dung(Mau3, soThang: 1);
            Assert.Equal(m.KienTruc.Phong.Sum(p => p.DienTich), Dong(b, "Lát nền gạch").KhoiLuong, 2);
        }

        [Fact]
        public void Mau2_VachPanel_TheoTungLoai_VaMaiPu()
        {
            var b = BocKhoiLuongKienTruc.Boc(Dung(Mau2));
            Assert.Contains(b.SapXep(), d => d.MoTa.Contains("panel PU") && d.ThuocTinh.Chu["loai_panel"] == "pu");
            Assert.Contains(b.SapXep(), d => d.MoTa.Contains("panel EPS") && d.ThuocTinh.Chu["loai_panel"] == "eps");
            var mai = Dong(b, "Lợp mái tôn PU");
            Assert.Equal("cachnhiet", mai.ThuocTinh.Chu["ma_ton"]);
            Assert.DoesNotContain(b.SapXep(), d => d.MoTa.StartsWith("Lắp bông thủy tinh"));   // tôn PU đã có lớp cách nhiệt
            Assert.Contains(b.SapXep(), d => d.MoTa.StartsWith("Cung cấp, lắp dựng lá chớp"));    // cửa trời
        }

        // ───────────── gán mã, đơn giá, tổng hợp ─────────────

        [Fact]
        public void GanMa_TheoThuocTinhMoHinh()
        {
            var kq = Lap(Mau3);
            string Ma(string batDau) => kq.Dong.First(d => d.KhoiLuong.MoTa.StartsWith(batDau, StringComparison.Ordinal)).Ma!.MaHieu;
            Assert.Equal("AE.22214", Ma("Xây tường thẳng gạch đặc 6,5x10,5x22, dày 22cm, chiều cao ≤6m"));
            Assert.Equal("AE.22114", Ma("Xây tường thẳng gạch đặc 6,5x10,5x22, dày 11cm"));
            Assert.Equal("AK.21124", Ma("Trát tường ngoài"));
            Assert.Equal("AK.21224", Ma("Trát tường trong"));
            Assert.Equal("AF.31310", Ma("Bê tông nền"));
            Assert.Equal("AK.31110", Ma("Ốp gạch"));
            Assert.Equal("AK.51250", Ma("Lát nền gạch"));
            Assert.Equal("BB.13107", Ma("Lắp đặt ống nhựa"));
            var kq2 = Lap(Mau2);
            Assert.Equal("BB.13108", kq2.Dong.First(d => d.KhoiLuong.MoTa.StartsWith("Lắp đặt ống nhựa")).Ma!.MaHieu);   // D140
            Assert.Equal("AK.12221", kq2.Dong.First(d => d.KhoiLuong.MoTa.StartsWith("Lợp mái tôn PU")).Ma!.MaHieu);
            Assert.Equal("TT.VACHPANEL", kq2.Dong.First(d => d.KhoiLuong.MoTa.Contains("panel PU")).Ma!.MaHieu);
        }

        [Fact]
        public void ChuyenDonVi_SangDonViDinhMuc()
        {
            var kq = Lap(Mau1);
            var mai = kq.Dong.First(d => d.KhoiLuong.MoTa.StartsWith("Lợp mái tôn"));
            Assert.Equal("100m2", mai.DonVi);
            Assert.Equal(mai.KhoiLuong.KhoiLuong / 100, mai.KhoiLuongDm, 6);
            var ong = kq.Dong.First(d => d.KhoiLuong.MoTa.StartsWith("Lắp đặt ống nhựa"));
            Assert.Equal("100m", ong.DonVi);
        }

        [Fact]
        public void DonGia_VatLieuNhanCongMay_TuHaoPhi()
        {
            var kq = Lap(Mau1);
            var trat = kq.Dong.First(d => d.KhoiLuong.MoTa.StartsWith("Trát tường ngoài"));
            // NC: 0,2 công bậc 4,0/7 × 310.000; M: 0,003 ca trộn vữa × 320.000.
            Assert.Equal(Math.Round(0.2 * 310000), trat.DonGiaNC);
            Assert.Equal(Math.Round(0.003 * 320000), trat.DonGiaM);
            double vl = trat.HaoPhi.Where(h => h.HaoPhi.Loai == LoaiHaoPhi.VL && h.DonGia != null).Sum(h => h.HaoPhi.HaoPhi * h.DonGia!.Value);
            Assert.Equal(Math.Round(vl), trat.DonGiaVL);
            Assert.Equal(Math.Round(trat.KhoiLuongDm * trat.DonGiaVL), trat.ThanhTienVL);
        }

        [Fact]
        public void TongHop_TheoTyLeTT36()
        {
            var th = Lap(Mau1).TongHop;
            Assert.Equal(6.2, th.TyLeC);            // T < 40 tỷ, công trình công nghiệp
            Assert.Equal(2.0, th.TyLeTT);
            Assert.Equal(6.0, th.TyLeTL);
            Assert.Equal(1.1, th.TyLeLT);
            Assert.Equal(Math.Round(th.T * 0.062), th.C);
            Assert.Equal(Math.Round((th.T + th.GT) * 0.06), th.TL);
            Assert.Equal(th.T + th.C + th.TT + th.TL, th.G);
            Assert.Equal(th.G + Math.Round(th.G * 0.1), th.Gxd);
        }

        [Fact]
        public void TraBac_ChiPhiChung()
        {
            var ch = CauHinhDuToanKt.MacDinh().ChiPhi;
            Assert.Equal(6.2, CauHinhDuToanKt.ChiPhiCh.TraBac(ch.ChiPhiChung, 39e9));
            Assert.Equal(6.0, CauHinhDuToanKt.ChiPhiCh.TraBac(ch.ChiPhiChung, 50e9));
            Assert.Equal(5.3, CauHinhDuToanKt.ChiPhiCh.TraBac(ch.ChiPhiChung, 300e9));
            Assert.Equal(4.6, CauHinhDuToanKt.ChiPhiCh.TraBac(ch.ChiPhiChung, 2000e9));
        }

        // ───────────── đánh dấu thiếu mã / thiếu giá ─────────────

        [Fact]
        public void KhongCoBangGia_MoiDongThieuGia()
        {
            var kq = Lap(Mau1, BangGiaVatTu.Rong());
            Assert.All(kq.Dong.Where(d => d.Ma != null && d.HaoPhi.Any(h => h.HaoPhi.Loai == LoaiHaoPhi.VL && !h.HaoPhi.LaPhanTram)),
                d => Assert.Contains("THIẾU GIÁ", d.DanhDau));
            Assert.Equal(0, kq.TongHop.VL);
            Assert.True(kq.TongHop.NC > 0);
        }

        [Fact]
        public void MaTamTinh_DanhDauCanChon_VanTinhTien()
        {
            var kq = Lap(Mau1);
            var cua = kq.Dong.First(d => d.KhoiLuong.MoTa.Contains("cửa cuốn"));
            Assert.Equal(TrangThaiDong.CanChonTamDung, cua.TrangThai);
            Assert.Equal("TT.CUA.CUON", cua.Ma!.MaHieu);
            Assert.Contains("CẦN CHỌN", cua.DanhDau);
            Assert.True(cua.ThanhTienVL > 0);
        }

        [Fact]
        public void LopNenLa_KhongCoMa_DanhDauThieuMa()
        {
            var m = Dung(Mau1);
            m.KienTruc.Mai.LopNen.Insert(0, "Lớp vật liệu lạ không có trong định mức xyz");
            var kl = BocKhoiLuongKienTruc.Boc(m);
            var kq = LapDuToanKienTruc.Lap(kl, new GanMaDinhMuc(BangTraDinhMuc.MacDinh()), GiaMau(), DonGiaNcMay.MacDinh(), CauHinhDuToanKt.MacDinh());
            var d = kq.Dong.First(x => x.KhoiLuong.MoTa.StartsWith("Lớp vật liệu lạ"));
            Assert.Equal(TrangThaiDong.ThieuMa, d.TrangThai);
            Assert.Contains("THIẾU MÃ", d.DanhDau);
            Assert.Equal(0, d.ThanhTienVL + d.ThanhTienNC + d.ThanhTienM);
        }

        [Fact]
        public void TuDienNguoiDung_ChonMaThayTamTinh()
        {
            var bang = BangTraDinhMuc.MacDinh();
            var kl = BocKhoiLuongKienTruc.Boc(Dung(Mau1, tam: LoaiTamBaoChe.Ton1Lop));
            var moTa = kl.SapXep().First(d => d.MoTa.StartsWith("Lắp dựng vách tôn")).MoTa;
            var td = new System.Collections.Generic.Dictionary<string, string> { [GanMaDinhMuc.KhoaTuDien(moTa)] = "AK.12221" };
            var kq = LapDuToanKienTruc.Lap(kl, new GanMaDinhMuc(bang, td), GiaMau(), DonGiaNcMay.MacDinh(), CauHinhDuToanKt.MacDinh());
            var d = kq.Dong.First(x => x.KhoiLuong.MoTa == moTa);
            Assert.Equal(TrangThaiDong.DaGan, d.TrangThai);
            Assert.Equal("AK.12221", d.Ma!.MaHieu);
        }

        [Fact]
        public void BaoGiaBoSung_KhongDeCongBoGia()
        {
            var g = GiaMau(boSung: false);
            double gachRong = g.TimGia("GACH.RONG")!.Gia;
            var tep = Path.GetTempFileName();
            File.WriteAllText(tep, "ma,ten,don_vi,gia\nGACH.RONG,x,viên,99999\nTAM.ALU,Alu,m2,650000\n");
            var them = BaoGiaBoSung.Gop(g, tep);
            Assert.Equal(new[] { "TAM.ALU" }, them);
            Assert.Equal(gachRong, g.TimGia("GACH.RONG")!.Gia);
        }

        // ───────────── xuất Excel ─────────────

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau3)]
        public void XuatExcel_DuSheet_CongThucVaDanhDau(string ten)
        {
            var kq = Lap(ten);
            var tep = Path.Combine(Path.GetTempPath(), ten + "_dt_test.xlsx");
            XuatExcelG8.Xuat(kq, tep);
            using var wb = new XLWorkbook(tep);
            foreach (var s in new[] { XuatExcelG8.SheetTongHop, XuatExcelG8.SheetChiTiet, XuatExcelG8.SheetDonGia, XuatExcelG8.SheetPhanTich, XuatExcelG8.SheetVatTu, XuatExcelG8.SheetBoSung, XuatExcelG8.SheetThongSo })
                Assert.True(wb.Worksheets.Contains(s), s);
            var ct = wb.Worksheet(XuatExcelG8.SheetChiTiet);
            var dongCv = ct.RowsUsed().Where(r => r.RowNumber() > 6 && r.Cell(1).DataType == XLDataType.Number).ToList();
            Assert.Equal(kq.Dong.Count, dongCv.Count);
            Assert.All(dongCv, r => Assert.StartsWith("ROUND(E", r.Cell(9).FormulaA1));
            Assert.All(dongCv.Where(r => r.Cell(2).GetString().Length > 0), r => Assert.Contains(XuatExcelG8.SheetDonGia, r.Cell(6).FormulaA1));
            // Dòng cần chọn có ghi chú đánh dấu.
            Assert.Contains(dongCv, r => r.Cell(12).GetString().Contains("CẦN CHỌN"));
            var th = wb.Worksheet(XuatExcelG8.SheetTongHop);
            Assert.Equal("E20+E21", th.Cell(22, 5).FormulaA1);
            Assert.Contains(XuatExcelG8.SheetChiTiet, th.Cell(9, 5).FormulaA1);
            var bs = wb.Worksheet(XuatExcelG8.SheetBoSung);
            Assert.Equal(kq.Dong.Count(d => d.CanXem), bs.RowsUsed().Count(r => r.RowNumber() > 6));
        }

        [Fact]
        public void XuatNhapG8_MaKhoiLuongDonViDinhMuc()
        {
            var kq = Lap(Mau1);
            var tep = Path.Combine(Path.GetTempPath(), "mau1_nhap_g8_test.xlsx");
            XuatNhapG8.Xuat(kq, tep);
            using var wb = new XLWorkbook(tep);
            var ws = wb.Worksheet(1);
            Assert.Equal("Mã hiệu", ws.Cell(1, 2).GetString());
            Assert.Equal("Khối lượng", ws.Cell(1, 5).GetString());
            var mai = ws.RowsUsed().First(r => r.Cell(3).GetString().StartsWith("Lợp mái tôn"));
            Assert.Equal("AK.12221", mai.Cell(2).GetString());
            Assert.Equal("100m2", mai.Cell(4).GetString());
            Assert.Equal(Math.Round(kq.Dong.First(d => d.KhoiLuong.MoTa.StartsWith("Lợp mái tôn")).KhoiLuongDm, 4), mai.Cell(5).GetDouble(), 4);
        }

        [Theory]
        [InlineData(0, "Không")]
        [InlineData(15, "Mười lăm")]
        [InlineData(105, "Một trăm lẻ năm")]
        [InlineData(1021, "Một nghìn không trăm hai mươi mốt")]
        [InlineData(2795722464, "Hai tỷ bảy trăm chín mươi lăm triệu bảy trăm hai mươi hai nghìn bốn trăm sáu mươi tư")]
        public void DocSoThanhChu(double so, string chu) => Assert.Equal(chu, DocSo.ThanhChu(so));
    }
}
