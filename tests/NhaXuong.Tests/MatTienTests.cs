using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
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
            int co = 0; var moiLoi = new List<string>();
            foreach (var mau in ThuVienMau.MacDinh().Mau)
            {
                var m = Dung(DungTuThongSo.Dung(mau.ThongSo).CongTrinh);
                if (MatTien.Dung(m, Chuan) is not { } mt) continue;
                co++;
                var k = mt.Khung; bool theoX = mt.Ra.Y != 0;
                var cua = m.KienTruc.Cua.Where(c => c.Tuong is { Loai: LoaiTuong.BaoChe } w && w.Truc == mt.Truc).ToList();
                foreach (var c in cua)
                {
                    double s = theoX ? c.Tam.X : c.Tam.Y;
                    foreach (var chan in new[] { k.S0, k.S1 - MatTien.VienRong })
                        Assert.False(s - c.Rong / 2 < chan + MatTien.VienRong && s + c.Rong / 2 > chan, $"{mau.Ma}: chân khung che cửa {c.Ma}");
                    if (mt.Logo is { } g && c.Tang == 1)
                        Assert.False(g.Cat(new MatTien.O(s - c.Rong / 2, s + c.Rong / 2, c.CaoDoBau, c.CaoDoBau + c.Cao)), $"{mau.Ma}: logo che cửa {c.Ma}");
                }
                Assert.All(mt.Lam, l => Assert.True(l.S0 >= mt.Nen.S0 && l.S1 <= mt.Nen.S1 && l.Z1 <= mt.Nen.Z1 + 1));
                Assert.All(mt.DaiOp, d => Assert.True(d.S1 <= k.S0 + 1 || d.S0 >= k.S1 - 1));
                var loi = KiemTraBanVe.KiemTra(MatDungTien(m, mt), Chuan);
                // Chỉ tính lỗi do trang trí gây ra: tờ cùng nhà khi bỏ tích là mốc so.
                var ctTat = DungTuThongSo.Dung(mau.ThongSo).CongTrinh; KichThuocCoBan.DatMatTien(ctTat, false);
                loi = loi.Except(KiemTraBanVe.KiemTra(MatDungTien(Dung(ctTat), mt), Chuan)).ToList();
                moiLoi.AddRange(loi.Select(l => mau.Ma + ": " + l));
            }
            Assert.True(moiLoi.Count == 0, string.Join("\n", moiLoi));
            Assert.True(co >= 8, $"chỉ {co} mẫu có trang trí mặt tiền");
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

        [Fact]
        public void SketchUp_va_CAD_cung_vi_tri()
        {
            var m = Dung(Nha(h: 11000)); var mt = MatTien.Dung(m, Chuan)!; var c = DungCanh.Dung(m);
            Assert.Equal(mt.Lam.Count, c.BanSao.Count(b => b.Ten == "Lam nhôm"));
            var kh = Assert.Single(c.BanSao, b => b.Ten == "Khung cổng");
            var d = kh.Khuon.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Select(kh.Ra).Select(p => mt.Ra.Y != 0 ? p.X : p.Y).ToList();
            Assert.Equal(mt.Khung.S0, d.Min(), 1); Assert.Equal(mt.Khung.S1, d.Max(), 1);
            Assert.True(mt.LogoTrongKhung);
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
