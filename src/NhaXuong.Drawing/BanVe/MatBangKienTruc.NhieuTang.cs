using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Xưởng nhiều tầng: mặt bằng tầng trên (tường, cửa, buồng thang, lỗ sàn của tầng đó) và dốc xe lên cao vẽ trên mọi tầng.</summary>
    public sealed partial class MatBangKienTruc
    {
        /// <summary>Tầng của xưởng nhiều tầng (2…n). Bỏ trống: tầng 1 (nền).</summary>
        public int? TangXuong { get; set; }

        public static string TenToTangXuong(int tang, double z) =>
            $"MẶT BẰNG TẦNG {tang} (SÀN {(z / 1000).ToString("+0.000", CultureInfo.InvariantCulture)})";

        private NhieuTangDinhVi? NT => KT.NhieuTang;
        private bool LaTangTren => !LaVp && TangXuong is int t && t >= 2;

        private double NgoaiDocXe => NT?.DocXe is { } d ? Math.Max(KT.Nen.YMin - d.Y0, d.Y1 - KT.Nen.YMax) : 0;

        /// <summary>Tên các sân đỗ xe: mỗi sân một danh sách chỗ đặt theo thứ tự ưu tiên; ghi sau mã cửa để tự tránh mã cửa.</summary>
        private readonly List<List<Chu>> _tenSanDo = new();
        private void VeTenSanDo() { foreach (var cs in _tenSanDo) Them(cs.FirstOrDefault(k => ConCho(k, 0.2)) ?? cs[0]); }

        /// <summary>Dốc xe (mọi tầng), lỗ sàn và cốt sàn (tầng trên).</summary>
        private void VeNhieuTang()
        {
            if (NT == null || LaVp) return;
            double ch = Co(2.0) * _s;
            if (LaTangTren)
            {
                var san = NT.San.FirstOrDefault(s => s.Tang == Tang);
                if (san != null)
                    foreach (var lo in san.Lo)
                    {
                        // Lỗ sàn của buồng thang đã thể hiện bằng thang; lỗ khác gạch chéo.
                        if (NT.Buong.Any(b => lo.X0 >= b.X0 - 1 && lo.X1 <= b.X1 + 1 && lo.Y0 >= b.Y0 - 1 && lo.Y1 <= b.Y1 + 1)) continue;
                        var p = new[] { new Diem(lo.X0, lo.Y0), new Diem(lo.X1, lo.Y0), new Diem(lo.X1, lo.Y1), new Diem(lo.X0, lo.Y1) };
                        _to.Them(new DaTuyen("KT-THANG-KHUAT", p, true));
                        _to.Them(new DuongThang("KT-THANG-KHUAT", p[0], p[2]));
                        _to.Them(new DuongThang("KT-THANG-KHUAT", p[1], p[3]));
                    }
            }
            var dx = NT.DocXe;
            if (dx == null) return;
            double yi = dx.YTrong, yo = dx.YNgoai, g = dx.GoChan;
            double sg = Math.Sign(yo - yi);
            foreach (var d in dx.Doan)
            {
                double x0 = Math.Min(d.X0, d.X1), x1 = Math.Max(d.X0, d.X1);
                // Bản dốc: đoạn tới cao độ tầng đang xem trở xuống nét liền, phần cao hơn mặt phẳng cắt nét khuất.
                double zCat = NT.ZTang(Tang) + KT.CaoMatPhangCat;
                bool tren = Math.Min(d.Z0, d.Z1) > zCat;
                string lop = tren ? "KT-NEN-KHE" : "KT-NEN";
                var p = new[] { new Diem(x0, yi), new Diem(x1, yi), new Diem(x1, yo), new Diem(x0, yo) };
                _to.Them(new DaTuyen(lop, p, true));
                // Gờ chắn bánh hai bên
                _to.Them(new DuongThang(lop, new Diem(x0, yi + sg * g), new Diem(x1, yi + sg * g)));
                _to.Them(new DuongThang(lop, new Diem(x0, yo - sg * g), new Diem(x1, yo - sg * g)));
                double ym = (yi + yo) / 2;
                if (d.LaSan)
                {
                    string cao = (d.Z0 / 1000).ToString("+0.000", CultureInfo.InvariantCulture);
                    // Sân đỗ thường có cửa mở ra: thử dời tên quanh tâm sân để không đè mã cửa.
                    // Tên đủ không có chỗ thì ghi gọn (bản vẽ đang là của chính tầng đó).
                    var cs = new[] { $"SÂN ĐỖ TẦNG {d.TangSan} {cao}", $"SÂN ĐỖ {cao}" }.SelectMany(nd => new[] { (0.5, 0.5), (0.5, 0.3), (0.5, 0.7), (0.35, 0.5), (0.65, 0.5), (0.35, 0.3), (0.65, 0.3), (0.35, 0.7), (0.65, 0.7), (0.5, 0.85), (0.5, 0.15) }
                        .Concat(from kx in new[] { 0.5, 0.42, 0.58, 0.34, 0.66, 0.26, 0.74, 0.2, 0.8 } from ky in new[] { 0.5, 0.4, 0.6, 0.3, 0.7, 0.2, 0.8, 0.9 } select (kx, ky))
                        .Concat(new[] { (0.5, 1.12), (0.5, 1.25), (0.3, 1.12), (0.7, 1.12), (0.5, 1.4) })   // hết chỗ trong sân: ghi sát mép ngoài
                        .Select(k => new Chu { Lop = "KT-THANG-CHU", NoiDung = nd, ViTri = new Diem(x0 + (x1 - x0) * k.Item1, yi + (yo - yi) * k.Item2), ChieuCao = Math.Min(ch, Math.Abs(yo - yi) * 0.35), CanLe = CanLe.Giua })).ToList();
                    _tenSanDo.Add(cs);
                }
                else
                {
                    // Mũi tên hướng lên dốc + độ dốc
                    double xa = d.Z1 > d.Z0 ? d.X0 : d.X1, xb = d.Z1 > d.Z0 ? d.X1 : d.X0;
                    double u = Math.Sign(xb - xa), len = Math.Abs(xb - xa);
                    var a = new Diem(xa + u * 0.1 * len, ym); var b = new Diem(xb - u * 0.1 * len, ym);
                    _to.Them(new DuongThang("KT-THANG-MUITEN", a, b));
                    double r = 0.8 * _s, dai = 2.5 * _s;
                    _to.Them(new ToMau("KT-THANG-MUITEN", new[] { b, new Diem(b.X - u * dai, b.Y + r), new Diem(b.X - u * dai, b.Y - r) }, MauToMau.Dac));
                    string nd = $"DỐC LÊN i = {d.DoDoc.ToString("0.#", CultureInfo.InvariantCulture).Replace('.', ',')}%";
                    Them(new Chu { Lop = "KT-THANG-CHU", NoiDung = nd, ViTri = new Diem((x0 + x1) / 2, ym + sg * 0.3 * _s), ChieuCao = Math.Min(ch, Math.Abs(yo - yi) * 0.3), CanLe = sg < 0 ? CanLe.GiuaTren : CanLe.GiuaDuoi });
                }
            }
            // Khung đỡ BTCT: hai cột vuông tại mỗi khung
            double c = 400;
            foreach (var x in dx.KhungDo)
                foreach (var y in new[] { yi + sg * c / 2, yo - sg * c / 2 })
                {
                    var p = new[] { new Diem(x - c / 2, y - c / 2), new Diem(x + c / 2, y - c / 2), new Diem(x + c / 2, y + c / 2), new Diem(x - c / 2, y + c / 2) };
                    _to.Them(new ToMau("KT-COT", p, MauToMau.Dac));
                }
        }
    }
}
