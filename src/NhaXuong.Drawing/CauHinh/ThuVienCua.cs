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
        public const string LopSo = "KT-CUA-SO", LopCuon = "KT-CUA-CUON";
        public const string LopKhuat = "KT-CUA-KHUAT";
        /// <summary>Lớp chèn block theo loại cửa (NT-CUA, NT-CUA CUON, 11.DTC-CUA của bản vẽ mẫu).</summary>
        public static string LopChen(LoaiCua l) => l is LoaiCua.CuaCuon or LoaiCua.CuaTruot ? LopCuon : l is LoaiCua.CuaSo or LoaiCua.Louver ? LopSo : LopCua;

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

        private Dictionary<LoaiCua, BlockCua> _rieng = new();
        /// <summary>Thư viện này cộng thêm các block CAD người dùng chọn cho từng loại cửa trong mô hình (kienTruc.mauCua).</summary>
        public ThuVienCua VoiBlockCua(MoHinhDaDung m)
        {
            var r = BlockCua.DocMau(m.CongTrinh.KienTruc?.MauCua);
            if (r.Count == 0 && _rieng.Count == 0) return this;
            return new ThuVienCua { GhiChu = GhiChu, ThamSo = ThamSo, Khoi = Khoi, ThuMucGoc = ThuMucGoc, _rieng = r };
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
            if (_rieng.TryGetValue(n.Loai, out var br) && n.CaoDoBau < caoMatPhangCat)
            {
                k.ThucThe.AddRange(br.Dung(W, T, LopChen(n.Loai), n.Loai is LoaiCua.CuaCuon or LoaiCua.CuaSo));
                return k;
            }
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
            double h = T / 2, kh = Math.Min(110, h);
            // Khuôn và cánh cửa đi theo block NT-CUA-01 của mẫu: khuôn 60 có gờ 10 ở nửa tường phía cánh mở, cánh dày 40 có ô kính, cung mở.
            // x: mép lỗ cửa; d = +1: khuôn trái, −1: khuôn phải.
            void Khuon(double x, int d)
            {
                e.Add(new DaTuyen(LopCua, new[] { new Diem(x, h - kh), new Diem(x + d * 60, h - kh), new Diem(x + d * 60, h - 40), new Diem(x + d * 50, h - 40), new Diem(x + d * 50, h), new Diem(x, h) }, true));
                D(LopCua, x, -h, x, h);
            }
            void Canh(double x, int d, double dai)
            {
                Hcn(LopCua, x + d * 50, h, x + d * 90, h + dai);
                if (dai > 400) Hcn(LopCua, x + d * 50, h + 100, x + d * 90, h + dai - 100);
                D(LopCua, x + d * 70, h + 100, x + d * 70, h + dai - 100);
                e.Add(new CungTron(LopCua, new Diem(x + d * 50, h), dai, d > 0 ? 0 : 90, d > 0 ? 90 : 180));
            }
            switch (cfg.Kieu == "Canh" ? n.HaiCanh ? "Canh2" : "Canh1" : cfg.Kieu)
            {
                case "Canh1":
                    Khuon(-W / 2, 1); Khuon(W / 2, -1);
                    Canh(-W / 2, 1, W - 100);
                    break;
                case "Canh2":
                    Khuon(-W / 2, 1); Khuon(W / 2, -1);
                    Canh(-W / 2, 1, (W - 100) / 2); Canh(W / 2, -1, (W - 100) / 2);
                    break;
                case "Cuon":
                    // Theo mẫu NT-CUACUON-01: hai ray 80 × 78 ở mép ngoài tường, hai nét lá cuốn.
                    Hcn(LopCuon, -W / 2, -h, -W / 2 + 80, -h + 78);
                    Hcn(LopCuon, W / 2 - 80, -h, W / 2, -h + 78);
                    D(LopCuon, -W / 2 + 40, -h + 46.4, W / 2 - 40, -h + 46.4); D(LopCuon, -W / 2 + 40, -h + 74.6, W / 2 - 40, -h + 74.6);
                    D(LopCuon, -W / 2, -h, -W / 2, h); D(LopCuon, W / 2, -h, W / 2, h);
                    break;
                case "Truot":
                {
                    double d = TS("dayLaCuaTruot", 60), v = TS("vuotCuaTruot", 100);
                    Hcn(LopCuon, -W / 2 - v, h + 20, W / 2 + v, h + 20 + d);
                    Hcn(LopKhuat, W / 2 - v, h + 20, 1.5 * W + v, h + 20 + d);
                    // Mũi tên chiều trượt.
                    double ym = h + 20 + d + 150;
                    D(LopCuon, 0, ym, W / 2, ym); D(LopCuon, W / 2, ym, W / 2 - 150, ym + 80); D(LopCuon, W / 2, ym, W / 2 - 150, ym - 80);
                    D(LopCuon, -W / 2, -h, -W / 2, h); D(LopCuon, W / 2, -h, W / 2, h);
                    break;
                }
                case "So":
                {
                    if (!cat) { Hcn(LopKhuat, -W / 2, -h, W / 2, h); break; }
                    // Theo mẫu "Cửa sổ MB": cánh trượt so le trên hai ray 50, khuôn 50 hai đầu mỗi cánh, kính ở giữa cánh.
                    Hcn(LopSo, -W / 2, -h, W / 2, h);
                    int so = (int?)n.SoO ?? Math.Max(2, 2 * (int)Math.Round(W / 1500));
                    double p = W / so, ray = Math.Min(50, T / 2);
                    for (int i = 0; i < so; i++)
                    {
                        double x0 = -W / 2 + i * p, x1 = x0 + p, y0 = -h + (i % 4 is 1 or 2 ? ray : 0);
                        Hcn(LopSo, x0, y0, x0 + 50, y0 + ray); Hcn(LopSo, x1 - 50, y0, x1, y0 + ray);
                        D(LopSo, x0 + 50, y0 + ray * 0.4, x1 - 50, y0 + ray * 0.4); D(LopSo, x0 + 50, y0 + ray * 0.6, x1 - 50, y0 + ray * 0.6);
                    }
                    D(LopKhuat, -W / 2, -h + 2 * ray, W / 2, -h + 2 * ray);
                    break;
                }
                case "Louver":
                {
                    string l = cat ? LopSo : LopKhuat;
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
            LoaiCua.CuaDi1Canh => "Canh1", LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem => "Canh", LoaiCua.CuaCuon => "Cuon",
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
