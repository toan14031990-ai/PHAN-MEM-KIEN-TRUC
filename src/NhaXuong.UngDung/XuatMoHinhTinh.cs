using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Ifc;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.HoSo;

namespace NhaXuong.UngDung
{
    public sealed class KetQuaXuatMoHinh
    {
        public List<string> Tep { get; } = new();
        public List<string> CanhBao { get; } = new();
        /// <summary>Mọi cấu kiện đạt khi thiết kế tiết diện.</summary>
        public bool Dat { get; set; }
    }

    /// <summary>
    /// Xuất phương án sang ETABS (.e2k) và Revit (.json cho add-in, .ifc cho máy không có add-in). Cả hai lấy tiết diện đã tính của
    /// <see cref="ThietKeTongHop"/>, cùng nguồn với bản vẽ kết cấu và thuyết minh nên các đầu ra khớp nhau.
    /// </summary>
    public static class XuatMoHinhTinh
    {
        /// <summary>Lần tính gần nhất: bấm ETABS rồi Revit trên cùng phương án thì không phải tính hai lần.</summary>
        private static (string PhuongAn, string Ngay, KetQuaThietKeTongHop KetQua)? _ganNhat;

        public static KetQuaXuatMoHinh Etabs(CongTrinh ct, string tepE2k, string ngay, Action<string>? log = null)
        {
            var tk = ThietKe(ct, ngay, log);
            var kq = MoKetQua(tk);
            var m = tk.MoHinhTinh.KhongGian;
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(tepE2k))!);
            GhiE2k.Ghi(m, tepE2k, ngay);
            kq.Tep.Add(tepE2k);
            // Mỗi thanh trùng một dòng giống hệt nhau, có nhà hơn 40 dòng: gộp lại để thông báo đọc được.
            kq.CanhBao.AddRange(m.CanhBao.GroupBy(c => c).Select(g => g.Count() > 1 ? $"{g.Key} (lặp {g.Count()} lần)" : g.Key));
            var kt = KiemTraE2k.Doc(tepE2k, m);
            if (!kt.Dat) kq.CanhBao.Add($"Tự kiểm tra tệp .e2k thấy {kt.Loi.Count} lỗi, vd: {kt.Loi[0]}");
            return kq;
        }

        /// <summary>Các tệp nút Xuất Revit sẽ ghi, để hỏi trước khi ghi đè.</summary>
        public static string[] TenTepRevit(string goc) => new[] { goc + ".json", goc + ".ifc" };

        /// <param name="goc">Đường dẫn gốc, không đuôi.</param>
        public static KetQuaXuatMoHinh Revit(CongTrinh ct, string goc, string ngay, Action<string>? log = null)
        {
            var tk = ThietKe(ct, ngay, log);
            var kq = MoKetQua(tk);
            var ct2 = DocGhiMoHinh.DocChuoi(tk.JsonDaThietKe).CongTrinh ?? throw new InvalidDataException("không đọc lại được mô hình đã thiết kế.");
            BlockCua.DienKichThuoc(ct2, new DanhSachThongBao()); // số cánh đo từ block không đi qua JSON
            var dung = DungMoHinh.Dung(ct2);
            if (!dung.ThanhCong) throw new InvalidDataException("không dựng lại được mô hình đã thiết kế.");
            var m3 = DungMoHinh3D.Dung(dung.MoHinh!);
            var tep = TenTepRevit(goc);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(goc))!);
            File.WriteAllText(tep[0], tk.JsonDaThietKe, new UTF8Encoding(false));
            File.WriteAllText(tep[1], GhiIfc.Ghi(m3, Path.GetFileName(tep[1]), new TuyChonIfc { ThoiGian = DateTime.Now }).NoiDung, new UTF8Encoding(false));
            kq.Tep.AddRange(tep);
            kq.CanhBao.AddRange(m3.ChuaXuat.Select(c => "Tệp IFC chưa có: " + c));
            return kq;
        }

        private static KetQuaXuatMoHinh MoKetQua(KetQuaThietKeTongHop tk)
        {
            var kq = new KetQuaXuatMoHinh { Dat = tk.Dat };
            kq.CanhBao.AddRange(tk.KhongDat.Select(d => "Không đạt: " + d));
            kq.CanhBao.AddRange(tk.DieuChinh);
            kq.CanhBao.AddRange(tk.CanhBaoKheHo);
            return kq;
        }

        private static KetQuaThietKeTongHop ThietKe(CongTrinh ct, string ngay, Action<string>? log)
        {
            string khoa = JsonTuyChon.Ghi(ct);
            if (_ganNhat is { } g && g.PhuongAn == khoa && g.Ngay == ngay) return g.KetQua;
            string tam = Path.Combine(Path.GetTempPath(), "nhaxuong_mh_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                DocGhiMoHinh.GhiTep(ct, tam);
                var tk = ThietKeTongHop.Chay(tam, ngay, "THUYET-MINH.pdf", log);
                _ganNhat = (khoa, ngay, tk);
                return tk;
            }
            finally { try { File.Delete(tam); } catch (IOException) { } }
        }
    }
}
