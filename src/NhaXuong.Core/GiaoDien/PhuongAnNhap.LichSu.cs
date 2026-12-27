using System;
using System.Collections.Generic;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.GiaoDien
{
    /// <summary>Quay lại, làm lại từng bước sửa của phương án đang soạn. Mỗi bước là cả phương án dạng json nên mọi thao tác (gõ số, kéo, thêm, xóa cửa, nạp mẫu) quay lại như nhau.</summary>
    public sealed partial class PhuongAnNhap
    {
        private const int SoBuocNho = 100, GopGoSoMs = 2000;
        private readonly List<(string Json, MauXuong? Mau)> _truoc = new(), _sau = new();
        private (string Json, MauXuong? Mau) _moc;
        private string _daLuu = "";
        private object? _khoaGopCu;
        private int _lucGhi;

        /// <summary>Ô đang gõ chữ (null: không gõ). Các phím gõ liền nhau trong cùng một ô tính là một bước.</summary>
        public Func<object?>? KhoaGop { get; set; }

        public bool CoQuayLai => _truoc.Count > 0;
        public bool CoLamLai => _sau.Count > 0;

        /// <summary>Quên mọi bước, lấy phương án hiện tại làm gốc.</summary>
        private void XoaLichSu()
        {
            _truoc.Clear(); _sau.Clear(); _khoaGopCu = null;
            _moc = (Json(), MauDangChon); _daLuu = _moc.Json;
        }

        private void GhiLichSu()
        {
            string j = Json(); if (j == _moc.Json) return;
            var khoa = KhoaGop?.Invoke();
            bool gop = khoa != null && ReferenceEquals(khoa, _khoaGopCu) && _truoc.Count > 0 && _sau.Count == 0 && unchecked(Environment.TickCount - _lucGhi) < GopGoSoMs;
            if (!gop)
            {
                _truoc.Add(_moc);
                if (_truoc.Count > SoBuocNho) _truoc.RemoveAt(0);
            }
            _sau.Clear(); _khoaGopCu = khoa; _lucGhi = Environment.TickCount; _moc = (j, MauDangChon);
        }

        /// <summary>Phần mềm tự điền thêm (kích thước theo block cửa, cấu trục, mục để trống) không phải là một bước của người dùng.</summary>
        public void ThuNapPhanTuDien()
        {
            string j = Json();
            if (!DaSua && _daLuu == _moc.Json) _daLuu = j;
            _moc = (j, MauDangChon);
        }

        public bool QuayLai() => ChuyenBuoc(_truoc, _sau);
        public bool LamLai() => ChuyenBuoc(_sau, _truoc);

        private bool ChuyenBuoc(List<(string Json, MauXuong? Mau)> tu, List<(string Json, MauXuong? Mau)> den)
        {
            if (tu.Count == 0) return false;
            var b = tu[tu.Count - 1];
            if (DocGhiMoHinh.DocChuoi(b.Json).CongTrinh is not { } ct) return false;
            tu.RemoveAt(tu.Count - 1); den.Add((Json(), MauDangChon));
            _khoaGopCu = null; _loaiNhaKia = null;
            CongTrinh = ct; MauDangChon = b.Mau; _moc = b;
            _tenTheoKichThuoc = DungTuThongSo.TenMacDinh(ct);
            DaSua = b.Json != _daLuu;
            DaThayDoi?.Invoke();
            return true;
        }
    }
}
