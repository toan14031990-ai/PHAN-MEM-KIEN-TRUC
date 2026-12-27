using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.SketchUp;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Trang trí mặt tiền: không che cửa, bật tắt được, mặt đứng CAD và SketchUp cùng một hình.</summary>
    public class MatTienTests
    {
        private static readonly ChuanBanVe Chuan = ChuanBanVe.MacDinh();
        private static MoHinhDaDung Dung(CongTrinh ct) => DungMoHinh.Dung(ct).MoHinh!;
        private static CongTrinh Nha(double rong = 24000, double h = 8000) => DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { rong }, ChieuDai = 48000, CaoDoDinhCot = h }).CongTrinh;
        private static ToBanVe MatDungTien(MoHinhDaDung m, MatTien mt) =>
            new MatDung(m, Chuan, new TuyChonMatBang { Ngay = "01/01/2027" }, m.KienTruc.MatDung.FindIndex(k => k.Truc == mt.Truc)).Tao();

        [Fact]
        public void Moi_mau_khong_che_cua_va_ban_ve_khong_loi()
        {
            int co = 0; var moiLoi = new List<string>(); var daDung = new Dictionary<MauMatTien, int>();
            foreach (var mau in ThuVienMau.MacDinh().Mau)
            foreach (MauMatTien kieu in Enum.GetValues(typeof(MauMatTien)))
            {
                var ct = DungTuThongSo.Dung(mau.ThongSo).CongTrinh; (ct.KienTruc ??= new KienTruc()).MauMatTien = kieu;
                var m = Dung(ct);
                if (MatTien.Dung(m, Chuan) is not { } mt) continue;
                co++; daDung[mt.Mau] = daDung.TryGetValue(mt.Mau, out int dem) ? dem + 1 : 1;
                Assert.Contains(m.KienTruc.Cua, c => c.Loai == LoaiCua.CuaSo && c.Tuong?.Truc == mt.Truc);
                var k = mt.Khung; bool theoX = mt.Ra.Y != 0;
                var cua = m.KienTruc.Cua.Where(c => c.Tuong is { Loai: LoaiTuong.BaoChe } w && w.Truc == mt.Truc).ToList();
                foreach (var c in cua)
                {
                    double s = theoX ? c.Tam.X : c.Tam.Y;
                    double z0 = (c.Tang > 1 ? m.KienTruc.NhieuTang?.ZTang(c.Tang) ?? 0 : 0) + c.CaoDoBau;
                    foreach (var z in new[] { z0, z0 + c.Cao })
                    foreach (var (c0, c1) in new[] { mt.Chan(-1, z), mt.Chan(1, z) })
                        Assert.False(s - c.Rong / 2 < c1 - 1 && s + c.Rong / 2 > c0 + 1 && c1 - c0 > 1, $"{mau.Ma} {kieu}: chân khung che cửa {c.Ma}");
                    foreach (var tru in mt.Tru) Assert.False(tru.Cat(new MatTien.O(s - c.Rong / 2, s + c.Rong / 2, z0, z0 + c.Cao)), $"{mau.Ma}: trụ che cửa {c.Ma}");
                    if (mt.Logo is { } g && c.Tang == 1)
                        Assert.False(g.Cat(new MatTien.O(s - c.Rong / 2, s + c.Rong / 2, c.CaoDoBau, c.CaoDoBau + c.Cao)), $"{mau.Ma}: logo che cửa {c.Ma}");
                }
                Assert.All(mt.Lam, l => Assert.True(l.S0 >= mt.Nen.S0 && l.S1 <= mt.Nen.S1 && l.Z1 <= mt.Nen.Z1 + 1));
                Assert.All(mt.DaiOp, d => Assert.True(d.S1 <= k.S0 + 1 || d.S0 >= k.S1 - 1));
                var loi = KiemTraBanVe.KiemTra(MatDungTien(m, mt), Chuan);
                // Chỉ tính lỗi do trang trí gây ra: tờ cùng nhà khi bỏ tích là mốc so.
                var ctTat = DungTuThongSo.Dung(mau.ThongSo).CongTrinh; KichThuocCoBan.DatMatTien(ctTat, false);
                loi = loi.Except(KiemTraBanVe.KiemTra(MatDungTien(Dung(ctTat), mt), Chuan)).ToList();
                moiLoi.AddRange(loi.Select(l => $"{mau.Ma} {kieu}: {l}"));
            }
            Assert.True(moiLoi.Count == 0, string.Join("\n", moiLoi));
            Assert.True(co >= 24, $"chỉ {co} lượt có trang trí mặt tiền");
            Assert.True(daDung[MauMatTien.ThapGoc] >= 6, string.Join(", ", daDung));
            Assert.True(daDung[MauMatTien.VachKinh] >= 6 && daDung[MauMatTien.MangCheo] >= 6, string.Join(", ", daDung));
        }

        [Fact]
        public void Bo_tich_thi_mat_o_moi_noi()
        {
            var ct = Nha();
            Assert.True(KichThuocCoBan.CoMatTien(ct));
            var m = Dung(ct); var mt = MatTien.Dung(m, Chuan)!;
            Assert.Contains(MatDungTien(m, mt).ThucThe, t => t.Lop == "KT-MD-KHUNG");
            Assert.Contains(DungCanh.Dung(m).BanSao, b => b.Ten == "Khung cổng");
            KichThuocCoBan.DatMatTien(ct, false);
            var doc = DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!;
            Assert.False(KichThuocCoBan.CoMatTien(doc));
            var tat = Dung(doc);
            Assert.Null(MatTien.Dung(tat, Chuan));
            Assert.DoesNotContain(MatDungTien(tat, mt).ThucThe, t => t.Lop.StartsWith("KT-MD-KHUNG"));
            Assert.DoesNotContain(DungCanh.Dung(tat).BanSao, b => b.Ten is "Khung cổng" or "Lam nhôm" or "Logo");
        }

        /// <summary>Mặc định có logo NT và số điện thoại; đổi được tên, số hoặc bỏ. CAD, SketchUp, khối lượng cùng nội dung.</summary>
        [Theory]
        [InlineData(MauMatTien.VachKinh)]
        [InlineData(MauMatTien.MangCheo)]
        [InlineData(MauMatTien.KhungCong)]
        [InlineData(MauMatTien.ThapGoc)]
        public void Logo_NT_va_so_dien_thoai(MauMatTien kieu)
        {
            (MatTien Mt, CanhSketchUp C) Chay(string? ten, string? so)
            {
                var ct = Nha(h: 11000); ct.KienTruc ??= new KienTruc(); ct.KienTruc.MauMatTien = kieu; ct.KienTruc.ChuMatTien = ten; ct.KienTruc.SdtMatTien = so;
                var m = Dung(DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!); return (MatTien.Dung(m, Chuan)!, DungCanh.Dung(m));
            }
            string? Kl(MatTien t) => t.KhoiLuong().Where(q => q.MoTa.Contains("logo")).Select(q => q.DienGiai).SingleOrDefault();
            var (mt, c) = Chay(null, null);
            Assert.Contains("logo NT, SĐT: 0968 914 390", Kl(mt));
            var b = Assert.Single(c.BanSao, q => q.Ten == "Logo"); Assert.Equal(mt.HinhLogo!.CacManh.Count, b.Khuon.Khoi.Count);
            var d = b.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Select(b.Ra).ToList();
            var o = mt.Logo!.Value; Assert.InRange(d.Min(p => p.Z), o.Z0 - 1, o.Z0 + o.Cao * 0.1); Assert.InRange(d.Max(p => p.Z), o.Z1 - o.Cao * 0.1, o.Z1 + 1);
            Assert.All(mt.HinhLogo.CacManh.SelectMany(q => q.Vien), p => { Assert.InRange(p.X, -1e-6, mt.HinhLogo.TyLe + 1e-6); Assert.InRange(p.Y, -1e-6, 1 + 1e-6); });
            Assert.Contains("chữ Cơ khí Việt Đức, khung", Kl(Chay("Cơ khí Việt Đức", null).Mt)); // tên khác thì không tự ghi số của NT
            Assert.Contains("logo NT, khung", Kl(Chay("", "-").Mt));
            var trong = Chay("-", "-"); Assert.Null(trong.Mt.Logo); Assert.Null(Kl(trong.Mt)); Assert.DoesNotContain(trong.C.BanSao, q => q.Ten == "Logo");
        }

        [Fact]
        public void SketchUp_va_CAD_cung_vi_tri()
        {
            var ct = Nha(h: 11000); (ct.KienTruc ??= new KienTruc()).MauMatTien = MauMatTien.KhungCong;
            var m = Dung(ct); var mt = MatTien.Dung(m, Chuan)!; var c = DungCanh.Dung(m);
            Assert.Equal(mt.Lam.Count, c.BanSao.Count(b => b.Ten == "Lam nhôm"));
            var kh = Assert.Single(c.BanSao, b => b.Ten == "Khung cổng");
            var d = kh.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Select(kh.Ra).Select(p => mt.Ra.Y != 0 ? p.X : p.Y).ToList();
            Assert.Equal(mt.Khung.S0, d.Min(), 1); Assert.Equal(mt.Khung.S1, d.Max(), 1);
            Assert.True(mt.LogoTrongKhung);
        }

        [Theory]
        [InlineData(MauMatTien.VachKinh)]
        [InlineData(MauMatTien.MangCheo)]
        public void Hai_mau_moi_cung_hinh_o_CAD_SketchUp_va_khoi_luong(MauMatTien kieu)
        {
            var ct = Nha(); ct.KienTruc ??= new KienTruc(); ct.KienTruc.MauMatTien = kieu; ct.KienTruc.MauVienMatTien = "đỏ";
            ct = DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!;
            var m = Dung(ct); var mt = MatTien.Dung(m, Chuan)!; Assert.Equal(kieu, mt.Mau);
            var c = DungCanh.Dung(m); var kh = Assert.Single(c.BanSao, b => b.Ten == "Khung cổng");
            var d = kh.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Select(kh.Ra).ToList(); var s = d.Select(p => mt.Ra.Y != 0 ? p.X : p.Y).ToList();
            Assert.Equal(mt.Khung.S0, s.Min(), 1); Assert.Equal(mt.Khung.S1, s.Max(), 1); Assert.Equal(mt.Khung.Z1, d.Max(p => p.Z), 1);
            Assert.Equal(mt.Do.Count, c.BanSao.Count(b => b.Ten == "Nắp đố")); Assert.Equal(mt.LamCheo.Count, c.BanSao.Count(b => b.Ten == "Lam chéo"));
            Assert.Equal((176, 52, 46), c.VatLieu[kh.Khuon.Khoi[0].VatLieu] is var v ? (v.R, v.G, v.B) : default);
            Assert.All(mt.KhoiLuong(), q => Assert.True(q.GiaTri > 0, q.MoTa));
            Assert.True(kieu == MauMatTien.VachKinh ? mt.Do.Count > 10 : mt.LamCheo.Count > 2 && mt.Nga > 1200);
        }

        /// <summary>Tháp góc: tháp cao hơn mái, kính chữ L liền từ nền lên băng ngang; SketchUp, khối lượng cùng hình; kính là cửa thật của mô hình.</summary>
        [Theory]
        [InlineData("T36-9-12-20T")]
        [InlineData("T3T-60x90")]
        public void Thap_goc_kinh_chu_L_cung_hinh_moi_noi(string ma)
        {
            var ct = DungTuThongSo.Dung(ThuVienMau.MacDinh().Mau.Single(q => q.Ma == ma).ThongSo).CongTrinh; (ct.KienTruc ??= new KienTruc()).MauMatTien = MauMatTien.ThapGoc;
            ct = DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!;
            var m = Dung(ct); var mt = MatTien.Dung(m, Chuan)!; Assert.Equal(MauMatTien.ThapGoc, mt.Mau);
            Assert.True(mt.Khung.Z1 > (m.KienTruc.Mai.ChanMai?.ZDinh ?? m.KienTruc.Mai.CaoDoDinhCot) && mt.Khung.Z1 > mt.ZDaiMai + 800);
            Assert.InRange(mt.RongChan, 1200, 3000); Assert.InRange(mt.LamNgang.Count, 3, 6);
            // Dải kính đứng sát tháp, từ sát nền tới băng ngang.
            var (c0, c1) = mt.Chan(mt.Ben, 0); double sat = mt.Ben > 0 ? c0 - 50 : c1 + 50;
            double Z(CuaDinhVi c) => (c.Tang > 1 ? m.KienTruc.NhieuTang!.ZTang(c.Tang) : 0) + c.CaoDoBau;
            var dung = m.KienTruc.Cua.Where(c => c.VatLieu == BoTriKienTruc.VatLieuKinhMatTien && c.Rong == 1600 && Math.Abs((mt.Ra.Y != 0 ? c.Tam.X : c.Tam.Y) + mt.Ben * 800 - sat) < 1).OrderBy(Z).ToList();
            Assert.True(dung.Count >= 3 && Z(dung[0]) < 150 && Math.Abs(Z(dung[^1]) + dung[^1].Cao + 50 - mt.Nen.Z1) < 1);
            Assert.All(dung.Zip(dung.Skip(1), (a, b) => Z(b) - Z(a) - a.Cao), h => Assert.InRange(h, 90, 2500));
            Assert.All(mt.LamNgang, l => Assert.DoesNotContain(m.KienTruc.Cua.Where(c => c.Tuong?.Truc == mt.Truc), c => { double s = mt.Ra.Y != 0 ? c.Tam.X : c.Tam.Y; return l.Cat(new MatTien.O(s - c.Rong / 2, s + c.Rong / 2, Z(c), Z(c) + c.Cao)); }));
            var sk = DungCanh.Dung(m);
            Assert.Equal(mt.LamNgang.Count, sk.BanSao.Count(b => b.Ten == "Lam ngang"));
            var kh = Assert.Single(sk.BanSao, b => b.Ten == "Khung cổng"); var d = kh.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Select(kh.Ra).ToList();
            Assert.Equal(mt.Khung.Z1, d.Max(p => p.Z), 1); Assert.Equal(mt.Khung.S1 - mt.Khung.S0, d.Max(p => mt.Ra.Y != 0 ? p.X : p.Y) - d.Min(p => mt.Ra.Y != 0 ? p.X : p.Y), 1);
            Assert.Contains(mt.KhoiLuong(), q => q.MoTa.Contains("tháp góc")); Assert.Contains(mt.KhoiLuong(), q => q.MoTa.Contains("lam nhôm hộp ngang"));
            Assert.All(mt.KhoiLuong(), q => Assert.True(q.GiaTri > 0, q.MoTa));
        }

        [Fact]
        public void Tuong_doc_nha_xen_ke_theo_buoc_cot_va_ton_trong_mau_da_chon()
        {
            var ct = Nha(); var m = Dung(ct); var mang = TuongXenKe.Mang(m, "A");
            Assert.Equal(m.LuoiTruc.TrucNgangChinh.Count() - 1, mang.Count);
            Assert.All(mang.Skip(1).Zip(mang, (a, b) => (a, b)), q => Assert.True(q.a.Dam != q.b.Dam && Math.Abs(q.a.X0 - q.b.X1) < 1));
            Assert.Contains(DungCanh.Dung(m).VatLieu.Keys, k => k.Contains("mảng đậm"));
            foreach (var w in m.KienTruc.Tuong) w.MaMauTren = "xanh ngọc";
            Assert.Empty(TuongXenKe.Mang(m, "A"));
            KichThuocCoBan.DatXenKe(ct, false);
            Assert.Empty(TuongXenKe.Mang(Dung(ct), "A"));
        }

        [Fact]
        public void Canh_quan_chi_co_khi_bat()
        {
            var ct = Nha();
            Assert.DoesNotContain(DungCanh.Dung(Dung(ct)).BanSao, b => b.Nhan == "Cảnh quan");
            (ct.KienTruc ??= new KienTruc()).CanhQuan = true;
            var c = DungCanh.Dung(Dung(ct));
            Assert.DoesNotContain(c.BanSao, b => b.Ten.StartsWith("Xe tải"));
            foreach (var ten in new[] { "Người", "Đường", "Đường nội bộ" }) Assert.Contains(c.BanSao, b => b.Nhan == "Cảnh quan" && b.Ten == ten);
            // Hàng rào, nhà bảo vệ, cổng theo mô hình mẫu, ở tag riêng.
            var rao = c.BanSao.Where(b => b.Nhan == "Hàng rào, nhà bảo vệ").ToList();
            foreach (var ten in new[] { "Trụ rào", "Hoa sắt hàng rào", "Nhà bảo vệ", "Cổng xếp", "Logo biển cổng" }) Assert.Contains(rao, b => b.Ten == ten);
            var tru = rao.Where(b => b.Ten == "Trụ rào").Select(b => b.Goc).ToList();
            Assert.Equal(tru.Count, tru.Select(p => (Math.Round(p.X / 100), Math.Round(p.Y / 100))).Distinct().Count());
            // Rào, nhà bảo vệ, cổng không chạm nhà xưởng.
            var n = Dung(ct).KienTruc.Nen; const double ho = 5000;
            Assert.All(rao.SelectMany(b => b.Khuon.Khoi.SelectMany(k => k.Mat).SelectMany(f => f.Vong).Select(b.Ra)), p => Assert.False(p.X > n.XMin - ho && p.X < n.XMax + ho && p.Y > n.YMin - ho && p.Y < n.YMax + ho));
            // Mỗi loại bề mặt một vật liệu riêng để chỉnh trong D5; có vân, độ nhám trong tệp Ruby.
            var rb = GhiRuby.Ghi(c);
            foreach (var vl in new[] { "Đường nhựa", "Cỏ", "Hàng rào – hoa sắt thép sơn đen", "Nhà bảo vệ – tường sơn trắng" }) Assert.Contains(vl, c.VatLieu.Keys);
            Assert.Contains("['nhua_duong','/9j/", rb); Assert.Contains("roughness_factor", rb);
            Assert.True(TinhChatVatLieu.Tra("Kính trong").Nham < 0.1 && TinhChatVatLieu.Tra("Nắp đố vách kính").Nham > 0.2);
        }

        [Theory]
        [InlineData(MauMatTien.VachKinh, "T3T-30x54", 3, 2)]
        [InlineData(MauMatTien.MangCheo, "T3T-30x54", 3, 2)]
        [InlineData(MauMatTien.VachKinh, "T3T-60x90", 5, 3)]
        [InlineData(MauMatTien.MangCheo, "T3T-60x90", 5, 3)]
        [InlineData(MauMatTien.KhungCong, "T3T-30x54", 3, 2)]
        [InlineData(MauMatTien.FullKinh, "T3T-30x54", 3, 2)]
        [InlineData(MauMatTien.FullKinh, "T3T-60x90", 5, 3)]
        [InlineData(MauMatTien.FullKinh, "B3T-60x90", 7, 3)]
        [InlineData(MauMatTien.VachKinh, "B3T-60x90", 7, 3)]
        [InlineData(MauMatTien.MangCheo, "B3T-60x90", 7, 3)]
        public void Nha_mau_3_tang_cua_kinh_mat_tien_du_van_phong_WC_thang(MauMatTien kieu, string ma, int soPhong, int soThang)
        {
            var ct = DungTuThongSo.Dung(ThuVienMau.MacDinh().Tim(ma)!.ThongSo).CongTrinh; ct.KienTruc!.MauMatTien = kieu;
            var kq = DungMoHinh.Dung(ct); var m = kq.MoHinh!; var kt = m.KienTruc;
            // Khung BTCT toàn khối dài 90 m không có khe nhiệt: phần mềm phải cảnh báo, ngoài ra không cảnh báo gì khác.
            var canhBao = kq.ThongBao.Where(t => t.MucDo != NhaXuong.Core.KiemTra.MucDo.ThongTin).Select(t => t.DuongDan).ToList();
            Assert.Equal(ma.StartsWith("B") ? new[] { "khoiNha.kheNhiet", "khoiNha.nhip" } : new string[0], canhBao);
            var mt = MatTien.Dung(m, Chuan)!; Assert.Equal(kieu, mt.Mau); Assert.Equal("1", mt.Truc);
            // Mặt tiền: cửa kính mở ra ngoài, không còn cửa cuốn; cửa cuốn ở hông và phía sau.
            var cuaLoiVao = kt.Cua.Where(c => c.LaLoiVao && c.LaCuaDi).ToList(); Assert.InRange(cuaLoiVao.Count, 1, 2); var loiVao = cuaLoiVao[0]; var cum = kt.GopLoiVao()!;
            Assert.True(loiVao.HaiCanh && loiVao.HuongMo == HuongMoCua.RaNgoai && loiVao.Tuong!.Truc == "1");
            Assert.DoesNotContain(kt.Cua, c => c.LaCuaXe && c.Tuong!.Truc == "1");
            Assert.Contains(kt.Cua, c => c.LaCuaXe && c.Tuong!.Ngang); Assert.Contains(kt.Cua, c => c.LaCuaXe && !c.Tuong!.Ngang);
            Assert.Contains(PhuKienMau.Canopy(m, Chuan), c => (c.Tam - cum.Tam).DoDai < 1 && c.Dai > cum.Rong + 1000 && c.Vuon > 3000);
            for (int t = 1; t <= 3; t++)
            {
                Assert.Equal(soPhong, kt.Phong.Count(p => p.Tang == t && !p.LaWc && p.DienTich > 40));
                Assert.Contains(kt.Phong, p => p.Tang == t && p.Ten == "WC NAM"); Assert.Contains(kt.Phong, p => p.Tang == t && p.Ten == "WC NỮ");
                Assert.Equal(soThang, kt.Cua.Count(c => c.Tang == t && c.ChiuLua != "" && c.GanBuongThang));
            }
            // Lối vào không lặp lên tầng trên; mặt đứng CAD và SketchUp đều có cửa.
            Assert.All(kt.Cua.Where(c => c.LaLoiVao), c => Assert.Equal(1, c.Tang));
            Assert.Contains(DungCanh.Dung(m).BanSao, b => b.Nhan == "Cửa" && b.Ten.StartsWith(loiVao.Ma + " "));
        }

        [Theory]
        [InlineData(MauMatTien.VachKinh)]
        [InlineData(MauMatTien.MangCheo)]
        public void Mat_tien_nha_3_tang_logo_ben_phai_cua_chinh_co_mai_don_lon(MauMatTien kieu)
        {
            var ct = DungTuThongSo.Dung(ThuVienMau.MacDinh().Tim("B3T-60x90")!.ThongSo).CongTrinh; ct.KienTruc!.MauMatTien = kieu;
            var m = DungMoHinh.Dung(ct).MoHinh!; var mt = MatTien.Dung(m, Chuan)!; var n = m.KienTruc.Nen;
            // Mặt tiền trục 1 nhìn theo +X: bên phải là phía Y nhỏ. Logo sát góc phải, trên mọi cửa.
            double giua = (n.YMin + n.YMax) / 2;
            Assert.True(mt.Logo!.Value.S1 < giua && mt.Logo.Value.S0 - n.YMin < 2000 && mt.Logo.Value.Cao >= 2000);
            // Hai bộ cửa hai cánh, cụm cửa vẫn cân giữa ô cột.
            Assert.Equal(2, m.KienTruc.Cua.Count(c => c.LaLoiVao && c.LaCuaDi));
            var cum = m.KienTruc.GopLoiVao()!; Assert.Equal(giua, cum.Tam.Y, 0);
            var mai = PhuKienMau.Canopy(m, Chuan).Single(c => (c.Tam - cum.Tam).DoDai < 1); Assert.Equal(4, mai.Treo.Count); Assert.True(mai.Dai > 8000);
            Assert.All(mai.Treo, t => Assert.True(Math.Abs(t.Duoi.Doc) < mai.Dai / 2 && t.Duoi.Ra < mai.Vuon && t.Tren.Z > mai.ZDay));
            if (kieu == MauMatTien.VachKinh) { Assert.Equal(2, mt.Tru.Count); Assert.NotEmpty(mt.Lam); }
            Assert.Empty(KiemTraBanVe.KiemTra(MatDungTien(m, mt), Chuan));
        }

        /// <summary>Full kính: kính phủ từ nền lên mái ở cả nhà văn phòng và nhà xưởng; mái đón, logo, lối vào từ trên cao còn đủ.</summary>
        [Theory]
        [InlineData("VP")]
        [InlineData("B3T-60x90")]
        [InlineData("T3T-30x54")]
        [InlineData("1T")]
        public void Full_kinh_phu_kin_mat_tien(string ma)
        {
            CongTrinh Moi() => ma == "VP" ? DungTuThongSo.Dung(new ThongSoNhanh { NhaVanPhong = true }).CongTrinh : ma == "1T" ? Nha(h: 11000) : DungTuThongSo.Dung(ThuVienMau.MacDinh().Tim(ma)!.ThongSo).CongTrinh;
            var ct = Moi(); var chon = KichThuocCoBan.CacMatTien(ct).Single(q => q.Mau == MauMatTien.FullKinh); Assert.Contains("ull kính", chon.Ten);
            var cu = Dung(ct).KienTruc; KichThuocCoBan.ChonMatTien(ct, chon.Mau);
            ct = DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!; Assert.True(KichThuocCoBan.LaFullKinh(ct));
            var kq = DungMoHinh.Dung(ct); var m = kq.MoHinh!; var kt = m.KienTruc; var mt = MatTien.Dung(m, Chuan)!; Assert.Equal(MauMatTien.FullKinh, mt.Mau);
            Assert.DoesNotContain(kq.ThongBao, t => t.MucDo != NhaXuong.Core.KiemTra.MucDo.ThongTin && t.DuongDan.Contains("kienTruc"));
            // Viền phủ hết bề ngang nhà, từ cốt sân tới đỉnh tường.
            bool theoX = mt.Ra.Y != 0; double dai = theoX ? kt.Nen.XMax - kt.Nen.XMin : kt.Nen.YMax - kt.Nen.YMin;
            Assert.True(mt.Khung.Rong > dai - 10 && mt.Khung.Z1 > ct.KhoiNha.CaoDoDinhCot - 100 && mt.Nen.Z0 <= 0, $"rộng {mt.Khung.Rong}/{dai}, đỉnh {mt.Khung.Z1}/{ct.KhoiNha.CaoDoDinhCot}");
            // Kính thật chiếm quá nửa mặt tiền, tầng nào cũng có; không dùng ô mở rộng để che lên cửa.
            var kinh = kt.Cua.Where(c => c.Tuong?.Truc == mt.Truc && c.VatLieu.StartsWith("Vách kính mặt tiền")).ToList();
            Assert.True(kinh.Sum(c => c.Rong * c.Cao) > 0.5 * dai * ct.KhoiNha.CaoDoDinhCot);
            for (int t = 1; t <= (ct.KhoiNha.NhieuTang?.SoTang ?? 1); t++) Assert.Contains(kinh, c => c.Tang == t);
            Assert.True(mt.Logo != null && mt.LogoTrongKhung); Assert.NotEmpty(mt.Lam); Assert.NotEmpty(mt.Do);
            var mai = PhuKienMau.Canopy(m, Chuan).Where(c => c.PhapTuyen.Nhan(mt.Ra) > 0.9).ToList(); Assert.NotEmpty(mai);
            if (kt.GopLoiVao() != null) Assert.Equal(4, mai.Single(c => (c.Tam - kt.GopLoiVao()!.Tam).DoDai < 1).Treo.Count);
            // Lam đứng gặp mái đón thì chạm mái, không dừng lơ lửng.
            foreach (var k in mai)
            {
                double s = theoX ? k.Tam.X : k.Tam.Y;
                foreach (var l in mt.Lam.Where(l => Math.Abs((l.S0 + l.S1) / 2 - s) < k.Dai / 2)) Assert.True(Math.Abs(l.Z0 - k.ZDay - Chuan.MatDung.CanopyCao) < 1 || Math.Abs(l.Z1 - k.ZDay) < 1, $"lam {l.Z0}-{l.Z1}, mái {k.ZDay}");
            }
            Assert.Equal(cu.Cua.Count(c => c.LaLoiVaoTrenCao), kt.Cua.Count(c => c.LaLoiVaoTrenCao));
            Assert.DoesNotContain(kt.Mai.Ong, o => !o.TrongNha && theoX && (mt.Ra.Y < 0 ? o.Y < 0 : o.Y > kt.Nen.YMax - 300));
            // Mặt đứng có mái đón, logo và không lỗi chữ; SketchUp, khối lượng cùng có.
            var to = MatDungTien(m, mt); Assert.Contains(to.ThucThe, t => t.Lop == "KT-CANOPY"); Assert.Empty(KiemTraBanVe.KiemTra(to, Chuan));
            var c3 = DungCanh.Dung(m); foreach (var ten in new[] { "Kính ốp mặt tiền", "Nắp đố", "Lam nhôm", "Logo" }) Assert.Contains(c3.BanSao, b => b.Ten == ten);
            Assert.Contains(mt.KhoiLuong(), k => k.MoTa.Contains("kính ốp") && k.GiaTri > 10);
        }

        [Fact]
        public void San_duong_co_bo_via_vach_ke_bai_do_xe_chua_chay()
        {
            var ct = DungTuThongSo.Dung(ThuVienMau.MacDinh().Tim("B3T-60x90")!.ThongSo).CongTrinh; ct.KienTruc!.CanhQuan = true;
            var m = DungMoHinh.Dung(ct).MoHinh!; var c = DungCanh.Dung(m); var cq = c.BanSao.Where(b => b.Nhan == "Cảnh quan").ToList();
            foreach (var ten in new[] { "Đường nội bộ", "Thảm cỏ", "Thảm cỏ quanh nhà", "Vỉa hè trước cổng", "Vạch người đi bộ", "Vạch ô đỗ", "Cột cờ", "Nhà để xe", "Đèn đường", "Biển bãi đỗ xe chữa cháy" }) Assert.Contains(cq, b => b.Ten == ten);
            Assert.Contains(cq, b => b.Khuon.Khoi.Any(k => k.Ten == "Bó vỉa"));
            // Bảng 16 QCVN 06:2022/BXD: 85 200–113 600 m3 không sprinkler cần 3/4 chu vi. Mép bãi cách tường 2–5 m.
            var bai = cq.Where(b => b.Ten == "Bãi đỗ xe chữa cháy").ToList(); var n = m.KienTruc.Nen;
            double dai = bai.Sum(b => b.Khuon.Khoi.SelectMany(k => k.Mat).SelectMany(f => f.Vong).Max(p => p.Y)), chuVi = 2 * (n.XMax - n.XMin + n.YMax - n.YMin);
            Assert.True(dai >= 0.75 * chuVi - 1, $"{dai} < 3/4 của {chuVi}");
            Assert.All(bai, b =>
            {
                var p = b.Khuon.Khoi.SelectMany(k => k.Mat).SelectMany(f => f.Vong).Select(b.Ra).ToList();
                double cach = p.Min(q => Math.Max(Math.Max(n.XMin - q.X, q.X - n.XMax), Math.Max(n.YMin - q.Y, q.Y - n.YMax)));
                Assert.InRange(cach, 2000, 5000); Assert.NotEmpty(b.Khuon.Con);
            });
        }

        [Theory]
        [InlineData("B3T-60x90")]
        [InlineData("T3T-30x54")]
        public void Xe_va_cay_dung_cho(string mau)
        {
            var ct = DungTuThongSo.Dung(ThuVienMau.MacDinh().Tim(mau)!.ThongSo).CongTrinh; ct.KienTruc!.CanhQuan = true;
            var m = DungMoHinh.Dung(ct).MoHinh!; var c = DungCanh.Dung(m); var cq = c.BanSao.Where(b => b.Nhan == "Cảnh quan").ToList(); var n = m.KienTruc.Nen;
            static List<Diem3> Diem(BanSaoSk b) => b.Khuon.Khoi.SelectMany(k => k.Mat).SelectMany(f => f.Vong).Select(b.Ra).ToList();
            (double X0, double Y0, double X1, double Y1) Bao(BanSaoSk b) { var p = Diem(b); return (p.Min(q => q.X), p.Min(q => q.Y), p.Max(q => q.X), p.Max(q => q.Y)); }
            var coMa = cq.Where(b => b.Ten.EndsWith("]")).ToList(); if (mau == "B3T-60x90") Assert.Contains(coMa, b => b.Ten.StartsWith("Xe")); Assert.Contains(coMa, b => b.Ten.StartsWith("Cây")); Assert.Contains(coMa, b => b.Ten.StartsWith("Bụi"));
            // Mã trong ngoặc vuông phải có tệp mẫu cho trang quay video.
            Assert.All(coMa, b => Assert.NotNull(MauXeCay.Tep(b.Ten.Substring(b.Ten.IndexOf('[') + 1).TrimEnd(']'))));
            var xe = coMa.Where(b => b.Ten.StartsWith("Xe")).Select(Bao).ToList(); var cay = coMa.Where(b => b.Ten.StartsWith("Cây")).ToList();
            static bool Cat((double X0, double Y0, double X1, double Y1) a, (double X0, double Y0, double X1, double Y1) b) => a.X0 < b.X1 && b.X0 < a.X1 && a.Y0 < b.Y1 && b.Y0 < a.Y1;
            for (int i = 0; i < xe.Count; i++) for (int j = i + 1; j < xe.Count; j++) Assert.False(Cat(xe[i], xe[j]));
            // QCVN 06:2022/BXD, 6.2.7: cây không lấn bãi đỗ xe chữa cháy, không đứng giữa bãi và nhà; không chạm nhà để xe, đèn, xe.
            var tranh = cq.Where(b => b.Ten is "Bãi đỗ xe chữa cháy" or "Nhà để xe" or "Đèn đường" or "Cột cờ").Select(b => (Ten: b.Ten, H: Bao(b))).Concat(xe.Select(h => (Ten: "Xe", H: h))).Append((Ten: "Nhà", H: (n.XMin - 6000, n.YMin - 6000, n.XMax + 6000, n.YMax + 6000))).ToList();
            Assert.All(cay, b => Assert.All(tranh, t => Assert.False(Cat(Bao(b), t.H), $"{b.Ten} tại {b.Goc.X:0}, {b.Goc.Y:0} chạm {t.Ten} {t.H}")));
            // Mặt lá phẳng tuyệt đối, nếu không SketchUp báo lỗi; tệp Ruby có ảnh lá nền trong.
            Assert.All(cay[0].Khuon.Khoi.Single(k => k.AnhTungMat).Mat, f => Assert.Equal(f.Vong[3], f.Vong[0] + (f.Vong[2] - f.Vong[1])));
            Assert.Contains("['la_cay','iVBOR", GhiRuby.Ghi(c));
        }

        [Fact]
        public void Mat_dung_nha_dai_180m_khong_chu_chong_nhau()
        {
            var m = Dung(DungTuThongSo.Dung(ThuVienMau.MacDinh().Tim("T3x24-7.5-19-3T")!.ThongSo).CongTrinh);
            for (int i = 0; i < m.KienTruc.MatDung.Count; i++)
                Assert.Empty(NhaXuong.Drawing.BoCuc.KiemTraBanVe.KiemTra(new MatDung(m, Chuan, new TuyChonMatBang { Ngay = "01/01/2027", KhoGiay = "A1" }, i).Tao(), Chuan));
        }

        [Fact]
        public void Nha_mot_tang_doi_cua_cuon_mat_tien_sang_hong()
        {
            var ct = Nha(); var cu = Dung(ct).KienTruc; ct.KienTruc!.CuaMatTien = CuaMatTien.CuaKinh;
            var m = Dung(ct); var truc = MatTien.Dung(m, Chuan)!.Truc;
            Assert.DoesNotContain(m.KienTruc.Cua, c => c.LaCuaXe && c.Tuong!.Truc == truc);
            Assert.Contains(m.KienTruc.Cua, c => c.LaCuaXe && c.Tuong!.Ngang);
            Assert.Equal(cu.Cua.Count(c => c.LaCuaXe), m.KienTruc.Cua.Count(c => c.LaCuaXe));
            // Người dùng kéo cửa đã dời sang gian khác thì theo người dùng.
            var g = m.KienTruc.Cua.First(c => c.LaCuaXe && c.Tuong!.Ngang).GianGoc!.Value;
            ct.KienTruc.DoiCuaCuon.Add(new DoiCuaCuonKhaiBao { Truc = g.Truc, TuTruc = g.TuTruc, SangTruc = "B", SangTuTruc = "2" });
            Assert.Contains(Dung(ct).KienTruc.Cua, c => c.LaCuaXe && c.Tuong!.Truc == "B" && c.GianGoc == g);
        }

        [Fact]
        public void Nguoi_dung_tu_khai_vung_op_thi_giu_theo_nguoi_dung()
        {
            var ct = Nha(); string truc = MatTien.Dung(Dung(ct), Chuan)!.Truc;
            ct.KienTruc!.OpTrangTri.Add(new OpTrangTriKhaiBao { Truc = truc, TuCao = 6000, DenCao = 7000 });
            Assert.Null(MatTien.Dung(Dung(ct), Chuan));
        }

        [Fact]
        public void Mai_hien_khong_tho_qua_goc_nha()
        {
            var m = Dung(DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau5_btct_2tang_78x33.json")).CongTrinh!); var n = m.KienTruc.Nen;
            Assert.All(PhuKienMau.Canopy(m, Chuan).Where(c => c.PhapTuyen.X != 0), c => Assert.True(c.Tam.Y - c.Dai / 2 >= n.YMin - 1 && c.Tam.Y + c.Dai / 2 <= n.YMax + 1));
        }
    }
}
