using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.UngDung.DongBo
{
    public sealed partial class PhanTichSuaTay
    {
        private static CongTrinh Chep(CongTrinh ct) => DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh ?? throw new InvalidOperationException("Không chép được phương án.");

        /// <summary>
        /// Đưa các chỗ sửa đang chọn vào một bản sao của mô hình, dựng lại và liệt kê những nét trong tệp CAD mà bản vẽ mới vẫn chưa thể hiện.
        /// Mô hình gốc và tệp CAD không bị đổi.
        /// </summary>
        public KetQuaDongBo Ap()
        {
            var kq = new KetQuaDongBo();
            var chon = ThayDoi.Where(t => t.Chon).ToList();
            var ct = Chep(_ct);
            ct.KienTruc ??= new KienTruc();
            // Các chỗ sửa của lần nhập trước được chuyển theo khi trục, cao độ đổi.
            var truc = chon.Where(t => t.Truc != null).Select(t => t.Truc!).ToList();
            var gocMoi = GocMoi(truc);
            if (truc.Count > 0 && !ApTruc(ct, truc, gocMoi, kq)) return kq;
            ApCaoDo(ct, chon.Where(t => t.CaoDo != null).Select(t => t.CaoDo!).ToList(), kq);
            bool doiKhung = truc.Count > 0 || chon.Any(t => t.CaoDo != null);
            if (truc.Count > 0) GiuOThang(ct);
            ApBuong(ct, chon.Where(t => t.Buong != null).Select(t => t.Buong!).ToList(), gocMoi);
            if (doiKhung && _ct.KienTruc?.SuaTay != null) ChuyenSuaTayCu(ct, gocMoi);
            ApVach(ct, chon.Where(t => t.Vach != null).Select(t => t.Vach!).ToList(), gocMoi, truc.Count > 0);

            var m1 = Dung(ct, kq); if (m1 == null) return kq;
            var st = ct.KienTruc.SuaTay ??= new SuaTayKhaiBao();
            ApCot(m1, st, chon.Where(t => t.Cot != null).Select(t => t.Cot!).ToList(), gocMoi, truc.Count > 0);
            // Dựng lại sau khi dời cột: cửa tự bố trí tránh cột nên có thể đã nhích theo.
            if (truc.Count > 0 || chon.Any(t => t.Cot != null)) { m1 = Dung(ct, kq); if (m1 == null) return kq; }
            ApCua(m1, st, chon.Where(t => t.Cua != null).Select(t => t.Cua!).ToList(), gocMoi, truc.Count > 0);
            if (st.Cua.Count == 0 && st.Cot.Count == 0 && st.OThang.Count == 0 && st.BuongThang.Count == 0) ct.KienTruc.SuaTay = null;

            var d = DungCt(ct);
            var cu = new HashSet<string>(DungCt(_ct).ThongBao.Select(t => t.NoiDung));
            kq.ThongBao.AddRange(d.ThongBao.Where(t => t.MucDo != MucDo.ThongTin && !cu.Contains(t.NoiDung)));
            if (!d.ThanhCong) return kq;
            kq.CongTrinh = ct;
            TimChuaHieu(d.MoHinh!, gocMoi, kq);
            return kq;
        }

        /// <summary>Phương án mang tiết diện, móng, cốt thép đã thiết kế mà chỗ sửa vừa nhận làm đổi khung hoặc tải: các số đó là của nhà cũ, phải tính lại. Cửa, vách ngăn không vào tải khung nên không cần.</summary>
        public bool CanThietKeLai(KetQuaDongBo kq) => kq.CongTrinh?.KetCau?.DaThietKe != null && ThayDoi.Any(t => t.Chon && (t.Truc != null || t.CaoDo != null || t.Cot != null || t.Buong != null));

        /// <summary>Thiết kế lại kết cấu theo hình mới, ghi thẳng vào <paramref name="kq"/>. Nhà lớn, nhiều tầng có thể mất vài phút.</summary>
        /// <returns>Kết quả để báo người dùng; null khi không cần tính lại.</returns>
        public string? ThietKeLai(KetQuaDongBo kq, Action<string>? log = null)
        {
            if (!CanThietKeLai(kq)) return null;
            log?.Invoke("Đang tính lại tiết diện, móng theo bản vẽ đã sửa…");
            string bao;
            if (MoHinhDaThietKe(kq.CongTrinh!, null) is { } moi && DungCt(moi.Ct).ThanhCong)
            {
                kq.CongTrinh = moi.Ct;
                bao = "Đã tính lại tiết diện khung, móng theo bản vẽ đã sửa; khối lượng, dự toán, tiến độ lấy theo kết quả mới.";
                if (moi.Dat) kq.GhiChu.Add(bao);
                else kq.ThongBao.CanhBao("ketCau", bao += " Còn cấu kiện KHÔNG ĐẠT (ví dụ nhịp quá lớn sau khi bỏ cột): xem lại chỗ sửa cột, trục.");
            }
            else kq.ThongBao.CanhBao("ketCau", bao = "Không tính lại được kết cấu sau khi sửa: tiết diện, móng vẫn là số của nhà trước khi sửa. Chạy lại thiết kế tiết diện trước khi dùng khối lượng, dự toán.");
            return bao;
        }

        /// <summary>Mô hình khi chỉ mới dời các trục đọc được từ bản vẽ, để biết phần nào tự đi theo trục; null khi không dời trục nào.</summary>
        private (MoHinhDaDung M, Diem2 Goc)? DungTheoTruc()
        {
            var truc = ThayDoi.Where(t => t.Truc != null).Select(t => t.Truc!).ToList();
            if (truc.Count == 0) return null;
            var ct = Chep(_ct); ct.KienTruc ??= new KienTruc();
            var goc = GocMoi(truc);
            if (!ApTruc(ct, truc, goc, new KetQuaDongBo())) return null;
            GiuOThang(ct);
            return Dung(ct, new KetQuaDongBo()) is { } m ? (m, goc) : null;
        }

        private static Diem2 GocMoi(List<ViecTruc> truc) =>
            new(truc.FirstOrDefault(v => v.T.Phuong == PhuongTruc.Ngang && v.T.ToaDo == 0)?.ToaDo ?? 0, truc.FirstOrDefault(v => v.T.Phuong == PhuongTruc.Doc && v.T.ToaDo == 0)?.ToaDo ?? 0);

        private static MoHinhDaDung? Dung(CongTrinh ct, KetQuaDongBo kq)
        {
            var d = DungCt(ct);
            if (d.ThanhCong) return d.MoHinh;
            kq.ThongBao.AddRange(d.ThongBao.Where(t => t.MucDo == MucDo.Loi));
            return null;
        }

        // ───────────── trục, cao độ ─────────────

        private bool ApTruc(CongTrinh ct, List<ViecTruc> viec, Diem2 goc, KetQuaDongBo kq)
        {
            var k = ct.KhoiNha;
            double Moi(Truc t) => (viec.FirstOrDefault(v => v.T == t)?.ToaDo ?? t.ToaDo) - (t.Phuong == PhuongTruc.Ngang ? goc.X : goc.Y);
            foreach (var phuong in new[] { PhuongTruc.Ngang, PhuongTruc.Doc })
            {
                if (viec.All(v => v.T.Phuong != phuong)) continue;
                var tatCa = (phuong == PhuongTruc.Ngang ? _m.LuoiTruc.TrucNgang : _m.LuoiTruc.TrucDoc).OrderBy(t => t.ToaDo).ToList();
                for (int i = 0; i + 1 < tatCa.Count; i++)
                    if (Moi(tatCa[i + 1]) - Moi(tatCa[i]) < 100)
                    {
                        kq.ThongBao.Loi("khoiNha", $"Trục {tatCa[i + 1].Ten} đã bị kéo trùng hoặc vượt qua trục {tatCa[i].Ten}. Bỏ chọn chỗ dời trục này hoặc sửa lại trên bản vẽ.");
                        return false;
                    }
                var chinh = tatCa.Where(t => !t.LaTrucPhu).ToList();
                var buoc = Enumerable.Range(0, chinh.Count - 1).Select(i => Moi(chinh[i + 1]) - Moi(chinh[i])).ToList();
                // Nhịp cầu trục đi theo nhịp nhà, giữ khoảng cách từ tim ray tới trục.
                if (phuong == PhuongTruc.Doc)
                    foreach (var c in ct.CauTruc.Where(c => c.Nhip >= 1 && c.Nhip <= buoc.Count))
                        if (Math.Abs(c.NhipCauTruc + 2 * c.TimRayDenTruc - (chinh[c.Nhip].ToaDo - chinh[c.Nhip - 1].ToaDo)) <= 1) c.NhipCauTruc = Math.Round(buoc[c.Nhip - 1] - 2 * c.TimRayDenTruc);
                if (phuong == PhuongTruc.Ngang) { k.BuocCot = buoc; k.ChiaBuoc = null; } else { k.Nhip = buoc; k.ChieuRong = null; }
                // Trục phụ khai theo khoảng cách từ trục chính đứng trước.
                foreach (var nhom in k.TrucPhu.Where(t => t.Phuong == phuong).GroupBy(t => t.SauTruc))
                {
                    var c = chinh.FirstOrDefault(t => t.Ten == nhom.Key);
                    if (c == null) continue;
                    var phu = tatCa.Where(t => t.LaTrucPhu && t.ChiSoChinh == c.ChiSoChinh).ToList(); int j = 0;
                    foreach (var tp in nhom.OrderBy(t => t.KhoangCach)) { if (j < phu.Count && Math.Abs(phu[j].ToaDo - c.ToaDo - tp.KhoangCach) < 1) { tp.KhoangCach = Moi(phu[j]) - Moi(c); j++; } }
                }
            }
            bool Dung1()
            {
                var l = Dung(ct, new KetQuaDongBo())?.LuoiTruc;
                return l == null || _m.LuoiTruc.TrucNgang.Concat(_m.LuoiTruc.TrucDoc).All(t => l.Tim(t.Ten) is Truc n && Math.Abs(n.ToaDo - Moi(t)) < 1);
            }
            // Nhập theo phủ bì tường thì phần mềm lùi trục biên thêm một lần nữa: chuyển sang nhập theo tim trục.
            if (!Dung1() && k.BaoChe.TinhPhuBi) { k.BaoChe.TinhPhuBi = false; kq.GhiChu.Add("Kích thước nhà chuyển sang nhập theo tim trục biên, vì khoảng cách trục lấy từ bản vẽ."); }
            if (goc.DoDai > 1)
            {
                foreach (var v in ct.KienTruc!.VachNgan.Where(v => v.Truc == null)) { Doi(v.Dau, goc); Doi(v.Cuoi, goc); }
                kq.GhiChu.Add("Trục 1 hoặc trục A đã dời nên gốc toạ độ dời theo; cửa, cột, vách sửa tay đã được chuyển, các khai báo khác theo toạ độ (nếu có) anh kiểm tra lại.");
            }
            return true;
        }

        private static void Doi(ToaDoKhaiBao? p, Diem2 goc) { if (p != null) { p.X -= goc.X; p.Y -= goc.Y; } }

        private void ApCaoDo(CongTrinh ct, List<ViecCaoDo> viec, KetQuaDongBo kq)
        {
            if (viec.Count == 0) return;
            foreach (var v in viec.Where(v => v.Ten == TenCaoDo.DinhCot)) ct.KhoiNha.CaoDoDinhCot = v.Z;
            var san = viec.Where(v => LaSanTang(v.Ten) != null).ToDictionary(v => LaSanTang(v.Ten)!.Value, v => v.Z);
            if (san.Count > 0 && ct.KhoiNha.NhieuTang is { } nt)
            {
                var z = Enumerable.Range(1, nt.SoTang).Select(t => san.TryGetValue(t, out var moi) ? moi : _ct.KhoiNha.NhieuTang!.CaoDoSan(t)).ToList();
                nt.ChieuCaoTang = Enumerable.Range(0, nt.SoTang - 1).Select(i => z[i + 1] - z[i]).ToList();
            }
            if (viec.FirstOrDefault(v => v.Ten == TenCaoDo.DinhMai) is { } mai)
            {
                double? Dinh(double doc) { ct.KhoiNha.DoDocMai = doc; return Dung(ct, new KetQuaDongBo())?.KienTruc.Mai.DinhMai; }
                double s0 = _ct.KhoiNha.DoDocMai, s1 = s0 + 1;
                double? f0 = Dinh(s0), f1 = Dinh(s1);
                for (int i = 0; i < 6 && f0 != null && f1 != null && Math.Abs(f1.Value - mai.Z) > 0.5 && Math.Abs(f1.Value - f0.Value) > 1e-6; i++)
                {
                    double s2 = s1 + (mai.Z - f1.Value) * (s1 - s0) / (f1.Value - f0.Value);
                    if (s2 <= 0 || s2 > 100) { f1 = null; break; }
                    s0 = s1; f0 = f1; s1 = s2; f1 = Dinh(s1);
                }
                if (f1 == null || Math.Abs(f1.Value - mai.Z) > 5)
                {
                    ct.KhoiNha.DoDocMai = _ct.KhoiNha.DoDocMai;
                    kq.ThongBao.CanhBao("khoiNha.doDocMai", $"Không tìm được độ dốc mái để đỉnh mái đạt cao độ {Mm(mai.Z)}; giữ độ dốc {_ct.KhoiNha.DoDocMai:0.##}%.");
                }
                else
                {
                    ct.KhoiNha.DoDocMai = Math.Round(s1, 4);
                    if (Math.Abs(s1 - _ct.KhoiNha.DoDocMai) > 0.001) kq.GhiChu.Add($"Độ dốc mái đổi từ {_ct.KhoiNha.DoDocMai:0.##}% thành {s1:0.##}% để đỉnh mái đúng cao độ trên bản vẽ.");
                }
            }
        }

        /// <summary>Kéo trục làm phần mềm muốn chuyển thang thoát nạn sang ô khác: giữ thang ở ô đang có trên bản vẽ.</summary>
        private void GiuOThang(CongTrinh ct)
        {
            if (_m.KienTruc.NhieuTang is not { Buong.Count: > 0 } nt) return;
            var cu = nt.Buong.Where(b => !b.LaThangMay).Select(b => b.TrucDau).ToList();
            var moi = Dung(ct, new KetQuaDongBo())?.KienTruc.NhieuTang?.Buong.Where(b => !b.LaThangMay).Select(b => b.TrucDau);
            if (moi != null && !cu.SequenceEqual(moi)) (ct.KienTruc!.SuaTay ??= new SuaTayKhaiBao()).OThang = cu;
        }

        /// <summary>Ghi đoạn dời vách buồng thang so với chỗ phần mềm đặt sau khi đã dời trục; vách đi theo trục thì không còn gì phải ghi.</summary>
        private void ApBuong(CongTrinh ct, List<ViecBuong> viec, Diem2 goc)
        {
            if (viec.Count == 0 || Dung(ct, new KetQuaDongBo()) is not { } m) return;
            var st = ct.KienTruc!.SuaTay ??= new SuaTayKhaiBao();
            foreach (var v in viec)
            {
                if (m.KienTruc.Tuong.FirstOrDefault(w => w.Ma == $"VT-{v.Ma}-{v.Vach}") is not { } w) continue;
                double d = v.Vach == 3 ? v.Tim - goc.Y - w.Dau.Y : v.Tim - goc.X - w.Dau.X;
                if (Math.Abs(d) <= 2) continue;
                var b = st.BuongThang.FirstOrDefault(q => q.Ma == v.Ma);
                if (b == null) st.BuongThang.Add(b = new SuaBuongThangKhaiBao { Ma = v.Ma });
                if (v.Vach == 1) b.Vach1 = Math.Round(b.Vach1 + d, 1); else if (v.Vach == 2) b.Vach2 = Math.Round(b.Vach2 + d, 1); else b.Vach3 = Math.Round(b.Vach3 + d, 1);
            }
            st.BuongThang.RemoveAll(b => Math.Abs(b.Vach1) <= 2 && Math.Abs(b.Vach2) <= 2 && Math.Abs(b.Vach3) <= 2);
        }

        /// <summary>Chỗ của một điểm sau khi lưới trục đổi: nằm giữa hai trục nào thì giãn theo hai trục đó.</summary>
        private static Diem2 TheoTruc(MoHinhDaDung a, MoHinhDaDung b, Diem2 p)
        {
            double Mot(IEnumerable<Truc> cu, double v)
            {
                var cap = cu.Select(t => (Cu: t.ToaDo, Moi: b.LuoiTruc.Tim(t.Ten)?.ToaDo)).Where(t => t.Moi != null).OrderBy(t => t.Cu).ToList();
                if (cap.Count == 0) return v;
                if (v <= cap[0].Cu) return v + cap[0].Moi!.Value - cap[0].Cu;
                for (int i = 0; i + 1 < cap.Count; i++)
                    if (v <= cap[i + 1].Cu) return cap[i].Moi!.Value + (v - cap[i].Cu) / Math.Max(1, cap[i + 1].Cu - cap[i].Cu) * (cap[i + 1].Moi!.Value - cap[i].Moi!.Value);
                return v + cap[cap.Count - 1].Moi!.Value - cap[cap.Count - 1].Cu;
            }
            return new Diem2(Mot(a.LuoiTruc.TrucNgang, p.X), Mot(a.LuoiTruc.TrucDoc, p.Y));
        }

        // ───────────── nối đối tượng giữa mô hình cũ và mô hình mới ─────────────

        private static CotDinhVi? CotTuongUng(MoHinhDaDung a, MoHinhDaDung b, CotDinhVi c)
        {
            bool Cung(CotDinhVi o) => o.Loai == c.Loai && o.TrucNgang == c.TrucNgang && o.TrucDoc == c.TrucDoc && o.TaiKheNhiet == c.TaiKheNhiet;
            var da = a.Cot.Where(Cung).ToList(); var db = b.Cot.Where(Cung).ToList();
            int i = da.IndexOf(c);
            return i >= 0 && da.Count == db.Count ? db[i] : db.OrderBy(o => Math.Abs(o.X - c.X) + Math.Abs(o.Y - c.Y)).FirstOrDefault();
        }

        private static CuaDinhVi? CuaTuongUng(MoHinhDaDung a, MoHinhDaDung b, CuaDinhVi c, HashSet<CuaDinhVi> daDung)
        {
            List<CuaDinhVi> Nhom(MoHinhDaDung m) => m.KienTruc.Cua.Where(o => o.Loai == c.Loai && o.Tang == c.Tang && o.Tuong?.Ma == c.Tuong?.Ma)
                .OrderBy(o => Math.Round(o.Tam.X / 20)).ThenBy(o => Math.Round(o.Tam.Y / 20)).ThenBy(o => o.CaoDoBau).ToList();
            var da = Nhom(a); var db = Nhom(b); int i = da.IndexOf(c);
            if (i >= 0 && da.Count == db.Count && !daDung.Contains(db[i])) return db[i];
            var cho = TheoTruc(a, b, c.Tam);
            return b.KienTruc.Cua.Where(o => o.Loai == c.Loai && o.Tang == c.Tang && !daDung.Contains(o) && (o.Tam - cho).DoDai < 1500).OrderBy(o => (o.Tam - cho).DoDai + Math.Abs(o.CaoDoBau - c.CaoDoBau)).FirstOrDefault();
        }

        /// <summary>Trục hoặc cao độ đổi làm cửa, cột tự bố trí đổi chỗ: tìm lại vị trí gốc của các chỗ sửa tay lần trước.</summary>
        private void ChuyenSuaTayCu(CongTrinh ct, Diem2 goc)
        {
            var st = ct.KienTruc!.SuaTay!;
            var cu = Chep(_ct); cu.KienTruc!.SuaTay = new SuaTayKhaiBao { OThang = cu.KienTruc.SuaTay!.OThang, BuongThang = cu.KienTruc.SuaTay.BuongThang };
            var moi = Chep(ct); moi.KienTruc!.SuaTay = new SuaTayKhaiBao { OThang = st.OThang, BuongThang = st.BuongThang };
            var a = DungCt(cu).MoHinh; var b = DungCt(moi).MoHinh;
            if (a == null || b == null) return;
            foreach (var s in st.Cot)
            {
                Doi(s.Moi, goc);
                if (s.Goc == null) continue;
                var c = a.Cot.FirstOrDefault(o => Math.Abs(o.X - s.Goc.X) <= ApSuaTay.DungSai && Math.Abs(o.Y - s.Goc.Y) <= ApSuaTay.DungSai);
                if (c != null && CotTuongUng(a, b, c) is { } n) s.Goc = new ToaDoKhaiBao { X = n.X, Y = n.Y };
                else Doi(s.Goc, goc);
            }
            var daDung = new HashSet<CuaDinhVi>();
            foreach (var s in st.Cua)
            {
                if (s.Moi != null) { s.Moi.X -= goc.X; s.Moi.Y -= goc.Y; }
                if (s.Goc is not { } g) continue;
                var c = a.KienTruc.Cua.Where(o => o.Loai == g.Loai && o.Tang == g.Tang && Math.Abs(o.Tam.X - g.X) <= ApSuaTay.DungSai && Math.Abs(o.Tam.Y - g.Y) <= ApSuaTay.DungSai).OrderBy(o => Math.Abs(o.CaoDoBau - g.Bau)).FirstOrDefault();
                if (c != null && CuaTuongUng(a, b, c, daDung) is { } n) { daDung.Add(n); s.Goc = Doc(n); }
                else { g.X -= goc.X; g.Y -= goc.Y; }
            }
        }

        // ───────────── vách, cột, cửa ─────────────

        private void ApVach(CongTrinh ct, List<ViecVach> viec, Diem2 goc, bool doiTruc)
        {
            _cuaKhaiDoi.Clear();
            if (viec.Count == 0) return;
            var ds = ct.KienTruc!.VachNgan;
            // Vách khai theo trục tự đi theo khi trục dời: đã đúng chỗ thì giữ nguyên khai báo, cửa trên vách vẫn bám trục.
            var m = doiTruc && viec.Any(v => v.Moi != null && v.ChiSo is int i && ds[i].Truc != null) ? Dung(ct, new KetQuaDongBo()) : null;
            bool DaTheoTruc(ViecVach v)
            {
                if (v.Goc is not { } cu || m?.KienTruc.Tuong.FirstOrDefault(w => w.Nguon == $"kienTruc.vachNgan[{v.ChiSo}]") is not { } nay || nay.Ngang != cu.Ngang) return false;
                (double Tim, double A, double B) Doc(TuongDinhVi w) => w.Ngang ? (w.Dau.Y, Math.Min(w.Dau.X, w.Cuoi.X), Math.Max(w.Dau.X, w.Cuoi.X)) : (w.Dau.X, Math.Min(w.Dau.Y, w.Cuoi.Y), Math.Max(w.Dau.Y, w.Cuoi.Y));
                var (t0, a0, b0) = Doc(cu); var (t1, a1, b1) = Doc(nay); double gt = cu.Ngang ? goc.Y : goc.X, gd = cu.Ngang ? goc.X : goc.Y;
                return Math.Abs(t0 + v.DoiTim - gt - t1) <= 3 && Math.Abs(a0 + v.DoiA - gd - a1) <= 3 && Math.Abs(b0 + v.DoiB - gd - b1) <= 3;
            }
            viec = viec.Where(v => v.Moi == null || !DaTheoTruc(v)).ToList();
            GoCuaKhaiTheoVach(ct, viec, goc);
            foreach (var v in viec.Where(v => v.Moi != null))
            {
                var m0 = v.Moi!;
                var moi = new VachNganKhaiBao { Dau = new ToaDoKhaiBao { X = m0.Dau!.X - goc.X, Y = m0.Dau.Y - goc.Y }, Cuoi = new ToaDoKhaiBao { X = m0.Cuoi!.X - goc.X, Y = m0.Cuoi.Y - goc.Y }, Loai = m0.Loai, Day = m0.Day, Cao = m0.Cao, Tang = m0.Tang, VatLieu = m0.VatLieu };
                if (v.ChiSo is int i) ds[i] = moi; else ds.Add(moi);
            }
            foreach (var i in viec.Where(v => v.Moi == null).Select(v => v.ChiSo!.Value).OrderByDescending(i => i)) ds.RemoveAt(i);
        }

        /// <summary>Cửa khai theo trục của một vách mà vách đó vừa rời trục hoặc bị xoá: chuyển thành cửa theo toạ độ đi cùng vách, hoặc bỏ.</summary>
        private void GoCuaKhaiTheoVach(CongTrinh ct, List<ViecVach> viec, Diem2 goc)
        {
            var kt = ct.KienTruc!; var bo = new SortedSet<int>();
            foreach (var v in viec.Where(v => v.ChiSo is int i && kt.VachNgan[i].Truc != null && v.Goc != null))
                for (int k = 0; k < kt.Cua.Count; k++)
                {
                    if (kt.Cua[k].Truc != kt.VachNgan[v.ChiSo!.Value].Truc || !v.Goc!.CoTang(kt.Cua[k].Tang)) continue;
                    var c = _m.KienTruc.Cua.FirstOrDefault(q => q.Nguon == $"kienTruc.cua[{k}]");
                    if (c != null && c.Tuong != v.Goc) continue; // cùng trục nhưng trên vách khác
                    bo.Add(k);
                    var st = kt.SuaTay ??= new SuaTayKhaiBao();
                    if (c == null)
                    {
                        // Cửa này đã sửa tay từ lần nhập trước: giữ chỗ đã sửa, không còn cửa gốc.
                        foreach (var s in st.Cua.Where(s => s.Goc is { } g && Math.Abs(v.Goc.KhoangCachPhapTuyen(new Diem2(g.X, g.Y))) <= v.Goc.Day).ToList())
                            if (s.Moi == null) st.Cua.Remove(s); else s.Goc = null;
                        continue;
                    }
                    if (v.Moi == null) continue;
                    var moi = Doc(c);
                    moi.X += (v.Goc.Ngang ? 0 : v.DoiTim) - goc.X; moi.Y += (v.Goc.Ngang ? v.DoiTim : 0) - goc.Y;
                    var them = new SuaCuaKhaiBao { Moi = moi }; st.Cua.Add(them); _cuaKhaiDoi[c] = them;
                }
            foreach (var k in bo.Reverse()) kt.Cua.RemoveAt(k);
        }

        /// <summary>Cửa khai theo trục đã chuyển thành cửa theo toạ độ trong lần áp dụng này.</summary>
        private readonly Dictionary<CuaDinhVi, SuaCuaKhaiBao> _cuaKhaiDoi = new();

        private void ApCot(MoHinhDaDung m1, SuaTayKhaiBao st, List<ViecCot> viec, Diem2 goc, bool doiTruc)
        {
            var bo = new List<SuaCotKhaiBao>();
            bool Trung(double x, double y, ToaDoKhaiBao q) => Math.Abs(x - q.X) <= 2 && Math.Abs(y - q.Y) <= 2;
            void Dat(CotDinhVi c1, ToaDoKhaiBao? moi)
            {
                if (moi != null && Trung(c1.X, c1.Y, moi)) return; // đã đúng chỗ nhờ dời trục
                var cu = st.Cot.FirstOrDefault(s => s.Moi != null && Trung(c1.X, c1.Y, s.Moi));
                if (cu == null) st.Cot.Add(new SuaCotKhaiBao { Goc = new ToaDoKhaiBao { X = c1.X, Y = c1.Y }, Moi = moi });
                else if (cu.Goc == null && moi == null) bo.Add(cu);
                else cu.Moi = moi;
            }
            if (doiTruc) viec = GiuCotHoi(m1, viec, goc, Dat);
            foreach (var v in viec)
            {
                ToaDoKhaiBao? moi = v.Moi is Diem2 p ? new ToaDoKhaiBao { X = p.X - goc.X, Y = p.Y - goc.Y } : null;
                if (v.Goc == null) { if (!m1.Cot.Any(c => Trung(c.X, c.Y, moi!))) st.Cot.Add(new SuaCotKhaiBao { Moi = moi }); continue; }
                if (CotTuongUng(_m, m1, v.Goc) is { } c1) Dat(c1, moi);
            }
            // Cột kéo về đúng chỗ tự bố trí thì không còn là chỗ sửa tay.
            st.Cot.RemoveAll(s => bo.Contains(s) || s.Goc != null && s.Moi != null && Math.Abs(s.Goc.X - s.Moi.X) <= 2 && Math.Abs(s.Goc.Y - s.Moi.Y) <= 2);
        }

        /// <summary>Kéo nhịp nhà thì phần mềm chia lại cột đầu hồi, có khi thêm bớt cột. Bản vẽ là căn cứ: cột đầu hồi đứng đúng chỗ, đúng số lượng trên bản vẽ.
        /// Trả về các việc còn lại (cột khác, và cột đầu hồi của trục không giữ được).</summary>
        private List<ViecCot> GiuCotHoi(MoHinhDaDung m1, List<ViecCot> viec, Diem2 goc, Action<CotDinhVi, ToaDoKhaiBao?> dat)
        {
            var xong = new HashSet<CotDinhVi>();
            foreach (var g in _m.Cot.Where(c => c.Loai == LoaiCot.Hoi).GroupBy(c => c.TrucNgang))
            {
                var nay = m1.Cot.Where(c => c.Loai == LoaiCot.Hoi && c.TrucNgang == g.Key).ToList();
                var ve = g.Select(c => viec.FirstOrDefault(v => v.Goc == c) is { } v ? v.Moi : new Diem2(c.X, c.Y)).Where(p => p != null).Select(p => p!.Value - goc).ToList();
                // Chỉ dời ký hiệu trục mà để cột lại chỗ cũ: cột không còn nằm trên đầu hồi, để phần mềm tự đặt.
                if (nay.Count == 0 || ve.Any(p => Math.Abs(p.X - nay[0].X) > 300)) continue;
                foreach (var c in g) xong.Add(c);
                var con = nay.ToList(); var daGhep = new List<Diem2>();
                foreach (var (p, c) in ve.SelectMany(p => nay.Select(c => (p, c))).OrderBy(t => Math.Abs(t.p.Y - t.c.Y)))
                    if (con.Contains(c) && ve.Contains(p) && !daGhep.Contains(p)) { con.Remove(c); daGhep.Add(p); dat(c, new ToaDoKhaiBao { X = p.X, Y = p.Y }); }
                foreach (var c in con) dat(c, null);
                viec = viec.Concat(ve.Where(p => !daGhep.Contains(p)).Select(p => new ViecCot { Moi = p + goc })).ToList();
            }
            return viec.Where(v => v.Goc == null || !xong.Contains(v.Goc)).ToList();
        }

        private static CuaSuaTay Doc(CuaDinhVi c) => new()
        {
            Loai = c.Loai, Tang = c.Tang, X = Math.Round(c.Tam.X, 1), Y = Math.Round(c.Tam.Y, 1), Rong = c.Rong, Cao = c.Cao, Bau = c.CaoDoBau, HuongMo = c.HuongMo, BanLe = c.BanLe, VatLieu = c.VatLieu, SoCanh = c.SoCanh, ChatLieu = c.ChatLieu, SoO = c.SoO,
        };

        private static bool Giong(CuaSuaTay a, CuaSuaTay b) => a.Loai == b.Loai && a.Tang == b.Tang && a.HuongMo == b.HuongMo && a.BanLe == b.BanLe && a.SoCanh == b.SoCanh && a.ChatLieu == b.ChatLieu && a.SoO == b.SoO
            && !Khac(a.X, b.X) && !Khac(a.Y, b.Y) && !Khac(a.Rong, b.Rong) && !Khac(a.Cao, b.Cao) && !Khac(a.Bau, b.Bau);

        private void ApCua(MoHinhDaDung m1, SuaTayKhaiBao st, List<ViecCua> viec, Diem2 goc, bool doiTruc)
        {
            var bo = new List<SuaCuaKhaiBao>(); var daDung = new HashSet<CuaDinhVi>();
            // Dời trục thì phần mềm chia lại cửa trên cả mặt tường. Ở tầng người dùng có dời cửa, bản vẽ là căn cứ: cửa nào không động tới cũng phải đứng yên như trên bản vẽ.
            var tang = new HashSet<int>(viec.Where(v => v.Goc != null && !v.Xoa).Select(v => v.Goc!.Tang));
            if (doiTruc)
                viec.AddRange(_m.KienTruc.Cua.Where(c => c.Loai != LoaiCua.CuaTroi && tang.Contains(c.Tang) && ThayDoi.All(t => t.Cua?.Goc != c)).Select(c => new ViecCua { Goc = c, X = c.Tam.X, Y = c.Tam.Y }).ToList());
            var muc = st.Cua.ToList(); // chỉ số trong Nguon của cửa tính theo danh sách lúc dựng m1
            foreach (var v in viec)
            {
                if (v.Goc == null)
                {
                    var loai = v.Loai!.Value;
                    var them = new CuaSuaTay
                    {
                        Loai = loai, Tang = v.Tang, X = v.X!.Value - goc.X, Y = v.Y!.Value - goc.Y, Rong = v.Rong!.Value, Cao = v.Cao!.Value, Bau = Math.Round(v.Z!.Value - CotTang(_m, v.Tang)),
                        HuongMo = v.HuongMo ?? HuongMoCua.VaoTrong, BanLe = v.BanLe ?? BanLeCua.Trai, VatLieu = v.Mau?.VatLieu, SoCanh = v.Mau?.SoCanh, ChatLieu = v.Mau?.ChatLieu, SoO = v.Mau?.SoO,
                    };
                    st.Cua.Add(new SuaCuaKhaiBao { Moi = them });
                    continue;
                }
                if (_cuaKhaiDoi.TryGetValue(v.Goc, out var khai))
                {
                    if (m1.KienTruc.Cua.FirstOrDefault(q => q.Nguon == $"kienTruc.suaTay.cua[{muc.IndexOf(khai)}]") is { } daDat) daDung.Add(daDat);
                    if (v.Xoa) bo.Add(khai); else khai.Moi = Sua(khai.Moi!, v);
                    continue;
                }
                var c1 = CuaTuongUng(_m, m1, v.Goc, daDung);
                if (c1 == null)
                {
                    // Dời trục, vách làm phần mềm bố trí lại và bỏ cửa này, nhưng bản vẽ của người dùng vẫn có: đặt đúng chỗ trên bản vẽ.
                    if (!v.Xoa) { var g = Doc(v.Goc); var cho = TheoTruc(_m, m1, v.Goc.Tam); g.X = cho.X; g.Y = cho.Y; st.Cua.Add(new SuaCuaKhaiBao { Moi = Sua(g, v) }); }
                    continue;
                }
                daDung.Add(c1);
                CuaSuaTay? moi = null;
                if (!v.Xoa)
                {
                    moi = Sua(Doc(c1), v);
                    if (Giong(moi, Doc(c1))) continue;
                }
                var k = Regex.Match(c1.Nguon, @"^kienTruc\.suaTay\.cua\[(\d+)\]$");
                var cu = k.Success ? muc[int.Parse(k.Groups[1].Value)] : null;
                if (cu == null) st.Cua.Add(new SuaCuaKhaiBao { Goc = Doc(c1), Moi = moi });
                else if (cu.Goc == null && moi == null) bo.Add(cu);
                else cu.Moi = moi;
            }
            if (doiTruc) BoCuaTuThem();
            st.Cua.RemoveAll(s => bo.Contains(s) || s.Goc != null && s.Moi != null && Giong(s.Goc, s.Moi));

            CuaSuaTay Sua(CuaSuaTay moi, ViecCua v)
            {
                if (v.X is double x) moi.X = x - goc.X;
                if (v.Y is double y) moi.Y = y - goc.Y;
                moi.Rong = v.Rong ?? moi.Rong; moi.Cao = v.Cao ?? moi.Cao;
                if (v.Z is double z) moi.Bau = Math.Round(z - CotTang(m1, moi.Tang));
                moi.HuongMo = v.HuongMo ?? moi.HuongMo; moi.BanLe = v.BanLe ?? moi.BanLe;
                if (v.Loai is LoaiCua l && l != moi.Loai) { moi.Loai = l; moi.VatLieu = null; if (l != LoaiCua.CuaSo) moi.SoO = null; if (moi.SoCanh != null) moi.SoCanh = l == LoaiCua.CuaDi2Canh ? SoCanhCua.HaiCanh : l == LoaiCua.CuaDi1Canh ? SoCanhCua.MotCanh : null; if (v.Z == null && l is not (LoaiCua.CuaSo or LoaiCua.Louver)) moi.Bau = 0; }
                return moi;
            }

            // Dời trục làm phần mềm tự thêm cửa ở chỗ bản vẽ không có.
            void BoCuaTuThem()
            {
                foreach (var c in m1.KienTruc.Cua.Where(c => c.Loai != LoaiCua.CuaTroi && tang.Contains(c.Tang) && !daDung.Contains(c) && !c.Nguon.Contains("suaTay")))
                    st.Cua.Add(new SuaCuaKhaiBao { Goc = Doc(c) });
            }
        }

        // ───────────── nét chưa hiểu ─────────────

        private void TimChuaHieu(MoHinhDaDung m2, Diem2 goc, KetQuaDongBo kq)
        {
            kq.ChuaHieu.AddRange(_chuaHieuSan);
            var to = _cachVe(m2);
            var maCua = new HashSet<string>(_m.KienTruc.Cua.Concat(m2.KienTruc.Cua).Select(c => c.Ma));
            foreach (var h in _hinh)
            {
                var t = h.ChiSo < to.Count ? to[h.ChiSo] : null;
                var net = t == null ? new List<NetCad>() : NetPhanMem.Doi(t.ThucThe.Where(x => !x.ThuocKhungTen), _chuan);
                // Gốc 1-A dời thì hình vẽ lại lệch đúng đoạn đó so với tệp.
                var r = TayPhai(h);
                var doi = h.Doi + (LaMatBang(h) ? new Diem(goc.X, goc.Y) : new Diem(goc.Nhan(r), 0));
                var theoKhoa = net.GroupBy(n => n.Khoa).ToDictionary(g => g.Key, g => g.ToList());
                bool Co(NetCad n, Diem d) => theoKhoa.TryGetValue(n.Khoa, out var l) && l.Any(x => Math.Abs(x.Neo.X + d.X - n.Neo.X) <= DoHinh.SaiSo && Math.Abs(x.Neo.Y + d.Y - n.Neo.Y) <= DoHinh.SaiSo);
                foreach (var g in _tuongTuDong.Where(q => q.H == h).GroupBy(q => q.W.Ma))
                {
                    var tuong = net.Where(n => n.Nguon?.DoiTuong is TuongDinhVi w && w.Ma == g.Key).ToList();
                    if (tuong.Count == 0 || !tuong.All(n => h.NetTep.Any(b => b.Khoa == n.Khoa && Math.Abs(n.Neo.X + doi.X - b.Neo.X) <= DoHinh.SaiSo && Math.Abs(n.Neo.Y + doi.Y - b.Neo.Y) <= DoHinh.SaiSo))) kq.ChuaHieu.Add(g.First().Net);
                }
                var con = h.Moi.Where(n => !_daHieu.Contains(n) && !Co(n, doi)).ToList();
                var mat = h.Mat.Where(n => n.Loai != LoaiNet.Khoi && n.Nguon?.DoiTuong == null && Co(n, new Diem(0, 0))).ToList();

                // Bảng ghi chú, ký hiệu khác hẳn (tệp xuất từ phiên bản hoặc cấu hình khác): không so từng dòng.
                var bang = h.NetPm.Where(n => n.Nguon!.ThuocBang).ToList();
                if (bang.Count > 0 && h.Mat.Count(n => n.Nguon!.ThuocBang) > 0.15 * bang.Count)
                {
                    var o = bang.Select(n => n.Bao).Aggregate((a, b) => a.Gop(b)); double le = 0.12 * o.Cao;
                    int truoc = con.Count;
                    mat.RemoveAll(n => n.Nguon!.ThuocBang);
                    con.RemoveAll(n => { var p = h.VeHinh(n.Bao.Tam); return p.X >= o.XMin - 100 && p.X <= o.XMax + 100 && p.Y >= o.YMin - le && p.Y <= o.YMax + le; });
                    if (con.Count < truoc) kq.GhiChu.Add($"{h.Ten}: bảng ghi chú, ký hiệu trong tệp khác bảng phần mềm vẽ, không so từng dòng.");
                }

                // Chữ: sửa nội dung tại chỗ, hoặc chỉ dời chỗ.
                var chuCu = h.Mat.Where(n => n.Loai == LoaiNet.Chu).ToList();
                foreach (var (a, b) in Ghep(h, chuCu, con.Where(n => n.Loai == LoaiNet.Chu), (a, b) => a.Chu == b.Chu)) con.Remove(b);
                foreach (var (a, b) in Ghep(h, chuCu, con.Where(n => n.Loai == LoaiNet.Chu), (a, b) => a.Chu != b.Chu && Cach(a.D[0], h.VeHinh(b.D[0])) < 2 * Math.Max(a.R, 1)))
                {
                    con.Remove(b); mat.Remove(a);
                    Them(b, $"chữ \"{Ngan(a.Chu)}\" sửa thành \"{Ngan(b.Chu)}\"");
                }
                con.RemoveAll(n => n.Loai == LoaiNet.Chu && maCua.Overlaps(n.Chu.Split('/')));
                // Kích thước không ghi đè chữ, nét tô: phần mềm tự ghi lại theo mô hình.
                con.RemoveAll(n => n.Loai == LoaiNet.To || n.Loai == LoaiNet.KichThuoc && n.Chu == "");
                mat.RemoveAll(n => n.Loai is LoaiNet.To or LoaiNet.KichThuoc or LoaiNet.Chu && chuCu.Contains(n) && h.NetTep.Any(b => b.Loai == LoaiNet.Chu && b.Chu == n.Chu && h.Moi.Contains(b)));
                foreach (var g in con.GroupBy(n => (n.Loai, n.Lop, n.Loai is LoaiNet.Chu or LoaiNet.KichThuoc or LoaiNet.Khoi ? n.Chu : "")))
                {
                    string sl = g.Count() > 1 ? $"{g.Count()} " : "";
                    Them(g.First(), g.Key.Loai switch
                    {
                        LoaiNet.Chu => $"{sl}chữ thêm \"{Ngan(g.Key.Item3)}\"", LoaiNet.KichThuoc => $"{sl}kích thước ghi tay \"{Ngan(g.Key.Item3)}\"", LoaiNet.Khoi => $"{sl}block \"{g.Key.Item3}\" thêm hoặc dời",
                        LoaiNet.Tron => $"{sl}đường tròn", LoaiNet.Cung => $"{sl}cung tròn", _ => $"{sl}nét vẽ thêm hoặc dời",
                    });
                }
                foreach (var g in mat.GroupBy(n => (n.Loai, n.Lop, n.Loai == LoaiNet.Chu ? n.Chu : "")))
                {
                    var n = g.First();
                    kq.ChuaHieu.Add(new NetChuaHieu { Hinh = h.Ten, Lop = n.Lop, X = Math.Round(n.Neo.X + h.Doi.X), Y = Math.Round(n.Neo.Y + h.Doi.Y), MoTa = (g.Count() > 1 ? $"{g.Count()} " : "") + (n.Loai == LoaiNet.Chu ? $"chữ \"{Ngan(n.Chu)}\"" : "nét") + " đã xoá hoặc dời trong CAD, bản vẽ xuất lại vẫn vẽ như cũ" });
                }
                void Them(NetCad n, string moTa) => kq.ChuaHieu.Add(new NetChuaHieu { Hinh = h.Ten, Lop = n.Lop, MoTa = moTa, X = Math.Round(n.Neo.X), Y = Math.Round(n.Neo.Y) });
            }
        }

        private static string Ngan(string s) { s = s.Replace("\n", " "); return s.Length > 60 ? s.Substring(0, 57) + "…" : s; }
    }
}
