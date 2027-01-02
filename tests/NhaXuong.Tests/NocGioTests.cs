using System;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.SketchUp;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Nóc gió theo bản vẽ mẫu "KC NHA XUONG – khung K3": mái dốc 15 %, trụ chữ I, mái nóc cao hơn mái chính 1330.</summary>
    public class NocGioTests
    {
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.MoHinh != null, string.Join("; ", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }

        private static CongTrinh Mau(double doc = 15) => DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 48000, DoDocMai = doc }).CongTrinh;

        [Fact]
        public void Mau_mac_dinh_co_noc_gio()
        {
            Assert.All(ThuVienMau.MacDinh().Mau.Where(m => m.ThongSo.NhaVanPhong != true), m => Assert.True(DungTuThongSo.Dung(m.ThongSo).CongTrinh.KhoiNha.CuaTroi, m.Ma));
            var m = Dung(new PhuongAnNhap().CongTrinh);
            Assert.Equal(LoaiThongGioMai.NocGio, Assert.Single(m.KienTruc.Mai.CuaTroi).Loai);
            Assert.DoesNotContain(m.KienTruc.Cua, c => c.Loai == LoaiCua.CuaTroi); // không có lá chớp để thống kê
        }

        [Fact]
        public void Tat_noc_gio_thi_mai_lien_ke_ca_khi_da_khai_chi_tiet()
        {
            var ct = Mau();
            ct.KienTruc!.Mai = new MaiKhaiBaoKt { CuaTroi = new CuaTroiKhaiBao { Rong = 3000 } };
            KichThuocCoBan.DatNocGio(ct, false);
            Assert.False(KichThuocCoBan.CoNocGio(ct));
            Assert.Empty(Dung(ct).KienTruc.Mai.CuaTroi);
            KichThuocCoBan.DatNocGio(ct, true);
            Assert.Single(Dung(ct).KienTruc.Mai.CuaTroi);
        }

        [Theory]
        [InlineData("xưởng 24x60m có nóc gió", true)]
        [InlineData("xưởng 24x60m không có nóc gió", false)]
        [InlineData("xưởng 24x60m không nóc gió", false)]
        public void Doc_mo_ta(string cau, bool co) => Assert.Equal(co, DocMoTa.Doc(cau).ThongSo.CuaTroi);

        [Fact]
        public void Kich_thuoc_khop_ban_mau()
        {
            var mai = Dung(Mau()).KienTruc.Mai; var c = Assert.Single(mai.CuaTroi);
            var g = HinhNocGio.Dung(c, mai).Where(x => x.Ben > 0).GroupBy(x => x.Phan).ToDictionary(x => x.Key, x => x.First());
            double Dai((double Y, double Z) a, (double Y, double Z) b) => Math.Sqrt(Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));
            // Số đo trên bản mẫu: trụ 1143, đoạn treo 600, đầu kèo nóc cách tim 1846, tim chân trụ cách tim 831.
            var tru = g[PhanNocGio.Tru].Bien;
            Assert.InRange(Dai(tru[0], tru[1]), 1123, 1163);
            Assert.InRange(Dai(g[PhanNocGio.DiemTreo].Bien[0], g[PhanNocGio.DiemTreo].Bien[1]), 590, 610);
            Assert.Equal(1846, g[PhanNocGio.KeoNoc].Bien[1].Y - c.YTim, 0);
            Assert.InRange(HinhNocGio.TimTru(c), 820, 840);
            Assert.Equal(1330, g[PhanNocGio.KeoNoc].Bien[0].Z - mai.Zt(c.YTim), 3);
        }

        [Theory]
        [InlineData(8, null, null)]
        [InlineData(15, null, null)]
        [InlineData(20, 1200.0, 900.0)]
        [InlineData(10, 4000.0, 2000.0)]
        public void Diem_so_le_chan_mua_ma_van_ho(double doc, double? rong, double? cao)
        {
            var ct = Mau(doc);
            ct.KienTruc!.Mai = new MaiKhaiBaoKt { CuaTroi = new CuaTroiKhaiBao { Rong = rong, Cao = cao } };
            var mai = Dung(ct).KienTruc.Mai; var c = Assert.Single(mai.CuaTroi);
            var g = HinhNocGio.Dung(c, mai).Where(x => x.Ben > 0).ToList();
            var diem = g.Single(x => x.Phan == PhanNocGio.TonDiem).Bien; var chan = g.Single(x => x.Phan == PhanNocGio.TonChan).Bien;
            double dDiem = diem.Min(p => p.Y), dChan = chan.Max(p => p.Y);
            Assert.True(diem.Min(p => p.Z) < chan.Max(p => p.Z), "chân diềm treo phải thấp hơn đỉnh tôn chân");
            Assert.True(diem.Min(p => p.Z) - mai.Zs(dDiem) > 100, "phải còn khe dưới diềm treo");
            Assert.True(dDiem - dChan > 200, "phải còn khe giữa hai lớp tôn");
            Assert.True(c.ZDinh - mai.DoDoc / 100 * c.Rong / 2 - chan.Max(p => p.Z) > 200, "phải còn khe trên tôn chân");
        }

        [Fact]
        public void Noc_gio_qua_nho_thi_bao_loi()
        {
            var ct = Mau();
            ct.KienTruc!.Mai = new MaiKhaiBaoKt { CuaTroi = new CuaTroiKhaiBao { Cao = 500 } };
            Assert.Contains(DungMoHinh.Dung(ct).ThongBao, t => t.ToString()!.Contains("Nóc gió cao"));
        }

        [Fact]
        public void SketchUp_co_khung_moi_truc_va_khong_con_cua_troi_la_chop()
        {
            var ct = Mau();
            var m = Dung(ct);
            string Ten(CanhSketchUp c) => string.Join("|", c.BanSao.Select(b => b.Ten));
            var co = DungCanh.Dung(m);
            Assert.Equal(m.KetCau.NocGio[0].X.Count, co.BanSao.Count(b => b.Ten == "Khung nóc gió"));
            Assert.Contains("Tôn nóc gió", Ten(co));
            KichThuocCoBan.DatNocGio(ct, false);
            Assert.DoesNotContain("nóc gió", Ten(DungCanh.Dung(Dung(ct))));
        }

        private static System.Collections.Generic.IEnumerable<NhaXuong.Core.KetCau.DongThepHinh> ds0(NhaXuong.Core.KetCau.MoHinhKetCau kc) => kc.ThongKeThepHinh.Where(d => d.Nhom == "Nóc gió");

        [Fact]
        public void Noc_gio_cach_dau_hoi_1500_va_chinh_duoc()
        {
            var ct = Mau(); var m = Dung(ct); double L = m.LuoiTruc.ChieuDai; var c = m.KienTruc.Mai.CuaTroi[0]; var n = m.KetCau.NocGio[0];
            Assert.Equal(1500, c.X0, 3); Assert.Equal(L - 1500, c.X1, 3);
            // Khung đầu nằm trong nóc gió, đứng đúng trên hai dầm phụ gác lên hai kèo
            Assert.Equal(new[] { 1650, L - 1650 }, n.XDau);
            Assert.All(n.DamPhu, d => { Assert.Contains(m.KetCau.KhungNgang, k => Math.Abs(k.X - d.X0) < 1); Assert.Contains(m.KetCau.KhungNgang, k => Math.Abs(k.X - d.X1) < 1); });
            Assert.All(n.XDau, x => Assert.Equal(2, n.DamPhu.Count(d => d.X0 < x && d.X1 > x)));
            Assert.DoesNotContain(n.Giang, g => n.XDau.Contains(g.X0) || n.XDau.Contains(g.X1));

            ct.KienTruc.Mai.CuaTroi = new CuaTroiKhaiBao { CachDauHoi = 2500 };
            Assert.Equal(2500, Dung(ct).KienTruc.Mai.CuaTroi[0].X0, 3);
            // Đưa về 0: chạy sát đầu hồi, khung nào cũng đứng trên kèo
            ct.KienTruc.Mai.CuaTroi!.CachDauHoi = 0;
            m = Dung(ct); Assert.Equal(0, m.KienTruc.Mai.CuaTroi[0].X0, 3); Assert.Empty(m.KetCau.NocGio[0].DamPhu);
            // Khai trục thì theo trục, không lùi thêm
            ct.KienTruc.Mai.CuaTroi!.CachDauHoi = null; ct.KienTruc.Mai.CuaTroi!.TuTruc = m.LuoiTruc.TrucNgang[1].Ten;
            m = Dung(ct); Assert.Equal(m.LuoiTruc.TrucNgang[1].ToaDo, m.KienTruc.Mai.CuaTroi[0].X0, 3); Assert.Single(m.KetCau.NocGio[0].XDau);
        }

        [Fact]
        public void Thong_ke_thep_noc_gio_theo_so_khung_va_mat_khi_tat()
        {
            var ct = Mau();
            var kc = Dung(ct).KetCau; var n = Assert.Single(kc.NocGio);
            // Khung hồi không còn đỡ nóc gió, thay bằng khung đầu trên dầm phụ
            Assert.Equal(kc.KhungNgang.Count, n.X.Count); Assert.Equal(2, n.XDau.Count);
            Assert.Equal(4, ds0(kc).Single(d => d.CauKien.StartsWith("Dầm phụ")).SoLuong);
            var ds = kc.ThongKeThepHinh.Where(d => d.Nhom == "Nóc gió").ToList();
            Assert.Equal(2 * n.X.Count, ds.Single(d => d.CauKien == "Trụ nóc gió").SoLuong);
            Assert.InRange(ds.Single(d => d.CauKien == "Trụ nóc gió").DaiMotCk, 1133, 1153); // bản mẫu 1143
            Assert.Equal(4 * n.Dai, ds.Single(d => d.CauKien.StartsWith("Xà gồ đỡ tôn")).DaiMotCk, 1);
            Assert.Equal(8 * n.X.Count, ds.Where(d => d.CauKien.StartsWith("Bu lông chân trụ")).Sum(d => d.SoLuong));
            Assert.Equal(n.Giang.Count, ds.Single(d => d.CauKien == "Giằng dọc nóc gió").SoLuong);
            // Bảng bu lông toàn công trình cùng số với bảng thép hình.
            Assert.Equal(ds.Where(d => d.CauKien.StartsWith("Bu lông")).Sum(d => d.SoLuong),
                new NhaXuong.Drawing.BanVe.KetCau.HinhHocKhungKc(Dung(ct)).ThongKeBuLong().Where(d => d.HangMuc.StartsWith("Nóc gió")).Sum(d => d.SoLuong));
            KichThuocCoBan.DatNocGio(ct, false);
            Assert.DoesNotContain(Dung(ct).KetCau.ThongKeThepHinh, d => d.Nhom == "Nóc gió");
        }

        [Fact]
        public void Khoang_giang_o_hai_dau_va_cach_nhau_khong_qua_48_m()
        {
            double[] X(int n) => Enumerable.Range(0, n).Select(i => i * 6000.0).ToArray();
            Assert.Equal(new[] { 0, 7 }, NhaXuong.Core.KetCau.NocGioKc.KhoangGiang(X(9)));
            Assert.Equal(new[] { 0, 6, 11 }, NhaXuong.Core.KetCau.NocGioKc.KhoangGiang(X(13)));
            Assert.Equal(new[] { 0 }, NhaXuong.Core.KetCau.NocGioKc.KhoangGiang(X(2)));
            Assert.Empty(NhaXuong.Core.KetCau.NocGioKc.KhoangGiang(X(1)));
            // Bỏ khoang hẹp giữa hai khung ở khe nhiệt
            Assert.DoesNotContain(1, NhaXuong.Core.KetCau.NocGioKc.KhoangGiang(new double[] { 0, 6000, 7000, 13000 }));
            // Thanh giằng nằm trong mặt phẳng trụ, nối đúng hai khung
            var n = Dung(Mau()).KetCau.NocGio[0];
            Assert.Equal(4 * n.SoKhoangGiang, n.Giang.Count);
            Assert.All(n.Giang, g => { Assert.Contains(g.X0, n.X); Assert.Contains(g.X1, n.X); Assert.InRange(Math.Abs((g.Y0 + g.Y1) / 2 - n.ViTri.YTim), 850, 1000); });
        }

        [Fact]
        public void Tim_thanh_nam_giua_hinh_ve()
        {
            var mai = Dung(Mau()).KienTruc.Mai; var c = Assert.Single(mai.CuaTroi);
            double sin = mai.DoDoc / 100 * mai.CosAlpha, cos = mai.CosAlpha;
            foreach (var t in HinhNocGio.TrucThanh(c, mai))
            {
                double dy = Math.Abs(t.HuongCao.Y), dz = Math.Abs(t.HuongCao.Z);
                Assert.Equal(1, dy * dy + dz * dz, 6);
                // Trụ, đoạn treo, xà gồ C nằm: chiều cao tiết diện theo dốc mái; kèo nóc, xà gồ mái: vuông góc mái.
                bool theoDoc = t.Phan is PhanNocGio.Tru or PhanNocGio.DiemTreo or PhanNocGio.XaGoDo;
                Assert.Equal(theoDoc ? cos : sin, dy, 6);
                if (t.Phan != PhanNocGio.KeoNoc && t.Dai > 1) Assert.Equal(0, (t.Cuoi.Y - t.Dau.Y) * t.HuongCao.Y + (t.Cuoi.Z - t.Dau.Z) * t.HuongCao.Z, 3);
            }
        }

        [Theory]
        [InlineData(LoaiKhung.ThepTienChe)]
        [InlineData(LoaiKhung.Btct)]
        public void To_chi_tiet_noc_gio_du_lien_ket_va_khong_chong_chu(LoaiKhung khung)
        {
            var ct = Mau(); ct.KhoiNha.LoaiKhung = khung;
            var m = Dung(ct); var chuan = NhaXuong.Drawing.CauHinh.ChuanBanVe.MacDinh();
            NhaXuong.Drawing.BanVe.KetCau.BoBanVeKetCau.MucTo? To(MoHinhDaDung q) => NhaXuong.Drawing.BanVe.KetCau.BoBanVeKetCau.Lap(q, chuan, new NhaXuong.Drawing.BanVe.TuyChonMatBang { Ngay = "01/01/2027" }).SingleOrDefault(d => d.Duoi == "KC-CT-NOC-GIO");
            var to = To(m)!.Tao();
            Assert.Empty(to.GhiChuBoCuc);
            Assert.Empty(NhaXuong.Drawing.BoCuc.KiemTraBanVe.KiemTra(to, chuan));
            var chu = to.ThucThe.OfType<NhaXuong.Drawing.TrungGian.Chu>().Select(x => x.NoiDung).ToList();
            foreach (var so in new[] { 9, 10, 11, 12, 13, 14 }) Assert.Contains(chu, x => x.StartsWith($"CHI TIẾT {so} –"));
            foreach (var b in m.KetCau.NocGio[0].BanThep.Where(b => b.Khung != NhaXuong.Core.KetCau.KhungNocGio.KhungDau)) Assert.Contains(b.QuyCach, chu);
            KichThuocCoBan.DatNocGio(ct, false);
            Assert.Null(To(Dung(ct)));
        }

        [Fact]
        public void Mo_hinh_3D_co_noc_gio_va_mai_chinh_ho_hong()
        {
            var ct = Mau(); var m = Dung(ct); var m3 = DungMoHinh3D.Dung(m); var c = m.KienTruc.Mai.CuaTroi[0];
            Assert.Equal(6 * m.KetCau.NocGio[0].X.Count, m3.TheoNhom(NhomPhanTu.KhungNocGio).Count());
            Assert.Equal(8, m3.TheoNhom(NhomPhanTu.XaGoNocGio).Count());
            Assert.Equal(2, m3.Loai<MatMai3D>().Count(x => x.Nhom == NhomPhanTu.TonNocGio));
            var mai = m3.Loai<MatMai3D>().Where(x => x.Nhom == NhomPhanTu.MaiTon).ToList();
            double tong = mai.Sum(x => (x.X1 - x.X0) * (x.Y1 - x.Y0)), dac = mai.Sum(x => x.PhanDac().Sum(q => (q.X1 - q.X0) * (q.Y1 - q.Y0)));
            Assert.Equal(c.Rong * (c.X1 - c.X0), tong - dac, 0);
            foreach (var q in mai.SelectMany(x => x.PhanDac())) Assert.False(q.Y0 < c.YTim - 1 && q.Y1 > c.YTim - c.Rong / 2 + 1 && q.X0 < c.X1 - 1 && q.X1 > c.X0 + 1, "tôn mái chính che họng");
            Assert.Equal(m.KetCau.NocGio[0].Giang.Count, m3.TheoNhom(NhomPhanTu.GiangMai).Count(p => p.Ma.StartsWith("NOCGIO/")));
            // Trụ đặt đúng chỗ mặt cắt vẽ.
            var tru = m3.Loai<Thanh3D>().First(t => t.Ma.EndsWith("/TRUb"));
            Assert.Equal(HinhNocGio.TimTru(c), tru.Dau.Y - c.YTim, 0.02 * HinhNocGio.TimTru(c));
            var ifc = NhaXuong.Ifc.GhiIfc.Ghi(m3, "a.ifc");
            Assert.All(m3.PhanTu.Where(p => p.Ma.StartsWith("NOCGIO/")), p => Assert.True(ifc.GlobalId.ContainsKey(p.Ma), p.Ma));
            KichThuocCoBan.DatNocGio(ct, false);
            Assert.DoesNotContain(DungMoHinh3D.Dung(Dung(ct)).PhanTu, p => p.Ma.StartsWith("NOCGIO/"));
        }
    }
}
