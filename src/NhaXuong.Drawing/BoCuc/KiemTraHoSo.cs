using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoCuc
{
    /// <summary>Tự kiểm tra bộ hồ sơ: khung nhìn nằm trong khung, không đè khung tên, không chồng nhau, nội dung không bị cắt ngoài ý muốn;
    /// cỡ chữ in ra không nhỏ hơn mức tối thiểu; số tờ liên tục; danh mục đủ mọi tờ; từng hình vẫn qua bước tự kiểm tra chữ chồng chữ.</summary>
    public static class KiemTraHoSo
    {
        public static List<string> KiemTra(BoHoSo bo, ChuanBanVe c, Hop vungDung, Hop oKhungTen)
        {
            var loi = new List<string>();
            double coMin = c.KhoGon.TryGetValue(bo.KhoGiay, out var gon) ? Math.Min(gon.Chu, c.KhungTen.CoChuNhoNhat) : c.KhungTen.CoChuNhoNhat;
            var khung = new Hop(c.Le.Trai, c.Le.Duoi, bo.Rong - c.Le.Phai, bo.Cao - c.Le.Tren);
            const double ds = 0.3;
            var daKiemHinh = new HashSet<ToBanVe>();

            // Số tờ liên tục
            var so = bo.ToDanhSo.Select(t => t.So).ToList();
            for (int i = 1; i < so.Count; i++) if (so[i] != so[i - 1] + 1) loi.Add($"Số tờ không liên tục: {so[i - 1]} → {so[i]}.");
            if (bo.ToDanhSo.Select(t => t.KyHieu).Distinct().Count() != so.Count) loi.Add("Có ký hiệu tờ trùng nhau.");

            foreach (var t in bo.To)
            {
                string ten = t.KyHieu == "" ? "Bìa" : t.KyHieu;
                if (Math.Abs(t.Giay.RongGiay - bo.Rong) > 0.01 || Math.Abs(t.Giay.CaoGiay - bo.Cao) > 0.01) loi.Add($"{ten}: khổ giấy khác khổ của bộ.");
                bool coKhungTen = t.Giay.ThucThe.Any(e => e.ThuocKhungTen && e is Chu);
                if (t.Loai != LoaiToHoSo.Bia && !coKhungTen) loi.Add($"{ten}: thiếu khung tên.");
                if (coKhungTen)
                {
                    var chu = t.Giay.ThucThe.OfType<Chu>().Where(e => e.ThuocKhungTen).Select(e => e.NoiDung).ToList();
                    foreach (var can in new[] { t.KyHieu, t.SoTo, t.TyLe })
                        if (can != "" && !chu.Contains(can)) loi.Add($"{ten}: khung tên thiếu \"{can}\".");
                }

                for (int i = 0; i < t.KhungNhin.Count; i++)
                {
                    var kn = t.KhungNhin[i];
                    var v = kn.ViTri;
                    if (v.XMin < khung.XMin - ds || v.YMin < khung.YMin - ds || v.XMax > khung.XMax + ds || v.YMax > khung.YMax + ds)
                        loi.Add($"{ten}: hình \"{kn.Ten}\" tràn ra ngoài khung bản vẽ.");
                    if (kn.ToRieng ? PhamViNoiDung.CoNoiDungTrong(kn.Nguon, oKhungTen.No(-ds)) : Cat(v, oKhungTen, ds)) loi.Add($"{ten}: hình \"{kn.Ten}\" đè lên khung tên.");
                    for (int j = i + 1; j < t.KhungNhin.Count; j++)
                        if (Cat(v, t.KhungNhin[j].ViTri, ds)) loi.Add($"{ten}: hình \"{kn.Ten}\" chồng lên hình \"{t.KhungNhin[j].Ten}\".");
                    // Nội dung của hình bị cửa sổ cắt mất (trừ hình tách nhiều tờ tại đường nối là chủ ý; tách theo chiều đứng thì không được cắt ngang bảng).
                    if (PhamViNoiDung.HopGiay(kn.Nguon) is Hop nd)
                    {
                        bool tach = kn.CuaSo.XMin > ds || kn.CuaSo.XMax < kn.Nguon.RongGiay - ds
                            || (t.DuongNoi.Any(d => !d.Doc) && !CatBang(kn.Nguon, kn.CuaSo.YMin) && !CatBang(kn.Nguon, kn.CuaSo.YMax));
                        if (!tach && (nd.XMin < kn.CuaSo.XMin - 1 || nd.XMax > kn.CuaSo.XMax + 1 || nd.YMin < kn.CuaSo.YMin - 1 || nd.YMax > kn.CuaSo.YMax + 1))
                            loi.Add($"{ten}: một phần hình \"{kn.Ten}\" nằm ngoài khung nhìn (bị cắt).");
                    }
                    // Cỡ chữ in ra
                    foreach (var ch in kn.Nguon.ThucThe.OfType<Chu>().Where(e => !string.IsNullOrWhiteSpace(e.NoiDung)))
                    {
                        double h = ch.ChieuCao / kn.TyLe;
                        if (h < (ch.LaDich ? coMin * DichBanVe.CoNhoNhat : coMin) - 1e-6) { loi.Add($"{ten}: chữ \"{ch.NoiDung}\" cao {h:0.0#} mm khi in, nhỏ hơn {coMin} mm."); break; }
                    }
                    if (daKiemHinh.Add(kn.Nguon))
                        foreach (var l in KiemTraBanVe.KiemTra(kn.Nguon, c, khungNhin: !kn.ToRieng)) loi.Add($"{ten} – {kn.Ten}: {l}");
                }
                foreach (var ch in t.Giay.ThucThe.OfType<Chu>().Where(e => !string.IsNullOrWhiteSpace(e.NoiDung)))
                    if (ch.ChieuCao < (ch.LaDich ? coMin * DichBanVe.CoNhoNhat : coMin) - 1e-6) { loi.Add($"{ten}: chữ \"{ch.NoiDung}\" cao {ch.ChieuCao:0.0#} mm, nhỏ hơn {coMin} mm."); break; }
                // Khối bảng (danh mục, ghi chú) không chồng nhau, không đè khung tên
                for (int i = 0; i < t.KhoiDat.Count; i++)
                {
                    var v = t.KhoiDat[i].ViTri;
                    if (Cat(v, oKhungTen, ds)) loi.Add($"{ten}: bảng đè lên khung tên.");
                    if (v.XMin < khung.XMin - ds || v.YMin < khung.YMin - ds || v.XMax > khung.XMax + ds || v.YMax > khung.YMax + ds) loi.Add($"{ten}: bảng tràn ra ngoài khung.");
                    for (int j = i + 1; j < t.KhoiDat.Count; j++) if (Cat(v, t.KhoiDat[j].ViTri, ds)) loi.Add($"{ten}: hai bảng chồng nhau.");
                }
            }

            // Danh mục liệt kê đủ và đúng số tờ
            var chuDm = bo.To.Where(t => t.Loai == LoaiToHoSo.DanhMuc).SelectMany(t => t.Giay.ThucThe.OfType<Chu>().Where(e => !e.ThuocKhungTen)).Select(e => e.NoiDung).ToHashSet();
            if (bo.To.Any(t => t.Loai == LoaiToHoSo.DanhMuc)) foreach (var t in bo.ToDanhSo)
                if (!chuDm.Contains(t.KyHieu)) loi.Add($"Danh mục thiếu tờ {t.KyHieu}.");
            return loi;
        }

        /// <summary>Đường cắt ngang tại cao độ giấy <paramref name="y"/> có đi qua nét đứng của bảng nào không.</summary>
        private static bool CatBang(ToBanVe to, double y)
        {
            double z = to.GocGiay.Y + y * to.TyLe;
            return to.ThucThe.OfType<DuongThang>().Any(d => d.Lop == "KT-BANG" && Math.Abs(d.Dau.X - d.Cuoi.X) < 1e-6 && Math.Min(d.Dau.Y, d.Cuoi.Y) < z - to.TyLe && Math.Max(d.Dau.Y, d.Cuoi.Y) > z + to.TyLe);
        }

        private static bool Cat(Hop a, Hop b, double ds) => a.XMin < b.XMax - ds && a.XMax > b.XMin + ds && a.YMin < b.YMax - ds && a.YMax > b.YMin + ds;
    }
}
