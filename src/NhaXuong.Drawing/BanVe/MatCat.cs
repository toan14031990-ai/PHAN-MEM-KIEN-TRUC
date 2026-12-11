using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
namespace NhaXuong.Drawing.BanVe
{
    public sealed class MatCat
    {
        private readonly MoHinhDaDung _m; private readonly ChuanBanVe _c; private readonly TuyChonMatBang _tc;
        public MatCat(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang tc, int i) { _m = m; _c = c; _tc = tc; }
        public ToBanVe Tao() => new MatBangDinhVi(_m, _c, _tc).Tao();
    }
}
