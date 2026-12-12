using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.NoiLuc
{
    /// <summary>Điểm tính nội lực trên một phần tử khung.</summary>
    public sealed class DiemTinh
    {
        public string PhanTu { get; set; } = "";
        public int Thanh { get; set; }
        /// <summary>Khoảng cách từ đầu thanh (m).</summary>
        public double XThanh { get; set; }
        /// <summary>Khoảng cách từ đầu phần tử (m).</summary>
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        /// <summary>Điểm đưa vào bảng (đầu, cuối, giữa thanh) – các điểm khác chỉ dùng vẽ biểu đồ và tìm cực trị.</summary>
        public bool VaoBang { get; set; }
    }

    /// <summary>Giá trị bao của một đại lượng tại một điểm: lớn nhất / nhỏ nhất, tổ hợp gây ra và nội lực tương ứng.</summary>
    public sealed class GiaTriBao
    {
        public double Max = double.NegativeInfinity, Min = double.PositiveInfinity;
        public int ToHopMax = -1, ToHopMin = -1;
        public NoiLucTietDien TuongUngMax, TuongUngMin;
        public void Xet(double v, int th, NoiLucTietDien nl)
        {
            if (v > Max) { Max = v; ToHopMax = th; TuongUngMax = nl; }
            if (v < Min) { Min = v; ToHopMin = th; TuongUngMin = nl; }
        }
    }

    public sealed class BaoDiem
    {
        public GiaTriBao M { get; } = new();
        public GiaTriBao N { get; } = new();
        public GiaTriBao V { get; } = new();
    }

    /// <summary>Giải một khung ngang: nội lực từng trường hợp tải tại các điểm tính, tổ hợp, bao nội lực (TTGH I), bao chuyển vị (TTGH II), phản lực.</summary>
    public sealed class PhanTichNoiLuc
    {
        public SoDoKhung Khung { get; }
        public SoDoTinh SoDo => Khung.SoDo;
        public GiaiKhung Giai { get; }
        public List<DiemTinh> Diem { get; } = new();
        /// <summary>[trường hợp][điểm]</summary>
        public NoiLucTietDien[][] TheoTruongHop { get; private set; } = Array.Empty<NoiLucTietDien[]>();
        public BaoDiem[] Bao { get; private set; } = Array.Empty<BaoDiem>();
        /// <summary>Bao chuyển vị nút theo tổ hợp tiêu chuẩn: [nút] (uY, uZ) m.</summary>
        public (GiaTriBao UY, GiaTriBao UZ)[] BaoChuyenVi { get; private set; } = Array.Empty<(GiaTriBao, GiaTriBao)>();
        /// <summary>Bao phản lực theo tổ hợp tính toán: nút → (RY, RZ, M).</summary>
        public Dictionary<int, (GiaTriBao RY, GiaTriBao RZ, GiaTriBao M)> BaoPhanLuc { get; } = new();
        public List<ToHopTinh> ToHopTinhToan { get; }
        public List<ToHopTinh> ToHopTieuChuan { get; }

        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;

        public PhanTichNoiLuc(SoDoKhung k, double buocDiem = 0.25)
        {
            Khung = k;
            Giai = GiaiKhung.Giai(k.SoDo);
            ToHopTinhToan = SoDo.ToHop.Where(t => t.TinhToan).ToList();
            ToHopTieuChuan = SoDo.ToHop.Where(t => !t.TinhToan).ToList();
            TaoDiem(buocDiem);
            TinhTruongHop();
            TinhBao();
        }

        private void TaoDiem(double buoc)
        {
            foreach (var p in Khung.PhanTu)
                foreach (var so in p.Thanh)
                {
                    var t = SoDo.Thanh[so];
                    double l = SoDo.ChieuDai(t);
                    int n = Math.Max(2, (int)Math.Ceiling(l / buoc));
                    if (n % 2 == 1) n++;
                    var a = SoDo.Nut[t.NutDau]; var b = SoDo.Nut[t.NutCuoi];
                    for (int i = 0; i <= n; i++)
                    {
                        double x = l * i / n;
                        Diem.Add(new DiemTinh
                        {
                            PhanTu = p.Ma, Thanh = so, XThanh = x, X = t.XDau + x,
                            Y = a.Y + (b.Y - a.Y) * i / n, Z = a.Z + (b.Z - a.Z) * i / n,
                            VaoBang = i == 0 || i == n || i == n / 2,
                        });
                    }
                }
        }

        private void TinhTruongHop()
        {
            int nc = Giai.KetQua.Count;
            TheoTruongHop = new NoiLucTietDien[nc][];
            for (int c = 0; c < nc; c++)
            {
                var kq = Giai.KetQua[c];
                var v = new NoiLucTietDien[Diem.Count];
                for (int i = 0; i < Diem.Count; i++)
                {
                    var d = Diem[i];
                    v[i] = GiaiKhung.NoiLucTai(kq, d.Thanh, d.XThanh, SoDo.ChieuDai(SoDo.Thanh[d.Thanh]));
                }
                TheoTruongHop[c] = v;
            }
        }

        private int ChiSoTruongHop(string ma) => Giai.KetQua.FindIndex(k => k.Ma == ma);

        /// <summary>Hệ số của tổ hợp theo chỉ số trường hợp (bỏ trường hợp không có trong khung).</summary>
        private List<(int C, double K)> HeSo(ToHopTinh th) =>
            th.HeSo.Select(kv => (C: ChiSoTruongHop(kv.Key), K: kv.Value)).Where(x => x.C >= 0 && x.K != 0).ToList();

        /// <summary>Nội lực tại điểm i theo tổ hợp.</summary>
        public NoiLucTietDien TheoToHop(ToHopTinh th, int i)
        {
            var r = new NoiLucTietDien();
            foreach (var (c, k) in HeSo(th)) r += TheoTruongHop[c][i] * k;
            return r;
        }

        public NoiLucTietDien TheoTruongHopMa(string ma, int i) => TheoTruongHop[ChiSoTruongHop(ma)][i];

        private void TinhBao()
        {
            int nd = Diem.Count;
            Bao = new BaoDiem[nd];
            for (int i = 0; i < nd; i++) Bao[i] = new BaoDiem();
            var tmp = new NoiLucTietDien[nd];
            for (int h = 0; h < ToHopTinhToan.Count; h++)
            {
                var hs = HeSo(ToHopTinhToan[h]);
                Array.Clear(tmp, 0, nd);
                foreach (var (c, k) in hs)
                {
                    var v = TheoTruongHop[c];
                    for (int i = 0; i < nd; i++) tmp[i] += v[i] * k;
                }
                for (int i = 0; i < nd; i++)
                {
                    var nl = tmp[i];
                    Bao[i].M.Xet(nl.M, h, nl); Bao[i].N.Xet(nl.N, h, nl); Bao[i].V.Xet(nl.V, h, nl);
                }
                // phản lực
                foreach (var nut in SoDo.Nut.Where(n => n.Goi != LoaiGoi.Khong))
                {
                    double ry = 0, rz = 0, rm = 0;
                    foreach (var (c, k) in hs)
                        if (Giai.KetQua[c].PhanLuc.TryGetValue(nut.So, out var r)) { ry += k * r[0]; rz += k * r[1]; rm += k * r[2]; }
                    if (!BaoPhanLuc.TryGetValue(nut.So, out var b)) BaoPhanLuc[nut.So] = b = (new GiaTriBao(), new GiaTriBao(), new GiaTriBao());
                    var nl = new NoiLucTietDien(ry, rz, rm);
                    b.RY.Xet(ry, h, nl); b.RZ.Xet(rz, h, nl); b.M.Xet(rm, h, nl);
                }
            }
            BaoChuyenVi = new (GiaTriBao, GiaTriBao)[SoDo.Nut.Count];
            for (int n = 0; n < SoDo.Nut.Count; n++) BaoChuyenVi[n] = (new GiaTriBao(), new GiaTriBao());
            for (int h = 0; h < ToHopTieuChuan.Count; h++)
            {
                var hs = HeSo(ToHopTieuChuan[h]);
                for (int n = 0; n < SoDo.Nut.Count; n++)
                {
                    double uy = 0, uz = 0;
                    foreach (var (c, k) in hs) { uy += k * Giai.KetQua[c].ChuyenVi[3 * n]; uz += k * Giai.KetQua[c].ChuyenVi[3 * n + 1]; }
                    BaoChuyenVi[n].UY.Xet(uy, h, default); BaoChuyenVi[n].UZ.Xet(uz, h, default);
                }
            }
        }

        public string TenToHopTinhToan(int h) => h >= 0 && h < ToHopTinhToan.Count ? ToHopTinhToan[h].Ma : "";
        public string TenToHopTieuChuan(int h) => h >= 0 && h < ToHopTieuChuan.Count ? ToHopTieuChuan[h].Ma : "";

        // ───────────────────────────── bảng ─────────────────────────────

        private static double R(double v, int c = 3) => Math.Round(v, c) + 0.0;
        private static string So(double v, string f = "0.###") => v.ToString(f, Iv).Replace('.', ',');

        private string TenGoi(LoaiGoi g) => g switch { LoaiGoi.Ngam => "Ngàm", LoaiGoi.Khop => "Khớp", LoaiGoi.Truot => "Gối di động", _ => "" };

        public List<BangTinh> TaoBang(string tenCongTrinh)
        {
            var ds = new List<BangTinh>();
            var sd = SoDo;
            var b0 = new BangTinh { Ten = "ThongSo", TieuDe = $"SƠ ĐỒ TÍNH VÀ NỘI LỰC – {sd.Ten.ToUpperInvariant()} – {tenCongTrinh}", Cot = { "Thông số", "Giá trị", "Ghi chú" }, DoRong = { 40, 30, 110 } };
            b0.Them("Khung", Khung.Khung.Ten, $"X = {So(Khung.Khung.X)} m, nhận tải dải {So(Khung.Khung.XTrai)} ÷ {So(Khung.Khung.XPhai)} m (rộng {So(Khung.Khung.BeRongTai)} m)");
            b0.Them("Số nút / thanh", $"{sd.Nut.Count} / {sd.Thanh.Count}", $"{Khung.PhanTu.Count} phần tử khung");
            b0.Them("Trường hợp tải", sd.TruongHop.Count, "giá trị tiêu chuẩn, lấy từ module tải trọng (mốc 4)");
            b0.Them("Tổ hợp tính toán (TTGH I)", ToHopTinhToan.Count, "cơ bản, cơ bản tĩnh tải có lợi, đặc biệt – hệ số đã gồm γf × ψ");
            b0.Them("Tổ hợp tiêu chuẩn (TTGH II)", ToHopTieuChuan.Count, "dùng cho chuyển vị");
            b0.Them("Phương pháp", "PTHH thanh, ma trận độ cứng", "Thanh Euler–Bernoulli kể biến dạng dọc trục; bỏ qua biến dạng trượt, hiệu ứng P-Δ (mốc 8 xét); khớp đầu thanh khử tĩnh; nội lực dọc thanh phục hồi chính xác từ tải phân bố tuyến tính.");
            double du = Giai.KetQua.Max(k => Math.Max(Math.Abs(k.DuCanBang.FY), Math.Max(Math.Abs(k.DuCanBang.FZ), Math.Abs(k.DuCanBang.M))));
            b0.Them("Kiểm tra cân bằng", $"dư lớn nhất {du:0.0E+0}", "kN / kNm – tổng tải + tổng phản lực, mọi trường hợp (trang CanBang)");
            if (Giai.NutGiuXoayThem.Count > 0) b0.Them("Nút giữ xoay thêm", string.Join(", ", Giai.NutGiuXoayThem), "mọi thanh nối vào nút đều khớp: xoay nút không xác định, không ảnh hưởng nội lực");
            foreach (var g in sd.GiaThiet) b0.GhiChu.Add(g);
            b0.GhiChu.Add("Quy ước: Y ngang nhà từ trục A (m), Z cao độ (m). Lực dọc N dương khi kéo. M dương làm căng thớ phía −y địa phương: kèo/dầm (đi từ trái sang phải) căng thớ dưới; cột (đi từ chân lên đỉnh) căng thớ phía +Y (bên phải). V dương theo quy ước sức bền (V = dM/dx). Chuyển vị uY dương theo +Y, uZ dương hướng lên. Phản lực RY dương theo +Y, RZ dương hướng lên, M dương ngược chiều kim đồng hồ.");
            b0.GhiChu.Add("Tiết diện là SƠ BỘ (người dùng nhập hoặc kinh nghiệm); mốc 8 chọn tiết diện theo TCVN 5575/5574 và giải lại. Phần mềm là công cụ hỗ trợ: kỹ sư có chứng chỉ kiểm tra và ký.");
            ds.Add(b0);

            var bn = new BangTinh { Ten = "Nut", TieuDe = "NÚT SƠ ĐỒ TÍNH", Cot = { "Nút", "Y (m)", "Z (m)", "Gối", "Ghi chú" }, DoRong = { 8, 12, 12, 14, 40 } };
            foreach (var n in sd.Nut) bn.Them(n.So, R(n.Y, 4), R(n.Z, 4), TenGoi(n.Goi), n.GhiChu);
            ds.Add(bn);

            var bt = new BangTinh { Ten = "Thanh", TieuDe = "THANH, TIẾT DIỆN (SƠ BỘ), LIÊN KẾT", Cot = { "Thanh", "Phần tử", "Loại", "Nút đầu", "Nút cuối", "x đầu (m)", "x cuối (m)", "L (m)", "Tiết diện", "E (MPa)", "A (cm²)", "I (cm⁴)", "Khớp đầu", "Khớp cuối", "Nguồn tiết diện" }, DoRong = { 8, 12, 12, 9, 9, 10, 10, 9, 24, 10, 10, 12, 9, 9, 60 } };
            foreach (var t in sd.Thanh)
                bt.Them(t.So, t.PhanTu, t.Loai, t.NutDau, t.NutCuoi, R(t.XDau), R(t.XCuoi), R(sd.ChieuDai(t)), t.TietDien.Ten, R(t.TietDien.E / 1000, 0), R(t.TietDien.A * 1e4, 2), R(t.TietDien.I * 1e8, 0), t.KhopDau ? "khớp" : "", t.KhopCuoi ? "khớp" : "", t.TietDien.Nguon);
            ds.Add(bt);

            // Nội lực từng trường hợp tải tại điểm bảng
            var idx = Enumerable.Range(0, Diem.Count).Where(i => Diem[i].VaoBang).ToList();
            var bth = new BangTinh { Ten = "NoiLucTH", TieuDe = "NỘI LỰC TỪNG TRƯỜNG HỢP TẢI (GIÁ TRỊ TIÊU CHUẨN)", Cot = { "Phần tử", "Thanh", "x (m)", "Y (m)", "Z (m)", "Trường hợp", "N (kN)", "V (kN)", "M (kNm)" }, DoRong = { 10, 7, 9, 9, 9, 12, 11, 11, 11 } };
            for (int c = 0; c < Giai.KetQua.Count; c++)
                foreach (var i in idx)
                {
                    var d = Diem[i]; var v = TheoTruongHop[c][i];
                    bth.Them(d.PhanTu, d.Thanh, R(d.X), R(d.Y), R(d.Z), Giai.KetQua[c].Ma, R(v.N, 2), R(v.V, 2), R(v.M, 2));
                }
            bth.GhiChu.Add("Điểm bảng: đầu, giữa và cuối mỗi thanh tính (thanh chia tại nút liên kết, điểm đặt lực, điểm đổi tải). Tại điểm có lực tập trung nội lực nhảy bậc: hàng cuối thanh trước và hàng đầu thanh sau là hai phía của điểm đó.");
            ds.Add(bth);

            // Bao nội lực TTGH I
            var bb = new BangTinh
            {
                Ten = "BaoNoiLuc", TieuDe = "BAO NỘI LỰC – TỔ HỢP TÍNH TOÁN (TTGH I)",
                Cot = { "Phần tử", "x (m)", "Y (m)", "Z (m)", "Mmax", "N tư", "V tư", "TH", "Mmin", "N tư", "V tư", "TH", "Nmax", "M tư", "V tư", "TH", "Nmin", "M tư", "V tư", "TH", "|V|max", "M tư", "N tư", "TH" },
                DoRong = { 10, 8, 8, 8, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10 },
            };
            foreach (var i in idx)
            {
                var d = Diem[i]; var b = Bao[i];
                bool vMax = Math.Abs(b.V.Max) >= Math.Abs(b.V.Min);
                var vv = vMax ? b.V.Max : b.V.Min; var vt = vMax ? b.V.TuongUngMax : b.V.TuongUngMin; int vh = vMax ? b.V.ToHopMax : b.V.ToHopMin;
                bb.Them(d.PhanTu, R(d.X), R(d.Y), R(d.Z),
                    R(b.M.Max, 2), R(b.M.TuongUngMax.N, 2), R(b.M.TuongUngMax.V, 2), TenToHopTinhToan(b.M.ToHopMax),
                    R(b.M.Min, 2), R(b.M.TuongUngMin.N, 2), R(b.M.TuongUngMin.V, 2), TenToHopTinhToan(b.M.ToHopMin),
                    R(b.N.Max, 2), R(b.N.TuongUngMax.M, 2), R(b.N.TuongUngMax.V, 2), TenToHopTinhToan(b.N.ToHopMax),
                    R(b.N.Min, 2), R(b.N.TuongUngMin.M, 2), R(b.N.TuongUngMin.V, 2), TenToHopTinhToan(b.N.ToHopMin),
                    R(vv, 2), R(vt.M, 2), R(vt.N, 2), TenToHopTinhToan(vh));
            }
            bb.GhiChu.Add("Đơn vị kN, kNm. \"tư\" = nội lực tương ứng trong cùng tổ hợp (dùng chọn tiết diện ở mốc 8). Mã tổ hợp tra trong bảng ToHop của tệp TAI-TRONG.xlsx.");
            ds.Add(bb);

            // Cực trị bao theo phần tử (kể cả trong thân thanh)
            var bc = new BangTinh { Ten = "CucTri", TieuDe = "CỰC TRỊ BAO NỘI LỰC THEO PHẦN TỬ (TTGH I, KỂ CẢ ĐIỂM TRONG THÂN THANH)", Cot = { "Phần tử", "Đại lượng", "Giá trị", "x (m)", "Y (m)", "Z (m)", "Tổ hợp", "N tư", "V tư", "M tư" }, DoRong = { 10, 12, 12, 9, 9, 9, 12, 10, 10, 10 } };
            foreach (var p in Khung.PhanTu)
            {
                var ii = Enumerable.Range(0, Diem.Count).Where(i => Diem[i].PhanTu == p.Ma).ToList();
                if (ii.Count == 0) continue;
                void Dong(string ten, Func<int, double> giaTri, Func<int, int> th, Func<int, NoiLucTietDien> tu, bool lon)
                {
                    int k = lon ? ii.OrderByDescending(giaTri).First() : ii.OrderBy(giaTri).First();
                    var d = Diem[k]; var t = tu(k);
                    bc.Them(p.Ma, ten, R(giaTri(k), 2), R(d.X), R(d.Y), R(d.Z), TenToHopTinhToan(th(k)), R(t.N, 2), R(t.V, 2), R(t.M, 2));
                }
                Dong("Mmax", i => Bao[i].M.Max, i => Bao[i].M.ToHopMax, i => Bao[i].M.TuongUngMax, true);
                Dong("Mmin", i => Bao[i].M.Min, i => Bao[i].M.ToHopMin, i => Bao[i].M.TuongUngMin, false);
                Dong("Nmax", i => Bao[i].N.Max, i => Bao[i].N.ToHopMax, i => Bao[i].N.TuongUngMax, true);
                Dong("Nmin", i => Bao[i].N.Min, i => Bao[i].N.ToHopMin, i => Bao[i].N.TuongUngMin, false);
                Dong("Vmax", i => Bao[i].V.Max, i => Bao[i].V.ToHopMax, i => Bao[i].V.TuongUngMax, true);
                Dong("Vmin", i => Bao[i].V.Min, i => Bao[i].V.ToHopMin, i => Bao[i].V.TuongUngMin, false);
            }
            ds.Add(bc);

            // Chuyển vị
            var bcv = new BangTinh { Ten = "ChuyenVi", TieuDe = "CHUYỂN VỊ NÚT TỪNG TRƯỜNG HỢP TẢI (TIÊU CHUẨN)", Cot = { "Nút", "Y (m)", "Z (m)", "Ghi chú", "Trường hợp", "uY (mm)", "uZ (mm)", "θ (rad)" }, DoRong = { 7, 9, 9, 16, 12, 11, 11, 12 } };
            var nutIn = sd.Nut.Where(n => n.Goi == LoaiGoi.Khong).ToList();
            for (int c = 0; c < Giai.KetQua.Count; c++)
                foreach (var n in nutIn)
                {
                    var d = Giai.KetQua[c].ChuyenVi;
                    bcv.Them(n.So, R(n.Y), R(n.Z), n.GhiChu, Giai.KetQua[c].Ma, R(d[3 * n.So] * 1000, 2), R(d[3 * n.So + 1] * 1000, 2), R(d[3 * n.So + 2], 6));
                }
            ds.Add(bcv);
            var bbcv = new BangTinh { Ten = "BaoChuyenVi", TieuDe = "BAO CHUYỂN VỊ NÚT – TỔ HỢP TIÊU CHUẨN (TTGH II)", Cot = { "Nút", "Y (m)", "Z (m)", "Ghi chú", "uY max (mm)", "TH", "uY min (mm)", "TH", "uZ max (mm)", "TH", "uZ min (mm)", "TH" }, DoRong = { 7, 9, 9, 16, 11, 11, 11, 11, 11, 11, 11, 11 } };
            if (ToHopTieuChuan.Count > 0)
                foreach (var n in nutIn)
                {
                    var (uy, uz) = BaoChuyenVi[n.So];
                    bbcv.Them(n.So, R(n.Y), R(n.Z), n.GhiChu, R(uy.Max * 1000, 2), TenToHopTieuChuan(uy.ToHopMax), R(uy.Min * 1000, 2), TenToHopTieuChuan(uy.ToHopMin), R(uz.Max * 1000, 2), TenToHopTieuChuan(uz.ToHopMax), R(uz.Min * 1000, 2), TenToHopTieuChuan(uz.ToHopMin));
                }
            bbcv.GhiChu.Add("Chưa so với giới hạn chuyển vị (TCVN 5575 / TCVN 2737 Phụ lục M) – để mốc 8 cùng tiết diện tính toán.");
            ds.Add(bbcv);

            // Phản lực
            var bpl = new BangTinh { Ten = "PhanLuc", TieuDe = "PHẢN LỰC CHÂN CỘT TỪNG TRƯỜNG HỢP (TIÊU CHUẨN) VÀ BAO (TTGH I)", Cot = { "Nút", "Ghi chú", "Trường hợp / bao", "RY (kN)", "RZ (kN)", "M (kNm)", "Tổ hợp" }, DoRong = { 7, 16, 18, 11, 11, 11, 14 } };
            foreach (var n in sd.Nut.Where(n => n.Goi != LoaiGoi.Khong))
            {
                foreach (var kq in Giai.KetQua)
                    if (kq.PhanLuc.TryGetValue(n.So, out var r)) bpl.Them(n.So, n.GhiChu, kq.Ma, R(r[0], 2), R(r[1], 2), R(r[2], 2), "");
                if (BaoPhanLuc.TryGetValue(n.So, out var b))
                {
                    bpl.Them(n.So, n.GhiChu, "RZ max (nén móng)", R(b.RZ.TuongUngMax.N, 2), R(b.RZ.Max, 2), R(b.RZ.TuongUngMax.M, 2), TenToHopTinhToan(b.RZ.ToHopMax));
                    bpl.Them(n.So, n.GhiChu, "RZ min (nhổ)", R(b.RZ.TuongUngMin.N, 2), R(b.RZ.Min, 2), R(b.RZ.TuongUngMin.M, 2), TenToHopTinhToan(b.RZ.ToHopMin));
                    bpl.Them(n.So, n.GhiChu, "RY max", R(b.RY.Max, 2), R(b.RY.TuongUngMax.V, 2), R(b.RY.TuongUngMax.M, 2), TenToHopTinhToan(b.RY.ToHopMax));
                    bpl.Them(n.So, n.GhiChu, "RY min", R(b.RY.Min, 2), R(b.RY.TuongUngMin.V, 2), R(b.RY.TuongUngMin.M, 2), TenToHopTinhToan(b.RY.ToHopMin));
                    if (n.Goi == LoaiGoi.Ngam)
                    {
                        bpl.Them(n.So, n.GhiChu, "M max", R(b.M.TuongUngMax.N, 2), R(b.M.TuongUngMax.V, 2), R(b.M.Max, 2), TenToHopTinhToan(b.M.ToHopMax));
                        bpl.Them(n.So, n.GhiChu, "M min", R(b.M.TuongUngMin.N, 2), R(b.M.TuongUngMin.V, 2), R(b.M.Min, 2), TenToHopTinhToan(b.M.ToHopMin));
                    }
                }
            }
            bpl.GhiChu.Add("Phản lực là lực móng tác dụng lên chân cột (RZ dương: móng đẩy lên = cột nén xuống móng). Dòng bao ghi kèm các thành phần tương ứng cùng tổ hợp – dùng tính móng (luồng A).");
            ds.Add(bpl);

            var bcb = new BangTinh { Ten = "CanBang", TieuDe = "KIỂM TRA CÂN BẰNG TỔNG THỂ TỪNG TRƯỜNG HỢP", Cot = { "Trường hợp", "ΣFY tải (kN)", "ΣFZ tải (kN)", "ΣM tải (kNm)", "ΣRY (kN)", "ΣRZ (kN)", "ΣM phản lực (kNm)", "Dư FY", "Dư FZ", "Dư M" }, DoRong = { 12, 12, 12, 13, 12, 12, 14, 10, 10, 10 } };
            foreach (var kq in Giai.KetQua)
            {
                double ry = kq.PhanLuc.Values.Sum(r => r[0]), rz = kq.PhanLuc.Values.Sum(r => r[1]);
                bcb.Them(kq.Ma, R(kq.TongTai.FY), R(kq.TongTai.FZ), R(kq.TongTai.M), R(ry), R(rz), R(kq.DuCanBang.M - kq.TongTai.M), kq.DuCanBang.FY, kq.DuCanBang.FZ, kq.DuCanBang.M);
            }
            bcb.GhiChu.Add("Mô men lấy quanh gốc toạ độ (Y = 0, Z = 0). Dư = tổng tải + tổng phản lực, phải xấp xỉ 0 (sai số làm tròn máy).");
            ds.Add(bcb);
            return ds;
        }
    }
}
