using System.Collections.Generic;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.SketchUp;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Mô hình công trình dùng để trích chi tiết. Mô hình 3D chỉ dựng một lần, ở lần trích đầu tiên.</summary>
    public sealed class NguonTrich
    {
        private readonly Dictionary<int, double> _z = new();
        private CanhSketchUp? _canh, _canhSan;
        private LienKet3D? _lienKet;
        private MoHinh3D? _m3;

        public NguonTrich(MoHinhDaDung m, ChuanBanVe chuan, ThuVienCua? tv = null)
        {
            MoHinh = m; Chuan = chuan; ThuVien = (tv ?? ThuVienCua.MacDinh()).VoiBlockCua(m);
        }

        public MoHinhDaDung MoHinh { get; }
        public ChuanBanVe Chuan { get; }
        internal ThuVienCua ThuVien { get; }
        internal CanhSketchUp Canh => _canh ??= DungCanh.Dung(MoHinh, Chuan, null, false);
        /// <summary>Cảnh có thêm sân đường, cây, hàng rào, nhà bảo vệ: cho vùng khoanh trên mặt bằng tổng thể.</summary>
        internal CanhSketchUp CanhCoSan => _canhSan ??= DungCanh.Dung(MoHinh, Chuan, null, true);
        internal LienKet3D LienKet => _lienKet ??= new LienKet3D(MoHinh);

        /// <summary>Cao độ mặt sàn tầng; 0 nếu không có tầng này.</summary>
        internal double ZTang(int tang)
        {
            if (tang <= 1) return 0;
            if (!_z.TryGetValue(tang, out var z)) _z[tang] = z = (_m3 ??= DungMoHinh3D.Dung(MoHinh)).TimCaoDo("T" + tang)?.Z ?? 0;
            return z;
        }
    }
}
