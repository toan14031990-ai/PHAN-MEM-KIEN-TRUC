using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.UngDung;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Cùng thông số thì hộp thoại / AutoCAD (LapBoBanVe) và dòng lệnh, tệp gộp (XepHoSo trực tiếp) phải ra cùng một bộ bản vẽ kiến trúc;
    /// buồng thang đúng mẫu với nhiều bước cột, chiều cao tầng; chữ tiêu đề đúng cỡ.</summary>
    public class HaiDuongXuatTests
    {
        private static CongTrinh Doc(string tep) => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;

        private static BeMatGhiLai Phat(BoHoSo bo, ChuanBanVe c)
        {
            var be = new BeMatGhiLai();
            new TrinhPhatVe(be).PhatHoSo(bo, c);
            return be;
        }

        private static BoHoSo BoCuaHopThoai(CongTrinh ct, bool ketCau, out MoHinhDaDung m)
        {
            var kq = LapBoBanVe.Lap(ct, new TuyChonVe { Ngay = "01/01/2027", BoKetCau = ketCau });
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            m = kq.MoHinh!;
            return kq.Bo.Single(b => b.Ten == "KT").Bo;
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau5_btct_2tang_78x33.json")]
        public void HopThoai_VaDongLenh_CungMotBoBanVe(string tep)
        {
            var c = ChuanBanVe.MacDinh();
            var a = Phat(BoCuaHopThoai(Doc(tep), false, out _), c);
            var ch = CauHinhHoSo.MacDinh(); ch.KhoGiay = "A3";
            var b = Phat(new XepHoSo(DungMoHinh.Dung(Doc(tep)).MoHinh!, c, ch, null, "01/01/2027").Tao(), c);
            Assert.Equal(b.Layout, a.Layout);
            Assert.Equal(b.Lenh, a.Lenh);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ChonThemBoKetCau_KeoVanTheoMau_CoBuLong(bool cauTruc)
        {
            CongTrinh Ct()
            {
                var x = Doc("mau5_btct_2tang_78x33.json");
                if (cauTruc)
                {
                    x = Doc("mau3_btct_18x54_van_phong.json");
                    if (x.CauTruc.Count == 0) x.CauTruc.Add(Doc("mau1_thep_1nhip_24x72.json").CauTruc.First());
                }
                return x;
            }
            var c = ChuanBanVe.MacDinh();
            var khong = Phat(BoCuaHopThoai(Ct(), false, out var m), c);
            var co = Phat(BoCuaHopThoai(Ct(), true, out _), c);
            Assert.True(m.KienTruc.Mai.KetCau.KeoThep);
            List<string> Khoi(BeMatGhiLai be) => be.Lenh.Where(l => l.Loai == "Chen" && l.NoiDung!.StartsWith("NX_KEO", StringComparison.Ordinal)).Select(l => l.NoiDung!).OrderBy(x => x).ToList();
            Assert.Contains(Khoi(khong), k => k.StartsWith("NX_KEO_NOI", StringComparison.Ordinal));
            Assert.Equal(Khoi(khong), Khoi(co));
            // Ghi chú xà gồ như nhau, không rơi về dầm mái bê tông.
            Assert.DoesNotContain(co.Lenh, l => l.Loai == "Chu" && l.NoiDung!.ToUpperInvariant().Contains("DẦM MÁI BTCT"));
            int XaGo(BeMatGhiLai be) => be.Lenh.Count(l => l.Loai == "Chu" && l.NoiDung!.Contains("Z200"));
            Assert.True(XaGo(co) > 0);
            Assert.Equal(XaGo(khong), XaGo(co));
        }

        [Fact]
        public void KeoNguoiDungNhapTay_VanVeDamBeTong_SauKhiThietKe()
        {
            var ct = Doc("mau5_btct_2tang_78x33.json");
            ct.KetCau = new KetCauKhaiBao { Keo = new TietDienIKhaiBao { B = 300, H = 900 } };
            Assert.False(DungMoHinh.Dung(ct).MoHinh!.KienTruc.Mai.KetCau.KeoThep);
            var co = Phat(BoCuaHopThoai(ct, true, out _), ChuanBanVe.MacDinh());
            Assert.DoesNotContain(co.Lenh, l => l.Loai == "Chen" && l.NoiDung!.StartsWith("NX_KEO_NOI", StringComparison.Ordinal));
        }

        [Fact]
        public void ToA3_ChuTieuDeDung3_5_KeCaTenDai()
        {
            var bo = BoCuaHopThoai(Doc("mau5_btct_2tang_78x33.json"), false, out _);
            foreach (var to in bo.ToDanhSo)
            {
                var chu = to.Giay.ThucThe.OfType<Chu>().Where(t => t.ThuocKhungTen || t.VaiTro == VaiTroChu.KhungTen || t.VaiTro == VaiTroChu.TieuDe).ToList();
                var tieuDe = chu.Where(t => Math.Abs(t.ChieuCao - 3.5) < 0.01).ToList();
                Assert.True(tieuDe.Any(), to.KyHieu + " không có chữ tiêu đề 3,5");
                Assert.True(chu.All(t => t.ChieuCao < 1.51 || Math.Abs(t.ChieuCao - 3.5) < 0.01), to.KyHieu + ": " + string.Join(", ", chu.Select(t => t.ChieuCao).Distinct()));
                string ten = string.Join(" ", tieuDe.Where(t => t.VaiTro == VaiTroChu.KhungTen).OrderByDescending(t => t.ViTri.Y).Select(t => t.NoiDung));
                Assert.Equal(to.Ten, ten);
            }
        }

        [Theory]
        [InlineData(78000, 9500, 33000, 6000)]   // như bản vẽ mẫu: thang song song tường ngoài
        [InlineData(55000, 5000, 45000, 6000)]
        [InlineData(60000, 6000, 45000, 4500)]
        [InlineData(75000, 7500, 36000, 3600)]
        [InlineData(72000, 6000, 33000, 9000)]   // tầng cao: thang nhiều vế gấp khúc trong cùng buồng
        [InlineData(30000, 6000, 33000, 6000)]
        [InlineData(80000, 8000, 60000, 7200)]
        [InlineData(48000, 4000, 33000, 4500)]   // bước mong muốn quá hẹp: tự nới
        public void BuongThang_SatTuongNgoai_KinBonPhia_KhongVuongCot(double dai, double buoc, double rong, double cao)
        {
            var ct = Doc("mau5_btct_2tang_78x33.json");
            ct.KhoiNha.ChiaBuoc!.ChieuDaiTong = dai; ct.KhoiNha.ChiaBuoc.BuocMongMuon = buoc;
            ct.KhoiNha.ChieuRong = rong; ct.KhoiNha.NhieuTang!.ChieuCaoTang = new List<double> { cao };
            ct.KhoiNha.CaoDoDinhCot = 2 * cao + 1000;
            var d = DungMoHinh.Dung(ct);
            Assert.True(d.ThanhCong, string.Join("\n", d.ThongBao));
            Assert.DoesNotContain(d.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan.Contains("loiLenCao"));
            var kt = d.MoHinh!.KienTruc;
            var buong = kt.NhieuTang!.Buong.Where(b => !b.LaThangMay).ToList();
            Assert.Equal(2, buong.Count);
            double R = d.MoHinh!.LuoiTruc.TrucDocChinh.Max(t => t.ToaDo);
            foreach (var b in buong)
            {
                bool duoi = b.Y0 < R / 2;
                var tn = kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.Ngang).OrderBy(w => Math.Abs(w.Dau.Y - (duoi ? b.Y0 : b.Y1))).First();
                double mat = tn.Dau.Y; // tường ngoài
                Assert.InRange(Math.Abs((duoi ? b.Y0 : b.Y1) - mat), 0, 300);
                // Ba phía còn lại có vách riêng hoặc tường hồi.
                bool CoTuongX(double x) => kt.Tuong.Any(w => !w.Ngang && Math.Abs(w.Dau.X - x) < 330 && Math.Min(w.Dau.Y, w.Cuoi.Y) < b.Y0 + 330 && Math.Max(w.Dau.Y, w.Cuoi.Y) > b.Y1 - 330);
                Assert.True(CoTuongX(b.X0) && CoTuongX(b.X1), b.Ma + " hở bên");
                Assert.Contains(kt.Tuong, w => w.Loai == LoaiTuong.VachNgan && w.Ngang && Math.Abs(w.Dau.Y - (duoi ? b.Y1 : b.Y0)) < 330 && Math.Min(w.Dau.X, w.Cuoi.X) < b.X0 + 330 && Math.Max(w.Dau.X, w.Cuoi.X) > b.X1 - 330);
                // Không cột nào nằm trong vùng vế thang và chiếu tới (cột góc nhà chỉ được chạm góc buồng thang).
                foreach (var q in d.MoHinh!.Cot)
                {
                    double cx = Math.Min(b.X1 - 220, q.X + q.KichThuocX / 2) - Math.Max(b.X0 + 220, q.X - q.KichThuocX / 2);
                    double cy = Math.Min(b.Y1 - 220, q.Y + q.KichThuocY / 2) - Math.Max(b.Y0 + 220, q.Y - q.KichThuocY / 2);
                    if (cx < 1 || cy < 1) continue;
                    Assert.True(q.X - q.KichThuocX / 2 < b.X0 + 700 || q.X + q.KichThuocX / 2 > b.X1 - 700, $"{b.Ma}: cột {q.X:0},{q.Y:0} trong buồng thang");
                    Assert.True(cx <= 610 && cy <= 610);
                }
                // Tầng 1: một cửa từ sàn, một cửa ra ngoài, hai cửa gần nhau (cùng chiếu tới).
                var cua = kt.Cua.Where(x => x.Tang == 1 && x.Loai == LoaiCua.CuaThoatHiem && x.Tam.X > b.X0 - 300 && x.Tam.X < b.X1 + 300 && x.Tam.Y > b.Y0 - 400 && x.Tam.Y < b.Y1 + 400).ToList();
                Assert.Equal(2, cua.Count);
                Assert.Single(cua, x => x.Tuong!.Loai == LoaiTuong.BaoChe);
                Assert.Single(cua, x => x.Tuong!.Loai == LoaiTuong.VachNgan);
                Assert.Equal(cua[0].Tam.X, cua[1].Tam.X, 0);
                // Thang nằm dọc tường ngoài, lọt trong một bước cột (ở góc nhà tới tường hồi).
                Assert.True(b.X1 - b.X0 > b.Y1 - b.Y0, b.Ma + " phải nằm dọc tường ngoài");
                Assert.DoesNotContain(d.MoHinh!.LuoiTruc.TrucNgangChinh, t => t.ToaDo > b.X0 + 400 && t.ToaDo < b.X1 - 400);
            }
            var deu = d.MoHinh!.BuocCot.Skip(1).Take(d.MoHinh.BuocCot.Count - 2).ToList();
            Assert.All(deu, x => Assert.Equal(dai / d.MoHinh.BuocCot.Count, x, 3));
            Assert.True(deu[0] >= buoc - 1);
            Assert.Equal(deu[0] > dai / Math.Round(dai / buoc) + 1, d.ThongBao.Any(t => t.MucDo == MucDo.CanhBao && t.NoiDung.Contains("tự nới")));
        }

        [Fact]
        public void NhapDanhSachBuocNho_GiuNguyen_CanhBaoVaDeXuatBuoc_ThangVanDocTuong()
        {
            var ct = Doc("mau5_btct_2tang_78x33.json");
            ct.KhoiNha.ChiaBuoc = null; ct.KhoiNha.BuocCot = Enumerable.Repeat(6000.0, 12).ToList();
            var d = DungMoHinh.Dung(ct);
            Assert.All(d.MoHinh!.BuocCot, x => Assert.Equal(6000, x));
            Assert.Equal(2, d.ThongBao.Count(t => t.MucDo == MucDo.CanhBao && t.DuongDan.EndsWith("loiLenCao") && t.NoiDung.Contains("9 bước")));
            Assert.All(d.MoHinh.KienTruc.NhieuTang!.Buong, b => Assert.True(b.X1 - b.X0 > b.Y1 - b.Y0));
        }

        [Fact]
        public void NhaMotTang_KhongNoiBuocCot()
        {
            var ct = Doc("mau5_btct_2tang_78x33.json"); ct.KhoiNha.NhieuTang = null; ct.KhoiNha.ChiaBuoc!.BuocMongMuon = 6000;
            Assert.Equal(13, DungMoHinh.Dung(ct).MoHinh!.BuocCot.Count);
        }
    }
}
