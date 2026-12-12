using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.Gia;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.CauHinh;

namespace NhaXuong.DuToan.MoHinh.LapDuToan
{
    /// <summary>Đơn giá nhân công (đồng/công) và giá ca máy (đồng/ca) theo mã trong hao phí định mức.</summary>
    public sealed class DonGiaNcMay
    {
        public Dictionary<string, (string Ten, string DonVi, double Gia, string Nguon)> Gia { get; } = new(StringComparer.OrdinalIgnoreCase);
        public string TenNguon { get; set; } = "";

        public static DonGiaNcMay MacDinh() => Doc(CauHinhDuToanKt.DocTaiNguyen(CauHinhDuToanKt.TenTepNcMay), "don_gia_nhan_cong_may.csv (nhúng sẵn, GIẢ LẬP)");
        public static DonGiaNcMay DocTep(string p) => Doc(File.ReadAllText(p, Encoding.UTF8), Path.GetFileName(p));

        public static DonGiaNcMay Doc(string csv, string ten)
        {
            var r = new DonGiaNcMay { TenNguon = ten };
            var dong = DocBang.DocDongCsv(string.Join("\n", csv.Split('\n').Where(l => !l.TrimStart('﻿').StartsWith("#"))));
            if (dong.Count == 0) return r;
            var td = dong[0].Select(x => x.Trim().TrimStart('﻿')).ToList();
            int iMa = td.IndexOf("ma"), iTen = td.IndexOf("ten"), iDv = td.IndexOf("don_vi"), iGia = td.IndexOf("don_gia"), iNg = td.IndexOf("nguon");
            if (iMa < 0 || iGia < 0) throw new FormatException($"'{ten}': cần cột ma, don_gia.");
            string o(string[] d, int i) => i >= 0 && i < d.Length ? d[i].Trim() : "";
            foreach (var d in dong.Skip(1))
            {
                var g = VanBan.DocSo(o(d, iGia));
                if (o(d, iMa).Length == 0 || g == null) continue;
                r.Gia[o(d, iMa)] = (o(d, iTen), o(d, iDv), g.Value, o(d, iNg));
            }
            return r;
        }

        /// <summary>Tìm theo mã; mã nhân công có hậu tố nhóm ("NC.3.5/7 nhóm 2") vẫn lấy theo bậc.</summary>
        public (string Ten, string DonVi, double Gia, string Nguon)? Tim(string ma) =>
            Gia.TryGetValue(ma, out var g) ? g : null;
    }

    /// <summary>Báo giá bổ sung (ma, ten, don_vi, gia, nguon) lấp vật tư công bố giá không có.</summary>
    public static class BaoGiaBoSung
    {
        /// <summary>Thêm vào bảng giá các vật tư chưa có; trả về danh sách mã đã thêm.</summary>
        public static List<string> Gop(BangGiaVatTu gia, string duongDan)
        {
            var them = new List<string>();
            var noiDung = string.Join("\n", File.ReadAllText(duongDan, Encoding.UTF8).Split('\n').Where(l => !l.TrimStart('﻿').StartsWith("#")));
            var dong = DocBang.DocDongCsv(noiDung);
            if (dong.Count == 0) return them;
            var td = dong[0].Select(x => x.Trim().TrimStart('﻿')).ToList();
            int iMa = td.IndexOf("ma"), iDv = td.IndexOf("don_vi"), iGia = td.IndexOf("gia");
            if (iMa < 0 || iGia < 0 || iDv < 0) throw new FormatException($"'{duongDan}': báo giá bổ sung cần cột ma, don_vi, gia.");
            string o(string[] d, int i) => i >= 0 && i < d.Length ? d[i].Trim() : "";
            foreach (var d in dong.Skip(1))
            {
                var ma = o(d, iMa);
                var g = VanBan.DocSo(o(d, iGia));
                if (ma.Length == 0 || g == null || gia.Gia.ContainsKey(ma)) continue;
                gia.Gia[ma] = new GiaVatTu { Ma = ma, DonVi = VanBan.ChuanHoaDonVi(o(d, iDv)), Gia = g.Value, GiaThap = g.Value, GiaCao = g.Value, SoDong = 1, Tinh = "báo giá bổ sung", Ky = Path.GetFileName(duongDan) };
                them.Add(ma);
            }
            return them;
        }
    }

