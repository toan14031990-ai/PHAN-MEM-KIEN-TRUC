using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using ACadSharp;
using ACadSharp.Entities;
using ACadSharp.IO;
using ACadSharp.Tables;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using CungTron = NhaXuong.Drawing.TrungGian.CungTron;

namespace NhaXuong.UngDung.DongBo
{
    internal enum LoaiNet { Duong, DaTuyen, Tron, Cung, Chu, KichThuoc, Khoi, To, Khac }

    /// <summary>Một nét của bản vẽ ở dạng so sánh được: nét đọc từ tệp CAD và nét phần mềm tự vẽ đều đổi về dạng này.</summary>
    internal sealed class NetCad
    {
        public LoaiNet Loai;
        public string Lop = "";
        /// <summary>Các điểm của nét (đỉnh, tâm, điểm chèn, điểm đặt chữ).</summary>
        public List<Diem> D = new();
        public bool Kin;
        /// <summary>Chữ, tên block, hoặc chữ ghi đè của kích thước.</summary>
        public string Chu = "";
        /// <summary>Tên trục trong đầu trục (thuộc tính của block).</summary>
        public string ThuocTinh = "";
        public double Goc, Sx = 1, Sy = 1, R;
        /// <summary>Nét gốc của phần mềm; null với nét đọc từ CAD.</summary>
        public ThucThe? Nguon;

        public Diem Neo { get; private set; }
        /// <summary>Đặc trưng không phụ thuộc vị trí: hai nét cùng khoá là cùng một hình, chỉ khác chỗ đặt.</summary>
        public string Khoa { get; private set; } = "";
        public Hop Bao { get; private set; }

        // Cộng một lượng nhỏ trước khi làm tròn để toạ độ lẻ đúng nửa milimét không nhảy qua lại.
        private static long Tron(double v) => (long)Math.Floor(v + 0.513);

        public NetCad Xong()
        {
            double x0 = D.Min(p => p.X), y0 = D.Min(p => p.Y), x1 = D.Max(p => p.X), y1 = D.Max(p => p.Y);
            if (Loai is LoaiNet.Tron or LoaiNet.Cung) { x0 -= R; y0 -= R; x1 += R; y1 += R; }
            Bao = new Hop(x0, y0, x1, y1);
            Neo = Loai is LoaiNet.Duong or LoaiNet.DaTuyen or LoaiNet.To ? new Diem(x0, y0) : D[0];
            var sb = new StringBuilder().Append((int)Loai).Append('|').Append(Lop.ToUpperInvariant()).Append('|').Append(Chu);
            switch (Loai)
            {
                case LoaiNet.To: sb.Append('|').Append(Tron(x1 - x0)).Append('x').Append(Tron(y1 - y0)); break;
                case LoaiNet.Duong:
                case LoaiNet.DaTuyen:
                    foreach (var (a, b) in D.Select(p => (Tron(p.X - x0), Tron(p.Y - y0))).Distinct().OrderBy(p => p)) sb.Append('|').Append(a).Append(',').Append(b);
                    break;
                case LoaiNet.Tron: sb.Append('|').Append(Tron(R)); break;
                case LoaiNet.Cung: sb.Append('|').Append(Tron(R)).Append('|').Append(GocTron(Goc)).Append('|').Append(GocTron(Sx)); break;
                case LoaiNet.Chu: sb.Append('|').Append(GocTron(Goc)); break;
                case LoaiNet.KichThuoc: sb.Append('|').Append(Tron(D[1].X - D[0].X)).Append(',').Append(Tron(D[1].Y - D[0].Y)); break;
                case LoaiNet.Khoi: sb.Append('|').Append(ThuocTinh).Append('|').Append(GocTron(Goc)).Append('|').Append(Math.Round(Sx, 3).ToString(CultureInfo.InvariantCulture)).Append('|').Append(Math.Round(Sy, 3).ToString(CultureInfo.InvariantCulture)); break;
            }
            Khoa = sb.ToString();
            return this;
        }

        private static long GocTron(double g) => ((Tron(g) % 360) + 360) % 360;

        public static string ChuanChu(string? s) => (s ?? "").Replace("%%p", "±").Replace("%%P", "±").Replace("%%c", "Ø").Replace("%%C", "Ø").Replace("\r", "").Trim();
    }

    /// <summary>Đổi tờ bản vẽ của phần mềm thành các nét so sánh, với tên layer như khi xuất ra tệp.</summary>
    internal static class NetPhanMem
    {
        public static List<NetCad> Doi(IEnumerable<ThucThe> ds, ChuanBanVe chuan)
        {
            var ten = new Dictionary<string, string>();
            foreach (var l in chuan.Layer) ten[l.Ten] = l.TenGhi;
            var kq = new List<NetCad>();
            foreach (var t in ds)
            {
                var n = DoiMot(t);
                if (n == null) continue;
                n.Lop = ten.TryGetValue(t.Lop, out var g) ? g : t.Lop;
                n.Nguon = t;
                kq.Add(n.Xong());
            }
            return kq;
        }

