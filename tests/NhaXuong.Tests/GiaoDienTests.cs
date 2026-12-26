using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.UngDung;

namespace NhaXuong.Tests
{
    /// <summary>Mốc 13: mặt vẽ dùng chung (DXF / AutoCAD / xem trước), cây thông số của hộp thoại, phương án, lập bộ bản vẽ.</summary>
    public class GiaoDienTests
    {
        private static MoHinhDaDung MoHinhMau(string tep = "mau1_thep_1nhip_24x72.json") =>
            DungMoHinh.Dung(DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!).MoHinh!;

        private static Dictionary<string, int> DemTheoLoai(DxfDocument d)
        {
            var kq = new Dictionary<string, int>();
            void Them(string k) => kq[k] = kq.TryGetValue(k, out var n) ? n + 1 : 1;
            // Model space, paper space từng layout và các block đặt tên (bỏ block kích thước vô danh *D…).
            foreach (var b in d.Blocks.Where(b => !b.Name.StartsWith("*D", StringComparison.OrdinalIgnoreCase)))
                foreach (var e in b.Entities) Them($"{b.Name}|{e.Type}|{e.Layer.Name}|{e.LinetypeScale:0.###}");
            return kq;
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau3_btct_18x54_van_phong.json")]
        public void TrinhPhatVe_QuaMatVeDxf_GiongBoGhiDxfCu(string tep)
        {
            var m = MoHinhMau(tep);
            var c = ChuanBanVe.MacDinh();
            foreach (var to in new[] { new MatBangDinhVi(m, c).Tao(), new MatBangKienTruc(m, c).Tao(), new MatCat(m, c, null, 0).Tao() })
            {
                var cu = new BoGhiDxf().TaoTaiLieu(to, c);
                var be = new BeMatDxf();
                new TrinhPhatVe(be).PhatTo(to, c);
                var a = DemTheoLoai(cu); var b = DemTheoLoai(be.TaiLieu);
                Assert.True(a.Values.Sum() > 100, "Tờ mẫu phải có nhiều thực thể");
                Assert.Equal(a.OrderBy(x => x.Key), b.OrderBy(x => x.Key));
                Assert.Equal(cu.Layers.Select(l => l.Name).OrderBy(x => x), be.TaiLieu.Layers.Select(l => l.Name).OrderBy(x => x));
                Assert.Equal(cu.DimensionStyles.Select(l => l.Name).OrderBy(x => x), be.TaiLieu.DimensionStyles.Select(l => l.Name).OrderBy(x => x));
            }
        }

        [Fact]
        public void TrinhPhatVe_BoHoSo_GiongBoGhiHoSoDxfGop()
        {
            var m = MoHinhMau();
            var c = ChuanBanVe.MacDinh();
            var bo = new XepHoSo(m, c, CauHinhHoSo.MacDinh(), null, "01/01/2027").Tao();
            string tam = Path.Combine(Path.GetTempPath(), "nx_m13_" + Guid.NewGuid().ToString("N") + ".dxf");
            try
            {
                new BoGhiHoSoDxf().Ghi(bo, c, tam, true);
                var cu = DxfDocument.Load(tam);
                var be = new BeMatDxf();
                int n = new TrinhPhatVe(be).PhatHoSo(bo, c);
                Assert.Equal(bo.To.Count, n);
                string tam2 = Path.ChangeExtension(tam, ".2.dxf");
                be.TaiLieu.Save(tam2);
                var moi = DxfDocument.Load(tam2);
                File.Delete(tam2);
                var dc = DemTheoLoai(cu);
                Assert.Contains(dc.Keys, k => k.Contains("|Viewport|"));
                Assert.Equal(dc.OrderBy(x => x.Key), DemTheoLoai(moi).OrderBy(x => x.Key));
                Assert.Equal(cu.Layouts.Count, moi.Layouts.Count);
            }
            finally { File.Delete(tam); }
        }

        /// <summary>Mặt cắt ngang nhà nhiều tầng đi qua buồng thang vẫn vẽ đủ cột của khung phía sau, kể cả cột sau vách thang: kèo không treo lơ lửng.</summary>
        [Theory]
        [InlineData("mau4_thep_3tang_70x180.json")]
        [InlineData("mau5_thep_3tang_90x150.json")]
        [InlineData("mau5_btct_2tang_78x33.json")]
        public void MatCatNgang_QuaBuongThang_DuCot(string tep)
        {
            var m = MoHinhMau(tep);
            var c = ChuanBanVe.MacDinh();
            int i = m.KienTruc.MatCat.ToList().FindIndex(q => q.CatNgang);
            var mc = m.KienTruc.MatCat[i];
            Assert.Contains(m.KienTruc.NhieuTang!.Buong, b => !b.LaThangMay && mc.ToaDo > b.X0 && mc.ToaDo < b.X1);
            var dung = new MatCat(m, c, null, i).Tao().ThucThe.OfType<NhaXuong.Drawing.TrungGian.DuongThang>()
                .Where(d => d.Lop is "KT-KETCAU" or "KT-MC-BTCT" && Math.Abs(d.Dau.X - d.Cuoi.X) < 1).ToList();
            double x = m.Cot.Select(q => q.X).Where(v => mc.HuongNhin * (v - mc.ToaDo) > 1).OrderBy(v => Math.Abs(v - mc.ToaDo)).First();
            var khung = m.Cot.Where(q => Math.Abs(q.X - x) < 1).ToList();
            Assert.True(khung.Count >= 2);
            foreach (var cot in khung)
                foreach (var mat in new[] { cot.Y - cot.KichThuocY / 2, cot.Y + cot.KichThuocY / 2 })
                {
                    double dai = dung.Where(d => Math.Abs(Math.Abs(d.Dau.X) - Math.Abs(mat)) < 1).Sum(d => Math.Abs(d.Dau.Y - d.Cuoi.Y));
                    Assert.True(dai > 0.6 * m.KienTruc.Mai.CaoDoDinhCot, $"Cột y = {cot.Y} thiếu cạnh y = {mat}: chỉ thấy {dai:0} mm");
                }
        }

        /// <summary>Mặt đứng tô màu vật liệu: mảng tường theo màu người dùng ghi, cửa có nền kính; bản đen trắng bỏ nền màu, DXF mang đúng màu.</summary>
        [Fact]
        public void MatDung_ToMauVatLieu()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau5_btct_2tang_78x33.json")).CongTrinh!;
            ct.KienTruc ??= new(); ct.KienTruc.MauTuongDam = "xanh rêu"; ct.KienTruc.MauVienMatTien = "đỏ"; ct.KienTruc.MauMatTien = MauMatTien.KhungCong;
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var c = ChuanBanVe.MacDinh();
            var tos = Enumerable.Range(0, m.KienTruc.MatDung.Count).Select(i => new MatDung(m, c, null, i).Tao()).ToList();
            var mau = tos.SelectMany(t => t.ThucThe).OfType<NhaXuong.Drawing.TrungGian.ToMau>().Where(t => t.Lop == MauMatNgoai.Lop).Select(t => t.MauRieng!.Value).ToHashSet();
            var dam = MauMatNgoai.Mang("xanh rêu", MauMatNgoai.TamDam);
            Assert.NotEqual(MauMatNgoai.TamDam, dam);
            Assert.True(MauMatNgoai.DoSang(dam.R, dam.G, dam.B) > 165, "Mảng tường quá tối, chữ trên đó khó đọc");
            Assert.Contains(dam, mau);
            Assert.Contains(((byte)176, (byte)52, (byte)46), mau);
            Assert.Contains(tos.SelectMany(t => t.Khoi.Values).SelectMany(k => k.ThucThe).OfType<NhaXuong.Drawing.TrungGian.ToMau>(), t => t.MauRieng == MauMatNgoai.Kinh);

            foreach (bool denTrang in new[] { false, true })
            {
                var b = new BeMatDxf { InDenTrang = denTrang };
                b.BatDau(c, 1);
                foreach (var t in tos[0].ThucThe.OfType<NhaXuong.Drawing.TrungGian.ToMau>()) new TrinhPhatVe(b).PhatThucThe(t, "", new NhaXuong.Drawing.TrungGian.Diem(0, 0));
                var nen = b.TaiLieu.Entities.Hatches.Where(h => h.Color.UseTrueColor && !h.Color.IsByLayer).ToList();
                if (denTrang) Assert.Empty(nen); else Assert.NotEmpty(nen);
            }
        }

