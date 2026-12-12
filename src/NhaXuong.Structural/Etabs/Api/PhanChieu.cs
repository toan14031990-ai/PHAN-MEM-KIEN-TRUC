using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>Đối tượng của thư viện ETABSv1 kèm KIỂU GIAO DIỆN khai báo (cOAPI, cSapModel, cFrameObj…). Đối tượng COM của ETABS
    /// không mang kiểu .NET riêng nên mọi lời gọi phải đi qua MethodInfo của giao diện.</summary>
    public sealed class DoiTuongOApi
    {
        public object O { get; }
        public Type Kieu { get; }
        public DoiTuongOApi(object o, Type kieu) { O = o; Kieu = kieu; }
        public override string ToString() => Kieu.Name;
    }

    /// <summary>Kết quả một lời gọi: mã trả về (0 = thành công theo quy ước CSI) và giá trị các tham số ref/out theo tên.</summary>
    public sealed class KetQuaGoi
    {
        public int Ma { get; set; }
        public object? GiaTri { get; set; }
        public string Ham { get; set; } = "";
        public Dictionary<string, object?> Ra { get; } = new(StringComparer.OrdinalIgnoreCase);
        public T Lay<T>(string ten)
        {
            if (!Ra.TryGetValue(ten, out var v) || v == null) return default!;
            if (v is T t) return t;
            if (typeof(T) == typeof(int) && v is Enum) return (T)(object)Convert.ToInt32(v, CultureInfo.InvariantCulture);
            return (T)Convert.ChangeType(v, typeof(T), CultureInfo.InvariantCulture);
        }
        public T[] Mang<T>(string ten)
        {
            if (!Ra.TryGetValue(ten, out var v) || v == null) return Array.Empty<T>();
            if (v is T[] t) return t;
            if (v is Array a) return a.Cast<object>().Select(x => x is T tt ? tt : (T)Convert.ChangeType(x is Enum ? Convert.ToInt32(x, CultureInfo.InvariantCulture) : x, typeof(T), CultureInfo.InvariantCulture)).ToArray();
            return Array.Empty<T>();
        }
    }

    /// <summary>Gọi hàm của thư viện ETABSv1 bằng phản chiếu, ghép tham số THEO TÊN (không phân biệt hoa thường) như tài liệu CSI OAPI.
    /// Tên hàm có thể ghi nhiều phương án "SetStories_2|SetStories": thử lần lượt, lấy hàm đầu tiên mà mọi tham số bắt buộc đều có giá trị.
    /// Tham số tuỳ chọn không cho thì lấy mặc định; tham số ref không cho thì truyền null / 0; số nguyên tự đổi sang kiểu enum của ETABS.
    /// Nhờ vậy cùng một mã chạy được với nhiều phiên bản ETABS (thứ tự tham số, tham số thêm ở cuối, hậu tố _1/_2 đổi theo bản).</summary>
    public static class PhanChieu
    {
        public static DoiTuongOApi Con(DoiTuongOApi d, string tenThuocTinh)
        {
            var p = TimThuocTinh(d.Kieu, tenThuocTinh)
                ?? throw new EtabsException($"Thư viện ETABS không có thuộc tính {d.Kieu.Name}.{tenThuocTinh}.");
            var v = p.GetValue(d.O) ?? throw new EtabsException($"{d.Kieu.Name}.{tenThuocTinh} trả về null.");
            return new DoiTuongOApi(v, p.PropertyType);
        }

        private static PropertyInfo? TimThuocTinh(Type t, string ten) =>
            t.GetProperty(ten) ?? t.GetInterfaces().Select(i => i.GetProperty(ten)).FirstOrDefault(p => p != null);

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, MethodInfo[]> _ham = new();
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<MethodInfo, ParameterInfo[]> _thamSo = new();

        private static IEnumerable<MethodInfo> HamCua(Type t) =>
            _ham.GetOrAdd(t, k => k.GetMethods().Concat(k.GetInterfaces().SelectMany(i => i.GetMethods())).ToArray());

        private static ParameterInfo[] TS(MethodInfo m) => _thamSo.GetOrAdd(m, k => k.GetParameters());

        public static bool CoHam(DoiTuongOApi d, string ten) => ten.Split('|').Any(n => HamCua(d.Kieu).Any(m => m.Name == n));

        /// <summary>Gọi hàm theo tên tham số. Ném <see cref="EtabsException"/> nếu không có phương án nào khớp.</summary>
        public static KetQuaGoi Goi(DoiTuongOApi d, string ten, params (string Ten, object? GiaTri)[] thamSo)
        {
            var cho = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var (k, v) in thamSo) cho[k] = v;
            var tatCa = HamCua(d.Kieu);
            foreach (var tenHam in ten.Split('|'))
            {
                MethodInfo? tot = null; object?[]? totArgs = null; int totDung = -1;
                foreach (var m in tatCa.Where(m => m.Name == tenHam))
                {
                    var ps = TS(m);
                    var args = new object?[ps.Length];
                    int dung = 0; bool duoc = true;
                    for (int i = 0; i < ps.Length && duoc; i++)
                    {
                        var p = ps[i];
                        var kieu = p.ParameterType.IsByRef ? p.ParameterType.GetElementType()! : p.ParameterType;
                        if (p.Name != null && cho.TryGetValue(p.Name, out var v)) { args[i] = Doi(v, kieu); dung++; }
                        else if (p.IsOptional) args[i] = p.HasDefaultValue ? Doi(p.DefaultValue, kieu) : Type.Missing;
                        else if (p.ParameterType.IsByRef) args[i] = kieu.IsValueType ? Activator.CreateInstance(kieu) : null;
                        else duoc = false;
                    }
                    if (duoc && dung > totDung) { tot = m; totArgs = args; totDung = dung; }
                }
                if (tot == null) continue;
                object? kq;
                try { kq = tot.Invoke(d.O, totArgs); }
                catch (TargetInvocationException ex) { throw new EtabsException($"{d.Kieu.Name}.{tenHam} báo lỗi: {ex.InnerException?.Message}", ex.InnerException); }
                var r = new KetQuaGoi { Ham = $"{d.Kieu.Name}.{tenHam}", GiaTri = kq, Ma = kq is int i0 ? i0 : 0 };
                var ps2 = TS(tot);
                for (int i = 0; i < ps2.Length; i++)
                    if (ps2[i].ParameterType.IsByRef && ps2[i].Name != null) r.Ra[ps2[i].Name!] = totArgs![i];
                return r;
            }
            var coSan = tatCa.Where(m => ten.Split('|').Contains(m.Name))
                .Select(m => $"{m.Name}({string.Join(", ", m.GetParameters().Select(p => (p.ParameterType.IsByRef ? "ref " : "") + p.Name + (p.IsOptional ? "?" : "")))})").ToList();
            throw new EtabsException(coSan.Count == 0
                ? $"Thư viện ETABS không có hàm {d.Kieu.Name}.{ten.Replace("|", " / ")} – phiên bản ETABS khác tài liệu, cần thêm tên thay thế trong OApiPhanChieu."
                : $"Không ghép được tham số cho {d.Kieu.Name}.{ten}: phần mềm cho [{string.Join(", ", cho.Keys)}], thư viện có {string.Join("; ", coSan)}.");
        }

        private static object? Doi(object? v, Type kieu)
        {
            if (v == null || v == DBNull.Value) return kieu.IsValueType ? Activator.CreateInstance(kieu) : null;
            if (kieu.IsInstanceOfType(v)) return v;
            if (kieu.IsEnum)
                return v is string s ? Enum.Parse(kieu, s, true) : Enum.ToObject(kieu, Convert.ToInt32(v, CultureInfo.InvariantCulture));
            if (kieu.IsArray && v is Array a)
            {
                var et = kieu.GetElementType()!;
                var b = Array.CreateInstance(et, a.Length);
                for (int i = 0; i < a.Length; i++) b.SetValue(Doi(a.GetValue(i), et), i);
                return b;
            }
            if (kieu == typeof(object)) return v;
            return Convert.ChangeType(v, kieu, CultureInfo.InvariantCulture);
        }
    }
}
