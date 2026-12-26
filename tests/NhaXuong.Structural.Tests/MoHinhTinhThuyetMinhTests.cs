using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.Etabs.Api;
using NhaXuong.Structural.HoSo;
using NhaXuong.Structural.NoiLuc;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Phần mô hình tính toán trong thuyết minh kết cấu: hình, bảng lấy đúng từ lời giải; chỉ nhận kết quả ETABS thật của đúng phương án.</summary>
    public class MoHinhTinhThuyetMinhTests
    {
        private static readonly Lazy<KetQuaThietKeTongHop> _kq = new(() =>
            ThietKeTongHop.Chay(Path.Combine(AppContext.BaseDirectory, "mau", "mau1_thep_1nhip_24x72.json"), "26/12/2026", "TM.pdf", null, new TepEtabsKem("nha_MO-HINH-ETABS.e2k", "khong_co_ETABS-KET-QUA.json")));
        private static KetQuaThietKeTongHop Kq => _kq.Value;

        [Fact]
        public void ThuyetMinh_CoDuHinhVaBangCuaMoHinhTinh()
        {
            var k = Kq.ThuyetMinh.Khoi;
            int dau = k.FindIndex(x => x.Loai == LoaiKhoi.Muc && x.Chu.StartsWith("PHẦN 2. MÔ HÌNH TÍNH TOÁN")), cuoi = k.FindIndex(x => x.Loai == LoaiKhoi.Muc && x.Chu.StartsWith("PHẦN 3."));
            Assert.True(dau > 0 && cuoi > dau);
            var phan = k.GetRange(dau, cuoi - dau);
            var hinh = phan.Where(x => x.Loai == LoaiKhoi.Hinh).ToList();
            for (int i = 0; i < hinh.Count; i++) Assert.StartsWith($"Hình 2.{i + 1}. ", hinh[i].Chu);
            foreach (var can in new[] { "Sơ đồ không gian", "tên cấu kiện", "tiết diện", "Tĩnh tải", "Hoạt tải mái", "Gió", "ầu trục", "bao mô men M", "bao lực cắt V", "bao lực dọc N", "Chuyển vị ngang", "Chuyển vị đứng", "Hệ số sử dụng" })
                Assert.Contains(hinh, h => h.Chu.Contains(can));
            foreach (var can in new[] { "VẬT LIỆU", "TIẾT DIỆN", "LIÊN KẾT", "PHẢN LỰC TÍNH TOÁN", "KIỂM TRA CẤU KIỆN THÉP", "TỔ HỢP ĐÃ NÊU" })
                Assert.Contains(phan, x => x.Loai == LoaiKhoi.Doan && x.CapDo == 9 && x.Chu.StartsWith(can));

            // Mọi nét và chữ nằm trong khung hình, hình vừa bề rộng chữ của Word.
            foreach (var h in hinh.Select(x => x.Hinh!))
            {
                Assert.True(h.Rong <= 160);
                Assert.All(h.PhanTu.SelectMany(p => p.Diem), d => Assert.True(d.X > -1 && d.X < h.Rong + 1 && d.Y > -1 && d.Y < h.Cao + 1, $"({d.X}; {d.Y}) ngoài hình {h.Rong}×{h.Cao}"));
            }
            // Chưa chạy ETABS thì nói rõ và không có mục so sánh.
            Assert.Contains(phan, x => x.Chu == "Hồ sơ này chưa kèm kết quả chạy ETABS.");
            Assert.DoesNotContain(phan, x => x.Chu.Contains("So sánh với kết quả ETABS"));
            // Mọi tổ hợp nhắc tới trong bảng nội lực, phản lực đều có công thức ở bảng tổ hợp.
            var bang = phan.Where(x => x.Loai == LoaiKhoi.Bang).ToList();
            var coCongThuc = bang.Last().Hang.Select(h => h[0]).ToHashSet();
            var nhac = bang.Take(bang.Count - 1).SelectMany(b => b.Hang).SelectMany(h => h).SelectMany(o => System.Text.RegularExpressions.Regex.Matches(o, @"\bTH(CB|CL|TC|DB)\d+").Cast<System.Text.RegularExpressions.Match>()).Select(x => x.Value).Distinct().ToList();
            Assert.NotEmpty(nhac);
            Assert.All(nhac, x => Assert.Contains(x, coCongThuc));
        }

        [Fact]
        public void ChuyenViGiuaThanh_KhopChuyenViVaGocXoayONut()
        {
            var pt = Kq.MoHinhTinh.Lay(Kq.MoHinhTinh.DienHinh);
            var u = ThuyetMinhMoHinh.ChuyenViDiem(pt);
            for (int c = 0; c < u.Length; c++)
                foreach (var g in Enumerable.Range(0, pt.Diem.Count).GroupBy(i => pt.Diem[i].Thanh))
                {
                    var t = pt.SoDo.Thanh[g.Key]; var ii = g.ToList(); var nut = pt.Giai.KetQua[c].ChuyenVi;
                    foreach (var (i, n) in new[] { (ii[0], t.NutDau), (ii[ii.Count - 1], t.NutCuoi) })
                    {
                        Assert.Equal(nut[3 * n], u[c][i].UY, 9);
                        Assert.Equal(nut[3 * n + 1], u[c][i].UZ, 9);
                    }
                    if (t.KhopDau || pt.SoDo.ChieuDai(t) < 1) continue;
                    // Độ dốc đường đàn hồi ở đầu thanh bằng góc xoay nút: kiểm dấu và trị của độ cong tích phân.
                    var (co, si, _) = pt.SoDo.Huong(t);
                    double V(int i) => -si * u[c][i].UY + co * u[c][i].UZ;
                    double dx = pt.Diem[ii[1]].XThanh, doc = (-3 * V(ii[0]) + 4 * V(ii[1]) - V(ii[2])) / (2 * dx);
                    Assert.True(Math.Abs(doc - nut[3 * t.NutDau + 2]) < 2e-5 + 0.02 * Math.Abs(doc), $"{pt.Giai.KetQua[c].Ma} thanh {t.So}: {doc} và {nut[3 * t.NutDau + 2]}");
                }
        }

        [Fact]
        public void Emf_DungCauTruc_DocxCoHinhVaQuanHe()
        {
            var h = new HinhVe(100, 40);
            h.Net(0, 0, 100, 40, 0xB3202A, 0.4); h.Tron(50, 20, 5, 0, 0.2, 0xFFFFFF); h.Chu("Dầm mái Ø16", 50, 20);
            var b = GhiEmf.Ghi(h);
            int i = 0, n = 0; uint loai = 0;
            while (i < b.Length) { loai = BitConverter.ToUInt32(b, i); int s = BitConverter.ToInt32(b, i + 4); Assert.True(s >= 8 && s % 4 == 0); i += s; n++; }
            Assert.Equal(14u, loai);
            Assert.Equal(b.Length, i);
            Assert.Equal(b.Length, BitConverter.ToInt32(b, 48));
            Assert.Equal(n, BitConverter.ToInt32(b, 52));

            var t = new TaiLieu { TieuDe = "T" };
            t.Hinh(h, "Hình 1. Thử").Hinh(h, "Hình 2. Thử");
            string tep = Path.Combine(Path.GetTempPath(), $"hinh_{Guid.NewGuid():N}.docx");
            try
            {
                GhiDocx.Ghi(t, tep);
                using var z = ZipFile.OpenRead(tep);
                string Doc(string ten) { using var r = new StreamReader(z.GetEntry(ten)!.Open()); return r.ReadToEnd(); }
                foreach (int so in new[] { 1, 2 })
                {
                    Assert.NotNull(z.GetEntry($"word/media/hinh{so}.emf"));
                    Assert.Contains($"r:embed=\"rIdHinh{so}\"", Doc("word/document.xml"));
                    Assert.Contains($"Id=\"rIdHinh{so}\"", Doc("word/_rels/document.xml.rels"));
                }
                Assert.Contains("Extension=\"emf\"", Doc("[Content_Types].xml"));
            }
            finally { File.Delete(tep); }
        }

        /// <summary>Ghi tệp kết quả như lệnh etabs-run, số phần mềm nhân <paramref name="lechPm"/>, số ETABS lệch 1%.</summary>
        private static string GhiKetQua(string thuMuc, string phienBan, double lechPm = 1)
        {
            string goc = Path.Combine(thuMuc, "nha");
            string S(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);
            File.WriteAllText(goc + DocKetQuaEtabs.DuoiKetQua, $"{{\"ngay\":\"26/12/2026\",\"etabs\":\"{phienBan}\",\"phamVi\":\"KhongGian\",\"soSanh\":{{\"noiLucSaiSoMax\":0.01,\"chuyenViSaiSoMax\":0.02,\"phanLucSaiSoMax\":0.03}}}}");
            var dong = new List<string> { "khung;ma_cau_kien;nhom;thanh_so_do;dau;truong_hop;N_pm;V_pm;M_pm;P_etabs;V2_etabs;M3_etabs;sai_so" };
            foreach (var (ten, pt) in Kq.MoHinhTinh.Khung)
                foreach (var t in pt.SoDo.Thanh)
                    foreach (var dau in new[] { "đầu", "cuối" })
                    {
                        string ma = pt.Giai.KetQua[0].Ma;
                        var v = pt.Giai.NoiLucTai(ma, t.So, dau == "đầu" ? 0 : pt.SoDo.ChieuDai(t));
                        dong.Add(string.Join(";", ten, t.MaKc, t.Loai, t.So, dau, ma, S(v.N * lechPm), S(v.V * lechPm), S(v.M * lechPm), S(v.N * 1.01), S(v.V * 1.01), S(v.M * 1.01), "0.01"));
                    }
            File.WriteAllLines(goc + DocKetQuaEtabs.DuoiNoiLuc, dong);
            return goc + DocKetQuaEtabs.DuoiKetQua;
        }

        [Fact]
        public void KetQuaEtabs_ChiNhanBanThatCuaDungPhuongAn()
        {
            string tam = Path.Combine(Path.GetTempPath(), "etabs_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tam);
            try
            {
                var khung = Kq.MoHinhTinh.Khung;
                Assert.Null(DocKetQuaEtabs.Doc(Path.Combine(tam, "khong_co" + DocKetQuaEtabs.DuoiKetQua), khung, out var lyDo));
                Assert.Equal("", lyDo);
                Assert.Null(DocKetQuaEtabs.Doc(GhiKetQua(tam, "ETABS GiaLap-0.11"), khung, out lyDo));
                Assert.Contains("giả lập", lyDo);
                Assert.Null(DocKetQuaEtabs.Doc(GhiKetQua(tam, "ETABS 22.0.0", 1.1), khung, out lyDo));
                Assert.Contains("phương án khác", lyDo);

                string tep = GhiKetQua(tam, "ETABS 22.0.0");
                Assert.NotNull(DocKetQuaEtabs.Doc(tep, khung, out lyDo));
                Assert.Equal("", lyDo);
                var t = ThuyetMinhMoHinh.Tao(Kq, 2, new TepEtabsKem("", tep));
                Assert.Contains(t.Khoi, k => k.Loai == LoaiKhoi.Muc && k.Chu.EndsWith("So sánh với kết quả ETABS"));
                Assert.Contains(t.Khoi, k => k.Chu.Contains("ETABS 22.0.0"));
            }
            finally { Directory.Delete(tam, true); }
        }

        [Fact]
        public void MoHinhKhongGian_GhiRaE2kDocLaiDuoc()
        {
            string tep = Path.Combine(Path.GetTempPath(), $"mh_{Guid.NewGuid():N}.e2k");
            try
            {
                GhiE2k.Ghi(Kq.MoHinhTinh.KhongGian, tep, "26/12/2026");
                Assert.Empty(KiemTraE2k.Doc(tep, Kq.MoHinhTinh.KhongGian).Loi);
            }
            finally { File.Delete(tep); }
        }
    }
}
