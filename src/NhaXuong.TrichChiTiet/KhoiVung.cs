using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.SketchUp;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Hộp chữ nhật trong không gian công trình, mm.</summary>
    public readonly record struct Hop3(Diem3 Nho, Diem3 Lon)
    {
        public static readonly Hop3 Rong = new(new(double.MaxValue, double.MaxValue, double.MaxValue), new(double.MinValue, double.MinValue, double.MinValue));
        public Hop3 Gom(Diem3 p) => new(new(Math.Min(Nho.X, p.X), Math.Min(Nho.Y, p.Y), Math.Min(Nho.Z, p.Z)), new(Math.Max(Lon.X, p.X), Math.Max(Lon.Y, p.Y), Math.Max(Lon.Z, p.Z)));
        public bool Cat(Hop3 o) => Nho.X < o.Lon.X && o.Nho.X < Lon.X && Nho.Y < o.Lon.Y && o.Nho.Y < Lon.Y && Nho.Z < o.Lon.Z && o.Nho.Z < Lon.Z;
        public Diem3 Tam => (Nho + Lon) * 0.5;
    }

    /// <summary>Một mặt phẳng của khối, toạ độ công trình.</summary>
    public sealed class MatVung
    {
        public KhoiVung Khoi = null!;
        public List<Diem3[]> Vong = new();
        public Diem3 PhapTuyen;
    }

    /// <summary>Một khối kín của mô hình 3D nằm trong vùng khoanh, kèm tên để ghi chú và tag để chọn cách vẽ.</summary>
    public sealed class KhoiVung
    {
        public string Nhan = "", TenBanSao = "", TenKhuon = "", Ten = "", VatLieu = "";
        public bool Tron, AnNet, Muot;
        public Hop3 Hop = Hop3.Rong;
        public readonly List<MatVung> Mat = new();
    }

    /// <summary>Lấy các khối của mô hình 3D (cùng nguồn với tệp SketchUp) chạm vào một hộp.</summary>
    public static class LayKhoi
    {
        /// <param name="them">Tag tắt sẵn vẫn lấy (cọc khi trích móng).</param>
        public static List<KhoiVung> Trong(CanhSketchUp canh, Hop3 hop, string them = "")
        {
            var kq = new List<KhoiVung>();
            foreach (var b in canh.BanSao)
                if (b.Nhan == them || !canh.NhanTatSan.Contains(b.Nhan)) Them(b, b.Nhan, b.Ten, p => p, hop, kq);
            return kq;
        }

        private static void Them(BanSaoSk b, string nhan, string ten, Func<Diem3, Diem3> cha, Hop3 hop, List<KhoiVung> kq)
        {
            Diem3 Ra(Diem3 p) => cha(b.Ra(p));
            foreach (var k in b.Khuon.Khoi) if (Dua(k, Ra, nhan, ten, b.Khuon.Ten, hop) is { } v) kq.Add(v);
            foreach (var c in b.Khuon.Con) Them(c, nhan, ten, Ra, hop, kq);
        }

        /// <summary>Đưa một khối về toạ độ công trình; null nếu nằm ngoài hộp.</summary>
        public static KhoiVung? Dua(KhoiSk k, Func<Diem3, Diem3> ra, string nhan, string ten, string khuon, Hop3 hop)
        {
            var v = new KhoiVung { Nhan = nhan, TenBanSao = ten, TenKhuon = khuon, Ten = k.Ten, VatLieu = k.VatLieu, Tron = k.Tron, AnNet = k.AnNet, Muot = k.Muot || k.AnhTungMat };
            foreach (var m in k.Mat)
            {
                var t = new MatVung { Khoi = v };
                t.Vong.Add(m.Vong.Select(ra).ToArray());
                foreach (var l in m.Lo) t.Vong.Add(l.Select(ra).ToArray());
                foreach (var p in t.Vong[0]) v.Hop = v.Hop.Gom(p);
                v.Mat.Add(t);
            }
            if (v.Mat.Count == 0 || !v.Hop.Cat(hop)) return null;
            // Bản sao đặt lật gương thì chiều vòng đảo theo: trả lại để pháp tuyến luôn hướng ra ngoài.
            var g = ra(new Diem3(0, 0, 0));
            bool lat = (ra(Diem3.TrucX) - g).Cheo(ra(Diem3.TrucY) - g).Nhan(ra(Diem3.TrucZ) - g) < 0;
            foreach (var t in v.Mat)
            {
                if (lat) foreach (var d in t.Vong) Array.Reverse(d);
                t.PhapTuyen = CanhSketchUp.PhapTuyen(t.Vong[0]);
            }
            return v;
        }
    }
}
