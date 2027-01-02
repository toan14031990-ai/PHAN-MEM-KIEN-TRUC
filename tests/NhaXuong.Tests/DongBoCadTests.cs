using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.UngDung;
using NhaXuong.UngDung.DongBo;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Sửa tay bản vẽ đã xuất rồi nhập lại: phần mềm phải nhận đúng chỗ sửa và mọi hình vẽ lại đều theo.</summary>
    public class DongBoCadTests
    {
        private static CongTrinh Mau(string ten) => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, ten + ".json")).CongTrinh!;

        /// <summary>Bản vẽ xuất như phần mềm xuất, mỗi hình một chỗ trong tệp.</summary>
        private sealed class BanVeXuat
        {
            public DxfDocument Doc = null!;
            public List<(ToBanVe To, Diem Dich)> Cho = new();
            public MoHinhDaDung M = null!;
            public Diem Dich(string ten) => Cho.First(c => c.To.Ten.StartsWith(ten, StringComparison.Ordinal)).Dich;
            public string Luu() { var p = Path.Combine(Path.GetTempPath(), $"dongbo_{Guid.NewGuid():N}.dxf"); Doc.Save(p); return p; }

            public IEnumerable<Insert> Khoi(string hinh, string dau)
            {
                var c = Cho.First(x => x.To.Ten.StartsWith(hinh, StringComparison.Ordinal));
                double x0 = c.To.GocGiay.X + c.Dich.X, y0 = c.To.GocGiay.Y + c.Dich.Y, x1 = x0 + c.To.RongGiay * c.To.TyLe, y1 = y0 + c.To.CaoGiay * c.To.TyLe;
                return Doc.Entities.Inserts.Where(i => i.Block.Name.StartsWith(dau, StringComparison.Ordinal) && i.Position.X >= x0 && i.Position.X <= x1 && i.Position.Y >= y0 && i.Position.Y <= y1).ToList();
            }
        }

        private static BanVeXuat Xuat(CongTrinh ct, string kho = "A3")
        {
            var m = DungMoHinh.Dung(ct).MoHinh!; var chuan = ChuanBanVe.MacDinh();
            var to = DoHinh.CacCachVe(chuan).ElementAt(kho == "A3" ? 0 : 2)(m);
            var hang = new List<IReadOnlyList<ToBanVe>> { to };
            return new BanVeXuat { M = m, Cho = BoGhiDxf.XepGop(hang), Doc = new BoGhiDxf().TaoTaiLieuGop(hang, chuan) };
        }

        private static (PhanTichSuaTay P, KetQuaDongBo K) DongBo(CongTrinh ct, BanVeXuat x)
        {
            var tep = x.Luu();
            try { var p = PhanTichSuaTay.Chay(ct, tep); return (p, p.Ap()); } finally { File.Delete(tep); }
        }

        private static MoHinhDaDung MoHinhMoi(KetQuaDongBo k)
        {
            Assert.True(k.ThanhCong, string.Join("; ", k.ThongBao.Select(t => t.NoiDung)));
            // Lưu ra tệp rồi mở lại vẫn còn chỗ sửa.
            return DungMoHinh.Dung(DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(k.CongTrinh!)).CongTrinh!).MoHinh!;
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        [InlineData("mau3_btct_18x54_van_phong")]
        [InlineData("mau5_btct_2tang_78x33")]
        [InlineData("xuong_55x98_van_phong_ngoai")]
        public void KhongSua_ThiKhongCoThayDoiNao(string ten)
        {
            var ct = Mau(ten);
            var (p, k) = DongBo(ct, Xuat(ct));
            Assert.Empty(p.HinhKhongThay);
            Assert.All(p.HinhTimThay, h => Assert.True(h.DiemKhop > 0.999, $"{h.Ten}: {h.DiemKhop}"));
            Assert.Empty(p.ThayDoi); Assert.Empty(p.CanhBao); Assert.Empty(k.ChuaHieu);
            Assert.True(k.ThanhCong);
        }

        private const string M1 = "mau1_thep_1nhip_24x72", MB = "MẶT BẰNG KIẾN TRÚC";

        private static CuaDinhVi CuaTai(MoHinhDaDung m, double x, double y, int tang = 1) => m.KienTruc.Cua.Where(c => c.Tang == tang && Math.Abs(c.Tam.X - x) < 3 && Math.Abs(c.Tam.Y - y) < 3).OrderBy(c => c.CaoDoBau).First();
        /// <summary>Block của cửa trên mặt bằng kiến trúc.</summary>
        private static Insert KhoiMb(BanVeXuat x, CuaDinhVi c, string hinh = MB) { var d = x.Dich(hinh); return x.Khoi(hinh, "NX_CUA_").Single(i => Math.Abs(i.Position.X - d.X - c.Tam.X) < 1 && Math.Abs(i.Position.Y - d.Y - c.Tam.Y) < 1); }
        private static void Dich(EntityObject e, double dx, double dy) => e.TransformBy(Matrix3.Identity, new Vector3(dx, dy, 0));

        /// <summary>Tìm cửa trên mặt đứng: hình, block của cửa.</summary>
        private static (string Hinh, Insert I) KhoiMd(BanVeXuat x, CuaDinhVi c)
        {
            foreach (var (to, dich) in x.Cho.Where(t => t.To.Hinh!.Loai == LoaiHinhVe.MatDung))
            {
                var ck = to.ThucThe.OfType<ChenKhoi>().FirstOrDefault(k => k.DoiTuong == c);
                if (ck != null) return (to.Ten, x.Doc.Entities.Inserts.Single(i => i.Block.Name == ck.TenKhoi && Math.Abs(i.Position.X - ck.ViTri.X - dich.X) < 1 && Math.Abs(i.Position.Y - ck.ViTri.Y - dich.Y) < 1));
            }
            throw new InvalidOperationException("cửa không có trên mặt đứng");
        }

        [Fact]
        public void MatBang_DoiCuaDi_MatDungMatCatTheo()
        {
            var ct = Mau(M1); var x = Xuat(ct);
            var c = x.M.KienTruc.Cua.First(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang);
            var hopDung = KhoiMd(x, c);
            Dich(KhoiMb(x, c), 700, 0);
            var (p, k) = DongBo(ct, x);
            // Cửa trên cao cùng chỗ (nhãn gộp CS1/CS2) chung một ký hiệu mặt bằng nên dời theo.
            Assert.All(p.ThayDoi, t => Assert.Contains("700 mm sang phải", t.MoTa));
            Assert.Equal(x.M.KienTruc.Cua.Count(q => q.Tam == c.Tam), p.ThayDoi.Count);
            var m = MoHinhMoi(k);
            Assert.Equal(x.M.KienTruc.Cua.Count, m.KienTruc.Cua.Count);
            var c2 = CuaTai(m, c.Tam.X + 700, c.Tam.Y);
            Assert.Equal(c.Rong, c2.Rong);
            // Xuất lại: cửa trên mặt đứng cũng dời 700.
            var x2 = Xuat(k.CongTrinh!); var moi = KhoiMd(x2, x2.M.KienTruc.Cua.First(q => Math.Abs(q.Tam.X - c2.Tam.X) < 1 && Math.Abs(q.Tam.Y - c2.Tam.Y) < 1 && q.CaoDoBau == c2.CaoDoBau));
            Assert.Equal(700, Math.Abs(moi.I.Position.X - x2.Dich(moi.Hinh).X - (hopDung.I.Position.X - x.Dich(hopDung.Hinh).X)), 0);
            Assert.Empty(k.ChuaHieu);
        }

        [Fact]
        public void CuaDaKeoTrenKhungXem_XuatRoiNhapLai_KhongLech()
        {
            var ct = Mau("mau5_btct_2tang_78x33"); var m = DungMoHinh.Dung(ct).MoHinh!;
            var c = m.KienTruc.Cua.First(q => q.LaCuaXe && q.Tuong!.Ngang);
            var o = DoiCuaXuong.CacO(m).Where(q => q.Truc == c.Tuong!.Truc && !(c.Tam.X > q.A && c.Tam.X < q.B)).First(q => DoiCuaXuong.Doi(ct, m, c, q).ThanhCong);
            var x = Xuat(ct);
            var n = x.M.KienTruc.Cua.Single(q => q.GianGoc == c.GianGoc);
            Assert.InRange(n.Tam.X, o.A, o.B);
            Assert.Empty(DongBo(ct, x).P.ThayDoi);
            // Dời tiếp trên CAD: cộng với chỗ đã kéo.
            Dich(KhoiMb(x, n, x.Cho.First(t => t.To.Ten.StartsWith(MB, StringComparison.Ordinal)).To.Ten), 500, 0);
            Assert.NotNull(CuaTai(MoHinhMoi(DongBo(ct, x).K), n.Tam.X + 500, n.Tam.Y));
        }

        [Fact]
        public void CuaDiVaThangDaKeo_XuatRoiNhapLai_KhongLech()
        {
            var ct = Mau("mau5_btct_2tang_78x33");
            int dat = 0;
            foreach (bool thang in new[] { true, false })
            {
                var m = DungMoHinh.Dung(ct).MoHinh!;
                var v = DoiCuaXuong.CacVat(m, 1).First(q => thang ? q.Vat is BuongThangDinhVi : q.Vat is CuaDinhVi { SoThuTu: not null });
                var tam = new Diem2((v.Khung.X0 + v.Khung.X1) / 2, (v.Khung.Y0 + v.Khung.Y1) / 2);
                foreach (var o in DoiCuaXuong.CacO(m).Where(q => q.TheoX && !(tam.X > q.A && tam.X < q.B)))
                    if (DoiCuaXuong.XemCho(m, v, tam, o.Diem((o.A + o.B) / 2)) is { } cho && DoiCuaXuong.Doi(ct, m, v, cho).ThanhCong) { dat++; break; }
            }
            Assert.Equal(2, dat);
            var mc = DungMoHinh.Dung(ct).MoHinh!; double xMc = mc.KienTruc.MatCat.Single(c => c.CatNgang).ToaDo;
            Assert.True(DoiCuaXuong.ThemMatCat(ct, mc, true, new Diem2(xMc < mc.LuoiTruc.ChieuDai / 2 ? xMc + 20000 : xMc - 20000, 5000)).ThanhCong);
            var (pt, nhap) = DongBo(ct, Xuat(ct));
            Assert.Empty(pt.ThayDoi);
            Assert.Contains(MoHinhMoi(nhap).KienTruc.MatCat, c => c.Ten == "C-C");
        }

        [Fact]
        public void MatBang_XoaThemPhongToCua()
        {
            var ct = Mau(M1); var x = Xuat(ct);
            var so = x.M.KienTruc.Cua.Where(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang && q.Tam.Y < 1000).OrderBy(q => q.CaoDoBau).GroupBy(q => q.Tam.X).Select(g => g.First()).OrderBy(q => q.Tam.X).ToList();
            var (xoa, to, chep) = (so[0], so[1], so[2]);
            x.Doc.Entities.Remove(KhoiMb(x, xoa));
            var b = KhoiMb(x, to); b.Scale = new Vector3(b.Scale.X * 1.5, b.Scale.Y, 1);
            // Chép một cửa sang tường đối diện chỗ xoá.
            var n = (Insert)KhoiMb(x, chep).Clone(); Dich(n, 1300 - (chep.Tam.X - so[1].Tam.X), 0); x.Doc.Entities.Add(n);
            var (p, k) = DongBo(ct, x);
            var m = MoHinhMoi(k);
            Assert.DoesNotContain(m.KienTruc.Cua, q => Math.Abs(q.Tam.X - xoa.Tam.X) < 3 && Math.Abs(q.Tam.Y - xoa.Tam.Y) < 3);
            Assert.Equal(to.Rong * 1.5, CuaTai(m, to.Tam.X, to.Tam.Y).Rong, 0);
            var them = CuaTai(m, so[1].Tam.X + 1300, chep.Tam.Y);
            Assert.Equal((chep.Loai, chep.Rong, chep.Cao, chep.CaoDoBau), (them.Loai, them.Rong, them.Cao, them.CaoDoBau));
        }

        [Fact]
        public void MatDung_NangVaPhongToCua_MatBangTheo()
        {
            var ct = Mau(M1); var x = Xuat(ct);
            var c = x.M.KienTruc.Cua.First(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang);
            var (_, i) = KhoiMd(x, c);
            Dich(i, 0, 300); i.Scale = new Vector3(1.2, 1.1, 1); // phóng từ góc dưới trái
            var (p, k) = DongBo(ct, x);
            Assert.Single(p.ThayDoi);
            var m = MoHinhMoi(k);
            var c2 = m.KienTruc.Cua.Single(q => q.Nguon.Contains("suaTay"));
            Assert.Equal(c.CaoDoBau + 300, c2.CaoDoBau, 0); Assert.Equal(c.Rong * 1.2, c2.Rong, 0); Assert.Equal(c.Cao * 1.1, c2.Cao, 0);
            Assert.Equal(c.Rong * 0.1, Math.Abs(c2.Tam.X - c.Tam.X), 0);
            Assert.Equal(c.Tam.Y, c2.Tam.Y, 0);
        }

        [Fact]
        public void HaiHinhSuaKhacNhau_LayMatBangChoViTri_VaBaoLai()
        {
            var ct = Mau(M1); var x = Xuat(ct);
            var c = x.M.KienTruc.Cua.First(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang);
            Dich(KhoiMb(x, c), 400, 0);
            var (_, i) = KhoiMd(x, c); Dich(i, 900, 200);
            var (p, k) = DongBo(ct, x);
            Assert.Contains(p.CanhBao, s => s.Contains("khác nhau"));
            var c2 = CuaTai(MoHinhMoi(k), c.Tam.X + 400, c.Tam.Y); Assert.Equal(c.CaoDoBau + 200, c2.CaoDoBau, 0);
        }

        [Fact]
        public void BoChon_ThiKhongApDung()
        {
            var ct = Mau(M1); var x = Xuat(ct);
            Dich(KhoiMb(x, x.M.KienTruc.Cua.First(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang)), 700, 0);
            var tep = x.Luu();
            try
            {
                var p = PhanTichSuaTay.Chay(ct, tep); foreach (var t in p.ThayDoi) t.Chon = false;
                var k = p.Ap(); Assert.True(k.ThanhCong); Assert.Null(k.CongTrinh!.KienTruc!.SuaTay);
            }
            finally { File.Delete(tep); }
        }

        [Fact]
        public void DoiVaXoaCot()
        {
            var ct = Mau("mau2_thep_2nhip_2x30x120"); var x = Xuat(ct);
            var giua = x.M.Cot.Where(c => c.Loai == LoaiCot.Giua).ToList(); var (doi, bo) = (giua[3], giua[5]);
            var d = x.Dich(MB);
            Insert Cot(CotDinhVi c) => x.Khoi(MB, "NX_COT_").Single(i => Math.Abs(i.Position.X - d.X - c.X) < 1 && Math.Abs(i.Position.Y - d.Y - c.Y) < 1);
            Dich(Cot(doi), 500, -250); x.Doc.Entities.Remove(Cot(bo));
            var (p, k) = DongBo(ct, x);
            Assert.Equal(2, p.ThayDoi.Count);
            var m = MoHinhMoi(k);
            Assert.Equal(x.M.Cot.Count - 1, m.Cot.Count);
            Assert.Contains(m.Cot, c => Math.Abs(c.X - doi.X - 500) < 1 && Math.Abs(c.Y - doi.Y + 250) < 1);
            Assert.DoesNotContain(m.Cot, c => c.X == bo.X && c.Y == bo.Y);
        }

        [Fact]
        public void DoiTruc_KemCotCua_BuocCotDoi_KhongSinhSuaTayThua()
        {
            var ct = Mau(M1); var x = Xuat(ct); var d = x.Dich(MB);
            // Như lệnh STRETCH: mọi thứ từ giữa ô 3-4 trở đi dời 800.
            double mep = (x.M.LuoiTruc.Tim("3")!.ToaDo + x.M.LuoiTruc.Tim("4")!.ToaDo) / 2;
            foreach (var i in x.Khoi(MB, "")) if (i.Position.X - d.X > mep) Dich(i, 800, 0);
            var (p, k) = DongBo(ct, x);
            Assert.Contains(p.ThayDoi, t => t.Loai == LoaiThayDoi.Truc);
            var m = MoHinhMoi(k);
            Assert.Equal(x.M.LuoiTruc.Tim("3")!.ToaDo, m.LuoiTruc.Tim("3")!.ToaDo, 0);
            Assert.Equal(x.M.LuoiTruc.Tim("4")!.ToaDo + 800, m.LuoiTruc.Tim("4")!.ToaDo, 0);
            Assert.Equal(x.M.LuoiTruc.ChieuDai + 800, m.LuoiTruc.ChieuDai, 0);
            Assert.Empty(k.CongTrinh!.KienTruc!.SuaTay?.Cot ?? new());
            // Cửa nằm sau trục 4 đúng chỗ người dùng để.
            foreach (var c in x.M.KienTruc.Cua.Where(c => c.Loai != LoaiCua.CuaTroi && c.Tam.X > mep)) CuaTai(m, c.Tam.X + 800, c.Tam.Y);
        }

        [Fact]
        public void DoiTruc_VachVaCuaKhaiTheoTruc_DiTheo_TuongBaoKhongBiThemLanHai()
        {
            // Mẫu này có vách và cửa khai trên trục 11.
            var ct = Mau(M1); var x = Xuat(ct);
            KeoGian(x, MB, x.M.LuoiTruc.Tim("4")!.ToaDo - 1000, 800);
            var (p, k) = DongBo(ct, x);
            Assert.DoesNotContain(p.ThayDoi, t => t.MoTa.StartsWith("Thêm vách", StringComparison.Ordinal));
            var m = MoHinhMoi(k);
            Assert.Equal(x.M.KienTruc.Tuong.Count, m.KienTruc.Tuong.Count);
            Assert.Equal("11", Assert.Single(k.CongTrinh!.KienTruc!.VachNgan).Truc);
            Assert.Equal(x.M.LuoiTruc.Tim("11")!.ToaDo + 800, m.KienTruc.Tuong.Single(w => w.Loai == LoaiTuong.VachNgan).Dau.X, 0);
            Assert.Empty(k.ChuaHieu);
        }

        [Theory]
        [InlineData(false)] [InlineData(true)]
        public void VachTrenTruc_DoiHoacXoaKemCua(bool xoa)
        {
            var ct = Mau(M1); var x = Xuat(ct); var d = x.Dich(MB);
            var w = x.M.KienTruc.Tuong.Single(q => q.Loai == LoaiTuong.VachNgan); var c = x.M.KienTruc.Cua.Single(q => q.Tuong == w);
            var khoi = KhoiMb(x, c);
            foreach (var l in x.Doc.Entities.Polylines2D.Where(q => q.Layer.Name == "NT-TUONG" && q.Vertexes.All(v => Math.Abs(v.Position.X - d.X - w.Dau.X) < 110 && v.Position.Y > d.Y - 300 && v.Position.Y < d.Y + 24300)).ToList())
                if (xoa) x.Doc.Entities.Remove(l); else Dich(l, 1700, 0);
            if (xoa) x.Doc.Entities.Remove(khoi); else Dich(khoi, 1700, 500);
            var (_, k) = DongBo(ct, x); var m = MoHinhMoi(k);
            Assert.Equal(x.M.KienTruc.Cua.Count - (xoa ? 1 : 0), m.KienTruc.Cua.Count);
            if (xoa) { Assert.Empty(k.CongTrinh!.KienTruc!.VachNgan); return; }
            Assert.Equal(w.Dau.X + 1700, m.KienTruc.Tuong.Single(q => q.Loai == LoaiTuong.VachNgan).Dau.X, 0);
            Assert.Equal((c.Loai, c.Rong), (CuaTai(m, c.Tam.X + 1700, c.Tam.Y + 500).Loai, CuaTai(m, c.Tam.X + 1700, c.Tam.Y + 500).Rong));
        }

        [Fact]
        public void KeoNhip_CotDauHoiDungTheoBanVe_CauTrucTheoNhip()
        {
            var ct = Mau(M1); var x = Xuat(ct); var d = x.Dich(MB); double yB = x.M.LuoiTruc.Tim("B")!.ToaDo;
            foreach (var i in x.Khoi(MB, "")) if (i.Position.Y - d.Y > yB - 500) Dich(i, 0, 1500);
            var (_, k) = DongBo(ct, x); var m = MoHinhMoi(k);
            Assert.Equal(yB + 1500, m.LuoiTruc.Tim("B")!.ToaDo, 0);
            IEnumerable<(double, double)> Hoi(MoHinhDaDung q) => q.Cot.Where(c => c.Loai == LoaiCot.Hoi).Select(c => (Math.Round(c.X), Math.Round(c.Y))).OrderBy(t => t);
            Assert.Equal(Hoi(x.M), Hoi(m));
            var cu = ct.CauTruc[0]; var moi = k.CongTrinh!.CauTruc[0];
            Assert.Equal((cu.NhipCauTruc + 1500, cu.TimRayDenTruc), (moi.NhipCauTruc, moi.TimRayDenTruc));
        }

        [Fact]
        public void PhuongAnDaThietKe_SuaCaoDo_TinhLaiTietDien()
        {
            var goc = Mau(M1); var tam = Path.Combine(Path.GetTempPath(), $"dongbo_{Guid.NewGuid():N}.json");
            CongTrinh ThietKe(CongTrinh c)
            {
                try { DocGhiMoHinh.GhiTep(c, tam); return DocGhiMoHinh.DocChuoi(NhaXuong.Structural.HoSo.ThietKeTongHop.Chay(tam, "", "THUYET-MINH.pdf").JsonDaThietKe).CongTrinh!; }
                finally { File.Delete(tam); }
            }
            var ct = ThietKe(goc); var x = Xuat(ct); var to = x.Cho.First(c => c.To.Hinh!.Loai == LoaiHinhVe.MatDung);
            var chu = to.To.ThucThe.OfType<Chu>().First(q => q.DoiTuong is MocCaoDo mc && mc.Ten.Contains(TenCaoDo.DinhCot));
            x.Doc.Entities.Texts.Single(q => q.Value == chu.NoiDung && Math.Abs(q.Position.X - chu.ViTri.X - to.Dich.X) < 1 && Math.Abs(q.Position.Y - chu.ViTri.Y - to.Dich.Y) < 1).Value = "+9.500";
            var (p, k) = DongBo(ct, x);
            Assert.True(p.CanThietKeLai(k)); Assert.Contains("Đã tính lại", p.ThietKeLai(k));
            goc.KhoiNha.CaoDoDinhCot = 9500; goc.KienTruc = k.CongTrinh!.KienTruc;
            Assert.Equal(JsonTuyChon.Ghi(ThietKe(goc).KetCau!), JsonTuyChon.Ghi(k.CongTrinh.KetCau!));
            Assert.NotEqual(JsonTuyChon.Ghi(ct.KetCau!), JsonTuyChon.Ghi(k.CongTrinh.KetCau!));
            // Chỉ sửa cửa thì khung không đổi, không phải tính lại.
            var y = Xuat(ct); Dich(KhoiMb(y, y.M.KienTruc.Cua.First(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang)), 700, 0);
            var (p2, k2) = DongBo(ct, y); Assert.Null(p2.ThietKeLai(k2));
        }

        [Fact]
        public void CuaDaDoiCoTrenKhungXem_SuaTiepTrenCad_LayTheoCad()
        {
            var ct = Mau("mau5_btct_2tang_78x33"); var m = DungMoHinh.Dung(ct).MoHinh!;
            var c = m.KienTruc.Cua.First(q => q.Tang == 1 && q.MoQuay && q.Khoa != "");
            (ct.KienTruc ??= new KienTruc()).KieuCua.Add(new KieuCuaKhaiBao { Cua = c.Khoa, Rong = c.Rong + 200 });
            var x = Xuat(ct); var n = x.M.KienTruc.Cua.Single(q => q.Khoa == c.Khoa); Assert.Equal(c.Rong + 200, n.Rong);
            Assert.Empty(DongBo(ct, x).P.ThayDoi);
            var b = KhoiMb(x, n); double tyLe = (c.Rong + 400) / n.Rong; b.Scale = new Vector3(b.Scale.X * tyLe, b.Scale.Y * tyLe, 1);
            Assert.Equal(c.Rong + 400, CuaTai(MoHinhMoi(DongBo(ct, x).K), n.Tam.X, n.Tam.Y).Rong, 0);
        }

        [Fact]
        public void CotThemGiuaO_KhongThanhKhung_KhongPhongKhoiLuongMong()
        {
            var ct = Mau("mau2_thep_2nhip_2x30x120"); var a = DungMoHinh.Dung(ct).MoHinh!;
            (ct.KienTruc ??= new KienTruc()).SuaTay = new SuaTayKhaiBao { Cot = { new SuaCotKhaiBao { Moi = new ToaDoKhaiBao { X = 33000, Y = 34000 } } } };
            var b = DungMoHinh.Dung(ct).MoHinh!;
            Assert.Equal(a.Cot.Count + 1, b.Cot.Count);
            Assert.Equal(a.KetCau.KhungNgang.Count, b.KetCau.KhungNgang.Count);
            Assert.Equal(a.KetCau.ThanhChongDs.Count, b.KetCau.ThanhChongDs.Count);
            int Coc(MoHinhDaDung m) => m.KetCau.Mong.Sum(q => m.KetCau.LoaiMong.First(l => l.Ma == q.Ma).Coc.Count);
            Assert.InRange(Coc(b) - Coc(a), 1, 8);
        }

        [Fact]
        public void DoiTruc1_GocToaDoDoiTheo()
        {
            var ct = Mau(M1); var x = Xuat(ct); var d = x.Dich(MB);
            foreach (var i in x.Khoi(MB, "")) if (i.Position.X - d.X < 1000) Dich(i, -600, 0);
            var c = x.M.KienTruc.Cua.First(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang && q.Tam.X > 20000);
            Dich(KhoiMb(x, c), 300, 0);
            var (_, k) = DongBo(ct, x);
            var m = MoHinhMoi(k);
            Assert.Equal(x.M.LuoiTruc.Tim("2")!.ToaDo + 600, m.LuoiTruc.Tim("2")!.ToaDo, 0);
            CuaTai(m, c.Tam.X + 300 + 600, c.Tam.Y);
        }

        [Fact]
        public void CotSuaTay_GiuMatPhangKhung()
        {
            var ct = Mau("mau5_btct_2tang_78x33"); var goc = DungMoHinh.Dung(ct).MoHinh!;
            var hoi = goc.Cot.First(c => c.Loai == LoaiCot.Bien);
            (ct.KienTruc ??= new KienTruc()).SuaTay = new SuaTayKhaiBao();
            ct.KienTruc.SuaTay.Cot.Add(new SuaCotKhaiBao { Goc = new ToaDoKhaiBao { X = hoi.X, Y = hoi.Y }, Moi = new ToaDoKhaiBao { X = hoi.X + 200, Y = hoi.Y } });
            ct.KienTruc.SuaTay.Cot.Add(new SuaCotKhaiBao { Moi = new ToaDoKhaiBao { X = hoi.X + 2500, Y = hoi.Y } });
            var m = DungMoHinh.Dung(ct).MoHinh!;
            Assert.Equal(hoi.XKhung, m.Cot.Single(c => c.X == hoi.X + 200 && c.Y == hoi.Y).XKhung);
            Assert.Equal(hoi.X + 2500, m.Cot.Single(c => c.X == hoi.X + 2500 && c.Y == hoi.Y).XKhung);
        }

        /// <summary>Như lệnh STRETCH trên một hình: mọi nét, block sang phải mép kéo đều dời, nét vắt qua mép thì giãn.</summary>
        private static void KeoGian(BanVeXuat x, string hinh, double mep, double dx)
        {
            var c = x.Cho.First(q => q.To.Ten.StartsWith(hinh, StringComparison.Ordinal));
            double x0 = c.To.GocGiay.X + c.Dich.X, y0 = c.To.GocGiay.Y + c.Dich.Y, x1 = x0 + c.To.RongGiay * c.To.TyLe, y1 = y0 + c.To.CaoGiay * c.To.TyLe;
            // Khung chọn quanh nhà (kể cả trục, kích thước), không đụng khung tên và bảng ghi chú.
            var dau = x.Khoi(hinh, MatBangCoSo.KhoiDauTruc).Select(i => i.Position.Y).ToList();
            y0 = dau.Min() - 2000; y1 = dau.Max() + 2000;
            bool Trong(double a, double b) => a >= x0 && a <= x1 && b >= y0 && b <= y1;
            double Xm(double a) => a - c.Dich.X > mep ? a + dx : a;
            foreach (var i in x.Doc.Entities.Inserts.Where(i => Trong(i.Position.X, i.Position.Y) && i.Position.X - c.Dich.X > mep).ToList()) Dich(i, dx, 0);
            foreach (var l in x.Doc.Entities.Lines.Where(l => Trong(l.StartPoint.X, l.StartPoint.Y)).ToList()) { l.StartPoint = new Vector3(Xm(l.StartPoint.X), l.StartPoint.Y, 0); l.EndPoint = new Vector3(Xm(l.EndPoint.X), l.EndPoint.Y, 0); }
            foreach (var l in x.Doc.Entities.Polylines2D.Where(l => Trong(l.Vertexes[0].Position.X, l.Vertexes[0].Position.Y)).ToList()) foreach (var v in l.Vertexes) v.Position = new Vector2(Xm(v.Position.X), v.Position.Y);
        }

        [Theory]
        [InlineData("mau5_btct_2tang_78x33", 500)]
        [InlineData("mau5_btct_2tang_78x33", -400)]
        [InlineData("mau5_thep_3tang_90x150", 600)]
        public void NhieuTang_DoiTrucGiuaNha_BuongThangVanKhop(string ten, double dx)
        {
            var ct = Mau(ten); var x = Xuat(ct);
            var tr = x.M.LuoiTruc.TrucNgang; int g = tr.Count / 2; double mep = tr[g].ToaDo - 1000; // sát trước trục, không cắt qua cửa ở giữa ô
            KeoGian(x, MB, mep, dx);
            var (p, k) = DongBo(ct, x);
            var m = MoHinhMoi(k);
            // Thang giữ nguyên ô, cửa tầng 1 nằm đúng chỗ trên bản vẽ, không báo thừa tường tự bố trí.
            Assert.Equal(x.M.KienTruc.NhieuTang!.Buong.Select(b => b.ViTri), m.KienTruc.NhieuTang!.Buong.Select(b => b.ViTri));
            foreach (var c in x.M.KienTruc.Cua.Where(c => c.Loai != LoaiCua.CuaTroi && c.Tang == 1)) CuaTai(m, c.Tam.X + (c.Tam.X > mep ? dx : 0), c.Tam.Y);
            Assert.Equal(x.M.KienTruc.Cua.Count(c => c.Loai != LoaiCua.CuaTroi && c.Tang == 1), m.KienTruc.Cua.Count(c => c.Loai != LoaiCua.CuaTroi && c.Tang == 1));
            Assert.DoesNotContain(k.ChuaHieu, t => t.MoTa.Contains("tường"));
            for (int i = 0; i < tr.Count; i++) Assert.Equal(tr[i].ToaDo + (i >= g ? dx : 0), m.LuoiTruc.TrucNgang[i].ToaDo, 0);
            Assert.Empty(k.CongTrinh!.KienTruc!.SuaTay?.Cot ?? new());
        }

        [Fact]
        public void BuongThang_DoiCuaVaVach()
        {
            var ct = Mau("mau5_btct_2tang_78x33"); var x = Xuat(ct);
            var c = x.M.KienTruc.Cua.First(q => q.Tang == 1 && q.ViTri.Contains("buồng thang TN1") && q.Tuong!.Ma.StartsWith("VT-", StringComparison.Ordinal));
            Dich(KhoiMb(x, c), 150, 0);
            var (p, k) = DongBo(ct, x);
            Assert.Equal("EI60", CuaTai(MoHinhMoi(k), c.Tam.X + 150, c.Tam.Y).ChiuLua);
            Assert.Single(p.ThayDoi); Assert.Empty(k.ChuaHieu);
        }

        /// <summary>Dời riêng nét của một vách buồng thang trên mặt bằng tầng 1.</summary>
        private static void DoiVachThang(BanVeXuat x, string ma, double dx, double dy)
        {
            var d = x.Dich(MB); var w = x.M.KienTruc.Tuong.First(q => q.Ma == ma);
            double t = w.Day / 2 + 1, x0 = Math.Min(w.Dau.X, w.Cuoi.X) - (w.Ngang ? 1 : t), x1 = Math.Max(w.Dau.X, w.Cuoi.X) + (w.Ngang ? 1 : t), y0 = Math.Min(w.Dau.Y, w.Cuoi.Y) - (w.Ngang ? t : 1), y1 = Math.Max(w.Dau.Y, w.Cuoi.Y) + (w.Ngang ? t : 1);
            var net = x.Doc.Entities.Polylines2D.Where(l => l.Vertexes.All(v => v.Position.X - d.X >= x0 && v.Position.X - d.X <= x1 && v.Position.Y - d.Y >= y0 && v.Position.Y - d.Y <= y1)).ToList();
            Assert.NotEmpty(net);
            foreach (var l in net) foreach (var v in l.Vertexes) v.Position = new Vector2(v.Position.X + dx, v.Position.Y + dy);
        }

        [Theory]
        [InlineData(1, -500, 0)] [InlineData(2, 400, 0)] [InlineData(3, 0, -300)] [InlineData(3, 0, 300)]
        public void BuongThang_DoiVach_ThangVaMoiTangTheo(int so, double dx, double dy)
        {
            // Bước cột 12 m để hai bên buồng thang còn chỗ dời vách.
            var ct = Mau("mau5_btct_2tang_78x33"); ct.KhoiNha.ChiaBuoc = null; ct.KhoiNha.BuocCot = Enumerable.Repeat(12000.0, 6).ToList();
            var x = Xuat(ct); string ma = $"VT-TN2-{so}";
            DoiVachThang(x, ma, dx, dy);
            var (p, k) = DongBo(ct, x);
            Assert.Single(p.ThayDoi); Assert.Contains("buồng thang TN2", p.ThayDoi[0].MoTa);
            Assert.DoesNotContain(k.ThongBao, t => t.NoiDung.Contains("Giữ buồng thang"));
            var m = MoHinhMoi(k);
            foreach (var w in x.M.KienTruc.Tuong.Where(q => q.Ma.StartsWith("VT-", StringComparison.Ordinal)))
            {
                var n = m.KienTruc.Tuong.First(q => q.Ma == w.Ma); bool doi = w.Ma == ma;
                if (w.Ngang) Assert.Equal(w.Dau.Y + (doi ? dy : 0), n.Dau.Y, 0); else Assert.Equal(w.Dau.X + (doi ? dx : 0), n.Dau.X, 0);
            }
            // Thang lọt trong buồng, chiếu nghỉ và chiếu tới kín hai đầu; cửa đi theo vách trong.
            var b = m.KienTruc.NhieuTang!.Buong.First(q => q.Ma == "TN2"); const double V = QuyTacNhieuTang.DayVachThang;
            foreach (var th in m.KienTruc.CauThang.Where(q => q.Ma == "TN2"))
            {
                var h = th.HopBao;
                Assert.Equal(b.X0 + V, h.X0, 0); Assert.Equal(b.X1 - V, h.X1, 0); Assert.Equal(b.Y0 + V, h.Y0, 0); Assert.Equal(b.Y1, h.Y1, 0);
            }
            foreach (var c in x.M.KienTruc.Cua.Where(q => q.Tuong!.Ma == "VT-TN2-3")) CuaTai(m, c.Tam.X, c.Tam.Y + (so == 3 ? dy : 0), c.Tang);
            // Nhập lại bản vẽ mới xuất: không còn gì để sửa.
            var (p2, k2) = DongBo(k.CongTrinh!, Xuat(k.CongTrinh!));
            Assert.Empty(p2.ThayDoi); Assert.Empty(k2.ChuaHieu);
        }

        [Fact]
        public void BuongThang_DoiVachQuaHep_GiuThangVaCanhBao()
        {
            var ct = Mau("mau5_btct_2tang_78x33"); var x = Xuat(ct);
            DoiVachThang(x, "VT-TN2-3", 0, 900);
            var (_, k) = DongBo(ct, x);
            Assert.Contains(k.ThongBao, t => t.NoiDung.Contains("Giữ buồng thang"));
            Assert.Equal(x.M.KienTruc.Tuong.First(w => w.Ma == "VT-TN2-3").Dau.Y, MoHinhMoi(k).KienTruc.Tuong.First(w => w.Ma == "VT-TN2-3").Dau.Y, 0);
        }

        [Fact]
        public void SuaChuCaoDo_TangVaDinhCot()
        {
            var ct = Mau("mau5_btct_2tang_78x33"); var x = Xuat(ct);
            var to = x.Cho.First(c => c.To.Hinh!.Loai == LoaiHinhVe.MatDung);
            void Sua(string ten, double them)
            {
                var c = to.To.ThucThe.OfType<Chu>().First(q => q.DoiTuong is MocCaoDo mc && mc.Ten.Contains(ten));
                var t = x.Doc.Entities.Texts.Single(q => q.Value == c.NoiDung && Math.Abs(q.Position.X - c.ViTri.X - to.Dich.X) < 1 && Math.Abs(q.Position.Y - c.ViTri.Y - to.Dich.Y) < 1);
                t.Value = "+" + ((((MocCaoDo)c.DoiTuong!).Z + them) / 1000).ToString("0.000", System.Globalization.CultureInfo.InvariantCulture);
            }
            Sua("SÀN TẦNG 2", 400); Sua(TenCaoDo.DinhCot, 900);
            var (p, k) = DongBo(ct, x);
            Assert.Equal(2, p.ThayDoi.Count);
            var m = MoHinhMoi(k);
            Assert.Equal(x.M.KienTruc.NhieuTang!.ZTang(2) + 400, m.KienTruc.NhieuTang!.ZTang(2), 0);
            Assert.Equal(ct.KhoiNha.CaoDoDinhCot + 900, k.CongTrinh!.KhoiNha.CaoDoDinhCot, 0);
        }

        [Fact]
        public void SuaChuDinhMai_DoiDoDoc()
        {
            var ct = Mau(M1); var x = Xuat(ct);
            var (to, d) = x.Cho.First(c => c.To.ThucThe.Any(q => q.DoiTuong is MocCaoDo mc && mc.Ten.Contains(TenCaoDo.DinhMai)));
            var c = to.ThucThe.OfType<Chu>().First(q => q.DoiTuong is MocCaoDo mc && mc.Ten.Contains(TenCaoDo.DinhMai));
            double z = ((MocCaoDo)c.DoiTuong!).Z + 500;
            x.Doc.Entities.Texts.Single(q => q.Value == c.NoiDung && Math.Abs(q.Position.X - c.ViTri.X - d.X) < 1 && Math.Abs(q.Position.Y - c.ViTri.Y - d.Y) < 1).Value = "+" + (z / 1000).ToString("0.000", System.Globalization.CultureInfo.InvariantCulture);
            var (_, k) = DongBo(ct, x);
            Assert.Equal(z, MoHinhMoi(k).KienTruc.Mai.DinhMai, 0);
        }

        private static Polyline2D ChuNhat(double x0, double y0, double x1, double y1, netDxf.Tables.Layer l) => new(new[] { new Vector2(x0, y0), new Vector2(x1, y0), new Vector2(x1, y1), new Vector2(x0, y1) }, true) { Layer = l };

        [Fact]
        public void VeThemVach_VaCuaTrenVach()
        {
            var ct = Mau(M1); var x = Xuat(ct); var d = x.Dich(MB);
            var tuong = x.Doc.Layers["NT-TUONG"]; var panel = x.Doc.Layers["NT-VACH PANEL"];
            // Vách gạch có chừa lỗ và block cửa đi; vách panel vẽ bằng hai nét LINE.
            x.Doc.Entities.Add(ChuNhat(d.X + 30000, d.Y + 5000, d.X + 30110, d.Y + 7000, tuong));
            x.Doc.Entities.Add(ChuNhat(d.X + 30000, d.Y + 7900, d.X + 30110, d.Y + 10000, tuong));
            var bl = new netDxf.Blocks.Block("CUA_CTY_900"); bl.Entities.Add(new Line(new Vector2(0, 0), new Vector2(900, 0))); bl.Entities.Add(new Arc(new Vector2(0, 0), 900, 0, 90));
            x.Doc.Entities.Add(new Insert(bl, new Vector2(d.X + 30055, d.Y + 7000)) { Rotation = 90, Layer = x.Doc.Layers["NT-CUA"] });
            x.Doc.Entities.Add(new Line(new Vector2(d.X + 33000, d.Y + 8000), new Vector2(d.X + 39000, d.Y + 8000)) { Layer = panel });
            x.Doc.Entities.Add(new Line(new Vector2(d.X + 33000, d.Y + 8100), new Vector2(d.X + 39000, d.Y + 8100)) { Layer = panel });
            var (p, k) = DongBo(ct, x);
            var m = MoHinhMoi(k);
            var gach = Assert.Single(m.KienTruc.Tuong, w => w.Loai == LoaiTuong.VachNgan && w.VatLieu == VatLieuCat.GachRong && Math.Abs(w.Dau.X - 30055) < 1);
            Assert.Equal(5000, gach.ChieuDai, 0);
            Assert.Single(m.KienTruc.Tuong, w => w.VatLieu == VatLieuCat.Panel && Math.Abs(w.Dau.Y - 8050) < 1 && Math.Abs(w.ChieuDai - 6000) < 1);
            var cua = CuaTai(m, 30055, 7450); Assert.Equal((LoaiCua.CuaDi1Canh, 900d), (cua.Loai, cua.Rong)); Assert.Same(gach, cua.Tuong);
        }

        [Fact]
        public void DoiVach_DaKhai()
        {
            var ct = Mau(M1); ct.KienTruc ??= new KienTruc();
            ct.KienTruc.VachNgan.Add(new VachNganKhaiBao { Dau = new ToaDoKhaiBao { X = 30000, Y = 4000 }, Cuoi = new ToaDoKhaiBao { X = 30000, Y = 12000 }, Day = 110, Cao = 3600 });
            var x = Xuat(ct); var d = x.Dich(MB);
            int so = ct.KienTruc.VachNgan.Count;
            foreach (var l in x.Doc.Entities.Polylines2D.Where(q => q.Layer.Name == "NT-TUONG" && q.Vertexes.All(v => Math.Abs(v.Position.X - d.X - 30000) < 60 && v.Position.Y > d.Y + 3900 && v.Position.Y < d.Y + 12100)).ToList()) Dich(l, 1500, 0);
            var (p, k) = DongBo(ct, x);
            Assert.Contains("dời 1.500 mm sang phải", Assert.Single(p.ThayDoi).MoTa);
            var m = MoHinhMoi(k);
            Assert.Equal(so, k.CongTrinh!.KienTruc!.VachNgan.Count);
            Assert.Equal(3600, Assert.Single(m.KienTruc.Tuong, w => Math.Abs(w.Dau.X - 31500) < 1 && w.Loai == LoaiTuong.VachNgan).CaoXay);
        }

        [Fact]
        public void NetLa_ChuSua_CuaBiPhaBlock_DuocLietKe()
        {
            var ct = Mau(M1); var x = Xuat(ct); var d = x.Dich(MB);
            x.Doc.Entities.Add(new Circle(new Vector2(d.X + 20000, d.Y + 9000), 700));
            x.Doc.Entities.Add(new Text("ĐẶT MÁY NÉN KHÍ", new Vector2(d.X + 20000, d.Y + 10000), 300));
            var c = x.M.KienTruc.Cua.First(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang);
            var i = KhoiMb(x, c); var roi = i.Explode(); x.Doc.Entities.Remove(i); foreach (var e in roi) x.Doc.Entities.Add(e);
            var (p, k) = DongBo(ct, x);
            Assert.Empty(p.ThayDoi);
            Assert.Contains(k.ChuaHieu, n => n.MoTa.Contains("MÁY NÉN KHÍ"));
            Assert.Contains(k.ChuaHieu, n => n.MoTa.Contains("đường tròn"));
            Assert.Contains(k.ChuaHieu, n => n.MoTa.Contains("explode"));
        }

        [Fact]
        public void NhapHaiLan_ChoSuaTruocConNguyen()
        {
            var ct = Mau(M1); var x = Xuat(ct);
            var so = x.M.KienTruc.Cua.Where(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang && q.Tam.Y < 1000).OrderBy(q => q.CaoDoBau).GroupBy(q => q.Tam.X).Select(g => g.First()).OrderBy(q => q.Tam.X).ToList();
            Dich(KhoiMb(x, so[0]), 300, 0); Dich(KhoiMb(x, so[1]), 300, 0);
            var ct2 = DongBo(ct, x).K.CongTrinh!;
            var x2 = Xuat(ct2);
            Dich(KhoiMb(x2, CuaTai(x2.M, so[0].Tam.X + 300, so[0].Tam.Y)), 200, 0);
            Dich(KhoiMb(x2, CuaTai(x2.M, so[1].Tam.X + 300, so[1].Tam.Y)), -300, 0); // kéo về chỗ cũ
            var k = DongBo(ct2, x2).K;
            var m = MoHinhMoi(k);
            CuaTai(m, so[0].Tam.X + 500, so[0].Tam.Y); CuaTai(m, so[1].Tam.X, so[1].Tam.Y);
            Assert.All(k.CongTrinh!.KienTruc!.SuaTay!.Cua, s => Assert.Equal(500, s.Moi!.X - s.Goc!.X, 0));
        }

        [Fact]
        public void HoSoNhieuLayout_VaChepRiengMotHinhSangTepKhac_VanNhan()
        {
            var ct = Mau(M1); var chuan = ChuanBanVe.MacDinh();
            var bo = LapBoBanVe.Lap(ct, new TuyChonVe { KhoGiay = "A1" });
            var tep = Path.Combine(Path.GetTempPath(), $"dongbo_{Guid.NewGuid():N}.dxf");
            try
            {
                new BoGhiHoSoDxf().Ghi(bo.Bo[0].Bo, chuan, tep, true);
                var p = PhanTichSuaTay.Chay(ct, tep);
                Assert.All(p.HinhTimThay, h => Assert.True(h.DiemKhop > 0.999, $"{h.Ten} {h.DiemKhop}")); Assert.Empty(p.HinhKhongThay); Assert.Empty(p.ThayDoi); Assert.Empty(p.Ap().ChuaHieu);

                var x = Xuat(ct); var doc = new DxfDocument(); var (to, d) = x.Cho.First(q => q.To.Hinh!.Loai == LoaiHinhVe.MatDung);
                double x0 = to.GocGiay.X + d.X, y0 = to.GocGiay.Y + d.Y;
                foreach (var e in x.Doc.Entities.All.ToList())
                {
                    var q = e switch { Insert i => i.Position, Line l => l.StartPoint, Text t => t.Position, Polyline2D l => new Vector3(l.Vertexes[0].Position.X, l.Vertexes[0].Position.Y, 0), _ => new Vector3(double.NaN, 0, 0) };
                    if (!(q.X >= x0 && q.X <= x0 + to.RongGiay * to.TyLe && q.Y >= y0 && q.Y <= y0 + to.CaoGiay * to.TyLe)) continue;
                    var n = (EntityObject)e.Clone(); Dich(n, 123456.7, -98765.4); doc.Entities.Add(n);
                }
                doc.Save(tep);
                Assert.Equal(to.Ten, PhanTichSuaTay.Chay(ct, tep).HinhTimThay.OrderByDescending(h => h.DiemKhop).First().Ten);
            }
            finally { File.Delete(tep); }
        }

        [Fact]
        public void TepDwg_DocNhuDxf()
        {
            var ct = Mau(M1); var x = Xuat(ct);
            var c = x.M.KienTruc.Cua.First(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang);
            Dich(KhoiMb(x, c), 700, 0);
            var dxf = x.Luu(); var dwg = Path.ChangeExtension(dxf, ".dwg");
            try
            {
                ACadSharp.CadDocument doc; using (var r = new ACadSharp.IO.DxfReader(dxf)) doc = r.Read();
                // Bộ ghi DWG của thư viện chưa ghi được thuộc tính block; đầu trục không cần cho phép thử này.
                foreach (var b in doc.BlockRecords) foreach (var e in b.Entities.Where(e => e is ACadSharp.Entities.Seqend || e is ACadSharp.Entities.Insert { HasAttributes: true }).ToList()) b.Entities.Remove(e);
                var goc = PhanTichSuaTay.Chay(ct, new TepCad(doc), ChuanBanVe.MacDinh(), null, null).HinhTimThay;
                using (var w = new ACadSharp.IO.DwgWriter(dwg, doc)) w.Write();
                var p = PhanTichSuaTay.Chay(ct, dwg);
                Assert.NotEmpty(p.ThayDoi); Assert.All(p.ThayDoi, t => Assert.Contains("700 mm sang phải", t.MoTa));
                Assert.Equal(goc, p.HinhTimThay); // qua DWG không mất, không lệch nét nào
                CuaTai(MoHinhMoi(p.Ap()), c.Tam.X + 700, c.Tam.Y);
            }
            finally { File.Delete(dxf); File.Delete(dwg); }
        }

        [Fact]
        public void BoHoSoNhieuTang_KhongBaoThuaGhiChuDanTo()
        {
            var ct = Mau("mau5_btct_2tang_78x33"); var tep = Path.Combine(Path.GetTempPath(), $"dongbo_{Guid.NewGuid():N}.dxf");
            try
            {
                var kq = LapBoBanVe.Lap(ct, new TuyChonVe { Ngay = "01/01/2026" });
                new BoGhiHoSoDxf().Ghi(kq.Bo.Single().Bo, kq.Chuan, tep, true);
                var p = PhanTichSuaTay.Chay(ct, tep);
                Assert.Empty(p.ThayDoi); Assert.Empty(p.Ap().ChuaHieu);
            }
            finally { File.Delete(tep); }
        }

        [Fact]
        public void BanVeXuatKemThietKe_KhongBaoNhamCotBiDoi()
        {
            var ct = Mau(M1); var tep = Path.Combine(Path.GetTempPath(), $"dongbo_{Guid.NewGuid():N}.dxf");
            try
            {
                var kq = LapBoBanVe.Lap(ct, new TuyChonVe { BoKetCau = true, Ngay = "01/01/2026" });
                new BoGhiHoSoDxf().Ghi(kq.Bo.Single(b => b.Ten == "KT").Bo, kq.Chuan, tep, true);
                var doc = DxfDocument.Load(tep);
                var c = kq.MoHinh!.KienTruc.Cua.First(q => q.Loai == LoaiCua.CuaSo && q.Tuong!.Ngang);
                var khoi = doc.Entities.Inserts.First(i => i.Block.Name == ThuVienCua.TenKhoi(c.Ma)); Dich(khoi, 600, 0); doc.Save(tep);
                var p = PhanTichSuaTay.Chay(ct, tep);
                Assert.NotEmpty(p.ThayDoi); Assert.All(p.ThayDoi, t => { Assert.Contains("Cửa", t.MoTa); Assert.Contains("600 mm", t.MoTa); });
                Assert.Contains(p.CanhBao, t => t.Contains("thiết kế tiết diện"));
                var k = p.Ap(); Assert.True(k.ThanhCong); Assert.Empty(k.ChuaHieu);
            }
            finally { File.Delete(tep); }
        }

        [Fact]
        public void BlockCuaTuTepDwg_DocKhongCanAutoCad()
        {
            var dwg = Path.Combine(Path.GetTempPath(), $"cua_{Guid.NewGuid():N}.dwg"); string? dxf = null;
            try
            {
                var doc = new ACadSharp.CadDocument(); var b = new ACadSharp.Tables.BlockRecord("SO"); doc.BlockRecords.Add(b);
                void L(double x0, double y0, double x1, double y1) => b.Entities.Add(new ACadSharp.Entities.Line { StartPoint = new CSMath.XYZ(x0, y0, 0), EndPoint = new CSMath.XYZ(x1, y1, 0) });
                L(0, 0, 2400, 0); L(0, 200, 2400, 200); L(0, 0, 0, 200); L(2400, 0, 2400, 200);
                using (var w = new ACadSharp.IO.DwgWriter(dwg, doc)) w.Write();
                dxf = DocDwg.DoiSangDxf(dwg);
                Assert.Contains("SO", DocHinhCad.CacKhoi(dxf));
                Assert.Equal(2400, BlockCua.Doc(dxf, "SO", LoaiCua.CuaSo).Rong, 1);
            }
            finally { File.Delete(dwg); if (dxf != null) File.Delete(dxf); }
        }

        [Fact]
        public void CuaTheoBlockNguoiDung_DongBoVanGiuSoCanh()
        {
            var tep = Path.Combine(Path.GetTempPath(), $"cua_{Guid.NewGuid():N}.dxf"); var cad = "";
            try
            {
                var d = new DxfDocument(); Line L(double x0, double y0, double x1, double y1) => new(new Vector2(x0, y0), new Vector2(x1, y1));
                d.Blocks.Add(new netDxf.Blocks.Block("DI-2", new EntityObject[] { L(0, 0, 0, -200), L(1800, 0, 1800, -200), L(0, 0, 0, 900), L(1800, 0, 1800, 900), new Arc(new Vector2(0, 0), 900, 0, 90), new Arc(new Vector2(1800, 0), 900, 90, 180) })); d.Save(tep);
                var ct = Mau(M1); ct.KienTruc ??= new KienTruc(); ct.KienTruc.MauCua.CuaDi.TepBlock = tep; ct.KienTruc.MauCua.CuaDi.TenBlock = "DI-2";
                BlockCua.DienKichThuoc(ct, new NhaXuong.Core.KiemTra.DanhSachThongBao());
                var x = Xuat(ct); cad = x.Luu();
                var ctMo = DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!; // mở lại phương án từ tệp: số cánh phải đọc lại từ block
                var p = PhanTichSuaTay.Chay(ctMo, cad); var k = p.Ap();
                Assert.All(p.HinhTimThay, h => Assert.True(h.DiemKhop > 0.999, $"{h.Ten}: {h.DiemKhop}"));
                Assert.Empty(p.ThayDoi); Assert.Empty(k.ChuaHieu);
            }
            finally { File.Delete(tep); if (cad != "") File.Delete(cad); }
        }

        [Fact]
        public void TepKhongLienQuan_BaoRo()
        {
            var tep = Path.Combine(Path.GetTempPath(), $"dongbo_{Guid.NewGuid():N}.dxf");
            try
            {
                var doc = new DxfDocument(); doc.Entities.Add(new Line(new Vector2(0, 0), new Vector2(100, 0))); doc.Save(tep);
                Assert.Contains("không có mặt bằng", Assert.Throws<InvalidDataException>(() => PhanTichSuaTay.Chay(Mau(M1), tep)).Message);
                File.WriteAllText(tep, "không phải CAD");
                Assert.Throws<InvalidDataException>(() => PhanTichSuaTay.Chay(Mau(M1), tep));
            }
            finally { File.Delete(tep); }
        }
    }
}