        /// <summary>Mặt bằng: mỗi phòng một mảng nền theo loại phòng, vẽ dưới mọi nét, trên lớp riêng.</summary>
        [Fact]
        public void MatBang_ToMauPhong()
        {
            var m = MoHinhMau("mau5_btct_2tang_78x33.json"); var c = ChuanBanVe.MacDinh();
            var to = new MatBangKienTruc(m, c).Tao();
            var nen = to.ThucThe.OfType<NhaXuong.Drawing.TrungGian.ToMau>().Where(t => t.Lop == MauMatNgoai.LopPhong).ToList();
            Assert.True(nen.Count > m.KienTruc.Phong.Count(p => p.Tang == 1));
            Assert.True(to.ThucThe.FindLastIndex(t => t.Lop == MauMatNgoai.LopPhong) < to.ThucThe.FindIndex(t => t.Lop.StartsWith("KT-TUONG")));
            Assert.Contains(nen, t => t.MauRieng == MauMatNgoai.NenThang);
            Assert.Contains(c.Layer, l => l.Ten == MauMatNgoai.LopPhong && l.TenXuat == MauMatNgoai.LopPhongXuat);
            Assert.Equal(MauMatNgoai.NenVeSinh, MauMatNgoai.Phong("WC NAM", true, false));
            Assert.Equal(MauMatNgoai.NenSanh, MauMatNgoai.Phong("Sảnh lễ tân", false, false));
            Assert.Equal(MauMatNgoai.NenLamViec, MauMatNgoai.Phong("VĂN PHÒNG 1.4", false, false));
        }

