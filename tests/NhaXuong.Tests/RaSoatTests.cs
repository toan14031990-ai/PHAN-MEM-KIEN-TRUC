using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.RaSoat;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using Xunit;

namespace NhaXuong.Tests
{
    public class RaSoatTests
    {
        private static CongTrinh DocMau(string tep) => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;

        private static (MoHinhDaDung M, KetQuaRaSoat Kq) RaSoat(CongTrinh ct, QuyTacRaSoat? q = null)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Where(t => t.MucDo == MucDo.Loi)));
            return (kq.MoHinh!, RaSoatTieuChuan.Chay(kq.MoHinh!, q));
        }

        // ───────────── Bảng quy tắc ─────────────

        [Fact]
        public void BangQuyTac_MoiQuyTacCoCanCuVaThamSo_MaDuyNhat()
        {
            var q = QuyTacRaSoat.MacDinh();
            Assert.True(q.QuyTac.Count >= 20);
            Assert.Equal(q.QuyTac.Count, q.QuyTac.Select(x => x.Ma).Distinct().Count());
            foreach (var r in q.QuyTac)
            {
                Assert.False(string.IsNullOrWhiteSpace(r.VanBan), r.Ma);
                Assert.False(string.IsNullOrWhiteSpace(r.DieuKhoan), r.Ma);
                Assert.False(string.IsNullOrWhiteSpace(r.MoTa), r.Ma);
                Assert.Matches(@"^(TN|TH|LC|CT|PC)-\d\d$", r.Ma);
            }
            Assert.NotEmpty(q.KhoangCachThoatNanF5.Bang);
            Assert.Contains("CuaThoatHiem", q.LoaiCuaThoatNan);
        }

        [Theory]
        [InlineData("C", "IV", 1, false, 25000)]
        [InlineData("C", "IV", 3, true, 1400)]   // bậc IV không được tăng
        [InlineData("C", "III", 3, false, 5200)]
        [InlineData("C", "III", 3, true, 10400)]
        [InlineData("C1", "III", 3, true, 7800)]
        [InlineData("C", "II", 3, false, 10400)]
        public void KhoangChay_TraBangH9(string hang, string bac, int soTang, bool cct, double m2)
            => Assert.Equal(m2, QuyTacRaSoat.MacDinh().KhoangChayF5.Tra(hang, bac, "S0", soTang, cct)!.DienTich);

        [Theory]
        [InlineData("T3T-30x54")]
        [InlineData("T3T-60x90")]
        public void NhaMau3Tang_DatKhoangChay_BacIVThiKhongDat(string ma)
        {
            var ct = NhaXuong.Core.NhapNhanh.DungTuThongSo.Dung(NhaXuong.Core.NhapNhanh.ThuVienMau.MacDinh().Tim(ma)!.ThongSo).CongTrinh;
            var (_, kq) = RaSoat(ct);
            Assert.DoesNotContain(kq.Muc, m => m.KetLuan == KetLuan.KhongDat); Assert.Contains(kq.Muc, m => m.Ma == "PC-01");
            Assert.Contains("bậc chịu lửa III", GhiChuPhongChay.Dong(ct)); Assert.Contains("R 45", GhiChuPhongChay.Dong(ct));
            ct.RaSoat = null; Assert.Null(GhiChuPhongChay.Dong(ct));
            Assert.Contains(RaSoat(ct).Kq.Muc, m => m.Ma == "PC-01" && m.KetLuan == KetLuan.KhongDat && m.GioiHan.Contains("1400"));
        }

        [Fact]
        public void NhaMau3TangBeTong_BacII_DatKhoangChayKhongCanSprinkler()
        {
            var ct = NhaXuong.Core.NhapNhanh.DungTuThongSo.Dung(NhaXuong.Core.NhapNhanh.ThuVienMau.MacDinh().Tim("B3T-60x90")!.ThongSo).CongTrinh;
            Assert.DoesNotContain(RaSoat(ct).Kq.Muc, m => m.KetLuan == KetLuan.KhongDat);
            Assert.Contains("bậc chịu lửa II", GhiChuPhongChay.Dong(ct));
        }

        [Fact]
        public void MaQuyTacDungTrongMa_DeuCoTrongBangQuyTac()
        {
            var ma = QuyTacRaSoat.MacDinh().QuyTac.Select(x => x.Ma).ToHashSet();
            var thuMuc = Path.Combine(TimGoc(), "src", "NhaXuong.Core", "RaSoat");
            foreach (var tep in Directory.GetFiles(thuMuc, "*.cs"))
                foreach (Match m in Regex.Matches(File.ReadAllText(tep), "\"((TN|TH|LC|CT|PC)-\\d\\d)\""))
                    Assert.True(ma.Contains(m.Groups[1].Value), $"{Path.GetFileName(tep)} dùng mã {m.Groups[1].Value} không có trong ra_soat_tieu_chuan.json");
        }

        private static string TimGoc()
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (d != null && !File.Exists(Path.Combine(d.FullName, "NhaXuong.sln"))) d = d.Parent;
            return d!.FullName;
        }

        [Fact]
        public void BangG3_TraTheoKhoiTichMatDoChieuCao()
        {
            var b = QuyTacRaSoat.MacDinh().KhoangCachThoatNanF5;
            // C2, bậc IV, S0, 10 nghìn m³, ≤ 1 người/m² → 100 m (dòng ≤ 15).
            var (tim, gh, _) = b.Tra("C2", "IV", "S0", 10000);
            Assert.True(tim);
            Assert.Equal(100, gh);
            // Nội suy 15 → 30: 22,5 nghìn m³ → (100 + 145) / 2 = 122,5 m.
            Assert.Equal(122.5, b.Tra("C", "II", "S0", 22500).GiaTri);
            // ≥ 80 nghìn m³ → 240; mật độ 2 người/m² → 140.
            Assert.Equal(240, b.Tra("C", "IV", "S0", 81000).GiaTri);
            Assert.Equal(140, b.Tra("C", "IV", "S0", 81000, 2).GiaTri);
            // Cao 9 m: +20 % (100 → 120), hạng C trần 240 m.
            Assert.Equal(120, b.Tra("C", "IV", "S0", 10000, 1, 9).GiaTri);
            Assert.Equal(240, b.Tra("C", "IV", "S0", 81000, 1, 9).GiaTri);
            // Hạng E, D: không hạn chế.
            var (tim2, gh2, _) = b.Tra("E", "II", "S0", 50000);
            Assert.True(tim2);
            Assert.Null(gh2);
            Assert.Null(b.Tra("D", "IV", "S0", 50000).GiaTri);
            Assert.False(b.Tra("C", "V", "S0", 10000).TimThay);
        }

        // ───────────── 3 mẫu ─────────────

        [Fact]
        public void Mau1_VungSauVachTruc11_ChiCoCuaTruot_LaLoiKhongCoLoiThoat()
        {
            var (_, kq) = RaSoat(DocMau("mau1_thep_1nhip_24x72.json"));
            var loi = Assert.Single(kq.Loi);
            Assert.Equal("TN-06", loi.Ma);
            Assert.Contains("CT2", loi.MoTa);
            Assert.Contains("12", loi.ViTri);
            Assert.NotNull(loi.Diem);
            Assert.True(loi.Diem!.Value.X > 60000); // sau vách trục 11
            Assert.Contains("QCVN 06:2022", loi.CanCu);
        }

        [Fact]
        public void Mau1_ThemCuaDiCanhCuaTruot_HetLoi()
        {
            var ct = DocMau("mau1_thep_1nhip_24x72.json");
            // Cửa ngách mở bản lề trên vách trục 11 cạnh cửa trượt.
            ct.KienTruc!.Cua.Add(new CuaKhaiBaoKt { Loai = LoaiCua.CuaDi1Canh, Rong = 1000, Cao = 2200, Truc = "11", TuTruc = "A", KhoangCach = 16000, HuongMo = HuongMoCua.RaNgoai });
            var (_, kq) = RaSoat(ct);
            Assert.DoesNotContain(kq.Loi, m => m.Ma == "TN-06");
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau2_thep_2nhip_2x30x120.json")]
        [InlineData("mau3_btct_18x54_van_phong.json")]
        public void BaMau_CoKetQuaChoMoiNhomChinh_MoiMucCoViTriVaCanCu(string tep)
        {
            var (m, kq) = RaSoat(DocMau(tep));
            Assert.Contains(kq.Muc, x => x.Ma == "TN-01");
            Assert.Contains(kq.Muc, x => x.Ma == "TN-06" && x.DoiTuong.StartsWith("Gian xưởng"));
            if (m.KienTruc.CauThang.Count > 0) Assert.Contains(kq.Muc, x => x.Ma == "TH-02");
            if (m.CongTrinh.CauTruc.Count > 0) Assert.Contains(kq.Muc, x => x.Ma == "CT-01");
            foreach (var x in kq.Muc)
            {
                Assert.False(string.IsNullOrWhiteSpace(x.ViTri), $"{x.Ma} {x.DoiTuong} thiếu vị trí");
                Assert.False(string.IsNullOrWhiteSpace(x.Tang), $"{x.Ma} {x.DoiTuong} thiếu tầng");
                Assert.False(string.IsNullOrWhiteSpace(x.CanCu), x.Ma);
                if (x.KetLuan == KetLuan.KhongDat) Assert.False(string.IsNullOrWhiteSpace(x.DeXuat), $"{x.Ma} thiếu đề xuất");
            }
        }

        [Fact]
        public void Mau3_TangHaiVanPhongMotThang_CanhBaoSoLoiRa()
        {
            // Ép một ô thang (khoiVanPhong.soThang = 1): tầng 2 chỉ một lối ra → TN-09.
            var ct1 = DocMau("mau3_btct_18x54_van_phong.json");
            ct1.KhoiVanPhong!.SoThang = 1;
            var (_, kq) = RaSoat(ct1);
            var cb = Assert.Single(kq.CanhBao);
            Assert.Equal("TN-09", cb.Ma);
            Assert.Equal("Tầng 2", cb.Tang);
            Assert.Contains(kq.Luoi, l => l.Tang == 2);
        }

        [Fact]
        public void Mau3_MacDinh_TuThemThangThuHai_HetCanhBaoLoiRa()
        {
            // 216 m², 36 người > ngưỡng một lối ra: phần mềm tự đặt ô thang thứ hai ở đầu hành lang phía lối vào.
            var (m, kq) = RaSoat(DocMau("mau3_btct_18x54_van_phong.json"));
            Assert.Equal(2, m.KienTruc.OThang.Count);
            Assert.Equal(2, m.KienTruc.CauThang.Where(c => c.TrongVanPhong).Select(c => c.Ma).Distinct().Count());
            Assert.DoesNotContain(kq.CanhBao, x => x.Ma is "TN-09" or "TN-10");
            Assert.Contains(kq.Muc, x => x.Ma == "TN-09" && x.KetLuan == KetLuan.Dat && x.GiaTri == "2");
            // Hai ô thang không chồng phòng nào.
            foreach (var o in m.KienTruc.OThang)
                Assert.DoesNotContain(m.KienTruc.Phong, p => p.Tang == 2 && Math.Min(p.X1, o.X1) - Math.Max(p.X0, o.X0) > 1 && Math.Min(p.Y1, o.Y1) - Math.Max(p.Y0, o.Y0) > 1);
        }

        [Fact]
        public void Mau3_NhapSoNguoiItVaDienTichNho_MotLoiRaDuocChapNhan()
        {
            var ct = DocMau("mau3_btct_18x54_van_phong.json");
            ct.RaSoat = new RaSoatKhaiBao { SoNguoiVanPhongMoiTang = 12 };
            var (_, kq) = RaSoat(ct);
            Assert.DoesNotContain(kq.CanhBao, m => m.Ma == "TN-09");
            Assert.Contains(kq.ThongSo, t => t.GiaTri == "12" && t.Nguon.Contains("nhập"));
        }

        // ───────────── Cửa thoát nạn ─────────────

        [Fact]
        public void CuaThoatHiemHepVaMoVaoTrong_BaoLoiTungCua()
        {
            var ct = DocMau("mau2_thep_2nhip_2x30x120.json");
            ct.KienTruc!.Cua.Add(new CuaKhaiBaoKt { Ma = "CX", Loai = LoaiCua.CuaThoatHiem, Rong = 700, Cao = 1800, Truc = "1", TuTruc = "B", KhoangCach = 12000, HuongMo = HuongMoCua.VaoTrong });
            ct.KienTruc.TuDongBoTriCua = true;
            var (_, kq) = RaSoat(ct);
            Assert.Contains(kq.Loi, m => m.Ma == "TN-03" && m.DoiTuong == "Cửa CX" && m.GiaTri == "700 mm");
            Assert.Contains(kq.Loi, m => m.Ma == "TN-04" && m.DoiTuong == "Cửa CX");
            var l5 = Assert.Single(kq.Loi, m => m.Ma == "TN-05");
            Assert.Contains("trục 1", l5.ViTri);
            Assert.Contains("huongMo", l5.DeXuat);
        }

        [Fact]
        public void KhongCoCuaThoatHiem_LoiSoLoiRa()
        {
            var ct = TroGiup.XuongThep();
            ct.KienTruc = new KienTruc
            {
                TuDongBoTriCua = false,
                Cua = { new CuaKhaiBaoKt { Loai = LoaiCua.CuaCuon, Rong = 4000, Cao = 4000, Truc = "1", TuTruc = "A" } },
            };
            var (_, kq) = RaSoat(ct);
            Assert.Contains(kq.Loi, m => m.Ma == "TN-01" && m.GiaTri == "0");
        }

        [Fact]
        public void Sprinkler_GiamYeuCauPhanTanXuongMotPhanBa()
        {
            var ct = DocMau("mau1_thep_1nhip_24x72.json");
            ct.RaSoat = new RaSoatKhaiBao { CoSprinkler = true };
            var (_, kq) = RaSoat(ct);
            Assert.Contains("1/3", kq.Muc.First(m => m.Ma == "TN-02").GioiHan);
        }

        // ───────────── Khoảng cách thoát nạn ─────────────

        [Fact]
        public void LuoiThoatNan_NhinThayLoiRa_SaiKhacKhoangCachThangDuoi4PhanTram()
        {
            var (m, kq) = RaSoat(DocMau("mau2_thep_2nhip_2x30x120.json"));
            var l = kq.Luoi.Single(x => x.Tang == 1);
            var loiRa = m.KienTruc.Cua.Where(c => c.Tang == 1 && c.Loai == LoaiCua.CuaThoatHiem).ToList();
            int kiem = 0;
            for (int j = 4; j < l.Ny - 4; j += 37)
                for (int i = 4; i < l.Nx - 4; i += 53)
                {
                    double d = l[i, j];
                    if (double.IsNaN(d) || double.IsInfinity(d)) continue;
                    var p = l.Tam(i, j);
                    // Khoảng cách thẳng tới đoạn lỗ cửa gần nhất (nhà trống, không vách: đường đi = đường thẳng).
                    double thang = loiRa.Min(c =>
                    {
                        double s = Math.Max(-c.Rong / 2, Math.Min(c.Rong / 2, (p - c.Tam).Nhan(c.Huong)));
                        return (p - (c.Tam + c.Huong * s)).DoDai / 1000;
                    });
                    Assert.InRange(d, thang - 0.6, thang * 1.04 + 0.6);
                    kiem++;
                }
            Assert.True(kiem > 10);
        }

        [Fact]
        public void BangF5KhongCoDong_ChuaKiemTra_KhongBaoDat()
        {
            var ct = DocMau("mau2_thep_2nhip_2x30x120.json");
            ct.RaSoat = new RaSoatKhaiBao { BacChiuLua = "V", CapNguyHiemKetCau = "S0" };
            var (_, kq) = RaSoat(ct);
            var x = kq.Muc.Single(m => m.Ma == "TN-06" && m.DoiTuong.StartsWith("Gian xưởng"));
            Assert.Equal(KetLuan.ChuaKiemTra, x.KetLuan);
        }

        // ───────────── Cầu thang, lan can ─────────────

        [Fact]
        public void ThangBacCaoLanCanThap_BaoLoiTH02VaLC01()
        {
            var ct = DocMau("mau1_thep_1nhip_24x72.json");
            var t = ct.KienTruc!.CauThang[0];
            t.SoBac = 12; // 3000 / 12 = 250 > 220
            t.LanCan = new LanCanKhaiBao { Cao = 900 };
            var (_, kq) = RaSoat(ct);
            Assert.Contains(kq.Loi, m => m.Ma == "TH-02" && m.DoiTuong == "Thang T1" && m.GiaTri.StartsWith("250"));
            Assert.Contains(kq.Loi, m => m.Ma == "LC-01" && m.DuongDan.EndsWith(".lanCan.cao"));
            Assert.Contains(kq.Loi, m => m.Ma == "TH-04"); // atan(250/b) > 45°
        }

        [Fact]
        public void ThangDocDung_KhongApTH03_DocToiDa63Do()
        {
            var (_, kq) = RaSoat(DocMau("mau2_thep_2nhip_2x30x120.json"));
            Assert.DoesNotContain(kq.Muc, m => m.Ma == "TH-03" && m.DoiTuong == "Thang T2");
            var doc = kq.Muc.Single(m => m.Ma == "TH-04" && m.DoiTuong == "Thang T2");
            Assert.Equal(KetLuan.Dat, doc.KetLuan);
            Assert.Contains("63,5", doc.GioiHan);
        }

        // ───────────── Cầu trục ─────────────

        [Fact]
        public void CauTrucRayCao_LoiTinhKhongDung()
        {
            var ct = DocMau("mau1_thep_1nhip_24x72.json");
            ct.CauTruc[0].CaoDoDinhRay = 6200;
            var (_, kq) = RaSoat(ct);
            var l = Assert.Single(kq.Loi, m => m.Ma == "CT-01");
            Assert.Contains("nhịp A–B", l.ViTri);
            Assert.Equal("cauTruc[0].caoDoDinhRay", l.DuongDan);
        }

        [Fact]
        public void KheHoCauTrucTrongCore_KhopThongBaoMoc3()
        {
            var (m, _) = RaSoat(DocMau("mau2_thep_2nhip_2x30x120.json"));
            Assert.Equal(2, m.KienTruc.Mai.KheHoCauTruc.Count);
            var kh = m.KienTruc.Mai.KheHoCauTruc[0];
            Assert.Equal(544, kh.KheHoDung, 0);
            Assert.Equal(170, Math.Min(kh.KheHoNgangTrai, kh.KheHoNgangPhai), 0);
        }

        // ───────────── Bỏ qua, báo cáo, bản vẽ ─────────────

        [Fact]
        public void BoQuaQuyTac_TheoKhaiBaoVaCauHinh()
        {
            var ct = DocMau("mau1_thep_1nhip_24x72.json");
            ct.RaSoat = new RaSoatKhaiBao { BoQua = { new BoQuaQuyTac { Ma = "TN-06", LyDo = "Đã có giải pháp riêng" } } };
            var q = QuyTacRaSoat.MacDinh();
            q.Tim("CT-04")!.Bat = false;
            var (_, kq) = RaSoat(ct, q);
            Assert.DoesNotContain(kq.Muc, m => m.Ma is "TN-06" or "CT-04");
            Assert.Contains(kq.BoQua, b => b.Ma == "TN-06" && b.LyDo == "Đã có giải pháp riêng");
            Assert.Contains(kq.BoQua, b => b.Ma == "CT-04");
        }

        [Fact]
        public void BaoCao_MarkdownCsvTaiLieu_CoDieuKhoanVaMucDo()
        {
            var (_, kq) = RaSoat(DocMau("mau1_thep_1nhip_24x72.json"));
            var md = BaoCaoRaSoat.Markdown(kq, "12/12/2026");
            Assert.Contains("## Lỗi (1)", md);
            Assert.Contains("QCVN 06:2022/BXD, 3.2.9", md);
            Assert.Contains("CẦN ĐỐI CHIẾU", md);
            var csv = BaoCaoRaSoat.Csv(kq);
            Assert.Equal(kq.Muc.Count + 1, csv.Split('\n').Count(s => s.Length > 0));
            var tl = BaoCaoRaSoat.TaoTaiLieu(kq, "12/12/2026");
            Assert.Contains(tl.Khoi, k => k.Loai == Core.ThuyetMinh.LoaiKhoi.Bang && k.HangNoi.Count == 1);
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json", 1)]
        [InlineData("mau3_btct_18x54_van_phong.json", 2)]
        public void BanVeRaSoat_QuaTuKiemTra_CoDanhDauLoi(string tep, int soTo)
        {
            var (m, kq) = RaSoat(DocMau(tep));
            var chuan = ChuanBanVe.MacDinh();
            var bo = BanVeRaSoat.Ve(m, kq, chuan, "12/12/2026");
            Assert.Equal(soTo, bo.Count);
            foreach (var (_, to) in bo)
            {
                Assert.Empty(KiemTraBanVe.KiemTra(to, chuan));
                Assert.StartsWith(BanVeRaSoat.TenBanVe, to.Ten);
                Assert.Contains(to.ThucThe, t => t.Lop == "RS-DANG-KC");
            }
            if (kq.Loi.Any(x => x.Diem != null)) Assert.Contains(bo[0].To.ThucThe, t => t.Lop == "RS-LOI");
        }
    }
}
