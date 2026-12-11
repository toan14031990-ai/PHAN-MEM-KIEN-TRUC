using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Tờ "THỐNG KÊ CỬA": mỗi mã một dòng, số lượng tự đếm từ mô hình, ký hiệu chèn đúng block của mã.</summary>
    public sealed class BangThongKeCua
    {
        public const string TenBanVe = "THỐNG KÊ CỬA";
        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _c;
        private readonly TuyChonMatBang _tc;
        private readonly ThuVienCua _tv;

        public BangThongKeCua(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null, ThuVienCua? tv = null)
        {
            _m = m; _c = c; _tc = tc ?? new TuyChonMatBang(); _tv = tv ?? ThuVienCua.MacDinh();
        }

        public static string TenLoai(LoaiCua l) => l switch
        {
            LoaiCua.CuaDi1Canh => "Cửa đi 1 cánh", LoaiCua.CuaDi2Canh => "Cửa đi 2 cánh", LoaiCua.CuaCuon => "Cửa cuốn", LoaiCua.CuaTruot => "Cửa trượt",
            LoaiCua.CuaThoatHiem => "Cửa thoát hiểm", LoaiCua.CuaSo => "Cửa sổ", LoaiCua.Louver => "Louver", _ => "Cửa trời",
        };

        /// <summary>Các dòng bảng (dùng cho bản vẽ và kiểm thử): mã, loại, kích thước, bậu, số lượng, vị trí, vật liệu.</summary>
        public static List<string[]> Dong(MoHinhKienTruc kt) => kt.ThongKeCua.Select(n => new[]
        {
            n.Ma, TenLoai(n.Loai), $"{n.Rong:0} × {n.Cao:0}",
            Math.Abs(n.CaoDoBau) < 0.5 ? "±0.000" : (n.CaoDoBau / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture),
            n.SoLuong.ToString(CultureInfo.InvariantCulture), ViTri(n), n.VatLieu,
        }).ToList();

        private static string ViTri(NhomCua n)
        {
            if (n.Loai == LoaiCua.CuaTroi) return "Mái, dọc đỉnh nhịp";
            var truc = n.Cua.Where(c => c.Tuong != null).Select(c => string.IsNullOrEmpty(c.Tuong!.Truc) ? "vách" : c.Tuong.Truc).Distinct().ToList();
            var tang = n.Cua.Select(c => c.Tang).Distinct().OrderBy(t => t).ToList();
            string s = truc.Count <= 4 ? "Trục " + string.Join(", ", truc) : $"{truc.Count} trục";
            return tang.Count == 1 && tang[0] == 1 && !n.Cua.Any(c => c.Tuong?.Loai is LoaiTuong.VachNgan or LoaiTuong.VanPhong) ? s : s + "; tầng " + string.Join(", ", tang);
        }

        public ToBanVe Tao()
        {
            var kt = _m.KienTruc;
            var dong = Dong(kt);
            var cot = new List<CotBang> { new(34, true), new(18, true), new(34), new(30, true), new(22, true), new(14, true), new(48), new(70) };
            var hang = new List<string[]> { new[] { "KÝ HIỆU", "MÃ", "LOẠI CỬA", "R × C (mm)", "CAO ĐỘ BẬU", "SL", "VỊ TRÍ", "VẬT LIỆU – GHI CHÚ" } };
            foreach (var d in dong) hang.Add(new[] { "", d[0], d[1], d[2], d[3], d[4], d[5], d[6] });
            hang.Add(new[] { "", "", "Tổng số cửa", "", "", kt.Cua.Count.ToString(CultureInfo.InvariantCulture), "", "" });
            const double hHang = 14;

            // Chọn khổ nhỏ nhất đủ chỗ: A3, A2, A1.
            string kho = _tc.KhoGiay;
            var thu = new[] { "A3", "A2", "A1", "A0" };
            double cao = 0;
            foreach (var k in thu)
            {
                kho = k;
                var (r, c) = _c.LayKhoGiay(k);
                var to0 = new ToBanVe { TyLe = 1 };
                cao = new ToGiay(to0, _c).DoCaoBang(cot, hang, hHang);
                if (cao + 30 + _c.KhungTen.Cao + 20 <= c - _c.Le.Tren - _c.Le.Duoi && cot.Sum(x => x.Rong) <= r - _c.Le.Trai - _c.Le.Phai - 10) break;
            }
            var (rong, caoGiay) = _c.LayKhoGiay(kho);
            var to = new ToBanVe
            {
                Ten = TenBanVe, KhoGiay = kho, TyLe = 1, RongGiay = rong, CaoGiay = caoGiay, GocGiay = new Diem(0, 0),
                KyHieu = _tc.KyHieu ?? ((string.IsNullOrWhiteSpace(_m.CongTrinh.ThongTin.MaHoSo) ? "" : _m.CongTrinh.ThongTin.MaHoSo + "-") + "KT-TK"),
            };
            var g = new ToGiay(to, _c);
            g.VeKhung();
            foreach (var n in kt.ThongKeCua) to.Khoi[ThuVienCua.TenKhoi(n.Ma)] = _tv.TaoKhoi(n, kt.CaoMatPhangCat);

            double w = cot.Sum(x => x.Rong);
            double x0 = _c.Le.Trai + (rong - _c.Le.Trai - _c.Le.Phai - w) / 2;
            double yTieuDe = caoGiay - _c.Le.Tren - 14;
            g.Chu(TenBanVe, x0 + w / 2, yTieuDe, _c.CoChu.TenBanVe, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe);
            double wt = BoCuc.DoDacChu.ChieuRong(TenBanVe, _c.CoChu.TenBanVe, true);
            g.Duong("KT-CHU", x0 + w / 2 - wt / 2, yTieuDe - 1.2, x0 + w / 2 + wt / 2, yTieuDe - 1.2);
            var nhom = kt.ThongKeCua;
            g.VeBang("", x0, yTieuDe - 8, cot, hang, true, hHang, (r, c, x, y, wo, ho) =>
            {
                if (c != 0 || r == 0 || r > nhom.Count) return;
                var n = nhom[r - 1];
                // Ký hiệu: chèn block của mã, thu nhỏ vừa ô (chiều dài lớn nhất gồm cánh mở/hộp cuốn).
                double dai = n.Rong * (n.Loai == LoaiCua.CuaTruot ? 2.1 : 1.3), sau = Math.Max(n.Day, 1) + (n.Loai is LoaiCua.CuaDi1Canh ? n.Rong : n.Loai is LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem ? n.Rong / 2 : 500);
                double k = Math.Min((wo - 6) / dai, (ho - 4) / sau);
                double tx = n.Loai == LoaiCua.CuaTruot ? x + wo / 2 - 0.25 * n.Rong * k : x + wo / 2;
                double ty = y + ho / 2 - (sau / 2 - Math.Max(n.Day, 1) / 2) * k;
                to.Them(new ChenKhoi { Lop = "KT-CUA", TenKhoi = ThuVienCua.TenKhoi(n.Ma), ViTri = new Diem(tx, ty), TyLe = k });
            });
            g.Chu("Ghi chú: số lượng đếm tự động từ mô hình; mọi cửa cùng mã dùng chung một block NX_CUA_<mã> trong bản vẽ mặt bằng.", x0, yTieuDe - 8 - cao - 2, 2.5, CanLe.TraiTren, vaiTro: VaiTroChu.Bang);
            g.VeKhungTen(new NoiDungKhungTen
            {
                ChuDauTu = _m.CongTrinh.ThongTin.ChuDauTu,
                CongTrinh = (_m.CongTrinh.ThongTin.Ten + (string.IsNullOrWhiteSpace(_m.CongTrinh.ThongTin.DiaDiem.Ten) ? "" : " – " + _m.CongTrinh.ThongTin.DiaDiem.Ten)).ToUpperInvariant(),
                HangMuc = _m.CongTrinh.ThongTin.HangMuc.ToUpperInvariant(),
                TenBanVe = TenBanVe, KyHieu = to.KyHieu, Ngay = _tc.Ngay, SoTo = _tc.SoTo, TyLe = "—",
            });
            return to;
        }
    }
}