    public enum TrangThaiDong
    {
        /// <summary>Mã chắc chắn hoặc người dùng đã chọn.</summary>
        DaGan,
        /// <summary>CẦN CHỌN: đang tạm tính bằng mã gợi ý thứ nhất.</summary>
        CanChonTamDung,
        /// <summary>Không có mã: chưa tính tiền.</summary>
        ThieuMa,
    }

    /// <summary>Một hao phí của dòng dự toán đã có đơn giá (hoặc thiếu giá).</summary>
    public sealed class HaoPhiCoGia
    {
        public HaoPhiCuThe HaoPhi { get; set; } = new();
        /// <summary>Đơn giá theo đơn vị hao phí (đồng); null = thiếu giá.</summary>
        public double? DonGia { get; set; }
        public string NguonGia { get; set; } = "";
        public string LyDoThieu { get; set; } = "";
    }

    public sealed class DongDuToan
    {
        public int Stt { get; set; }
        public DongKhoiLuong KhoiLuong { get; set; } = new();
        public KetQuaGan Gan { get; set; } = new();
        public TrangThaiDong TrangThai { get; set; }
        /// <summary>Mã dùng để tính tiền (đã gán, hoặc gợi ý thứ nhất khi CẦN CHỌN).</summary>
        public MaDinhMuc? Ma { get; set; }
        public double HeSoDonVi { get; set; } = 1;
        public string DonVi => Ma?.DonVi ?? KhoiLuong.DonVi;
        public double KhoiLuongDm => KhoiLuong.KhoiLuong * HeSoDonVi;
        public List<HaoPhiCoGia> HaoPhi { get; } = new();
        /// <summary>Đơn giá cho 1 đơn vị định mức (đồng).</summary>
        public double DonGiaVL { get; set; }
        public double DonGiaNC { get; set; }
        public double DonGiaM { get; set; }
        /// <summary>% vật liệu khác cộng trên vật liệu chính.</summary>
        public double PhanTramVLKhac { get; set; }
        public double ThanhTienVL => Math.Round(KhoiLuongDm * DonGiaVL, 0);
        public double ThanhTienNC => Math.Round(KhoiLuongDm * DonGiaNC, 0);
        public double ThanhTienM => Math.Round(KhoiLuongDm * DonGiaM, 0);
        public List<string> ThieuGia => HaoPhi.Where(h => h.DonGia == null && !h.HaoPhi.LaPhanTram).Select(h => h.HaoPhi.Ma).Distinct().ToList();
        public bool CanXem => TrangThai != TrangThaiDong.DaGan || ThieuGia.Count > 0;

        /// <summary>Chuỗi đánh dấu cho cột ghi chú của bảng dự toán.</summary>
        public string DanhDau
        {
            get
            {
                var a = new List<string>();
                if (TrangThai == TrangThaiDong.ThieuMa) a.Add("THIẾU MÃ");
                if (TrangThai == TrangThaiDong.CanChonTamDung) a.Add(Ma != null && Ma.LaTamTinh ? "CẦN CHỌN MÃ (đang tạm tính)" : "CẦN CHỌN MÃ (đang dùng gợi ý 1)");
                if (ThieuGia.Count > 0) a.Add("THIẾU GIÁ: " + string.Join(", ", ThieuGia));
                return string.Join("; ", a);
            }
        }
    }

    public sealed class TongHopChiPhi
    {
        public double VL, NC, M;
        public double T => VL + NC + M;
        public double TyLeC, TyLeTT, TyLeTL, TyLeLT, TyLeGtgt;
        public double C => Math.Round(T * TyLeC / 100, 0);
        public double TT => Math.Round(T * TyLeTT / 100, 0);
        public double GT => C + TT;
        public double TL => Math.Round((T + GT) * TyLeTL / 100, 0);
        public double G => T + GT + TL;
        public double Gtgt => Math.Round(G * TyLeGtgt / 100, 0);
        public double Gxd => G + Gtgt;
        public double LT => Math.Round(G * TyLeLT / 100 * (1 + TyLeGtgt / 100), 0);
        public double Tong => Gxd + LT;
    }

