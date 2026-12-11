using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoGhi
{
    /// <summary>Giao diện chung cho mọi bộ ghi: DXF (hiện tại), AutoCAD API (sau này).</summary>
    public interface IBoGhiBanVe
    {
        void Ghi(ToBanVe to, ChuanBanVe chuan, string duongDan);
    }
}
