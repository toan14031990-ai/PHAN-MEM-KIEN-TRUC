using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.NoiLuc;

namespace NhaXuong.Structural.Etabs.Api
{
    public sealed class TuyChonChayEtabs
    {
        public bool ThietKe { get; set; } = true;
        public bool TuChon { get; set; } = true;
        /// <summary>Tệp mô hình ETABS cần lưu (.edb) – ETABS bắt buộc lưu trước khi phân tích.</summary>
        public string TepLuu { get; set; } = "";
    }

    public sealed class KetQuaChayEtabs
    {
        public string PhienBan { get; set; } = "";
        public MoHinhEtabs MoHinh { get; set; } = null!;
        public BangTenEtabs Ten { get; set; } = null!;
        public IReadOnlyList<NoiLucE> NoiLuc { get; set; } = Array.Empty<NoiLucE>();
        public IReadOnlyList<ChuyenViE> ChuyenVi { get; set; } = Array.Empty<ChuyenViE>();
        public IReadOnlyList<ChuyenViE> PhanLuc { get; set; } = Array.Empty<ChuyenViE>();
        public IReadOnlyList<KetQuaThepE> Thep { get; set; } = Array.Empty<KetQuaThepE>();
        public IReadOnlyList<KetQuaBtctE> Btct { get; set; } = Array.Empty<KetQuaBtctE>();
        public SoSanhEtabs SoSanh { get; set; } = null!;
        public KetQuaDongBo? DongBo { get; set; }
        public Dictionary<string, TietDienE> TietDienEtabs { get; } = new();
        public HashSet<string> NhomTuChon { get; } = new();
        public int SoVongThietKe { get; set; }
        public List<string> NhatKy { get; } = new();
        public List<string> CanhBao { get; } = new();
        public Dictionary<string, double> ThoiGian { get; } = new();
        /// <summary>Tổng tải (FY, FZ) theo mô hình và tổng phản lực ETABS (F2, F3) mỗi trường hợp – kiểm tra cân bằng.</summary>
        public Dictionary<string, (double FY, double FZ, double RY, double RZ)> CanBang { get; } = new();
    }

    /// <summary>Quy trình hai chiều với ETABS: dựng mô hình qua API → lưu → phân tích → đọc nội lực / chuyển vị / phản lực → so với phần mềm
    /// → thiết kế thép (tự chọn tiết diện, lặp phân tích – thiết kế) và BTCT → đồng bộ tiết diện. Không phụ thuộc phiên bản ETABS (chỉ dùng <see cref="IEtabsApi"/>).</summary>
    public static class ChayEtabs
    {
        public static KetQuaChayEtabs Chay(IEtabsApi api, MoHinhEtabs m, IReadOnlyList<(string Ten, double X, SoDoKhung Sd)> khung, KetCauKhaiBao? kc,
            CauHinhEtabs ch, ThuVienI thuVien, IReadOnlyDictionary<string, KetQuaNhomPhanMem> pm, TuyChonChayEtabs tc, string khungDienHinh = "", Action<string>? ghi = null)
        {
            var kq = new KetQuaChayEtabs { MoHinh = m, PhienBan = api.PhienBan };
            void G(string s) { kq.NhatKy.Add(s); ghi?.Invoke(s); }
            var sw = Stopwatch.StartNew();
            void Moc(string k) { kq.ThoiGian[k] = sw.Elapsed.TotalSeconds; sw.Restart(); }

            G($"Kết nối: {api.PhienBan}");
            G("1. Dựng mô hình trong ETABS qua API (không qua .e2k)…");
            kq.Ten = DayMoHinhEtabs.Day(api, m, ch, G);
            foreach (var t in m.TietDien) kq.TietDienEtabs[t.Ten] = t;

            if (tc.ThietKe && tc.TuChon && ch.TuChonTietDien.Bat)
            {
                var chinh = DongBoTietDien.TietDienChinh(m, kc);
                foreach (var khoa in ch.TuChonTietDien.Nhom)
                {
                    if (!chinh.TryGetValue(khoa, out var tenTd)) continue;
                    var goc = m.TimTietDien(tenTd)!;
                    if (goc.Dang != DangTietDien.I) continue;
                    var uv = DongBoTietDien.UngVien(goc, thuVien, ch.TuChonTietDien);
                    foreach (var t in uv.Where(t => !kq.TietDienEtabs.ContainsKey(t.Ten))) { api.ThemTietDien(t); kq.TietDienEtabs[t.Ten] = t; }
                    string ds = "AUTO-" + khoa;
                    api.ThemDanhSachTuChon(ds, uv.Select(t => t.Ten).ToList(), goc.Ten);
                    int n = 0;
                    foreach (var t in m.Thanh.Where(t => t.TietDien == goc.Ten && DongBoTietDien.KhoaNhom(t, goc, kc) == khoa)) { api.GanTietDien(kq.Ten.Thanh[t.Id], ds); n++; }
                    kq.NhomTuChon.Add(khoa);
                    G($"  Danh sách tự chọn {ds}: {uv.Count} tiết diện ({uv.First().Ten} … {uv.Last().Ten}), gán cho {n} thanh, bắt đầu từ {goc.Ten}.");
                }
            }
            Moc("dung");

            G($"2. Lưu {tc.TepLuu} và chạy phân tích…");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(tc.TepLuu))!);
            api.Luu(tc.TepLuu);
            api.ChayPhanTich();
            Moc("phanTich");

