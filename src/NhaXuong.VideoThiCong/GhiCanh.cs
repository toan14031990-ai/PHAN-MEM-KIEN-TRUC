using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.SketchUp;

namespace NhaXuong.VideoThiCong
{
    public sealed class TuyChonVideo
    {
        /// <summary>Tên việc, ngày tháng, số ngày còn lại, thời tiết ở góc hình.</summary>
        public bool CoChu { get; set; } = true;
        /// <summary>Có vài đợt mưa xen trời nắng. Chỉ là hình minh hoạ, tiến độ không tính ngày mưa.</summary>
        public bool CoMua { get; set; } = true;
        /// <summary>Sân, hàng rào, nhà bảo vệ, đường, xe trước nhà ở đoạn cuối.</summary>
        public bool CanhQuan { get; set; } = true;
        /// <summary>Khu công nghiệp quanh khu đất. Chỉ là bối cảnh của video, không vào mô hình, khối lượng, tiến độ.</summary>
        public bool LanCan { get; set; } = true;
        /// <summary>Tệp nhạc nền (mp3, m4a, wav…) trên máy người dùng; null thì video không tiếng. Phần mềm không kèm sẵn bài nào.</summary>
        public string? TepNhac { get; set; }
        /// <summary>Độ dài video (giây).</summary>
        public int ThoiLuong { get; set; } = 60;
        public int Rong { get; set; } = 1920;
        public int Cao { get; set; } = 1080;
    }

    /// <summary>Ghi mô hình và tiến độ thành tệp JSON cho trang quay video. Toạ độ mm, trục Z hướng lên như mô hình; trang web tự đổi hệ.</summary>
    public static class GhiCanh
    {
        public static byte[] Ghi(MoHinhDaDung m, ChuanBanVe chuan, KetQuaTienDo tienDo, TuyChonVideo tc, PhoiMau? mau = null)
        {
            var c = DungCanh.Dung(m, chuan, mau, tc.CanhQuan);
            using var ra = new MemoryStream();
            using (var w = new Utf8JsonWriter(ra)) Ghi(w, m, c, tienDo, tc);
            return ra.ToArray();
        }