        /// <summary>Khung xem trước: nét trục đứt đúng tỷ lệ khi phóng to, thu nhỏ hết cỡ vẫn nhìn ra nét đứt.</summary>
        [Fact]
        public void XemTruoc_NetDutTrenManHinh()
        {
            var truc = ChuanBanVe.MacDinh().KieuNet.Single(n => n.Ten == "NX_TRUC").Doan;
            var gan = XemTruoc.NetTrenManHinh(truc, 100, 0.1)!;
            Assert.Equal(truc.Select(d => (float)Math.Abs(d) * 10), gan);
            var xa = XemTruoc.NetTrenManHinh(truc, 100, 0.0001)!;
            Assert.Equal(2, xa.Min(), 3);
            Assert.Equal(gan[0] / gan[1], xa[0] / xa[1], 3);
            Assert.Null(XemTruoc.NetTrenManHinh(null, 100, 0.1));
        }

        [Fact]
        public void BeMatGhiLai_MoiToMotLayout_CoKhungNhin_KhoiDinhNghiaTruocKhiChen()
        {
            var m = MoHinhMau("mau2_thep_2nhip_2x30x120.json");
            var c = ChuanBanVe.MacDinh();
            var bo = new XepHoSo(m, c, CauHinhHoSo.MacDinh(), null, "01/01/2027").Tao();
            var be = new BeMatGhiLai();
            var tr = new TrinhPhatVe(be) { GocModel = new NhaXuong.Drawing.TrungGian.Diem(100000, 50000) };
            tr.PhatHoSo(bo, c);
            Assert.True(be.DaKetThuc);
            Assert.Equal(bo.To.Select(TrinhPhatVe.TenLayout), be.Layout);
            Assert.Equal(bo.To.Sum(t => t.KhungNhin.Count), be.Dem("KhungNhin"));
            Assert.True(be.Dem("KichThuoc", "MODEL") > 100);
            // Khung tên ở paper space, hình ở model space đã dời theo điểm đặt.
            Assert.Contains(be.Lenh, l => l.Noi.StartsWith("LAYOUT:") && l.Loai == "Chu");
            Assert.True(be.Lenh.Where(l => l.Noi == "MODEL" && l.Diem != null).Min(l => l.Diem!.Value.X) >= 100000 - 1e-6);
            // Mỗi lần chèn block đều đã có định nghĩa.
            Assert.All(be.Lenh.Where(l => l.Loai == "Chen"), l => Assert.Contains(l.NoiDung!, be.Khoi));
        }

