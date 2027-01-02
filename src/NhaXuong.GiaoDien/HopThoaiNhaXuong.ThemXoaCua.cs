using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    /// <summary>Thêm, xóa, đổi loại cửa trên mặt bằng ở khung xem trước; quay lại và làm lại từng bước.</summary>
    public sealed partial class HopThoaiNhaXuong
    {
        private const string ChuThemCua = "Thêm cửa";
        private readonly NutBo _nutThemCua = new(ChuThemCua);

        private Button DungNutThemCua()
        {
            _tip.SetToolTip(_nutThemCua, "Chọn loại cửa rồi bấm vào tường trên mặt bằng. Sau đó kéo để dời, bấm vào cửa để đổi kích thước, đổi sang loại cửa khác hoặc xóa.");
            _nutThemCua.Click += (_, _) =>
            {
                if (_xem.VuaMo && (_xem.DangDatMoi || _xem.DangMoBangChon)) return; // lần bấm thứ hai của cú bấm đúp
                bool dangDatCua = _xem.DangDatMoi && _nutDangDat == _nutThemCua;
                if (_xem.DangDatMoi) _xem.ThoiDatMoi();
                if (dangDatCua) return;
                _nutDangDat = _nutThemCua;
                if (_xem.DangMoBangChon) _xem.DongBangChon();
                else if (_xem.VuaDong) { }
                else if (KetQuaKiemTra?.ThanhCong == true)
                    _xem.MoBangChon(new Point(_xem.PointToClient(_nutThemCua.PointToScreen(Point.Empty)).X, 0),
                        DoiCuaXuong.CacLoaiCua.Select(l => (DoiCuaXuong.TenLoaiCua(l), (Action)(() => ChoBamCua(l)))).ToList());
                else _xem.BaoNoi("Dữ liệu nhà còn lỗi, sửa lỗi ở bảng dưới rồi thêm cửa.", KieuDang.Nhac);
            };
            return _nutThemCua;
        }

        private void ChoBamCua(LoaiCua loai)
        {
            // Ô đang gõ dở phải vào phương án trước, để chỗ bấm khớp với nhà sẽ dựng.
            ValidateChildren();
            _hen.Stop(); KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong != true) return;
            int Tang() => Math.Max(XemTruoc.TangMatBang(KetQuaKiemTra.MoHinh!, _hinhDangXem ?? ""), XemTruoc.TangVanPhong(_hinhDangXem ?? ""));
            if (Tang() == 0) _chonHinh.SelectedIndex = 0; // hình đang xem không có mặt bằng
            var m = KetQuaKiemTra.MoHinh!; int tang = Tang();
            static Diem2 D(PointF p) => new(p.X, p.Y);
            double Xa() => Math.Max(1500, _xem.XaBatDiem * 2);
            string ten = DoiCuaXuong.TenLoaiCua(loai);
            _xem.BatDauDatMoi($"{ten}: bấm vào tường muốn đặt cửa. Vạch xanh là chỗ cửa sẽ nằm. Chuột phải hoặc Esc để thôi.",
                p => DoiCuaXuong.ChoThemCua(m, tang, loai, D(p), Xa(), out _) is { Khung: var k } ? RectangleF.FromLTRB((float)k.X0, (float)k.Y0, (float)k.X1, (float)k.Y1) : null,
                p => LamVoiCua(() => DoiCuaXuong.ThemCua(PhuongAn.CongTrinh, m, tang, loai, D(p), Xa())),
                p => { DoiCuaXuong.ChoThemCua(m, tang, loai, D(p), Xa(), out string lyDo); return $"Không đặt được ở đây: {lyDo}."; });
        }

        private static bool TrongVanPhong(MoHinhDaDung m, CuaDinhVi c) =>
            m.KienTruc.VanPhong is { } vp && c.Tam.X >= vp.X0 - 500 && c.Tam.X <= vp.X1 + 500 && c.Tam.Y >= vp.Y0 - 500 && c.Tam.Y <= vp.Y1 + 500;

        /// <summary>Trên mặt bằng cửa sổ dưới và cửa sổ trên cao nằm chồng lên nhau: hỏi cửa nào trước.</summary>
        private void ChonCua(MoHinhDaDung m, CuaDinhVi c, Point p)
        {
            var ds = DoiCuaXuong.CungCho(m, c);
            var daXoa = _dangChonCua ? DoiCuaXuong.DaXoaCungCho(m, c) : new List<CuaDinhVi>();
            if (ds.Count + daXoa.Count < 2) { MenuCua(m, c, p); return; }
            var menu = daXoa.Select(x => ($"Lấy lại {ChuThuong(DoiCuaXuong.TenLoaiCua(x.Loai))} đã xóa, {DoCao(x)}", (Action)(() => LamVoiCua(() => DoiCuaXuong.LayLai(PhuongAn.CongTrinh, new[] { x }))))).ToList();
            menu.AddRange(ds.Select(x => ($"{DoiCuaXuong.TenLoaiCua(x.Loai)} {x.Ma}, {DoCao(x)}", (Action)(() => MenuCua(m, x, p)))));
            _xem.MoBangChon(p, menu);
            _xem.BaoNoi("Chỗ này có nhiều cửa ở các độ cao khác nhau. Chọn cửa muốn sửa.", KieuDang.Xanh);
        }

        private static string DoCao(CuaDinhVi c) => c.CaoDoBau < 1 ? "sát sàn" : $"bậu cao {c.CaoDoBau:0}";
        private static string ChuThuong(string s) => char.ToLowerInvariant(s[0]) + s.Substring(1);

        private void MenuLoaiCua(MoHinhDaDung m, CuaDinhVi c, Point p) =>
            _xem.MoBangChon(p, DoiCuaXuong.CacLoaiCua.Select(l => ((l == c.Loai ? "✓ " : "") + DoiCuaXuong.TenLoaiCua(l), (Action)(() => LamVoiCua(() => DoiCuaXuong.DoiLoai(PhuongAn.CongTrinh, m, c, l))))).ToList());

        private void MenuSoO(CuaDinhVi c, Point p)
        {
            var so = new[] { SoOKinh.HaiO, SoOKinh.BaO, SoOKinh.BonO };
            var menu = so.Select(n => ($"{(c.SoO == n ? "✓ " : "")}Cửa này {(int)n} ô", (Action)(() => LamVoiCua(() => DoiCuaXuong.DoiSoO(PhuongAn.CongTrinh, c, n))))).ToList();
            menu.AddRange(so.Select(n => ($"Mọi cửa sổ {(int)n} ô", (Action)(() => LamVoiCua(() => DoiCuaXuong.DoiSoOCaNha(PhuongAn.CongTrinh, n))))));
            if (c.SoO != null) menu.Add(("Mọi cửa sổ về cách chia ban đầu", () => LamVoiCua(() => DoiCuaXuong.DoiSoOCaNha(PhuongAn.CongTrinh, null))));
            _xem.MoBangChon(p, menu);
        }

        private void ThemMucXoa(MoHinhDaDung m, CuaDinhVi c, List<(string, Action)> menu)
        {
            if (DoiCuaXuong.DangThayCua(PhuongAn.CongTrinh, c)) menu.Add(("Trả về cửa ban đầu", () => LamVoiCua(() => DoiCuaXuong.TraVeCuaGoc(PhuongAn.CongTrinh, c))));
            if (!DoiCuaXuong.XoaDuoc(c)) return;
            menu.Add((c.LaLoiVao ? "Xóa cụm cửa kính lối vào" : "Xóa cửa này", () => LamVoiCua(() => DoiCuaXuong.Xoa(PhuongAn.CongTrinh, m, new[] { c }))));
            var cung = DoiCuaXuong.CungMa(m, c);
            if (!c.LaLoiVao && cung.Count > 1) menu.Add(($"Xóa cả {cung.Count} cửa {c.Ma} trong nhà", () => LamVoiCua(() => DoiCuaXuong.Xoa(PhuongAn.CongTrinh, m, cung))));
        }

        private void MenuCuaDaXoa(MoHinhDaDung m, CuaDinhVi c, Point p)
        {
            var het = m.KienTruc.CuaDaXoa;
            var menu = new List<(string, Action)> { (c.LaLoiVao ? "Lấy lại cụm cửa kính lối vào" : $"Lấy lại {ChuThuong(DoiCuaXuong.TenLoaiCua(c.Loai))} này", () => LamVoiCua(() => DoiCuaXuong.LayLai(PhuongAn.CongTrinh, new[] { c }))) };
            if (het.Count > 1) menu.Add(($"Lấy lại tất cả {het.Count} cửa đã xóa", () => LamVoiCua(() => DoiCuaXuong.LayLai(PhuongAn.CongTrinh, het))));
            _xem.MoBangChon(p, menu);
        }

        // ---------------- Quay lại, làm lại ----------------

        private readonly NutBo _nutQuayLai = new("↶"), _nutLamLai = new("↷");

        private IEnumerable<Button> DungNutQuayLai()
        {
            _tip.SetToolTip(_nutQuayLai, "Quay lại một bước (Ctrl+Z): xóa, thêm, kéo, đổi cửa, kéo thang, khu vệ sinh, đổi số, nạp mẫu.");
            _tip.SetToolTip(_nutLamLai, "Làm lại bước vừa quay lại (Ctrl+Y).");
            _nutQuayLai.Click += (_, _) => DoiBuoc(true);
            _nutLamLai.Click += (_, _) => DoiBuoc(false);
            return new Button[] { _nutQuayLai, _nutLamLai };
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys phim)
        {
            bool lui = phim == (Keys.Control | Keys.Z), toi = phim is (Keys.Control | Keys.Y) or (Keys.Control | Keys.Shift | Keys.Z);
            // Ô mô tả, đường dẫn tệp, bảng nhập số trên hình không phải thông số của nhà: để ô chữ tự quay lại chữ vừa gõ.
            if ((lui || toi) && !(OGoChu() is { } o && (o == _moTa || o == _ketQuaMoTa || _khungTuyChon.Contains(o) || _xem.Contains(o)))) { DoiBuoc(lui); return true; }
            return base.ProcessCmdKey(ref msg, phim);
        }

        private void DoiBuoc(bool lui)
        {
            if (_xem.DangKeoVat) return;
            _hen.Stop();
            // Số gõ dở chưa hợp lệ chưa vào phương án: chỉ bỏ phần đang gõ. Số gõ dở hợp lệ thì vào phương án trước, thành bước mới nhất.
            bool hong = lui && OGoChu() is { } o && _loi.GetError(o) != "" && KetQuaKiemTra?.ThanhCong == true;
            if (!hong) { ValidateChildren(); _xem.Focus(); } // ô đang gõ sắp bị dựng lại, không để nó ghi số cũ vào phương án
            _hen.Stop();
            bool duoc = hong || (lui ? PhuongAn.QuayLai() : PhuongAn.LamLai());
            if (!duoc) { _xem.BaoNoi(lui ? "Không còn bước nào để quay lại." : "Không còn bước nào để làm lại.", KieuDang.Nhac); return; }
            DungLaiTatCa();
            _hen.Stop(); KiemTraVaXemTruoc();
            _xem.Focus();
            _xem.BaoNoi(hong ? "Đã bỏ số đang gõ dở." : lui ? "Đã quay lại một bước. Ctrl+Y để làm lại." : "Đã làm lại một bước.", KieuDang.Tot);
        }
    }
}
