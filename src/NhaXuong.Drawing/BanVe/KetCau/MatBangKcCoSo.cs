using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Phần chung của các mặt bằng kết cấu: lưới trục + kích thước 3 lớp bốn phía, bảng ghi chú.</summary>
    public abstract class MatBangKcCoSo : MatBangCoSo
    {
        protected override bool CoKhoGon => false;
        protected MatBangKcCoSo(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, c, tc) { }

        protected MoHinhKetCau KC => _m.KetCau;
        protected override int? TangTrich => 1;
        protected override string KyHieuTo() => _tc.KyHieu ?? "";
        protected static string So(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
        protected static string CaoDo(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
        protected virtual Hop HopNoiDung => HopNhaCoVp;
        protected override Hop HopNha => HopNoiDung;
        protected const double DaiKyHieu = 4;
        protected override IEnumerable<double> TrucCatQuaKichThuoc(bool theoX) => (theoX ? TrucNgangCoVp : TrucDocCoVp).Select(t => t.ToaDo);

        protected override double Chan(Phia phia, double s) =>
            _c.KichThuoc.KhoangCachDenNha + 2 * _c.KichThuoc.KhoangCachLop + _c.DauTruc.KhoangCachDenKichThuoc + 2 * _c.DauTruc.BanKinh + 2 + DaiKyHieu + ChoTrucSoLe(phia, s);

        /// <summary>Trục dày (nhà rất dài ở tỷ lệ nhỏ) thì đầu trục xếp so le hai hàng: chừa thêm chỗ cho hàng ngoài.</summary>
        private double ChoTrucSoLe(Phia phia, double s)
        {
            double r = _c.DauTruc.BanKinh;
            var truc = (phia is Phia.Duoi or Phia.Tren ? TrucNgangCoVp : TrucDocCoVp).Select(t => t.ToaDo).OrderBy(x => x).ToList();
            return truc.Zip(truc.Skip(1), (a, b) => b - a).Any(d => d < (2 * r + 0.8) * s) ? 2 * r + 1.5 : 0;
        }

        /// <summary>Toạ độ chi tiết thêm vào lớp kích thước trong cùng (ngoài các trục).</summary>
        protected virtual IEnumerable<double> DiemChiTietX => Array.Empty<double>();
        protected virtual IEnumerable<double> DiemChiTietY => Array.Empty<double>();

        protected void VeLuoiTruc()
        {
            var kt = _c.KichThuoc;
            var hop = HopNha;
            double d0 = kt.KhoangCachDenNha * _s, dl = kt.KhoangCachLop * _s;
            var ngang = TrucNgangCoVp; var doc = TrucDocCoVp;
            var n2 = ngang.Where(t => !t.LaTrucPhu).Select(t => t.ToaDo).ToList();
            var d2 = doc.Where(t => !t.LaTrucPhu).Select(t => t.ToaDo).ToList();
            var ctX = new List<double> { hop.XMin, hop.XMax }.Concat(ngang.Select(t => t.ToaDo)).Concat(DiemChiTietX).ToList();
            var ctY = new List<double> { hop.YMin, hop.YMax }.Concat(doc.Select(t => t.ToaDo)).Concat(DiemChiTietY).ToList();
            ChuoiKichThuoc(Phia.Duoi, ctX, hop.YMin - d0);
            ChuoiKichThuoc(Phia.Duoi, n2, hop.YMin - d0 - dl);
            ChuoiKichThuoc(Phia.Duoi, new List<double> { n2.First(), n2.Last() }, hop.YMin - d0 - 2 * dl);
            ChuoiKichThuoc(Phia.Tren, n2, hop.YMax + d0 + dl);
            ChuoiKichThuoc(Phia.Tren, new List<double> { n2.First(), n2.Last() }, hop.YMax + d0 + 2 * dl);
            ChuoiKichThuoc(Phia.Trai, ctY, hop.XMin - d0);
            ChuoiKichThuoc(Phia.Trai, d2, hop.XMin - d0 - dl);
            ChuoiKichThuoc(Phia.Trai, new List<double> { d2.First(), d2.Last() }, hop.XMin - d0 - 2 * dl);
            ChuoiKichThuoc(Phia.Phai, d2, hop.XMax + d0 + dl);
            ChuoiKichThuoc(Phia.Phai, new List<double> { d2.First(), d2.Last() }, hop.XMax + d0 + 2 * dl);
            double r = _c.DauTruc.BanKinh * _s, gap = _c.DauTruc.KhoangCachDenKichThuoc * _s;
            double tamDuoi = hop.YMin - d0 - 2 * dl - gap - r, tamTren = hop.YMax + d0 + 2 * dl + gap + r;
            double tamTrai = hop.XMin - d0 - 2 * dl - gap - r, tamPhai = hop.XMax + d0 + 2 * dl + gap + r;
            var nd = DatDauTruc(ngang, tamDuoi, -1, true); var nt = DatDauTruc(ngang, tamTren, 1, true);
            var dt = DatDauTruc(doc, tamTrai, -1, false); var dp = DatDauTruc(doc, tamPhai, 1, false);
            for (int i = 0; i < ngang.Count; i++)
            {
                _to.Them(new DuongThang("KT-TRUC", new Diem(ngang[i].ToaDo, nd[i] + r), new Diem(ngang[i].ToaDo, nt[i] - r)));
                VeVongTruc(new Diem(ngang[i].ToaDo, nd[i]), ngang[i].Ten, r);
                VeVongTruc(new Diem(ngang[i].ToaDo, nt[i]), ngang[i].Ten, r, 180);
            }
            for (int i = 0; i < doc.Count; i++)
            {
                _to.Them(new DuongThang("KT-TRUC", new Diem(dt[i] + r, doc[i].ToaDo), new Diem(dp[i] - r, doc[i].ToaDo)));
                VeVongTruc(new Diem(dt[i], doc[i].ToaDo), doc[i].Ten, r, -90);
                VeVongTruc(new Diem(dp[i], doc[i].ToaDo), doc[i].Ten, r, 90);
            }
        }

        protected static List<Diem> ChuNhat(double cx, double cy, double bx, double by) =>
            new() { new(cx - bx / 2, cy - by / 2), new(cx + bx / 2, cy - by / 2), new(cx + bx / 2, cy + by / 2), new(cx - bx / 2, cy + by / 2) };

        /// <summary>Tiết diện cột thật (chữ I hoặc chữ nhật) tại (x, y), h theo phương Y (cột hồi: h theo X).</summary>
        protected void VeTietDienCot(CotKc c, string lop = "KC-COT")
        {
            var td = c.TdChan;   // mặt bằng cắt ngang chân cột
            bool xoay = c.Cot.Loai == Core.CauHinh.LoaiCot.Hoi;
            double h = td.H, b = td.B;
            List<Diem> vien;
            if (td.Dang == DangTietDien.I)
            {
                double tf = Math.Max(td.Tf, 0.25 * _s), tw = Math.Max(td.Tw, 0.25 * _s);
                var cb = new List<(double U, double V)>
                {
                    (-b/2,-h/2), (b/2,-h/2), (b/2,-h/2+tf), (tw/2,-h/2+tf), (tw/2,h/2-tf), (b/2,h/2-tf),
                    (b/2,h/2), (-b/2,h/2), (-b/2,h/2-tf), (-tw/2,h/2-tf), (-tw/2,-h/2+tf), (-b/2,-h/2+tf),
                };
                vien = cb.Select(p => xoay ? new Diem(c.Cot.X + p.V, c.YChan + p.U) : new Diem(c.Cot.X + p.U, c.YChan + p.V)).ToList();
            }
            else vien = ChuNhat(c.Cot.X, c.YChan, xoay ? h : b, xoay ? b : h);
            _to.Them(new ToMau(lop, vien, MauToMau.Dac));
            _to.Them(new DaTuyen(lop, vien, true));
        }

        protected BangChuanBi TaoBang(string tieuDe, double[] rong, bool[] giua, IEnumerable<string[]> hang, bool coTieuDe = true, double? hHang = null)
        {
            var b = new BangChuanBi { TieuDe = tieuDe, CoHangTieuDe = coTieuDe, HHang = hHang };
            for (int i = 0; i < rong.Length; i++) b.Cot.Add(new CotBang(rong[i], giua[i]));
            b.Hang.AddRange(hang);
            b.Cao = new ToGiay(new ToBanVe(), _c).DoCaoBang(b.Cot, b.Hang, hHang ?? (tieuDe == "GHI CHÚ" ? 5.5 : 7));
            return b;
        }

        protected BangChuanBi GhiChu(IEnumerable<string> dong)
        {
            double W = _c.KhungTen.Rong; int i = 0;
            return TaoBang("GHI CHÚ", new[] { 8, W - 8 }, new[] { true, false }, dong.Select(d => new[] { (++i).ToString(), d }), false, 5.5);
        }

        /// <summary>Nhãn tại điểm (mô hình), thử lệch để không đè chữ đã đặt.</summary>
        protected void Nhan(string nd, double x, double y, double co = 2.0, CanLe cl = CanLe.Giua, double goc = 0, string lop = "KC-CHU", string kieu = "NX_CHU")
        {
            Chu? dau = null;
            foreach (var (dx, dy) in new[] { (0.0, 0.0), (0, 3.0), (0, -3.0), (4.0, 0), (-4.0, 0), (0, 6.0), (0, -6.0), (8, 0), (-8, 0) })
            {
                var c = new Chu { Lop = lop, NoiDung = nd, ViTri = new Diem(x + dx * _s, y + dy * _s), ChieuCao = co * _s, CanLe = cl, Goc = goc, KieuChu = kieu };
                dau ??= c;
                if (_daDat.Any(o => o.Cat(DoDacChu.HopBao(c).No(0.3 * _s)))) continue;
                Them(c); return;
            }
            Them(dau!);
        }
    }
}