        private static NetCad? DoiMot(ThucThe t)
        {
            switch (t)
            {
                case DuongThang d: return new NetCad { Loai = LoaiNet.Duong, D = { d.Dau, d.Cuoi } };
                case DaTuyen p: return p.Dinh.Count == 0 ? null : new NetCad { Loai = LoaiNet.DaTuyen, D = p.Dinh.ToList(), Kin = p.Kin };
                case DuongTron c: return new NetCad { Loai = LoaiNet.Tron, D = { c.Tam }, R = c.BanKinh };
                case CungTron a: return new NetCad { Loai = LoaiNet.Cung, D = { a.Tam }, R = a.BanKinh, Goc = a.GocDau, Sx = a.GocCuoi };
                case Chu { TenThuocTinh: not null }: return null; // nằm trong block
                case Chu c: return new NetCad { Loai = LoaiNet.Chu, D = { c.ViTri }, Chu = NetCad.ChuanChu(c.NoiDung), Goc = c.Goc, R = c.ChieuCao };
                case KichThuocThang k: return new NetCad { Loai = LoaiNet.KichThuoc, D = { k.Diem1, k.Diem2 }, Chu = NetCad.ChuanChu(k.NoiDungChu?.Replace("×", "x")), Goc = k.Goc };
                case ToMau t0 when MauMatNgoai.LaLopNen(t0.Lop): return null; // nền màu không phải nét người dùng sửa
                case ToMau h: return h.Bien.Count == 0 ? null : new NetCad { Loai = LoaiNet.To, D = h.Bien.ToList() };
                case ChenKhoi b: return new NetCad { Loai = LoaiNet.Khoi, D = { b.ViTri }, Chu = b.TenKhoi, ThuocTinh = b.ThuocTinh?.NoiDung ?? "", Goc = b.Goc, Sx = b.TyLe * (b.LatX ? -1 : 1), Sy = b.TyLe * (b.LatY ? -1 : 1) };
                default: return null;
            }
        }
    }

    /// <summary>Tệp CAD người dùng đã sửa, đọc bằng ACadSharp (cả DWG và DXF, không cần AutoCAD).</summary>
    internal sealed class TepCad
    {
        public List<NetCad> Net { get; } = new();
        private readonly Dictionary<string, BlockRecord> _khoi = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<NetCad>> _netKhoi = new(StringComparer.OrdinalIgnoreCase);

        public static TepCad Doc(string duongDan)
        {
            if (!File.Exists(duongDan)) throw new FileNotFoundException($"Không tìm thấy tệp '{duongDan}'.", duongDan);
            CadDocument doc;
            // Mở được cả khi tệp đang mở trong AutoCAD.
            using var s = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            try
            {
                if (LaDwg(s)) { using var r = new DwgReader(s); doc = r.Read(); }
                else { using var r = new DxfReader(s); doc = r.Read(); }
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"Không đọc được tệp CAD '{Path.GetFileName(duongDan)}' ({ex.Message}). Anh thử lưu lại bằng lệnh SAVEAS sang DXF 2013 hoặc DWG 2013 rồi nhập lại.", ex);
            }
            return new TepCad(doc);
        }

        private static bool LaDwg(Stream s)
        {
            // DWG luôn bắt đầu bằng mã phiên bản "AC10xx"; DXF bắt đầu bằng mã nhóm hoặc "AutoCAD Binary DXF".
            var b = new byte[3]; int n = s.Read(b, 0, 3); s.Position = 0;
            return n == 3 && b[0] == 'A' && b[1] == 'C' && b[2] == '1';
        }

        public TepCad(CadDocument doc)
        {
            foreach (var b in doc.BlockRecords) if (!string.IsNullOrEmpty(b.Name)) _khoi[b.Name] = b;
            foreach (var e in doc.Entities) if (Doi(e) is NetCad n) Net.Add(n);
        }

        /// <summary>Các nét của một định nghĩa block (đã nổ block con), toạ độ cục bộ; rỗng nếu tệp không có block này.</summary>
        public List<NetCad> NetKhoi(string ten, int sau = 0)
        {
            if (_netKhoi.TryGetValue(ten, out var kq)) return kq;
            _netKhoi[ten] = kq = new List<NetCad>();
            if (sau > 6 || !_khoi.TryGetValue(ten, out var b)) return kq;
            foreach (var e in b.Entities)
            {
                if (Doi(e) is not NetCad n) continue;
                if (n.Loai != LoaiNet.Khoi) { kq.Add(n); continue; }
                foreach (var c in NetKhoi(n.Chu, sau + 1))
                {
                    if (c.Loai is LoaiNet.Chu or LoaiNet.KichThuoc) continue;
                    var h = c.Bao;
                    kq.Add(new NetCad { Loai = LoaiNet.DaTuyen, Lop = c.Lop, Kin = true, D = new[] { new Diem(h.XMin, h.YMin), new Diem(h.XMax, h.YMin), new Diem(h.XMax, h.YMax), new Diem(h.XMin, h.YMax) }.Select(p => DoiCho(p, n)).ToList() }.Xong());
                }
            }
            return kq;
        }

