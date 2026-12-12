using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Revit.KeHoach;

namespace NhaXuong.Revit.Tests
{
    public class FamilyTests
    {
        private static readonly CauHinhFamily Ch = CauHinhFamily.MacDinh();

        [Fact]
        public void CauHinhMacDinh_DuMoiNhom_CoThuVien()
        {
            foreach (NhomFamily n in Enum.GetValues(typeof(NhomFamily)))
                Assert.NotEmpty(ChonFamily.UngVien(Ch, n));
            Assert.Contains(Ch.ThuMucThuVienRevit, d => d.Contains("RVT 2026"));
            Assert.True(Ch.HinhKhoiDuPhong);
            Assert.True(Ch.MauVatLieu.ContainsKey("NX Thép kết cấu"));
            // Family công ty (ví dụ) đứng trước thư viện Revit.
            Assert.StartsWith("NX_", ChonFamily.UngVien(Ch, NhomFamily.CotThepI)[0].Family);
        }

        [Fact]
        public void CauHinh_GhiDocLai()
        {
            var c2 = CauHinhFamily.Doc(Ch.Ghi());
            Assert.Equal(Ch.Family.Count, c2.Family.Count);
            Assert.Equal(Ch.Family[NhomFamily.MongDon][1].ThamSo["day"], c2.Family[NhomFamily.MongDon][1].ThamSo["day"]);
        }

        [Fact]
        public void AnhXa_WShape_DungTenRevit()
        {
            var uv = ChonFamily.UngVien(Ch, NhomFamily.CotThepI).First(u => u.Tep.StartsWith("M_W"));
            var ts = ChonFamily.AnhXaThamSo(Ch, uv, NhomFamily.CotThepI, new[] { "d", "bf", "tw", "tf", "k", "Nominal Weight" });
            Assert.NotNull(ts);
            Assert.Equal("d", ts!["h"]); Assert.Equal("bf", ts["b"]); Assert.Equal("tw", ts["tw"]); Assert.Equal("tf", ts["tf"]);
        }

        [Fact]
        public void AnhXa_ThieuThamSo_TraNull_VaBaoThieu()
        {
            var thieu = new List<string>();
            var ts = ChonFamily.AnhXaThamSo(Ch, null, NhomFamily.CotThepI, new[] { "b", "h" }, thieu);
            Assert.Null(ts);
            Assert.Equal(new[] { "tw", "tf" }, thieu);
            // Cột BTCT cùng family đó thì đủ.
            Assert.NotNull(ChonFamily.AnhXaThamSo(Ch, null, NhomFamily.CotBtct, new[] { "b", "h" }));
        }

        [Fact]
        public void AnhXa_KhongPhanBietHoaThuong_GiuTenFamily()
        {
            var ts = ChonFamily.AnhXaThamSo(Ch, null, NhomFamily.MongDon, new[] { "WIDTH", "length", "Foundation Thickness" });
            Assert.NotNull(ts);
            Assert.Equal("WIDTH", ts!["rong"]); Assert.Equal("length", ts["dai"]);
        }

        [Fact]
        public void AnhXa_UngVienUuTienTenRieng()
        {
            var uv = new UngVienFamily { Family = "Cot cong ty", ThamSo = new() { ["h"] = new() { "Cao_TD" }, ["b"] = new() { "Rong_TD" } } };
            var ts = ChonFamily.AnhXaThamSo(Ch, uv, NhomFamily.CotBtct, new[] { "Cao_TD", "Rong_TD", "h", "b" });
            Assert.Equal("Cao_TD", ts!["h"]); Assert.Equal("Rong_TD", ts["b"]);
        }

        [Fact]
        public void AnhXa_XaGo_MepGapTuyChon_CuaMotPhan()
        {
            var ts = ChonFamily.AnhXaThamSo(Ch, null, NhomFamily.XaGoC, new[] { "h", "b", "t" });
            Assert.NotNull(ts);
            Assert.False(ts!.ContainsKey("c"));
            var cua = ChonFamily.AnhXaMotPhan(Ch, null, NhomFamily.CuaDi1Canh, new[] { "Width", "Thickness" });
            Assert.Equal("Width", cua["rong"]);
            Assert.False(cua.ContainsKey("cao"));
        }

        [Fact]
        public void TimTep_TheoTen_VaKhop()
        {
            var tep = new[] { @"C:\Lib\Structural Columns\Steel\M_W-Wide Flange-Column.rfa", @"D:\CongTy\NX_Cot_I_To_Hop.RFA" };
            var uv0 = ChonFamily.UngVien(Ch, NhomFamily.CotThepI)[0];
            Assert.Equal(tep[1], ChonFamily.TimTep(uv0, tep));
            var uv1 = ChonFamily.UngVien(Ch, NhomFamily.CotThepI)[1];
            Assert.Equal(tep[0], ChonFamily.TimTep(uv1, tep));
            Assert.Null(ChonFamily.TimTep(ChonFamily.UngVien(Ch, NhomFamily.CotThepI)[2], tep));
            Assert.True(ChonFamily.Khop(uv1, "m_w-wide flange-column"));
            Assert.True(ChonFamily.Khop(uv0, "NX_Cot_I_To_Hop"));
        }

