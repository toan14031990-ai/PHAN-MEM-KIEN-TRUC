using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.Etabs.Api;
using NhaXuong.Structural.NoiLuc;
using static NhaXuong.Core.ThuyetMinh.TmChung;

namespace NhaXuong.Structural.HoSo
{
    /// <summary>Tệp ETABS đi kèm thuyết minh.</summary>
    /// <param name="TepE2k">Tên tệp mô hình .e2k xuất cùng hồ sơ; trống khi không xuất.</param>
    /// <param name="KetQua">Đường dẫn _ETABS-KET-QUA.json; tệp chưa có thì thuyết minh chỉ in kết quả của phần mềm.</param>
    public sealed record TepEtabsKem(string TepE2k = "", string KetQua = "");

    /// <summary>Phần MÔ HÌNH TÍNH TOÁN VÀ NỘI LỰC của thuyết minh kết cấu: sơ đồ, vật liệu, tiết diện, liên kết, gán tải, biểu đồ, chuyển vị, phản lực, kiểm tra cấu kiện.
    /// Mọi hình và số lấy từ <see cref="MoHinhTinhCuoi"/>. Chỉ ghi "ETABS" cho số do ETABS trả về.</summary>
    internal sealed class ThuyetMinhMoHinh
    {
        private readonly KetQuaThietKeTongHop _kq;
        private readonly MoHinhTinhCuoi _mh;
        private readonly int _phan;
        private readonly TaiLieu _t = new() { TieuDe = "MÔ HÌNH TÍNH TOÁN VÀ NỘI LỰC", CanhBaoDau = "" };
        private readonly HashSet<string> _toHop = new();
        private int _hinh, _muc;

        private ThuyetMinhMoHinh(KetQuaThietKeTongHop kq, int phan) { _kq = kq; _mh = kq.MoHinhTinh; _phan = phan; }

        /// <param name="phan">Số phần trong tập, dùng đánh số hình.</param>
        public static TaiLieu Tao(KetQuaThietKeTongHop kq, int phan, TepEtabsKem etabs) => new ThuyetMinhMoHinh(kq, phan).Lap(etabs);

        private void Muc(string ten) => _t.Muc(1, $"{++_muc}. {ten}");
        private void Hinh(HinhVe h, string ten) => _t.Hinh(h, $"Hình {_phan}.{++_hinh}. {ten}");
        private static string N1(double v) => Math.Abs(v) < 0.05 ? "0" : S(v, Math.Abs(v) >= 100 ? "0" : "0.0");
        /// <summary>Trị số kèm mã tổ hợp gây ra; trị số bằng 0 thì không có tổ hợp chi phối.</summary>
        private string KemToHop(double v, int h, PhanTichNoiLuc pt) => N1(v) is var s && s == "0" ? s : $"{s} ({Th(h, pt)})";
        private string Th(int h, PhanTichNoiLuc pt, bool tinhToan = true)
        {
            string ma = tinhToan ? pt.TenToHopTinhToan(h) : pt.TenToHopTieuChuan(h);
            if (ma != "") _toHop.Add(ma);
            return ma;
        }
        private static string TenKhung(string ten) => $"khung {ten.ToLowerInvariant().Replace("trục ", "trục ").Replace("k-", "trục ")}".Replace("khung khung", "khung");

        private TaiLieu Lap(TepEtabsKem etabs)
        {
            var dh = _mh.Lay(_mh.DienHinh);
            var hoi = _mh.DauHoi == null ? null : _mh.Lay(_mh.DauHoi);
            DocKetQuaEtabs? kqEt = null; string lyDo = "";
            if (etabs.KetQua != "") kqEt = DocKetQuaEtabs.Doc(etabs.KetQua, _mh.Khung, out lyDo);

            MoTa(etabs, kqEt, lyDo);
            SoDoHinhHoc(dh, hoi);
            VatLieuTietDien();
            LienKet();
            GanTai(dh);
            NoiLuc(dh, _mh.DienHinh);
            if (hoi != null) NoiLuc(hoi, _mh.DauHoi!);
            ChuyenVi(dh);
            PhanLuc(dh);
            KiemTraCauKien(dh, hoi);
            ToHopDaNeu();
            if (kqEt != null) SoSanh(kqEt);
            return _t;
        }