        [Fact]
        public void NhanTruong_MoiO_MoiLuaChon_DeuCoNhanTiengViet()
        {
            var nhan = NhanTruong.MacDinh();
            var ct = TaoCongTrinhDayDu();
            var thieu = new List<string>();
            foreach (var n in NutTruong.Goc(ct, nhan).TatCa())
            {
                if (!nhan.CoNhan(n.MauDuongDan)) thieu.Add(n.MauDuongDan);
                foreach (var (ma, _) in n.CacLuaChon) if (!nhan.CoNhanLuaChon(n.KieuDuLieu, ma)) thieu.Add(n.KieuDuLieu.Name + "." + ma);
            }
            Assert.True(thieu.Count == 0, "Thiếu nhãn: " + string.Join(", ", thieu.Distinct()));
            // Mọi ô cấp 1 (trừ ô ẩn) đều nằm trên một trang của hộp thoại.
            var trenTrang = nhan.Trang.SelectMany(t => t.Nhom).Select(g => g.DuongDan.Split('.')[0]).ToHashSet();
            foreach (var n in NutTruong.Goc(ct, nhan).Con) Assert.Contains(n.Khoa, trenTrang);
        }

        /// <summary>Công trình có mọi đối tượng con, mọi danh sách một phần tử, để duyệt hết các ô.</summary>
        internal static CongTrinh TaoCongTrinhDayDu()
        {
            var ct = new CongTrinh();
            void Dien(object o, int sau)
            {
                if (sau > 8) return;
                foreach (var p in o.GetType().GetProperties().Where(p => p.CanWrite))
                {
                    var t = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                    var v = p.GetValue(o);
                    if (v == null && t.IsClass && t != typeof(string) && !typeof(System.Collections.IDictionary).IsAssignableFrom(t)) { v = Activator.CreateInstance(t); p.SetValue(o, v); }
                    if (v is System.Collections.IList l)
                    {
                        var et = t.GetGenericArguments()[0];
                        if (et.IsClass && et != typeof(string) && l.Count == 0) l.Add(Activator.CreateInstance(et));
                        foreach (var x in l) if (x != null && x.GetType().IsClass && x is not string) Dien(x, sau + 1);
                    }
                    else if (v != null && t.IsClass && t != typeof(string) && v is not System.Collections.IDictionary) Dien(v, sau + 1);
                }
            }
            Dien(ct, 0);
            return ct;
        }

        [Fact]
        public void NutTruong_DocGhiChu_DauPhayThapPhan_DanhSach_LuaChonTheoNhan_BaoLoi()
        {
            var ct = TroGiup.XuongThep();
            var g = NutTruong.Goc(ct);
            var nhip = g.Tim("khoiNha.nhip")!;
            Assert.Equal(KieuTruong.DanhSachSo, nhip.Kieu);
            Assert.Null(nhip.DatChuoi("24000 + 30000"));
            Assert.Equal(new List<double> { 24000, 30000 }, ct.KhoiNha.Nhip);
            Assert.Equal("24000; 30000", nhip.Chuoi);
            Assert.Null(g.Tim("khoiNha.doDocMai")!.DatChuoi("7,5"));
            Assert.Equal(7.5, ct.KhoiNha.DoDocMai);
            Assert.NotNull(g.Tim("khoiNha.caoDoDinhCot")!.DatChuoi("tám mét"));
            Assert.NotNull(g.Tim("khoiNha.caoDoDinhCot")!.DatChuoi(""));
            var lk = g.Tim("khoiNha.loaiKhung")!;
            Assert.Null(lk.DatChuoi("Bê tông cốt thép"));
            Assert.Equal(LoaiKhung.Btct, ct.KhoiNha.LoaiKhung);
            Assert.Contains(("ThepTienChe", "Thép tiền chế"), lk.CacLuaChon);
            // Ô nullable: để trống = tự chọn.
            var hoi = g.Tim("khoiNha.buocCotHoiToiDa")!;
            Assert.True(hoi.CoTheTrong);
            Assert.Null(hoi.DatChuoi("6000")); Assert.Equal(6000, ct.KhoiNha.BuocCotHoiToiDa);
            Assert.Null(hoi.DatChuoi("")); Assert.Null(ct.KhoiNha.BuocCotHoiToiDa);
            // Đối tượng có thể trống: văn phòng.
            var vp = g.Tim("khoiVanPhong")!;
            Assert.True(vp.CoTheTrong && vp.DangTrong);
            vp.TaoMoi();
            Assert.NotNull(ct.KhoiVanPhong);
            Assert.Null(g.Tim("khoiVanPhong.soTang")!.DatChuoi("3"));
            Assert.Equal(3, ct.KhoiVanPhong!.SoTang);
            vp.BoTrong();
            Assert.Null(ct.KhoiVanPhong);
            Assert.False(g.Tim("khoiNha")!.CoTheTrong);
        }