        [Fact]
        public void DanhMuc_TheoNhom()
        {
            Assert.Equal(DanhMucRevit.CotKetCau, ChonFamily.DanhMuc(NhomFamily.CotBtct));
            Assert.Equal(DanhMucRevit.KhungKetCau, ChonFamily.DanhMuc(NhomFamily.ThanhTron));
            Assert.Equal(DanhMucRevit.MongKetCau, ChonFamily.DanhMuc(NhomFamily.MongDon));
            Assert.Equal(DanhMucRevit.Cua, ChonFamily.DanhMuc(NhomFamily.CuaCuon));
            Assert.Equal(DanhMucRevit.CuaSo, ChonFamily.DanhMuc(NhomFamily.Louver));
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void MoiLoai_CoDuKhoaBatBuoc(string ten)
        {
            var k = Mau.KeHoach(ten);
            foreach (var l in k.Loai)
                foreach (var khoa in ChonFamily.KhoaBatBuoc(l.Nhom))
                    Assert.True(l.KichThuoc.TryGetValue(khoa, out var v) && v > 0, $"{l.TenLoai} thiếu {khoa}");
        }
    }

    public class HinhDangTests
    {
        private static LoaiRevit Loai(TietDienKc td, DangTietDienRevit d, Dictionary<string, double> kt) => new() { Dang = d, KichThuoc = kt, TenLoai = td.Ten };

        [Fact]
        public void ChuI_DienTichBangTietDien()
        {
            var td = TietDienKc.ChuI(600, 250, 8, 12);
            var l = Loai(td, DangTietDienRevit.I, new() { ["h"] = 600, ["b"] = 250, ["tw"] = 8, ["tf"] = 12 });
            var bao = HinhDangTietDien.DuongBao(l);
            Assert.Single(bao);
            Assert.Equal(td.A, HinhDangTietDien.DienTich(bao[0]), 3);
        }

        [Fact]
        public void ChuNhat_C_Z_L_Ong_DienTichDung()
        {
            var cn = Loai(new TietDienKc(), DangTietDienRevit.ChuNhat, new() { ["b"] = 300, ["h"] = 400 });
            Assert.Equal(120000, HinhDangTietDien.DienTich(HinhDangTietDien.DuongBao(cn)[0]), 3);
            var c = TietDienKc.ThepHinhMong(DangTietDien.C, 200, 65, 20, 2.5);
            var lc = Loai(c, DangTietDienRevit.C, new() { ["h"] = 200, ["b"] = 65, ["c"] = 20, ["t"] = 2.5 });
            Assert.Equal(c.A, HinhDangTietDien.DienTich(HinhDangTietDien.DuongBao(lc)[0]), c.A * 0.05);
            var lz = Loai(c, DangTietDienRevit.Z, new() { ["h"] = 200, ["b"] = 65, ["c"] = 20, ["t"] = 2.5 });
            Assert.Equal(c.A, HinhDangTietDien.DienTich(HinhDangTietDien.DuongBao(lz)[0]), c.A * 0.05);
            var g = TietDienKc.ThepGoc(75, 6);
            var lg = Loai(g, DangTietDienRevit.L, new() { ["h"] = 75, ["b"] = 75, ["t"] = 6 });
            Assert.Equal(g.A, HinhDangTietDien.DienTich(HinhDangTietDien.DuongBao(lg)[0]), 3);
            var o = TietDienKc.Ong(114, 4);
            var lo = Loai(o, DangTietDienRevit.Ong, new() { ["d"] = 114, ["t"] = 4 });
            var bo = HinhDangTietDien.DuongBao(lo);
            Assert.Equal(2, bo.Count);
            Assert.True(HinhDangTietDien.DienTich(bo[1]) < 0); // vòng trong ngược chiều
            Assert.Equal(o.A, HinhDangTietDien.DienTich(bo[0]) + HinhDangTietDien.DienTich(bo[1]), o.A * 0.02);
        }

        [Fact]
        public void CanhDung_DichTietDien()
        {
            var cn = Loai(new TietDienKc(), DangTietDienRevit.ChuNhat, new() { ["b"] = 200, ["h"] = 400 });
            Assert.Equal(0, HinhDangTietDien.DuongBao(cn, CanhDung.Tren)[0].Max(p => p.V), 6);
            Assert.Equal(0, HinhDangTietDien.DuongBao(cn, CanhDung.Duoi)[0].Min(p => p.V), 6);
            Assert.Equal(200, HinhDangTietDien.DuongBao(cn, CanhDung.Giua)[0].Max(p => p.V), 6);
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void MoiLoaiKetCau_DuongBaoNguocChieuKimDongHo(string ten)
        {
            var k = Mau.KeHoach(ten);
            foreach (var l in k.Loai.Where(l => ChonFamily.DanhMuc(l.Nhom) is DanhMucRevit.CotKetCau or DanhMucRevit.KhungKetCau))
            {
                var bao = HinhDangTietDien.DuongBao(l);
                Assert.NotEmpty(bao);
                Assert.True(HinhDangTietDien.DienTich(bao[0]) > 0, l.TenLoai);
            }
        }
    }
}
