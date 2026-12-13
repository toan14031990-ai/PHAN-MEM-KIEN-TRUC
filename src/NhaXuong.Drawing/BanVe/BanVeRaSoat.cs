using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.RaSoat;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Mặt bằng rà soát thoát nạn (mốc 12): dùng lại mặt bằng kiến trúc của tầng, phủ thêm lối ra được tính, đường đẳng khoảng cách
    /// thoát nạn (từ lưới đường đi của bộ rà soát), điểm xa nhất, vị trí đánh số các lỗi / cảnh báo và bảng kết quả.</summary>
    public static class BanVeRaSoat
    {
        public const string TenBanVe = "MẶT BẰNG RÀ SOÁT THOÁT NẠN";
        private static string S(double v, string f = "0.#") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>Một tờ cho tầng 1 (toàn nhà) và một tờ cho mỗi tầng trên của khối văn phòng có lưới thoát nạn.</summary>
        public static List<(string Duoi, ToBanVe To)> Ve(MoHinhDaDung m, KetQuaRaSoat kq, ChuanBanVe c, string ngay, string kho = "A1")
        {
            var ds = new List<(string, ToBanVe)>();
            var tangs = new List<int> { 1 };
            tangs.AddRange(kq.Luoi.Where(l => l.Tang > 1).Select(l => l.Tang).Distinct().OrderBy(t => t));
            int tong = tangs.Count, so = 0;
            string tienTo = string.IsNullOrWhiteSpace(m.CongTrinh.ThongTin.MaHoSo) ? "" : m.CongTrinh.ThongTin.MaHoSo + "-";
            foreach (var t in tangs)
            {
                so++;
                var tc = new TuyChonMatBang { KhoGiay = kho, Ngay = ngay, SoTo = $"{so:00}/{tong:00}", KyHieu = $"{tienTo}RS-{so:00}" };
                bool xuongTang = m.KienTruc.NhieuTang != null;
                var mb = xuongTang
                    ? new MatBangKienTruc(m, c, tc) { TangXuong = t == 1 ? null : t, TieuDeThay = t == 1 ? TenBanVe : $"{TenBanVe} – TẦNG {t}" }
                    : new MatBangKienTruc(m, c, tc, null, t == 1 ? null : t) { TieuDeThay = t == 1 ? TenBanVe : $"{TenBanVe} – TẦNG {t} KHỐI VĂN PHÒNG" };
                var luoi = kq.Luoi.FirstOrDefault(l => l.Tang == t);
                var muc = kq.Muc.Where(x => x.KetLuan != KetLuan.Dat && x.MucDo != MucDo.ThongTin && ThuocTang(x, t)).ToList();
                var danhSo = new Dictionary<MucRaSoat, int>();
                int n = 0;
                foreach (var x in muc.Where(x => x.Diem != null)) danhSo[x] = ++n;

                var bang = new List<string[]> { new[] { "SỐ", "MÃ", "NỘI DUNG", "MỨC" } };
                foreach (var x in muc.Take(24))
                    bang.Add(new[] { danhSo.TryGetValue(x, out var k) ? k.ToString() : "–", x.Ma, $"{x.DoiTuong}, {x.ViTri}: {x.GiaTri} (yêu cầu {x.GioiHan}). {x.CanCu}", x.MucDo == MucDo.Loi ? "LỖI" : "C.BÁO" });
                if (muc.Count > 24) bang.Add(new[] { "", "", $"… còn {muc.Count - 24} mục, xem báo cáo rà soát.", "" });
                if (muc.Count == 0) bang.Add(new[] { "", "", "Không có lỗi / cảnh báo trên tầng này.", "" });
                double W = c.KhungTen.Rong;
                mb.BangThem.Add(("KẾT QUẢ RÀ SOÁT", new[] { 10.0, 14, W - 10 - 14 - 15, 15 }, bang));

                var tom = new List<string[]> { new[] { "", "DIỄN GIẢI" } };
                tom.Add(new[] { "", $"{BaoCaoRaSoat.KetLuanChung(kq)} Chi tiết, điều khoản, đề xuất: báo cáo rà soát kèm theo." });
                var tn = kq.Muc.FirstOrDefault(x => x.Ma == (t == 1 ? "TN-06" : "TN-10") && x.DoiTuong != "Vùng kín" && (t == 1 || x.Tang == $"Tầng {t}"));
                if (tn != null) tom.Add(new[] { "", $"Khoảng cách thoát nạn lớn nhất {tn.GiaTri} (giới hạn {tn.GioiHan}), đo theo đường đi thực; số liệu {(tn.TrangThai == TrangThaiDoiChieu.DaDoiChieu ? "đã đối chiếu" : "tham khảo – cần đối chiếu")}." });
                tom.Add(new[] { "O", "Lối ra thoát nạn được tính (cửa đi mở bản lề ra ngoài nhà / lối vào buồng thang)." });
                tom.Add(new[] { "—", $"Đường đẳng khoảng cách thoát nạn tới lối ra gần nhất, ghi số mét." });
                tom.Add(new[] { "×", "Điểm xa nhất tới lối ra gần nhất." });
                tom.Add(new[] { "(n)", "Vị trí lỗi (đỏ) / cảnh báo (cam), số thứ tự theo bảng KẾT QUẢ RÀ SOÁT." });
                mb.BangThem.Add(("TÓM TẮT RÀ SOÁT", new[] { 12.0, W - 12 }, tom));

                mb.VeThem = to => VePhu(to, luoi, danhSo);
                ds.Add((t == 1 ? "RA-SOAT" : $"RA-SOAT-TANG-{t}", mb.Tao()));
            }
            return ds;
        }

        private static bool ThuocTang(MucRaSoat x, int t)
        {
            // "Tầng 2", "Tầng 1→2" (thang: hiện ở tầng chân), các mục khác (gian xưởng, cao độ, toàn nhà) thuộc tầng 1.
            if (x.Tang.StartsWith("Tầng "))
            {
                var s = x.Tang.Substring(5);
                int k = s.IndexOf('→');
                if (int.TryParse(k >= 0 ? s.Substring(0, k) : s, out var so)) return so == t;
            }
            return t == 1;
        }

        /// <summary>Vùng đã có chữ / kích thước / đầu trục trên tờ, để đặt chữ rà soát không đè.</summary>
        private sealed class ChoTrong
        {
            private readonly List<Hop> _ban = new();
            public ChoTrong(ToBanVe to)
            {
                double caoKt = 2.5 * to.TyLe;
                foreach (var t in to.ThucThe)
                    switch (t)
                    {
                        case Chu c when !string.IsNullOrWhiteSpace(c.NoiDung): _ban.Add(DoDacChu.HopBao(c)); break;
                        case KichThuocThang k: _ban.Add(DoDacChu.HopChuKichThuoc(k, caoKt)); break;
                        case DuongTron d when d.Lop == "KT-DAUTRUC": _ban.Add(new Hop(d.Tam.X - d.BanKinh, d.Tam.Y - d.BanKinh, d.Tam.X + d.BanKinh, d.Tam.Y + d.BanKinh)); break;
                    }
            }
            public bool Trong(Hop h) => !_ban.Any(b => b.Cat(h));
            public void Them(Hop h) => _ban.Add(h);
        }

        private static void VePhu(ToBanVe to, LuoiThoatNan? l, Dictionary<MucRaSoat, int> danhSo)
        {
            double h = to.Giay(2.5);
            var cho = new ChoTrong(to);
            double du = to.Giay(0.8);
            if (l != null)
            {
                // Lối ra.
                foreach (var (p, _) in l.LoiRa) to.Them(new DuongTron("RS-LOI-RA", new Diem(p.X, p.Y), to.Giay(3)));
                // Đường đẳng khoảng cách.
                double max = 0; Diem2 pMax = default;
                for (int j = 0; j < l.Ny; j++) for (int i = 0; i < l.Nx; i++) { double v = l[i, j]; if (!double.IsNaN(v) && !double.IsInfinity(v) && v > max) { max = v; pMax = l.Tam(i, j); } }
                double buoc = max > 80 ? 20 : max > 30 ? 10 : 5;
                double yGiua = l.Y0 + l.Ny * l.O / 2;
                for (double muc = buoc; muc < max - 1e-6; muc += buoc)
                {
                    var doan = DuongDang(l, muc);
                    foreach (var (a, b) in doan) to.Them(new DuongThang("RS-DANG-KC", new Diem(a.X, a.Y), new Diem(b.X, b.Y)));
                    // Ghi số mét ở chỗ trống gần trục giữa nhà.
                    foreach (var (da, db) in doan.OrderBy(d => Math.Abs((d.A.Y + d.B.Y) / 2 - yGiua)).Take(400))
                    {
                        var c = new Chu { Lop = "RS-CHU", NoiDung = S(muc, "0") + " m", ViTri = new Diem((da.X + db.X) / 2, (da.Y + db.Y) / 2), ChieuCao = h * 0.9, CanLe = CanLe.Giua, Nhom = $"RS-DANG-{muc}" };
                        var hb = DoDacChu.HopBao(c);
                        if (!cho.Trong(hb.No(du))) continue;
                        cho.Them(hb); to.Them(c); break;
                    }
                }
                // Điểm xa nhất: dấu × và chữ đặt ở góc phần tư còn trống.
                if (max > 0)
                {
                    double r = to.Giay(2.5);
                    to.Them(new DuongThang("RS-XA-NHAT", new Diem(pMax.X - r, pMax.Y - r), new Diem(pMax.X + r, pMax.Y + r)) { Nhom = "RS-XA" });
                    to.Them(new DuongThang("RS-XA-NHAT", new Diem(pMax.X - r, pMax.Y + r), new Diem(pMax.X + r, pMax.Y - r)) { Nhom = "RS-XA" });
                    foreach (var (dx, dy, cl) in new[] { (1.4, 0.6, CanLe.TraiDuoi), (-1.4, 0.6, CanLe.PhaiDuoi), (1.4, -0.6, CanLe.TraiTren), (-1.4, -0.6, CanLe.PhaiTren),
                                                         (1.4, 3.0, CanLe.TraiDuoi), (-1.4, 3.0, CanLe.PhaiDuoi), (1.4, -3.0, CanLe.TraiTren), (-1.4, -3.0, CanLe.PhaiTren) })
                    {
                        var c = new Chu { Lop = "RS-CHU", NoiDung = $"XA NHẤT {S(max)} m", ViTri = new Diem(pMax.X + r * dx, pMax.Y + r * dy), ChieuCao = h, CanLe = cl, Nhom = "RS-XA" };
                        var hb = DoDacChu.HopBao(c);
                        if (!cho.Trong(hb.No(du))) continue;
                        cho.Them(hb); to.Them(c); break;
                    }
                }
            }
            // Vị trí lỗi / cảnh báo: vòng số đặt lệch khỏi điểm (8 hướng, 2 khoảng) có đường dẫn, chọn chỗ không đè chữ.
            foreach (var kv in danhSo)
            {
                var x = kv.Key; int so = kv.Value;
                var p = new Diem(x.Diem!.Value.X, x.Diem.Value.Y);
                string lop = x.MucDo == MucDo.Loi ? "RS-LOI" : "RS-CANH-BAO";
                double r = to.Giay(3.2);
                Diem q = new(p.X + r * 2.2, p.Y + r * 2.2);
                bool duoc = false;
                foreach (var k in new[] { 2.2, 3.6, 5.0 })
                {
                    foreach (var g in new[] { 45, 135, 315, 225, 90, 0, 180, 270 })
                    {
                        var thu = new Diem(p.X + r * k * Math.Cos(g * Math.PI / 180), p.Y + r * k * Math.Sin(g * Math.PI / 180));
                        if (!cho.Trong(new Hop(thu.X - r, thu.Y - r, thu.X + r, thu.Y + r).No(du))) continue;
                        q = thu; duoc = true; break;
                    }
                    if (duoc) break;
                }
                cho.Them(new Hop(q.X - r, q.Y - r, q.X + r, q.Y + r));
                var huong = new Diem(q.X - p.X, q.Y - p.Y); double dd = huong.DoDai;
                to.Them(new DuongThang(lop, p, new Diem(q.X - huong.X / dd * r, q.Y - huong.Y / dd * r)) { Nhom = $"RS-M{so}" });
                to.Them(new DuongTron(lop, q, r) { Nhom = $"RS-M{so}" });
                to.Them(new Chu { Lop = lop, NoiDung = so.ToString(), ViTri = q, ChieuCao = h, CanLe = CanLe.Giua, Nhom = $"RS-M{so}" });
            }
        }

        /// <summary>Đường đẳng trị (marching squares) trên lưới khoảng cách, bỏ ô bị chặn / không tới được.</summary>
        private static List<(Diem2 A, Diem2 B)> DuongDang(LuoiThoatNan l, double muc)
        {
            var kq = new List<(Diem2, Diem2)>();
            for (int j = 0; j + 1 < l.Ny; j++)
                for (int i = 0; i + 1 < l.Nx; i++)
                {
                    double a = l[i, j], b = l[i + 1, j], c = l[i + 1, j + 1], d = l[i, j + 1];
                    if (!HuuHan(a) || !HuuHan(b) || !HuuHan(c) || !HuuHan(d)) continue;
                    Diem2 pa = l.Tam(i, j), pb = l.Tam(i + 1, j), pc = l.Tam(i + 1, j + 1), pd = l.Tam(i, j + 1);
                    var cat = new List<Diem2>();
                    void Canh(double v1, double v2, Diem2 p1, Diem2 p2)
                    {
                        if ((v1 < muc) == (v2 < muc)) return;
                        double t = (muc - v1) / (v2 - v1);
                        cat.Add(p1 + (p2 - p1) * t);
                    }
                    Canh(a, b, pa, pb); Canh(b, c, pb, pc); Canh(c, d, pc, pd); Canh(d, a, pd, pa);
                    if (cat.Count == 2) kq.Add((cat[0], cat[1]));
                    else if (cat.Count == 4) { kq.Add((cat[0], cat[1])); kq.Add((cat[2], cat[3])); }
                }
            return kq;
        }

        private static bool HuuHan(double v) => !double.IsNaN(v) && !double.IsInfinity(v);
    }
}
