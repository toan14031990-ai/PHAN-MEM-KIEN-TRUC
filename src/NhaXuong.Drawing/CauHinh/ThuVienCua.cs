using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.CauHinh
{
    /// <summary>Thư viện block cửa cấu hình được (thu_vien_cua.json). Sinh một block cho mỗi mã cửa từ mẫu dựng sẵn hoặc từ block DXF của công ty.</summary>
    public sealed class ThuVienCua
    {
        public string GhiChu { get; set; } = "";
        public Dictionary<string, double> ThamSo { get; set; } = new();
        public List<KhoiCuaCauHinh> Khoi { get; set; } = new();
        /// <summary>Thư mục chứa tệp cấu hình, để giải đường dẫn tương đối của tepDxf.</summary>
        [System.Text.Json.Serialization.JsonIgnore] public string ThuMucGoc { get; set; } = "";

        public const string LopCua = "KT-CUA";
        public const string LopKhuat = "KT-CUA-KHUAT";

        public static ThuVienCua MacDinh()
        {
            var asm = typeof(ThuVienCua).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Drawing.CauHinh.thu_vien_cua.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên thu_vien_cua.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<ThuVienCua>(r.ReadToEnd());
        }

        public static ThuVienCua DocTep(string duongDan)
        {
            var tv = JsonTuyChon.Doc<ThuVienCua>(File.ReadAllText(duongDan));
            tv.ThuMucGoc = Path.GetDirectoryName(Path.GetFullPath(duongDan)) ?? "";
            return tv;
        }

        private double TS(string ten, double macDinh) => ThamSo.TryGetValue(ten, out var v) ? v : macDinh;

        public static string TenKhoi(string ma)
        {
            var sb = new StringBuilder("NX_CUA_");
            foreach (var ch in ma) sb.Append(char.IsLetterOrDigit(ch) && ch < 128 ? char.ToUpperInvariant(ch) : '_');
            return sb.ToString();
        }

        /// <summary>Dựng block cho một mã cửa. <paramref name="caoMatPhangCat"/> quyết định cửa sổ/louver vẽ nét liền (bị cắt) hay nét đứt.</summary>
        public KhoiVe TaoKhoi(NhomCua n, double caoMatPhangCat)
        {
            var cfg = Khoi.FirstOrDefault(k => k.Loai == n.Loai) ?? new KhoiCuaCauHinh { Loai = n.Loai, Kieu = KieuMacDinh(n.Loai) };
            double W = n.Rong, T = Math.Max(n.Day, 1);
            var k = new KhoiVe { Ten = TenKhoi(n.Ma), RongX = W, CaoY = T };
            if (!string.IsNullOrWhiteSpace(cfg.TepDxf))
            {
                var tep = Path.IsPathRooted(cfg.TepDxf!) ? cfg.TepDxf! : Path.Combine(ThuMucGoc, cfg.TepDxf!);
                k.NguonNgoai = new NguonKhoiNgoai { TepDxf = tep, TenKhoi = cfg.TenKhoi, TyLeX = W / cfg.RongGoc, TyLeY = cfg.DayGoc > 0 ? T / cfg.DayGoc : 1 };
                return k;
            }
            bool cat = n.Loai != LoaiCua.CuaTroi && n.CaoDoBau < caoMatPhangCat;
            var e = k.ThucThe;
            void D(string lop, double x1, double y1, double x2, double y2) => e.Add(new DuongThang(lop, new Diem(x1, y1), new Diem(x2, y2)));
            void Hcn(string lop, double x1, double y1, double x2, double y2) => e.Add(new DaTuyen(lop, new[] { new Diem(x1, y1), new Diem(x2, y1), new Diem(x2, y2), new Diem(x1, y2) }, true));
            double h = T / 2;
            switch (cfg.Kieu)
            {
                case "Canh1":
                    // Cánh mở vào phía +Y, bản lề bên trái; khung cửa hai bên.
                    Hcn(LopCua, -W / 2, h, -W / 2 + 40, h + W);
                    e.Add(new CungTron(LopCua, new Diem(-W / 2, h), W, 0, 90));
                    D(LopCua, -W / 2, -h, -W / 2, h); D(LopCua, W / 2, -h, W / 2, h);
                    break;
                case "Canh2":
                    Hcn(LopCua, -W / 2, h, -W / 2 + 40, h + W / 2);
                    Hcn(LopCua, W / 2 - 40, h, W / 2, h + W / 2);
                    e.Add(new CungTron(LopCua, new Diem(-W / 2, h), W / 2, 0, 90));
                    e.Add(new CungTron(LopCua, new Diem(W / 2, h), W / 2, 90, 180));
                    D(LopCua, -W / 2, -h, -W / 2, h); D(LopCua, W / 2, -h, W / 2, h);
                    break;
                case "Cuon":
                {
                    double sau = TS("sauHopCuon", 450), vuot = TS("vuotHopCuon", 150);
                    // Ray dẫn hai bên, lá cuốn ở mép trong tường, hộp cuốn phía trên (nét đứt).
                    Hcn(LopCua, -W / 2, h - 80, -W / 2 + 80, h);
                    Hcn(LopCua, W / 2 - 80, h - 80, W / 2, h);
                    D(LopCua, -W / 2 + 80, h - 40, W / 2 - 80, h - 40);
                    Hcn(LopKhuat, -W / 2 - vuot, h, W / 2 + vuot, h + sau);
                    D(LopCua, -W / 2, -h, -W / 2, h); D(LopCua, W / 2, -h, W / 2, h);
                    break;
                }
                case "Truot":
                {
                    double d = TS("dayLaCuaTruot", 60), v = TS("vuotCuaTruot", 100);
                    Hcn(LopCua, -W / 2 - v, h + 20, W / 2 + v, h + 20 + d);
                    Hcn(LopKhuat, W / 2 - v, h + 20, 1.5 * W + v, h + 20 + d);
                    // Mũi tên chiều trượt.
                    double ym = h + 20 + d + 150;
                    D(LopCua, 0, ym, W / 2, ym); D(LopCua, W / 2, ym, W / 2 - 150, ym + 80); D(LopCua, W / 2, ym, W / 2 - 150, ym - 80);
                    D(LopCua, -W / 2, -h, -W / 2, h); D(LopCua, W / 2, -h, W / 2, h);
                    break;
                }
                case "So":
                {
                    string l = cat ? LopCua : LopKhuat;
                    Hcn(l, -W / 2, -h, W / 2, h);
                    D(l, -W / 2, -15, W / 2, -15); D(l, -W / 2, 15, W / 2, 15);
                    break;
                }
                case "Louver":
                {
                    string l = cat ? LopCua : LopKhuat;
                    Hcn(l, -W / 2, -h, W / 2, h);
                    double b = TS("buocLaLouver", 200);
                    for (double x = -W / 2 + b / 2; x < W / 2 - T * 0.6; x += b) D(l, x, -h, x + T * 0.6, h);
                    break;
                }
                default: // "Troi": dải cửa trời trên mái, vẽ nét đứt.
                    Hcn(LopKhuat, -W / 2, -50, W / 2, 50);
                    break;
            }
            return k;
        }

        private static string KieuMacDinh(LoaiCua l) => l switch
        {
            LoaiCua.CuaDi1Canh => "Canh1", LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem => "Canh2", LoaiCua.CuaCuon => "Cuon",
            LoaiCua.CuaTruot => "Truot", LoaiCua.CuaSo => "So", LoaiCua.Louver => "Louver", _ => "Troi",
        };
    }

    public sealed class KhoiCuaCauHinh
    {
        public LoaiCua Loai { get; set; }
        public string Kieu { get; set; } = "";
        public string? TepDxf { get; set; }
        public string? TenKhoi { get; set; }
        public double RongGoc { get; set; } = 1000;
        public double DayGoc { get; set; } = 200;
    }
}
