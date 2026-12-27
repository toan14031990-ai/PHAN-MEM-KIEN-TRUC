using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    /// <summary>Kéo cửa, buồng thang trên mặt bằng ở khung xem trước.</summary>
    public sealed partial class HopThoaiNhaXuong
    {
        private readonly Button _nutTraCua = new NutBo("Trả về chỗ cũ") { Visible = false };

        private bool _coDoiCho;

        private Button DungNutTraCua()
        {
            _tip.SetToolTip(_nutTraCua, "Bỏ mọi chỗ kéo cửa, buồng thang, thang lên mái, khu vệ sinh, mặt cắt A-A, B-B trên khung xem, phần mềm bố trí lại như lúc đầu. Mặt cắt đã thêm vẫn giữ.");
            _nutTraCua.Click += (_, _) =>
            {
                if (PhuongAn.CongTrinh.KienTruc is not { } kt) return;
                kt.DoiCuaCuon.Clear(); kt.DoiCuaDi.Clear(); kt.DoiBuongThang.Clear(); kt.DoiThangMai = null; kt.VeSinhTheoNguoi.Doi.Clear();
                foreach (var w in kt.VeSinhTheoNguoi.Them) w.Cho = null;
                kt.MatCat.RemoveAll(d => !DoiCuaXuong.LaMatCatThem(d.Ten));
                PhuongAn.DanhDauDaSua(); _hen.Stop();
                KiemTraVaXemTruoc();
                _xem.BaoNoi("Đã trả cửa, buồng thang, thang lên mái, khu vệ sinh, mặt cắt A-A, B-B về chỗ phần mềm bố trí lúc đầu.", KieuDang.Tot);
            };
            return _nutTraCua;
        }

        /// <summary>Báo cho khung xem các cửa, buồng thang kéo được trên mặt bằng vừa vẽ.</summary>
        private void GanKeoCua(string hinh)
        {
            var m = KetQuaKiemTra!.MoHinh!;
            _coDoiCho = PhuongAn.CongTrinh.KienTruc is { } k && (k.DoiCuaCuon.Count + k.DoiCuaDi.Count + k.DoiBuongThang.Count + k.VeSinhTheoNguoi.Doi.Count > 0 || k.MatCat.Any(d => !DoiCuaXuong.LaMatCatThem(d.Ten)));
            _coDoiCho |= PhuongAn.CongTrinh.KienTruc?.VeSinhTheoNguoi.Them.Any(w => w.Cho != null) == true;
            _coDoiCho |= PhuongAn.CongTrinh.KienTruc?.DoiThangMai != null;
            _nutTraCua.Visible = _coDoiCho;
            int tang = XemTruoc.TangMatBang(m, hinh);
            var vat = tang > 0 ? DoiCuaXuong.CacVat(m, tang) : new List<VatKeo>();
            int tangVp = XemTruoc.TangVanPhong(hinh);
            // Cửa phòng, WC, buồng thang, cửa tầng trên: bấm vào để đổi kiểu, không kéo riêng được. Đứng trước để bấm trúng cửa nằm trong khung thang, khu vệ sinh.
            var chiBam = new HashSet<object>();
            if (tangVp > 0) { vat = DoiCuaXuong.CacCuaVanPhong(m, tangVp); foreach (var v in vat) if (!(v.Vat is CuaDinhVi t && DoiCuaXuong.LaCuaThem(t))) chiBam.Add(v.Vat); }
            if (tang > 0) { var cua = DoiCuaXuong.CacCuaChiBam(m, tang); vat.InsertRange(0, cua); foreach (var v in cua) if (!(v.Vat is CuaDinhVi t && DoiCuaXuong.LaCuaThem(t))) chiBam.Add(v.Vat); }
            if (tang > 0 && _toMatBang != null)
                vat.AddRange(_toMatBang.VungKyHieuCat.Select(v => new VatKeo(m.KienTruc.MatCat.First(c => c.Ten == v.Ten), new Hinh4(v.X0, v.Y0, v.X1, v.Y1))));
            // Cửa sổ, louver, cửa người dùng thêm đứng sau các cửa khác, trước thang, khu vệ sinh, ký hiệu mặt cắt.
            var conLai = tang > 0 ? DoiCuaXuong.CacCuaConLai(m, tang) : tangVp > 0 ? DoiCuaXuong.CacCuaConLaiVanPhong(m, tangVp) : new List<VatKeo>();
            vat = vat.Where(v => v.Vat is CuaDinhVi).Concat(conLai).Concat(vat.Where(v => v.Vat is not CuaDinhVi)).ToList();
            var cuaSo = new HashSet<object>(conLai.Where(v => v.Vat is CuaDinhVi c && !DoiCuaXuong.LaCuaThem(c) && (!_dangChonCua || !DoiCuaXuong.KeoTuDo(c))).Select(v => v.Vat));
            // Đang sửa cửa: chỉ còn các cửa đổi được, để không bấm nhầm thang, khu vệ sinh, ký hiệu mặt cắt nằm chồng lên.
            if (_dangChonCua) vat.RemoveAll(v => v.Vat is not CuaDinhVi c || !DoiCuaXuong.DoiKieuDuoc(c) && !DoiCuaXuong.DoiCoDuoc(c) && !DoiCuaXuong.XoaDuoc(c));
            var choThangMai = tang > 0 && !_dangChonCua && _chuan.MatDung.ThangLenMai ? new ChoThangMai(m, _chuan) : null;
            if (choThangMai?.Tim() is { } thangMai) vat.Insert(0, new VatKeo(thangMai, choThangMai.Khung(thangMai)));
            int soVat = vat.Count;
            if (_dangChonCua && Math.Max(tang, tangVp) is > 0 and var t0) vat.AddRange(DoiCuaXuong.CacCuaDaXoa(m, t0).Where(v => tang > 0 || TrongVanPhong(m, (CuaDinhVi)v.Vat)));
            static RectangleF R(Hinh4 h) => RectangleF.FromLTRB((float)h.X0, (float)h.Y0, (float)h.X1, (float)h.Y1);
            static Diem2 D(PointF p) => new(p.X, p.Y);
            // Đang sửa cửa trên mặt đứng riêng thì không có vật nào trên mặt bằng, mặt đứng tự khoanh.
            _xem.DatVatKeo(vat.Select(v => R(v.Khung)).ToList(), khoanh: _dangChonCua, dauDaXoa: soVat);
            _xem.ChiBam = i => i >= soVat || cuaSo.Contains(vat[i].Vat);
            _xem.XemCho = (i, bam, p) => vat[i].Vat is ThangMaiDinhVi tm ? choThangMai!.XemCho(tm, D(bam), D(p)).Thang is { } t ? (null, R(choThangMai.Khung(t))) : null
                : !chiBam.Contains(vat[i].Vat) && DoiCuaXuong.XemCho(m, vat[i], D(bam), D(p)) is { } c ? (c.Vung is { } g ? R(g) : null, R(c.Bong)) : null;
            _xem.DaBam = (i, p) => { if (i >= soVat) MenuCuaDaXoa(m, (CuaDinhVi)vat[i].Vat, p); else if (vat[i].Vat is MatCatKyHieu c) MenuMatCat(c, p); else if (vat[i].Vat is CuaDinhVi cua && (DoiCuaXuong.DoiKieuDuoc(cua) || DoiCuaXuong.DoiCoDuoc(cua) || DoiCuaXuong.XoaDuoc(cua))) ChonCua(m, cua, p); };
            _xem.DaBamMatDung = (c, xoa, p) => { if (xoa) MenuCuaDaXoa(m, c, p); else if (DoiCuaXuong.DoiKieuDuoc(c) || DoiCuaXuong.DoiCoDuoc(c) || DoiCuaXuong.XoaDuoc(c)) MenuCua(m, c, p); };
            _xem.DaTha = (i, bam, p) =>
            {
                if (chiBam.Contains(vat[i].Vat)) { _xem.BaoNoi("Cửa này đi theo phòng hoặc buồng thang, không kéo riêng được. Bấm vào cửa để đổi kích thước, số cánh, vật liệu, chiều mở.", KieuDang.Nhac); return; }
                if (vat[i].Vat is ThangMaiDinhVi tm)
                {
                    ValidateChildren();
                    BaoKetQua(choThangMai!.Doi(PhuongAn.CongTrinh, tm, D(bam), D(p)));
                    return;
                }
                if (DoiCuaXuong.XemCho(m, vat[i], D(bam), D(p)) is not { } cho)
                {
                    _xem.BaoNoi(vat[i].Vat switch
                    {
                        BuongThangDinhVi => "Buồng thang phải áp tường ngoài ở hai mặt dọc nhà. Thả sát tường của gian muốn đặt. Thang giữ ở chỗ cũ.",
                        KhuVeSinhDinhVi => "Khu vệ sinh phải áp tường ngoài ở hai mặt dọc nhà và lọt giữa hai cột. Khu giữ ở chỗ cũ.",
                        MatCatKyHieu => "Đường cắt phải đi qua nhà. Đường cắt giữ ở chỗ cũ.",
                        CauThangDinhVi => "Thang phải nằm trong nhà. Thang giữ ở chỗ cũ.",
                        CuaDinhVi c when DoiCuaXuong.KeoTuDo(c) => "Chỗ này cửa không lọt (vướng cột, tường ngang, cửa khác, buồng thang) hoặc ở xa tường. Cửa giữ ở chỗ cũ.",
                        CuaDinhVi { LaCuaXe: false } => "Chỗ này không đủ khoảng trống cho cửa (vướng cột, cửa đi khác, buồng thang) hoặc ở xa tường. Cửa giữ ở chỗ cũ.",
                        _ => "Thả cửa sát tường bao của gian muốn đặt. Cửa giữ ở chỗ cũ.",
                    }, KieuDang.Nhac);
                    return;
                }
                // Ô đang gõ dở phải ghi vào phương án trước, nếu không lần dựng lại sẽ theo số cũ.
                ValidateChildren();
                KetQuaDoiCua kq;
                try { Cursor = Cursors.WaitCursor; kq = DoiCuaXuong.Doi(PhuongAn.CongTrinh, m, vat[i], cho); }
                finally { Cursor = Cursors.Default; }
                BaoKetQua(kq);
            };
        }

        /// <summary>Vẽ lại khi phương án đã đổi rồi báo kết quả trên hình.</summary>
        private void BaoKetQua(KetQuaDoiCua kq)
        {
            if (kq.ThanhCong && kq.ThongDiep != "") { PhuongAn.DanhDauDaSua(); _hen.Stop(); KiemTraVaXemTruoc(); }
            _xem.BaoNoi(kq.ThongDiep, !kq.ThanhCong ? KieuDang.Loi : kq.CanChuY ? KieuDang.Nhac : KieuDang.Tot);
        }
    }
}