            G("3. Đọc kết quả: nội lực thanh, chuyển vị nút, phản lực gối (từng trường hợp tải)…");
            var cases = m.TruongHop.Select(t => DungMoHinhEtabs.TenAscii(t.Ma)).ToList();
            kq.NoiLuc = api.LayNoiLuc(cases);
            kq.ChuyenVi = api.LayChuyenVi(cases);
            kq.PhanLuc = api.LayPhanLuc(cases);
            G($"  {kq.NoiLuc.Count} dòng nội lực, {kq.ChuyenVi.Count} dòng chuyển vị, {kq.PhanLuc.Count} dòng phản lực.");
            foreach (var th in m.TruongHop)
            {
                string c = DungMoHinhEtabs.TenAscii(th.Ma);
                double fy = m.TaiThanh.Where(q => q.TruongHop == th.Ma && q.Huong == 'Y').Sum(q => (q.Q1 + q.Q2) / 2 * m.ChieuDai(m.Thanh[q.Thanh])) + m.TaiNut.Where(p => p.TruongHop == th.Ma).Sum(p => p.FY);
                double fz = m.TaiThanh.Where(q => q.TruongHop == th.Ma && q.Huong == 'Z').Sum(q => (q.Q1 + q.Q2) / 2 * m.ChieuDai(m.Thanh[q.Thanh])) + m.TaiNut.Where(p => p.TruongHop == th.Ma).Sum(p => p.FZ);
                var r = kq.PhanLuc.Where(x => x.TruongHop == c).ToList();
                kq.CanBang[th.Ma] = (fy, fz, r.Sum(x => x.U2), r.Sum(x => x.U3));
            }
            kq.SoSanh = SoSanhEtabs.So(m, khung, kq.Ten, kq.NoiLuc, kq.ChuyenVi, kq.PhanLuc, ch.Nguong, khungDienHinh);
            G($"  So với bộ giải phần mềm: nội lực sai số lớn nhất {kq.SoSanh.SaiSoNoiLucMax:0.0E+0}, chuyển vị {kq.SoSanh.SaiSoChuyenViMax:0.0E+0}, phản lực {kq.SoSanh.SaiSoPhanLucMax:0.0E+0}.");
            Moc("ketQua");

