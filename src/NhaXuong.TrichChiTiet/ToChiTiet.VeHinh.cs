using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.TrichChiTiet
{
    internal sealed partial class ToChiTiet
    {
        /// <summary>Vẽ một hình ở một tỷ lệ: nét, mảng cắt, trục, kích thước ba lớp, cao độ, ghi chú vật liệu, tên hình.</summary>
        private sealed class VeHinh
        {
            private readonly ToChiTiet _t;
            private readonly Hinh _h;
            private readonly double _s;
            private readonly ToBanVe _to;
            private readonly ChuanBanVe _c;
            /// <summary>Chữ đã đặt, để kích thước và ghi chú tránh ra.</summary>
            private readonly List<Hop> _da = new();
            /// <summary>Đường kích thước, đường trục: số kích thước tránh, còn đường dẫn ghi chú được cắt ngang qua.</summary>
            private readonly List<Hop> _duong = new();
            private double _duoi, _trai, _tren, _phai;

            public VeHinh(ToChiTiet t, Hinh h, int s)
            {
                _t = t; _h = h; _s = s; _c = t._c;
                _to = new ToBanVe { KhoGiay = t._to.KhoGiay, TyLe = s, HeSoGiay = _c.HeSoGiay, GocGiay = new Diem(h.Cua.XMin, h.Cua.YMin) };
                (_trai, _duoi, _phai, _tren) = (h.Cua.XMin, h.Cua.YMin, h.Cua.XMax, h.Cua.YMax);
                // Hình bằng có ký hiệu cắt, hướng nhìn quanh đường khoanh.
                if (LaMatBang) { _trai -= 8 * _s; _duoi -= 8 * _s; _phai += 8 * _s; _tren += 8 * _s; }
            }

            private Hop Cua => _h.Cua;
            private bool LaMatBang => _h.Loai == LoaiHinh.MatBang;

            public ToBanVe Ve()
            {
                foreach (var m in _h.Net.Mang)
                    if (NhanDang.ToCat(m, _s) is { } to) _to.Them(new ToMau(to.Lop, m.Bien, to.Mau) { TyLeMau = to.TyLe, DaTachRoi = true });
                foreach (var n in _h.Net.Net) _to.Them(new DuongThang(n.Cat ? NhanDang.LopCat(n.Chu) : LopThay(n.Chu), n.A, n.B));
                if (LaMatBang && _t._veKhoiPhang) VeKhoiPhang();
                VeBien();
                VeTruc();
                if (LaMatBang) KyHieuCat();
                KichThuoc();
                if (!LaMatBang) CaoDo();
                GhiChu();
                TenHinh();
                PhamViNoiDung.ThuGon(_to);
                return _to;
            }

            private const string LopKhoanh = "KT-GHICHU";
            private static string LopThay(KhoiVung k) => k.Nhan == ThietBi3D.Nhan ? "KT-THIETBI-VS" : k.Nhan == "Cửa" ? "KT-CUA" : "KT-MC-THAY";

            /// <summary>Đường khoanh vùng: đúng hình người dùng khoanh, nét mảnh.</summary>
            private void VeBien()
            {
                if (_h.Tron) _to.Them(new DuongTron(LopKhoanh, Cua.Tam, Cua.Rong / 2));
                else _to.Them(new DaTuyen(LopKhoanh, DaGiac.TuHop(Cua), true));
            }

            // ───────────── ký hiệu cửa, thiết bị trên mặt bằng ─────────────

            /// <summary>Cửa và thiết bị vệ sinh trên mặt bằng dùng đúng block của bộ hồ sơ; block nằm vắt qua đường khoanh thì cắt theo đường khoanh.</summary>
            private void VeKhoiPhang()
            {
                var tam = new ToBanVe { TyLe = _to.TyLe, HeSoGiay = _to.HeSoGiay };
                int tang = _t._k.Tang; var rong = Cua.No(1200);
                bool Gan(Diem2 p) => p.X > rong.XMin && p.X < rong.XMax && p.Y > rong.YMin && p.Y < rong.YMax;
                HinhThietBiVs.Ve(tam, _t.KT, tang, Gan);
                // Vách compact đã có trong hình cắt của mô hình 3D.
                tam.ThucThe.RemoveAll(e => e is DuongThang or DaTuyen && e.Lop != HinhThietBiVs.LopTb);
                foreach (var c in _t.KT.Cua.Where(c => c.Tang == tang && Gan(c.Tam) && c.CatTuong(_t.KT.CaoMatPhangCat)))
                {
                    if (_t.KT.ThongKeCua.FirstOrDefault(k => k.Ma == c.Ma) is not { } nhom) continue;
                    string tk = ThuVienCua.TenKhoi(c.Ma);
                    if (!tam.Khoi.ContainsKey(tk)) tam.Khoi[tk] = _t._g.ThuVien.TaoKhoi(nhom, _t.KT.CaoMatPhangCat);
                    bool latY = c.Huong.Xoay90.Nhan(c.PhapTuyenTrong) < 0;
                    if (c.HuongMo == HuongMoCua.RaNgoai) latY = !latY;
                    tam.Them(new ChenKhoi { Lop = "KT-CUA", TenKhoi = tk, ViTri = new Diem(c.Tam.X, c.Tam.Y), Goc = Math.Atan2(c.Huong.Y, c.Huong.X) * 180 / Math.PI, LatX = c.BanLe == BanLeCua.Phai, LatY = latY });
                }
                foreach (var e in tam.ThucThe)
                {
                    if (e is ChenKhoi ck && tam.Khoi.TryGetValue(ck.TenKhoi, out var k))
                    {
                        var net = k.ThucThe.SelectMany(x => CatHinh.Net(x)).Select(d => d.Select(p => CatHinh.Ra(ck, p)).ToList()).ToList();
                        if (net.All(d => d.All(p => CatHinh.Trong(_h.Bien, p)))) { _to.Them(ck); _to.Khoi[ck.TenKhoi] = k; continue; }
                        foreach (var d in net) foreach (var g in CatHinh.Cat(_h.Bien, d)) _to.Them(new DaTuyen(ck.Lop, g, false));
                    }
                    else foreach (var d in CatHinh.Net(e)) foreach (var g in CatHinh.Cat(_h.Bien, d)) _to.Them(new DaTuyen(e.Lop, g, false));
                }
            }

            // ───────────── trục nhà, ký hiệu cắt ─────────────

            private readonly List<(bool Dung, double ViTri, string Ten)> _truc = new();

            private void VeTruc()
            {
                var l = _t._g.MoHinh.LuoiTruc;
                IEnumerable<(bool, double, string)> Ds()
                {
                    foreach (var t in l.TrucNgang) if (LaMatBang) yield return (true, t.ToaDo, t.Ten); else if (Math.Abs(_h.Huong.U.X) > 0.99) yield return (true, t.ToaDo * _h.Huong.U.X, t.Ten);
                    foreach (var t in l.TrucDoc) if (LaMatBang) yield return (false, t.ToaDo, t.Ten); else if (Math.Abs(_h.Huong.U.Y) > 0.99) yield return (true, t.ToaDo * _h.Huong.U.Y, t.Ten);
                }
                foreach (var (dung, v, ten) in Ds())
                {
                    if (dung ? v < Cua.XMin + 1 || v > Cua.XMax - 1 : v < Cua.YMin + 1 || v > Cua.YMax - 1) continue;
                    _truc.Add((dung, v, ten));
                    // Số kích thước né đường trục chạy xuống đầu trục.
                    _duong.Add(dung ? new Hop(v - 0.1 * _s, Cua.YMin - 80 * _s, v + 0.1 * _s, Cua.YMin) : new Hop(Cua.XMin - 80 * _s, v - 0.1 * _s, Cua.XMin, v + 0.1 * _s));
                }
            }

            /// <summary>Đầu trục đặt ngoài lớp kích thước cuối, đường trục chạy qua cả hình.</summary>
            private void DauTruc(bool dung, double mep)
            {
                double r = _c.DauTruc.BanKinh * 0.7 * _s; double truoc = double.MinValue; int hang = 0;
                foreach (var (_, v, ten) in _truc.Where(t => t.Dung == dung).OrderBy(t => t.ViTri))
                {
                    hang = v - truoc < 2 * r + 0.8 * _s ? 1 - hang : 0; truoc = v;
                    double xa = mep - 2 * _s - r - hang * (2 * r + _s);
                    var tam = dung ? new Diem(v, xa) : new Diem(xa, v);
                    _to.Them(dung ? new DuongThang("KT-TRUC", new Diem(v, xa + r), new Diem(v, Cua.YMax + 3 * _s)) : new DuongThang("KT-TRUC", new Diem(xa + r, v), new Diem(Cua.XMax + 3 * _s, v)));
                    _to.Them(new DuongTron("KT-DAUTRUC", tam, r));
                    var c = new Chu { Lop = "KT-DAUTRUC-TRONG", NoiDung = ten, ViTri = tam, ChieuCao = _c.CoChu.DauTruc * 0.75 * _s, CanLe = CanLe.Giua, VaiTro = VaiTroChu.DauTruc, KieuChu = "NX_TRUC_TEN" };
                    double w = DoDacChu.ChieuRong(ten, c.ChieuCao); if (w > 1.5 * r) c.ChieuCao *= 1.5 * r / w;
                    _to.Them(c);
                    _da.Add(new Hop(tam.X - r, tam.Y - r, tam.X + r, tam.Y + r));
                    if (dung) _duoi = Math.Min(_duoi, xa - r); else _trai = Math.Min(_trai, xa - r);
                }
            }

            /// <summary>Trên mặt bằng: hai gạch đậm chỉ mặt cắt 1-1 và mũi tên hướng nhìn mặt đứng A.</summary>
            private void KyHieuCat()
            {
                var u = _t._hinh[1].Huong.U; var ngang = new Diem2(u.X, u.Y); var n = _t._k.Nhin; var nhin = _t._nhinCat;
                var tam = new Diem2(Cua.Tam.X, Cua.Tam.Y);
                double Nua(Diem2 d) => Math.Abs(d.X) * Cua.Rong / 2 + Math.Abs(d.Y) * Cua.Cao / 2;
                var p = ngang * _t._uCat + n * tam.Nhan(n);
                foreach (int dau in new[] { -1, 1 })
                {
                    var a = p + n * (dau * (Nua(n) + 1 * _s)); var b = p + n * (dau * (Nua(n) + 5 * _s));
                    _to.Them(new DaTuyen("KT-MC-CAT", new[] { D(a), D(b) }, false));
                    MuiTen(b, b + nhin * (3 * _s));
                    ChuKyHieu("1", b + nhin * (4.6 * _s));
                    _da.Add(Hop.BaoQuanh(new[] { D(a), D(b + nhin * (3 * _s)) }).No(0.4 * _s));
                }
                double cach = _t._k.MatNhin; var goc = ngang * (tam.Nhan(ngang) + Nua(ngang) * 0.62 * (_t._uCat > tam.Nhan(ngang) ? -1 : 1)) + n * (Math.Max(cach, tam.Nhan(n) - Nua(n)));
                if (cach <= tam.Nhan(n) - Nua(n) + 1) { MuiTen(goc - n * (7 * _s), goc - n * (0.8 * _s)); ChuKyHieu("A", goc - n * (5.5 * _s) + ngang * (2.4 * _s)); }
                else { MuiTen(goc + n * (0.5 * _s), goc + n * (6.7 * _s)); ChuKyHieu("A", goc + n * (1.5 * _s) + ngang * (2.2 * _s)); }
            }

            private static Diem D(Diem2 p) => new(p.X, p.Y);

            private void MuiTen(Diem2 a, Diem2 b)
            {
                var v = (b - a).DonVi; var n = v.Xoay90; double l = 2.4 * _s;
                _to.Them(new DuongThang("KT-KYHIEU", D(a), D(b)));
                _to.Them(new ToMau("KT-KYHIEU", new[] { D(b), D(b - v * l + n * (0.8 * _s)), D(b - v * l - n * (0.8 * _s)) }, MauToMau.Dac));
            }

            private void ChuKyHieu(string chu, Diem2 p)
            {
                var c = new Chu { Lop = "KT-KYHIEU", NoiDung = chu, ViTri = D(p), ChieuCao = _c.Co(3) * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" };
                _to.Them(c); _da.Add(DoDacChu.HopBao(c));
            }

            // ───────────── kích thước ─────────────

            /// <summary>Các mốc kích thước theo một phương, kèm trọng số: nét dài, nét bị cắt là mốc chính.</summary>
            private Dictionary<double, double> Moc(bool theoX, Func<NetChieu, bool> loc)
            {
                var kq = new Dictionary<double, double>();
                foreach (var n in _h.Net.Net)
                {
                    if (!loc(n) || n.Chu.Nhan == ThietBi3D.Nhan && n.Chu.Ten == "Chậu rửa" || (!(n.Cat && n.Chu.Nhan == ThietBi3D.Nhan) && (n.Chu.Tron || BoQuaMoc(n.Chu)))) continue;
                    double a = theoX ? n.A.X : n.A.Y, b = theoX ? n.B.X : n.B.Y, l = (n.B - n.A).DoDai;
                    if (Math.Abs(a - b) > 0.5 || l < 1.2 * _s) continue;
                    // Cạnh gãy của lỗ khoét chậu trên mặt bàn đá.
                    if (!n.Cat && n.Chu.Ten == "Mặt bàn đá" && l < 40) continue;
                    double k = Math.Round((a + b) / 2); if (kq.ContainsKey(k - 1)) k--; else if (kq.ContainsKey(k + 1)) k++;
                    kq[k] = (kq.TryGetValue(k, out var cu) ? cu : 0) + l * (n.Cat ? 3 : 1);
                }
                return kq;
            }

            /// <summary>Phụ kiện nhỏ có mặt trong hình nhưng không cần kích thước vị trí.</summary>
            private bool BoQuaMoc(KhoiVung k) => k.Ten is "Bản lề" or "Tay nắm" or "Cổ tay nắm" or "Ốp khoá" or "Hộp khoá" or "Khoá" or "Kính" or "Thanh đẩy thoát hiểm" or "Vòi rửa" or "Ống thoát" or "Van xả nhấn" or "Thanh ngang" or "Trụ" or "Bậc"
                || (k.Nhan == ThietBi3D.Nhan && k.Ten is "Nắp két" or "Chậu rửa" or "Gờ chắn nước") || k.AnNet || k.Nhan is "Panel tường" or "Tôn tường" or "Tôn mái" && k.Ten == "Sóng";

            private const double HoMoc = 1.7;
            private const int SoMocToiDa = 16;

            /// <summary>Chọn mốc: nặng trước, hai mốc không sát nhau quá mức đọc được. Còn quá nhiều đoạn (dãy đều chỉ tính một đoạn) thì bỏ dần cả nhóm mốc nhẹ nhất.</summary>
            private List<double> Chon(Dictionary<double, double> moc)
            {
                var kq = new List<double>();
                foreach (var m in moc.OrderByDescending(m => m.Value).ThenBy(m => m.Key)) if (kq.All(k => Math.Abs(k - m.Key) >= HoMoc * _s)) kq.Add(m.Key);
                kq.Sort();
                while (Doan(kq).Count > SoMocToiDa) { double nhe = kq.Min(k => moc[k]) * 1.05; kq.RemoveAll(k => moc[k] <= nhe); }
                return kq;
            }

            /// <summary>Các đoạn kích thước của một dãy mốc; từ năm đoạn bằng nhau liền kề (bậc thang) gộp thành một đoạn ghi "số bậc × bề rộng = tổng".</summary>
            private static List<(double A, double B, string? Chu)> Doan(List<double> moc)
            {
                var kq = new List<(double, double, string?)>();
                for (int i = 0; i + 1 < moc.Count;)
                {
                    double v = moc[i + 1] - moc[i]; int j = i + 1;
                    while (j + 1 < moc.Count && Math.Abs(moc[j + 1] - moc[j] - v) <= 1.01) j++;
                    int n = j - i; double tong = moc[j] - moc[i];
                    if (n >= 5 && Math.Abs(tong - n * Math.Round(tong / n)) < 0.5) { kq.Add((moc[i], moc[j], $"{n}×{tong / n:0}={tong:0}")); i = j; }
                    else { kq.Add((moc[i], moc[i + 1], null)); i++; }
                }
                return kq;
            }

            private static void Cong(Dictionary<double, double> m, double v, double w)
            {
                v = Math.Round(v);
                foreach (double k in new[] { v, v - 1, v + 1 }) if (m.TryGetValue(k, out var cu)) { m[k] = cu + w; return; }
                m[v] = w;
            }

            private void KichThuoc()
            {
                bool duoiNua(NetChieu n, double tam) => (n.A.Y + n.B.Y) / 2 <= tam || Math.Abs(n.A.Y - n.B.Y) > 0.6 * Cua.Cao;
                bool traiNua(NetChieu n, double tam) => (n.A.X + n.B.X) / 2 <= tam || Math.Abs(n.A.X - n.B.X) > 0.6 * Cua.Rong;
                var g = Cua.Tam;
                Dictionary<double, double> duoi, tren, trai, phai;
                if (LaMatBang)
                {
                    duoi = Moc(true, n => duoiNua(n, g.Y)); tren = Moc(true, n => !duoiNua(n, g.Y) || Math.Abs(n.A.Y - n.B.Y) > 0.6 * Cua.Cao);
                    trai = Moc(false, n => traiNua(n, g.X)); phai = Moc(false, n => !traiNua(n, g.X) || Math.Abs(n.A.X - n.B.X) > 0.6 * Cua.Rong);
                }
                else { duoi = Moc(true, _ => true); trai = Moc(false, _ => true); tren = new(); phai = new(); }
                MocThietBi(duoi, tren, trai, phai);

                // Lớp ngoài: chỉ vật bị cắt loại chính (tường, cột, sàn) và trục.
                bool Chinh(NetChieu n) => n.Cat && (n.Chu.Nhan is "Tường bao" or "Tường ngăn" or "Cột" or "Sàn" or "Nền" or "Móng" or "Panel tường" or "Tôn tường");
                var ngoaiX = Moc(true, Chinh); var ngoaiY = Moc(false, Chinh);
                foreach (var (dung, v, _) in _truc) Cong(dung ? ngoaiX : ngoaiY, v, 1e6);

                Chuoi3(true, Chon(duoi), Chon(ngoaiX));
                Chuoi3(false, Chon(trai), Chon(ngoaiY));
                DauTruc(true, _duoi); DauTruc(false, _trai);
                if (LaMatBang)
                {
                    var t = Chon(tren); var p = Chon(phai); var d0 = Chon(duoi); var t0 = Chon(trai);
                    if (t.Any(v => !d0.Any(o => Math.Abs(o - v) < 2))) { Chuoi(t, true, Cua.YMax + DauTien * _s, Cua.YMax, 1); _tren = Math.Max(_tren, Cua.YMax + (DauTien + 5) * _s); }
                    if (p.Any(v => !t0.Any(o => Math.Abs(o - v) < 2))) { Chuoi(p, false, Cua.XMax + DauTien * _s, Cua.XMax, 1); _phai = Math.Max(_phai, Cua.XMax + (DauTien + 2) * _s); }
                }
            }

            /// <summary>Khoảng (mm giấy) từ mép hình đến lớp kích thước đầu; hình bằng chừa chỗ cho ký hiệu cắt.</summary>
            private double DauTien => LaMatBang ? 14 : 9;

            /// <summary>Thiết bị vệ sinh: tim thiết bị và hai đầu bàn đá trên hình bằng, tim trên mặt đứng.</summary>
            private void MocThietBi(Dictionary<double, double> duoi, Dictionary<double, double> tren, Dictionary<double, double> trai, Dictionary<double, double> phai)
            {
                var ds = _t.KT.ThietBiVs.Where(t => t.Tang == _t._k.Tang && t.Loai != LoaiThietBiVs.PheuThu).ToList();
                const double nang = 5e4;
                if (LaMatBang)
                {
                    foreach (var t in ds)
                    {
                        var truoc = t.Goc + t.Huong * 300;
                        if (!CatHinh.Trong(_h.Bien, D(truoc))) continue;
                        bool dung = Math.Abs(t.Huong.Y) > 0.5;
                        var m = dung ? (truoc.Y <= Cua.Tam.Y ? duoi : tren) : truoc.X <= Cua.Tam.X ? trai : phai;
                        double c = dung ? t.Goc.X : t.Goc.Y;
                        Cong(m, c, nang);
                        if (t.Loai == LoaiThietBiVs.Lavabo)
                        {
                            double bien0 = dung ? Cua.XMin : Cua.YMin, bien1 = dung ? Cua.XMax : Cua.YMax;
                            foreach (double e in new[] { c - t.Dai / 2, c + t.Dai / 2 }) if (e > bien0 && e < bien1) Cong(m, e, nang / 2);
                            var ben = dung ? (truoc.X <= Cua.Tam.X ? trai : phai) : truoc.Y <= Cua.Tam.Y ? duoi : tren;
                            double mep = dung ? t.Goc.Y + t.Huong.Y * BoTriKienTruc.SauBanLavabo : t.Goc.X + t.Huong.X * BoTriKienTruc.SauBanLavabo;
                            if (dung ? mep > Cua.YMin && mep < Cua.YMax : mep > Cua.XMin && mep < Cua.XMax) Cong(ben, mep, nang / 2);
                        }
                    }
                    return;
                }
                var u = new Diem2(_h.Huong.U.X, _h.Huong.U.Y);
                foreach (var t in ds)
                {
                    if (Math.Abs(t.Huong.Nhan(u)) > 0.5) continue;
                    double c = t.Goc.Nhan(u);
                    if (c < Cua.XMin || c > Cua.XMax) continue;
                    var (k, _) = _h.Net.Tai(new Diem(c, _t._k.ZSan + (t.Loai == LoaiThietBiVs.Lavabo ? ThietBi3D.CaoBanLavabo - 80 : t.Loai == LoaiThietBiVs.TieuNam ? ThietBi3D.CaoTieu + 200 : 300)));
                    if (k?.Nhan == ThietBi3D.Nhan) Cong(duoi, c, nang);
                }
            }

            /// <summary>Hai lớp lệch nhau vài mm (trục và mép cấu kiện) đọc trên giấy là một.</summary>
            private bool Trung(List<double> a, List<double> b) => a.Count == b.Count && a.Zip(b, (x, y) => Math.Abs(x - y) < 1 + 0.1 * _s).All(x => x);

            /// <summary>Ba lớp kích thước ở phía dưới hoặc bên trái: chi tiết, tường – cột – trục, tổng. Lớp trùng lớp trong thì bỏ.</summary>
            private void Chuoi3(bool ngang, List<double> trong, List<double> ngoai)
            {
                double chan = ngang ? Cua.YMin : Cua.XMin, kc = _c.KichThuoc.KhoangCachLop * _s, vt = chan - DauTien * _s;
                var lop = new List<List<double>>();
                if (trong.Count >= 2) lop.Add(trong);
                if (ngoai.Count >= 2 && !Trung(ngoai, trong) && !(ngoai.Count == 2 && ngoai.All(v => trong.Contains(v)))) lop.Add(ngoai);
                var het = trong.Concat(ngoai).ToList();
                if (het.Count >= 2 && het.Max() - het.Min() >= HoMoc * _s) { var tong = new List<double> { het.Min(), het.Max() }; if (!lop.Any(l => Trung(l, tong))) lop.Add(tong); }
                var daVe = new List<List<double>>();
                double xa = vt; foreach (var l in lop) { double cao = Chuoi(l, ngang, vt, chan, -1, daVe); if (cao == 0) continue; xa = Math.Min(xa, vt - cao); vt -= Math.Max(kc, cao); }
                if (lop.Count == 0) return;
                if (ngang) _duoi = Math.Min(_duoi, vt + kc - 2 * _s); else _trai = Math.Min(_trai, Math.Min(xa, vt + kc - 5 * _s));
            }

            /// <summary>Một chuỗi kích thước. Đoạn không đủ chỗ cho chữ thì chữ đưa sang bên hoặc lên hàng trên, tránh chữ đã có.
            /// Trả về bề dày chuỗi chiếm về phía ngoài; 0 là không vẽ vì trùng một lớp trong <paramref name="daVe"/>.</summary>
            private double Chuoi(List<double> moc, bool ngang, double viTri, double chan, int phia, List<List<double>>? daVe = null)
            {
                double ch = _c.CoChu.KichThuoc * _s, lech = (_c.KichThuoc.KhoangCachChu + _c.CoChu.KichThuoc / 2) * _s, buoc = ch * 1.35;
                // Chữ nằm trên đường kích thước (chuỗi ngang) hoặc bên trái (chuỗi đứng), như mọi tờ khác của bộ.
                int huong = ngang ? 1 : -1; double chan2 = chan + phia * 1.5 * _s; int hangLon = 0;
                Lai:
                var ds = new List<KichThuocThang>(); var dat = new List<Hop>();
                foreach (var (a, b, chu) in Doan(moc))
                {
                    double m = (a + b) / 2;
                    ds.Add(ngang ? new KichThuocThang { NoiDungChu = chu, Diem1 = new(a, chan2), Diem2 = new(b, chan2), DiemDuongKichThuoc = new(m, viTri) }
                        : new KichThuocThang { NoiDungChu = chu, Goc = 90, Diem1 = new(chan2, a), Diem2 = new(chan2, b), DiemDuongKichThuoc = new(viTri, m) });
                }
                Hop O(Diem p, double w) => ngang ? new Hop(p.X - w / 2, p.Y - ch / 2, p.X + w / 2, p.Y + ch / 2) : new Hop(p.X - ch / 2, p.Y - w / 2, p.X + ch / 2, p.Y + w / 2);
                Diem V(double m, int hang) => ngang ? new Diem(m, viTri + huong * (lech + hang * buoc)) : new Diem(viTri + huong * (lech + hang * buoc), m);
                foreach (var k in ds.OrderByDescending(k => k.GiaTri))
                {
                    k.Lop = "KT-KICHTHUOC"; k.KieuKichThuoc = _c.KichThuoc.Ten;
                    double a = ngang ? k.Diem1.X : k.Diem1.Y, b = ngang ? k.Diem2.X : k.Diem2.Y, m = (a + b) / 2, w = DoDacChu.ChieuRong(k.ChuHienThi, _c.CoChu.KichThuoc) * _s;
                    var thu = new List<(double M, int H)> { (m, 0) };
                    if (b - a < w + 0.5 * _s)
                    {
                        thu.Clear();
                        if (a <= moc[0]) thu.Add((a - w / 2 - 0.8 * _s, 0));
                        if (b >= moc[moc.Count - 1]) thu.Add((b + w / 2 + 0.8 * _s, 0));
                        for (int hang = 1; hang < 5; hang++) foreach (double d in new[] { 0, 0.35, -0.35 }) thu.Add((m + d * w, hang));
                    }
                    else { double le = (b - a - w) / 2 - 0.4 * _s, ne = Math.Min(le, w / 2 + 0.7 * _s); thu.AddRange(new[] { (m + ne, 0), (m - ne, 0), (m, 1), (m + ne, 1), (m, 2) }); }
                    int cho = thu.FindIndex(t => !_da.Concat(_duong).Concat(dat).Any(o => o.Cat(O(V(t.M, t.H), w).No(0.35 * _s))));
                    if (cho < 0 && moc.Count > 2)
                    {
                        // Không còn chỗ cho số này: bỏ bớt một mốc ở giữa, đoạn bên cạnh ghi số gộp.
                        int i = moc.IndexOf(a), j = moc.IndexOf(b), bo = i <= 0 ? j : j >= moc.Count - 1 ? i : moc[i] - moc[i - 1] < moc[j + 1] - moc[j] ? i : j;
                        if (bo > 0 && bo < moc.Count - 1) { moc = moc.Where((_, n) => n != bo).ToList(); hangLon = 0; goto Lai; }
                    }
                    var chon = thu[cho < 0 ? thu.Count - 1 : cho];
                    k.ViTriChu = V(chon.M, chon.H); dat.Add(O(k.ViTriChu.Value, w)); hangLon = Math.Max(hangLon, chon.H);
                }
                // Bỏ mốc xong lại giống lớp đã vẽ thì thôi.
                if (daVe != null) { if (daVe.Any(l => Trung(l, moc))) return 0; daVe.Add(moc); }
                _da.AddRange(dat); foreach (var k in ds) _to.Them(k);
                // Đường kích thước cũng chiếm chỗ.
                _duong.Add(ngang ? new Hop(moc[0], viTri - 0.3 * _s, moc[moc.Count - 1], viTri + 0.3 * _s) : new Hop(viTri - 0.3 * _s, moc[0], viTri + 0.3 * _s, moc[moc.Count - 1]));
                return lech + hangLon * buoc + ch + _s;
            }

            // ───────────── cao độ ─────────────

            private void CaoDo()
            {
                var z = new List<double>();
                for (int t = 1; t <= 40; t++) { double c = _t._g.ZTang(t); if (t > 1 && c <= 0) break; if (c > Cua.YMin + 1 && c < Cua.YMax - 1) z.Add(c); }
                foreach (var ct in _t.KT.CauThang) foreach (var n in ct.ChieuNghi) if (_t._k.Vat == LoaiVat.Thang && _t._k.Ten.EndsWith(ct.Ma, StringComparison.Ordinal) && n.Z > Cua.YMin && n.Z < Cua.YMax) z.Add(n.Z);
                double x = _trai - 1.5 * _s, truoc = double.MinValue;
                foreach (double v in z.Select(v => Math.Round(v)).Distinct().OrderBy(v => v))
                {
                    if (v - truoc < 4 * _s) continue; truoc = v;
                    string chu = (Math.Abs(v) < 0.5 ? "±" : v > 0 ? "+" : "-") + (Math.Abs(v) / 1000).ToString("0.000", CultureInfo.InvariantCulture); string nhom = $"cd{_h.Loai}{v:0}";
                    var c = new Chu { Lop = "KT-COTCAO", NoiDung = chu, ChieuCao = _c.CoChu.GhiChu * _s, CanLe = CanLe.PhaiDuoi, Nhom = nhom, ViTri = new Diem(x - 1.5 * _s, v + 2 * _s) };
                    double w = DoDacChu.ChieuRong(chu, _c.CoChu.GhiChu) * _s;
                    _to.Them(c);
                    _to.Them(new DuongThang("KT-COTCAO", new Diem(x - w - 2 * _s, v), new Diem(x + 1.2 * _s, v)) { Nhom = nhom });
                    _to.Them(new DaTuyen("KT-COTCAO", new[] { new Diem(x, v), new Diem(x - 1 * _s, v + 1.6 * _s), new Diem(x + 1 * _s, v + 1.6 * _s) }, true) { Nhom = nhom });
                }
            }

            // ───────────── ghi chú vật liệu ─────────────

            private const int SoGhiChuToiDa = 9;

            private void GhiChu()
            {
                // Dò theo lưới: mỗi loại ghi chú lấy một điểm nằm sâu trong vùng của nó làm đích đường dẫn.
                const int n = 90; var ds = new Dictionary<string, List<(Diem P, bool Cat)>>();
                double bx = Cua.Rong / n, by = Cua.Cao / n; var o = new string?[n, n];
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                    {
                        var p = new Diem(Cua.XMin + (i + 0.5) * bx, Cua.YMin + (j + 0.5) * by); var (k, cat) = _h.Net.Tai(p);
                        if (k == null || NhanDang.GhiChu(k) is not { } g) continue;
                        o[i, j] = g; if (!ds.TryGetValue(g, out var l)) ds[g] = l = new(); l.Add((p, cat));
                    }
                // Chi tiết mỏng (vách compact, bản đế, kính) có thể lọt giữa lưới: lấy thêm từ mảng bị cắt.
                foreach (var m in _h.Net.Mang)
                    if (NhanDang.GhiChu(m.Khoi) is { } g && !ds.ContainsKey(g)) ds[g] = new() { (new Diem((m.Bien[0].X + m.Bien[1].X) / 2, (m.Bien[0].Y + m.Bien[1].Y) / 2), true) };
                if (LaMatBang && _t._veKhoiPhang) ThietBiPhang(ds);
                var chinh = new HashSet<string>(_h.Net.Net.Select(m => m.Chu).Distinct().Where(LaVatChinh).Select(NhanDang.GhiChu).OfType<string>());
                var chon = ds.OrderByDescending(d => chinh.Contains(d.Key) ? 1 : 0).ThenByDescending(d => d.Value.Any(v => v.Cat) ? 1 : 0).ThenByDescending(d => d.Value.Count).Take(SoGhiChuToiDa).ToList();
                if (chon.Count == 0) return;

                int Sau(Diem p, string g)
                {
                    int i = (int)((p.X - Cua.XMin) / bx), j = (int)((p.Y - Cua.YMin) / by), r = 0;
                    while (r < 6 && i - r - 1 >= 0 && j - r - 1 >= 0 && i + r + 1 < n && j + r + 1 < n && o[i - r - 1, j] == g && o[i + r + 1, j] == g && o[i, j - r - 1] == g && o[i, j + r + 1] == g) r++;
                    return r;
                }
                double co = _c.CoChu.GhiChu, buoc = co * DoDacChu.BuocDong * _s, x = _phai + 9 * _s;
                var muc = new List<DuongDanGhiChu.Muc>(); var dong = new List<List<string>>();
                foreach (var g in chon)
                {
                    var d = g.Value.OrderByDescending(p => Sau(p.P, g.Key) * 3 + (p.P.X - Cua.XMin) / Cua.Rong * 4).Take(6).Select(p => p.P).ToList();
                    var chu = ToGiay.NgatDong(g.Key, 38, co); dong.Add(chu);
                    muc.Add(new DuongDanGhiChu.Muc { Dich = d, SoDong = chu.Count });
                }
                double can = dong.Sum(d => d.Count * buoc + 1.4 * _s);
                // Chỉ vật nằm trong dải đường dẫn đi qua mới có thể chắn.
                var tranh = _da.Where(o => o.XMax > Cua.XMin && o.XMin < x && o.YMax > Cua.YMin - can && o.YMin < Cua.YMax + can).ToList();
                List<DuongDanGhiChu.KetQua> Thu(double day, double dinh) => DuongDanGhiChu.Xep(muc, x, day, dinh, buoc, _s, tranh);
                List<Hop> Chan(List<DuongDanGhiChu.KetQua> kq) => tranh.Where(o => kq.Any(k => DuongDanGhiChu.QuaHop(o.No(0.2 * _s), k.Duong))).ToList();
                var xep = Thu(Cua.YMin, Math.Max(Cua.YMax, Cua.YMin + can)); var chan = Chan(xep);
                if (chan.Count > 0)
                {
                    // Thử thêm đích ở chỗ khác của cùng vật, rải đều.
                    for (int i = 0; i < muc.Count; i++) { var v = ds[chon[i].Key]; muc[i].Dich = muc[i].Dich.Concat(Enumerable.Range(0, 12).Select(k => v[k * (v.Count - 1) / 11].P)).Distinct().ToList(); }
                    var kq = Thu(Cua.YMin, Math.Max(Cua.YMax, Cua.YMin + can)); var c = Chan(kq); if (c.Count < chan.Count) (xep, chan) = (kq, c);
                }
                // Ký hiệu cắt, kích thước nằm bên phải hình chắn đường dẫn: dồn cả cột chữ lên trên hoặc xuống dưới chỗ chắn.
                foreach (var vat in chan.Take(2).ToList())
                    foreach (bool len in new[] { true, false })
                    {
                        if (chan.Count == 0) break;
                        double y = len ? vat.YMax + 0.5 * _s : vat.YMin - 0.5 * _s;
                        var kq = len ? Thu(y, Math.Max(Cua.YMax, y + can)) : Thu(Math.Min(Cua.YMin, y - can), y); var c = Chan(kq);
                        if (c.Count < chan.Count) (xep, chan) = (kq, c);
                    }
                for (int i = 0; i < muc.Count; i++)
                {
                    string nhom = $"gc{_h.Loai}{i}";
                    DuongDanGhiChu.Ve(_to, "KT-GHICHU", xep[i].Duong, _s, nhom);
                    for (int k = 0; k < dong[i].Count; k++)
                        _to.Them(new Chu { Lop = "KT-GHICHU", NoiDung = dong[i][k], ViTri = new Diem(x, xep[i].YTren - k * buoc), ChieuCao = co * _s, CanLe = CanLe.TraiGiua, Nhom = nhom });
                }
            }

            private bool LaVatChinh(KhoiVung k) => _t._k.Vat switch
            {
                LoaiVat.ThietBi => k.Nhan == ThietBi3D.Nhan, LoaiVat.Thang => k.Nhan == "Cầu thang", LoaiVat.Cua => k.Nhan == "Cửa", LoaiVat.ChanCot => k.Nhan is "Cột" or "Chân cột, bu lông neo", _ => false,
            };

            private void ThietBiPhang(Dictionary<string, List<(Diem P, bool Cat)>> ds)
            {
                void Them(string g, Diem p) { if (!CatHinh.Trong(_h.Bien, p)) return; if (!ds.TryGetValue(g, out var l)) ds[g] = l = new(); l.Add((p, true)); }
                foreach (var t in _t.KT.ThietBiVs.Where(t => t.Tang == _t._k.Tang))
                    Them(t.Loai switch { LoaiThietBiVs.Lavabo => "Lavabo bàn đá, chậu 660 × 330", LoaiThietBiVs.PheuThu => "Phễu thu sàn", LoaiThietBiVs.XiBet => "Xí bệt có két", LoaiThietBiVs.TieuNam => "Tiểu nam treo tường", _ => ThietBi3D.Ten(t.Loai) },
                        D(t.Goc + t.Huong * (t.Loai == LoaiThietBiVs.PheuThu ? 0 : 250)));
                foreach (var c in _t.KT.Cua.Where(c => c.Tang == _t._k.Tang && c.CatTuong(_t.KT.CaoMatPhangCat))) Them($"Cửa {c.Ma} {c.Rong:0} × {c.Cao:0}", D(c.Tam));
            }

            private void TenHinh()
            {
                string ten = _h.Loai switch { LoaiHinh.MatBang => "MẶT BẰNG", LoaiHinh.MatDung => "MẶT ĐỨNG (NHÌN A)", _ => "MẶT CẮT 1-1" };
                double co = _c.Co(3), y = _duoi - 4 * _s, x = Cua.Tam.X, w = DoDacChu.ChieuRong(ten, co, true) * _s;
                _to.Them(new Chu { Lop = "KT-CHU", NoiDung = ten, ViTri = new Diem(x, y), ChieuCao = co * _s, CanLe = CanLe.GiuaTren, KieuChu = "NX_TIEUDE", VaiTro = VaiTroChu.TieuDe });
                _to.Them(new DuongThang("KT-CHU", new Diem(x - w / 2, y - (co * 1.45) * _s), new Diem(x + w / 2, y - (co * 1.45) * _s)));
            }
        }
    }
}