    public sealed class KetQuaDuToan
    {
        public string TenCongTrinh { get; set; } = "";
        public string HangMuc { get; set; } = "";
        public string ChuDauTu { get; set; } = "";
        public string DiaDiem { get; set; } = "";
        public string NguonGia { get; set; } = "";
        public string NguonNcMay { get; set; } = "";
        public List<string> BoSungGia { get; } = new();
        public List<DongDuToan> Dong { get; } = new();
        public TongHopChiPhi TongHop { get; set; } = new();
        public CauHinhDuToanKt CauHinh { get; set; } = new();
        public List<string> ThongBao { get; } = new();
        public int SoDaGan => Dong.Count(d => d.TrangThai == TrangThaiDong.DaGan);
        public int SoCanChon => Dong.Count(d => d.TrangThai == TrangThaiDong.CanChonTamDung);
        public int SoThieuMa => Dong.Count(d => d.TrangThai == TrangThaiDong.ThieuMa);
        public int SoThieuGia => Dong.Count(d => d.ThieuGia.Count > 0);
    }

    /// <summary>Gán mã (bảng tra mốc 3), điền đơn giá (công bố giá mốc 2 + báo giá bổ sung + đơn giá nhân công/ca máy), tổng hợp chi phí.</summary>
    public static class LapDuToanKienTruc
    {
        public static KetQuaDuToan Lap(BangKhoiLuong kl, GanMaDinhMuc gan, BangGiaVatTu gia, DonGiaNcMay ncMay, CauHinhDuToanKt ch)
        {
            var kq = new KetQuaDuToan { CauHinh = ch, NguonGia = gia.Nguon, NguonNcMay = ncMay.TenNguon };
            kq.ThongBao.AddRange(kl.ThongBao);
            int stt = 0;
            foreach (var d in kl.SapXep())
            {
                var dd = new DongDuToan { Stt = ++stt, KhoiLuong = d };
                dd.Gan = gan.Gan(d.TaoCongViec(stt));
                var g = dd.Gan;
                if (g.Ma != null && g.TrangThai is TrangThaiGan.ChacChan or TrangThaiGan.NguoiDungChon)
                {
                    dd.TrangThai = TrangThaiDong.DaGan; dd.Ma = g.Ma;
                }
                else if (g.GoiY.Count > 0 && gan.Bang.TheoMa(g.GoiY[0].MaHieu) is MaDinhMuc m1)
                {
                    dd.TrangThai = TrangThaiDong.CanChonTamDung; dd.Ma = m1;
                }
                else dd.TrangThai = TrangThaiDong.ThieuMa;

                if (dd.Ma != null)
                {
                    var hs = GanMaDinhMuc.HeSoDonVi(d.DonVi, dd.Ma.DonVi);
                    if (hs == null)
                    {
                        kq.ThongBao.Add($"Dòng {stt}: đơn vị '{d.DonVi}' không đổi được sang '{dd.Ma.DonVi}' của mã {dd.Ma.MaHieu}; coi như thiếu mã.");
                        dd.TrangThai = TrangThaiDong.ThieuMa; dd.Ma = null;
                    }
                    else dd.HeSoDonVi = hs.Value;
                }
                if (dd.Ma != null) TinhDonGia(dd, g.ThuocTinh, gan.Bang, gia, ncMay);
                kq.Dong.Add(dd);
            }
            var th = new TongHopChiPhi
            {
                VL = kq.Dong.Sum(x => x.ThanhTienVL), NC = kq.Dong.Sum(x => x.ThanhTienNC), M = kq.Dong.Sum(x => x.ThanhTienM),
                TyLeTT = ch.ChiPhi.KhongXacDinhKhoiLuong, TyLeTL = ch.ChiPhi.ThuNhapChiuThue, TyLeGtgt = ch.ChiPhi.ThueGtgt,
            };
            th.TyLeC = Math.Round(CauHinhDuToanKt.ChiPhiCh.TraBac(ch.ChiPhi.ChiPhiChung, th.T) * ch.ChiPhi.HeSoVung, 3);
            th.TyLeLT = CauHinhDuToanKt.ChiPhiCh.TraBac(ch.ChiPhi.NhaTam, th.G);
            kq.TongHop = th;
            return kq;
        }

