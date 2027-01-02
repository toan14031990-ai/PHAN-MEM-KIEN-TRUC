using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.GiaoDien
{
    public enum KieuTruong { Chu, SoThuc, SoNguyen, CoKhong, LuaChon, DanhSachSo, DanhSachChu, DoiTuong, DanhSach, TuDien }

    /// <summary>
    /// Một ô (hoặc nhóm ô) của mô hình công trình, dựng bằng phản chiếu trên chính lớp <see cref="MoHinh.CongTrinh"/>: mọi
    /// thuộc tính của mô hình đều có ô tương ứng, không phải viết tay từng ô. Đường dẫn dùng cùng quy ước với thông báo kiểm tra
    /// (<c>khoiNha.nhip[1]</c>) để hộp thoại tô đỏ đúng ô bị lỗi. Nhãn tiếng Việt, đơn vị, gợi ý lấy từ <see cref="NhanTruong"/>.
    /// </summary>
    public sealed class NutTruong
    {
        private readonly object? _cha;
        private readonly PropertyInfo? _pi;
        private readonly IList? _dsCha;
        private readonly IDictionary? _tdCha;
        private readonly object? _khoaTd;
        private readonly NhanTruong _nhan;
        private List<NutTruong>? _con;

        /// <summary>Tên camelCase của thuộc tính, hoặc "[i]" / "[khoá]" với phần tử danh sách / từ điển.</summary>
        public string Khoa { get; }
        /// <summary>Đường dẫn đầy đủ, ví dụ <c>cauTruc[0].sucNang</c>.</summary>
        public string DuongDan { get; }
        /// <summary>Đường dẫn bỏ chỉ số, ví dụ <c>cauTruc[].sucNang</c> – khoá tra nhãn.</summary>
        public string MauDuongDan { get; }
        public Type KieuDuLieu { get; }
        public KieuTruong Kieu { get; }
        /// <summary>Ô được phép để trống (kiểu nullable): trống = phần mềm tự chọn theo cấu hình.</summary>
        public bool CoTheTrong { get; }
        public string Nhan => NutCha != null && NutCha.Kieu == KieuTruong.DanhSach && int.TryParse(Khoa.Trim('[', ']'), out var i)
            ? $"{NutCha.Nhan} – mục {i + 1}" : _nhan.Nhan(MauDuongDan, Khoa);
        public string DonVi => _nhan.DonVi(MauDuongDan);
        public string GoiY => _nhan.GoiY(MauDuongDan);
        public NutTruong? NutCha { get; }

        private NutTruong(NhanTruong nhan, NutTruong? nutCha, string khoa, string duongDan, string mau, Type kieu, bool coTheTrong,
            object? cha, PropertyInfo? pi, IList? dsCha, IDictionary? tdCha, object? khoaTd)
        {
            _nhan = nhan; NutCha = nutCha; Khoa = khoa; DuongDan = duongDan; MauDuongDan = mau; _cha = cha; _pi = pi; _dsCha = dsCha; _tdCha = tdCha; _khoaTd = khoaTd;
            var goc = Nullable.GetUnderlyingType(kieu);
            CoTheTrong = coTheTrong || goc != null;
            KieuDuLieu = goc ?? kieu;
            Kieu = PhanLoai(KieuDuLieu);
        }

        /// <summary>Nút gốc cho một đối tượng (thường là <see cref="MoHinh.CongTrinh"/>).</summary>
        public static NutTruong Goc(object doiTuong, NhanTruong? nhan = null)
        {
            var g = new NutTruong(nhan ?? NhanTruong.MacDinh(), null, "", "", "", doiTuong.GetType(), false, null, null, null, null, null);
            g._giaTriGoc = doiTuong;
            return g;
        }
        private object? _giaTriGoc;

        internal static KieuTruong PhanLoai(Type t)
        {
            if (t == typeof(string)) return KieuTruong.Chu;
            if (t == typeof(double) || t == typeof(float) || t == typeof(decimal)) return KieuTruong.SoThuc;
            if (t == typeof(int) || t == typeof(long) || t == typeof(short)) return KieuTruong.SoNguyen;
            if (t == typeof(bool)) return KieuTruong.CoKhong;
            if (t.IsEnum) return KieuTruong.LuaChon;
            if (typeof(IDictionary).IsAssignableFrom(t)) return KieuTruong.TuDien;
            if (typeof(IList).IsAssignableFrom(t))
            {
                var e = KieuPhanTu(t);
                var eg = Nullable.GetUnderlyingType(e) ?? e;
                if (eg == typeof(string)) return KieuTruong.DanhSachChu;
                if (eg.IsPrimitive || eg == typeof(decimal)) return KieuTruong.DanhSachSo;
                return KieuTruong.DanhSach;
            }
            return KieuTruong.DoiTuong;
        }

        internal static Type KieuPhanTu(Type ds) => ds.IsArray ? ds.GetElementType()! : ds.GetGenericArguments().FirstOrDefault() ?? typeof(object);

        /// <summary>Ô đơn (nhập bằng một hộp chữ / hộp chọn / ô đánh dấu).</summary>
        public bool LaODon => Kieu is KieuTruong.Chu or KieuTruong.SoThuc or KieuTruong.SoNguyen or KieuTruong.CoKhong or KieuTruong.LuaChon
            or KieuTruong.DanhSachSo or KieuTruong.DanhSachChu;

        public object? GiaTri
        {
            get
            {
                if (_giaTriGoc != null) return _giaTriGoc;
                if (_pi != null) return _pi.GetValue(_cha);
                if (_dsCha != null) return _dsCha[int.Parse(Khoa.Trim('[', ']'), CultureInfo.InvariantCulture)];
                if (_tdCha != null) return _tdCha[_khoaTd!];
                return null;
            }
            set
            {
                if (_pi != null) _pi.SetValue(_cha, value);
                else if (_dsCha != null) _dsCha[int.Parse(Khoa.Trim('[', ']'), CultureInfo.InvariantCulture)] = value;
                else if (_tdCha != null) _tdCha[_khoaTd!] = value;
                _con = null;
            }
        }

        public bool DangTrong => GiaTri == null;

        /// <summary>Các ô con (thuộc tính của đối tượng, phần tử của danh sách). Ô ẩn theo cấu hình nhãn bị bỏ qua.</summary>
        public IReadOnlyList<NutTruong> Con
        {
            get
            {
                if (_con != null) return _con;
                _con = new List<NutTruong>();
                var v = GiaTri;
                if (v == null) return _con;
                switch (Kieu)
                {
                    case KieuTruong.DoiTuong:
                        foreach (var p in v.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                        {
                            if (!p.CanRead || !p.CanWrite || p.GetIndexParameters().Length > 0 || p.SetMethod?.IsPublic != true || p.IsDefined(typeof(System.Text.Json.Serialization.JsonIgnoreAttribute), false)) continue;
                            string k = CamelCase(p.Name);
                            string dd = DuongDan == "" ? k : DuongDan + "." + k;
                            string mau = MauDuongDan == "" ? k : MauDuongDan + "." + k;
                            if (_nhan.LaAn(mau)) continue;
                            bool trong = !p.PropertyType.IsValueType && LaNullable(p);
                            _con.Add(new NutTruong(_nhan, this, k, dd, mau, p.PropertyType, trong, v, p, null, null, null));
                        }
                        break;
                    case KieuTruong.DanhSach:
                    {
                        var ds = (IList)v;
                        var et = KieuPhanTu(v.GetType());
                        for (int i = 0; i < ds.Count; i++)
                            _con.Add(new NutTruong(_nhan, this, $"[{i}]", $"{DuongDan}[{i}]", MauDuongDan + "[]", et, false, null, null, ds, null, null));
                        break;
                    }
                    case KieuTruong.TuDien:
                    {
                        var td = (IDictionary)v;
                        var et = v.GetType().GetGenericArguments().Skip(1).FirstOrDefault() ?? typeof(object);
                        foreach (var key in td.Keys.Cast<object>().ToList())
                            _con.Add(new NutTruong(_nhan, this, $"[{key}]", $"{DuongDan}.{key}", MauDuongDan + ".*", et, false, null, null, null, td, key));
                        break;
                    }
                }
                return _con;
            }
        }

        public void LamMoi() => _con = null;

        private static bool LaNullable(PropertyInfo p)
        {
            // Đọc chú thích nullable của C# (NullableAttribute 2 = có thể null) để biết thuộc tính tham chiếu nào được để trống.
            var a = p.CustomAttributes.FirstOrDefault(x => x.AttributeType.Name == "NullableAttribute");
            if (a != null && a.ConstructorArguments.Count == 1)
            {
                var arg = a.ConstructorArguments[0];
                if (arg.Value is byte b) return b == 2;
                if (arg.Value is IReadOnlyCollection<CustomAttributeTypedArgument> mang && mang.Count > 0 && mang.First().Value is byte b0) return b0 == 2;
            }
            var ctx = p.DeclaringType?.CustomAttributes.FirstOrDefault(x => x.AttributeType.Name == "NullableContextAttribute");
            return ctx != null && ctx.ConstructorArguments.Count == 1 && ctx.ConstructorArguments[0].Value is byte c && c == 2;
        }

        public static string CamelCase(string s) => s.Length == 0 ? s : char.ToLowerInvariant(s[0]) + s.Substring(1);

        // ---- Ô đơn: đọc / ghi dạng chữ ----

        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;

        /// <summary>Giá trị dạng chữ để hiện trong hộp nhập ("" nếu trống). Danh sách số: "24000; 24000".</summary>
        public string Chuoi
        {
            get
            {
                var v = GiaTri;
                if (v == null) return "";
                return Kieu switch
                {
                    KieuTruong.SoThuc => Convert.ToDouble(v, Iv).ToString("0.###", Iv),
                    KieuTruong.SoNguyen => Convert.ToInt64(v, Iv).ToString(Iv),
                    KieuTruong.CoKhong => (bool)v ? "có" : "không",
                    KieuTruong.LuaChon => v.ToString()!,
                    KieuTruong.DanhSachSo => string.Join("; ", ((IEnumerable)v).Cast<object>().Select(x => Convert.ToDouble(x, Iv).ToString("0.###", Iv))),
                    KieuTruong.DanhSachChu => string.Join("; ", ((IEnumerable)v).Cast<object>()),
                    _ => v.ToString() ?? "",
                };
            }
        }

        /// <summary>Ghi giá trị từ chữ người dùng nhập. Trả về thông báo lỗi tiếng Việt, hoặc null nếu hợp lệ.
        /// Chấp nhận dấu phẩy thập phân ("7,5"); danh sách ngăn bằng ";", "+" hoặc khoảng trắng.</summary>
        public string? DatChuoi(string? s)
        {
            s = (s ?? "").Trim();
            if (s.Length == 0)
            {
                if (CoTheTrong || Kieu is KieuTruong.Chu) { GiaTri = Kieu == KieuTruong.Chu && !CoTheTrong ? "" : null; return null; }
                if (Kieu is KieuTruong.DanhSachSo or KieuTruong.DanhSachChu) { GiaTri = TaoDanhSach(Array.Empty<object>()); return null; }
                return $"Ô '{Nhan}' không được để trống.";
            }
            switch (Kieu)
            {
                case KieuTruong.Chu: GiaTri = s; return null;
                case KieuTruong.SoThuc:
                    if (!DocSo(s, out var d)) return $"Ô '{Nhan}': '{s}' không phải là số.";
                    GiaTri = Convert.ChangeType(d, KieuDuLieu, Iv); return null;
                case KieuTruong.SoNguyen:
                    if (!DocSo(s, out var n) || Math.Abs(n - Math.Round(n)) > 1e-9) return $"Ô '{Nhan}': '{s}' không phải là số nguyên.";
                    GiaTri = Convert.ChangeType((long)Math.Round(n), KieuDuLieu, Iv); return null;
                case KieuTruong.CoKhong:
                {
                    var t = s.ToLowerInvariant();
                    if (t is "có" or "co" or "true" or "1" or "x") { GiaTri = true; return null; }
                    if (t is "không" or "khong" or "false" or "0") { GiaTri = false; return null; }
                    return $"Ô '{Nhan}': chọn có hoặc không.";
                }
                case KieuTruong.LuaChon:
                {
                    var ten = Enum.GetNames(KieuDuLieu).FirstOrDefault(x => string.Equals(x, s, StringComparison.OrdinalIgnoreCase))
                              ?? Enum.GetNames(KieuDuLieu).FirstOrDefault(x => string.Equals(_nhan.NhanLuaChon(KieuDuLieu, x), s, StringComparison.OrdinalIgnoreCase));
                    if (ten == null) return $"Ô '{Nhan}': '{s}' không có trong danh sách chọn.";
                    GiaTri = Enum.Parse(KieuDuLieu, ten); return null;
                }
                case KieuTruong.DanhSachSo:
                {
                    var et = Nullable.GetUnderlyingType(KieuPhanTu(KieuDuLieu)) ?? KieuPhanTu(KieuDuLieu);
                    var ds = new List<object>();
                    foreach (var p in TachDanhSach(s))
                    {
                        if (!DocSo(p, out var x)) return $"Ô '{Nhan}': '{p}' không phải là số.";
                        if (et == typeof(int) && Math.Abs(x - Math.Round(x)) > 1e-9) return $"Ô '{Nhan}': '{p}' phải là số nguyên.";
                        ds.Add(Convert.ChangeType(et == typeof(int) ? Math.Round(x) : x, et, Iv));
                    }
                    GiaTri = TaoDanhSach(ds); return null;
                }
                case KieuTruong.DanhSachChu:
                    GiaTri = TaoDanhSach(s.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => (object)x.Trim()).Where(x => ((string)x).Length > 0));
                    return null;
                default: return $"Ô '{Nhan}' không nhập bằng chữ.";
            }
        }

        private static IEnumerable<string> TachDanhSach(string s)
        {
            // "24000; 24000", "24000 + 30000", "6000 6000"; dấu phẩy là thập phân nếu không có dấu chấm phẩy nào.
            return s.Split(new[] { ';', '+', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        }

        public static bool DocSo(string s, out double v) =>
            double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, Iv, out v);

        private object TaoDanhSach(IEnumerable<object> pt)
        {
            var ds = (IList)Activator.CreateInstance(KieuDuLieu)!;
            foreach (var x in pt) ds.Add(x);
            return ds;
        }

        // ---- Lựa chọn ----

        public IReadOnlyList<(string Ma, string Nhan)> CacLuaChon =>
            Kieu == KieuTruong.LuaChon ? Enum.GetNames(KieuDuLieu).Select(n => (n, _nhan.NhanLuaChon(KieuDuLieu, n))).ToList() : new List<(string, string)>();

        // ---- Đối tượng có thể trống, danh sách đối tượng ----

        /// <summary>Tạo mới đối tượng đang trống (đánh dấu "có khai báo").</summary>
        public void TaoMoi()
        {
            if (GiaTri != null) return;
            GiaTri = Activator.CreateInstance(KieuDuLieu);
        }

        /// <summary>Bỏ khai báo (đặt về trống): chỉ với ô cho phép trống.</summary>
        public void BoTrong()
        {
            if (!CoTheTrong) throw new InvalidOperationException($"Ô '{Nhan}' không được để trống.");
            GiaTri = null;
        }

        /// <summary>Thêm phần tử mới (sao chép phần tử cuối nếu có, để người dùng chỉ sửa chỗ khác). Trả về nút của phần tử mới.</summary>
        public NutTruong ThemPhanTu(bool saoChepCuoi = true)
        {
            if (Kieu != KieuTruong.DanhSach) throw new InvalidOperationException("Chỉ thêm phần tử vào danh sách.");
            if (GiaTri == null) TaoMoi();
            var ds = (IList)GiaTri!;
            var et = KieuPhanTu(KieuDuLieu);
            object moi = saoChepCuoi && ds.Count > 0 ? SaoChep(ds[ds.Count - 1]!, et) : TaoPhanTu(et);
            ds.Add(moi);
            _con = null;
            return Con[Con.Count - 1];
        }

        /// <summary>Phần tử mới của danh sách. Mặt tường bao khai riêng bắt đầu từ mặc định của phần mềm, giống các mặt chưa khai.</summary>
        private static object TaoPhanTu(Type t)
        {
            if (t != typeof(TuongBaoKhaiBao)) return Activator.CreateInstance(t)!;
            var md = CauHinh.QuyTacKienTruc.MacDinh().TuongBaoMacDinh;
            return SaoChep(new TuongBaoKhaiBao { PhanXay = md.PhanXay, PhanTren = md.PhanTren }, t);
        }

        public void XoaPhanTu(int i)
        {
            if (Kieu != KieuTruong.DanhSach || GiaTri is not IList ds) return;
            ds.RemoveAt(i);
            _con = null;
        }

        private static object SaoChep(object o, Type t)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(o, t, LuuTru.JsonTuyChon.MacDinh);
            return System.Text.Json.JsonSerializer.Deserialize(json, t, LuuTru.JsonTuyChon.MacDinh)!;
        }

        /// <summary>Tóm tắt một phần tử danh sách để hiện trong hộp danh sách, ví dụ "Cầu trục 1: nhịp 1, 10 T".</summary>
        public string TomTat()
        {
            if (Kieu == KieuTruong.DanhSach || NutCha?.Kieu == KieuTruong.DanhSach)
            {
                var v = GiaTri;
                if (v == null) return "";
                var cacO = Con.Where(c => c.LaODon && !c.DangTrong && c.Chuoi != "").Take(4)
                    .Select(c => $"{c.Nhan}: {(c.Kieu == KieuTruong.LuaChon ? _nhan.NhanLuaChon(c.KieuDuLieu, c.Chuoi) : c.Chuoi)}");
                return string.Join(", ", cacO);
            }
            return Chuoi;
        }

        /// <summary>Tìm nút theo đường dẫn (<c>cauTruc[0].sucNang</c>); null nếu chưa có (đối tượng cha đang trống).</summary>
        public NutTruong? Tim(string duongDan)
        {
            if (duongDan == DuongDan) return this;
            foreach (var c in Con)
            {
                if (duongDan == c.DuongDan) return c;
                if (duongDan.StartsWith(c.DuongDan + ".", StringComparison.Ordinal) || duongDan.StartsWith(c.DuongDan + "[", StringComparison.Ordinal))
                {
                    var r = c.Tim(duongDan);
                    if (r != null) return r;
                }
            }
            return null;
        }

        /// <summary>Mọi nút con cháu (theo chiều sâu).</summary>
        public IEnumerable<NutTruong> TatCa()
        {
            foreach (var c in Con)
            {
                yield return c;
                foreach (var x in c.TatCa()) yield return x;
            }
        }

        public override string ToString() => $"{DuongDan} = {Chuoi}";
    }
}
