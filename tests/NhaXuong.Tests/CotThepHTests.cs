using System.IO;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Ifc;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Lựa chọn cột thép H (khoiNha.kieuCotThep): nhập, dựng mô hình, IFC.</summary>
    public class CotThepHTests
    {
        [Theory]
        [InlineData("Xưởng 24x72m bước 6m cao 8m, cột thép H", true)]
        [InlineData("Xưởng 24x72m bước 6m cao 8m, cột chữ H", true)]
        [InlineData("Xưởng 24x72m bước 6m cao 8m, khung thép", false)]
        [InlineData("Xưởng 24x72m bước 6m, cột H=8m, khung thép", false)]
        public void MoTa_NhanRaCotThepH(string moTa, bool h)
        {
            var ts = DocMoTa.Doc(moTa).ThongSo;
            Assert.Equal(h, ts.KieuCotThep == KieuCotThep.HCanNong);
            Assert.Equal(LoaiKhung.ThepTienChe, ts.LoaiKhung);
        }

        [Fact]
        public void ChonCotH_CoTrongBang_GhiDocLaiGiuNguyen_IfcCoGocLuon()
        {
            var ct = TroGiup.XuongThep();
            Assert.False(DungMoHinh.Dung(ct).MoHinh!.KetCau.CotBien.CanNong);   // mặc định vẫn là chữ I tổ hợp
            ct.KhoiNha.KieuCotThep = KieuCotThep.HCanNong;
            var tep = Path.GetTempFileName();
            try
            {
                DocGhiMoHinh.GhiTep(ct, tep);
                ct = DocGhiMoHinh.DocTep(tep).CongTrinh!;
            }
            finally { File.Delete(tep); }
            Assert.Equal(KieuCotThep.HCanNong, ct.KhoiNha.KieuCotThep);
            Assert.Equal(KieuCotThep.HCanNong, DungTuThongSo.Dung(new ThongSoNhanh { BeRong = 24000, ChieuDai = 72000, CaoDoDinhCot = 8000, LoaiKhung = LoaiKhung.ThepTienChe, KieuCotThep = KieuCotThep.HCanNong }).CongTrinh.KhoiNha.KieuCotThep);
            var m = DungMoHinh.Dung(ct).MoHinh!;
            Assert.Contains(ThepHinhH.Bang, x => x.Ten == m.KetCau.CotBien.Ten);
            Assert.Contains(ThepHinhH.Bang, x => x.Ten == m.KetCau.CotHoi.Ten);
            var s = GhiIfc.Ghi(DungMoHinh3D.Dung(m), "x.ifc", new TuyChonIfc()).NoiDung;
            Assert.Contains($",{m.KetCau.CotBien.BanKinhLuon:0}.0,$,$)", s.Split('\n').First(x => x.Contains("IFCISHAPEPROFILEDEF") && x.Contains(m.KetCau.CotBien.Ten)));
        }

        [Fact]
        public void KhungBeTong_KhongBiAnhHuong()
        {
            var ct = TroGiup.XuongThep();
            ct.KhoiNha.LoaiKhung = LoaiKhung.Btct;
            ct.KhoiNha.KieuCotThep = KieuCotThep.HCanNong;
            Assert.False(ThepHinhH.Dung(ct.KhoiNha));
            Assert.False(DungMoHinh.Dung(ct).MoHinh!.KetCau.CotBien.CanNong);
        }
    }
}