        [Fact]
        public void NutTruong_DanhSachCauTruc_ThemSaoChep_Xoa_DuongDanKhopThongBao()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau1_thep_1nhip_24x72.json")).CongTrinh!;
            var g = NutTruong.Goc(ct);
            var ds = g.Tim("cauTruc")!;
            Assert.Equal(KieuTruong.DanhSach, ds.Kieu);
            var moi = ds.ThemPhanTu();
            Assert.Equal("cauTruc[1]", moi.DuongDan);
            Assert.Equal(2, ct.CauTruc.Count);
            Assert.NotSame(ct.CauTruc[0], ct.CauTruc[1]);
            Assert.Equal(ct.CauTruc[0].SucNang, ct.CauTruc[1].SucNang);
            Assert.Contains("Sức nâng", moi.TomTat());
            var o = g.Tim("cauTruc[1].sucNang")!;
            Assert.Equal("cauTruc[].sucNang", o.MauDuongDan);
            Assert.Equal("Sức nâng", o.Nhan);
            Assert.Equal("T", o.DonVi);
            ds.XoaPhanTu(1);
            Assert.Single(ct.CauTruc);
            // Thông báo kiểm tra trỏ đúng ô của cây: sai nhịp → lỗi ở khoiNha.nhip[0].
            ct.KhoiNha.Nhip[0] = -5;
            var kt = DungMoHinh.Dung(ct);
            var loi = kt.ThongBao.First(t => t.MucDo == NhaXuong.Core.KiemTra.MucDo.Loi);
            Assert.NotNull(NutTruong.Goc(ct).Tim(loi.DuongDan) ?? NutTruong.Goc(ct).Tim(loi.DuongDan.Split('[')[0]));
        }

        [Fact]
        public void TenMacDinh_DoiTheoKichThuoc_TenTuGoGiuNguyen()
        {
            var pa = new PhuongAnNhap();
            pa.NapMau("TK18-6-7");
            Assert.Equal("Nhà xưởng 18 × 48 m", pa.CongTrinh.ThongTin.Ten);
            Assert.Equal(pa.CongTrinh.ThongTin.Ten, NhaXuong.Core.NhapNhanh.DungTuThongSo.TenMacDinh(pa.CongTrinh.KhoiNha));
            Assert.Null(pa.Goc().Tim("khoiNha.chiaBuoc.chieuDaiTong")!.DatChuoi("78000")); pa.DanhDauDaSua();
            Assert.Equal("Nhà xưởng 18 × 78 m", pa.CongTrinh.ThongTin.Ten);
            pa.CongTrinh.KhoiNha.Nhip[0] = 32560; pa.DanhDauDaSua();
            Assert.Equal("Nhà xưởng 33 × 78 m", pa.CongTrinh.ThongTin.Ten);

            // Mô hình sửa tay từ CAD cũng đổi theo.
            var ct = pa.CongTrinh; ct.KhoiNha.Nhip[0] = 29560; pa.NhanMoHinh(ct);
            Assert.Equal("Nhà xưởng 30 × 78 m", pa.CongTrinh.ThongTin.Ten);

            pa.CongTrinh.ThongTin.Ten = "Kho lạnh số 2"; pa.DanhDauDaSua();
            pa.CongTrinh.KhoiNha.Nhip[0] = 23560; pa.DanhDauDaSua();
            Assert.Equal("Kho lạnh số 2", pa.CongTrinh.ThongTin.Ten);
        }

