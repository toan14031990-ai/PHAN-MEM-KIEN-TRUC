using System;
using System.Threading;
using System.Threading.Tasks;

namespace NhaXuong.UngDung.TaiKhoan
{
    public enum TrangThaiTaiKhoan { DuocDung, ChuaDangNhap, BiKhoa, HetHan, KhongCoMang }

    public sealed record KetQuaTaiKhoan(TrangThaiTaiKhoan TrangThai, ThongTinTaiKhoan? TaiKhoan, string ThongBao)
    {
        public bool DuocDung => TrangThai == TrangThaiTaiKhoan.DuocDung;
    }

    /// <summary>Quyết định người ngồi máy có được dùng phần mềm không: đã đăng nhập, không bị khoá, còn hạn.</summary>
    public sealed class KiemSoatTaiKhoan
    {
        /// <summary>Mất mạng vẫn dùng được trong chừng này kể từ lần máy chủ xác nhận gần nhất. Người bị khoá mà rút mạng thì cũng chỉ dùng thêm tối đa chừng này.</summary>
        public static readonly TimeSpan ChoPhepMatMang = TimeSpan.FromDays(3);
        /// <summary>Trong một lần mở AutoCAD, sau chừng này mới hỏi lại máy chủ.</summary>
        public static readonly TimeSpan HoiLaiSau = TimeSpan.FromHours(1);

        private readonly MayChuTaiKhoan _mayChu;
        private readonly KhoPhien _kho;
        private readonly Func<DateTimeOffset> _gio;
        private DateTimeOffset? _duocLuc;

        public KiemSoatTaiKhoan(MayChuTaiKhoan mayChu, KhoPhien kho, Func<DateTimeOffset>? gio = null) => (_mayChu, _kho, _gio) = (mayChu, kho, gio ?? (() => DateTimeOffset.UtcNow));

        /// <summary>Vừa được máy chủ xác nhận trong lần mở này, khỏi hỏi lại.</summary>
        public bool VuaXacNhan => _duocLuc is { } l && _gio() - l < HoiLaiSau && _gio() >= l;

        public async Task<KetQuaTaiKhoan> KiemTraAsync(CancellationToken huy = default)
        {
            var p = _kho.Doc();
            if (p.Phien == "") return new(TrangThaiTaiKhoan.ChuaDangNhap, null, "Đăng nhập bằng tài khoản Google để dùng phần mềm.");
            ThongTinTaiKhoan? tk;
            try { tk = await _mayChu.HoiAsync(p.Phien, p.MaMay, huy).ConfigureAwait(false); }
            catch (TaiKhoanBiKhoaException)
            {
                TuChoi(p);
                return new(TrangThaiTaiKhoan.BiKhoa, null, $"Tài khoản {p.Email} đã bị khoá. Liên hệ anh Toản để mở lại.");
            }
            catch (MayChuKhongTraLoiException e)
            {
                var gio = _gio();
                // Đồng hồ máy lùi về trước lần xác nhận thì không tính là còn trong hạn.
                bool con = p.LanCuoiDuoc is { } l && gio >= l.AddHours(-1) && gio - l < ChoPhepMatMang && !(p.HetHan is { } h && gio >= h);
                if (con) return new(TrangThaiTaiKhoan.DuocDung, null, $"Đang dùng không có mạng ({p.Email}).");
                return new(TrangThaiTaiKhoan.KhongCoMang, null, e.Message);
            }
            if (tk == null)
            {
                _duocLuc = null;
                _kho.Ghi(new PhienLuu { MaMay = p.MaMay });
                return new(TrangThaiTaiKhoan.ChuaDangNhap, null, "Phiên đăng nhập đã hết. Đăng nhập lại để dùng tiếp.");
            }
            p.Email = tk.Email;
            if (!tk.ConHan)
            {
                TuChoi(p);
                return new(TrangThaiTaiKhoan.HetHan, tk, $"Tài khoản {tk.Email} đã hết hạn {(tk.DungThu ? "dùng thử" : "dùng")}. Liên hệ {(tk.LienHe == "" ? "anh Toản" : tk.LienHe)} để gia hạn, rồi bấm Kiểm tra lại.");
            }
            p.LanCuoiDuoc = _gio();
            p.HetHan = tk.HetHan;
            _kho.Ghi(p);
            _duocLuc = _gio();
            return new(TrangThaiTaiKhoan.DuocDung, tk, tk.HetHan == null ? "Dùng không thời hạn." : $"{(tk.DungThu ? "Dùng thử" : "Đã kích hoạt")}, còn {tk.ConNgay} ngày.");
        }

        /// <summary>Mở trình duyệt để đăng nhập Google, chờ quay về rồi kiểm tra tài khoản.</summary>
        public async Task<KetQuaTaiKhoan> DangNhapAsync(Action<string> moTrinhDuyet, CancellationToken huy)
        {
            using var cho = new ChoDangNhap();
            moTrinhDuyet(_mayChu.DiaChiDangNhap(cho.Cong, cho.TrangThai));
            var phien = await cho.ChoAsync(huy).ConfigureAwait(false);
            _kho.Ghi(new PhienLuu { MaMay = _kho.Doc().MaMay, Phien = phien });
            return await KiemTraAsync(huy).ConfigureAwait(false);
        }

        public async Task DangXuatAsync()
        {
            var p = _kho.Doc();
            _duocLuc = null;
            _kho.Ghi(new PhienLuu { MaMay = p.MaMay });
            if (p.Phien == "") return;
            try { await _mayChu.DangXuatAsync(p.Phien, p.MaMay).ConfigureAwait(false); }
            catch (MayChuKhongTraLoiException) { /* máy này đã quên phiên, máy chủ dọn sau */ }
        }

        private void TuChoi(PhienLuu p)
        {
            _duocLuc = null;
            p.LanCuoiDuoc = null;
            _kho.Ghi(p);
        }
    }
}
