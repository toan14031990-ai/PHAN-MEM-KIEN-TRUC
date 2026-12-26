using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Autodesk.Revit.DB;

namespace NhaXuong.Revit
{
    /// <summary>Tham số chia sẻ NX_… (nhóm "NhaXuong") mang thuộc tính của mô hình lên từng phần tử Revit: mã, tên, ký hiệu, tầng,
    /// vật liệu, tiết diện, liên kết, mã cửa, chiều cao tường… Mỗi tên tham số có GUID cố định (MD5 của tên) nên mọi dự án dùng chung
    /// một bộ tham số, lập bảng thống kê / lọc / tag được và dựng lại không sinh tham số trùng.</summary>
    internal sealed class ThamSoChiaSe
    {
        public const string TenNhom = "NhaXuong";

        /// <summary>Category gắn tham số (instance).</summary>
        public static readonly BuiltInCategory[] DanhMucGan =
        {
            BuiltInCategory.OST_StructuralColumns, BuiltInCategory.OST_StructuralFraming, BuiltInCategory.OST_StructuralFoundation,
            BuiltInCategory.OST_Walls, BuiltInCategory.OST_Floors, BuiltInCategory.OST_Roofs, BuiltInCategory.OST_Doors, BuiltInCategory.OST_Windows,
            BuiltInCategory.OST_Stairs, BuiltInCategory.OST_StairsRailing, BuiltInCategory.OST_PlumbingFixtures, BuiltInCategory.OST_GenericModel,
            BuiltInCategory.OST_Rooms, BuiltInCategory.OST_Ceilings, BuiltInCategory.OST_LightingFixtures,
        };

        private readonly Document _doc;
        private readonly NhatKy _nk;
        private readonly Dictionary<string, Guid> _guid = new();

        public ThamSoChiaSe(Document doc, NhatKy nk) { _doc = doc; _nk = nk; }

        public int SoThamSo => _guid.Count;

        /// <summary>GUID tất định của tham số theo tên.</summary>
        public static Guid GuidCua(string ten)
        {
            using var md5 = MD5.Create();
            return new Guid(md5.ComputeHash(Encoding.UTF8.GetBytes("NhaXuong.ThamSo:" + ten)));
        }

        /// <summary>Tạo (nếu chưa có) và gắn các tham số vào dự án. Gọi trong transaction đang mở.</summary>
        public void ChuanBi(IEnumerable<string> tenThamSo)
        {
            var app = _doc.Application;
            string cu = app.SharedParametersFilename;
            string tep = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NhaXuong", "NhaXuong_ThamSoChiaSe.txt");
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(tep)!);
                if (!File.Exists(tep)) File.WriteAllText(tep, "", Encoding.Unicode);
                app.SharedParametersFilename = tep;
                var file = app.OpenSharedParameterFile() ?? throw new InvalidOperationException("không mở được tệp tham số chia sẻ " + tep);
                var nhom = file.Groups.get_Item(TenNhom) ?? file.Groups.Create(TenNhom);
                var cats = app.Create.NewCategorySet();
                foreach (var bic in DanhMucGan)
                {
                    var c = Category.GetCategory(_doc, bic);
                    if (c != null && c.AllowsBoundParameters) cats.Insert(c);
                }
                foreach (var ten in tenThamSo.Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal))
                {
                    try
                    {
                        var g = GuidCua(ten);
                        var def = nhom.Definitions.get_Item(ten) as ExternalDefinition;
                        if (def == null)
                        {
                            var tc = new ExternalDefinitionCreationOptions(ten, SpecTypeId.String.Text)
                            {
                                GUID = g, UserModifiable = true, Description = "Thuộc tính từ mô hình NhaXuong (" + ten.Substring(3) + ")",
                            };
                            def = (ExternalDefinition)nhom.Definitions.Create(tc);
                        }
                        var map = _doc.ParameterBindings;
                        if (map.Contains(def) && map.get_Item(def) is ElementBinding b)
                        {
                            foreach (Category c in cats) if (!b.Categories.Contains(c)) b.Categories.Insert(c);
                            map.ReInsert(def, b, GroupTypeId.IdentityData);
                        }
                        else map.Insert(def, app.Create.NewInstanceBinding(cats), GroupTypeId.IdentityData);
                        _guid[ten] = def.GUID;
                    }
                    catch (Exception ex) { _nk.Loi("Tham số NX", $"{ten}: {ex.Message}"); }
                }
                _nk.Ghi($"Tham số chia sẻ: {_guid.Count} tham số NX_… (tệp {tep}, nhóm '{TenNhom}', nhóm hiển thị Identity Data).");
            }
            finally
            {
                try { app.SharedParametersFilename = cu ?? ""; } catch { /* giữ tệp của người dùng */ }
            }
        }

        /// <summary>Ghi giá trị thuộc tính lên phần tử (bỏ qua tham số chưa gắn được hoặc chỉ đọc).</summary>
        public int Ghi(Element e, IReadOnlyDictionary<string, string>? tt)
        {
            if (tt == null) return 0;
            int n = 0;
            foreach (var kv in tt)
            {
                if (!_guid.TryGetValue(kv.Key, out var g)) continue;
                var p = e.get_Parameter(g);
                if (p == null || p.IsReadOnly || p.StorageType != StorageType.String) continue;
                if (p.Set(kv.Value)) n++;
            }
            return n;
        }
    }
}
