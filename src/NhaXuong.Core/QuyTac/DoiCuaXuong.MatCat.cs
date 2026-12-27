using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Thêm, dời, đổi hướng nhìn, xoá mặt cắt trên mặt bằng. A-A và B-B luôn có; chưa dời thì phần mềm tự chọn chỗ.</summary>
    public static partial class DoiCuaXuong
    {
        /// <summary>Hai đường cắt cùng phương phải cách nhau ít nhất chừng này để ký hiệu trên mặt bằng không chồng nhau, mm.</summary>
        private const double CachHaiMatCat = 2000;

        /// <summary>Mặt cắt do người dùng thêm (C-C, D-D…), khác hai mặt cắt tự có.</summary>
        public static bool LaMatCatThem(string ten) => ten != "A-A" && ten != "B-B";

        /// <summary>Người dùng đã đặt mặt cắt này ở chỗ riêng, không để phần mềm tự chọn chỗ.</summary>
        public static bool DaDatMatCat(CongTrinh ct, string ten) => ct.KienTruc?.MatCat.Any(d => d.Ten == ten && d.TuTruc != "") == true;

        /// <summary>Chỗ đường cắt sẽ nằm khi con trỏ ở <paramref name="p"/>: tròn 50 mm, né cột, không ra sát tường bao; null khi con trỏ ở ngoài phạm vi nhà.</summary>
        public static ChoTha? ChoMatCat(MoHinhDaDung m, bool ngang, Diem2 p)
        {
            const double vuot = 3000, mep = 500, ra = 1500;
            double dai = ngang ? m.LuoiTruc.ChieuDai : m.LuoiTruc.ChieuRong, day = ngang ? m.LuoiTruc.ChieuRong : m.LuoiTruc.ChieuDai, t = ngang ? p.X : p.Y;
            if (t < -vuot || t > dai + vuot) return null;
            t = Math.Max(mep, Math.Min(dai - mep, Math.Round(t / 50) * 50));
            var cam = m.Cot.Select(q => (Tam: ngang ? q.X : q.Y, Nua: (ngang ? q.KichThuocX : q.KichThuocY) / 2 + 200)).Select(q => (A: q.Tam - q.Nua, B: q.Tam + q.Nua)).ToList();
            bool Trong(double x) => x >= mep - 1 && x <= dai - mep + 1 && !cam.Any(k => x > k.A + 0.5 && x < k.B - 0.5);
            var duoc = cam.SelectMany(k => new[] { Math.Floor(k.A / 50) * 50, Math.Ceiling(k.B / 50) * 50 }).Append(t).Where(Trong).OrderBy(x => Math.Abs(x - t)).ToList();
            if (duoc.Count == 0) return null;
            double s = duoc[0];
            return new ChoTha(null, ngang ? new Hinh4(s, -ra, s, day + ra) : new Hinh4(-ra, s, day + ra, s), null, s);
        }

        /// <summary>Như <see cref="ChoMatCat"/> cho mặt cắt mới: con trỏ còn phải ở trên hình mặt bằng nhà, không phải trên hình khác cùng tờ.</summary>
        public static ChoTha? ChoMatCatMoi(MoHinhDaDung m, bool ngang, Diem2 p) =>
            new Hinh4(0, 0, m.LuoiTruc.ChieuDai, m.LuoiTruc.ChieuRong).Chua(p, 3000) ? ChoMatCat(m, ngang, p) : null;

        /// <summary>Ghi chỗ cắt theo trục đầu gian, để đổi kích thước nhà thì đường cắt vẫn theo gian.</summary>
        private static (string TuTruc, double Cach, string Ten) GianCat(MoHinhDaDung m, bool ngang, double s)
        {
            var t = TrucGian(m, ngang);
            int i = Math.Max(0, Math.Min(t.Count - 2, t.FindLastIndex(x => x.ToaDo <= s)));
            return (t[i].Ten, Math.Round(s - t[i].ToaDo), $"gian {t[i].Ten}–{t[i + 1].Ten}, cách trục {t[i].Ten}: {s - t[i].ToaDo:0} mm");
        }

        private static string? VuongMatCat(MoHinhDaDung m, bool ngang, double s, string? tru) =>
            m.KienTruc.MatCat.FirstOrDefault(c => c.Ten != tru && c.CatNgang == ngang && Math.Abs(c.ToaDo - s) < CachHaiMatCat) is { } g
                ? $"chỗ này sát mặt cắt {g.Ten} quá (cách {Math.Abs(g.ToaDo - s):0} mm, cần ít nhất {CachHaiMatCat:0} mm)" : null;

        /// <summary>Tên cho mặt cắt mới: chữ cái đầu tiên từ C chưa dùng; null khi đã dùng hết.</summary>
        private static string? TenMatCatMoi(CongTrinh ct) =>
            Enumerable.Range('C', 'Z' - 'C' + 1).Select(c => $"{(char)c}-{(char)c}").FirstOrDefault(t => ct.KienTruc?.MatCat.Any(d => d.Ten == t) != true);

        /// <summary>Thêm một mặt cắt đi qua điểm <paramref name="p"/>, nhìn về phía phần nhà dài hơn.</summary>
        public static KetQuaDoiCua ThemMatCat(CongTrinh ct, MoHinhDaDung m, bool ngang, Diem2 p)
        {
            if (ChoMatCatMoi(m, ngang, p) is not { } cho) return new KetQuaDoiCua(false, "Đường cắt phải đi qua nhà. Chưa thêm mặt cắt.");
            if (VuongMatCat(m, ngang, cho.S, null) is { } vuong) return new KetQuaDoiCua(false, $"Chưa thêm mặt cắt: {vuong}.");
            if (TenMatCatMoi(ct) is not { } ten) return new KetQuaDoiCua(false, "Đã dùng hết tên mặt cắt từ C-C đến Z-Z. Xoá bớt mặt cắt không cần rồi thêm lại.");
            var (tu, cach, noi) = GianCat(m, ngang, cho.S);
            int nhin = cho.S <= (ngang ? m.LuoiTruc.ChieuDai : m.LuoiTruc.ChieuRong) / 2 ? 1 : -1;
            (ct.KienTruc ??= new KienTruc()).MatCat.Add(new MatCatKhaiBao { Ten = ten, CatNgang = ngang, TuTruc = tu, Cach = cach, HuongNhin = nhin });
            return new KetQuaDoiCua(true, $"Đã thêm mặt cắt {ten} ({(ngang ? "cắt ngang nhà" : "cắt dọc nhà")}) ở {noi}. Bấm vào ký hiệu {ten[0]} trên mặt bằng để đổi hướng nhìn hoặc xoá.");
        }

        private static KetQuaDoiCua DoiMatCat(CongTrinh ct, MoHinhDaDung m, MatCatKyHieu c, double s)
        {
            if (Math.Abs(c.ToaDo - s) < 1) return new KetQuaDoiCua(true, "");
            if (VuongMatCat(m, c.CatNgang, s, c.Ten) is { } vuong) return new KetQuaDoiCua(false, $"Không dời được mặt cắt {c.Ten}: {vuong}. Đường cắt giữ ở chỗ cũ.");
            var k = KhaiMatCat(ct, c); string noi;
            (k.TuTruc, k.Cach, noi) = GianCat(m, c.CatNgang, s);
            k.HuongNhin ??= c.HuongNhin;
            return new KetQuaDoiCua(true, $"Đã dời mặt cắt {c.Ten} tới {noi}.");
        }

        private static MatCatKhaiBao KhaiMatCat(CongTrinh ct, MatCatKyHieu c)
        {
            var ds = (ct.KienTruc ??= new KienTruc()).MatCat;
            var k = ds.FirstOrDefault(d => d.Ten == c.Ten);
            if (k == null) ds.Add(k = new MatCatKhaiBao { Ten = c.Ten, CatNgang = c.CatNgang });
            return k;
        }

        /// <summary>Quay hướng nhìn của mặt cắt sang phía ngược lại; chỗ cắt giữ nguyên.</summary>
        public static KetQuaDoiCua DoiHuongNhin(CongTrinh ct, MatCatKyHieu c)
        {
            KhaiMatCat(ct, c).HuongNhin = -c.HuongNhin;
            return new KetQuaDoiCua(true, $"Mặt cắt {c.Ten} đã đổi sang nhìn phía ngược lại.");
        }

        /// <summary>Xoá mặt cắt đã thêm; với A-A, B-B thì trả về chỗ phần mềm tự chọn.</summary>
        public static KetQuaDoiCua BoMatCat(CongTrinh ct, string ten)
        {
            bool co = ct.KienTruc?.MatCat.RemoveAll(d => d.Ten == ten) > 0;
            return new KetQuaDoiCua(true, !co ? "" : LaMatCatThem(ten) ? $"Đã xoá mặt cắt {ten}." : $"Mặt cắt {ten} đã về chỗ phần mềm tự chọn.");
        }
    }
}
