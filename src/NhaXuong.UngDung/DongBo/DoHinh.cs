using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.UngDung.DongBo
{
    /// <summary>Một hình của phần mềm (mặt bằng, mặt đứng, mặt cắt) đã tìm thấy chỗ nằm trong tệp CAD.</summary>
    internal sealed class HinhDaKhop
    {
        public int ChiSo;
        public ToBanVe To = null!;
        public ThongTinHinh Hinh = null!;
        /// <summary>Toạ độ trong tệp CAD = toạ độ hình + Doi.</summary>
        public Diem Doi;
        /// <summary>Phần nét của phần mềm còn y nguyên trong tệp (0…1).</summary>
        public double DiemKhop;
        /// <summary>Vùng của hình, toạ độ tệp CAD.</summary>
        public Hop Vung;
        public List<NetCad> NetPm = new();
        /// <summary>Nét phần mềm không còn thấy trong tệp: đã bị dời, sửa hoặc xoá.</summary>
        public List<NetCad> Mat = new();
        /// <summary>Nét trong tệp không có trong bản phần mềm vẽ: mới, đã dời hoặc đã sửa.</summary>
        public List<NetCad> Moi = new();
        /// <summary>Mọi nét của tệp thuộc hình này.</summary>
        public List<NetCad> NetTep = new();

        /// <summary>Nét khung giấy, khung tên: không so, người dùng ghi gì trong đó cũng không ảnh hưởng mô hình.</summary>
        public List<NetCad> KhungTen = new();

        public string Ten => To.Ten;
        public bool LaKhungTen(NetCad n)
        {
            var p = VeHinh(n.Bao.Tam);
            return KhungTen.Any(k => k.Khoa == n.Khoa && Math.Abs(k.Neo.X + Doi.X - n.Neo.X) <= DoHinh.SaiSo && Math.Abs(k.Neo.Y + Doi.Y - n.Neo.Y) <= DoHinh.SaiSo)
                || OKhungTen is Hop o && p.X >= o.XMin && p.X <= o.XMax && p.Y >= o.YMin && p.Y <= o.YMax;
        }
        /// <summary>Ô khung tên (không kể đường viền tờ giấy).</summary>
        public Hop? OKhungTen
        {
            get
            {
                if (_daTinhO) return _o;
                _daTinhO = true;
                if (KhungTen.Count == 0) return null;
                var bao = KhungTen.Select(n => n.Bao).Aggregate((a, b) => a.Gop(b));
                var nho = KhungTen.Where(n => n.Bao.Rong < 0.7 * bao.Rong && n.Bao.Cao < 0.7 * bao.Cao).Select(n => n.Bao).ToList();
                return _o = nho.Count == 0 ? null : nho.Aggregate((a, b) => a.Gop(b));
            }
        }
        private Hop? _o; private bool _daTinhO;
        /// <summary>Đổi điểm trong tệp CAD về toạ độ của hình.</summary>
        public Diem VeHinh(Diem p) => p - Doi;
    }

    /// <summary>Tìm từng hình của phần mềm trong tệp CAD bằng cách so nét, không dựa vào vị trí tờ: người dùng có thể đã dời, xoá bớt tờ,
    /// chép sang tệp khác, hoặc xuất theo khổ giấy khác.</summary>
    internal static class DoHinh
    {
        /// <summary>Sai số vị trí khi coi hai nét là một, mm.</summary>
        public const double SaiSo = 2;
        private const double NguongKhop = 0.35;

        /// <summary>Các cách phần mềm trình bày cùng một mô hình; thử lần lượt để tìm cách đã dùng khi xuất tệp.</summary>
        public static IEnumerable<Func<MoHinhDaDung, List<ToBanVe>>> CacCachVe(ChuanBanVe chuan, ThuVienCua? thuVien = null)
        {
            var tv = thuVien ?? ThuVienCua.MacDinh();
            foreach (var kho in new[] { "A3", "A1" })
            {
                var k = kho;
                yield return m => LePhanMem(m, chuan, tv, k);
                yield return m =>
                {
                    var ch = CauHinhHoSo.MacDinh(); ch.KhoGiay = k;
                    return new XepHoSo(m, chuan, ch, tv, "").Tao().To.SelectMany(t => t.KhungNhin).Select(v => v.Nguon).Distinct().Where(t => t.Hinh != null).ToList();
                };
            }
        }

        private static List<ToBanVe> LePhanMem(MoHinhDaDung m, ChuanBanVe chuan, ThuVienCua tv, string kho)
        {
            var kq = new List<ToBanVe>();
            // Ký hiệu tờ dẫn chiếu trong bảng ghi chú, đánh số như lệnh ve.
            var kt = m.KienTruc; string tienTo = string.IsNullOrWhiteSpace(m.CongTrinh.ThongTin.MaHoSo) ? "" : m.CongTrinh.ThongTin.MaHoSo + "-";
            var maThang = kt.CauThang.Select(c => c.Ma).Distinct().ToList();
            int tong = 3 + Math.Max(0, (kt.NhieuTang?.SoTang ?? 1) - 1) + (m.CongTrinh.KhoiVanPhong?.SoTang ?? 0) + 1 + kt.MatDung.Count + kt.MatCat.Count + maThang.Count;
            string KyHieu(int i) => $"{tienTo}KT-{i:00}";
            string toTk = KyHieu(tong);
            var toThang = maThang.Select((ma, i) => (ma, i)).ToDictionary(x => x.ma, x => KyHieu(tong - maThang.Count + x.i));
            void Them(Func<TuyChonMatBang, ToBanVe> tao)
            {
                var to = tao(new TuyChonMatBang { KhoGiay = kho });
                if (to.QuaKho && kho == "A3") to = tao(new TuyChonMatBang { KhoGiay = "A1" }); // như lệnh ve
                if (to.Hinh != null) kq.Add(to);
            }
            Them(t => new MatBangDinhVi(m, chuan, t).Tao());
            Them(t => new MatBangKienTruc(m, chuan, t, tv, null, toTk) { ToChiTietThang = toThang }.Tao());
            for (int i = 2; i <= (m.KienTruc.NhieuTang?.SoTang ?? 1); i++) { int tang = i; Them(t => new MatBangKienTruc(m, chuan, t, tv, null, toTk) { ToChiTietThang = toThang, TangXuong = tang }.Tao()); }
            for (int i = 1; i <= (m.CongTrinh.KhoiVanPhong?.SoTang ?? 0); i++) { int tang = i; Them(t => new MatBangKienTruc(m, chuan, t, tv, tang, toTk) { ToChiTietThang = toThang }.Tao()); }
            Them(t => new MatBangMai(m, chuan, t).Tao());
            for (int i = 0; i < m.KienTruc.MatDung.Count; i++) { int c = i; Them(t => new MatDung(m, chuan, t, c, toTk).Tao()); }
            foreach (var (canh, ten) in MatDungVanPhong.CacMat(m)) Them(t => new MatDungVanPhong(m, chuan, t, canh, ten).Tao());
            for (int i = 0; i < m.KienTruc.MatCat.Count; i++) { int c = i; Them(t => new MatCat(m, chuan, t, c).Tao()); }
            return kq;
        }

        public static List<HinhDaKhop> Tim(IReadOnlyList<ToBanVe> cacTo, TepCad tep, ChuanBanVe chuan)
        {
            var theoKhoa = tep.Net.GroupBy(n => n.Khoa).ToDictionary(g => g.Key, g => g.ToList());
            var ung = new List<(HinhDaKhop H, List<Diem> Doi)>();
            for (int i = 0; i < cacTo.Count; i++)
            {
                var net = NetPhanMem.Doi(cacTo[i].ThucThe.Where(t => !t.ThuocKhungTen), chuan);
                if (net.Count == 0) continue;
                ung.Add((new HinhDaKhop { ChiSo = i, To = cacTo[i], Hinh = cacTo[i].Hinh!, NetPm = net, KhungTen = NetPhanMem.Doi(cacTo[i].ThucThe.Where(t => t.ThuocKhungTen), chuan) }, DoiCoThe(net, theoKhoa)));
            }
            var daDung = new HashSet<NetCad>();
            var kq = new List<HinhDaKhop>();
            var diem = new Dictionary<(int, int), (double Diem, List<NetCad> Trung)>();
            while (ung.Count > 0)
            {
                (int U, int D, double Diem) tot = (-1, -1, NguongKhop);
                for (int u = 0; u < ung.Count; u++)
                    for (int d = 0; d < ung[u].Doi.Count; d++)
                    {
                        var khoa = (ung[u].H.ChiSo, d);
                        // Chỉ tính lại khi nét của nó vừa bị hình khác lấy mất.
                        if (!diem.TryGetValue(khoa, out var c) || c.Trung.Any(daDung.Contains)) diem[khoa] = c = ChamDiem(ung[u].H.NetPm, ung[u].Doi[d], theoKhoa, daDung);
                        if (c.Diem > tot.Diem) tot = (u, d, c.Diem);
                    }
                if (tot.U < 0) break;
                var (h, doi) = ung[tot.U];
                h.Doi = doi[tot.D]; h.DiemKhop = tot.Diem;
                DoiChieu(h, theoKhoa, daDung);
                kq.Add(h); ung.RemoveAt(tot.U);
            }
            // Nét còn lại thuộc hình nào thì xét theo vùng hình.
            foreach (var n in tep.Net)
            {
                if (daDung.Contains(n)) continue;
                var p = n.Bao.Tam;
                var h = kq.Where(k => k.Vung.XMin <= p.X && p.X <= k.Vung.XMax && k.Vung.YMin <= p.Y && p.Y <= k.Vung.YMax)
                    .OrderBy(k => Math.Abs(p.X - k.Vung.Tam.X) / k.Vung.Rong + Math.Abs(p.Y - k.Vung.Tam.Y) / k.Vung.Cao).FirstOrDefault();
                if (h == null || h.LaKhungTen(n)) continue;
                h.Moi.Add(n); h.NetTep.Add(n);
            }
            return kq.OrderBy(k => k.ChiSo).ToList();
        }

        private static double TrongSo(NetCad n) => n.Loai switch { LoaiNet.Khoi => 3, LoaiNet.Chu => 2, LoaiNet.To => 0.5, _ => 1 };

        /// <summary>Bỏ phiếu: mỗi cặp nét cùng hình dạng cho một độ dời; độ dời được nhiều phiếu nhất là chỗ đặt hình.</summary>
        private static List<Diem> DoiCoThe(List<NetCad> net, Dictionary<string, List<NetCad>> tep)
        {
            const double o = 25;
            var phieu = new Dictionary<(long, long), (double W, Diem D)>();
            foreach (var g in net.GroupBy(n => n.Khoa))
            {
                if (!tep.TryGetValue(g.Key, out var ds)) continue;
                var pm = g.ToList();
                if ((long)pm.Count * ds.Count > 900) continue; // nét quá phổ biến, không giúp định vị
                double w = TrongSo(pm[0]) / ds.Count;
                foreach (var a in pm)
                    foreach (var b in ds)
                    {
                        var d = b.Neo - a.Neo;
                        var k = ((long)Math.Round(d.X / o), (long)Math.Round(d.Y / o));
                        phieu[k] = phieu.TryGetValue(k, out var c) ? (c.W + w, c.D) : (w, d);
                    }
            }
            var kq = new List<Diem>();
            foreach (var v in phieu.Values.OrderByDescending(v => v.W).Take(12))
            {
                // Tinh chỉnh bằng trung vị các cặp nằm sát độ dời này.
                if (kq.Any(q => Math.Abs(q.X - v.D.X) < o && Math.Abs(q.Y - v.D.Y) < o)) continue;
                var gan = new List<Diem>();
                foreach (var a in net)
                {
                    if (!tep.TryGetValue(a.Khoa, out var ds) || ds.Count > 400) continue;
                    foreach (var b in ds) { var d = b.Neo - a.Neo; if (Math.Abs(d.X - v.D.X) < o && Math.Abs(d.Y - v.D.Y) < o) gan.Add(d); }
                }
                if (gan.Count == 0) continue;
                kq.Add(new Diem(TrungVi(gan.Select(d => d.X)), TrungVi(gan.Select(d => d.Y))));
                if (kq.Count >= 5) break;
            }
            return kq;
        }

        private static double TrungVi(IEnumerable<double> ds) { var l = ds.OrderBy(v => v).ToList(); return l[l.Count / 2]; }

        private static NetCad? TimTrung(NetCad a, Diem doi, Dictionary<string, List<NetCad>> tep, HashSet<NetCad> daDung)
        {
            if (!tep.TryGetValue(a.Khoa, out var ds)) return null;
            NetCad? tot = null; double dTot = SaiSo;
            foreach (var b in ds)
            {
                double d = Math.Max(Math.Abs(b.Neo.X - a.Neo.X - doi.X), Math.Abs(b.Neo.Y - a.Neo.Y - doi.Y));
                if (d <= dTot && !daDung.Contains(b)) { dTot = d; tot = b; }
            }
            return tot;
        }

        private static (double, List<NetCad>) ChamDiem(List<NetCad> net, Diem doi, Dictionary<string, List<NetCad>> tep, HashSet<NetCad> daDung)
        {
            double co = 0, tong = 0; var trung = new List<NetCad>();
            foreach (var a in net)
            {
                double w = TrongSo(a); tong += w;
                if (TimTrung(a, doi, tep, daDung) is NetCad b) { co += w; trung.Add(b); }
            }
            return (co / tong, trung);
        }

        private static void DoiChieu(HinhDaKhop h, Dictionary<string, List<NetCad>> tep, HashSet<NetCad> daDung)
        {
            foreach (var a in h.NetPm)
            {
                if (TimTrung(a, h.Doi, tep, daDung) is NetCad b) { daDung.Add(b); h.NetTep.Add(b); }
                else h.Mat.Add(a);
            }
            var bao = h.NetPm.Select(n => n.Bao).Aggregate((a, b) => a.Gop(b));
            double no = Math.Max(3000, 0.04 * Math.Max(bao.Rong, bao.Cao));
            h.Vung = new Hop(bao.XMin + h.Doi.X - no, bao.YMin + h.Doi.Y - no, bao.XMax + h.Doi.X + no, bao.YMax + h.Doi.Y + no);
        }
    }
}
