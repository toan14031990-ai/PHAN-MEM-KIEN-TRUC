using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Tờ chi tiết của một vùng khoanh: mặt bằng, mặt đứng, mặt cắt 1-1 cùng tỷ lệ, kích thước, cao độ, ghi chú vật liệu. Cả ba hình chiếu từ
    /// cùng một mô hình 3D nên khớp nhau.</summary>
    internal sealed partial class ToChiTiet
    {
        private static readonly int[] TyLeThu = { 5, 10, 15, 20, 25, 40, 50, 75, 100 };
        private readonly NguonTrich _g;
        private readonly VungTrich _v;
        private readonly VungKhongGian _k;
        private ChuanBanVe _c = null!;
        private VungVeTo _to = null!;
        private readonly int _so;
        private readonly List<Hinh> _hinh = new();

        private MoHinhKienTruc KT => _g.MoHinh.KienTruc;

        private enum LoaiHinh { MatBang, MatDung, MatCat }

        /// <summary>Một trong ba hình: hướng chiếu, cửa sổ nhìn và nét đã dựng (không phụ thuộc tỷ lệ).</summary>
        private sealed class Hinh
        {
            public LoaiHinh Loai;
            public HuongChieu Huong = null!;
            public Hop Cua;
            public bool Tron;
            public List<Diem> Bien = null!;
            public ChieuNet Net = null!;
        }

        /// <summary>Dựng nét ba hình. Vùng khoanh không dùng được thì báo <see cref="InvalidOperationException"/>.</summary>
        public ToChiTiet(NguonTrich g, VungTrich v, int so)
        {
            if (v.Loi() is { } loi) throw new InvalidOperationException(loi);
            _g = g; _v = v; _so = so; _k = VungKhongGian.Doi(v, g);
            var khoi = LayKhoi.Trong(_k.Kieu == KieuBang.TongThe ? g.CanhCoSan : g.Canh, _k.Hop, _k.Kieu == KieuBang.Mong ? "Cọc" : "");
            khoi.AddRange(g.LienKet.Trong(_k.Hop)); khoi.AddRange(g.LienKet.CauTruc(_k.Hop, v, _k));
            foreach (var t in KT.ThietBiVs)
            {
                double z = g.ZTang(t.Tang);
                if (z > _k.Hop.Nho.Z - 50 && z < _k.Hop.Lon.Z) khoi.AddRange(ThietBi3D.Dung(t, z, _k.Hop));
            }
            khoi.RemoveAll(k => k.TenBanSao == "Người"); // người chỉ có trong phối cảnh
            if (khoi.Count == 0) throw new InvalidOperationException("Vùng khoanh không có phần nào của công trình.");
            if (_k.Vat == LoaiVat.Trong && khoi.Any(k => k.Nhan == "Tôn mái")) _k.Ten = "Mái";
            if (_k.Vat == LoaiVat.Trong && _v.Hinh.Loai != LoaiHinhVe.MatBang && khoi.Any(k => k.Ten == "Dầm chính cầu trục")) _k.Ten = "Cầu trục";
            DungBaHinh(khoi);
        }

        private void DungBaHinh(List<KhoiVung> khoi)
        {
            var h = _k.Hop;
            double Chieu(Diem3 w, bool lon)
            {
                var ds = new[] { 0, 1, 2, 3, 4, 5, 6, 7 }.Select(i => new Diem3((i & 1) == 0 ? h.Nho.X : h.Lon.X, (i & 2) == 0 ? h.Nho.Y : h.Lon.Y, (i & 4) == 0 ? h.Nho.Z : h.Lon.Z).Nhan(w));
                return lon ? ds.Max() : ds.Min();
            }
            void Them(LoaiHinh loai, HuongChieu hc, double cat, double xa, bool tron, IEnumerable<KhoiVung> ds, Func<KhoiVung, bool>? khongCat = null)
            {
                var cua = new Hop(Chieu(hc.U, false), Chieu(hc.V, false), Chieu(hc.U, true), Chieu(hc.V, true));
                var bien = tron ? Enumerable.Range(0, 72).Select(i => Math.PI * i / 36).Select(a => new Diem(cua.Tam.X + cua.Rong / 2 * Math.Cos(a), cua.Tam.Y + cua.Cao / 2 * Math.Sin(a))).ToList() : DaGiac.TuHop(cua);
                _hinh.Add(new Hinh { Loai = loai, Huong = hc, Cua = cua, Tron = tron, Bien = bien, Net = new ChieuNet(ds, hc, cat, xa, bien, khongCat) });
            }

            // Mặt bằng: cắt cách sàn 1 m như mặt bằng kiến trúc. Chân cột thì cắt ngay trên bản đế và bỏ lớp nền phủ lên.
            double zCat = _k.ZSan + KT.CaoMatPhangCat; Func<KhoiVung, bool> bo = k => k.Nhan is "Cửa" || k.Nhan == ThietBi3D.Nhan;
            Func<KhoiVung, bool> nguyen;
            if (_k.Vat == LoaiVat.ChanCot) bo = k => k.Nhan is "Nền" or "Cửa" or "Sân";
            if (_k.Vat == LoaiVat.Cua && _k.ZCat is double zc) { zCat = zc; bo = k => k.Nhan == ThietBi3D.Nhan; }
            // Thang vẽ đủ các vế của tầng, không cắt ngang vế.
            double tangTren = _g.ZTang(_k.Tang + 1); if (tangTren <= _k.ZSan) tangTren = _k.ZSan + 5000;
            nguyen = k => k.Nhan == "Cầu thang" && k.Hop.Nho.Z > _k.ZSan - 500 && k.Hop.Nho.Z < tangTren - 300;
            if (zCat < h.Nho.Z + 20 || zCat > h.Lon.Z - 20) { zCat = (h.Nho.Z + h.Lon.Z) / 2; if (_v.Hinh.Loai != LoaiHinhVe.MatBang) bo = _ => false; }
            // Khoanh trên mặt đứng, mặt cắt ở chỗ mặt phẳng cắt không gặp vật nào (mái): nhìn từ trên xuống.
            if (_v.Hinh.Loai != LoaiHinhVe.MatBang && (_k.ZSan < h.Nho.Z && khoi.Any(k => k.Nhan == "Tôn mái") || !khoi.Any(k => !bo(k) && k.Hop.Nho.Z < zCat && k.Hop.Lon.Z > zCat && k.Nhan is not ("Xà gồ" or "Giằng")))) { zCat = h.Lon.Z + 1; _tuTren = true; bo = _ => false; }
            // Nút khung thép khoanh trên hình đứng: cắt bằng ngay giữa nút để thấy bụng, cánh, bu lông; mái không che.
            if (_k.Vat == LoaiVat.NutThep && _k.Kieu != KieuBang.KetCauSan) { zCat = _k.Nut is { } nut ? (Math.Max(h.Nho.Z, nut.Tam.Z - nut.Cao) + Math.Min(h.Lon.Z, nut.Tam.Z + nut.Cao)) / 2 : (h.Nho.Z + h.Lon.Z) / 2; bo = _ => false; _tuTren = false; }
            if (_k.TuTren) { zCat = h.Lon.Z + 1; bo = _k.Kieu == KieuBang.KetCauMai ? k => k.Nhan is "Tôn mái" or "Ốp mặt ngoài" : _ => false; }
            var bang = HuongChieu.TuTren; double xaBang = h.Nho.Z; string? an = null;
            switch (_k.Kieu)
            {
                case KieuBang.Tran: bang = HuongChieu.TuDuoi; zCat = _k.ZNhinLen; xaBang = -h.Lon.Z; bo = k => k.Nhan == "Cửa"; an = "- Mặt bằng nhìn từ dưới lên, vị trí theo toạ độ mặt bằng."; break;
                case KieuBang.Mong: zCat = 450; bo = k => k.Nhan is "Nền" or "Sân" or "Cửa" or "Tường bao" or "Tường ngăn" or "Panel tường" or "Tôn tường" or "Ốp mặt ngoài" or "Vách WC" or "Ram dốc, tam cấp" or "Cầu thang"; an = "- Mặt bằng móng không vẽ nền và tường phía trên."; break;
                case KieuBang.KetCauSan: zCat = _k.ZSan + 300; bo = k => k.Nhan is "Sàn" or "Cửa" or "Tường bao" or "Tường ngăn" or "Vách WC" or "Cầu thang" or "Trần" or "Đèn"; an = "- Mặt bằng không vẽ bản sàn phủ trên dầm."; break;
                case KieuBang.KetCauMai: an = "- Mặt bằng nhìn từ trên xuống, không vẽ tôn mái."; break;
            }
            _ghiChuBang = an;
            _veKhoiPhang = bo(new KhoiVung { Nhan = "Cửa" }) && _k.Vat != LoaiVat.ChanCot && _k.Kieu is KieuBang.Tuong or KieuBang.DinhVi or KieuBang.VeSinh;
            _zCat = zCat;
            Them(LoaiHinh.MatBang, bang, bang == HuongChieu.TuTren ? zCat : -zCat, xaBang, _v.Tron && _v.Hinh.Loai == LoaiHinhVe.MatBang, khoi.Where(k => !bo(k)), nguyen);

            var dung = HuongChieu.Ngang(_k.Nhin); var w = dung.W;
            Them(LoaiHinh.MatDung, dung, -_k.MatNhin, Chieu(w, false), _v.Tron && _v.Hinh.Loai != LoaiHinhVe.MatBang, _k.Vat == LoaiVat.ChanCot || _k.Kieu == KieuBang.Mong ? khoi.Where(k => k.Nhan != "Nền") : khoi);

            // Mặt cắt vuông góc mặt đứng, qua tâm vật chính, nhìn về phía còn nhiều phần của vùng khoanh hơn.
            var ngang = new Diem2(dung.U.X, dung.U.Y); double tam = _k.Tam.Nhan(ngang), dau = Chieu(dung.U, false), cuoi = Chieu(dung.U, true);
            _nhinCat = _k.NhinCat ?? ngang * (cuoi - tam >= tam - dau ? 1 : -1); _uCat = tam;
            var cat = HuongChieu.Ngang(_nhinCat);
            Them(LoaiHinh.MatCat, cat, -_k.Tam.Nhan(_nhinCat), Chieu(cat.W, false), false, khoi);
        }

        private bool _veKhoiPhang, _tuTren;
        private string? _ghiChuBang;
        private double _zCat, _uCat;
        private Diem2 _nhinCat;
        private VungVeTo? _giayTruoc;
        private int _tyLeTruoc;

        // ───────────── xếp ba hình lên tờ ─────────────

        /// <summary>Vẽ nguyên tờ ở tỷ lệ lớn nhất mà cả ba hình còn vừa giấy và tránh được khung tên.</summary>
        public ToBanVe Tao(ChuanBanVe c, VungVeTo giay)
        {
            _c = c; _to = giay;
            double dinh = _c.CoChu.TenBanVe * 3 + 4; var v = _to.Vung; var vung = new Hop(v.XMin, v.YMin, v.XMax, v.YMax - dinh);
            foreach (int t in TyLeThu)
            {
                int s = _c.Quy(t); bool cuoi = t == TyLeThu[TyLeThu.Length - 1];
                // Bộ hồ sơ được xếp nhiều lần: tỷ lệ nhỏ hơn tỷ lệ đã vừa với cùng khổ giấy này thì khỏi thử lại.
                if (giay.Equals(_giayTruoc) && t < _tyLeTruoc) continue;
                // Hình lớn hơn cả tờ thì khỏi vẽ thử.
                if (!cuoi && _hinh.Any(h => h.Cua.Rong / s > vung.Rong || h.Cua.Cao / s > vung.Cao)) continue;
                var con = _hinh.Select(h => new VeHinh(this, h, s).Ve()).ToList();
                if (Xep(con, s, vung) is { } cho) { (_giayTruoc, _tyLeTruoc) = (giay, t); return Ghep(con, s, cho, vung); }
                if (!cuoi) continue;
                var to = Ghep(con, s, new[] { new Diem(vung.XMin, vung.YMin), new Diem(vung.XMin, vung.YMin + con[0].CaoGiay), new Diem(vung.XMin + con[1].RongGiay, vung.YMin + con[0].CaoGiay) }, vung);
                to.GhiChuBoCuc.Add($"{to.Ten}: vùng khoanh lớn, hình chi tiết ra ngoài khổ giấy {_to.KhoGiay} ở tỷ lệ 1:{t}.");
                to.QuaKho = true;
                return to;
            }
            throw new InvalidOperationException();
        }

        private string TenTo => (_v.Ten != "" ? _v.Ten : _k.Ten).ToUpperInvariant();
        private const double Ho = 10;

        /// <summary>Tìm cách đặt ba hình (góc dưới trái từng hình, mm giấy): ưu tiên mặt đứng, mặt cắt hàng trên và mặt bằng thẳng cột dưới mặt đứng;
        /// không vừa thì mặt bằng đứng bên cạnh, hoặc cả ba một hàng. Null nếu không cách nào vừa.</summary>
        private Diem[]? Xep(List<ToBanVe> con, int s, Hop vung)
        {
            Diem K(int i) => new(con[i].RongGiay, con[i].CaoGiay);
            Diem mb = K(0), md = K(1), mc = K(2);
            double Mep(int i) => (_hinh[i].Cua.XMin - con[i].GocGiay.X) / s;
            double Duoi(int i) => (_hinh[i].Cua.YMin - con[i].GocGiay.Y) / s;
            IEnumerable<Diem[]> Cach()
            {
                // Mặt đứng, mặt cắt đặt ngang hàng theo cao độ.
                double day = Duoi(1) - Duoi(2);
                double lech = _hinh[1].Huong.U.X > 0.99 ? Mep(1) - Mep(0) : 0;
                foreach (double l in new[] { lech, 0 })
                {
                    double x0 = Math.Max(0, -l);
                    yield return new Diem[] { new(x0 + l, 0), new(x0, mb.Y + Ho), new(x0 + md.X + Ho, mb.Y + Ho + day) };
                    yield return new Diem[] { new(x0 + l, 0), new(x0, mb.Y + Ho), new(Math.Max(x0 + md.X, x0 + l + mb.X) + Ho, mb.Y + Ho + day) };
                }
                double hang = Math.Max(md.Y, mb.Y);
                yield return new Diem[] { new(0, mc.Y + Ho + hang - mb.Y), new(mb.X + Ho, mc.Y + Ho + hang - md.Y), new(0, 0) };
                yield return new Diem[] { new(0, 0), new(mb.X + Ho, 0), new(mb.X + md.X + 2 * Ho, day) };
            }
            foreach (var c0 in Cach())
            {
                double y0 = c0.Min(p => p.Y); var c = c0.Select(p => new Diem(p.X, p.Y - y0)).ToArray();
                double x1 = Enumerable.Range(0, 3).Max(i => c[i].X + K(i).X), y1 = Enumerable.Range(0, 3).Max(i => c[i].Y + K(i).Y);
                if (x1 > vung.Rong || y1 > vung.Cao) continue;
                // Đặt giữa vùng vẽ nếu không vướng khung tên, không thì dồn lên góc trên trái.
                foreach (var (kx, ky) in new[] { (0.5, 0.5), (0.5, 1.0), (0.2, 1.0), (0.0, 1.0) })
                {
                    var d = new Diem(vung.XMin + (vung.Rong - x1) * kx, vung.YMin + (vung.Cao - y1) * ky);
                    if (Enumerable.Range(0, 3).All(i => !new Hop(c[i].X + d.X, c[i].Y + d.Y, c[i].X + d.X + K(i).X, c[i].Y + d.Y + K(i).Y).Cat(_to.KhungTen))) return c.Select(p => p + d).ToArray();
                }
            }
            return null;
        }

        private ToBanVe Ghep(List<ToBanVe> con, int s, Diem[] cho, Hop vung)
        {
            var to = new ToBanVe { Ten = $"CHI TIẾT {_so} – {TenTo}", KhoGiay = _to.KhoGiay, TyLe = s, HeSoGiay = _c.HeSoGiay, GocGiay = new Diem(0, 0), RongGiay = _to.Rong, CaoGiay = _to.Cao };
            var o = new List<Hop> { _to.KhungTen };
            for (int i = 0; i < con.Count; i++)
            {
                var t = con[i]; var doi = new Diem(cho[i].X * s - t.GocGiay.X, cho[i].Y * s - t.GocGiay.Y);
                foreach (var kv in t.Khoi) if (!to.Khoi.ContainsKey(kv.Key)) to.Khoi[kv.Key] = kv.Value;
                foreach (var e in t.ThucThe) { DoiCho.Doi(e, doi); to.Them(e); }
                o.Add(new Hop(cho[i].X, cho[i].Y, cho[i].X + t.RongGiay, cho[i].Y + t.CaoGiay));
            }
            var g = new ToGiay(to, _c); double co = _c.CoChu.GhiChu, buoc = co * DoDacChu.BuocDongBang;
            var gc = GhiChuChung().ToList(); double rong = gc.Max(d => DoDacChu.ChieuRong(d, co, true)) + 2, cao = gc.Count * buoc + 2;
            // Ghi chú đặt vào chỗ trống đầu tiên: ngay trên khung tên, rồi góc dưới trái, rồi dò cả tờ.
            var ung = new List<Diem> { new(_to.KhungTen.XMin, _to.KhungTen.YMax + 2), new(vung.XMax - rong, _to.KhungTen.YMax + 2), new(vung.XMin, vung.YMin) };
            for (double y = vung.YMin; y + cao <= vung.YMax; y += 6) for (double x = vung.XMin; x + rong <= vung.XMax; x += 8) ung.Add(new(x, y));
            bool Trong(Diem p) => p.X >= vung.XMin - 0.1 && p.X + rong <= vung.XMax + 0.1 && p.Y + cao <= vung.YMax && !o.Any(h => h.Cat(new Hop(p.X, p.Y, p.X + rong, p.Y + cao), 0.01));
            if (ung.Any(Trong))
            {
                var p = ung.First(Trong); double y = p.Y + cao - 1;
                foreach (var d in gc) { g.Chu(d, p.X, y, co, CanLe.TraiTren, d.StartsWith("GHI", StringComparison.Ordinal) ? "NX_TIEUDE" : "NX_CHU"); y -= buoc; }
            }
            double yt = Math.Min(o.Skip(1).Max(h => h.YMax) + _c.CoChu.TenBanVe * 3 + 2, _to.Vung.YMax - 1), xt = (o.Skip(1).Min(h => h.XMin) + o.Skip(1).Max(h => h.XMax)) / 2;
            g.TenHinh(to.Ten, "TỶ LỆ 1:" + to.TyLeIn, xt, yt, _c.CoChu.TenBanVe, _c.CoChu.TyLe);
            to.ViTriTieuDe = new Diem(xt, yt);
            return to;
        }

        private IEnumerable<string> GhiChuChung()
        {
            yield return "GHI CHÚ:";
            yield return "- Kích thước, cao độ tính bằng mm và m, lấy từ mô hình công trình.";
            if (_ghiChuBang != null) yield return _ghiChuBang;
            else if (_tuTren || _k.TuTren) yield return "- Mặt bằng nhìn từ trên xuống.";
            else yield return _k.Vat == LoaiVat.ChanCot ? "- Mặt bằng, mặt đứng không vẽ lớp nền phủ chân cột." : $"- Mặt bằng cắt ở cao {(_zCat - _k.ZSan) / 1000:0.0##} m so với mặt sàn.".Replace('.', ',').Replace("sàn,", "sàn.");
            if (CoThietBi) yield return "- Chiều cao đặt thiết bị theo loại thông dụng, đối chiếu catalogue được duyệt.";
        }

        private bool CoThietBi => KT.ThietBiVs.Any(t => t.Tang == _k.Tang && t.Loai != LoaiThietBiVs.PheuThu && t.Goc.X > _k.Hop.Nho.X && t.Goc.X < _k.Hop.Lon.X && t.Goc.Y > _k.Hop.Nho.Y - 50 && t.Goc.Y < _k.Hop.Lon.Y + 50);
    }

    /// <summary>Dời thực thể đi một đoạn.</summary>
    internal static class DoiCho
    {
        public static void Doi(ThucThe t, Diem d)
        {
            switch (t)
            {
                case DuongThang l: l.Dau += d; l.Cuoi += d; break;
                case DaTuyen p: for (int i = 0; i < p.Dinh.Count; i++) p.Dinh[i] += d; break;
                case DuongTron c: c.Tam += d; break;
                case CungTron a: a.Tam += d; break;
                case Chu c: c.ViTri += d; break;
                case ToMau m: for (int i = 0; i < m.Bien.Count; i++) m.Bien[i] += d; break;
                case KichThuocThang k: k.Diem1 += d; k.Diem2 += d; k.DiemDuongKichThuoc += d; if (k.ViTriChu is Diem v) k.ViTriChu = v + d; break;
                case ChenKhoi k: k.ViTri += d; break; // chữ thuộc tính nằm riêng trong danh sách thực thể
                default: throw new NotSupportedException(t.GetType().Name);
            }
        }
    }
}
