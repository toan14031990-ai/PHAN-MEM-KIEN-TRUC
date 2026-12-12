using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Ifc;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Mốc 9 luồng A: mô hình 3D trung lập + bộ ghi IFC4. Kiểm tra độc lập bằng IfcOpenShell nằm ở tools/kiem_tra_ifc.py.</summary>
    public class IfcTests
    {
        private const string Mau1 = "mau1_thep_1nhip_24x72.json", Mau2 = "mau2_thep_2nhip_2x30x120.json", Mau3 = "mau3_btct_18x54_van_phong.json";
        private static readonly DateTime CoDinh = new(2026, 12, 12, 8, 0, 0, DateTimeKind.Utc);

        private static MoHinhDaDung Dung(string tep)
        {
            var kq = DungMoHinh.Dung(DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!);
            Assert.True(kq.ThanhCong);
            return kq.MoHinh!;
        }

        [Fact]
        public void GlobalId_nen_dung_quy_uoc_ifc()
        {
            // Giá trị đối chiếu từ ifcopenshell.guid.compress
            Assert.Equal("000G8310K61mW92WiC3GuF", BoGhiStep.NenGuid(Enumerable.Range(0, 16).Select(i => (byte)i).ToArray()));
            Assert.Equal("3$$$$$$$$$$$$$$$$$$$$$", BoGhiStep.NenGuid(Enumerable.Repeat((byte)255, 16).ToArray()));
            Assert.Equal(BoGhiStep.GlobalId("a"), BoGhiStep.GlobalId("a"));
            Assert.NotEqual(BoGhiStep.GlobalId("a"), BoGhiStep.GlobalId("b"));
            Assert.Equal(22, BoGhiStep.GlobalId("x").Length);
        }

        [Fact]
        public void Chuoi_step_ma_hoa_tieng_Viet_va_ky_tu_dac_biet()
        {
            Assert.Equal("'C\\X2\\1ED9\\X0\\t C1'", BoGhiStep.Chuoi("Cột C1"));
            Assert.Equal("'it''s \\\\'", BoGhiStep.Chuoi("it's \\"));
            Assert.Equal("'\\X2\\0110\\X0\\'", BoGhiStep.Chuoi("Đ"));
            Assert.Equal("1000.0", BoGhiStep.So(1000));
            Assert.Equal("-0.5", BoGhiStep.So(-0.5));
        }

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        [InlineData(Mau3)]
        public void Mo_hinh_3D_du_phan_tu_va_trung_mo_hinh_ket_cau(string tep)
        {
            var m = Dung(tep);
            var m3 = DungMoHinh3D.Dung(m);
            var kc = m.KetCau;
            Assert.Equal(m.LuoiTruc.TrucNgang.Count + m.LuoiTruc.TrucDoc.Count, m3.Truc.Count);
            Assert.Equal(kc.Cot.Count, m3.Loai<Thanh3D>().Count(t => t.Nhom is NhomPhanTu.Cot or NhomPhanTu.CotHoi or NhomPhanTu.CotVanPhong));
            Assert.Equal(kc.KhungNgang.Sum(k => k.Thanh.Count(t => t.Loai == LoaiThanhKhung.Keo)), m3.TheoNhom(NhomPhanTu.Keo).Count());
            Assert.Equal(kc.Mong.Count, m3.TheoNhom(NhomPhanTu.Mong).Count());
            Assert.Equal(kc.LoaiMong.Sum(l => l.Coc.Count * l.SoLuong), m3.TheoNhom(NhomPhanTu.Coc).Count());
            Assert.Equal(kc.XaGoMaiDs.Count, m3.TheoNhom(NhomPhanTu.XaGoMai).Count());
            Assert.Equal(kc.DamCauTrucDs.Count, m3.TheoNhom(NhomPhanTu.DamCauTruc).Count());
            Assert.Equal(kc.GiangMaiDs.Count + kc.GiangCotDs.Count, m3.TheoNhom(NhomPhanTu.GiangMai).Count() + m3.TheoNhom(NhomPhanTu.GiangCot).Count());
            Assert.Equal(m.KienTruc.Mai.Mat.Count, m3.TheoNhom(NhomPhanTu.MaiTon).Count());
            Assert.Equal(m.KienTruc.Cua.Count(c => c.Loai != Core.MoHinh.LoaiCua.CuaTroi), m3.Loai<Cua3D>().Count());
            Assert.Equal(m3.PhanTu.Count, m3.PhanTu.Select(p => p.Ma).Distinct().Count());
            // cao độ tăng dần, có móng, tầng 1, đỉnh cột
            Assert.Equal(m3.CaoDo.OrderBy(c => c.Z).Select(c => c.Ma), m3.CaoDo.Select(c => c.Ma));
            Assert.Contains(m3.CaoDo, c => c.Ma == DungMoHinh3D.Tang1 && c.Z == 0);
            Assert.Contains(m3.CaoDo, c => c.Ma == DungMoHinh3D.Mai && Math.Abs(c.Z - m.KienTruc.Mai.CaoDoDinhCot) < 0.5);
            // mọi phần tử thuộc một cao độ có thật
            Assert.All(m3.PhanTu, p => Assert.NotNull(m3.TimCaoDo(p.Tang)));
        }

        [Fact]
        public void Cot_dung_tam_va_cao_do_keo_cat_tai_mat_cot_nach_vat()
        {
            var m = Dung(Mau1);
            var m3 = DungMoHinh3D.Dung(m);
            foreach (var c in m.KetCau.Cot)
            {
                var t = m3.Loai<Thanh3D>().Single(x => x.Nhom is NhomPhanTu.Cot or NhomPhanTu.CotHoi or NhomPhanTu.CotVanPhong
                    && Math.Abs(x.Dau.X - c.Cot.X) < 0.01 && Math.Abs(x.Dau.Y - c.Cot.Y) < 0.01);
                Assert.Equal(c.ZChan, t.Dau.Z, 3);
                Assert.Equal(c.ZDinh, t.Cuoi.Z, 3);
                Assert.Equal(c.Cot.Loai == LoaiCot.Hoi, t.HTheoX);
            }
            var k = m.KetCau.KhungDienHinh;
            var keo = m3.TheoNhom(NhomPhanTu.Keo).Cast<Thanh3D>().Where(x => x.Ma.StartsWith($"KEO/{k.Ten}/")).OrderBy(x => x.Dau.Y).ToList();
            double hCot = m.KetCau.CotBien.H;
            var cotA = m.KetCau.Cot.Where(c => Math.Abs(c.Cot.X - k.X) < 1 && c.Cot.Loai == LoaiCot.Bien).OrderBy(c => c.Cot.Y).ToList();
            Assert.Equal(cotA[0].Cot.Y + hCot / 2, keo[0].Dau.Y, 3);
            Assert.Equal(cotA[cotA.Count - 1].Cot.Y - hCot / 2, keo[keo.Count - 1].Cuoi.Y, 3);
            // nách: tiết diện đầu sâu hơn, lệch xuống (h nách − h kèo)/2 để mặt trên phẳng
            Assert.True(keo[0].Vat);
            Assert.Equal((m.KetCau.Nach.H - m.KetCau.Keo.H) / 2, keo[0].LechDau, 6);
            Assert.Equal(0, keo[0].LechCuoi, 6);
            // các đoạn kèo nối liền nhau
            for (int i = 0; i + 1 < keo.Count; i++) Assert.True((keo[i].Cuoi - keo[i + 1].Dau).DoDai < 0.01);
        }

        [Fact]
        public void Tuong_hoi_theo_doc_mai_cua_nam_trong_lo_tuong_chu()
        {
            var m = Dung(Mau1);
            var m3 = DungMoHinh3D.Dung(m);
            var mai = m.KienTruc.Mai;
            var hoi = m3.Loai<Tuong3D>().Where(w => w.Nhom == NhomPhanTu.TuongTam && Math.Abs(w.Huong.X) < 1e-9).ToList();
            Assert.NotEmpty(hoi);
            foreach (var w in hoi)
            {
                Assert.True(w.Dinh.Count >= 3, "tường hồi phải có điểm gãy tại nóc");
                Assert.True(w.ZDinhMax > w.ZDinhMin + 500);
                Assert.Equal(mai.Zs(mai.Noc[0]) - DungMoHinh3D.DayMai(mai), w.ZDinhMax, 1);
            }
            foreach (var c in m3.Loai<Cua3D>())
            {
                var chu = Assert.IsType<Tuong3D>(m3.Tim(c.MaTuong));
                Assert.Contains(chu.Lo, l => l.MaCua == c.Ma);
                Assert.True(c.ZBau >= chu.ZChan - 1 && c.ZBau < chu.ZDinh((c.Tam - chu.Dau).DoDai));
            }
            // phần xây và phần tấm: mép ngoài phẳng
            foreach (var g in m3.Loai<Tuong3D>().Where(w => w.LoaiTuong == LoaiTuong.BaoChe).GroupBy(w => w.MaGoc).Where(g => g.Count() == 2))
            {
                var xay = g.Single(w => w.Nhom == NhomPhanTu.TuongXay); var tam = g.Single(w => w.Nhom == NhomPhanTu.TuongTam);
                Diem2 Ngoai(Tuong3D w) => w.Dau - w.PhapTuyenTrong * (w.Day / 2);
                Assert.True(Math.Abs((Ngoai(xay) - Ngoai(tam)).Nhan(xay.PhapTuyenTrong)) < 0.01);
                Assert.Equal(xay.ZDinhMax, tam.ZChan, 3);
            }
        }

        [Fact]
        public void San_van_phong_co_lo_thang_va_mong_co_co_mong()
        {
            var m = Dung(Mau3);
            var m3 = DungMoHinh3D.Dung(m);
            var san = m3.Loai<San3D>().Where(s => s.Nhom == NhomPhanTu.SanVanPhong).ToList();
            Assert.Equal(m.KetCau.SanVanPhong.Count, san.Count);
            if (m.KienTruc.Thang != null) Assert.Contains(san, s => s.Lo.Count == m.KienTruc.OThang.Count);
            foreach (var g in m3.Loai<Mong3D>())
            {
                Assert.True(g.H > 0 && g.Bx > 0 && g.By > 0);
                Assert.All(g.CoMong, c => Assert.Equal(m.KetCau.ZMatMong, c.ZTren, 3));
            }
            var m2 = DungMoHinh3D.Dung(Dung(Mau2));
            Assert.Contains(m2.Loai<Mong3D>(), g => g.Loai == LoaiMongDinhVi.Coc && g.MaCoc.Count > 0);
            Assert.All(m2.Loai<Coc3D>(), c => Assert.True(c.ZMui < c.ZDinh && m2.Tim(c.MaDai) is Mong3D));
        }

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau3)]
        public void Tep_ifc_hop_le_va_tat_dinh(string tep)
        {
            var m3 = DungMoHinh3D.Dung(Dung(tep));
            var tc = new TuyChonIfc { ThoiGian = CoDinh };
            var a = GhiIfc.Ghi(m3, "x.ifc", tc);
            var b = GhiIfc.Ghi(m3, "x.ifc", tc);
            Assert.Equal(a.NoiDung, b.NoiDung);
            var s = a.NoiDung;
            Assert.StartsWith("ISO-10303-21;", s);
            Assert.Contains("FILE_SCHEMA(('IFC4'));", s);
            Assert.EndsWith("END-ISO-10303-21;\n", s);
            // mọi tham chiếu #n đều đã định nghĩa, không định nghĩa trùng
            var dinhNghia = Regex.Matches(s, @"^#(\d+)=", RegexOptions.Multiline).Cast<Match>().Select(x => int.Parse(x.Groups[1].Value)).ToList();
            Assert.Equal(dinhNghia.Count, dinhNghia.Distinct().Count());
            var co = new HashSet<int>(dinhNghia);
            foreach (Match x in Regex.Matches(s, @"(?<![=\w])#(\d+)(?!=)")) Assert.Contains(int.Parse(x.Groups[1].Value), co);
            // số lượng theo lớp
            int Dem(string lop) => Regex.Matches(s, "=" + lop + @"\(").Count;
            Assert.Equal(m3.Loai<Thanh3D>().Count(t => GhiIfc.LopIfc(t.Nhom) == "IfcColumn"), Dem("IFCCOLUMN"));
            Assert.Equal(m3.Loai<Thanh3D>().Count(t => GhiIfc.LopIfc(t.Nhom) == "IfcBeam"), Dem("IFCBEAM"));
            Assert.Equal(m3.Loai<Tuong3D>().Count(), Dem("IFCWALL"));
            Assert.Equal(m3.Loai<Mong3D>().Count(), Dem("IFCFOOTING"));
            Assert.Equal(m3.CaoDo.Count, Dem("IFCBUILDINGSTOREY"));
            Assert.Equal(1, Dem("IFCGRID"));
            Assert.Equal(m3.Truc.Count, Dem("IFCGRIDAXIS"));
            Assert.Equal(m3.Loai<Cua3D>().Count(), Dem("IFCRELFILLSELEMENT"));
            Assert.Equal(a.SoLo, Dem("IFCRELVOIDSELEMENT"));
            // GlobalId duy nhất
            var gid = Regex.Matches(s, @"=IFC[A-Z]+\('([0-9A-Za-z_$]{22})'").Cast<Match>().Select(x => x.Groups[1].Value).ToList();
            Assert.Equal(gid.Count, gid.Distinct().Count());
            // tiếng Việt mã hoá \X2\, không còn ký tự ngoài ASCII
            Assert.DoesNotContain(s, ch => ch > 0x7E);
            Assert.Contains("\\X2\\", s);
        }

        [Fact]
        public void GlobalId_giu_nguyen_khi_xuat_lai_sau_khi_sua_mo_hinh()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, Mau1)).CongTrinh!;
            var a = GhiIfc.Ghi(DungMoHinh3D.Dung(DungMoHinh.Dung(ct).MoHinh!), "x.ifc", new TuyChonIfc { ThoiGian = CoDinh });
            ct.KhoiNha.CaoDoDinhCot += 600; // sửa cao độ: phần tử giữ mã → giữ GlobalId
            var b = GhiIfc.Ghi(DungMoHinh3D.Dung(DungMoHinh.Dung(ct).MoHinh!), "x.ifc", new TuyChonIfc { ThoiGian = CoDinh });
            Assert.Equal(a.GlobalId["COT/2-A"], b.GlobalId["COT/2-A"]);
            Assert.NotEqual(a.NoiDung, b.NoiDung);
        }

        [Fact]
        public void Bang_kiem_tra_hop_bao_cot_dung_tiet_dien()
        {
            var m3 = DungMoHinh3D.Dung(Dung(Mau1));
            var c = (Thanh3D)m3.Tim("COT/2-A")!;
            var (mn, mx) = BangKiemTraIfc.HopBao(c);
            Assert.Equal(c.TdDau.B, mx[0] - mn[0], 6);
            Assert.Equal(c.TdDau.H, mx[1] - mn[1], 6);
            Assert.Equal(c.Cuoi.Z - c.Dau.Z, mx[2] - mn[2], 6);
        }
    }
}
