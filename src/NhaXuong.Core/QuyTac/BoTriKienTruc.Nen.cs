using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    public sealed partial class BoTriKienTruc
    {
        /// <summary>Vỉa hè, rãnh quanh nhà, ram dốc tại cửa xe, lưới khe co giãn nền (trừ khối văn phòng).</summary>
        private void DungNen()
        {
            var n = _kt.Nen ?? new NenNgoaiNhaKhaiBao();
            var q = _q.NenNgoaiNha;
            var nen = new NenDinhVi
            {
                XMin = -bc, YMin = -bc, XMax = L + bc, YMax = B + bc,
                RongViaHe = n.RongViaHe ?? q.RongViaHe, RongRanh = n.RongRanh ?? q.RongRanh,
                CotNgoaiNha = n.CotNgoaiNha ?? q.CotNgoaiNha,
                KheCoGianX = n.KheCoGianX ?? q.KheCoGianX, KheCoGianY = n.KheCoGianY ?? q.KheCoGianY,
            };
            double sauRam = n.SauRam ?? q.SauRam, doDoc = n.DoDocRam ?? q.DoDocRam;
            foreach (var c in _kq.Cua.Where(c => c.Tang == 1 && c.LaCuaXe && c.Tuong?.Loai == LoaiTuong.BaoChe))
            {
                var w = c.Tuong!;
                double t0 = c.T - c.Rong / 2 - q.MoRongRam, t1 = c.T + c.Rong / 2 + q.MoRongRam;
                var a = w.MatNgoaiTai(t0); var b = w.MatNgoaiTai(t1);
                var ra = w.PhapTuyenTrong * (-sauRam);
                var giua = w.MatNgoaiTai(c.T);
                nen.Ram.Add(new RamDinhVi
                {
                    Bien = new List<Diem2> { a, b, b + ra, a + ra }, DoDoc = doDoc, Cua = c,
                    Tu = giua + ra * 0.85, Den = giua + ra * 0.2,
                });
            }
            // Khe co giãn nền: lưới đều từ trục 1/A, bỏ phần khối văn phòng.
            var vp = _kq.VanPhong;
            void Doan(bool theoX, double c, double a, double b)
            {
                var lo = new List<(double, double)>();
                if (vp is var (x0, y0, x1, y1))
                {
                    if (theoX && c > y0 - 1 && c < y1 + 1) lo.Add((x0 - a, x1 - a));
                    if (!theoX && c > x0 - 1 && c < x1 + 1) lo.Add((y0 - a, y1 - a));
                }
                foreach (var (p, r) in TuongDinhVi.CacDoanDac(b - a, lo))
                    nen.KheCoGian.Add(theoX ? (new Diem2(a + p, c), new Diem2(a + r, c)) : (new Diem2(c, a + p), new Diem2(c, a + r)));
            }
            if (nen.KheCoGianX > 0) for (double x = nen.KheCoGianX; x < L - 1; x += nen.KheCoGianX) Doan(false, x, 0, B);
            if (nen.KheCoGianY > 0) for (double y = nen.KheCoGianY; y < B - 1; y += nen.KheCoGianY) Doan(true, y, 0, L);
            _kq.Nen = nen;
        }

        /// <summary>Ký hiệu mặt cắt A-A (dọc nhà), B-B (ngang nhà) và bốn mặt đứng — để nối với bản vẽ mặt đứng, mặt cắt ở mốc 3.</summary>
        private void DungKyHieu()
        {
            var ngang = _l.TrucNgangChinh.ToList(); var doc = _l.TrucDocChinh.ToList();
            var buoc = Enumerable.Range(0, ngang.Count - 1).Select(i => (ngang[i].ToaDo + ngang[i + 1].ToaDo) / 2).ToList();
            // Mặt cắt ngang tránh buồng thang, lỗ sàn khi còn khoang khác.
            var lo = _kq.NhieuTang?.San.SelectMany(s => s.Lo).ToList() ?? new();
            double x = buoc.OrderBy(v => lo.Any(o => v > o.X0 - 1 && v < o.X1 + 1) ? 1 : 0).ThenBy(v => Math.Abs(v - 0.3 * L)).First();
            double y = Math.Round(0.3 * B / 100) * 100;
            if (_l.TrucDoc.Any(t => Math.Abs(t.ToaDo - y) < 500)) y += 1000;
            // Văn phòng ngoài xưởng: mặt cắt đi qua khối văn phòng (giữa một bước cột trong phạm vi văn phòng).
            if (_kq.VungVanPhong is { NgoaiXuong: true } vg)
            {
                if (vg.MatGhep is MatGhepVanPhong.MatTruoc or MatGhepVanPhong.MatSau)
                {
                    var trong = buoc.Where(v => v > vg.X0 + 1 && v < vg.X1 - 1).ToList();
                    if (trong.Count > 0) x = trong.OrderByDescending(v => Math.Abs(v - L / 2)).First(); // tránh giữa nhà (chỗ ghi tên mặt đứng)
                }
                else
                {
                    var ys = vg.TrucDoc.Select(t => t.ToaDo).OrderBy(v => v).ToList();
                    var giua = Enumerable.Range(0, Math.Max(0, ys.Count - 1)).Select(i => Math.Round((ys[i] + ys[i + 1]) / 2 / 100) * 100).ToList();
                    if (giua.Count > 0) y = giua.OrderBy(v => Math.Abs(v - (vg.Y0 + vg.Y1) / 2)).First();
                }
            }
            bool vpNgoai = _kq.VungVanPhong is { NgoaiXuong: true };
            y = ChonDuongCat(false, y, vpNgoai && _kq.VungVanPhong!.MatGhep is not (MatGhepVanPhong.MatTruoc or MatGhepVanPhong.MatSau), out bool quaThang);
            x = ChonDuongCat(true, x, vpNgoai && _kq.VungVanPhong!.MatGhep is MatGhepVanPhong.MatTruoc or MatGhepVanPhong.MatSau, out _);
            // Cắt dọc qua thang ở mặt sau nhà thì nhìn ngược lại, để thấy cả vế thang kia lẫn lòng nhà.
            _kq.MatCat.Add(new MatCatKyHieu("A-A", false, y, quaThang && y > B / 2 ? -1 : 1));
            _kq.MatCat.Add(new MatCatKyHieu("B-B", true, x, 1));
            ApMatCatKhaiBao();
            string a = doc[0].Ten, z = doc[doc.Count - 1].Ten, d1 = ngang[0].Ten, dn = ngang[ngang.Count - 1].Ten;
            if (_kt.DoiThangMai is { } tm && !(tm.SangTruc == a || tm.SangTruc == z ? ngang.Take(ngang.Count - 1) : tm.SangTruc == d1 || tm.SangTruc == dn ? doc.Take(doc.Count - 1) : doc.Take(0)).Any(t => t.Ten == tm.SangTuTruc))
                _tb.CanhBao("kienTruc.doiThangMai", $"Thang lên mái: nhà không còn gian bắt đầu từ trục {tm.SangTuTruc} trên mặt tường trục {tm.SangTruc}. Thang về góc nhà.");
            _kq.MatDung.Add(new MatDungKyHieu($"MẶT ĐỨNG TRỤC {d1}-{dn}", a, new Diem2(0, 1)));
            _kq.MatDung.Add(new MatDungKyHieu($"MẶT ĐỨNG TRỤC {dn}-{d1}", z, new Diem2(0, -1)));
            _kq.MatDung.Add(new MatDungKyHieu($"MẶT ĐỨNG TRỤC {z}-{a}", d1, new Diem2(1, 0)));
            _kq.MatDung.Add(new MatDungKyHieu($"MẶT ĐỨNG TRỤC {a}-{z}", dn, new Diem2(-1, 0)));
        }
    }
}
