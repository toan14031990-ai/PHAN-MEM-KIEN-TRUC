using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using NhaXuong.Revit.KeHoach;

namespace NhaXuong.Revit
{
    /// <summary>Family đã chọn cho một nhóm: family Revit + ánh xạ khoá kích thước → tên tham số.</summary>
    internal sealed class FamilyDaChon
    {
        public Family Family { get; init; } = null!;
        public Dictionary<string, string> ThamSo { get; init; } = new();
        public UngVienFamily? UngVien { get; init; }
        public string Nguon { get; init; } = "";
        public double XoayThem => UngVien?.XoayThem ?? 0;
    }

    /// <summary>Tìm family theo cấu hình: family đã nạp theo tên → tệp .rfa (thư mục công ty, thư viện Revit) → family đã nạp cùng category có đủ tham số.
    /// Gọi trong transaction đang mở (LoadFamily sửa tài liệu).</summary>
    internal sealed class KhoFamily
    {
        private readonly Document _doc;
        private readonly CauHinhFamily _ch;
        private readonly NhatKy _nk;
        private readonly IEnumerable<string> _thuMucThem;
        private List<string>? _tep;
        private readonly Dictionary<NhomFamily, FamilyDaChon?> _cache = new();

        public KhoFamily(Document doc, CauHinhFamily ch, NhatKy nk, IEnumerable<string>? thuMucThem = null)
        {
            _doc = doc; _ch = ch; _nk = nk; _thuMucThem = thuMucThem ?? Array.Empty<string>();
        }

        public static BuiltInCategory DanhMuc(NhomFamily n) => ChonFamily.DanhMuc(n) switch
        {
            DanhMucRevit.CotKetCau => BuiltInCategory.OST_StructuralColumns,
            DanhMucRevit.MongKetCau => BuiltInCategory.OST_StructuralFoundation,
            DanhMucRevit.Cua => BuiltInCategory.OST_Doors,
            DanhMucRevit.CuaSo => BuiltInCategory.OST_Windows,
            DanhMucRevit.ThietBiVeSinh => BuiltInCategory.OST_PlumbingFixtures,
            _ => BuiltInCategory.OST_StructuralFraming,
        };

        private static bool LaCua(NhomFamily n) => ChonFamily.DanhMuc(n) is DanhMucRevit.Cua or DanhMucRevit.CuaSo;
        private static bool LaThietBi(NhomFamily n) => ChonFamily.DanhMuc(n) == DanhMucRevit.ThietBiVeSinh;

        /// <summary>Tệp .rfa trong thư mục công ty trước, thư viện Revit sau (giữ thứ tự để family công ty thắng khi trùng tên).</summary>
        private List<string> TepDaQuet()
        {
            if (_tep != null) return _tep;
            _tep = new List<string>();
            foreach (var d in _ch.ThuMucFamilyCongTy.Concat(_ch.ThuMucThuVienRevit).Concat(_thuMucThem).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var thuMuc = Environment.ExpandEnvironmentVariables(d);
                if (!Directory.Exists(thuMuc)) continue;
                try { _tep.AddRange(Directory.EnumerateFiles(thuMuc, "*.rfa", SearchOption.AllDirectories)); }
                catch (Exception ex) { _nk.Ghi($"Không quét được thư mục family {thuMuc}: {ex.Message}"); }
            }
            _nk.Ghi($"Đã quét {_tep.Count} tệp .rfa trong thư mục family công ty / thư viện Revit.");
            return _tep;
        }

        private IEnumerable<Family> FamilyDaNap() => new FilteredElementCollector(_doc).OfClass(typeof(Family)).Cast<Family>();

        private static bool DungDanhMuc(Family f, NhomFamily n) => f.FamilyCategory != null && f.FamilyCategory.Id.Value == (long)DanhMuc(n);

        public static IEnumerable<string> ThamSoLoai(Document doc, Family f)
        {
            var id = f.GetFamilySymbolIds().FirstOrDefault();
            if (id == null || id == ElementId.InvalidElementId) return Array.Empty<string>();
            var sym = (FamilySymbol)doc.GetElement(id);
            return sym.Parameters.Cast<Parameter>().Where(p => p.StorageType == StorageType.Double).Select(p => p.Definition.Name).ToList();
        }

        /// <summary>Thép / bê tông của family đúng với nhóm (dùng khi lấy family đã nạp bất kỳ, tránh cột BTCT lấy nhầm family thép).</summary>
        private static bool DungVatLieu(Family f, NhomFamily n)
        {
            var vl = f.StructuralMaterialType;
            if (vl == StructuralMaterialType.Undefined) return true;
            bool btct = n is NhomFamily.CotBtct or NhomFamily.DamBtct or NhomFamily.MongDon or NhomFamily.CocTron;
            return btct ? vl == StructuralMaterialType.Concrete || vl == StructuralMaterialType.PrecastConcrete : vl == StructuralMaterialType.Steel;
        }

        private Family? NapTep(string tep)
        {
            try
            {
                var ten = Path.GetFileNameWithoutExtension(tep);
                var co = FamilyDaNap().FirstOrDefault(f => string.Equals(f.Name, ten, StringComparison.OrdinalIgnoreCase));
                if (co != null) return co;
                if (_doc.LoadFamily(tep, new LuaChonNapFamily(), out Family f)) { _nk.Ghi($"Nạp family {tep}"); return f; }
            }
            catch (Exception ex) { _nk.Ghi($"Không nạp được {tep}: {ex.Message}"); }
            return null;
        }

