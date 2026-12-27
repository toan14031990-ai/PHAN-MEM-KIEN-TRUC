using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    public sealed partial class BoTriKienTruc
    {
        /// <summary>Cầu thang đã có khu vệ sinh trong khoảng này thì khu thêm ưu tiên thang khác, mm.</summary>
        private const double GanThangWc = 8000;
        /// <summary>Khu thêm để cách buồng thang nhà nhiều tầng chừng này, để tường ngoài còn chỗ mở lối vào chữa cháy, mm.</summary>
        private const double CachBuongThangWc = 3000;

        /// <summary>
        /// Khu vệ sinh người dùng thêm (kienTruc.veSinhTheoNguoi.them), đặt sau các khu phần mềm tự chia theo số người chung: mỗi khu có số người, mẫu riêng,
        /// nằm trọn trong một gian, mọi tầng cùng chỗ. Chỗ mặc định: gần cầu thang chưa có khu vệ sinh, thang nào cũng có rồi thì xa các khu đã có nhất.
        /// </summary>
        private void DungVeSinhThem()
        {
            var ds = _kt.VeSinhTheoNguoi.Them;
            if (ds.Count == 0) return;
            int soChung = _kq.KhuVeSinh.Count;
            var daDat = _kq.KhuVeSinh.ToList();
            var viec = new List<(int I, SoThietBiVeSinh So)>();
            for (int i = 0; i < ds.Count; i++)
            {
                int nam = ds[i].SoNam ?? 0, nu = ds[i].SoNu ?? 0; string p = $"{PathWc}.them[{i}]";
                if (nam < 0 || nam > 5000) { _tb.Loi(p + ".soNam", "Số nam mỗi ca phải từ 0 đến 5000."); continue; }
                if (nu < 0 || nu > 5000) { _tb.Loi(p + ".soNu", "Số nữ mỗi ca phải từ 0 đến 5000."); continue; }
                if (nam + nu == 0) continue;
                bool motPhong = ds[i].Mau == MauVeSinh.RuaTayChung && (nam == 0 || nu == 0);
                if (motPhong) _tb.ThongTin(p + ".mau", "Mẫu rửa tay chung cần có cả nam và nữ. Khu chỉ có một phòng nên vẽ theo mẫu 1.");
                viec.Add((i, SoThietBiVeSinh.Tinh(nam, nu) with { Mau = motPhong ? MauVeSinh.TieuVachGiua : ds[i].Mau }));
            }
            // Khu người dùng đã kéo được giữ chỗ trước.
            foreach (var (i, so) in viec.OrderBy(v => ds[v.I].Cho == null ? 1 : 0).ThenBy(v => v.I))
            {
                int thu = soChung + i + 1; string p = $"{PathWc}.them[{i}]";
                var thuNha = DungThu(daDat);
                var khu = daDat.Select(k => (O: new Hinh4(k.X0, k.Y0, k.X1, k.Y1), Ten: $"khu vệ sinh WC{k.Thu}")).ToList();
                var cung = VatCanWc(thuNha, boCuaTuDat: true); var cuaTuDat = VatCanWc(thuNha).Except(cung).ToList();
                cung.AddRange(khu);
                bool NhuongDuoc(Mat m, double x0) => CuaNhuongDuoc(daDat.Append(KhuTai(thu, so, m, x0)).ToList(), cuaTuDat, thuNha);

                (Mat M, double X0)? chon = null;
                if (ds[i].Cho is { } d)
                {
                    var m = _mat.FirstOrDefault(x => x.TheoX && x.Truc == d.SangTruc);
                    var t = _l.TrucNgangChinh.ToList(); int g = t.FindIndex(x => x.Ten == d.SangTuTruc);
                    string? lyDo = m == null || g < 0 || g >= t.Count - 1 ? "không còn gian này" : LyDoVuongWc(m, t[g].ToaDo, t[g + 1].ToaDo, t[g].ToaDo + d.Cach, so, cung);
                    if (lyDo == null && !NhuongDuoc(m!, t[g].ToaDo + d.Cach)) lyDo = LyDoVuongWc(m!, t[g].ToaDo, t[g + 1].ToaDo, t[g].ToaDo + d.Cach, so, cuaTuDat);
                    if (lyDo == null) chon = (m!, t[g].ToaDo + d.Cach);
                    else _tb.CanhBao(p + ".cho", $"Khu vệ sinh WC{thu} đã dời sang trục {d.SangTruc}, gian {d.SangTuTruc}: {lyDo}. Khu về chỗ phần mềm chọn.");
                }
                // Coi cửa đi tự bố trí là dời được trước; dời mà thiếu cửa hoặc cửa cách nhau quá xa thì giữ nguyên cửa.
                if (chon == null && ChoKhuThem(so, cung, cuaTuDat, thuNha, khu) is { } c && NhuongDuoc(c.M, c.X0)) chon = c;
                chon ??= ChoKhuThem(so, cung.Concat(cuaTuDat).ToList(), new List<(Hinh4 O, string Ten)>(), thuNha, khu);
                if (chon is not { } cho)
                {
                    _tb.CanhBao(p, $"Không tìm được chỗ cho khu vệ sinh thêm {i + 1} ({so.MoTa}): khu dài {DinhDang.Met(CoKhuWc(so).Dai)}, phải lọt giữa hai cột ở mặt dọc nhà. Bản vẽ chưa có khu này; hãy giảm số người của khu, hoặc xóa khu rồi thêm hai khu nhỏ.");
                    continue;
                }
                DungMotKhuWc(thu, so, cho.M, cho.X0);
                var moi = _kq.KhuVeSinh[_kq.KhuVeSinh.Count - 1] with { Them = i };
                _kq.KhuVeSinh[_kq.KhuVeSinh.Count - 1] = moi;
                daDat.Add(moi);
                _tb.ThongTin(p, $"Khu vệ sinh thêm WC{thu} cho {ds[i].SoNam ?? 0} nam, {ds[i].SoNu ?? 0} nữ mỗi ca{(_kq.SoTangXuong > 1 ? ", mỗi tầng" : "")}: {so.MoTa}. Căn cứ {SoThietBiVeSinh.CanCu}.");
            }
        }

        private (Mat M, double X0)? ChoKhuThem(SoThietBiVeSinh so, List<(Hinh4 O, string Ten)> vat, List<(Hinh4 O, string Ten)> cuaTuDat, MoHinhKienTruc thu, List<(Hinh4 O, string Ten)> khu)
        {
            static double Cach(Hinh4 a, Hinh4 b) => Math.Max(0, Math.Max(a.X0 - b.X1, b.X0 - a.X1)) + Math.Max(0, Math.Max(a.Y0 - b.Y1, b.Y0 - a.Y1));
            bool nhieuTang = _ct.KhoiNha.LaNhieuTang;
            var thang = (thu.NhieuTang?.Buong ?? new List<BuongThangDinhVi>()).Where(b => !b.LaThangMay).Select(b => new Hinh4(b.X0, b.Y0, b.X1, b.Y1)).ToList();
            if (thang.Count == 0) thang = thu.CauThang.Where(t => !t.TrongVanPhong).Select(t => { var h = t.HopBao; return new Hinh4(h.X0, h.Y0, h.X1, h.Y1); }).ToList();
            var trong = thang.Where(t => khu.All(k => Cach(t, k.O) > GanThangWc)).ToList();
            double dai = CoKhuWc(so).Dai;
            (Mat M, double X0)? tot = null; double diemTot = double.MaxValue;
            foreach (var m in _mat.Where(x => x.TheoX))
                foreach (var (a, b) in GianWc(m))
                    foreach (double x0 in ChoTrongWc(m, a, b, so, vat).SelectMany(q => new[] { q.A, q.B - dai }))
                    {
                        var h = KhungKhuWc(m, x0, so);
                        double diem = trong.Count > 0 ? trong.Min(t => Cach(t, h)) : khu.Count > 0 ? -khu.Min(k => Cach(k.O, h)) : Cach(new Hinh4(0, B, 0, B), h);
                        if (cuaTuDat.Any(v => Cham(v.O, h))) diem += LoiKhiDoiCua;
                        if (nhieuTang && thang.Any(q => q.Y0 < h.Y1 && q.Y1 > h.Y0 && Math.Max(h.X0 - q.X1, q.X0 - h.X1) < CachBuongThangWc)) diem += 1e6; // chỉ khi hết chỗ khác
                        if (diem < diemTot - 1) { diemTot = diem; tot = (m, x0); }
                    }
            return tot;
        }
    }
}