        /// <summary>Điểm cục bộ của block ra toạ độ nơi chèn.</summary>
        public static Diem DoiCho(Diem p, NetCad chen)
        {
            double a = chen.Goc * Math.PI / 180, x = p.X * chen.Sx, y = p.Y * chen.Sy;
            return new Diem(chen.D[0].X + x * Math.Cos(a) - y * Math.Sin(a), chen.D[0].Y + x * Math.Sin(a) + y * Math.Cos(a));
        }

        private const double DoRad = 180 / Math.PI;

        private static NetCad? Doi(Entity e)
        {
            if (e.Layer?.Name is { } tenLop && NhaXuong.Drawing.BoCuc.ChuDich.LaLopDich(tenLop)) return null; // bản dịch của bộ song ngữ
            if (e is Hatch && MauMatNgoai.LaLopNen(e.Layer?.Name)) return null; // nền màu không phải nét người dùng sửa
            var n = DoiMot(e);
            if (n == null || n.D.Count == 0 || n.D.Any(p => double.IsNaN(p.X) || double.IsNaN(p.Y) || Math.Abs(p.X) > 1e12 || Math.Abs(p.Y) > 1e12)) return null;
            n.Lop = e.Layer?.Name ?? "0";
            return n.Xong();
        }

        private static NetCad? DoiMot(Entity e)
        {
            switch (e)
            {
                case Line l: return new NetCad { Loai = LoaiNet.Duong, D = { new Diem(l.StartPoint.X, l.StartPoint.Y), new Diem(l.EndPoint.X, l.EndPoint.Y) } };
                case LwPolyline p: return new NetCad { Loai = LoaiNet.DaTuyen, D = p.Vertices.Select(v => new Diem(v.Location.X, v.Location.Y)).ToList(), Kin = p.IsClosed };
                case Polyline2D p: return new NetCad { Loai = LoaiNet.DaTuyen, D = p.Vertices.Select(v => new Diem(v.Location.X, v.Location.Y)).ToList(), Kin = p.IsClosed };
                case Arc a: return new NetCad { Loai = LoaiNet.Cung, D = { new Diem(a.Center.X, a.Center.Y) }, R = a.Radius, Goc = a.StartAngle * DoRad, Sx = a.EndAngle * DoRad };
                case Circle c: return new NetCad { Loai = LoaiNet.Tron, D = { new Diem(c.Center.X, c.Center.Y) }, R = c.Radius };
                case AttributeBase: return null;
                case TextEntity t:
                {
                    bool goc = t.HorizontalAlignment == TextHorizontalAlignment.Left && t.VerticalAlignment == TextVerticalAlignmentType.Baseline;
                    var p = goc ? t.InsertPoint : t.AlignmentPoint;
                    return new NetCad { Loai = LoaiNet.Chu, D = { new Diem(p.X, p.Y) }, Chu = NetCad.ChuanChu(t.Value), Goc = t.Rotation * DoRad, R = t.Height };
                }
                case MText m: return new NetCad { Loai = LoaiNet.Chu, D = { new Diem(m.InsertPoint.X, m.InsertPoint.Y) }, Chu = NetCad.ChuanChu(m.PlainText), Goc = m.Rotation * DoRad, R = m.Height };
                case DimensionAligned d:
                    return new NetCad
                    {
                        Loai = LoaiNet.KichThuoc, D = { new Diem(d.FirstPoint.X, d.FirstPoint.Y), new Diem(d.SecondPoint.X, d.SecondPoint.Y) },
                        Chu = d.Text is null or "<>" ? "" : NetCad.ChuanChu(d.Text), Goc = (d as DimensionLinear)?.Rotation * DoRad ?? 0,
                    };
                case Dimension: return null;
                case Hatch h:
                {
                    var ds = h.Paths.SelectMany(p => p.Edges).SelectMany(DiemCanh).ToList();
                    return ds.Count == 0 ? null : new NetCad { Loai = LoaiNet.To, D = ds };
                }
                case Insert i when i.Block != null:
                    return new NetCad
                    {
                        Loai = LoaiNet.Khoi, D = { new Diem(i.InsertPoint.X, i.InsertPoint.Y) }, Chu = i.Block.Name, ThuocTinh = NetCad.ChuanChu(i.Attributes.FirstOrDefault()?.Value),
                        Goc = i.Rotation * DoRad, Sx = i.XScale, Sy = i.YScale,
                    };
                default: return null;
            }
        }

        private static IEnumerable<Diem> DiemCanh(Hatch.BoundaryPath.Edge c)
        {
            if (c is Hatch.BoundaryPath.Polyline p) return p.Vertices.Select(v => new Diem(v.X, v.Y));
            if (c is Hatch.BoundaryPath.Line l) return new[] { new Diem(l.Start.X, l.Start.Y), new Diem(l.End.X, l.End.Y) };
            var h = c.GetBoundingBox();
            return new[] { new Diem(h.Min.X, h.Min.Y), new Diem(h.Max.X, h.Max.Y) };
        }
    }
}
