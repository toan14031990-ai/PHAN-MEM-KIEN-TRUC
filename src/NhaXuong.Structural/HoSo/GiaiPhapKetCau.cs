using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.ThuyetMinh;
using static NhaXuong.Core.ThuyetMinh.TmChung;

namespace NhaXuong.Structural.HoSo
{
    /// <summary>Phần đầu tập thuyết minh kết cấu: căn cứ, thông số đầu vào, giải pháp khung, sàn, mái, móng, vật liệu.
    /// Tiết diện đọc từ mô hình đã thiết kế nên khớp bản vẽ kết cấu và các phần tính phía sau.</summary>
    internal static class GiaiPhapKetCau
    {
        public static void Them(TaiLieu t, KetQuaThietKeTongHop kq, MoHinhDaDung m)
        {
            var ct = m.CongTrinh;
            var kc = m.KetCau;
            t.NgatTrang();
            t.Muc(1, "CĂN CỨ VÀ GIẢI PHÁP KẾT CẤU");
            t.Muc(2, "Căn cứ thiết kế");
            CanCuThuyetMinh.MacDinh().In(t, PhanThuyetMinh.KetCau, m);

            t.Muc(2, "Thông số đầu vào");
            t.Doan(NguonTinh(m) + ".");
            var hang = new List<string[]>
            {
                new[] { "Kích thước theo trục", $"rộng {M(m.LuoiTruc.ChieuRong)} m, dài {M(m.LuoiTruc.ChieuDai)} m" },
                new[] { "Nhịp, bước cột", $"nhịp {ThuyetMinhKienTruc.Gom(ct.KhoiNha.Nhip)}; bước {ThuyetMinhKienTruc.Gom(m.BuocCot)}" },
                new[] { "Cao độ đỉnh cột, độ dốc mái", $"{CaoDo(m.KienTruc.Mai.CaoDoDinhCot)}; {S(m.KienTruc.Mai.DoDoc)}%" },
                new[] { "Vùng gió, địa hình", $"{ct.ThongTin.DiaDiem.VungGio}, địa hình {ct.ThongTin.DiaDiem.DangDiaHinh}" },
            };
            if (m.KienTruc.NhieuTang is { } nt) hang.Add(new[] { "Sàn tầng", $"{nt.SoTang - 1} sàn, hoạt tải {S(nt.HoatTaiSan)} kN/m²{(ct.KhoiNha.NhieuTang?.HoatTaiSan == null ? " (giá trị mặc định, thay bằng tải dây chuyền thật)" : "")}" });
            foreach (var c in ct.CauTruc) hang.Add(new[] { "Cầu trục", $"nhịp {c.Nhip}: {c.SoLuong} chiếc {S(c.SucNang)} tấn, đỉnh ray {CaoDo(c.CaoDoDinhRay)}" });
            hang.Add(new[] { "Nền, móng", ct.ChuTheoNha(MoTaMong(m)) });
            t.Bang(new[] { "Thông số", "Giá trị" }, hang, "THÔNG SỐ DÙNG ĐỂ TÍNH", new double[] { 32, 68 });

            t.Muc(2, "Giải pháp phần thân");
            bool thep = kc.VatLieuKhung == VatLieuKc.Thep;
            t.Doan($"Kết cấu chính là {TenKhung(m)}, gồm {kc.KhungNgang.Count} khung ngang. Khung ngang chịu tải đứng và gió ngang nhà. " +
                   (thep ? $"Theo phương dọc nhà, giằng cột và giằng mái bố trí ở {kc.KhoangGiang.Count} khoang để giữ ổn định và truyền gió đầu hồi xuống móng." : "Theo phương dọc nhà, dầm nối các khung và sàn giữ ổn định cho nhà."));
            t.Doan($"Chân cột liên kết {(kc.ChanCot == LienKetGoi.Ngam ? "ngàm" : "khớp")} với móng{(kc.KeoKhopVoiCot ? ", đầu cột liên kết khớp với kèo" : "")}. {(kc.CanCuChanCot == "" ? "" : "Căn cứ: " + ct.ChuTheoNha(kc.CanCuChanCot) + ".")}".TrimEnd());
            if (m.KheNhiet.Count > 0) t.Doan($"Khe nhiệt tại trục {string.Join(", ", m.KheNhiet.Select(k => k.TenTruc))} chia nhà thành các khối làm việc riêng.");
            var td = new List<string[]>();
            void Td(string ten, TietDienKc? x) { if (x != null && x.Ten != "") td.Add(new[] { ten, x.Ten, x.VatLieu == VatLieuKc.Thep ? "thép" : "bê tông cốt thép" }); }
            bool Co(NhaXuong.Core.CauHinh.LoaiCot l) => kc.Cot.Any(c => c.Cot.Loai == l);
            if (Co(Core.CauHinh.LoaiCot.Bien)) { Td(kc.CotBienChan == null ? "Cột biên" : kc.ChiVatTangTren ? "Cột biên (các tầng dưới và đầu cột)" : "Cột biên (đầu cột)", kc.CotBien); if (kc.CotBienChan != null) Td(kc.ChiVatTangTren ? "Cột biên tầng trên cùng (chân đoạn vát)" : "Cột biên (chân cột)", kc.CotBienChan); }
            if (Co(Core.CauHinh.LoaiCot.Giua)) Td("Cột giữa", kc.CotGiua);
            if (Co(Core.CauHinh.LoaiCot.Hoi)) Td("Cột đầu hồi", kc.CotHoi);
            if (Co(Core.CauHinh.LoaiCot.VanPhong)) Td("Cột khối văn phòng", kc.CotVanPhong);
            Td(kc.Keo.VatLieu == VatLieuKc.Thep ? "Kèo mái" : "Dầm mái", kc.Keo);
            if (kc.NachDai > 0) Td("Nách kèo tại cột", kc.Nach);
            if (kc.NhieuTang) { Td("Dầm sàn chính", kc.DamChinhSan); Td("Dầm sàn phụ", kc.DamPhuSan); }
            if (kc.DamVanPhong.Count > 0) Td("Dầm khối văn phòng", kc.DamVanPhong[0].TietDien);
            Td("Dầm cầu trục", kc.DamCauTruc);
            if (kc.XaGoMaiDs.Count > 0) Td("Xà gồ mái", kc.XaGoMai);
            if (kc.XaGoTuongDs.Count > 0) Td("Xà gồ tường", kc.XaGoTuong);
            if (kc.GiangMaiDs.Count > 0) Td("Giằng mái", kc.GiangMai);
            if (kc.GiangCotDs.Count > 0) Td("Giằng cột", kc.GiangCot);
            t.Bang(new[] { "Cấu kiện", "Tiết diện (mm)", "Vật liệu" }, td, "TIẾT DIỆN CHÍNH", new double[] { 36, 40, 24 });
            if (kc.NhieuTang) t.Doan($"Sàn các tầng bằng bê tông cốt thép toàn khối dày {S(kc.SanXuongDay)} mm.");
            if (kc.SanVanPhong.Count > 0 && kc.SanDay > 0) t.Doan($"Sàn khối văn phòng bằng bê tông cốt thép dày {S(kc.SanDay)} mm.");

            t.Muc(2, "Giải pháp phần móng");
            t.Doan(ct.ChuTheoNha(MoTaMong(m)) + ".");
            if (CoCoc(m)) t.Doan($"Toàn nhà có {SoCoc(m)} {TenCoc(m)}, chiều dài {M(kc.CocDung.ChieuDai, "0.#")} m, sức chịu tải thiết kế {S(kc.CocDung.SucChiuTai, "0")} kN mỗi cọc. Phải nén tĩnh cọc thử trước khi thi công đại trà để xác nhận sức chịu tải và chiều dài cọc.");
            if (CoCoc(m)) t.Doan(new LucEpCoc(kc.CocDung.SucChiuTai, Btct.TinhMong.SucChiuVatLieu(kc.CocDung)).DienGiai);
            if (kc.LoaiMong.Count > 0)
                t.Bang(new[] { "Mã", "Loại", "Dài × rộng × cao (mm)", "Cọc mỗi đài", "Số móng", "Bê tông (m³)" },
                    kc.LoaiMong.Select(l => new[] { l.Ma, l.Loai switch { LoaiMongDinhVi.Coc => "đài cọc", LoaiMongDinhVi.Bang => "móng băng", _ => "móng đơn" }, $"{S(l.Bx)} × {S(l.By)} × {S(l.H)}", l.Coc.Count == 0 ? "–" : l.Coc.Count.ToString(), l.SoLuong.ToString(), S(l.TheTichBeTong * l.SoLuong, "0.0") }).ToList(),
                    "CÁC LOẠI MÓNG", new double[] { 12, 18, 30, 14, 12, 14 });
            if (kc.GiangMong.Count > 0) t.Doan($"Giằng móng tiết diện {kc.GiangMongTd.Ten} mm nối các móng.");

            t.Muc(2, "Vật liệu");
            // Bảng tiết diện đã chọn đã in ở phần mở đầu.
            foreach (var b in kq.BangGhiChu.Where(b => !b.TieuDe.StartsWith("TIẾT DIỆN"))) t.Bang(b.Cot, b.Hang, b.TieuDe, b.Rong);
        }

        private static string MoTaMong(MoHinhDaDung m)
        {
            var kc = m.KetCau;
            string nen = kc.Nen is { NenDungCoc: true } n ? $"Nền có {n.LyDo}, " : "";
            if (CoCoc(m)) return $"{nen}dùng móng cọc, {TenCoc(m)}, dài {M(kc.CocDung.ChieuDai, "0.#")} m, mũi cọc {(kc.Nen?.Coc is { LopMui: { Length: > 0 } l } ? "tựa vào " + (l.StartsWith("lớp") ? l : "lớp " + l) : "theo báo cáo khảo sát")}";
            return $"Móng {(kc.LoaiMong.Any(l => l.Loai == LoaiMongDinhVi.Bang) ? "băng và móng đơn" : "đơn")} trên nền tự nhiên, R = {S(kc.SucChiuTai, "0")} kPa ({kc.CanCuSucChiuTai})";
        }
    }
}
