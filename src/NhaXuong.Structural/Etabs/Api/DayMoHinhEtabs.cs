using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>Tên ETABS của từng nút / thanh của <see cref="MoHinhEtabs"/> sau khi dựng qua API, và thanh nào ETABS đảo chiều I–J.</summary>
    public sealed class BangTenEtabs
    {
        public string[] Nut { get; set; } = Array.Empty<string>();
        public string[] Thanh { get; set; } = Array.Empty<string>();
        public bool[] Dao { get; set; } = Array.Empty<bool>();
        public Dictionary<string, int> ThanhTheoTen { get; } = new();
        public Dictionary<string, int> NutTheoTen { get; } = new();
        public int SoTang { get; set; }
        public int SoTaiThanh { get; set; }
        public int SoTaiNut { get; set; }
    }

    /// <summary>Dựng mô hình trong ETABS TRỰC TIẾP từ dữ liệu nội bộ (<see cref="MoHinhEtabs"/> – cùng sơ đồ với bộ giải mốc 6 và tệp .e2k mốc 8),
    /// không qua tệp .e2k: vật liệu, tiết diện, tầng, nút, thanh, gối, khớp, góc xoay, load pattern + case, tải thanh, tải nút, tổ hợp + bao.</summary>
    public static class DayMoHinhEtabs
    {
        public static string TenNut(int id) => "N" + (id + 1);
        public static string TenThanh(ThanhE t) => "F" + (t.Id + 1);

        public static BangTenEtabs Day(IEtabsApi api, MoHinhEtabs m, CauHinhEtabs ch, Action<string>? ghi = null)
        {
            var bt = new BangTenEtabs { Nut = new string[m.Nut.Count], Thanh = new string[m.Thanh.Count], Dao = new bool[m.Thanh.Count] };
            api.MoHinhMoi();

            // Tầng: mỗi cao độ nút (gộp < 0,1 mm) – như tệp .e2k
            var zSort = m.Nut.Select(n => n.Z).Distinct().OrderBy(z => z).ToList();
            var zs = new List<double>();
            foreach (var z in zSort) if (zs.Count == 0 || z - zs[zs.Count - 1] >= GhiE2k.DungSai) zs.Add(z);
            var tang = new List<(string, double)>();
            for (int i = 1; i < zs.Count; i++) tang.Add((GhiE2k.TenTang(zs[i]), zs[i] - zs[i - 1]));
            if (zs.Count > 0) api.DatTang(zs[0], tang);
            bt.SoTang = zs.Count;

            foreach (var v in m.VatLieu) api.ThemVatLieu(v);
            bool coBeTong = m.TietDien.Any(t => t.Dang == Core.KetCau.DangTietDien.ChuNhat);
            if (coBeTong) api.ThemVatLieuCotThep(ch.VatLieuCotThep.Ten, ch.VatLieuCotThep.Fy, ch.VatLieuCotThep.Fu);
            foreach (var t in m.TietDien) api.ThemTietDien(t);
            if (coBeTong)
                foreach (var t in m.TietDien.Where(t => t.Dang == Core.KetCau.DangTietDien.ChuNhat))
                {
                    bool cot = m.Thanh.Where(x => x.TietDien == t.Ten).Select(x => LaCot(x.Nhom)).DefaultIfEmpty(true).First();
                    api.KhaiBaoCotThep(t.Ten, cot, ch.VatLieuCotThep.Ten, cot ? ch.LopBaoVeCot : ch.LopBaoVeDam, ch.CoThanhDoc, ch.CoThanhDai);
                }
            ghi?.Invoke($"  Vật liệu {m.VatLieu.Count}, tiết diện {m.TietDien.Count}, tầng {zs.Count}.");

            foreach (var n in m.Nut)
            {
                string ten = api.ThemNut(n.X, n.Y, n.Z, TenNut(n.Id));
                bt.Nut[n.Id] = ten; bt.NutTheoTen[ten] = n.Id;
                if (n.CoGiu) api.GanGoi(ten, new[] { n.UX, n.UY, n.UZ, n.RX, n.RY, n.RZ });
            }
            ghi?.Invoke($"  Nút {m.Nut.Count}.");
            foreach (var t in m.Thanh)
            {
                string ni = bt.Nut[t.NutI], nj = bt.Nut[t.NutJ];
                string ten = api.ThemThanh(ni, nj, t.TietDien, TenThanh(t));
                bt.Thanh[t.Id] = ten; bt.ThanhTheoTen[ten] = t.Id;
                var (pi, _) = api.NutCuaThanh(ten);
                bool dao = pi == nj;
                bt.Dao[t.Id] = dao;
                // [P, V2, V3, T, M2, M3]
                var ki = new[] { false, false, false, t.TI, t.M2I, t.M3I };
                var kj = new[] { false, false, false, false, t.M2J, t.M3J };
                if (ki.Any(x => x) || kj.Any(x => x)) { if (dao) api.GanKhop(ten, kj, ki); else api.GanKhop(ten, ki, kj); }
                if (Math.Abs(t.Goc) > 1e-9) api.GanGocXoay(ten, t.Goc);
            }
            ghi?.Invoke($"  Thanh {m.Thanh.Count} ({bt.Dao.Count(d => d)} thanh ETABS tự đảo chiều I–J, đã đổi khớp/tải theo).");

            foreach (var th in m.TruongHop) api.ThemTruongHop(DungMoHinhEtabs.TenAscii(th.Ma), th.Loai);
            foreach (var q in m.TaiThanh)
            {
                int id = q.Thanh;
                double q1 = bt.Dao[id] ? q.Q2 : q.Q1, q2 = bt.Dao[id] ? q.Q1 : q.Q2;
                api.GanTaiPhanBo(bt.Thanh[id], DungMoHinhEtabs.TenAscii(q.TruongHop), q.Huong, q1, q2);
                bt.SoTaiThanh++;
            }
            foreach (var p in m.TaiNut)
            {
                api.GanTaiNut(bt.Nut[p.Nut], DungMoHinhEtabs.TenAscii(p.TruongHop), new[] { 0, p.FY, p.FZ, p.MX, 0, 0 });
                bt.SoTaiNut++;
            }
            foreach (var c in m.ToHop)
                api.ThemToHop(DungMoHinhEtabs.TenAscii(c.Ma), false, c.HeSo.Select(h => (DungMoHinhEtabs.TenAscii(h.TruongHop), false, h.HeSo)).ToList());
            var tinhToan = m.ToHop.Where(c => c.TinhToan).Select(c => DungMoHinhEtabs.TenAscii(c.Ma)).ToList();
            var tieuChuan = m.ToHop.Where(c => !c.TinhToan).Select(c => DungMoHinhEtabs.TenAscii(c.Ma)).ToList();
            if (tinhToan.Count > 0) api.ThemToHop("BAO-TTGH1", true, tinhToan.Select(t => (t, true, 1.0)).ToList());
            if (tieuChuan.Count > 0) api.ThemToHop("BAO-TTGH2", true, tieuChuan.Select(t => (t, true, 1.0)).ToList());
            ghi?.Invoke($"  Trường hợp {m.TruongHop.Count}, tải thanh {bt.SoTaiThanh}, tải nút {bt.SoTaiNut}, tổ hợp {m.ToHop.Count} + bao.");
            return bt;
        }

        public static bool LaCot(string nhom) => nhom is "Cot" or "CotHoi" or "CotVanPhong" or "CuaTroiDung";
    }
}
