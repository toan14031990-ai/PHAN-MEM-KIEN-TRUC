using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.TrichChiTiet;

namespace NhaXuong.AutoCAD
{
    /// <summary>Cất và đọc <see cref="SoTrich"/> trong từ điển của tệp DWG; mỗi lần vẽ bộ hồ sơ là một mục.</summary>
    internal static class KhoSoTrich
    {
        private const string Ten = "NHAXUONG_TRICH";
        private const int DaiDoan = 250; // chuỗi trong Xrecord không quá 255 ký tự

        public static void Them(Database db, Transaction tr, SoTrich so)
        {
            var goc = (DBDictionary)tr.GetObject(db.NamedObjectsDictionaryId, OpenMode.ForRead);
            DBDictionary kho;
            if (goc.Contains(Ten)) kho = (DBDictionary)tr.GetObject(goc.GetAt(Ten), OpenMode.ForWrite);
            else { goc.UpgradeOpen(); kho = new DBDictionary(); goc.SetAt(Ten, kho); tr.AddNewlyCreatedDBObject(kho, true); }
            int n = 1; while (kho.Contains("BO_" + n)) n++;
            var x = new Xrecord { Data = Goi(so) };
            kho.SetAt("BO_" + n, x); tr.AddNewlyCreatedDBObject(x, true);
        }

        public static void Sua(Transaction tr, ObjectId id, SoTrich so) => ((Xrecord)tr.GetObject(id, OpenMode.ForWrite)).Data = Goi(so);

        /// <summary>Các bộ đã vẽ trong bản vẽ, bộ vẽ sau đứng trước.</summary>
        public static List<(ObjectId Id, SoTrich So)> Doc(Database db, Transaction tr)
        {
            var kq = new List<(ObjectId, SoTrich)>();
            var goc = (DBDictionary)tr.GetObject(db.NamedObjectsDictionaryId, OpenMode.ForRead);
            if (!goc.Contains(Ten)) return kq;
            foreach (var m in (DBDictionary)tr.GetObject(goc.GetAt(Ten), OpenMode.ForRead))
            {
                if (tr.GetObject(m.Value, OpenMode.ForRead) is not Xrecord x) continue;
                using var d = x.Data;
                if (d == null) continue;
                if (SoTrich.Mo(string.Concat(d.AsArray().Select(v => v.Value as string))) is { } so) kq.Add((m.Value, so));
            }
            kq.Reverse();
            return kq;
        }

        /// <summary>Vị trí hiện nay của nét có mã đã ghi; null nếu đã xoá.</summary>
        public static Diem? ViTri(Database db, Transaction tr, string ma)
        {
            if (!long.TryParse(ma, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var h) || !db.TryGetObjectId(new Handle(h), out var id) || id.IsNull || id.IsErased) return null;
            return BeMatAutoCad.ViTri(tr.GetObject(id, OpenMode.ForRead)) is { } p ? new Diem(p.X, p.Y) : null;
        }

        private static ResultBuffer Goi(SoTrich so)
        {
            string s = so.Dong(); var rb = new ResultBuffer();
            for (int i = 0; i < s.Length; i += DaiDoan) rb.Add(new TypedValue((int)DxfCode.Text, s.Substring(i, Math.Min(DaiDoan, s.Length - i))));
            return rb;
        }
    }
}
