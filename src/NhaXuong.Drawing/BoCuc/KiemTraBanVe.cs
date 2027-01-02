using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoCuc
{
    /// <summary>Tự kiểm tra trình bày: chữ không chồng chữ, chữ kích thước không đè đường kích thước/đầu trục khác, chữ không tràn ra ngoài khung.</summary>
    public static class KiemTraBanVe
    {
        private sealed record Vat(string MoTa, Hop Hop, int Nhom);

        /// <param name="khungNhin">Tờ là khung nhìn của bộ hồ sơ (không có khung giấy): "khung" là toàn bộ phạm vi tờ, không trừ lề.</param>
        public static List<string> KiemTra(ToBanVe to, ChuanBanVe chuan, bool khungNhin = false)
        {
            var loi = new List<string>();
            double ds = 0.2 * to.TyLe; // dung sai 0,2 mm trên giấy
            var vat = new List<Vat>();
            var duongKt = new List<(Diem A, Diem B, int Nhom)>();
            int nhom = 0;
            // Tờ còn ở "mm trình bày" (HeSoGiay khác 1): cỡ chữ kích thước đổi theo cùng hệ số.
            double caoKt = (to.CoChuKichThuoc / to.HeSoGiay ?? chuan.CoChu.KichThuoc) * to.TyLe;

            foreach (var t in to.ThucThe)
            {
                nhom++;
                switch (t)
                {
                    case Chu c when !string.IsNullOrWhiteSpace(c.NoiDung):
                        // Chữ trong khung tên/bảng được kẻ ô sẵn, vẫn kiểm tra chồng với nhau.
                        vat.Add(new Vat($"chữ \"{c.NoiDung}\"", DoDacChu.HopBao(c), c.VaiTro == VaiTroChu.DauTruc ? -1 : nhom));
                        break;
                    case DuongTron d when d.Lop == "KT-DAUTRUC":
                        vat.Add(new Vat($"đầu trục tại {d.Tam}", new Hop(d.Tam.X - d.BanKinh, d.Tam.Y - d.BanKinh, d.Tam.X + d.BanKinh, d.Tam.Y + d.BanKinh), -1));
                        break;
                    case ChenKhoi { ThuocTinh: not null } dt:
                        double rt = chuan.DauTruc.BanKinh * chuan.HeSoGiay * dt.TyLe;
                        vat.Add(new Vat($"đầu trục tại {dt.ViTri}", new Hop(dt.ViTri.X - rt, dt.ViTri.Y - rt, dt.ViTri.X + rt, dt.ViTri.Y + rt), -1));
                        break;
                    case KichThuocThang k:
                        vat.Add(new Vat($"kích thước {k.ChuHienThi}", DoDacChu.HopChuKichThuoc(k, caoKt), nhom));
                        var p = k.DiemDuongKichThuoc;
                        if (k.Goc == 0) duongKt.Add((new Diem(Math.Min(k.Diem1.X, k.Diem2.X), p.Y), new Diem(Math.Max(k.Diem1.X, k.Diem2.X), p.Y), nhom));
                        else duongKt.Add((new Diem(p.X, Math.Min(k.Diem1.Y, k.Diem2.Y)), new Diem(p.X, Math.Max(k.Diem1.Y, k.Diem2.Y)), nhom));
                        break;
                }
            }

            // Chữ trùng chữ (bỏ qua cặp vòng tròn đầu trục – tên trục của chính nó, cùng nhóm -1 thì so tâm).
            for (int i = 0; i < vat.Count; i++)
                for (int j = i + 1; j < vat.Count; j++)
                {
                    var a = vat[i]; var b = vat[j];
                    if (a.Nhom == -1 && b.Nhom == -1)
                    {
                        // vòng đầu trục và chữ bên trong nó: cho phép khi tâm trùng nhau
                        var d = a.Hop.Tam - b.Hop.Tam;
                        if (d.DoDai < 0.5 * to.TyLe) continue;
                    }
                    if (a.Hop.Cat(b.Hop, ds)) loi.Add($"Chồng nhau: {a.MoTa} và {b.MoTa}");
                }

            // Chữ kích thước đè đường kích thước của chuỗi khác.
            foreach (var v in vat.Where(v => v.MoTa.StartsWith("kích thước")))
                foreach (var dk in duongKt.Where(d => d.Nhom != v.Nhom))
                    if (v.Hop.No(-ds).CatDoan(dk.A, dk.B)) { loi.Add($"Chữ {v.MoTa} đè lên đường kích thước khác"); break; }

            // Mọi chữ phải nằm trong khung bản vẽ.
            var le = khungNhin ? new LeGiay { Trai = 0, Phai = 0, Tren = 0, Duoi = 0 } : chuan.Le;
            var khung = new Hop(to.GocGiay.X + le.Trai * to.TyLe, to.GocGiay.Y + le.Duoi * to.TyLe,
                to.GocGiay.X + (to.RongGiay - le.Phai) * to.TyLe, to.GocGiay.Y + (to.CaoGiay - le.Tren) * to.TyLe);
            // Hatch: biên phải khép kín, có diện tích, không tự cắt (tứ giác), nằm trong khung.
            foreach (var h in to.ThucThe.OfType<ToMau>())
            {
                var b = h.Bien;
                double dt = 0;
                for (int i = 0; i < b.Count; i++) { var p = b[i]; var q = b[(i + 1) % b.Count]; dt += p.X * q.Y - q.X * p.Y; }
                if (b.Count < 3 || Math.Abs(dt) / 2 < 1e-6) { loi.Add($"Hatch lớp {h.Lop} có biên suy biến tại {b.FirstOrDefault()}"); continue; }
                var hb = Hop.BaoQuanh(b);
                if (hb.XMin < khung.XMin || hb.YMin < khung.YMin || hb.XMax > khung.XMax || hb.YMax > khung.YMax)
                    loi.Add($"Hatch lớp {h.Lop} tràn khung tại {b[0]}");
                if (h.Mau != MauToMau.Dac && !MauVatLieu.Co(h.Mau) && h.TyLeMau < 0.3 * to.TyLe)
                    loi.Add($"Hatch lớp {h.Lop} nét quá dày đặc ({h.TyLeMau / to.TyLe:0.00} mm trên giấy) tại {b[0]}");
            }

            // Mặt đứng/mặt cắt: đường dóng cao độ, đường dẫn ghi chú không đè chữ của nhóm khác.
            var chuNhom = to.ThucThe.OfType<Chu>().Where(c => !string.IsNullOrWhiteSpace(c.NoiDung)).Select(c => (Hop: DoDacChu.HopBao(c).No(-ds), c.Nhom, c.NoiDung)).ToList();
            foreach (var d in to.ThucThe.OfType<DuongThang>().Where(d => d.Lop is "KT-COTCAO" or "KT-COTCAO-DAN" or "KT-GHICHU" or "KT-RAM" or "KT-CHITIET"))
                foreach (var c in chuNhom)
                    if ((d.Nhom == null || d.Nhom != c.Nhom) && c.Hop.CatDoan(d.Dau, d.Cuoi))
                    { loi.Add($"Đường {(d.Lop == "KT-GHICHU" ? "dẫn ghi chú" : d.Lop == "KT-CHITIET" ? "ký hiệu chi tiết" : "cao độ")} tại {d.Dau}–{d.Cuoi} đè chữ \"{c.NoiDung}\""); }

            // Gạch ngang của đường dẫn không chạm dấu tiếng Việt của chính ghi chú đó, chữ ghi chú không dài quá một dòng gọn.
            var chuDan = to.ThucThe.OfType<Chu>().Where(c => c.Nhom != null && !string.IsNullOrWhiteSpace(c.NoiDung)).ToLookup(c => c.Nhom!);
            foreach (var d in to.ThucThe.OfType<DuongThang>().Where(d => d.Lop is "KT-GHICHU" or "KC-GHICHU" && d.Nhom != null))
                foreach (var c in chuDan[d.Nhom!])
                    if (DoDacChu.HopBao(c).CatDoan(d.Dau, d.Cuoi)) loi.Add($"Đường dẫn ghi chú chạm chữ \"{c.NoiDung}\" của nó");

            // Hatch vật liệu mặt đứng: không chồng nhau và không phủ lên lỗ cửa.
            var hatchMd = to.ThucThe.OfType<ToMau>().Where(h => !h.DaTachRoi && (h.Lop.StartsWith("KT-MD-") && h.Lop != CauHinh.MauMatNgoai.Lop || h.Lop == "KT-MC-HATCH")).Select(h => (h, Hop.BaoQuanh(h.Bien))).ToList();
            var loCua = to.ThucThe.OfType<DaTuyen>().Where(p => p.Lop == "KT-MD-CUA" && p.Kin).Select(p => (p, Hop.BaoQuanh(p.Dinh))).ToList();
            foreach (var ck in to.ThucThe.OfType<ChenKhoi>().Where(k => k.TenKhoi.StartsWith(BanVe.HinhDungCoSo.KhoiCuaDung) && to.Khoi.ContainsKey(k.TenKhoi)))
            {
                var kc = to.Khoi[ck.TenKhoi];
                var hc = new Hop(ck.ViTri.X, ck.ViTri.Y, ck.ViTri.X + kc.RongX, ck.ViTri.Y + kc.CaoY);
                loCua.Add((new DaTuyen("KT-MD-CUA", DaGiac.TuHop(hc), true), hc));
            }
            double dsH = 0.1 * to.TyLe;
            for (int i = 0; i < hatchMd.Count; i++)
            {
                var (hi, bi) = hatchMd[i];
                for (int j = i + 1; j < hatchMd.Count; j++)
                {
                    var (hj, bj) = hatchMd[j];
                    if (bi.Cat(bj, dsH) && DaGiac.Chong(hi.Bien, hj.Bien, dsH)) loi.Add($"Hatch {hi.Lop} chồng lên hatch {hj.Lop} tại {bi.Tam}");
                }
                if (!MauVatLieu.Co(hi.Mau) && !hi.TruocCua) // sàn bị cắt nằm trước cửa nhìn thấy phía sau là đúng
                foreach (var (pc, bc) in loCua)
                    if (bi.Cat(bc, dsH) && DaGiac.Chong(hi.Bien, pc.Dinh, dsH)) loi.Add($"Hatch {hi.Lop} phủ lên lỗ cửa tại {bc.Tam}");
            }

            foreach (var v in vat)
                if (v.Hop.XMin < khung.XMin || v.Hop.YMin < khung.YMin || v.Hop.XMax > khung.XMax || v.Hop.YMax > khung.YMax)
                    loi.Add($"Tràn khung: {v.MoTa}");
            return loi.Distinct().ToList();
        }
    }
}