        public FamilyDaChon? Chon(NhomFamily n)
        {
            if (_cache.TryGetValue(n, out var c)) return c;
            c = ChonMoi(n);
            _cache[n] = c;
            _nk.Ghi(c == null
                ? $"[{n}] không có family phù hợp → " + (LaCua(n) ? "khoét lỗ tường" : LaThietBi(n) ? "hình khối DirectShape (Plumbing Fixtures)" : _ch.HinhKhoiDuPhong ? "hình khối DirectShape đúng tiết diện" : "bỏ qua")
                : $"[{n}] dùng family '{c.Family.Name}' ({c.Nguon}); tham số: {string.Join(", ", c.ThamSo.Select(k => k.Key + "→" + k.Value))}");
            return c;
        }

        private FamilyDaChon? ChonMoi(NhomFamily n)
        {
            bool batBuoc = !LaCua(n);
            foreach (var uv in ChonFamily.UngVien(_ch, n))
            {
                Family? f = FamilyDaNap().FirstOrDefault(x => ChonFamily.Khop(uv, x.Name));
                string nguon = "đã nạp trong dự án";
                if (f == null)
                {
                    var tep = ChonFamily.TimTep(uv, TepDaQuet());
                    if (tep == null || !File.Exists(tep)) continue;
                    f = NapTep(tep);
                    nguon = uv.Nguon.Length > 0 ? $"{uv.Nguon}: {tep}" : tep;
                }
                if (f == null) continue;
                if (!DungDanhMuc(f, n)) { _nk.Ghi($"[{n}] bỏ '{f.Name}': sai category ({f.FamilyCategory?.Name})."); continue; }
                var thieu = new List<string>();
                var ts = ChonFamily.AnhXaThamSo(_ch, uv, n, ThamSoLoai(_doc, f), thieu);
                if (ts == null && batBuoc) { _nk.Ghi($"[{n}] bỏ '{f.Name}': thiếu tham số {string.Join(", ", thieu)} (khai báo 'thamSo' trong nhaxuong_revit.json)."); continue; }
                var tsCua = ts ?? ChonFamily.AnhXaMotPhan(_ch, uv, n, ThamSoLoai(_doc, f));
                if (ts == null)
                {
                    // Cửa: thử tên gần đúng (Door Width, Opening Height…); còn thiếu thì add-in thử tham số instance khi đặt cửa.
                    foreach (var k in thieu.ToList())
                        if (ChonFamily.ThamSoGanDung(ThamSoLoai(_doc, f), k) is { } g) { tsCua[k] = g; thieu.Remove(k); }
                    _nk.Ghi(thieu.Count == 0
                        ? $"[{n}] '{f.Name}': rộng / cao theo tên gần đúng ({string.Join(", ", tsCua.Select(x => x.Key + "→" + x.Value))})."
                        : $"[{n}] '{f.Name}' không có tham số loại {string.Join(", ", thieu)}; sẽ thử tham số instance khi đặt cửa. Tham số loại có: {string.Join(", ", ThamSoLoai(_doc, f))}.");
                }
                return new FamilyDaChon { Family = f, ThamSo = tsCua, UngVien = uv, Nguon = nguon };
            }
            // Thiết bị vệ sinh không lấy family đã nạp bất kỳ (dễ lấy nhầm chậu rửa thay xí bệt): chỉ theo danh sách cấu hình.
            if (_ch.DungFamilyDaNapCungLoai && ChonFamily.ChoPhepFamilyDaNap(n))
                foreach (var f in FamilyDaNap().Where(f => DungDanhMuc(f, n) && DungVatLieu(f, n)).OrderBy(f => f.Name))
                {
                    var ts = ChonFamily.AnhXaThamSo(_ch, null, n, ThamSoLoai(_doc, f));
                    if (ts != null) return new FamilyDaChon { Family = f, ThamSo = ts, Nguon = "family đã nạp cùng loại" };
                }
            return null;
        }

        /// <summary>Lấy (hoặc nhân bản) loại tên <paramref name="tenLoai"/> trong family và đặt kích thước (mm).</summary>
        public FamilySymbol LayLoai(FamilyDaChon fc, LoaiRevit l)
        {
            var ds = fc.Family.GetFamilySymbolIds().Select(id => (FamilySymbol)_doc.GetElement(id)).ToList();
            var sym = ds.FirstOrDefault(s => s.Name == l.TenLoai) ?? (FamilySymbol)ds[0].Duplicate(l.TenLoai);
            foreach (var (khoa, ten) in fc.ThamSo)
            {
                if (!l.KichThuoc.TryGetValue(khoa, out var mm) || mm <= 0) continue;
                var p = sym.LookupParameter(ten);
                if (p == null || p.IsReadOnly || p.StorageType != StorageType.Double) { _nk.Ghi($"Loại {l.TenLoai}: không đặt được tham số '{ten}' (chỉ đọc hoặc theo công thức)."); continue; }
                p.Set(DonVi.Ft(mm));
            }
            if (!sym.IsActive) sym.Activate();
            return sym;
        }

        private sealed class LuaChonNapFamily : IFamilyLoadOptions
        {
            public bool OnFamilyFound(bool familyInUse, out bool overwriteParameterValues) { overwriteParameterValues = false; return true; }
            public bool OnSharedFamilyFound(Family sharedFamily, bool familyInUse, out FamilySource source, out bool overwriteParameterValues)
            { source = FamilySource.Family; overwriteParameterValues = false; return true; }
        }
    }
}
