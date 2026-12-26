using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoGhi
{
    /// <summary>
    /// Đi qua tờ bản vẽ trung gian hoặc bộ hồ sơ và phát lệnh vẽ tới một <see cref="IBeMatVe"/>. Cách sắp xếp giống
    /// <see cref="BoGhiDxf"/> / <see cref="BoGhiHoSoDxf"/>: hình ở model space đúng kích thước thật, mỗi hình một vùng nối tiếp
    /// theo trục X; mỗi tờ hồ sơ một layout khổ giấy thật, khung tên ở paper space, viewport đúng tỷ lệ nhìn vào hình.
    /// Bộ ghi DXF, lớp vẽ AutoCAD và khung xem trước dùng chung trình này nên cùng một mô hình ra cùng một bộ bản vẽ.
    /// </summary>
    public sealed class TrinhPhatVe
    {
        public const string LopKhungNhin = BoGhiHoSoDxf.LopKhungNhin;
        private readonly IBeMatVe _b;

        /// <summary>Khoảng hở giữa các hình đặt trong model space (mm thật).</summary>
        public double KhoangCachModel { get; set; } = 20000;
        /// <summary>Điểm gốc đặt hình đầu tiên trong model space (vẽ vào bản vẽ đang mở thì đặt ở điểm người dùng chọn).</summary>
        public Diem GocModel { get; set; }

        /// <summary>Gọi sau khi phát xong nét của một hình trong bộ hồ sơ, kèm đoạn dời từ toạ độ hình sang model space.</summary>
        public System.Action<ToBanVe, Diem>? DaPhatHinh { get; set; }

        public TrinhPhatVe(IBeMatVe beMat) { _b = beMat; }

        /// <summary>Phát một tờ đơn (như lệnh <c>ve</c>): khởi tạo theo chuẩn, block, thực thể tại model space.</summary>
        public void PhatTo(ToBanVe to, ChuanBanVe chuan, bool khoiTao = true)
        {
            if (khoiTao) _b.BatDau(chuan, to.TyLe);
            PhatKhoi(to);
            var dim = _b.KieuKichThuoc(to.TyLe, to.CoChuKichThuoc);
            foreach (var t in to.ThucThe) PhatThucThe(t, dim, GocModel);
            if (khoiTao) _b.KetThuc();
        }

        /// <summary>Phát cả bộ hồ sơ vào một bản vẽ: hình ở model space, mỗi tờ một layout. Trả về số layout đã tạo.</summary>
        /// <param name="taoLayout">false: chỉ đặt hình vào model space (không layout, không khung tên).</param>
        public int PhatHoSo(BoHoSo bo, ChuanBanVe chuan, bool khoiTao = true, IEnumerable<ToHoSo>? chiCacTo = null, bool taoLayout = true)
        {
            _taoLayout = taoLayout;
            if (khoiTao) _b.BatDau(chuan, 1);
            double x = GocModel.X;
            var daDat = new Dictionary<ToBanVe, Diem>();
            int n = 0;
            foreach (var t in chiCacTo ?? bo.To) { PhatToHoSo(t, daDat, ref x); n++; }
            if (khoiTao) _b.KetThuc();
            return n;
        }

        private bool _taoLayout = true;

        /// <summary>Chiều cao lớn nhất (mm thật) của các hình đặt trong model space của một bộ – để đặt bộ sau xuống dưới bộ trước.</summary>
        public static double CaoModel(BoHoSo bo) =>
            bo.To.SelectMany(t => t.KhungNhin).Select(k => k.Nguon.CaoGiay * k.Nguon.TyLe).DefaultIfEmpty(0).Max();

        public static string TenLayout(ToHoSo t) => t.KyHieu == "" ? "BIA" : t.KyHieu;
        /// <summary>Tên layout bìa (gộp nhiều bộ vào một bản vẽ: BIA-KT, BIA-KC để không trùng).</summary>
        public string TenBia { get; set; } = "BIA";

        private void PhatToHoSo(ToHoSo t, Dictionary<ToBanVe, Diem> daDat, ref double x)
        {
            foreach (var kn in t.KhungNhin)
            {
                if (daDat.ContainsKey(kn.Nguon)) continue;
                var n = kn.Nguon;
                var dich = new Diem(x - n.GocGiay.X, GocModel.Y - n.GocGiay.Y);
                daDat[n] = dich;
                PhatKhoi(n);
                var dim = _b.KieuKichThuoc(n.TyLe, n.CoChuKichThuoc);
                foreach (var e in n.ThucThe) PhatThucThe(e, dim, dich);
                DaPhatHinh?.Invoke(n, dich);
                x += n.RongGiay * n.TyLe + KhoangCachModel;
            }

            if (!_taoLayout) return;
            string ten = t.KyHieu == "" ? TenBia : t.KyHieu;
            PhatKhoi(t.Giay);
            var dimGiay = _b.KieuKichThuoc(1, t.Giay.CoChuKichThuoc);
            _b.BatDauLayout(ten, t.Giay.KhoGiay, t.Giay.RongGiay, t.Giay.CaoGiay);
            foreach (var e in t.Giay.ThucThe) PhatThucThe(e, dimGiay, new Diem(0, 0));
            foreach (var kn in t.KhungNhin)
            {
                var dich = daDat[kn.Nguon];
                var vm = kn.VungMoHinh;
                _b.KhungNhin(new Diem(kn.ViTri.Tam.X, kn.ViTri.Tam.Y), kn.ViTri.Rong, kn.ViTri.Cao,
                    new Diem(vm.Tam.X + dich.X, vm.Tam.Y + dich.Y), vm.Cao, LopKhungNhin);
            }
            _b.VeModel();
        }

        /// <summary>Khai báo tỷ lệ nét và các block của tờ, gọi trước khi phát thực thể của tờ đó.</summary>
        private void PhatKhoi(ToBanVe to)
        {
            _b.TyLeNet(to.TyLe);
            var dim = _b.KieuKichThuoc(to.TyLe, to.CoChuKichThuoc);
            foreach (var kv in to.Khoi)
            {
                if (_b.CoKhoi(kv.Key)) continue;
                _b.BatDauKhoi(kv.Key);
                if (kv.Value.NguonNgoai is NguonKhoiNgoai ng) _b.ChenKhoiNgoai(ng);
                else foreach (var t in kv.Value.ThucThe) PhatThucThe(t, dim, new Diem(0, 0));
                if (kv.Value.DinhNghiaThuocTinh is Chu dn) _b.DinhNghiaThuocTinh(dn);
                _b.KetThucKhoi();
            }
        }

        /// <summary>Phát một thực thể, dời <paramref name="o"/>. Trong block, thực thể lớp "0" lấy theo lớp của block chèn (quy ước AutoCAD).</summary>
        public void PhatThucThe(ThucThe t, string dim, Diem o)
        {
            string lop = t.Lop;
            Diem V(Diem d) => new(d.X + o.X, d.Y + o.Y);
            switch (t)
            {
                case DuongThang d: _b.Duong(lop, V(d.Dau), V(d.Cuoi)); break;
                case DaTuyen p: _b.DaTuyen(lop, p.Dinh.Select(V).ToList(), p.Kin); break;
                case DuongTron c: _b.Tron(lop, V(c.Tam), c.BanKinh); break;
                case CungTron a: _b.Cung(lop, V(a.Tam), a.BanKinh, a.GocDau, a.GocCuoi); break;
                case Chu { TenThuocTinh: not null }: break; // đã ghi cùng block
                case Chu c: _b.Chu(lop, c.NoiDung, V(c.ViTri), c.ChieuCao, c.Goc, c.CanLe, c.KieuChu); break;
                case KichThuocThang k:
                    _b.KichThuoc(lop, V(k.Diem1), V(k.Diem2), V(k.DiemDuongKichThuoc), k.Goc, k.NoiDungChu?.Replace("×", "x"),
                        k.ViTriChu is Diem vt ? V(vt) : (Diem?)null, dim);
                    break;
                case ToMau { MauRieng: { } mr } h: _b.ToMauRieng(lop, h.Bien.Select(V).ToList(), mr); break;
                case ToMau h: _b.To(lop, h.Bien.Select(V).ToList(), h.Mau, h.TyLeMau); break;
                case ChenKhoi { ThuocTinh: Chu tt } ck:
                    _b.ChenThuocTinh(lop, ck.TenKhoi, V(ck.ViTri), ck.Goc, ck.TyLe * (ck.LatX ? -1 : 1), ck.TyLe * (ck.LatY ? -1 : 1),
                        new Chu { Lop = tt.Lop, NoiDung = tt.NoiDung, ViTri = V(tt.ViTri), ChieuCao = tt.ChieuCao, Goc = tt.Goc, CanLe = tt.CanLe, KieuChu = tt.KieuChu, TenThuocTinh = tt.TenThuocTinh });
                    break;
                case ChenKhoi ck:
                    _b.Chen(lop, ck.TenKhoi, V(ck.ViTri), ck.Goc, ck.TyLe * (ck.LatX ? -1 : 1), ck.TyLe * (ck.LatY ? -1 : 1));
                    break;
            }
        }
    }
}
