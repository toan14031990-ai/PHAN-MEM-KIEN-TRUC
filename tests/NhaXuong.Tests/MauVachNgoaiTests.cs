using System;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.SongNgu;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.SketchUp;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Màu vách ngoài bấm chọn: tên trong bảng đọc ra đúng màu, một màu phủ cả bốn mặt, hai màu xen kẽ ở tường dọc, không chọn thì như trước.</summary>
    public class MauVachNgoaiTests
    {
        private static CongTrinh Nha(string? sang, string? dam, bool xenKe)
        {
            var ct = DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 48000, CaoDoDinhCot = 8000 }).CongTrinh;
            (ct.KienTruc ??= new KienTruc()).MauTuongSang = sang; ct.KienTruc.MauTuongDam = dam;
            KichThuocCoBan.DatXenKe(ct, xenKe);
            return ct;
        }
        private static MoHinhDaDung Dung(CongTrinh ct) => DungMoHinh.Dung(ct).MoHinh!;
        private static TuongDinhVi[] Vach(MoHinhDaDung m) => m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.LoaiTam != LoaiTamBaoChe.Khong).ToArray();

        [Fact]
        public void Bang_mau_moi_ten_mot_mau_rieng()
        {
            var mau = MauMatNgoai.BangChon.Select(MauMatNgoai.TheoTen).ToList();
            Assert.All(mau, c => Assert.NotNull(c));
            Assert.Equal(mau.Count, mau.Distinct().Count());
        }

        [Fact]
        public void Mau_tuy_y_ghi_thanh_ten_doc_duoc_va_doc_lai_dung_mau()
        {
            string ten = MauMatNgoai.TenTuyY(58, 105, 170);
            Assert.StartsWith("xanh dương", ten); Assert.EndsWith("(RGB 58-105-170)", ten);
            Assert.Equal((58, 105, 170), MauMatNgoai.TheoTen(ten));
            var (r, g, b) = MauMatNgoai.TheoTen("đỏ đậm")!.Value;
            Assert.Equal("đỏ đậm", MauMatNgoai.TenTuyY(r, g, b));
            Assert.Null(MauMatNgoai.TheoTen("RGB 300-1-1"));
        }

        [Fact]
        public void Mot_mau_phu_ca_bon_mat_ban_ve_va_mo_hinh_3D()
        {
            var m = Dung(Nha("xanh dương đậm", "cam", false));
            Assert.All(Vach(m), w => Assert.Equal("xanh dương đậm", w.MaMauTren));
            Assert.Equal(4, Vach(m).Select(w => w.Truc).Distinct().Count());
            var vl = DungCanh.Dung(m).VatLieu;
            Assert.Contains(vl.Values, v => (v.R, v.G, v.B) == MauMatNgoai.TheoTen("xanh dương đậm")!.Value);
            Assert.DoesNotContain(vl.Values, v => (v.R, v.G, v.B) == MauMatNgoai.TheoTen("cam")!.Value);
        }

        [Fact]
        public void Hai_mau_xen_ke_tuong_doc_va_dau_hoi_mang_mau_thu_nhat()
        {
            var m = Dung(Nha("kem", "xanh rêu", true));
            Assert.All(Vach(m).Where(w => !w.Ngang), w => Assert.Equal("kem", w.MaMauTren));
            Assert.Contains(Vach(m).Where(w => w.Ngang).Select(w => w.Truc).Distinct(), t => TuongXenKe.Mang(m, t).Count > 1);
            var vl = DungCanh.Dung(m).VatLieu;
            foreach (var t in new[] { "kem", "xanh rêu" }) Assert.Contains(vl.Values, v => (v.R, v.G, v.B) == MauMatNgoai.TheoTen(t)!.Value);
        }

        [Fact]
        public void Khong_chon_mau_thi_nhu_truoc()
        {
            Assert.All(Vach(Dung(Nha(null, null, false))), w => Assert.True(string.IsNullOrWhiteSpace(w.MaMauTren)));
        }

        [Fact]
        public void Ten_mau_co_ban_dich()
        {
            foreach (var n in NgonNgu.TatCa)
                foreach (var t in MauMatNgoai.BangChon)
                    Assert.True(TuDienDich.MacDinh.Dich("màu " + t, n) != null, $"{t} {n}");
        }
    }
}
