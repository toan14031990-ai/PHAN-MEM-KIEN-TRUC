using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.TrichChiTiet;

namespace NhaXuong.UngDung
{
    /// <summary>Tờ chi tiết và ký hiệu trích để vẽ thêm vào bản vẽ đang mở.</summary>
    public sealed class KetQuaTrich
    {
        public BoHoSo Bo { get; init; } = null!;
        public ChuanBanVe Chuan { get; init; } = null!;
        public int So { get; init; }
        /// <summary>Nét ký hiệu trích, toạ độ của hình được khoanh.</summary>
        public List<ThucThe> KyHieu { get; init; } = new();
        /// <summary>Dời từ toạ độ hình sang toạ độ bản vẽ hiện nay.</summary>
        public Diem Doi { get; init; }
        public List<string> CanhBao { get; init; } = new();
        public ToHoSo To => Bo.To[0];
    }

    /// <summary>Trích chi tiết trên bản vẽ đã vẽ sẵn: đổi vùng khoanh trong bản vẽ về toạ độ công trình rồi lập tờ chi tiết.</summary>
    public static class TrichTrenBanVe
    {
        // Trích liên tiếp trên cùng một nhà thì không dựng lại mô hình.
        private static (string PhuongAn, string? Chuan, NguonTrich Nguon)? _ganNhat;

        public static SoTrich SoMoi(KetQuaLapBo kq, TuyChonVe tc) => new()
        {
            PhuongAn = JsonTuyChon.Ghi((kq.MoHinhVe ?? kq.MoHinh)!.CongTrinh), KhoGiay = tc.KhoGiay, Ngay = tc.NgayKy, TepChuan = tc.TepChuanBanVe, TepThuVienCua = tc.TepThuVienCua, SongNgu = tc.SongNgu,
            SoDaDung = (kq.MoHinhVe ?? kq.MoHinh)!.CongTrinh.KienTruc?.TrichChiTiet.Count ?? 0,
        };

        /// <param name="a">Góc thứ nhất của khung, hoặc tâm vòng tròn; toạ độ bản vẽ.</param>
        /// <param name="b">Góc đối diện, hoặc một điểm trên vòng tròn.</param>
        /// <param name="chuCo">Hộp bao các chữ đang có trên bản vẽ (toạ độ bản vẽ) để ký hiệu trích tránh.</param>
        /// <exception cref="InvalidOperationException">Không trích được, kèm lý do để báo người dùng.</exception>
        public static KetQuaTrich Lap(SoTrich so, HinhDaVe h, Diem lech, bool tron, Diem a, Diem b, int soChiTiet, IEnumerable<Hop> chuCo)
        {
            var doi = new Diem(h.DoiX + lech.X, h.DoiY + lech.Y); double k = h.Phong > 0 ? h.Phong : 1; a = (a - doi) * (1 / k); b = (b - doi) * (1 / k);
            var v = (tron ? VungTrich.HinhTron(h.Hinh(), a, (b - a).DoDai) : VungTrich.ChuNhat(h.Hinh(), a, b)) with { TenHinh = h.Ten };
            if (v.Loi() is { } loi) throw new InvalidOperationException(loi);
            var g = Nguon(so);
            using var songNgu = Core.SongNgu.NgonNgu.Dung(so.SongNgu);
            var (bo, xep, cb) = BoTrich.Rieng(g, new[] { v }, so.KhoGiay, so.Ngay, soChiTiet);
            if (bo.To.Count == 0) throw new InvalidOperationException(cb.Count > 0 ? cb[0] : "Không lập được tờ chi tiết ở chỗ này.");
            cb.AddRange(KiemTraHoSo.KiemTra(bo, g.Chuan, xep.VungDung, xep.OKhungTen));
            var nen = new ToBanVe { Ten = h.Ten, TyLe = h.TyLe, HeSoGiay = h.HeSoGiay, GocGiay = new Diem(h.X0 - h.DoiX, h.Y0 - h.DoiY), RongGiay = (h.X1 - h.X0) / h.TyLe, CaoGiay = (h.Y1 - h.Y0) / h.TyLe };
            foreach (var c in chuCo) nen.Them(new ToMau("0", DaGiac.TuHop(new Hop(c.XMin - doi.X, c.YMin - doi.Y, c.XMax - doi.X, c.YMax - doi.Y)), MauToMau.Dac));
            return new KetQuaTrich { Bo = bo, Chuan = g.Chuan, So = soChiTiet, KyHieu = BoTrich.KyHieu(nen, BoTrich.TrenTo(v, k, new Diem(0, 0)), soChiTiet, bo.To[0].KyHieu, g.Chuan), Doi = doi, CanhBao = cb };
        }

        private static NguonTrich Nguon(SoTrich so)
        {
            if (_ganNhat is { } c && c.PhuongAn == so.PhuongAn && c.Chuan == so.TepChuan) return c.Nguon;
            var ct = DocGhiMoHinh.DocChuoi(so.PhuongAn).CongTrinh ?? throw new InvalidOperationException("Dữ liệu công trình trong bản vẽ không đọc được.");
            BlockCua.DienKichThuoc(ct, new DanhSachThongBao());
            var d = DungMoHinh.Dung(ct);
            if (!d.ThanhCong) throw new InvalidOperationException("Dữ liệu công trình trong bản vẽ có lỗi với phiên bản phần mềm này. Vẽ lại bộ bản vẽ rồi trích.");
            // Bản vẽ mang sang máy khác: tệp chuẩn, thư viện cửa riêng không có thì dùng mặc định.
            static bool Co(string? t) => !string.IsNullOrWhiteSpace(t) && File.Exists(t);
            var chuan = Co(so.TepChuan) ? ChuanBanVe.DocTep(so.TepChuan!) : ChuanBanVe.MacDinh();
            var g = new NguonTrich(d.MoHinh!, chuan, Co(so.TepThuVienCua) ? ThuVienCua.DocTep(so.TepThuVienCua!) : null);
            _ganNhat = (so.PhuongAn, so.TepChuan, g);
            return g;
        }
    }
}
