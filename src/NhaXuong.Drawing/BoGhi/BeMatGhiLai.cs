using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoGhi
{
    /// <summary>Một lệnh vẽ đã ghi lại: loại (Duong, Chu, KichThuoc…), lớp, nơi vẽ ("MODEL", "LAYOUT:KT-01", "KHOI:CUA_D1"), nội dung chữ.</summary>
    public sealed record LenhVe(string Loai, string Lop, string Noi, string? NoiDung = null, Diem? Diem = null);

    /// <summary>Mặt vẽ chỉ ghi lại lệnh: dùng để kiểm thử trình phát vẽ và lớp vẽ AutoCAD khi không có AutoCAD (đếm thực thể, layout, block).</summary>
    public sealed class BeMatGhiLai : IBeMatVe
    {
        public List<LenhVe> Lenh { get; } = new();
        public HashSet<string> Khoi { get; } = new();
        public List<string> Layout { get; } = new();
        public HashSet<string> KieuKt { get; } = new();
        public ChuanBanVe? Chuan { get; private set; }
        public bool DaKetThuc { get; private set; }
        private string _noi = "MODEL";
        private string _noiTruocKhoi = "MODEL";

        public void BatDau(ChuanBanVe chuan, double ltScale) { Chuan = chuan; }
        public void TyLeNet(double tyLe) { }
        public string KieuKichThuoc(int tyLe, double? coChu = null) { string t = tyLe == 1 && KieuKt.Count == 0 ? "NX_KT" : $"NX_KT_{tyLe}"; KieuKt.Add(t); return t; }
        public bool CoKhoi(string ten) => Khoi.Contains(ten);
        public void BatDauKhoi(string ten) { Khoi.Add(ten); _noiTruocKhoi = _noi; _noi = "KHOI:" + ten; }
        public void ChenKhoiNgoai(NguonKhoiNgoai nguon) => Lenh.Add(new LenhVe("KhoiNgoai", "0", _noi, nguon.TepDxf));
        public void KetThucKhoi() => _noi = _noiTruocKhoi;
        public void BatDauLayout(string ten, string khoGiay, double rong, double cao) { Layout.Add(ten); _noi = "LAYOUT:" + ten; }
        public void KhungNhin(Diem tamGiay, double rongGiay, double caoGiay, Diem tamModel, double caoModel, string lop) => Lenh.Add(new LenhVe("KhungNhin", lop, _noi, null, tamModel));
        public void VeModel() => _noi = "MODEL";
        public void Duong(string lop, Diem dau, Diem cuoi) => Lenh.Add(new LenhVe("Duong", lop, _noi, null, dau));
        public void DaTuyen(string lop, IReadOnlyList<Diem> dinh, bool kin) => Lenh.Add(new LenhVe("DaTuyen", lop, _noi, null, dinh.FirstOrDefault()));
        public void Tron(string lop, Diem tam, double banKinh) => Lenh.Add(new LenhVe("Tron", lop, _noi, null, tam));
        public void Cung(string lop, Diem tam, double banKinh, double gocDau, double gocCuoi) => Lenh.Add(new LenhVe("Cung", lop, _noi, null, tam));
        public void Chu(string lop, string noiDung, Diem viTri, double chieuCao, double goc, CanLe canLe, string kieuChu) => Lenh.Add(new LenhVe("Chu", lop, _noi, noiDung, viTri));
        public void KichThuoc(string lop, Diem diem1, Diem diem2, Diem diemDuong, double goc, string? noiDung, Diem? viTriChu, string kieuKichThuoc) => Lenh.Add(new LenhVe("KichThuoc", lop, _noi, noiDung, diem1));
        public void To(string lop, IReadOnlyList<Diem> bien, MauToMau mau, double tyLeMau) => Lenh.Add(new LenhVe("To", lop, _noi, mau.ToString(), bien.FirstOrDefault()));
        public void ToMauRieng(string lop, IReadOnlyList<Diem> bien, (byte R, byte G, byte B) mau) => Lenh.Add(new LenhVe("To", lop, _noi, $"#{mau.R:X2}{mau.G:X2}{mau.B:X2}", bien.FirstOrDefault()));
        public void Chen(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY) => Lenh.Add(new LenhVe("Chen", lop, _noi, tenKhoi, viTri));
        public void DinhNghiaThuocTinh(Chu dn) => Lenh.Add(new LenhVe("ThuocTinh", dn.Lop, _noi, dn.TenThuocTinh, dn.ViTri));
        public void ChenThuocTinh(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY, Chu chu)
        {
            Chen(lop, tenKhoi, viTri, goc, tyLeX, tyLeY);
            Chu(chu.Lop, chu.NoiDung, chu.ViTri, chu.ChieuCao, chu.Goc, chu.CanLe, chu.KieuChu);
        }
        public void KetThuc() => DaKetThuc = true;

        public int Dem(string loai, string? noiBatDau = null) => Lenh.Count(l => l.Loai == loai && (noiBatDau == null || l.Noi.StartsWith(noiBatDau)));
    }
}
