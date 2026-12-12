using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Đường chạy của một cầu trục dọc nhà: dầm cầu trục, ray từ X0 đến X1 (mm, theo trục ngang), chặn cuối ray ở hai đầu.</summary>
    public sealed class DoanChay
    {
        public double X0 { get; init; }
        public double X1 { get; init; }
        public string TrucDau { get; init; } = "";
        public string TrucCuoi { get; init; } = "";
        /// <summary>true: đầu đường chạy dừng giữa nhà (không phải trục hồi).</summary>
        public bool DungDau { get; init; }
        public bool DungCuoi { get; init; }
        /// <summary>Hoành độ mặt chặn cuối ray ở hai đầu (mặt tì của giảm chấn), mm.</summary>
        public double XChanDau { get; init; }
        public double XChanCuoi { get; init; }
        /// <summary>Phạm vi cầu trục có thể với tới theo phương dọc nhà (mút cầu trục khi tì vào chặn), mm.</summary>
        public double XVoiDau { get; init; }
        public double XVoiCuoi { get; init; }
        public bool SuotNha => !DungDau && !DungCuoi;
        /// <summary>Mô tả ngắn: "trục 4 – trục 13".</summary>
        public string MoTa => $"trục {TrucDau} – trục {TrucCuoi}";
        public bool Chua(double x, double dung = 1) => x >= X0 - dung && x <= X1 + dung;
    }

    /// <summary>
    /// Đường chạy cầu trục (mốc kiểm thử toàn quy trình): mặc định chạy suốt nhà; khai báo cauTruc.tuTrucNgang / denTrucNgang để dừng giữa nhà.
    /// Khi khối văn phòng ở đầu hồi nằm trong nhịp có cầu trục và cao hơn đường chạy, phần mềm tự cho ray dừng trước văn phòng
    /// và ghi lại vào tệp nhập (để mọi đầu ra – kết cấu, tải trọng, bản vẽ, ETABS, IFC, Revit, dự toán – đọc cùng một đường chạy).
    /// </summary>
    public static class DoanChayCauTruc
    {
        public static DoanChay Tinh(CauTruc c, LuoiTruc l, QuyTacCauTruc q)
        {
            var ngang = l.TrucNgangChinh.OrderBy(t => t.ToaDo).ToList();
            var dau = ngang.First(); var cuoi = ngang.Last();
            var a = (c.TuTrucNgang != null ? l.Tim(c.TuTrucNgang) : null) ?? dau;
            var b = (c.DenTrucNgang != null ? l.Tim(c.DenTrucNgang) : null) ?? cuoi;
            if (b.ToaDo < a.ToaDo) (a, b) = (b, a);
            bool dungDau = a.ToaDo > dau.ToaDo + 1, dungCuoi = b.ToaDo < cuoi.ToaDo - 1;
            var cc = q.ChanCuoiRay;
            double xc0 = a.ToaDo + (dungDau ? cc.LuiTaiVanPhong : cc.LuiTaiDauHoi);
            double xc1 = b.ToaDo - (dungCuoi ? cc.LuiTaiVanPhong : cc.LuiTaiDauHoi);
            return new DoanChay
            {
                X0 = a.ToaDo, X1 = b.ToaDo, TrucDau = a.Ten, TrucCuoi = b.Ten, DungDau = dungDau, DungCuoi = dungCuoi,
                XChanDau = xc0, XChanCuoi = xc1, XVoiDau = xc0 - cc.DoVuotCauTruc, XVoiCuoi = xc1 + cc.DoVuotCauTruc,
            };
        }

        /// <summary>Khối văn phòng có cao hơn mặt dưới dầm cầu trục (trừ khe hở) không – khi đó cầu trục không thể chạy qua phạm vi văn phòng.</summary>
        public static bool VanPhongVuong(CauTruc c, KhoiVanPhong vp, QuyTacCauTruc q) =>
            vp.CotNenTang1 + vp.TongChieuCao > c.CaoDoDinhRay - q.ChieuCaoRay - (c.DamCauTruc?.ChieuCao ?? 500) - q.KheHoDinhToiThieu;

        /// <summary>Khối văn phòng (theo trục dọc) có nằm trong nhịp của cầu trục không.</summary>
        public static bool VanPhongTrongNhip(CauTruc c, KhoiVanPhong vp, LuoiTruc l)
        {
            var doc = l.TrucDocChinh.OrderBy(t => t.ToaDo).ToList();
            if (c.Nhip < 1 || c.Nhip >= doc.Count) return false;
            double y0 = doc[c.Nhip - 1].ToaDo, y1 = doc[c.Nhip].ToaDo;
            var ta = l.Tim(vp.TuTrucDoc); var tb = l.Tim(vp.DenTrucDoc);
            if (ta == null || tb == null) return false;
            double v0 = Math.Min(ta.ToaDo, tb.ToaDo), v1 = Math.Max(ta.ToaDo, tb.ToaDo);
            return v1 > y0 + 1 && v0 < y1 - 1;
        }

        /// <summary>
        /// Tự cho đường chạy dừng trước khối văn phòng đầu hồi khi văn phòng nằm trong nhịp có cầu trục và cao hơn đường chạy.
        /// Chỉ áp dụng cho cầu trục chưa khai báo tuTrucNgang / denTrucNgang. Ghi kết quả vào <paramref name="ct"/>.
        /// </summary>
        public static void TuDong(CongTrinh ct, LuoiTruc l, QuyTacKienTruc qkt, DanhSachThongBao tb)
        {
            var vp = ct.KhoiVanPhong;
            if (vp == null) return;
            var ngang = l.TrucNgangChinh.OrderBy(t => t.ToaDo).ToList();
            var a = l.Tim(vp.TuTrucNgang); var b = l.Tim(vp.DenTrucNgang);
            if (a == null || b == null || ngang.Count < 2) return;
            if (b.ToaDo < a.ToaDo) (a, b) = (b, a);
            bool chamDau = a.ToaDo <= ngang[0].ToaDo + 1, chamCuoi = b.ToaDo >= ngang[ngang.Count - 1].ToaDo - 1;
            var q = qkt.CauTruc;
            for (int i = 0; i < ct.CauTruc.Count; i++)
            {
                var c = ct.CauTruc[i];
                if (c.TuTrucNgang != null || c.DenTrucNgang != null) continue;
                if (!VanPhongTrongNhip(c, vp, l) || !VanPhongVuong(c, vp, q)) continue;
                string p = $"cauTruc[{i}]";
                double dinhVp = vp.CotNenTang1 + vp.TongChieuCao;
                string ly = $"khối văn phòng {vp.SoTang} tầng (đỉnh {DinhDang.Met(dinhVp)}) cao hơn đường chạy cầu trục {c.SucNang:0.##} T nhịp {c.Nhip} (đỉnh ray {DinhDang.Met(c.CaoDoDinhRay)})";
                if (chamDau && !chamCuoi) c.TuTrucNgang = b.Ten;
                else if (chamCuoi && !chamDau) c.DenTrucNgang = a.Ten;
                else
                {
                    tb.CanhBao(p, $"Không tự cho ray dừng được: {ly} nhưng văn phòng {(chamDau ? "chiếm hết chiều dài nhà" : "nằm giữa nhà")}. Chuyển văn phòng về một đầu hồi, sang nhịp không có cầu trục, hoặc khai báo {p}.tuTrucNgang / denTrucNgang.");
                    continue;
                }
                var d = Tinh(c, l, q);
                tb.ThongTin(p, $"Đường chạy cầu trục dừng trước khối văn phòng: {ly}, nên dầm cầu trục và ray chạy {d.MoTa} " +
                    $"(ghi vào {p}.{(c.TuTrucNgang != null ? "tuTrucNgang" : "denTrucNgang")} = \"{c.TuTrucNgang ?? c.DenTrucNgang}\"); chặn cuối ray cách trục {(c.TuTrucNgang ?? c.DenTrucNgang)} " +
                    $"{DinhDang.Mm(q.ChanCuoiRay.LuiTaiVanPhong)}, mút cầu trục cách mặt văn phòng ≥ {DinhDang.Mm(q.ChanCuoiRay.LuiTaiVanPhong - q.ChanCuoiRay.DoVuotCauTruc)}.");
            }
        }

        /// <summary>Kiểm tra trục khai báo của đường chạy (gọi trong kiểm tra nhập liệu).</summary>
        public static void KiemTra(CongTrinh ct, LuoiTruc l, DanhSachThongBao tb)
        {
            var ngang = l.TrucNgangChinh.OrderBy(t => t.ToaDo).ToList();
            string ds = string.Join(", ", ngang.Select(t => t.Ten));
            for (int i = 0; i < ct.CauTruc.Count; i++)
            {
                var c = ct.CauTruc[i];
                string p = $"cauTruc[{i}]";
                Truc? a = null, b = null;
                if (c.TuTrucNgang != null && (a = ngang.FirstOrDefault(t => t.Ten == c.TuTrucNgang)) == null) tb.Loi(p + ".tuTrucNgang", $"Không có trục ngang chính '{c.TuTrucNgang}' ({ds}).");
                if (c.DenTrucNgang != null && (b = ngang.FirstOrDefault(t => t.Ten == c.DenTrucNgang)) == null) tb.Loi(p + ".denTrucNgang", $"Không có trục ngang chính '{c.DenTrucNgang}' ({ds}).");
                double x0 = a?.ToaDo ?? ngang[0].ToaDo, x1 = b?.ToaDo ?? ngang[ngang.Count - 1].ToaDo;
                if ((c.TuTrucNgang != null || c.DenTrucNgang != null) && x1 - x0 < 1)
                    tb.Loi(p + ".denTrucNgang", "Đường chạy cầu trục phải dài ít nhất một bước cột (trục kết thúc nằm sau trục bắt đầu).");
            }
        }
    }
}
