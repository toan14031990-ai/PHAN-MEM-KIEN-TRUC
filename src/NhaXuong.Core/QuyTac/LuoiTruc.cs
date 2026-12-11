using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Một trục định vị. Trục ngang (1, 2…) nằm ở hoành độ X; trục dọc (A, B…) nằm ở tung độ Y. Gốc toạ độ tại giao 1-A, mm.</summary>
    public sealed record Truc(string Ten, PhuongTruc Phuong, double ToaDo, bool LaTrucPhu, int ChiSoChinh);

    public sealed class LuoiTruc
    {
        public List<Truc> TrucNgang { get; } = new();
        public List<Truc> TrucDoc { get; } = new();

        public IEnumerable<Truc> TrucNgangChinh => TrucNgang.Where(t => !t.LaTrucPhu);
        public IEnumerable<Truc> TrucDocChinh => TrucDoc.Where(t => !t.LaTrucPhu);
        public double ChieuDai => TrucNgang.Max(t => t.ToaDo) - TrucNgang.Min(t => t.ToaDo);
        public double ChieuRong => TrucDoc.Max(t => t.ToaDo) - TrucDoc.Min(t => t.ToaDo);

        public Truc? Tim(string ten) =>
            TrucNgang.FirstOrDefault(t => t.Ten == ten) ?? TrucDoc.FirstOrDefault(t => t.Ten == ten);

        /// <summary>Dựng lưới từ danh sách bước (theo X), nhịp (theo Y) và trục phụ. Trục phụ không hợp lệ bị bỏ qua (đã báo ở bước kiểm tra).</summary>
        public static LuoiTruc Dung(IReadOnlyList<double> buoc, IReadOnlyList<double> nhip, IEnumerable<TrucPhu>? trucPhu = null)
        {
            var l = new LuoiTruc();
            double x = 0;
            l.TrucNgang.Add(new Truc(DatTenTruc.TrucNgang(0), PhuongTruc.Ngang, 0, false, 0));
            for (int i = 0; i < buoc.Count; i++) { x += buoc[i]; l.TrucNgang.Add(new Truc(DatTenTruc.TrucNgang(i + 1), PhuongTruc.Ngang, x, false, i + 1)); }
            double y = 0;
            l.TrucDoc.Add(new Truc(DatTenTruc.TrucDoc(0), PhuongTruc.Doc, 0, false, 0));
            for (int j = 0; j < nhip.Count; j++) { y += nhip[j]; l.TrucDoc.Add(new Truc(DatTenTruc.TrucDoc(j + 1), PhuongTruc.Doc, y, false, j + 1)); }

            if (trucPhu != null)
            {
                foreach (var nhom in trucPhu.GroupBy(t => (t.Phuong, t.SauTruc)))
                {
                    var ds = nhom.Key.Phuong == PhuongTruc.Ngang ? l.TrucNgang : l.TrucDoc;
                    var chinh = ds.FirstOrDefault(t => !t.LaTrucPhu && t.Ten == nhom.Key.SauTruc);
                    if (chinh == null) continue;
                    var ke = ds.Where(t => !t.LaTrucPhu && t.ChiSoChinh == chinh.ChiSoChinh + 1).FirstOrDefault();
                    int thuTu = 0;
                    foreach (var tp in nhom.OrderBy(t => t.KhoangCach))
                    {
                        if (tp.KhoangCach <= 0 || (ke != null && chinh.ToaDo + tp.KhoangCach >= ke.ToaDo) || ke == null) continue;
                        thuTu++;
                        var ten = nhom.Key.Phuong == PhuongTruc.Ngang ? DatTenTruc.TrucPhuNgang(chinh.Ten, thuTu) : DatTenTruc.TrucPhuDoc(chinh.Ten, thuTu);
                        ds.Add(new Truc(ten, nhom.Key.Phuong, chinh.ToaDo + tp.KhoangCach, true, chinh.ChiSoChinh));
                    }
                }
            }
            l.TrucNgang.Sort((a, b) => a.ToaDo.CompareTo(b.ToaDo));
            l.TrucDoc.Sort((a, b) => a.ToaDo.CompareTo(b.ToaDo));
            return l;
        }
    }
}