        private static void TinhDonGia(DongDuToan dd, ThuocTinhCongViec tt, BangTraDinhMuc bang, BangGiaVatTu gia, DonGiaNcMay ncMay)
        {
            double vl = 0, nc = 0, m = 0, pt = 0;
            foreach (var h in PhanTichVatTu.CuTheHoa(dd.Ma!, tt, bang))
            {
                var hp = new HaoPhiCoGia { HaoPhi = h };
                dd.HaoPhi.Add(hp);
                if (h.LaPhanTram) { if (h.Loai == LoaiHaoPhi.VL) pt += h.HaoPhi; continue; }
                if (h.Loai == LoaiHaoPhi.VL)
                {
                    var g = gia.TimGia(h.Ma);
                    if (g == null) { hp.LyDoThieu = "không có trong công bố giá / báo giá bổ sung"; continue; }
                    var hs = VanBan.HeSoQuyDoiGia(VanBan.ChuanHoaDonVi(g.DonVi), VanBan.ChuanHoaDonVi(h.DonVi));
                    if (hs == null) { hp.LyDoThieu = $"giá theo '{g.DonVi}', hao phí theo '{h.DonVi}'"; continue; }
                    hp.DonGia = Math.Round(g.Gia * hs.Value, 2);
                    hp.NguonGia = $"{g.Tinh} {g.Ky}".Trim();
                    vl += h.HaoPhi * hp.DonGia.Value;
                }
                else
                {
                    var g = ncMay.Tim(h.Ma);
                    if (g == null) { hp.LyDoThieu = "chưa có trong bảng đơn giá nhân công / ca máy"; continue; }
                    hp.DonGia = g.Value.Gia;
                    hp.NguonGia = g.Value.Nguon;
                    if (h.Loai == LoaiHaoPhi.NC) nc += h.HaoPhi * g.Value.Gia; else m += h.HaoPhi * g.Value.Gia;
                }
            }
            dd.PhanTramVLKhac = pt;
            dd.DonGiaVL = Math.Round(vl * (1 + pt / 100), 0);
            dd.DonGiaNC = Math.Round(nc, 0);
            dd.DonGiaM = Math.Round(m, 0);
        }

        /// <summary>Báo cáo chữ ngắn để in ra màn hình và ghi tệp _bao_cao.txt.</summary>
        public static string BaoCao(KetQuaDuToan kq)
        {
            var sb = new StringBuilder();
            var iv = CultureInfo.InvariantCulture;
            string t(double v) => v.ToString("#,##0", iv).Replace(",", ".");
            sb.AppendLine($"DỰ TOÁN SƠ BỘ PHẦN KIẾN TRÚC – {kq.TenCongTrinh} – {kq.HangMuc}");
            sb.AppendLine($"Bảng giá: {kq.NguonGia}" + (kq.BoSungGia.Count > 0 ? $" + báo giá bổ sung ({kq.BoSungGia.Count} vật tư)" : ""));
            sb.AppendLine($"Đơn giá nhân công/ca máy: {kq.NguonNcMay}");
            sb.AppendLine($"Công việc: {kq.Dong.Count} | đã gán mã: {kq.SoDaGan} | CẦN CHỌN (đang tạm tính): {kq.SoCanChon} | THIẾU MÃ: {kq.SoThieuMa} | dòng THIẾU GIÁ: {kq.SoThieuGia}");
            var th = kq.TongHop;
            sb.AppendLine($"VL {t(th.VL)} | NC {t(th.NC)} | M {t(th.M)} | T {t(th.T)}");
            sb.AppendLine($"C ({th.TyLeC}%) {t(th.C)} | TT ({th.TyLeTT}%) {t(th.TT)} | TL ({th.TyLeTL}%) {t(th.TL)} | G {t(th.G)} | GTGT ({th.TyLeGtgt}%) {t(th.Gtgt)}");
            sb.AppendLine($"Gxd {t(th.Gxd)} | nhà tạm ({th.TyLeLT}%) {t(th.LT)} | TỔNG {t(th.Tong)} đồng");
            var xem = kq.Dong.Where(d => d.CanXem).ToList();
            if (xem.Count > 0)
            {
                sb.AppendLine("Dòng cần bổ sung:");
                foreach (var d in xem)
                    sb.AppendLine($"  {d.Stt,3}. {d.KhoiLuong.MoTa} [{d.Ma?.MaHieu ?? "—"}] – {d.DanhDau}" + (d.Gan.LyDo.Length > 0 ? $" ({d.Gan.LyDo})" : ""));
            }
            if (kq.ThongBao.Count > 0)
            {
                sb.AppendLine("Ghi chú bóc khối lượng:");
                foreach (var x in kq.ThongBao.Distinct()) sb.AppendLine("  - " + x);
            }
            return sb.ToString();
        }
    }
}
