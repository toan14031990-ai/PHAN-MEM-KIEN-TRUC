using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Áp các chỗ sửa tay (kienTruc.suaTay) lên kết quả tự bố trí.</summary>
    public static class ApSuaTay
    {
        /// <summary>Chỗ sửa tay coi là còn khớp khi cửa / cột gốc cách vị trí đã ghi không quá chừng này, mm.</summary>
        public const double DungSai = 60;

        public static List<CotDinhVi> Cot(CongTrinh ct, List<CotDinhVi> cot, DanhSachThongBao tb)
        {
            var ds = ct.KienTruc?.SuaTay?.Cot;
            if (ds == null || ds.Count == 0) return cot;
            var kq = cot.ToList();
            int TimCot(ToaDoKhaiBao p) => kq.FindIndex(c => Math.Abs(c.X - p.X) <= DungSai && Math.Abs(c.Y - p.Y) <= DungSai);
            // Cột nhích ít vẫn thuộc khung cũ; dời hoặc thêm xa hẳn thì mặt phẳng khung lấy tại tim cột mới.
            static CotDinhVi Dat(CotDinhVi c, ToaDoKhaiBao p) => c with { X = p.X, Y = p.Y, XKhung = Math.Abs(p.X - c.X) <= 1500 ? c.XKhung : p.X };
            for (int i = 0; i < ds.Count; i++)
            {
                var s = ds[i]; string o = $"kienTruc.suaTay.cot[{i}]";
                if (s.Goc != null)
                {
                    int k = TimCot(s.Goc);
                    if (k < 0) { tb.CanhBao(o, $"Cột sửa tay tại ({s.Goc.X:0}, {s.Goc.Y:0}) không còn trong mô hình, chỗ sửa này không áp dụng được."); continue; }
                    if (s.Moi == null) kq.RemoveAt(k);
                    else kq[k] = Dat(kq[k], s.Moi);
                }
                else if (s.Moi != null)
                {
                    if (cot.Count == 0 || TimCot(s.Moi) >= 0) continue;
                    kq.Add(Dat(cot.OrderBy(c => Math.Abs(c.X - s.Moi.X) + Math.Abs(c.Y - s.Moi.Y)).First(), s.Moi) with { TaiKheNhiet = false });
                }
            }
            tb.CanhBao("kienTruc.suaTay.cot", $"Có {ds.Count} cột dời / thêm / bớt bằng tay: kiểm tra lại khung kết cấu trước khi dùng bộ bản vẽ kết cấu.");
            return kq;
        }
    }

    public sealed partial class BoTriKienTruc
    {
        /// <summary>Cửa đi 1 cánh và 2 cánh là một: người dùng đổi số cánh sau khi sửa tay thì chỗ sửa vẫn nhận ra cửa.</summary>
        private static bool CungLoai(LoaiCua a, LoaiCua b)
        {
            static LoaiCua Gop(LoaiCua l) => l == LoaiCua.CuaDi2Canh ? LoaiCua.CuaDi1Canh : l;
            return Gop(a) == Gop(b);
        }

        /// <summary>Dời, đổi kích thước, xoá, thêm cửa theo các chỗ sửa tay. Chạy sau khi đã đặt mọi cửa, trước khi đánh mã.</summary>
        private void ApSuaTayCua()
        {
            var ds = _kt.SuaTay?.Cua;
            if (ds == null || ds.Count == 0) return;
            const string nguon = "kienTruc.suaTay.cua";
            var conLai = _kq.Cua.Where(c => c.Loai != LoaiCua.CuaTroi).ToList();
            // Tìm hết cửa gốc trước khi sửa, để cửa vừa dời không bị nhận nhầm là gốc của chỗ sửa sau.
            var viec = new List<(SuaCuaKhaiBao S, CuaDinhVi? C, string O)>();
            for (int i = 0; i < ds.Count; i++)
            {
                var s = ds[i]; string o = $"{nguon}[{i}]";
                CuaDinhVi? c = null;
                if (s.Goc is { } g)
                {
                    c = conLai.Where(x => CungLoai(x.Loai, g.Loai) && x.Tang == g.Tang && Math.Abs(x.Tam.X - g.X) <= ApSuaTay.DungSai && Math.Abs(x.Tam.Y - g.Y) <= ApSuaTay.DungSai
                            && Math.Abs(x.CaoDoBau - g.Bau) <= ApSuaTay.DungSai)
                        .OrderBy(x => Math.Abs(x.Tam.X - g.X) + Math.Abs(x.Tam.Y - g.Y) + Math.Abs(x.Rong - g.Rong)).FirstOrDefault();
                    if (c == null)
                    {
                        _tb.CanhBao(o, $"Cửa sửa tay ở tầng {g.Tang}, toạ độ ({g.X:0}, {g.Y:0}) không còn khớp với mô hình (thông số đã đổi), chỗ sửa này không áp dụng được.");
                        continue;
                    }
                    conLai.Remove(c);
                }
                viec.Add((s, c, o));
            }
            foreach (var (s, c, o) in viec)
            {
                if (c != null) _kq.Cua.Remove(c);
                if (s.Moi is not { } m) { if (c != null) _kq.TamCap.RemoveAll(t => t.Cua == c); continue; }
                var p = new Diem2(m.X, m.Y);
                if (m.Rong <= 0 || m.Cao <= 0) { _tb.Loi(o, "Cửa sửa tay cần bề rộng và chiều cao lớn hơn 0."); if (c != null) _kq.Cua.Add(c); continue; }
                // Ưu tiên đúng tường cũ khi cửa chỉ trượt dọc tường.
                var w = c?.Tuong is { } cu && Math.Abs(cu.KhoangCachPhapTuyen(p)) <= cu.Day / 2 + 50 && cu.ThamSo(p) >= 0 && cu.ThamSo(p) <= cu.ChieuDai ? cu : TimTuong(_ => true, p, m.Tang);
                if (w == null)
                {
                    _tb.CanhBao(o, $"Cửa sửa tay ở tầng {m.Tang}, toạ độ ({m.X:0}, {m.Y:0}) không nằm trên tường nào, chưa đặt được.");
                    if (c != null) _kq.Cua.Add(c);
                    continue;
                }
                var moi = TaoCua(m.Loai, m.Rong, m.Cao, m.Bau, w, DocTuong(w, p), m.Tang, o, false, m.HuongMo, m.BanLe, m.VatLieu ?? c?.VatLieu, w == c?.Tuong ? c!.PhapTuyenTrong : null, m.SoCanh ?? c?.SoCanh, m.ChatLieu ?? c?.ChatLieu);
                moi.GhiLaiVatLieu(); moi.SoO = m.SoO ?? c?.SoO;
                if (c != null)
                {
                    if (c.ChiuLua != "") moi.ChiuLua = c.ChiuLua;
                    if (w == c.Tuong && c.ViTri.Contains("buồng thang")) moi.ViTri = c.ViTri;
                }
                foreach (var tc in _kq.TamCap.Where(t => t.Cua == c))
                {
                    tc.Cua = moi;
                    var d = moi.Tam - c!.Tam; // tam cấp đi theo cửa
                    tc.Bien = tc.Bien.Select(q => q + d).ToList();
                }
                if (c is { MaNguoiDung: true } && Math.Abs(c.Rong - m.Rong) < 1 && Math.Abs(c.Cao - m.Cao) < 1) { moi.Ma = c.Ma; moi.MaNguoiDung = true; }
            }
        }
    }
}
