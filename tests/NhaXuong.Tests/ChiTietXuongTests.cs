using System;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.SongNgu;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Tờ chi tiết kiến trúc xưởng: hình theo đúng nhà đang vẽ, không đè chữ ở mọi mức tỷ lệ, đủ bản dịch.</summary>
    public class ChiTietXuongTests
    {
        private static readonly ChuanBanVe Chuan = ChuanBanVe.MacDinh();
        private static MoHinhDaDung Dung(string ma, Action<CongTrinh>? sua = null)
        {
            var ct = DungTuThongSo.Dung(ThuVienMau.MacDinh().Mau.Single(q => q.Ma == ma).ThongSo).CongTrinh; ct.KienTruc ??= new KienTruc(); sua?.Invoke(ct);
            return DungMoHinh.Dung(ct).MoHinh!;
        }
        private static ToBanVe[] Hinh(MoHinhDaDung m, int muc = 1) => new ChiTietMai(m, Chuan).CacHinhXuong().Select(f => f(muc)).ToArray();
        private static string Chu(ToBanVe t) => string.Join("\n", t.ThucThe.OfType<Chu>().Select(c => c.NoiDung));

        [Fact]
        public void Moi_nha_mau_du_hinh_khong_loi_trinh_bay()
        {
            foreach (var mau in ThuVienMau.MacDinh().Mau)
            {
                var m = Dung(mau.Ma);
                for (int muc = 0; muc < ChiTietMai.TyLeThu.Length; muc++)
                {
                    var ds = Hinh(m, muc);
                    Assert.True(ds.Length >= (m.CongTrinh.LaNhaVanPhong ? 3 : 6), $"{mau.Ma}: chỉ {ds.Length} hình");
                    // Hình là khung nhìn, chưa đặt lên tờ nên bỏ qua lỗi tràn khung tên.
                    Assert.All(ds, t => Assert.DoesNotContain(KiemTraBanVe.KiemTra(t, Chuan), l => !l.Contains("ràn khung")));
                }
            }
        }

        [Fact]
        public void Kich_thuoc_theo_mo_hinh()
        {
            var m = Dung("T24-6-8-5T", ct => ct.KienTruc!.Nen = new NenNgoaiNhaKhaiBao { RongViaHe = 1200, RongRanh = 400, CotNgoaiNha = -300, SauRam = 3000 });
            var ds = Hinh(m); double[] Kt(string ten) => ds.Single(t => t.Ten.StartsWith(ten)).ThucThe.OfType<KichThuocThang>().Select(k => Math.Round(Math.Max(Math.Abs(k.Diem2.X - k.Diem1.X), 0))).ToArray();
            Assert.Contains(1200, Kt("MẶT CẮT HÈ")); Assert.Contains(400, Kt("MẶT CẮT HÈ"));
            Assert.Contains(3000, Kt("MẶT CẮT ĐƯỜNG DỐC")); Assert.Contains("DỐC 10%", Chu(ds.Single(t => t.Ten.StartsWith("MẶT CẮT ĐƯỜNG DỐC"))));
            Assert.Contains(ds, t => t.Ten.Contains("NÓC GIÓ") == m.KienTruc.Mai.CuaTroi.Count > 0 && t.Ten.Contains("ÚP NÓC"));
            // Không có hè thì không vẽ hình hè; không có cửa trượt thì không vẽ hình treo cửa.
            var khong = Hinh(Dung("T24-6-8-5T", ct => ct.KienTruc!.Nen = new NenNgoaiNhaKhaiBao { RongViaHe = 0, RongRanh = 0 }));
            Assert.DoesNotContain(khong, t => t.Ten.Contains("HÈ")); Assert.DoesNotContain(khong, t => t.Ten.Contains("CỬA TRƯỢT"));
        }

        [Fact]
        public void Be_cua_so_tren_tam_tuong_thi_khong_ve_tuong_gach()
        {
            var tren = Hinh(Dung("T24-6-8-5T", ct => ct.KienTruc!.MauCua.CuaSo.Rong = 3000)).Single(t => t.Ten.Contains("BỆ CỬA SỔ"));
            var m = Dung("T24-6-8-5T"); foreach (var c in m.KienTruc.Cua.Where(c => c.Loai == LoaiCua.CuaSo)) c.CaoDoBau = c.Tuong!.CaoXay + 900;
            var tam = Hinh(m).Single(t => t.Ten.Contains("BỆ CỬA SỔ"));
            Assert.Contains("TƯỜNG XÂY", Chu(tren)); Assert.DoesNotContain("TƯỜNG XÂY", Chu(tam)); Assert.Contains("XÀ GỒ TƯỜNG", Chu(tam));
        }

        [Fact]
        public void Ghi_chu_du_ban_dich()
        {
            foreach (var ma in new[] { "T24-6-8-5T", "TK18-6-7", "B18-6-7.2-VP2" })
                foreach (var t in Hinh(Dung(ma)))
                {
                    var nhom = t.ThucThe.OfType<Chu>().Where(c => c.Nhom?.StartsWith("GC-") == true).GroupBy(c => c.Nhom).Select(g => string.Join(" ", g.Select(c => c.NoiDung))).Append(t.Ten);
                    foreach (var s in nhom) foreach (var n in NgonNgu.TatCa) Assert.True(TuDienDich.MacDinh.Dich(s, n) != null, $"Thiếu bản dịch: {s}");
                }
        }
    }
}
