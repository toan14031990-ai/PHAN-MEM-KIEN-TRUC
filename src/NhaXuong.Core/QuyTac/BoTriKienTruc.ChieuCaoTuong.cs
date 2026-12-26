using System;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Chiều cao tường theo loại: ô riêng của từng tường, rồi ô chung kienTruc.chieuCaoTuong, rồi tự tính.</summary>
    public sealed partial class BoTriKienTruc
    {
        /// <summary>Chiều cao vách ngăn khi không có sàn phía trên và không nhập số.</summary>
        internal const double CaoVachKhongSan = 3000;

        private ChieuCaoTuongKhaiBao CaoTuong => _kt.ChieuCaoTuong;

        /// <summary>Vách ngăn cao tới đáy sàn tầng trên; phía trên là mái thì lấy <see cref="CaoVachKhongSan"/>.</summary>
        internal static double CaoToiDaySan(CongTrinh ct, int tang, bool trongVanPhong, double daySanVp)
        {
            if (ct.KhoiNha.LaNhieuTang && ct.KhoiNha.NhieuTang is { } nt && !(trongVanPhong && ct.KhoiVanPhong!.LaNgoaiXuong()))
                return tang < nt.SoTang ? nt.CaoTang(tang) - (ct.KetCau?.SanXuong?.DaySan ?? nt.DaySan ?? QuyTacNhieuTang.DaySan) : CaoVachKhongSan;
            if (trongVanPhong && ct.KhoiVanPhong is { } vp && tang <= vp.SoTang) return vp.CaoTang(tang) - daySanVp;
            return CaoVachKhongSan;
        }

        /// <summary>Chiều cao một vách khai báo. 0: tường thu hồi xây theo dốc mái, tính sau khi có mái (<see cref="CaoTuongThuHoi"/>).</summary>
        private double CaoVach(VachNganKhaiBao v, Diem2 giua)
        {
            if (v.Cao is double c) return c;
            switch (v.Loai)
            {
                case LoaiVach.TuongThap: return CaoTuong.TuongThap;
                case LoaiVach.LanCan: return CaoTuong.LanCan;
                case LoaiVach.ThuHoi: return CaoTuong.ThuHoi ?? 0;
            }
            if (CaoTuong.VachNgan is double chung) return chung;
            bool trongVp = _kq.VanPhong is var (x0, y0, x1, y1) && giua.X > x0 && giua.X < x1 && giua.Y > y0 && giua.Y < y1;
            return CaoToiDaySan(_ct, Math.Max(1, v.Tang), trongVp, _q.CauThang.MacDinh.DaySanVanPhong);
        }

        /// <summary>Bậu cửa sổ tự bố trí đặt trên đỉnh phần xây. Tường xây cao (hoặc xây kín tới mái) không còn chỗ phía trên thì đục cửa vào tường, bậu theo mẫu.</summary>
        private double DinhXayChoCuaSo(TuongDinhVi w, double caoCua)
        {
            double tran = _ct.KhoiNha.LaNhieuTang ? DinhCuaToiDa(1, w.Ngang) : _ct.KhoiNha.CaoDoDinhCot - 300;
            return w.CaoXay > 0 && w.CaoXay + caoCua <= tran + 1 ? w.CaoXay : _q.BoTriCuaTuDong.CaoMauTuongXay;
        }

        /// <summary>Tường thu hồi không nhập chiều cao: xây tới mái (đỉnh cắt theo mặt mái). Đặt dưới một sàn thì chỉ cao tới đáy sàn.</summary>
        private void CaoTuongThuHoi()
        {
            foreach (var w in _kq.Tuong.Where(w => w.Kieu == LoaiVach.ThuHoi))
            {
                if (_ct.KhoiNha.LaNhieuTang && w.TangTu < _ct.KhoiNha.NhieuTang!.SoTang)
                {
                    double h = CaoToiDaySan(_ct, w.TangTu, false, 0);
                    if (w.CaoXay > 0 && w.CaoXay <= h) continue;
                    _tb.CanhBao(w.Nguon + ".tang", $"Tường thu hồi {w.Ma} ở tầng {w.TangTu}, phía trên là sàn chứ không phải mái: lấy cao tới đáy sàn {DinhDang.Mm(h)}.");
                    w.CaoXay = h;
                }
                else if (w.CaoXay <= 0)
                {
                    double z0 = _ct.KhoiNha.LaNhieuTang ? _ct.KhoiNha.NhieuTang!.CaoDoSan(w.TangTu) : 0;
                    w.CaoXay = Math.Round(DinhTuong.Dinh(w, double.MaxValue / 1e6, _kq.Mai, _kq.Mai.Zs).Max(p => p.Z) - z0);
                    w.ToiMai = true;
                }
            }
        }

        /// <summary>Cửa phải thấp hơn đỉnh vách đặt cửa (tường bao có tấm phía trên phần xây nên không xét).</summary>
        private void KiemTraCuaVuotTuong()
        {
            foreach (var c in _kq.Cua.Where(c => c.Tuong is { Loai: LoaiTuong.VachNgan } w && w.TangTu == w.TangDen))
                if (c.CaoDoBau + c.Cao > c.Tuong!.CaoXay + 1)
                    _tb.CanhBao(c.Nguon, $"Cửa {c.Ma} ({c.ViTri}): đỉnh cửa {DinhDang.Mm(c.CaoDoBau + c.Cao)} cao hơn vách {c.Tuong.Ma} cao {DinhDang.Mm(c.Tuong.CaoXay)}.");
        }
    }
}
