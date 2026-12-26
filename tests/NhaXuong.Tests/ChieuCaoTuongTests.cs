using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Chiều cao tường theo loại: ô chung, ô riêng, tự tính tới đáy sàn / tới mái, và chiều cao đó đi vào mô hình 3D (IFC).</summary>
    public class ChieuCaoTuongTests
    {
        private static CongTrinh Mau(string tep) => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;

        private static (MoHinhDaDung M, List<Tuong3D> Tuong, DanhSachThongBao Tb) Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return (kq.MoHinh!, DungMoHinh3D.Dung(kq.MoHinh!).Loai<Tuong3D>().ToList(), kq.ThongBao);
        }

        private static CongTrinh Xuong(Action<KienTruc> sua)
        {
            var ct = TroGiup.XuongThep(24000, 6, 6000);
            sua(ct.KienTruc ??= new KienTruc());
            return ct;
        }

        private static VachNganKhaiBao Vach(double x, double y0, double y1, LoaiVach loai = LoaiVach.VachNgan, double? cao = null, int tang = 1) => new()
        { Dau = new ToaDoKhaiBao { X = x, Y = y0 }, Cuoi = new ToaDoKhaiBao { X = x, Y = y1 }, Loai = loai, Cao = cao, Tang = tang };

        [Fact]
        public void TuongBao_LayOChung_MatKhaiRiengGiuSoRieng()
        {
            var ct = Xuong(k =>
            {
                k.ChieuCaoTuong.TuongBao = 2400;
                k.TuongBao.Add(new TuongBaoKhaiBao { Truc = "A", PhanXay = new TuongXayKhaiBao { Cao = 1200 } });
            });
            var (m, t3, _) = Dung(ct);
            foreach (var w in m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe))
            {
                double can = w.Truc == "A" ? 1200 : 2400;
                Assert.Equal(can, w.CaoXay);
                Assert.Equal(can, t3.Single(t => t.Ma == $"TUONG/{w.Ma}/XAY").ZDinhMax);
                Assert.Equal(can, t3.Single(t => t.Ma == $"TUONG/{w.Ma}/TAM").ZChan);
            }
            Assert.Contains(m.KienTruc.Mai.CaoDo, c => c.Ten == TenCaoDo.DinhTuongXay && c.CaoDo == 2400);
        }

        [Fact]
        public void TuongBao_0_KhongXay()
        {
            var (_, t3, _) = Dung(Xuong(k => k.ChieuCaoTuong.TuongBao = 0));
            Assert.DoesNotContain(t3, t => t.Nhom == NhomPhanTu.TuongXay);
        }

        [Fact]
        public void TuongHoi_XayQuaMepMai_CatTheoDocMai_TamChiConDuoiNoc()
        {
            var ct = Xuong(_ => { });
            double cao = ct.KhoiNha.CaoDoDinhCot + 600;
            ct.KienTruc!.ChieuCaoTuong.TuongBao = cao;
            var (m, t3, _) = Dung(ct);
            var mai = m.KienTruc.Mai;
            foreach (var t in t3.Where(t => t.BenNgoai))
                foreach (var (s, z) in t.Dinh)
                    Assert.True(z <= mai.Zs(t.Dau.Y + t.Huong.Y * s) + 1, $"{t.Ma}: đỉnh {z} vượt mái");
            var xay = t3.Single(t => t.Ma.StartsWith("TUONG/TB-1-") && t.Ma.EndsWith("/XAY"));
            Assert.Equal(cao, xay.ZDinhMax, 0);
            Assert.True(xay.ZDinhMin < cao - 100);
            var tam = t3.Single(t => t.MaGoc == xay.MaGoc && t.Nhom == NhomPhanTu.TuongTam);
            Assert.True(tam.ChieuDai > 1000 && tam.ChieuDai < xay.ChieuDai - 1000);
            Assert.Equal(cao, tam.ZChan);
            // Lỗ cửa trên phần tấm nằm trọn trong phần tấm.
            Assert.All(t3.SelectMany(t => t.Lo.Select(l => (t, l))), x => Assert.True(x.l.S1 > 0 && x.l.S0 < x.t.ChieuDai));
            Assert.All(m.KienTruc.Cua.Where(c => c.Loai == LoaiCua.CuaSo), c => Assert.True(c.CaoDoBau + c.Cao <= ct.KhoiNha.CaoDoDinhCot));
            // Mặt dọc xây kín tới mái: không còn tấm.
            Assert.DoesNotContain(t3, t => t.Truc == "A" && t.Nhom == NhomPhanTu.TuongTam);
        }

        [Fact]
        public void TuongTrongNha_TheoLoai_OChung_ORieng()
        {
            var ct = Xuong(k =>
            {
                k.VachNgan.Add(Vach(9000, 2000, 10000));
                k.VachNgan.Add(Vach(12000, 2000, 10000, LoaiVach.TuongThap));
                k.VachNgan.Add(Vach(15000, 2000, 10000, LoaiVach.LanCan));
                k.VachNgan.Add(Vach(20000, 2000, 10000, cao: 4200));
                k.VachNgan.Add(Vach(27000, 0, 24000, LoaiVach.ThuHoi));
            });
            var (m, t3, _) = Dung(ct);
            double[] Cao() => Enumerable.Range(1, 4).Select(i => t3.Single(t => t.MaGoc == $"VN-{i}")).Select(t => t.ZDinhMax - t.ZChan).ToArray();
            Assert.Equal(new double[] { 3000, 1000, 1100, 4200 }, Cao());
            var thuHoi = t3.Single(t => t.MaGoc == "VN-5");
            var mai = m.KienTruc.Mai;
            Assert.True(thuHoi.ZDinhMax > thuHoi.ZDinhMin + 1000);
            Assert.All(thuHoi.Dinh, p => Assert.InRange(mai.Zs(thuHoi.Dau.Y + thuHoi.Huong.Y * p.S) - p.Z, 0, 200));
            Assert.Contains("Tường thu hồi", thuHoi.Ten);

            ct.KienTruc!.ChieuCaoTuong = new ChieuCaoTuongKhaiBao { VachNgan = 3500, TuongThap = 800, LanCan = 1200 };
            (_, t3, _) = Dung(ct);
            Assert.Equal(new double[] { 3500, 800, 1200, 4200 }, Cao());
        }

        [Fact]
        public void XuongNhieuTang_VachToiDaySan_DungTang()
        {
            var ct = Mau("mau4_thep_3tang_70x180.json");
            var nt = ct.KhoiNha.NhieuTang!;
            ct.KienTruc ??= new KienTruc();
            for (int t = 1; t <= 3; t++) ct.KienTruc.VachNgan.Add(Vach(30000, 20000, 28000, tang: t));
            var (m, t3, _) = Dung(ct);
            double day = m.KienTruc.NhieuTang!.DaySan;
            for (int t = 1; t <= 3; t++)
            {
                var v = t3.Single(x => x.MaGoc == $"VN-{t}");
                Assert.Equal(nt.CaoDoSan(t), v.ZChan);
                Assert.Equal(t < 3 ? nt.CaoDoSan(t + 1) - day : nt.CaoDoSan(3) + 3000, v.ZDinhMax);
            }
        }

        [Fact]
        public void BuongThang_MacDinhSuotTang_NhapSoThiTheoSo()
        {
            var ct = Mau("mau5_btct_2tang_78x33.json");
            var (_, t3, _) = Dung(ct);
            Assert.All(t3.Where(t => t.MaGoc.StartsWith("VT-")), t => Assert.True(t.ZDinhMax > ct.KhoiNha.NhieuTang!.CaoDoSan(2) + 3000));
            (ct.KienTruc ??= new KienTruc()).ChieuCaoTuong.BuongThang = 9000;
            (_, t3, _) = Dung(ct);
            var vt = t3.Where(t => t.MaGoc.StartsWith("VT-")).ToList();
            Assert.NotEmpty(vt);
            Assert.All(vt, t => Assert.Equal(9000, t.ZDinhMax));
        }

        [Fact]
        public void VanPhongNgoaiXuong_TuongChanMai_VaTuongNganToiDaySan()
        {
            var ct = Mau("xuong_55x98_van_phong_ngoai.json");
            (ct.KienTruc ??= new KienTruc()).ChieuCaoTuong.ChanMaiVanPhong = 1200;
            var (m, t3, _) = Dung(ct);
            Assert.All(t3.Where(t => t.LoaiTuong == LoaiTuong.VanPhong), t => Assert.Equal(7200 + 1200, t.ZDinhMax));
            var vach = m.KienTruc.Tuong.Where(w => w.Ma.StartsWith("VP-T")).ToList();
            Assert.NotEmpty(vach);
            Assert.All(vach, w => Assert.Equal(3600 - 120, w.CaoXay));
            ct.KienTruc.ChieuCaoTuong.VanPhong = 2700;
            Assert.All(Dung(ct).M.KienTruc.Tuong.Where(w => w.Ma.StartsWith("VP-T")), w => Assert.Equal(2700, w.CaoXay));
        }

        [Fact]
        public void ChieuCaoSai_BaoDungO_CuaCaoHonVach_CanhBao()
        {
            var kq = DungMoHinh.Dung(Xuong(k => { k.ChieuCaoTuong.VachNgan = 0; k.ChieuCaoTuong.TuongBao = -1; }));
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.Loi && t.DuongDan == "kienTruc.chieuCaoTuong.vachNgan");
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.Loi && t.DuongDan == "kienTruc.chieuCaoTuong.tuongBao");

            var (_, _, tb) = Dung(Xuong(k =>
            {
                k.VachNgan.Add(new VachNganKhaiBao { Truc = "3", Cao = 2000 });
                k.Cua.Add(new CuaKhaiBaoKt { Loai = LoaiCua.CuaDi1Canh, Rong = 900, Cao = 2200, Truc = "3", TuTruc = "A", KhoangCach = 5000 });
            }));
            Assert.Contains(tb, t => t.MucDo == MucDo.CanhBao && t.NoiDung.Contains("cao hơn vách VN-1"));
        }

        [Fact]
        public void TepCu_KhongCoOMoi_VanDocDuoc_LuuDocLaiGiuNguyen()
        {
            var ct = JsonTuyChon.Doc<CongTrinh>("{\"schemaVersion\":\"1.5\",\"kienTruc\":{\"vachNgan\":[{\"truc\":\"3\",\"cao\":3600},{\"truc\":\"4\"}]}}");
            Assert.Equal(3600, ct.KienTruc!.VachNgan[0].Cao);
            Assert.Null(ct.KienTruc.VachNgan[1].Cao);
            Assert.Null(ct.KienTruc.ChieuCaoTuong.TuongBao);
            ct.KienTruc.ChieuCaoTuong.TuongBao = 1800; ct.KienTruc.VachNgan[1].Loai = LoaiVach.ThuHoi;
            var lai = JsonTuyChon.Doc<CongTrinh>(JsonTuyChon.Ghi(ct));
            Assert.Equal(1800, lai.KienTruc!.ChieuCaoTuong.TuongBao);
            Assert.Equal(LoaiVach.ThuHoi, lai.KienTruc.VachNgan[1].Loai);
        }

        [Fact]
        public void HopThoai_CoTrangTuong()
        {
            var trang = NhanTruong.MacDinh().Trang.Single(t => t.Ten == "Tường");
            Assert.Equal(new[] { "chieuCaoTuong", "tuongBao", "vachNgan" }, trang.Nhom.Single().ChiGom);
        }
    }
}
