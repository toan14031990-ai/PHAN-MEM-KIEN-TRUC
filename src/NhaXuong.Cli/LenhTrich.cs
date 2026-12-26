using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.TrichChiTiet;
using NhaXuong.UngDung;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>trich</c>: khoanh một vùng trên một hình, ra tờ chi tiết mặt bằng, mặt đứng, mặt cắt (PDF, DXF), hoặc ghi vùng khoanh vào phương án.</summary>
    internal static class LenhTrich
    {
        public static int Chay(string tep, Dictionary<string, string?> tc)
        {
            string? Lay(string k) => tc.TryGetValue(k, out var v) ? v : null;
            var (kq, _) = Program.DocVaDung(tep, tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Không trích được vì dữ liệu nhập có lỗi."); return 2; }
            var m = kq.MoHinh!; var chuan = Lay("chuan-ban-ve") is { } cb ? ChuanBanVe.DocTep(cb) : ChuanBanVe.MacDinh();
            string hinh = Lay("hinh") ?? XemTruoc.HinhKienTruc;
            if (XemTruoc.LaTongHop(hinh) || !XemTruoc.CacHinh(m).Contains(hinh) || hinh.StartsWith(XemTruoc.ChiTiet, StringComparison.Ordinal))
                throw new ArgumentException($"Không có hình '{hinh}'. Các hình khoanh được: {string.Join("; ", XemTruoc.CacHinh(m).Where(h => !XemTruoc.LaTongHop(h) && !h.StartsWith(XemTruoc.ChiTiet, StringComparison.Ordinal)))}.");
            var to = XemTruoc.Tao(m, chuan, hinh);
            double[] So(string ten, int n)
            {
                var ds = Lay(ten)!.Split(',').Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                return ds.Length == n ? ds : throw new ArgumentException($"--{ten} cần {n} số cách nhau bằng dấu phẩy.");
            }
            VungTrich vung;
            if (Lay("tron") != null) { var d = So("tron", 3); vung = VungTrich.HinhTron(to.Hinh!, new Diem(d[0], d[1]), d[2]); }
            else if (Lay("vung") != null) { var d = So("vung", 4); vung = VungTrich.ChuNhat(to.Hinh!, new Diem(d[0], d[1]), new Diem(d[2], d[3])); }
            else throw new ArgumentException("Thiếu vùng khoanh: --vung x0,y0,x1,y1 (vuông, chữ nhật) hoặc --tron x,y,r (tròn), mm theo toạ độ của hình.");
            vung = vung with { TenHinh = to.Ten, Ten = Lay("ten") ?? "" };
            if (vung.Loi() is { } loi) throw new ArgumentException(loi);

            if (Lay("luu") is { } luu)
            {
                m.CongTrinh.KienTruc!.TrichChiTiet.Add(vung.KhaiBao());
                DocGhiMoHinh.GhiTep(m.CongTrinh, luu); Console.WriteLine($"=> Đã ghi vùng khoanh vào {luu}; lệnh xuat sẽ có tờ chi tiết này trong bộ.");
            }
            var (bo, xep, canhBao) = BoTrich.Rieng(new NguonTrich(m, chuan), new[] { vung }, Lay("kho") ?? "A3", Lay("ngay"));
            foreach (var g in canhBao) Console.WriteLine("[CẢNH BÁO] " + g);
            if (bo.To.Count == 0) return 2;
            Console.WriteLine($"=> {bo.To[0].Ten}, tỷ lệ {bo.To[0].TyLe}.");
            if (Lay("pdf") is { } pdf) { new BoGhiPdf { InDenTrang = tc.ContainsKey("den-trang") }.Ghi(bo, chuan, pdf, bo.To[0].Ten); Console.WriteLine("=> Đã xuất " + pdf); }
            if (Lay("dxf") is { } dxf) { new BoGhiHoSoDxf { InDenTrang = tc.ContainsKey("den-trang") }.Ghi(bo, chuan, dxf, true, ""); Console.WriteLine("=> Đã xuất " + dxf); }
            var kt = KiemTraHoSo.KiemTra(bo, chuan, xep.VungDung, xep.OKhungTen);
            foreach (var l in kt.Take(40)) Console.WriteLine("  - " + l);
            return kt.Count > 0 ? 3 : 0;
        }
    }
}
