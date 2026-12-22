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

        /// <summary>Tên loại kèm số cánh với cửa thoát hiểm.</summary>
        public static string TenLoai(LoaiCua l, double rong) => TenLoai(l) + (l == LoaiCua.CuaThoatHiem ? CuaDinhVi.LaHaiCanh(l, rong) ? " 2 cánh" : " 1 cánh" : "");

        /// <summary>Các dòng bảng (dùng cho bản vẽ và kiểm thử): mã, loại, kích thước, bậu, số lượng, vị trí, vật liệu.</summary>
        public static List<string[]> Dong(MoHinhKienTruc kt) => kt.ThongKeCua.Select(n => new[]
        {
            n.Ma, TenLoai(n.Loai, n.Rong), $"{n.Rong:0} × {n.Cao:0}",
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

        private static readonly CotBang[] Cot = { new(34, true), new(18, true), new(34), new(30, true), new(22, true), new(14, true), new(48), new(70) };
        private static readonly string[] HangTieuDe = { "KÝ HIỆU", "MÃ", "LOẠI CỬA", "R × C (mm)", "CAO ĐỘ BẬU", "SL", "VỊ TRÍ", "VẬT LIỆU – GHI CHÚ" };
        private const double HHang = 14;
        private const string GhiChuBang = "Ghi chú: số lượng đếm tự động từ mô hình; mọi cửa cùng mã dùng chung một block NX_CUA_<mã> trong bản vẽ mặt bằng.";

        public double RongBang => Cot.Sum(c => c.Rong);

        /// <summary>Số mã cửa (số dòng bảng không kể tiêu đề, tổng).</summary>
        public int SoDong => _m.KienTruc.ThongKeCua.Count;

        private List<string[]> Hang(int tu, int den, bool coTong)
        {
            var kt = _m.KienTruc;
            var dong = Dong(kt);
            var hang = new List<string[]> { HangTieuDe };
            for (int i = tu; i < den; i++) { var d = dong[i]; hang.Add(new[] { "", d[0], d[1], d[2], d[3], d[4], d[5], d[6] }); }
            if (coTong) hang.Add(new[] { "", "", "Tổng số cửa", "", "", kt.Cua.Count.ToString(CultureInfo.InvariantCulture), "", "" });
            return hang;
        }

        /// <summary>Chiều cao (mm giấy) khung nhìn bảng gồm các dòng [tu, den): tên + bảng + ghi chú.</summary>
        public double CaoKhungNhin(int tu, int den)
        {
            var to0 = new ToBanVe { TyLe = 1 };
            return 14 + new ToGiay(to0, _c).DoCaoBang(Cot, Hang(tu, den, den >= SoDong), HHang) + (den >= SoDong ? 6 : 0);
        }

        /// <summary>Khung nhìn cho bộ hồ sơ: tên + bảng các dòng [tu, den) (dòng tổng và ghi chú ở phần cuối), không khung giấy.</summary>
        public ToBanVe TaoKhungNhin(int tu, int den)
        {
            var kt = _m.KienTruc;
            bool cuoi = den >= SoDong;
            var hang = Hang(tu, den, cuoi);
            double w = Cot.Sum(x => x.Rong);
            string ten = tu == 0 ? TenBanVe : TenBanVe + " (TIẾP THEO)";
            var to = new ToBanVe { Ten = ten, KhoGiay = _tc.KhoGiay, TyLe = 1, RongGiay = w + 10, CaoGiay = 2000, GocGiay = new Diem(0, 0) };
            var g = new ToGiay(to, _c);
            foreach (var n in kt.ThongKeCua.Skip(tu).Take(den - tu)) to.Khoi[ThuVienCua.TenKhoi(n.Ma)] = _tv.TaoKhoi(n, kt.CaoMatPhangCat);
            double x0 = 5, yTieuDe = 1990;
            VeTen(g, to, ten, x0 + w / 2, yTieuDe);
            double cao = g.VeBang("", x0, yTieuDe - 8, Cot, hang, true, HHang, VeKyHieu(to, tu, den));
            if (cuoi) g.Chu(GhiChuBang, x0, yTieuDe - 8 - cao - 2, 2.5, CanLe.TraiTren, vaiTro: VaiTroChu.Bang);
            BoCuc.PhamViNoiDung.ThuGon(to);
            return to;
        }

        private static void VeTen(ToGiay g, ToBanVe to, string ten, double x, double y)
        {
            double co = 5.0;
            g.Chu(ten, x, y, co, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe);
            double wt = BoCuc.DoDacChu.ChieuRong(ten, co, true);
            g.Duong("KT-CHU", x - wt / 2, y - 1.2, x + wt / 2, y - 1.2);
            to.ViTriTieuDe = new Diem(x, y + co);
        }

        private Action<int, int, double, double, double, double> VeKyHieu(ToBanVe to, int tu, int den)
        {
            var nhom = _m.KienTruc.ThongKeCua;
            return (r, c, x, y, wo, ho) =>
            {
                if (c != 0 || r == 0 || r > den - tu) return;
                var n = nhom[tu + r - 1];
                // Ký hiệu: chèn block của mã, thu nhỏ vừa ô (chiều dài lớn nhất gồm cánh mở/hộp cuốn).
                double dai = n.Rong * (n.Loai == LoaiCua.CuaTruot ? 2.1 : 1.3), sau = Math.Max(n.Day, 1) + (n.Loai is LoaiCua.CuaDi1Canh or LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem ? CuaDinhVi.LaHaiCanh(n.Loai, n.Rong) ? n.Rong / 2 : n.Rong : 500);
                double k = Math.Min((wo - 6) / dai, (ho - 4) / sau);
                double tx = n.Loai == LoaiCua.CuaTruot ? x + wo / 2 - 0.25 * n.Rong * k : x + wo / 2;
                double ty = y + ho / 2 - (sau / 2 - Math.Max(n.Day, 1) / 2) * k;
                to.Them(new ChenKhoi { Lop = "KT-CUA", TenKhoi = ThuVienCua.TenKhoi(n.Ma), ViTri = new Diem(tx, ty), TyLe = k });
            };
        }

        public ToBanVe Tao()
        {
            var kt = _m.KienTruc;
            var cot = Cot.ToList();
            var hang = Hang(0, SoDong, true);
            const double hHang = HHang;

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
            VeTen(g, to, TenBanVe, x0 + w / 2, yTieuDe);
            g.VeBang("", x0, yTieuDe - 8, cot, hang, true, hHang, VeKyHieu(to, 0, SoDong));
            g.Chu(GhiChuBang, x0, yTieuDe - 8 - cao - 2, 2.5, CanLe.TraiTren, vaiTro: VaiTroChu.Bang);
            var nd = NoiDungKhungTen.TuMoHinh(_m.CongTrinh.ThongTin);
            nd.TenBanVe = TenBanVe; nd.KyHieu = to.KyHieu; nd.Ngay = _tc.Ngay; nd.SoTo = _tc.SoTo; nd.TyLe = "—";
            g.VeKhungTen(nd);
            return to;
        }
    }
}