        private static void Ghi(Utf8JsonWriter w, MoHinhDaDung m, CanhSketchUp c, KetQuaTienDo tienDo, TuyChonVideo tc)
        {
            var kn = m.CongTrinh.KhoiNha;
            w.WriteStartObject();
            w.WriteString("ten", c.Ten);
            w.WriteBoolean("btct", kn.LoaiKhung == LoaiKhung.Btct);
            w.WriteNumber("cotNgoai", m.KienTruc.Nen.CotNgoaiNha);
            Mang(w, "raTien", c.RaTien.X, c.RaTien.Y);
            // Mặt sàn các tầng xưởng; xưởng một tầng có văn phòng trong nhà thì sàn văn phòng không tính ở đây.
            Mang(w, "san", (m.KienTruc.NhieuTang?.San.Select(s => s.Z) ?? Enumerable.Empty<double>()).OrderBy(z => z).ToArray());
            w.WriteNumber("rong", tc.Rong); w.WriteNumber("cao", tc.Cao); w.WriteNumber("giay", tc.ThoiLuong); w.WriteBoolean("coChu", tc.CoChu); w.WriteBoolean("coMua", tc.CoMua); w.WriteBoolean("lanCan", tc.LanCan); w.WriteBoolean("coNhac", tc.TepNhac != null);

            var vl = c.VatLieu.Values.ToList();
            var soVl = vl.Select((v, i) => (v.Ten, i)).ToDictionary(p => p.Ten, p => p.i);
            w.WriteStartArray("vatLieu");
            foreach (var v in vl)
            {
                var t = TinhChatVatLieu.Tra(v.Ten);
                w.WriteStartObject();
                w.WriteString("ten", v.Ten); Mang(w, "mau", v.R, v.G, v.B); w.WriteNumber("duc", v.Duc); w.WriteNumber("nham", t.Nham); w.WriteNumber("kim", t.KimLoai);
                if (t.Van != "" && !MauXeCay.LaVanMau(t.Van)) { w.WriteString("van", t.Van); w.WriteNumber("coVan", t.CoVan); }
                w.WriteEndObject();
            }
            w.WriteEndArray();

            var soKhuon = c.Khuon.Select((k, i) => (k, i)).ToDictionary(p => p.k, p => p.i);
            // Xe, cây có mẫu GLB: trang quay đọc hình từ tệp mẫu, cảnh chỉ giữ chỗ đặt.
            bool CoMau(string ten) => Regex.Match(ten, @"\[([a-z0-9_]+)\]") is { Success: true } ma && MauXeCay.Tep(ma.Groups[1].Value) != null;
            var can = new HashSet<KhuonSk>();
            void Can(KhuonSk k) { if (can.Add(k)) foreach (var b in k.Con) Can(b.Khuon); }
            foreach (var g in c.BanSao.GroupBy(b => b.Ten)) if (!CoMau(g.Key)) foreach (var b in g) Can(b.Khuon);
            w.WriteStartArray("khuon");
            foreach (var k in c.Khuon)
            {
                w.WriteStartObject();
                if (!can.Contains(k)) { w.WriteStartArray("khoi"); w.WriteEndArray(); w.WriteStartArray("con"); w.WriteEndArray(); w.WriteEndObject(); continue; }
                w.WriteStartArray("khoi");
                foreach (var h in k.Khoi)
                {
                    w.WriteStartArray();
                    w.WriteNumberValue(soVl[h.VatLieu]);
                    foreach (var p in h.Mat.SelectMany(TamGiac)) Diem(w, p);
                    w.WriteEndArray();
                }
                w.WriteEndArray();
                w.WriteStartArray("con");
                foreach (var b in k.Con) { w.WriteStartArray(); w.WriteNumberValue(soKhuon[b.Khuon]); HeTruc(w, b); w.WriteEndArray(); }
                w.WriteEndArray();
                w.WriteEndObject();
            }
            w.WriteEndArray();

            w.WriteStartArray("banSao");
            foreach (var b in c.BanSao.Where(b => !c.NhanTatSan.Contains(b.Nhan) || b.Nhan == "Cọc"))
            {
                w.WriteStartArray();
                w.WriteNumberValue(soKhuon[b.Khuon]); w.WriteStringValue(b.Nhan); w.WriteStringValue(b.Ten); HeTruc(w, b);
                w.WriteEndArray();
            }
            w.WriteEndArray();

            // Ngày lịch đếm từ ngày khởi công = 1.
            int Ngay(DateTime d) => (d - tienDo.KhoiCong).Days + 1;
            w.WriteStartObject("tienDo");
            w.WriteString("khoiCong", tienDo.KhoiCong.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            w.WriteNumber("tongNgay", tienDo.SoNgayLich);
            w.WriteStartArray("viec");
            foreach (var v in tienDo.CongViec)
            {
                w.WriteStartObject();
                w.WriteString("ma", v.Ma); w.WriteNumber("tang", v.Tang ?? 0); w.WriteString("ten", v.Ten); w.WriteNumber("a", Ngay(v.NgayBatDau)); w.WriteNumber("b", Ngay(v.NgayKetThuc));
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteEndObject();
            w.WriteEndObject();
        }

        private static IEnumerable<Diem3> TamGiac(MatSk m)
        {
            foreach (var v in CanhSketchUp.ChiaLoi(m))
                for (int i = 1; i + 1 < v.Count; i++) { yield return v[0]; yield return v[i]; yield return v[i + 1]; }
        }

        private static void Diem(Utf8JsonWriter w, Diem3 p) { So(w, p.X, 1); So(w, p.Y, 1); So(w, p.Z, 1); }
        private static void HeTruc(Utf8JsonWriter w, BanSaoSk b)
        {
            Diem(w, b.Goc);
            foreach (var t in new[] { b.X, b.Y, b.Z }) { So(w, t.X, 6); So(w, t.Y, 6); So(w, t.Z, 6); }
        }

        private static void So(Utf8JsonWriter w, double v, int le) { v = Math.Round(v, le); w.WriteNumberValue(v == 0 ? 0 : v); }
        private static void Mang(Utf8JsonWriter w, string ten, params double[] v) { w.WriteStartArray(ten); foreach (var x in v) So(w, x, 6); w.WriteEndArray(); }
    }
}