            if (tc.ThietKe)
            {
                bool coThep = m.TietDien.Any(t => t.Dang != DangTietDien.ChuNhat && m.VatLieu.First(v => v.Ten == t.VatLieu).Thep);
                bool coBt = m.TietDien.Any(t => t.Dang == DangTietDien.ChuNhat);
                var toHopTk = m.ToHop.Where(c => c.TinhToan).Select(c => DungMoHinhEtabs.TenAscii(c.Ma)).ToList();
                string? maThep = null, maBt = null;
                if (coThep)
                try
                {
                    G("4. Thiết kế thép trong ETABS…");
                    maThep = api.DatTieuChuanThep(ch.TieuChuanThep);
                    api.ChonToHopThietKe(true, toHopTk);
                    kq.Thep = api.ThietKeThep();
                    kq.SoVongThietKe = 1;
                    if (kq.NhomTuChon.Count > 0)
                        while (kq.SoVongThietKe < ch.TuChonTietDien.SoVongToiDa)
                        {
                            var khac = api.ThanhKhacTietDien();
                            if (khac.Count == 0) break;
                            G($"  Vòng {kq.SoVongThietKe}: {khac.Count} thanh có tiết diện thiết kế khác tiết diện phân tích → phân tích lại.");
                            api.ChayPhanTich();
                            kq.Thep = api.ThietKeThep();
                            kq.SoVongThietKe++;
                        }
                    if (kq.NhomTuChon.Count > 0)
                    {
                        var con = api.ThanhKhacTietDien();
                        G(con.Count == 0 ? $"  Tự chọn hội tụ sau {kq.SoVongThietKe} vòng." : $"  Sau {kq.SoVongThietKe} vòng còn {con.Count} thanh chưa khớp tiết diện phân tích (tăng soVongToiDa nếu cần).");
                    }
                    G($"  Tiêu chuẩn {maThep ?? "(đang đặt trong ETABS)"}: {kq.Thep.Count} thanh, tỉ số lớn nhất {kq.Thep.Select(x => x.TiSo).DefaultIfEmpty(0).Max():0.000}.");
                }
                catch (EtabsException ex) { kq.CanhBao.Add("Thiết kế thép ETABS không chạy được: " + ex.Message); G("  [LỖI] Thiết kế thép: " + ex.Message + " – vẫn giữ kết quả phân tích."); }
                if (coBt)
                try
                {
                    G("5. Thiết kế BTCT trong ETABS…");
                    maBt = api.DatTieuChuanBtct(ch.TieuChuanBtct);
                    api.ChonToHopThietKe(false, toHopTk);
                    kq.Btct = api.ThietKeBtct();
                    G($"  Tiêu chuẩn {maBt ?? "(đang đặt trong ETABS)"}: {kq.Btct.Count(x => x.LaCot)} cột, {kq.Btct.Count(x => !x.LaCot)} dầm.");
                }
                catch (EtabsException ex) { kq.CanhBao.Add("Thiết kế BTCT ETABS không chạy được: " + ex.Message); G("  [LỖI] Thiết kế BTCT: " + ex.Message + " – vẫn giữ kết quả phân tích."); }
                Moc("thietKe");
                kq.DongBo = DongBoTietDien.So(m, kq.Ten, kc, kq.Thep, kq.Btct, pm, kq.TietDienEtabs, kq.NhomTuChon, ch.Nguong);
                kq.DongBo.TieuChuanThep = maThep ?? "";
                kq.DongBo.TieuChuanBtct = maBt ?? "";
                G($"6. Đồng bộ tiết diện: {kq.DongBo.Nhom.Count} nhóm, {kq.DongBo.SoNhomLech} nhóm lệch nhiều, {kq.DongBo.Thanh.Count} thanh đánh dấu.");
                try { api.Luu(tc.TepLuu); } catch (EtabsException ex) { kq.CanhBao.Add(ex.Message); }
            }
            kq.CanhBao.AddRange(api.CanhBao);
            return kq;
        }
    }
}