        // ───────────────────────────── mô hình ─────────────────────────────

        private void MoTa(TepEtabsKem etabs, DocKetQuaEtabs? kqEt, string lyDo)
        {
            var m = _mh.KhongGian;
            Muc("Mô hình và nguồn số liệu");
            _t.Doan("Kết cấu được mô hình hoá bằng phần tử thanh: khung ngang đặt đúng vị trí từng trục, nối với nhau bằng cấu kiện dọc nhà. Trục X dọc nhà, trục Y ngang nhà, trục Z hướng lên, gốc toạ độ tại giao hai trục đầu tiên, cao độ ±0,000. Đơn vị kN, m.");
            _t.Doan("Nội lực dùng để thiết kế lấy từ lời giải từng khung ngang phẳng theo phương pháp phần tử hữu hạn (thanh có biến dạng uốn và biến dạng dọc trục). Trọng lượng bản thân đã nằm trong các trường hợp tĩnh tải nên không khai thêm trong mô hình.");
            _t.Doan("Mọi hình, bảng nội lực, chuyển vị, phản lực trong phần này là kết quả tính của phần mềm" + (kqEt != null ? $"; kết quả ETABS nằm riêng ở mục so sánh cuối phần." : "."));
            if (etabs.TepE2k != "") _t.Doan($"Chính mô hình này được ghi ra tệp {etabs.TepE2k} kèm hồ sơ, mở bằng ETABS (File, Import, ETABS .e2k Text File) để xem và chạy lại.");
            if (kqEt == null) _t.Doan(lyDo == "" ? "Hồ sơ này chưa kèm kết quả chạy ETABS." : $"Có tệp kết quả ETABS nhưng không đưa vào thuyết minh: {lyDo}.");
            _t.Bang(new[] { "Đại lượng", "Giá trị" }, new List<string[]>
            {
                new[] { "Khung ngang", _mh.Khung.Count.ToString() },
                new[] { "Nút, thanh của mô hình không gian", $"{m.Nut.Count} nút, {m.Thanh.Count} thanh (thanh được chia tại điểm nối và điểm đổi tải)" },
                new[] { "Trường hợp tải", m.TruongHop.Count.ToString() },
                new[] { "Tổ hợp tải trọng", $"{m.ToHop.Count(t => t.TinhToan)} tổ hợp tính toán, {m.ToHop.Count(t => !t.TinhToan)} tổ hợp tiêu chuẩn" },
                new[] { "Sai số cân bằng lớn nhất", $"{(_mh.Khung.Max(k => k.Pt.Giai.KetQua.Max(DuCanBang)) is var du && du < 0.001 ? "dưới 0,001" : S(du, "0.###"))} kN (tổng tải và tổng phản lực, mọi khung, mọi trường hợp)" },
            }, "QUY MÔ MÔ HÌNH", new double[] { 34, 66 });
        }

        private static double DuCanBang(KetQuaTruongHop k) => Math.Max(Math.Abs(k.DuCanBang.FY), Math.Max(Math.Abs(k.DuCanBang.FZ), Math.Abs(k.DuCanBang.M)));

        private void SoDoHinhHoc(PhanTichNoiLuc dh, PhanTichNoiLuc? hoi)
        {
            Muc("Sơ đồ hình học");
            Hinh(VeKhongGian.Ve(_mh.KhongGian), "Sơ đồ không gian của mô hình (số trong ngoặc là số thanh đã chia)");
            foreach (var (pt, ten) in new[] { (dh, _mh.DienHinh), (hoi, _mh.DauHoi) })
            {
                if (pt == null) continue;
                var v = new VeKhung(pt, _mh.M, 52, 5); v.Khung(); v.TenCauKien();
                Hinh(v.H, $"{DauHoa(TenKhung(ten!))}{(pt == dh ? " (điển hình)" : " (đầu hồi)")}: tên cấu kiện, số hiệu nút chân cột{Phong(v)}");
                v = new VeKhung(pt, _mh.M, 52, 5); v.Khung(); v.TietDien();
                Hinh(v.H, $"{DauHoa(TenKhung(ten!))}: tiết diện (mm) và liên kết{(pt == dh ? "" : "; cột đầu hồi cùng tiết diện ghi một lần")}");
            }
            _t.Doan("Ký hiệu: ô đặc ở chân cột là ngàm, tam giác là khớp, vòng tròn nhỏ ở đầu thanh là liên kết khớp; các nút còn lại là liên kết cứng.");
        }

        private static string Phong(VeKhung v) => v.PhongDung > 1.02 ? $"; phương đứng vẽ phóng {S(v.PhongDung, "0.0")} lần" : "";

        private void VatLieuTietDien()
        {
            var m = _mh.KhongGian;
            Muc("Vật liệu và tiết diện khai trong mô hình");
            _t.Bang(new[] { "Vật liệu", "E (MPa)", "Hệ số Poisson", "Trọng lượng riêng (kN/m³)", "Cường độ tiêu chuẩn (MPa)" },
                m.VatLieu.Where(v => m.TietDien.Any(t => t.VatLieu == v.Ten)).Select(v => new[] { v.Ten, S(v.E / 1000, "0"), S(v.U), S(v.Gamma), v.Thep ? $"fy = {S(v.Fy / 1000, "0")}, fu = {S(v.Fu / 1000, "0")}" : $"Rbn = {S(v.Fc / 1000, "0.#")}" }).ToList(),
                "VẬT LIỆU", new double[] { 16, 16, 16, 24, 28 });
            _t.Bang(new[] { "Tiết diện", "Dùng cho", "Cao × rộng (mm)", "Bụng × cánh (mm)", "A (cm²)", "I trục mạnh (cm⁴)", "I trục yếu (cm⁴)" },
                m.TietDien.Select(d => new[]
                {
                    d.Ten, string.Join(", ", m.Thanh.Where(x => x.TietDien == d.Ten).Select(x => VeKhongGian.TenNhom(x.Nhom)).Distinct()),
                    KichThuoc(d), BeDay(d),
                    S(d.A * 1e4, "0.#"), QuanTinh(d.I33), QuanTinh(d.I22),
                }).ToList(), "TIẾT DIỆN", new double[] { 23, 23, 15, 13, 10, 14, 13 });
        }

        private static string KichThuoc(TietDienE d) => d.Dang is DangTietDien.Tron or DangTietDien.Ong ? "Ø" + S(d.D * 1000, "0.#") : $"{S(d.D * 1000, "0.#")} × {S(d.B * 1000, "0.#")}";
        private static string BeDay(TietDienE d) => d.Dang switch
        {
            DangTietDien.I => $"{S(d.Tw * 1000, "0.#")} × {S(d.Tf * 1000, "0.#")}",
            DangTietDien.ChuNhat or DangTietDien.Tron => "–",
            _ => S(d.Tw * 1000, "0.#"),
        };
        private static string QuanTinh(double i) => S(i * 1e8, i * 1e8 < 100 ? "0.##" : "0");

        private void LienKet()
        {
            var kc = _mh.M.KetCau;
            Muc("Liên kết và điều kiện biên");
            var hang = new List<string[]>
            {
                new[] { "Chân cột khung với móng", kc.ChanCot == LienKetGoi.Ngam ? "ngàm: giữ cả sáu bậc tự do" : "khớp: giữ ba chuyển vị thẳng" },
                new[] { "Kèo, dầm mái với cột", kc.KeoKhopVoiCot ? "khớp" : "cứng" },
            };
            if (_mh.Khung.Any(k => k.Pt.Khung.PhanTu.Any(p => p.Loai == "DamSanXuong"))) hang.Add(new[] { "Dầm sàn chính với cột", kc.DamSanCung ? "cứng" : "khớp" });
            if (_mh.Khung.Any(k => k.Pt.Khung.PhanTu.Any(p => p.Loai == "CotHoi"))) hang.Add(new[] { "Cột đầu hồi", "khớp hai đầu trong và ngoài mặt phẳng khung" });
            hang.Add(new[] { "Cấu kiện dọc nhà (xà gồ, giằng, thanh chống, dầm dọc)", "khớp hai đầu" });
            hang.Add(new[] { "Gối tựa", $"{_mh.KhongGian.Nut.Count(n => n.UX && n.UY && n.UZ)} gối, đặt tại mặt móng" });
            _t.Bang(new[] { "Vị trí", "Liên kết trong mô hình" }, hang, "LIÊN KẾT", new double[] { 42, 58 });
        }

        // ───────────────────────────── tải ─────────────────────────────

        private void GanTai(PhanTichNoiLuc pt)
        {
            Muc($"Sơ đồ gán tải lên {TenKhung(_mh.DienHinh)}");
            _t.Doan($"Giá trị tiêu chuẩn, chưa nhân hệ số độ tin cậy; dải nhận tải rộng {S(pt.Khung.Khung.BeRongTai)} m. Tải phân bố ghi theo kN/m chiều dài thanh. Màu xanh là tải thẳng đứng, màu đỏ là tải ngang, màu tím là mô men. " +
                    "Cách xác định từng trị số nằm ở phần tải trọng và tác động.");
            if (pt.Khung.PhanTu.Any(p => p.Loai == "MaiCuaTroi")) _t.Doan("Nóc gió nhỏ so với khung nên hình chỉ vẽ dải tải, trị số ghi ở bảng tải lên khung điển hình của phần tải trọng và tác động.");
            var trong = new List<string>();
            foreach (var th in pt.SoDo.TruongHop)
            {
                string ten = _mh.Tai.TimTruongHop(th.Ma)?.Ten ?? th.Ten;
                if (th.Thanh.All(q => Math.Abs(q.QY1) + Math.Abs(q.QZ1) + Math.Abs(q.QY2) + Math.Abs(q.QZ2) < 1e-6) && th.Nut.All(n => Math.Abs(n.FY) + Math.Abs(n.FZ) + Math.Abs(n.M) < 1e-6)) { trong.Add($"{th.Ma} ({ten})"); continue; }
                var v = new VeKhung(pt, _mh.M, 42, 13); v.Tai(th);
                Hinh(v.H, $"{th.Ma} – {ten}");
            }
            if (trong.Count > 0) _t.Doan($"Không đặt tải lên khung này: {string.Join("; ", trong)}.");
        }

        // ───────────────────────────── nội lực ─────────────────────────────

        private void NoiLuc(PhanTichNoiLuc pt, string ten)
        {
            Muc($"Nội lực {TenKhung(ten)}{(ten == _mh.DienHinh ? "" : " (đầu hồi)")}");
            _t.Doan($"Biểu đồ bao của {pt.ToHopTinhToan.Count} tổ hợp tính toán: màu đỏ là trị lớn nhất, màu xanh là trị nhỏ nhất. Mô men vẽ về phía thớ căng. Lực dọc dương là kéo, âm là nén.");
            foreach (var (dl, tenDl, dv) in new[] { ('M', "Biểu đồ bao mô men M", "kNm"), ('V', "Biểu đồ bao lực cắt V", "kN"), ('N', "Biểu đồ bao lực dọc N", "kN") })
            {
                var v = new VeKhung(pt, _mh.M, 52, 12); v.BaoNoiLuc(dl);
                Hinh(v.H, $"{tenDl} ({dv}), {TenKhung(ten)}");
            }
            var hang = new List<string[]>();
            foreach (var p in pt.Khung.PhanTu)
            {
                var ii = Enumerable.Range(0, pt.Diem.Count).Where(i => pt.Diem[i].PhanTu == p.Ma).ToList();
                if (ii.Count == 0) continue;
                string O(Func<BaoDiem, GiaTriBao> f, bool max)
                {
                    int i = max ? ii.OrderByDescending(j => f(pt.Bao[j]).Max).First() : ii.OrderBy(j => f(pt.Bao[j]).Min).First();
                    var b = f(pt.Bao[i]);
                    return KemToHop(max ? b.Max : b.Min, max ? b.ToHopMax : b.ToHopMin, pt);
                }
                hang.Add(new[] { p.Ma, O(b => b.M, true), O(b => b.M, false), O(b => b.V, true), O(b => b.V, false), O(b => b.N, true), O(b => b.N, false) });
            }
            _t.Bang(new[] { "Cấu kiện", "M lớn nhất (kNm)", "M nhỏ nhất (kNm)", "V lớn nhất (kN)", "V nhỏ nhất (kN)", "N lớn nhất (kN)", "N nhỏ nhất (kN)" }, hang,
                $"NỘI LỰC TÍNH TOÁN LỚN NHẤT, NHỎ NHẤT, {TenKhung(ten).ToUpperInvariant()} (trong ngoặc: tổ hợp gây ra)", new double[] { 13, 15, 15, 14, 14, 14, 15 });
        }

        /// <summary>Chuyển vị (m) tại mọi điểm tính theo từng trường hợp: hai đầu thanh từ lời giải, giữa thanh tích phân độ cong M/EI.</summary>
        internal static (double UY, double UZ)[][] ChuyenViDiem(PhanTichNoiLuc pt)
        {
            var nhom = Enumerable.Range(0, pt.Diem.Count).GroupBy(i => pt.Diem[i].Thanh).Select(g => (T: pt.SoDo.Thanh[g.Key], I: g.ToList())).ToList();
            return Enumerable.Range(0, pt.Giai.KetQua.Count).Select(c =>
            {
                var u = pt.Giai.KetQua[c].ChuyenVi; var kq = new (double, double)[pt.Diem.Count];
                foreach (var (t, ii) in nhom)
                {
                    var (co, si, l) = pt.SoDo.Huong(t);
                    double ya = u[3 * t.NutDau], za = u[3 * t.NutDau + 1], yb = u[3 * t.NutCuoi], zb = u[3 * t.NutCuoi + 1], ei = t.TietDien.E * t.TietDien.I;
                    double va = -si * ya + co * za, vb = -si * yb + co * zb, da = co * ya + si * za, db = co * yb + si * zb;
                    var w = new double[ii.Count]; double goc = 0;
                    for (int j = 1; j < ii.Count; j++)
                    {
                        double dx = pt.Diem[ii[j]].XThanh - pt.Diem[ii[j - 1]].XThanh, m0 = pt.TheoTruongHop[c][ii[j - 1]].M / ei, m1 = pt.TheoTruongHop[c][ii[j]].M / ei;
                        w[j] = w[j - 1] + goc * dx + (2 * m0 + m1) * dx * dx / 6;
                        goc += (m0 + m1) / 2 * dx;
                    }
                    double doc = (vb - va - w[w.Length - 1]) / l;
                    for (int j = 0; j < ii.Count; j++)
                    {
                        double x = pt.Diem[ii[j]].XThanh, v = va + w[j] + doc * x, d = da + (db - da) * x / l;
                        kq[ii[j]] = (co * d - si * v, si * d + co * v);
                    }
                }
                return kq;
            }).ToArray();
        }

        private void ChuyenVi(PhanTichNoiLuc pt)
        {
            if (pt.ToHopTieuChuan.Count == 0) return;
            Muc($"Chuyển vị {TenKhung(_mh.DienHinh)}");
            _t.Doan($"Tính với {pt.ToHopTieuChuan.Count} tổ hợp tiêu chuẩn. Hình vẽ tổ hợp cho chuyển vị lớn nhất, nét xám là vị trí ban đầu, đơn vị mm. Độ võng, chuyển vị so với trị số giới hạn được kiểm tra ở các phần tính cấu kiện.");
            var theoTh = ChuyenViDiem(pt);
            int n = pt.Diem.Count;
            (double, double)[] ToHop(ToHopTinh th)
            {
                var kq = new (double UY, double UZ)[n];
                for (int c = 0; c < theoTh.Length; c++)
                {
                    if (!th.HeSo.TryGetValue(pt.Giai.KetQua[c].Ma, out var k) || k == 0) continue;
                    var u = theoTh[c];
                    for (int i = 0; i < n; i++) { kq[i].UY += k * u[i].UY; kq[i].UZ += k * u[i].UZ; }
                }
                return kq;
            }
            var hang = new List<string[]>();
            foreach (bool ngang in new[] { true, false })
            {
                bool Xet(int i) => pt.Khung.Tim(pt.Diem[i].PhanTu)?.Loai is { } l && (ngang ? l == "Cot" : l is "Keo" or "DamSanXuong" or "DamSan");
                double tot = -1; int hTot = 0, iTot = 0; (double UY, double UZ)[] cv = null!;
                for (int h = 0; h < pt.ToHopTieuChuan.Count; h++)
                {
                    (double UY, double UZ)[] u = ToHop(pt.ToHopTieuChuan[h]);
                    for (int i = 0; i < n; i++) { if (!Xet(i)) continue; double a = Math.Abs(ngang ? u[i].UY : u[i].UZ); if (a > tot + 1e-9) { tot = a; hTot = h; iTot = i; cv = u; } }
                }
                string ma = Th(hTot, pt, false);
                var v = new VeKhung(pt, _mh.M, 48, 8); v.BienDang(cv, ngang);
                Hinh(v.H, ngang ? $"Chuyển vị ngang (mm), tổ hợp {ma}" : $"Chuyển vị đứng của kèo, dầm (mm), tổ hợp {ma}");
                var d = pt.Diem[iTot];
                hang.Add(new[] { ngang ? "Chuyển vị ngang lớn nhất của cột" : "Chuyển vị đứng lớn nhất của kèo, dầm", $"{S(tot * 1000, "0.0")} mm", $"{d.PhanTu}, y = {S(d.Y)} m, cao độ {CaoDo(d.Z * 1000)}", ma });
            }
            _t.Bang(new[] { "Đại lượng", "Trị số", "Vị trí", "Tổ hợp" }, hang, "CHUYỂN VỊ LỚN NHẤT", new double[] { 30, 16, 38, 16 });
        }

        // ───────────────────────────── phản lực, kiểm tra ─────────────────────────────

        private static string TenChan(NutTinh n) => n.GhiChu.StartsWith("Chân ") ? n.GhiChu.Substring(5) : $"nút {n.So}";

        private void PhanLuc(PhanTichNoiLuc dh)
        {
            Muc("Phản lực chân cột");
            _t.Doan("RZ dương hướng lên (chân cột chịu nén), RY theo phương ngang nhà, M trong mặt phẳng khung.");
            var goi = dh.SoDo.Nut.Where(n => n.Goi != LoaiGoi.Khong).OrderBy(n => n.Y).ToList();
            var hang = new List<string[]>();
            foreach (var kq in dh.Giai.KetQua)
            {
                if (goi.All(n => !kq.PhanLuc.TryGetValue(n.So, out var r) || r.Take(3).All(x => Math.Abs(x) < 0.005))) continue;
                hang.Add(new[] { kq.Ma }.Concat(goi.Select(n => kq.PhanLuc.TryGetValue(n.So, out var r) ? $"{N1(r[1])}\n{N1(r[0])}\n{N1(r[2])}" : "–"))
                    .Concat(new[] { N1(-kq.TongTai.FZ) }).ToArray());
            }
            _t.Bang(new[] { "Trường hợp" }.Concat(goi.Select(TenChan)).Concat(new[] { "Tổng tải đứng" }).ToArray(), hang,
                $"PHẢN LỰC TIÊU CHUẨN TỪNG TRƯỜNG HỢP, {TenKhung(_mh.DienHinh).ToUpperInvariant()} (mỗi ô từ trên xuống: RZ kN, RY kN, M kNm)",
                new[] { 16.0 }.Concat(goi.Select(_ => 84.0 / (goi.Count + 1))).Concat(new[] { 84.0 / (goi.Count + 1) }).ToArray());

            hang = new List<string[]>();
            var theoKhung = new List<(string Ten, List<string[]> Hang)>();
            foreach (var (ten, pt) in _mh.Khung)
            {
                var dong = new List<string[]>();
                foreach (var n in pt.SoDo.Nut.Where(n => n.Goi != LoaiGoi.Khong).OrderBy(n => n.Y))
                {
                    if (!pt.BaoPhanLuc.TryGetValue(n.So, out var b)) continue;
                    string Lon(GiaTriBao g) => Math.Abs(g.Max) >= Math.Abs(g.Min) ? KemToHop(g.Max, g.ToHopMax, pt) : KemToHop(g.Min, g.ToHopMin, pt);
                    dong.Add(new[] { TenChan(n), KemToHop(b.RZ.Max, b.RZ.ToHopMax, pt), KemToHop(b.RZ.Min, b.RZ.ToHopMin, pt), Lon(b.RY), Lon(b.M) });
                }
                theoKhung.Add((ten, dong));
            }
            // Khung cho cùng kết quả in chung một nhóm dòng.
            foreach (var g in theoKhung.GroupBy(k => string.Join("|", k.Hang.SelectMany(h => h))))
                foreach (var h in g.First().Hang) hang.Add(new[] { string.Join(", ", g.Select(k => k.Ten)) }.Concat(h).ToArray());
            _t.Bang(new[] { "Khung", "Chân cột", "RZ lớn nhất (kN)", "RZ nhỏ nhất (kN)", "RY lớn nhất về trị số (kN)", "M lớn nhất về trị số (kNm)" }, hang,
                "PHẢN LỰC TÍNH TOÁN MỌI KHUNG (trong ngoặc: tổ hợp gây ra)", new double[] { 12, 14, 19, 18, 18, 19 });
        }

        private void KiemTraCauKien(PhanTichNoiLuc dh, PhanTichNoiLuc? hoi)
        {
            Muc("Kết quả kiểm tra cấu kiện");
            _t.Doan("Hệ số sử dụng là tỷ số giữa trị số tính và trị số giới hạn của điều kiện bất lợi nhất, không vượt 1 là đạt. Công thức và phép thay số nằm ở các phần tính cấu kiện.");
            var cot = new[] { "Cấu kiện", "Tiết diện", "Điều kiện quyết định", "Tổ hợp", "Hệ số", "Kết luận" };
            var rong = new double[] { 16, 26, 27, 11, 9, 11 };
            if (_kq.Thep is { } thep)
                foreach (var (pt, ten) in new[] { (dh, _mh.DienHinh), (hoi, _mh.DauHoi) })
                {
                    var ds = pt == null ? new() : thep.Nhom.SelectMany(n => n.CauKien).Where(c => c.CauKien.Khung == pt.Khung.KhungKc?.Ten).ToList();
                    if (ds.Count == 0) continue;
                    var v = new VeKhung(pt!, _mh.M, 52, 5); v.HeSo(ds.Select(c => (c.CauKien.YGiua, c.CauKien.ZGiua, c.HeSoMax)));
                    Hinh(v.H, $"Hệ số sử dụng cấu kiện thép, {TenKhung(ten!)} (xanh lá: đến 0,7; xanh dương: đến 0,9; cam: đến 1; đỏ: vượt 1)");
                    var hang = ds.Select(c =>
                    {
                        var q = c.QuyetDinh!;
                        if (_mh.Tai.ToHop.Any(t => t.Ma == q.ToHop)) _toHop.Add(q.ToHop);
                        return new[] { c.CauKien.Ma, c.TietDien.Ten, q.Ten, q.ToHop, S(c.HeSoMax, "0.00"), c.Dat ? "ĐẠT" : "KHÔNG ĐẠT" };
                    }).ToList();
                    _t.Bang(cot, hang, $"KIỂM TRA CẤU KIỆN THÉP, {TenKhung(ten!).ToUpperInvariant()}", rong, ds.Select((c, i) => (c, i)).Where(x => !x.c.Dat).Select(x => x.i));
                }
            var bt = _kq.Btct.Bang.Where(b => b.Nhom != "Chân cột").ToList();
            if (bt.Count > 0)
                _t.Bang(new[] { "Cấu kiện", "Vị trí bất lợi nhất", "Tiết diện, cốt thép", "Nội lực quyết định", "Hệ số", "Kết luận" },
                    bt.Select(b => new[] { b.Ma, b.ViTri, b.TietDien + (string.IsNullOrWhiteSpace(b.CotThep) || b.CotThep == "–" ? "" : "; " + b.CotThep), b.ChiPhoi, S(b.HeSo, "0.00"), b.KetLuan }).ToList(),
                    "KIỂM TRA CẤU KIỆN BÊ TÔNG CỐT THÉP VÀ MÓNG (mỗi nhóm in cấu kiện bất lợi nhất)", new double[] { 16, 20, 26, 18, 9, 11 },
                    bt.Select((b, i) => (b, i)).Where(x => x.b.KetLuan.ToUpperInvariant().Contains("KHÔNG")).Select(x => x.i));
        }

        private void ToHopDaNeu()
        {
            Muc("Tổ hợp tải trọng được nêu trong phần này");
            var ds = _mh.KhongGian.ToHop.Where(t => _toHop.Contains(t.Ma)).ToList();
            _t.Doan($"Bảng ghi {ds.Count} tổ hợp gây ra các trị số lớn nhất, nhỏ nhất ở trên. Hệ số đã gồm hệ số độ tin cậy và hệ số tổ hợp. Quy tắc lập tổ hợp nằm ở phần tải trọng và tác động; tệp mô hình ETABS chứa đủ mọi tổ hợp.");
            _t.Bang(new[] { "Tổ hợp", "Loại", "Hệ số × trường hợp tải" },
                ds.Select(t => new[] { t.Ma, t.TinhToan ? "tính toán" : "tiêu chuẩn", string.Join(" + ", t.HeSo.Select(h => $"{S(h.HeSo, "0.###")}×{h.TruongHop}")).Replace("+ -", "− ") }).ToList(),
                "TỔ HỢP ĐÃ NÊU", new double[] { 14, 16, 70 });
        }

        // ───────────────────────────── so sánh ETABS ─────────────────────────────

        private void SoSanh(DocKetQuaEtabs e)
        {
            var ng = CauHinhEtabs.MacDinh().Nguong;
            Muc("So sánh với kết quả ETABS");
            _t.Doan($"ETABS đã chạy mô hình này ngày {e.Ngay} ({e.PhienBan}), phạm vi {(e.PhamVi == nameof(PhamViEtabs.KhongGian) ? "không gian" : "khung phẳng")}. So hai đầu mọi thanh của khung ngang, từng trường hợp tải tiêu chuẩn, {e.NoiLuc.Count} cặp số liệu. " +
                    "Sai số bằng độ lệch chia cho trị số của phần mềm, mẫu số không nhỏ hơn 1 kN hoặc 1 kNm.");
            if (e.PhamVi == nameof(PhamViEtabs.KhongGian)) _t.Doan("Mô hình không gian có giằng, xà gồ, thanh chống cùng làm việc nên khung đầu hồi và khung ở khoang giằng lệch nhiều hơn khung giữa nhà.");
            _t.Bang(new[] { "Khung", "Số cặp", $"Lệch đến {S(ng.NoiLucDat * 100, "0.#")}%", $"Lệch đến {S(ng.NoiLucLechNhieu * 100, "0.#")}%", "Lệch hơn", "Lệch lớn nhất" },
                e.NoiLuc.GroupBy(d => d.Khung).Select(g => new[]
                {
                    g.Key, g.Count().ToString(), g.Count(d => d.SaiSo <= ng.NoiLucDat).ToString(), g.Count(d => d.SaiSo > ng.NoiLucDat && d.SaiSo <= ng.NoiLucLechNhieu).ToString(), g.Count(d => d.SaiSo > ng.NoiLucLechNhieu).ToString(), S(g.Max(d => d.SaiSo) * 100, "0.0") + "%",
                }).ToList(), "MỨC LỆCH NỘI LỰC THEO KHUNG", new double[] { 20, 14, 17, 17, 14, 18 });
            _t.Doan($"Chuyển vị nút lệch lớn nhất {S(e.SaiSoChuyenVi * 100, "0.0")}%, phản lực lệch lớn nhất {S(e.SaiSoPhanLuc * 100, "0.0")}%.");
            var dh = e.NoiLuc.Where(d => d.Khung == _mh.DienHinh).GroupBy(d => (d.MaKc, d.Dau)).Select(g => g.OrderByDescending(d => Math.Abs(d.MPm)).First()).OrderByDescending(d => Math.Abs(d.MPm)).Take(20).ToList();
            if (dh.Count > 0)
                _t.Bang(new[] { "Cấu kiện, đầu", "Tải", "N phần mềm", "N ETABS", "|V| phần mềm", "|V| ETABS", "|M| phần mềm", "|M| ETABS", "Lệch" },
                    dh.Select(d => new[] { $"{d.MaKc}, {d.Dau}", d.TruongHop, N1(d.NPm), N1(d.NEt), N1(Math.Abs(d.VPm)), N1(Math.Abs(d.VEt)), N1(Math.Abs(d.MPm)), N1(Math.Abs(d.MEt)), S(d.SaiSo * 100, "0.0") + "%" }).ToList(),
                    $"NỘI LỰC HAI BÊN TẠI {dh.Count} VỊ TRÍ CÓ MÔ MEN LỚN NHẤT, {TenKhung(_mh.DienHinh).ToUpperInvariant()} (kN, kNm)", new double[] { 16, 10, 11, 10, 11, 10, 11, 10, 10 });
        }
    }
}
