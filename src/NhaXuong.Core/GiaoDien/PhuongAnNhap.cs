using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.GiaoDien
{
    /// <summary>Kết quả áp ô mô tả / mẫu vào phương án, để hộp thoại hiện cho người dùng soát.</summary>
    public sealed class KetQuaNapNhanh
    {
        public List<MucDaHieu> DaHieu { get; } = new();
        public List<string> ChuaHieu { get; } = new();
        /// <summary>Các ô (khoá ThongSoNhanh) đã lấy mặc định vì chưa nhập.</summary>
        public List<string> OMacDinh { get; } = new();
        public DanhSachThongBao ThongBao { get; } = new();
        /// <summary>Bảng các ô nhập nhanh cuối cùng (nhãn, giá trị) – hiện trong hộp kết quả.</summary>
        public List<(string Nhan, string GiaTri, string Nguon)> CacO { get; } = new();

        public string InRa()
        {
            var sb = new System.Text.StringBuilder();
            if (DaHieu.Count > 0)
            {
                sb.AppendLine("ĐÃ HIỂU:");
                foreach (var m in DaHieu) sb.AppendLine($"  {m.Khoa,-22} ← \"{m.DoanVan}\"");
            }
            if (ChuaHieu.Count > 0) sb.AppendLine("CHƯA HIỂU (kiểm tra lại): " + string.Join(" | ", ChuaHieu));
            sb.AppendLine("CÁC Ô:");
            foreach (var (n, g, ng) in CacO) sb.AppendLine($"  {n,-30} {g,-18} ({ng})");
            foreach (var t in ThongBao) sb.AppendLine(t.ToString());
            return sb.ToString();
        }
    }

    /// <summary>
    /// Mô hình dữ liệu của hộp thoại NHAXUONG (không phụ thuộc WinForms / AutoCAD): phương án đang soạn là một
    /// <see cref="CongTrinh"/> – đúng tệp mô hình .json của dòng lệnh, nên lưu / mở phương án là lưu / mở tệp mô hình.
    /// Nạp mẫu và ô mô tả dùng chung bộ dựng của mốc 12; kiểm tra dùng chung <see cref="DungMoHinh"/>.
    /// </summary>
    public sealed partial class PhuongAnNhap
    {
        public CongTrinh CongTrinh { get; private set; }
        public string? DuongDanTep { get; private set; }
        /// <summary>Có thay đổi chưa lưu.</summary>
        public bool DaSua { get; private set; }
        public NhanTruong Nhan { get; }
        public ThuVienMau ThuVien { get; set; }
        /// <summary>Mẫu đã chọn gần nhất (mô tả ghi đè lên mẫu này nếu người dùng chọn "bắt đầu từ mẫu").</summary>
        public MauXuong? MauDangChon { get; private set; }

        public event Action? DaThayDoi;

        /// <summary>Việc phải làm ngay sau khi một ô đổi, trước khi báo hộp thoại (trang gọn chép số tường bao ra các mặt khai riêng).</summary>
        public Action? TruocKhiBao { get; set; }

        public PhuongAnNhap(NhanTruong? nhan = null, ThuVienMau? thuVien = null)
        {
            Nhan = nhan ?? NhanTruong.MacDinh();
            ThuVien = thuVien ?? ThuVienMau.MacDinh();
            var mau = ThuVien.Mau.FirstOrDefault();
            CongTrinh = mau != null ? DungTuThongSo.Dung(mau.ThongSo).CongTrinh : new CongTrinh();
            MauDangChon = mau;
            _tenTheoKichThuoc = DungTuThongSo.TenMacDinh(CongTrinh);
            XoaLichSu();
        }

        public NutTruong Goc() => NutTruong.Goc(CongTrinh, Nhan);

        /// <summary>Báo hộp thoại một ô đã được sửa (đánh dấu chưa lưu, cập nhật xem trước).</summary>
        public void DanhDauDaSua() { TruocKhiBao?.Invoke(); CapNhatTen(CongTrinh); DaSua = true; GhiLichSu(); DaThayDoi?.Invoke(); }

        /// <summary>Tên mặc định ứng với kích thước nhà trước lần sửa đang xét.</summary>
        private string _tenTheoKichThuoc;

        /// <summary>Tên còn đúng là tên mặc định của kích thước cũ thì đổi theo kích thước mới; tên người dùng tự gõ giữ nguyên.</summary>
        private void CapNhatTen(CongTrinh ct)
        {
            string moi = DungTuThongSo.TenMacDinh(ct);
            if (moi != _tenTheoKichThuoc && ct.ThongTin.Ten == _tenTheoKichThuoc) ct.ThongTin.Ten = moi;
            _tenTheoKichThuoc = moi;
        }

        private void Thay(CongTrinh ct, bool daSua)
        {
            _loaiNhaKia = null;
            CongTrinh = ct;
            _tenTheoKichThuoc = DungTuThongSo.TenMacDinh(ct);
            DaSua = daSua;
            if (daSua) GhiLichSu(); else XoaLichSu();
            DaThayDoi?.Invoke();
        }

        /// <summary>Phương án của loại nhà còn lại, giữ để bấm đổi qua đổi lại không mất số đã nhập.</summary>
        private CongTrinh? _loaiNhaKia;

        /// <summary>Đổi giữa nhà xưởng và nhà văn phòng đứng riêng. Lần đầu thì dựng phương án mới, giữ địa điểm, vùng gió và kích thước hợp với loại nhà mới; đổi lại thì về đúng phương án trước.</summary>
        public void DoiLoaiNha(bool vanPhong)
        {
            var cu = CongTrinh;
            if (cu.LaNhaVanPhong == vanPhong) return;
            var moi = _loaiNhaKia;
            if (moi == null)
            {
                double dai = KichThuocCoBan.Doc(cu.KhoiNha, KichThuocCoBan.Dai) ?? 0, rong = KichThuocCoBan.Doc(cu.KhoiNha, KichThuocCoBan.Rong) ?? 0;
                var dd = cu.ThongTin.DiaDiem;
                moi = DungTuThongSo.Dung(new ThongSoNhanh
                {
                    NhaVanPhong = vanPhong ? true : null, Ten = cu.ThongTin.Ten == DungTuThongSo.TenMacDinh(cu) || string.IsNullOrWhiteSpace(cu.ThongTin.Ten) ? null : cu.ThongTin.Ten,
                    DiaDiem = dd?.Ten, VungGio = dd?.VungGio, DangDiaHinh = dd?.DangDiaHinh,
                    LoaiKhung = vanPhong ? null : cu.KhoiNha.LoaiKhung,
                    BeRong = !vanPhong || rong is >= 9500 and <= 30000 ? rong : null, ChieuDai = !vanPhong || dai is >= 18000 and <= 100000 ? dai : null,
                }).CongTrinh;
                moi.ThongTin.ChuDauTu = cu.ThongTin.ChuDauTu; moi.ThongTin.MaHoSo = cu.ThongTin.MaHoSo;
            }
            Thay(moi, true);
            MauDangChon = null;
            _loaiNhaKia = cu;
        }

        /// <summary>Nhận mô hình đã sửa từ bên ngoài (nhập bản vẽ CAD sửa tay); vẫn là phương án và tệp đang mở, chưa lưu.</summary>
        public void NhanMoHinh(CongTrinh ct) { CapNhatTen(ct); Thay(ct, true); }

        public void TaoMoi()
        {
            Thay(new CongTrinh(), false);
            DuongDanTep = null;
            MauDangChon = null;
        }

        /// <summary>Mở tệp phương án (.json). Lỗi đọc thì giữ phương án cũ và trả về thông báo.</summary>
        public DanhSachThongBao Mo(string duongDan)
        {
            var kq = DocGhiMoHinh.DocTep(duongDan);
            if (kq.CongTrinh != null)
            {
                Thay(kq.CongTrinh, false);
                DuongDanTep = duongDan;
                MauDangChon = null;
            }
            return kq.ThongBao;
        }

        public void Luu(string duongDan)
        {
            CongTrinh.SchemaVersion = PhienBanSchema.HienTai;
            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
            DocGhiMoHinh.GhiTep(CongTrinh, duongDan);
            DuongDanTep = duongDan;
            DaSua = false; _daLuu = Json();
            DaThayDoi?.Invoke();
        }

        public string Json() => JsonTuyChon.Ghi(CongTrinh);

        /// <summary>Nạp một mẫu của thư viện: thay toàn bộ phương án bằng mô hình dựng từ các ô của mẫu.</summary>
        public KetQuaNapNhanh NapMau(string ma)
        {
            var mau = ThuVien.Tim(ma) ?? throw new ArgumentException($"Không có mẫu '{ma}'.");
            var d = DungTuThongSo.Dung(mau.ThongSo);
            MauDangChon = mau;
            Thay(d.CongTrinh, true);
            var kq = new KetQuaNapNhanh();
            kq.OMacDinh.AddRange(d.OMacDinh);
            kq.ThongBao.AddRange(d.ThongBao);
            DienCacO(kq, d.ThongSo, mau.ThongSo, null, d.OMacDinh);
            return kq;
        }

        /// <summary>Đọc ô mô tả bằng chữ và dựng lại phương án. <paramref name="tuMau"/>: bắt đầu từ mẫu (mô tả chỉ ghi đè ô được nhắc tới).</summary>
        public KetQuaNapNhanh ApMoTa(string moTa, string? tuMau = null)
        {
            var doc = DocMoTa.Doc(moTa ?? "");
            MauXuong? mau = null;
            if (!string.IsNullOrWhiteSpace(tuMau)) mau = ThuVien.Tim(tuMau!) ?? throw new ArgumentException($"Không có mẫu '{tuMau}'.");
            var ts = mau != null ? mau.ThongSo.GhepVoi(doc.ThongSo) : doc.ThongSo;
            var d = DungTuThongSo.Dung(ts);
            var kq = new KetQuaNapNhanh();
            kq.DaHieu.AddRange(doc.DaHieu);
            kq.ChuaHieu.AddRange(doc.ChuaHieu);
            kq.ThongBao.AddRange(doc.ThongBao);
            kq.ThongBao.AddRange(d.ThongBao);
            kq.OMacDinh.AddRange(d.OMacDinh);
            DienCacO(kq, d.ThongSo, mau?.ThongSo, doc.ThongSo, d.OMacDinh);
            MauDangChon = mau;
            Thay(d.CongTrinh, true);
            return kq;
        }

        private static void DienCacO(KetQuaNapNhanh kq, ThongSoNhanh cuoi, ThongSoNhanh? mau, ThongSoNhanh? moTa, IEnumerable<string> macDinh)
        {
            var md = new HashSet<string>(macDinh);
            var oMoTa = new HashSet<string>(moTa?.DanhSachO().Where(o => o.GiaTri != null).Select(o => o.Khoa) ?? Enumerable.Empty<string>());
            var oMau = new HashSet<string>(mau?.DanhSachO().Where(o => o.GiaTri != null).Select(o => o.Khoa) ?? Enumerable.Empty<string>());
            foreach (var (khoa, nhan, gt) in cuoi.DanhSachO())
            {
                string nguon = oMoTa.Contains(khoa) ? "mô tả" : md.Contains(khoa) ? "mặc định" : oMau.Contains(khoa) ? "mẫu" : "tự tính";
                kq.CacO.Add((nhan, gt ?? "—", gt == null ? "trống" : nguon));
            }
        }

        /// <summary>Dựng thử mô hình trung tâm từ phương án (cùng bộ dựng với lệnh ve / xuat).</summary>
        public KetQuaDung KiemTra(QuyTacThietKe? qt = null, QuyTacKienTruc? qkt = null, QuyTacKetCau? qkc = null)
        {
            try { return DungMoHinh.Dung(CongTrinh, qt, qkt, qkc); }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or NullReferenceException or IndexOutOfRangeException)
            {
                var tb = new DanhSachThongBao();
                tb.Loi("", "Không dựng được mô hình: " + ex.Message);
                return new KetQuaDung { ThongBao = tb };
            }
        }

        /// <summary>Một dòng tóm tắt mô hình đã dựng, ví dụ "2 nhịp 24 m × 96 m · 13 trục ngang · 51 cột · 59 cửa".</summary>
        public static string TomTat(MoHinhDaDung m)
        {
            var kn = m.CongTrinh.KhoiNha;
            // Nhập theo phủ bì tường thì tóm tắt cũng ghi kích thước phủ bì, nhịp danh nghĩa.
            double lui = QuyTac.ChiaBuoc.LuiTrucBien(kn);
            var dn = kn.Nhip.ToList();
            if (dn.Count > 0) { dn[0] += lui; dn[dn.Count - 1] += lui; }
            string nhip = dn.Count == 0 ? "?" : dn.Distinct().Count() == 1 ? $"{dn.Count} nhịp {DinhDang.Met(dn[0])}" : string.Join(" + ", dn.Select(DinhDang.Met));
            double dai = m.BuocCot.Sum() + 2 * lui;
            var ct = m.CongTrinh.CauTruc.Count > 0 ? $" · cầu trục {string.Join(", ", m.CongTrinh.CauTruc.Select(c => c.SucNang + " T").Distinct())}" : "";
            var vp = m.CongTrinh.KhoiVanPhong != null ? $" · văn phòng {m.CongTrinh.KhoiVanPhong.SoTang} tầng" : "";
            if (m.CongTrinh.LaNhaVanPhong) vp = $" · nhà văn phòng {m.KienTruc.SoTangXuong} tầng";
            return $"RỘNG {DinhDang.Met(dn.Sum())} × DÀI {DinhDang.Met(dai)} ({nhip}){ct}{vp} · {m.LuoiTruc.TrucNgang.Count} trục ngang, {m.LuoiTruc.TrucDoc.Count} trục dọc · {m.Cot.Count} cột · {m.KienTruc.Cua.Count} cửa";
        }
    }
}