        [Fact]
        public void PhuongAn_NapMau_ApMoTa_LuuMo_GiuNguyenMoHinh()
        {
            var pa = new PhuongAnNhap();
            int doi = 0;
            pa.DaThayDoi += () => doi++;
            var kq = pa.NapMau("T24-8-9-10T");
            Assert.True(pa.DaSua);
            Assert.Equal("T24-8-9-10T", pa.MauDangChon!.Ma);
            Assert.True(pa.KiemTra().ThanhCong);
            Assert.NotEmpty(kq.CacO);

            var mt = pa.ApMoTa("xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi");
            Assert.Empty(mt.ChuaHieu);
            Assert.Contains(mt.DaHieu, d => d.Khoa == "sucNangCauTruc");
            Assert.Equal(new List<double> { 23780, 23780 }, pa.CongTrinh.KhoiNha.Nhip);
            Assert.Equal(2, pa.CongTrinh.KhoiVanPhong!.SoTang);
            var kt = pa.KiemTra();
            Assert.True(kt.ThanhCong);
            Assert.Contains("RỘNG 48 m × DÀI 96 m (2 nhịp 24 m)", PhuongAnNhap.TomTat(kt.MoHinh!));
            Assert.Contains("ĐÃ HIỂU", mt.InRa());

            // Ghi đè mẫu: chỉ ô được nhắc tới.
            var gd = pa.ApMoTa("cao 9m", "T24-6-8-5T");
            Assert.Equal(9000, pa.CongTrinh.KhoiNha.CaoDoDinhCot);
            Assert.Contains(gd.CacO, o => o.Nguon == "mẫu");

            string tep = Path.Combine(Path.GetTempPath(), "nx_pa_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                var json = pa.Json();
                pa.Luu(tep);
                Assert.False(pa.DaSua);
                var pa2 = new PhuongAnNhap();
                Assert.Empty(pa2.Mo(tep));
                Assert.Equal(json, pa2.Json());
                Assert.Equal(tep, pa2.DuongDanTep);
                // Tệp hỏng: giữ phương án cũ, trả lỗi.
                File.WriteAllText(tep, "{ \"schemaVersion\": \"1.4\", \"khoiNha\": { \"nhip\": \"abc\" } }");
                Assert.Contains(pa2.Mo(tep), t => t.MucDo == NhaXuong.Core.KiemTra.MucDo.Loi);
                Assert.Equal(json, pa2.Json());
            }
            finally { File.Delete(tep); }
            Assert.True(doi >= 4);
        }

        [Fact]
        public void PhuongAn_SuaQuaCay_RoiKiemTra_BaoLoiDungO()
        {
            var pa = new PhuongAnNhap();
            var g = pa.Goc();
            Assert.Null(g.Tim("khoiNha.caoDoDinhCot")!.DatChuoi("-100"));
            var kt = pa.KiemTra();
            Assert.False(kt.ThanhCong);
            Assert.Contains(kt.ThongBao, t => t.DuongDan.StartsWith("khoiNha.caoDoDinhCot"));
        }

        [Fact]
        public void LapBoBanVe_KienTruc_VaXemTruoc()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau3_btct_18x54_van_phong.json")).CongTrinh!;
            var kq = LapBoBanVe.Lap(ct, new TuyChonVe { Ngay = "01/01/2027" });
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            Assert.Single(kq.Bo);
            Assert.True(kq.Bo[0].Bo.To.Count > 8);
            Assert.Empty(kq.Bo[0].LoiTuKiemTra);
            var hinh = XemTruoc.CacHinh(kq.MoHinh!);
            Assert.Contains("Mặt bằng văn phòng tầng 2", hinh);
            foreach (var h in hinh)
            {
                var to = XemTruoc.Tao(kq.MoHinh!, kq.Chuan, h);
                Assert.NotEmpty(to.ThucThe);
            }
            // Dữ liệu lỗi: không lập bộ, có thông báo.
            ct.KhoiNha.Nhip.Clear();
            var loi = LapBoBanVe.Lap(ct, new TuyChonVe());
            Assert.False(loi.ThanhCong);
            Assert.True(loi.ThongBao.CoLoi);
        }

        [Fact]
        public void LapBoBanVe_KetCauSoBo_KhongThietKe()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau1_thep_1nhip_24x72.json")).CongTrinh!;
            var kq = LapBoBanVe.Lap(ct, new TuyChonVe { BoKienTruc = false, BoKetCau = true, ThietKeTietDien = false, Ngay = "01/01/2027" });
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            Assert.Equal("KC", kq.Bo[0].Ten);
            Assert.Contains(kq.Bo[0].Bo.To, t => t.KyHieu.Contains("KC-"));
        }
    }
}
