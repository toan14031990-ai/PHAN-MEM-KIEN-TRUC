using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Mốc 12 luồng B: thư viện mẫu xưởng và ô mô tả bằng chữ.</summary>
    public class NhapNhanhTests
    {
        private const string ViDu = "xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi";

        [Fact]
        public void MoTa_ViDuDeBai_DienDungCacO()
        {
            var kq = DocMoTa.Doc(ViDu);
            var ts = kq.ThongSo;
            Assert.Equal(new List<double> { 24000, 24000 }, ts.Nhip);
            Assert.Equal(48000, ts.BeRong);
            Assert.Equal(96000, ts.ChieuDai);
            Assert.Equal(8000, ts.Buoc);
            Assert.Equal(9000, ts.CaoDoDinhCot);
            Assert.Equal(10, ts.SucNangCauTruc);
            Assert.Equal(2, ts.SoTangVanPhong);
            Assert.Equal(ViTriVanPhong.DauHoiDau, ts.ViTriVanPhong);
            Assert.Empty(kq.ChuaHieu);
            Assert.Contains(kq.DaHieu, d => d.Khoa == "sucNangCauTruc" && d.DoanVan == "cầu trục 10T");
        }

        [Fact]
        public void MoTa_KhongDau_VaVietHoa_ChoCungKetQua()
        {
            var a = DocMoTa.Doc(ViDu).ThongSo;
            var b = DocMoTa.Doc("XUONG 48 x 96 M, NHIP 24M, BUOC COT 8M, CAO 9 M, CAU TRUC 10 TAN, VAN PHONG 2 TANG DAU HOI").ThongSo;
            Assert.Equal(a.Nhip, b.Nhip);
            Assert.Equal(a.ChieuDai, b.ChieuDai);
            Assert.Equal(a.Buoc, b.Buoc);
            Assert.Equal(a.CaoDoDinhCot, b.CaoDoDinhCot);
            Assert.Equal(a.SucNangCauTruc, b.SucNangCauTruc);
            Assert.Equal(a.SoTangVanPhong, b.SoTangVanPhong);
        }

        [Fact]
        public void MoTa_KichThuoc3So_CuaTroi_CauTrucMoiNhip()
        {
            var ts = DocMoTa.Doc("kho 2x30x120m khung thép tiền chế, có cửa trời, cầu trục 10 tấn mỗi nhịp, dốc mái 8%").ThongSo;
            Assert.Equal(new List<double> { 30000, 30000 }, ts.Nhip);
            Assert.Equal(120000, ts.ChieuDai);
            Assert.True(ts.CuaTroi);
            Assert.Equal(10, ts.SucNangCauTruc);
            Assert.Equal(LoaiKhung.ThepTienChe, ts.LoaiKhung);
            Assert.Equal(8, ts.DoDocMai);
        }

        [Fact]
        public void MoTa_DayDu_TenDiaDiemVungGioBtct()
        {
            var kq = DocMoTa.Doc("Xưởng cơ khí khung BTCT rộng 18m dài 54m bước 6m cao 7,2m, văn phòng 2 tầng đầu hồi phải, tầng cao 3,3m, tại KCN Quế Võ, Bắc Ninh, vùng gió II-B, địa hình B");
            var ts = kq.ThongSo;
            Assert.Equal("Xưởng cơ khí", ts.Ten);
            Assert.Equal(LoaiKhung.Btct, ts.LoaiKhung);
            Assert.Equal(18000, ts.BeRong);
            Assert.Equal(54000, ts.ChieuDai);
            Assert.Equal(7200, ts.CaoDoDinhCot);
            Assert.Equal(ViTriVanPhong.DauHoiCuoi, ts.ViTriVanPhong);
            Assert.Equal(3300, ts.ChieuCaoTangVanPhong);
            Assert.Equal("KCN Quế Võ, Bắc Ninh", ts.DiaDiem);
            Assert.Equal("II-B", ts.VungGio);
            Assert.Equal(DangDiaHinh.B, ts.DangDiaHinh);
            Assert.Empty(kq.ChuaHieu);
        }

        [Theory]
        [InlineData("nhịp 24+30 dài 90m", new double[] { 24000, 30000 })]
        [InlineData("3 nhịp, rộng 72m, dài 120m", new double[] { 24000, 24000, 24000 })]
        [InlineData("2 nhịp x 18m dài 60m", new double[] { 18000, 18000 })]
        [InlineData("nhịp 2x24 dài 60m", new double[] { 24000, 24000 })]
        [InlineData("rộng 36000 nhịp 18000 dài 60000", new double[] { 18000, 18000 })]
        public void MoTa_CacCachVietNhip(string moTa, double[] nhip) => Assert.Equal(nhip, DocMoTa.Doc(moTa).ThongSo.Nhip);

        [Fact]
        public void MoTa_PhuDinh_VaCauTrucTheoNhip()
        {
            var a = DocMoTa.Doc("xưởng 24x60 không cầu trục, không văn phòng").ThongSo;
            Assert.Equal(0, a.SucNangCauTruc);
            Assert.Equal(0, a.SoTangVanPhong);
            var b = DocMoTa.Doc("xưởng 48x90 nhịp 24 cầu trục 5T ở nhịp 2, chế độ nặng").ThongSo;
            Assert.Equal(new List<int> { 2 }, b.NhipCoCauTruc);
            Assert.Equal(CheDoLamViec.Nang, b.CheDoCauTruc);
        }

        [Fact]
        public void MoTa_CaoDinhMai_SuyRaDinhCot()
        {
            var kq = DocMoTa.Doc("xưởng 24x72 cao đỉnh mái 9,2m dốc 10%");
            Assert.Equal(8000, kq.ThongSo.CaoDoDinhCot); // 9200 − 12000 × 10 %
            Assert.Contains(kq.ThongBao, t => t.DuongDan == "caoDoDinhCot");
        }

        [Fact]
        public void MoTa_PhanChuaHieu_DuocBaoRa()
        {
            var kq = DocMoTa.Doc("xưởng 24x72 nhịp 24 có hầm ngầm");
            Assert.Contains("hầm", kq.ChuaHieu);
            Assert.Contains("ngầm", kq.ChuaHieu);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "moTa");
        }

        [Fact]
        public void MoTa_VanPhongKhongNoiSoTang_TamLay2()
        {
            var ts = DocMoTa.Doc("xưởng 24x60 có văn phòng đầu hồi").ThongSo;
            Assert.Equal(2, ts.SoTangVanPhong);
        }

        [Fact]
        public void DocMoTa_SoNhipKemDanhSachNhip()
        {
            var ts = DocMoTa.Doc("xưởng thép 70x180m 3 nhịp 24+22+24 bước cột 7.5m cao đỉnh cột 12m").ThongSo;
            Assert.Equal(new double[] { 24000, 22000, 24000 }, ts.Nhip!.ToArray());
        }

        [Fact]
        public void VanPhongNhipLon_TuThemTrucPhuVaCotVanPhong()
        {
            // Văn phòng 3 tầng chiếm trọn nhịp 24 m: tự thêm 3 trục phụ dọc (6 m, thẳng hàng cột hồi) và cột BTCT văn phòng tại trục 2, 3
            var kq = DungTuThongSo.Dung(DocMoTa.Doc("xưởng thép 70x180m 3 nhịp 24+22+24 bước cột 7.5m cao đỉnh cột 12m văn phòng 3 tầng đầu hồi").ThongSo);
            var ct = kq.CongTrinh;
            Assert.Equal(new double[] { 6000, 12000, 18000 }, ct.KhoiNha.TrucPhu.Where(t => t.SauTruc == "A").Select(t => t.KhoangCach).OrderBy(x => x).ToArray());
            var d = DungMoHinh.Dung(ct);
            var cotVp = d.MoHinh!.Cot.Where(c => c.Loai == NhaXuong.Core.CauHinh.LoaiCot.VanPhong).ToList();
            Assert.Equal(6, cotVp.Count); // trục 2, 3 × 3 trục phụ (trục 1 đã có cột hồi)
            Assert.All(cotVp, c => Assert.True(c.Y > 0 && c.Y < 24000));
            // dựng lại từ mô hình đã có trục phụ: không thêm trùng
            Assert.Equal(3, ct.KhoiNha.TrucPhu.Count);
        }

        [Fact]
        public void DungTuMoTa_ViDuDeBai_DungDuocMoHinhVaVeDuoc()
        {
            var kq = DungTuThongSo.Dung(DocMoTa.Doc(ViDu).ThongSo);
            var ct = kq.CongTrinh;
            Assert.Equal(2, ct.CauTruc.Count);
            Assert.NotNull(ct.KhoiVanPhong);
            Assert.Equal("1", ct.KhoiVanPhong!.TuTrucNgang);
            Assert.Equal("3", ct.KhoiVanPhong.DenTrucNgang); // 12 m làm tròn lên 2 bước 8 m
            // Văn phòng cao hơn đường chạy cầu trục: ray dừng tại trục 3 trước văn phòng (thông báo dùng cao độ ray CUỐI CÙNG, sau khi tự chọn đỉnh ray).
            Assert.DoesNotContain(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "viTriVanPhong");
            var tt = kq.ThongBao.Single(t => t.MucDo == MucDo.ThongTin && t.DuongDan == "viTriVanPhong" && t.NoiDung.Contains("dừng tại trục 3"));
            Assert.Contains("đỉnh ray +" + (ct.CauTruc[0].CaoDoDinhRay / 1000.0).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture).Replace(".", ",") + ":", tt.NoiDung);
            // Văn phòng ở nhịp 1: chỉ cầu trục nhịp 1 dừng tại trục 3, cầu trục nhịp 2 chạy suốt nhà.
            Assert.Equal(("3", (string?)null), (ct.CauTruc[0].TuTrucNgang, ct.CauTruc[0].DenTrucNgang));
            Assert.Equal(((string?)null, (string?)null), (ct.CauTruc[1].TuTrucNgang, ct.CauTruc[1].DenTrucNgang));
            var dung = DungMoHinh.Dung(ct);
            Assert.True(dung.ThanhCong, string.Join("\n", dung.ThongBao.Where(t => t.MucDo == MucDo.Loi)));
            Assert.Equal(13, dung.MoHinh!.LuoiTruc.TrucNgang.Count);
            Assert.DoesNotContain(dung.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan.StartsWith("cauTruc["));
            // Dầm cầu trục, vai cột chỉ trong đường chạy; chặn cuối ray hai đầu mỗi ray.
            var kc = dung.MoHinh.KetCau;
            double x3 = dung.MoHinh.LuoiTruc.Tim("3")!.ToaDo;
            double yB = dung.MoHinh.LuoiTruc.Tim("B")!.ToaDo;
            Assert.All(kc.DamCauTrucDs.Where(d => d.Y0 < yB), d => Assert.True(Math.Min(d.X0, d.X1) >= x3 - 1));
            Assert.Contains(kc.DamCauTrucDs, d => d.Y0 > yB && d.X0 < x3 - 1);
            Assert.All(kc.KhungNgang.Where(k => k.X < x3 - 1), k => Assert.DoesNotContain(k.Vai, v => v.CauTruc == 0));
            Assert.Equal(2 * 2 * 2, kc.ChanCuoiRayDs.Count);
            Assert.Contains(kc.ThongKeThepHinh, d => d.CauKien.StartsWith("Chặn cuối ray"));
        }

        [Fact]
        public void Dung_VanPhongUuTienNhipKhongCoCauTruc_VaDauHoiCuoi()
        {
            var kq = DungTuThongSo.Dung(new ThongSoNhanh
            {
                Nhip = new() { 24000, 24000 }, ChieuDai = 60000, Buoc = 6000, CaoDoDinhCot = 9000,
                SucNangCauTruc = 5, NhipCoCauTruc = new() { 1 }, SoTangVanPhong = 2, ViTriVanPhong = ViTriVanPhong.DauHoiCuoi,
            });
            var vp = kq.CongTrinh.KhoiVanPhong!;
            Assert.Equal(("B", "C"), (vp.TuTrucDoc, vp.DenTrucDoc));
            Assert.Equal(("9", "11"), (vp.TuTrucNgang, vp.DenTrucNgang));
            Assert.DoesNotContain(kq.ThongBao, t => t.DuongDan == "viTriVanPhong" && t.MucDo == MucDo.CanhBao);
            Assert.True(DungMoHinh.Dung(kq.CongTrinh).ThanhCong);
        }

        [Fact]
        public void Dung_OTrong_LayMacDinhVaGhiRo()
        {
            var kq = DungTuThongSo.Dung(new ThongSoNhanh { BeRong = 60000, ChieuDai = 90000 });
            Assert.Equal(new List<double> { 30000, 30000 }, kq.CongTrinh.KhoiNha.Nhip);
            Assert.Contains("nhip", kq.OMacDinh);
            Assert.Contains("caoDoDinhCot", kq.OMacDinh);
            Assert.Contains("loaiKhung", kq.OMacDinh);
            Assert.DoesNotContain("chieuDai", kq.OMacDinh);
            Assert.Empty(kq.CongTrinh.CauTruc);
            Assert.Null(kq.CongTrinh.KhoiVanPhong);
        }

        [Fact]
        public void Dung_NhaDai_TuThemKhoangGiangGiua()
        {
            var kq = DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 120000, Buoc = 6000, CaoDoDinhCot = 8000 });
            Assert.NotNull(kq.CongTrinh.KetCau?.KhoangGiang);
            Assert.True(kq.CongTrinh.KetCau!.KhoangGiang!.Count >= 3);
            Assert.DoesNotContain(DungMoHinh.Dung(kq.CongTrinh).ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "ketCau.khoangGiang");
        }

        [Fact]
        public void ThuVien_MaKhongTrung_VaMoiMauDungDuocKhongLoi()
        {
            var tv = ThuVienMau.MacDinh();
            Assert.True(tv.Mau.Count >= 10);
            Assert.Equal(tv.Mau.Count, tv.Mau.Select(m => m.Ma.ToUpperInvariant()).Distinct().Count());
            foreach (var m in tv.Mau)
            {
                var kq = DungTuThongSo.Dung(m.ThongSo);
                Assert.DoesNotContain(kq.ThongBao, t => t.MucDo == MucDo.Loi);
                // Kiểm thử toàn quy trình: mẫu thư viện là điểm khởi đầu nên không được đặt văn phòng dưới đường chạy cầu trục
                // (rà soát sẽ báo lỗi CT-03 vì mô hình chưa có ray dừng giữa nhà).
                Assert.DoesNotContain(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "viTriVanPhong");
                var dung = DungMoHinh.Dung(kq.CongTrinh);
                Assert.True(dung.ThanhCong, m.Ma + ": " + string.Join("\n", dung.ThongBao.Where(t => t.MucDo == MucDo.Loi)));
                // Đỉnh ray đã tự chọn đạt khe hở cầu trục; văn phòng không cao quá đỉnh cột; giằng đủ.
                Assert.DoesNotContain(dung.ThongBao, t => t.MucDo == MucDo.CanhBao && (t.DuongDan.StartsWith("cauTruc[") || t.DuongDan.StartsWith("khoiVanPhong") || t.DuongDan == "ketCau.khoangGiang"));
                Assert.Equal(m.ThongSo.SucNangCauTruc > 0, kq.CongTrinh.CauTruc.Count > 0);
                Assert.Equal(m.ThongSo.SoTangVanPhong > 0, kq.CongTrinh.KhoiVanPhong != null);
            }
        }

        [Fact]
        public void ThuVien_TimKhongPhanBietHoaThuong()
        {
            var tv = ThuVienMau.MacDinh();
            Assert.NotNull(tv.Tim("t24-6-8-5t"));
            Assert.Null(tv.Tim("KHONG-CO"));
        }

        [Fact]
        public void ChonMau_RoiMoTaGhiDe_ChiDoiONhacToi()
        {
            var mau = ThuVienMau.MacDinh().Tim("T24-6-8-5T")!;
            var ts = mau.ThongSo.GhepVoi(DocMoTa.Doc("cao 9m cầu trục 10T").ThongSo);
            Assert.Equal(9000, ts.CaoDoDinhCot);
            Assert.Equal(10, ts.SucNangCauTruc);
            Assert.Equal(mau.ThongSo.Nhip, ts.Nhip);
            Assert.Equal(mau.ThongSo.ChieuDai, ts.ChieuDai);
            // Nhập bề rộng khác thì bỏ nhịp của mẫu để chia lại.
            var ts2 = mau.ThongSo.GhepVoi(DocMoTa.Doc("rộng 48m").ThongSo);
            Assert.Null(ts2.Nhip);
            Assert.Equal(new List<double> { 24000, 24000 }, DungTuThongSo.Dung(ts2).CongTrinh.KhoiNha.Nhip);
        }

        [Fact]
        public void BoDau_GiuDoDai()
        {
            const string s = "Xưởng cơ khí ĐỨC, cầu trục 10T × 2";
            var r = DocMoTa.BoDau(s);
            Assert.Equal(s.Length, r.Length);
            Assert.Equal("xuong co khi duc, cau truc 10t x 2", r);
        }
    }
}
