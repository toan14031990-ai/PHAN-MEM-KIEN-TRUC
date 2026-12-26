using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.DuToan.MoHinh.TienDo;
using static NhaXuong.Core.ThuyetMinh.TmChung;

namespace NhaXuong.DuToan.MoHinh.ThuyetMinh
{
    /// <summary>Tập thuyết minh biện pháp thi công. Trình tự, ngày, tổ đội, máy lấy từ <see cref="KetQuaTienDo"/> nên khớp tệp tiến độ Excel, Project;
    /// kích thước lấy từ mô hình. Chỉ in biện pháp của việc có trong công trình.</summary>
    public static class ThuyetMinhThiCong
    {
        public static TaiLieu Tao(MoHinhDaDung m, KetQuaTienDo td, string ngay, CanCuThuyetMinh? canCu = null, double? sucChiuVatLieuCoc = null)
        {
            var t = Bia("THUYẾT MINH BIỆN PHÁP THI CÔNG", m, ngay, "BIỆN PHÁP THI CÔNG",
                "Khối lượng, thời gian, máy và nhân lực trong tập này lấy từ mô hình và tiến độ của phần mềm. Số người, số máy là số dự kiến theo định mức. Nhà thầu rà soát theo năng lực thật, lập bản vẽ biện pháp và trình chủ đầu tư chấp thuận trước khi thi công.",
                "NGƯỜI LẬP", "CHỈ HUY TRƯỞNG", "TƯ VẤN GIÁM SÁT", "CHỦ ĐẦU TƯ");
            t.Muc(1, "1. Căn cứ lập biện pháp");
            (canCu ?? CanCuThuyetMinh.MacDinh()).In(t, PhanThuyetMinh.ThiCong, m);
            t.Doan("Nhà thầu lập biện pháp thi công, trong đó có biện pháp bảo đảm an toàn, trình chủ đầu tư chấp thuận (Nghị định 207/2026/NĐ-CP, Điều 15 khoản 3, Điều 16 khoản 4).");
            DacDiem(t, m, td);
            ToChuc(t, m);
            TienDo(t, m, td);
            NguonLuc(t, td);
            KyThuat(t, m, td, sucChiuVatLieuCoc);
            ChatLuong(t, m, td);
            AnToan(t, m, td);
            t.Muc(1, "9. Phần nhà thầu bổ sung");
            OKySu(t, "Phần mềm không có số liệu cho các mục dưới đây. Nhà thầu điền và đính kèm bản vẽ biện pháp.",
                ("Chỉ huy trưởng, kỹ sư, cán bộ an toàn", "họ tên, chứng chỉ, số điện thoại"),
                ("Bản vẽ mặt bằng thi công", "cổng, hàng rào, đường xe, bãi vật tư, lán trại, thoát nước"),
                ("Nguồn điện, nước thi công", "công suất, vị trí đấu nối"),
                ("Tính toán cẩu lắp", "tầm với, sức nâng theo bảng tải của cẩu thực tế"),
                ("Tính toán giàn giáo, cây chống, ván khuôn", "theo hệ giáo thực tế"),
                ("Trạm trộn bê tông, cấp phối, độ sụt", "theo thiết kế cấp phối được duyệt"),
                ("Phòng thí nghiệm", "tên, mã số phòng thí nghiệm"),
                ("Bệnh viện, công an, cảnh sát phòng cháy gần nhất", "tên, đường đi, số điện thoại"));
            t.CanhBao("Nhà thầu chịu trách nhiệm về biện pháp thi công và an toàn. Tập này là bản do phần mềm hỗ trợ lập, phải được người có đủ năng lực kiểm tra và ký trước khi dùng.");
            return t;
        }

        private static bool Co(KetQuaTienDo td, params string[] ma) => td.CongViec.Any(v => ma.Contains(v.Ma));
        private static string Ngay(DateTime d) => d.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

        private static void DacDiem(TaiLieu t, MoHinhDaDung m, KetQuaTienDo td)
        {
            var ct = m.CongTrinh;
            t.Muc(1, "2. Đặc điểm công trình và khối lượng chính");
            t.Doan($"{ct.ThongTin.Ten}: {ct.ChuTheoNha("nhà xưởng")} {m.KienTruc.SoTangXuong} tầng, {TenKhung(m)}, kích thước theo trục {M(m.LuoiTruc.ChieuRong)} × {M(m.LuoiTruc.ChieuDai)} m, đỉnh mái {CaoDo(m.KienTruc.Mai.DinhMai)}." +
                   (string.IsNullOrWhiteSpace(ct.ThongTin.DiaDiem.Ten) ? "" : $" Địa điểm: {ct.ThongTin.DiaDiem.Ten}."));
            t.Doan(CoCoc(m) ? $"Móng cọc: {SoCoc(m)} {TenCoc(m)}, dài {M(m.KetCau.CocDung.ChieuDai, "0.#")} m, sức chịu tải thiết kế {S(m.KetCau.CocDung.SucChiuTai, "0")} kN mỗi cọc." : "Móng nông trên nền tự nhiên.");
            t.Doan(NguonTinh(m) + ".");
            var hang = td.CongViec.Where(v => v.KhoiLuong > 0).GroupBy(v => (v.Ma, v.DonVi)).Select(g => new[] { TenChung(g.First(), g.Count()), g.Key.DonVi, S(g.Sum(v => v.KhoiLuong)) }).ToList();
            t.Bang(new[] { "Công việc", "Đơn vị", "Khối lượng" }, hang, "KHỐI LƯỢNG CHÍNH", new double[] { 66, 14, 20 });
            t.Doan("Khối lượng ghi theo đơn vị của định mức, cùng số với dự toán và tệp tiến độ xuất từ phần mềm.");
        }

        /// <summary>Tên việc gộp các tầng: bỏ phần "tầng n" khi gộp nhiều dòng.</summary>
        private static string TenChung(CongViecTienDo v, int soDong) => soDong > 1 ? v.Ch.Ten.Replace(" tầng {tang}", " các tầng").Replace("{tang}", "") : v.Ten;

        private static void ToChuc(TaiLieu t, MoHinhDaDung m)
        {
            t.Muc(1, "3. Tổ chức công trường");
            t.Muc(2, "3.1. Bộ máy và trách nhiệm");
            t.Bang(new[] { "Vị trí", "Trách nhiệm chính" }, new List<string[]>
            {
                new[] { "Chỉ huy trưởng", "Điều hành toàn bộ công trường, chịu trách nhiệm về chất lượng, tiến độ, an toàn" },
                new[] { "Kỹ sư phụ trách kỹ thuật", "Lập bản vẽ biện pháp, hướng dẫn tổ đội, kiểm tra từng bước công việc" },
                new[] { "Trắc đạc", "Giữ mốc, định vị trục, kiểm tra cao độ, độ thẳng đứng, theo dõi lún" },
                new[] { "Quản lý chất lượng, vật tư", "Kiểm tra vật liệu đầu vào, lấy mẫu, lưu hồ sơ nghiệm thu" },
                new[] { "Cán bộ an toàn", "Huấn luyện, kiểm tra hằng ngày, có quyền cho dừng việc khi mất an toàn" },
                new[] { "Tổ trưởng các tổ", "Nhận việc, phân công người, tự kiểm tra trước khi báo nghiệm thu" },
            }, "BỘ MÁY CÔNG TRƯỜNG", new double[] { 28, 72 });
            t.Muc(2, "3.2. Mặt bằng thi công");
            foreach (var d in new[]
            {
                "Làm hàng rào kín quanh công trường, cổng ra vào có bảo vệ, biển báo công trình và biển báo an toàn.",
                "Đường xe trong công trường rải đá hoặc bê tông, đủ rộng và đủ cứng cho xe bồn, cẩu và máy ép cọc.",
                "Bãi tập kết cọc, cốt thép, cấu kiện thép đặt trong tầm với của cẩu, kê cao khỏi mặt đất và che mưa phần cần khô.",
                "Đào rãnh và hố ga lắng quanh công trường, không để nước chảy vào hố móng và ra đường chung.",
                "Bố trí cầu rửa xe ở cổng, nhà vệ sinh, chỗ nghỉ, tủ thuốc và nước uống cho công nhân.",
                "Điện thi công đi trên cột hoặc trong ống, tủ điện có khoá, nối đất và thiết bị chống dòng rò.",
            }) t.Doan("– " + d);
            t.Muc(2, "3.3. Trắc đạc");
            t.Doan("Nhận mốc của chủ đầu tư bằng biên bản. Dẫn trục và cao độ vào ít nhất hai mốc gửi nằm ngoài vùng thi công, che chắn và kiểm tra lại định kỳ. Mỗi giai đoạn đều định vị lại từ mốc gửi, không đo nối tiếp từ cấu kiện vừa làm.");
        }

        private static void TienDo(TaiLieu t, MoHinhDaDung m, KetQuaTienDo td)
        {
            t.Muc(1, "4. Tiến độ thi công");
            t.Muc(2, "4.1. Mốc chính");
            t.Doan($"Khởi công {Ngay(td.KhoiCong)}, hoàn thành {Ngay(td.HoanThanh)}: {td.SoNgayLich} ngày lịch, {td.SoNgayLamViec} ngày làm việc. {(td.CauHinh.LamChuNhat ? "Làm cả chủ nhật" : "Nghỉ chủ nhật")}, nghỉ các ngày lễ và Tết, mỗi ngày {td.CauHinh.GioMoiNgay} giờ.");
            var nghi = td.NgayNghi.Where(n => n.Ngay >= td.KhoiCong && n.Ngay <= td.HoanThanh).GroupBy(n => n.Ten).Select(g => g.Count() == 1 ? $"{g.Key} ({Ngay(g.First().Ngay)})" : $"{g.Key} ({Ngay(g.Min(x => x.Ngay))} đến {Ngay(g.Max(x => x.Ngay))})").ToList();
            if (nghi.Count > 0) t.Doan("Ngày nghỉ trong thời gian thi công: " + string.Join("; ", nghi) + ".");
            var hang = td.CauHinh.GiaiDoan.Select(g => (g.Ten, Viec: td.CongViec.Where(v => v.Ch.GiaiDoan == g.Ma).ToList())).Where(g => g.Viec.Count > 0)
                .Select(g => new[] { g.Ten, Ngay(g.Viec.Min(v => v.NgayBatDau)), Ngay(g.Viec.Max(v => v.NgayKetThuc)), (g.Viec.Max(v => v.KetThuc) - g.Viec.Min(v => v.BatDau) + 1).ToString() }).ToList();
            t.Bang(new[] { "Giai đoạn", "Bắt đầu", "Kết thúc", "Số ngày làm việc" }, hang, "TIẾN ĐỘ THEO GIAI ĐOẠN", new double[] { 44, 18, 18, 20 });
            t.Doan("Các giai đoạn gối đầu nhau nên tổng số ngày của bảng lớn hơn thời gian thi công chung.");
            t.Muc(2, "4.2. Tiến độ từng công việc");
            t.Bang(new[] { "STT", "Công việc", "Bắt đầu", "Kết thúc", "Số ngày", "Người", "Găng" },
                td.CongViec.Select(v => new[] { v.Stt.ToString(), v.Ten, Ngay(v.NgayBatDau), Ngay(v.NgayKetThuc), v.SoNgay.ToString(), v.Nguoi.ToString(), v.Gang ? "x" : "" }).ToList(), "BẢNG TIẾN ĐỘ", new double[] { 6, 45, 14, 14, 7, 7, 7 });
            t.Doan("Việc có dấu x nằm trên đường găng: chậm một ngày thì cả công trình chậm một ngày. Chỉ huy trưởng ưu tiên người, máy, vật tư cho các việc này.");
            foreach (var c in td.CanhBao) t.Doan("– " + c);
        }

        private static void NguonLuc(TaiLieu t, KetQuaTienDo td)
        {
            t.Muc(1, "5. Máy thi công và nhân lực");
            var lam = Enumerable.Range(0, td.SoNgayLich).Select(i => td.KhoiCong.AddDays(i)).Where(d => td.Lich.LamViec(d)).ToList();
            List<CongViecTienDo> Dang(DateTime d) => td.CongViec.Where(v => !v.Ch.TaiXuong && v.NgayBatDau <= d && d <= v.NgayKetThuc).ToList();
            var ngay = lam.Select(Dang).ToList();
            var may = td.CongViec.Where(v => !v.Ch.TaiXuong).SelectMany(v => v.May().Select(x => (x.Ten, V: v))).GroupBy(x => x.Ten)
                .Select(g => new[] { g.Key, ngay.Max(ds => ds.Sum(v => v.May().Where(x => x.Ten == g.Key).Sum(x => x.SoLuong))).ToString(), string.Join("; ", g.Select(x => td.CauHinh.GiaiDoan.First(q => q.Ma == x.V.Ch.GiaiDoan).Ten.ToLower().Replace("pccc", "PCCC")).Distinct()) }).ToList();
            t.Bang(new[] { "Máy, thiết bị", "Số lượng lớn nhất cùng lúc", "Dùng cho" }, may, "MÁY VÀ THIẾT BỊ", new double[] { 36, 20, 44 });
            var nguoi = td.CongViec.Where(v => !v.Ch.TaiXuong).GroupBy(v => v.Ch.ToDoi)
                .Select(g => new[] { g.Key, ngay.Max(ds => ds.Where(v => v.Ch.ToDoi == g.Key).Sum(v => v.Nguoi)).ToString() }).ToList();
            t.Bang(new[] { "Tổ đội", "Số người lớn nhất cùng lúc" }, nguoi, "NHÂN LỰC THEO TỔ", new double[] { 60, 40 });
            t.Doan($"Ngày đông nhất có {td.NhanLucCaoNhat} người trên công trường, chưa kể bộ máy quản lý và người làm tại nhà máy. Các tổ không cùng đông nhất một ngày nên số này nhỏ hơn tổng của bảng.");
            t.Doan("Máy phải có hồ sơ kiểm định còn hạn, người vận hành có chứng chỉ phù hợp. Loại máy tương đương dùng được khi công suất và tầm với không thấp hơn.");
        }

        /// <summary>Máy ép phải đạt bao nhiêu; tên máy trong tiến độ có ghi tấn (vd "Máy ép cọc 150T") thì so luôn.</summary>
        private static string CoMayEp(KetQuaTienDo td, LucEpCoc? ep)
        {
            var may = td.CongViec.First(v => v.Ma is "COC_EP" or "COC_LT").Ch.MayChinh?.Ten ?? "";
            if (ep is not { HopLe: true }) return "Chọn máy theo lực ép lớn nhất do thiết kế ghi.";
            string yc = $"Máy ép phải có sức ép ít nhất {S(LucEpCoc.HeSoMay)} × {S(ep.LonNhat)} = {S(ep.MayNhoNhat)} kN, đối trọng ít nhất {S(LucEpCoc.HeSoDoiTrong)} × {S(ep.LonNhat)} = {S(ep.DoiTrongNhoNhat)} kN.";
            var so = System.Text.RegularExpressions.Regex.Match(may, @"(\d+)T\b");
            if (!so.Success) return yc;
            double co = double.Parse(so.Groups[1].Value) * 9.81;
            return yc + $" {DauHoa(may)} trong tiến độ có sức ép khoảng {S(co, "0")} kN, " + (co >= ep.MayNhoNhat ? "đáp ứng được." : "KHÔNG đủ, phải đổi máy lớn hơn.");
        }

        private static string ChuDauThuong(string s) => char.ToLower(s[0]) + s.Substring(1);
        /// <summary>"Giàn giáo khung (bộ)", 60 → "60 bộ giàn giáo khung".</summary>
        private static string SoMay(string ten, int so) => ten.EndsWith(" (bộ)") ? $"{so} bộ {ChuDauThuong(ten.Substring(0, ten.Length - 5))}" : $"{so} {ChuDauThuong(ten)}";

        private static void KyThuat(TaiLieu t, MoHinhDaDung m, KetQuaTienDo td, double? sucChiuVatLieuCoc)
        {
            t.Muc(1, "6. Biện pháp thi công các công việc chính");
            // Gom lại rồi in theo ngày bắt đầu, để thứ tự mục trùng trình tự của tiến độ.
            var phan = new List<(string Ten, List<CongViecTienDo> Viec, List<string> Buoc, List<string> KiemTra)>();
            void Phan(string ten, string[] ma, IEnumerable<string> buoc, IEnumerable<string>? kiemTra = null)
            {
                var viec = td.CongViec.Where(v => ma.Contains(v.Ma)).ToList();
                if (viec.Count > 0) phan.Add((ten, viec, buoc.ToList(), kiemTra?.ToList() ?? new List<string>()));
            }
            void In(int so, string ten, List<CongViecTienDo> ds, List<string> buoc, List<string> kiemTra)
            {
                t.Muc(2, $"6.{so}. {ten}");
                var may = ds.SelectMany(v => v.May()).GroupBy(x => x.Ten).Select(g => SoMay(g.Key, g.Max(x => x.SoLuong))).ToList();
                t.Doan($"Thời gian {Ngay(ds.Min(v => v.NgayBatDau))} đến {Ngay(ds.Max(v => v.NgayKetThuc))}. Tổ đội: {string.Join("; ", ds.Select(v => ChuDauThuong(v.Ch.ToDoi)).Distinct())}; nhiều nhất {ds.Max(v => v.Nguoi)} người cho một việc." + (may.Count > 0 ? $" Máy: {string.Join("; ", may)}." : ""));
                int i = 0;
                foreach (var b in buoc) t.Doan($"{++i}. {b}");
                if (kiemTra.Count > 0) { t.Muc(3, "Kiểm tra"); foreach (var k in kiemTra) t.Doan("– " + k); }
            }

            var kc = m.KetCau;
            if (CoCoc(m))
            {
                double d = CoCocMm(m);
                bool lt = LaCocLyTam(m);
                // Cọc vuông cần bê tông, cốt thép cọc trong cấu hình kết cấu; nơi gọi không đưa vào thì để ô trống.
                double? vl = sucChiuVatLieuCoc ?? (lt ? CocLyTam.SucChiuNen(d) : null);
                var ep = vl is double pvl ? new LucEpCoc(kc.CocDung.SucChiuTai, pvl) : null;
                int doan = lt ? CocLyTam.SoDoan(d, kc.CocDung.ChieuDai) : 0;
                if (Co(td, "COC_EP", "COC_LT")) Phan("Ép cọc", new[] { "COC_EP", "COC_LT" }, new[]
                {
                    $"Thử cọc trước: ép cọc thử tại vị trí thiết kế chỉ định, nén tĩnh theo TCVN 9393:2012. Kết quả đạt thì mới chốt chiều dài {TenCoc(m)} và cho sản xuất, ép đại trà.",
                    "Nhận cọc tại công trường: kiểm tra chứng chỉ, kích thước, " + (lt ? "chiều dày thành, " : "") + "vết nứt, " + (lt ? "mặt bích đầu cọc" : "bản mã đầu cọc") + ". Kê cọc đúng điểm kê, xếp chồng theo hướng dẫn của nhà sản xuất.",
                    "Chuẩn bị máy: đồng hồ và kích có kiểm định còn hạn. Chạy thử máy ở 10 đến 15% tải trước khi ép.",
                    CoMayEp(td, ep),
                    "Định vị tim cọc từ lưới trục, gửi mốc ra ngoài. Ép từ giữa ra ngoài hoặc từ phía gần công trình hiện hữu ra xa để giảm chèn đất.",
                    "Dựng đoạn mũi thẳng đứng theo hai phương. Tâm mũi cọc lệch vị trí không quá 10 mm. Lúc đầu ép chậm, không quá 1 cm/s.",
                    lt && doan < 2 ? "" : (doan > 1 ? $"Mỗi cọc ghép {doan} đoạn. " : "") + "Nối đoạn: hai mặt bích sạch, trục hai đoạn thẳng nhau, ép giữ 10 đến 15% tải trọng thiết kế khi hàn. Hàn đủ chu vi, chờ mối hàn nguội rồi ép tiếp với tốc độ không quá 2 cm/s.",
                    $"Dừng ép khi chiều dài cọc nằm trong khoảng thiết kế và lực ép cuối nằm giữa mức nhỏ nhất và lớn nhất, giữ trên đoạn cuối dài ít nhất 3 lần cạnh hoặc đường kính cọc ({S(3 * d)} mm) với tốc độ không quá 1 cm/s.",
                    "Gặp cọc nghiêng, nứt, lực tăng đột ngột hoặc xuống quá nhanh thì dừng ép, báo giám sát và thiết kế xử lý.",
                }.Where(x => x != ""), new[]
                {
                    "Ghi nhật ký từng cọc: lực ép theo từng mét, khi đạt lực nhỏ nhất thì ghi theo từng 20 cm.",
                    (ep?.DienGiai ?? $"Lực ép nhỏ nhất và lớn nhất: thiết kế ghi {OTrong}.") + $" Sức chịu tải thiết kế của cọc {S(kc.CocDung.SucChiuTai, "0")} kN.",
                    "Sai lệch vị trí đầu cọc theo bảng dung sai của TCVN 9394:2012. Lập bản vẽ hoàn công cọc trước khi làm đài.",
                });
            }
            Phan("Đào đất, bê tông lót", new[] { "DAO", "DAUCOC", "LONGCOC", "LOT" }, new[]
            {
                "Đào máy tới gần đáy móng, phần đất cuối sửa thủ công để không phá lớp đất nền. " + (CoCoc(m) ? "Không để gầu chạm đầu cọc." : ""),
                "Vách hố đào mở mái dốc theo loại đất. Đất đào để xa mép hố, không cho xe chạy sát mép.",
                "Đặt rãnh gom và máy bơm ở góc hố, giữ đáy móng khô.",
                Co(td, "DAUCOC") ? LaCocLyTam(m) ? "Cắt đầu cọc bằng máy cắt đến cao độ thiết kế, không đập làm nứt thành cọc." : "Đập hoặc cắt đầu cọc đến cao độ thiết kế, giữ nguyên cốt thép neo vào đài." : "",
                Co(td, "LONGCOC") ? "Vệ sinh lòng cọc, đặt tấm chặn và lồng thép neo vào đài, đổ bê tông lấp lòng đầu cọc rồi đầm chặt. Chiều sâu lấp và lồng thép theo bản vẽ kết cấu, kỹ sư xác nhận." : "",
                "Nghiệm thu đáy móng rồi đổ bê tông lót ngay, tránh để nền ngấm nước mưa.",
            }.Where(x => x != ""), new[] { "Kích thước, cao độ đáy móng, loại đất thực tế so với khảo sát. Đất khác khảo sát thì báo thiết kế." });
            Phan("Móng, giằng móng", new[] { "MONG", "GIANG", "LAP" }, new[]
            {
                "Lắp cốt thép đế, cổ móng và thép giằng trên con kê đúng lớp bảo vệ.",
                "Ghép ván khuôn kín, chống chắc, bôi chống dính trước khi lắp.",
                kc.VatLieuKhung == VatLieuKc.Thep ? "Đặt cụm bu lông neo bằng dưỡng thép, định vị bằng máy toàn đạc, hàn giữ dưỡng rồi kiểm tra lại ngay trước và sau khi đổ bê tông. Bọc ren bu lông." : "Đặt thép chờ cột đúng vị trí, giữ bằng đai định vị.",
                "Đổ bê tông theo từng lớp, đầm kỹ, chiều cao rơi tự do không quá 1,5 m.",
                "Bảo dưỡng ẩm. Bê tông đủ cứng mới tháo ván khuôn và lấp đất từng lớp, đầm chặt theo thiết kế.",
            }, new[] { "Vị trí tim móng, cao độ mặt móng" + (kc.VatLieuKhung == VatLieuKc.Thep ? ", khoảng cách và độ thẳng của bu lông neo." : ", vị trí thép chờ."), "Phiếu độ chặt đất lấp, phiếu cường độ bê tông." });
            Phan("Gia công kết cấu thép tại nhà máy", new[] { "GC_COT", "GC_DAM", "GC_KEO", "SON_KC" }, new[]
            {
                "Lập bản vẽ gia công từ bản vẽ kết cấu, thiết kế duyệt trước khi cắt thép.",
                "Kiểm tra chứng chỉ và lấy mẫu thép tấm, thép hình, que hàn, bu lông.",
                "Cắt, đính, hàn tự động đường hàn dọc cánh và bụng. Nắn cong vênh, khoan lỗ theo dưỡng.",
                "Lắp thử những cấu kiện có mối nối phức tạp.",
                "Phun làm sạch bề mặt, sơn đủ số lớp, chừa vùng hàn tại công trường. Đánh số cấu kiện trùng với bản vẽ lắp.",
            }, new[] { "Kích thước, lỗ bu lông, đường hàn (siêu âm theo chỉ định), chiều dày sơn. Nghiệm thu tại nhà máy trước khi chở đi." });
            bool khungThep = Co(td, "LD_COT", "LD_KEO");
            string[] lapThep = { "LD_COT", "LD_DAM", "LD_KEO", "LD_DCT", "LD_GIANG", "LD_XG" };
            if (!khungThep) Phan(Co(td, "LD_DCT") ? "Lắp kết cấu thép mái, dầm cầu trục" : "Lắp kết cấu thép mái", lapThep, new[]
            {
                "Kiểm tra cao độ, vị trí bản mã, bu lông chờ trên khung bê tông. Bê tông phải đủ cường độ thiết kế quy định mới lắp thép.",
                "Lắp giằng, khung nóc gió, xà gồ theo từng khoang, liên kết đủ khoang trước rồi mới sang khoang sau.",
                Co(td, "LD_DCT") ? "Lắp dầm cầu trục và ray, căn thẳng, cân cao độ và khoảng cách hai ray trước khi cố định." : "",
                "Căng dây cứu sinh trước khi người lên mái. Dừng cẩu lắp khi mưa, sương mù hoặc gió vượt giới hạn của máy cẩu.",
            }.Where(x => x != ""), new[] { "Khoảng cách, độ thẳng của xà gồ, lực siết bu lông, sơn chỗ hàn." });
            else Phan("Lắp dựng khung thép", lapThep, new[]
            {
                $"Bắt đầu từ khoang có giằng{(kc.KhoangGiang.Count > 0 ? $" (nhà có {kc.KhoangGiang.Count} khoang giằng)" : "")}. Lắp cột, chỉnh thẳng đứng, chống tạm hoặc néo cáp, siết bu lông neo.",
                Co(td, "LD_DAM") ? "Lắp dầm sàn từng tầng theo từng khoang, siết tạm rồi chỉnh trước khi siết đủ lực." : "",
                "Tổ hợp kèo dưới đất, cẩu hai điểm, giữ bằng dây lái. Không tháo cẩu khi kèo chưa có đủ liên kết và xà gồ hoặc cáp giữ.",
                "Lắp xong giằng cột, giằng mái, xà gồ của khoang đầu thành khối ổn định rồi mới lắp các khoang tiếp theo.",
                Co(td, "LD_DCT") ? "Lắp dầm cầu trục và ray, căn thẳng, cân cao độ và khoảng cách hai ray trước khi cố định." : "",
                "Căn chỉnh toàn khung, siết bu lông đủ lực theo thiết kế, đổ vữa không co dưới bản đế, dặm sơn mối nối.",
                "Dừng cẩu lắp khi mưa, sương mù hoặc gió vượt giới hạn trong hướng dẫn của máy cẩu.",
            }.Where(x => x != ""), new[] { "Độ thẳng đứng của cột, cao độ, khoảng cách khung, lực siết bu lông, đường hàn tại công trường, theo TCVN 170:2007." });
            Phan("Khung bê tông cốt thép", new[] { "COT_CT", "COT_BT", "DAM_BT" }, new[]
            {
                "Bật mực tim cột từ mốc gửi, vệ sinh chân cột, nối thép chờ đúng chiều dài nối.",
                "Ghép ván khuôn cột, chỉnh thẳng đứng bằng dây dọi hoặc máy, chống bốn phía, chừa cửa vệ sinh ở chân.",
                "Cột cao dưới 5 m đổ liên tục. Bê tông rơi quá 1,5 m phải dùng ống mềm hoặc cửa đổ ở giữa thân.",
                "Đầm từng lớp, không để đầm chạm cốt thép làm xê dịch.",
                "Tháo ván khuôn thành khi bê tông đạt ít nhất 50 N/cm², tưới giữ ẩm hoặc bọc nilon.",
            }, new[] { "Số lượng, vị trí, chiều dài nối cốt thép; kích thước, độ thẳng đứng ván khuôn; bề mặt bê tông sau tháo." });
            Phan("Sàn tầng, cầu thang", new[] { "DS_VK", "DS_CT", "SAN", "DS_THAO", "THANG" }, new[]
            {
                "Dựng cây chống trên nền chắc hoặc sàn đã đủ cường độ, có tấm kê và giằng hai phương. Hệ chống phải có bản tính.",
                "Ghép ván khuôn dầm rồi sàn, tạo độ vồng theo thiết kế, dán kín khe.",
                "Đặt thép dầm, thép sàn lớp dưới, đường ống chôn, thép lớp trên. Dùng chân chó giữ khoảng cách hai lớp thép.",
                "Đổ bê tông bằng bơm, lùi từ xa về gần. Dầm sàn nối với cột đổ sau khi cột đã đổ 1 đến 2 giờ. Mạch ngừng đặt đúng vị trí thiết kế.",
                "Tưới giữ ẩm liên tục theo TCVN 4453:1995. Không chất tải lên sàn mới đổ.",
                "Chỉ tháo cây chống khi mẫu bê tông đạt cường độ thiết kế quy định. Tầng dưới sàn đang đổ phải giữ cây chống theo tính toán.",
            }, new[] { "Cao độ, độ phẳng ván khuôn; cốt thép, ống chôn, lỗ chờ; lấy mẫu bê tông từng đợt đổ." });
            Phan("Mái, vách bao che", new[] { "MAI", "TNUOC", "TBAO", "GIAO_LAP", "VACH" }, new[]
            {
                "Kiểm tra khoảng cách, độ thẳng của xà gồ trước khi lợp.",
                "Căng dây cứu sinh và lưới an toàn dưới vùng lợp. Tấm mái đưa lên đến đâu lắp và bắt vít đến đó.",
                "Lợp từ phía ngược hướng gió chính. Vít đúng sóng, đúng khoảng cách, có gioăng. Chỗ chồng mí bơm keo theo hướng dẫn của nhà sản xuất.",
                "Lắp máng xối, ống thoát, úp nóc, diềm ngay sau khi lợp từng khu.",
                Co(td, "TBAO") ? "Xây tường chân nhà, câu mạch và neo vào cột, trát khi tường khô mặt." : "",
                "Lắp vách từ dưới lên, chỉnh thẳng theo dây, hoàn thiện nẹp góc và nẹp quanh cửa.",
            }.Where(x => x != ""), new[] { "Phun nước thử dột mái và máng trước khi hoàn thiện bên trong." });
            Phan("Nền nhà", new[] { "NEN_CAT", "NEN_BT" }, new[]
            {
                "Dọn sạch đất hữu cơ, đắp cát và cấp phối từng lớp, lu đạt độ chặt thiết kế. Thí nghiệm độ chặt từng lớp.",
                "Trải lớp chống ẩm, đặt cốt thép trên con kê, đặt thanh truyền lực và ván khuôn khe.",
                "Chia dải để đổ, cán phẳng theo cao độ, xoa tăng cứng khi mặt bê tông đủ se.",
                "Cắt khe sớm khi bê tông đủ cứng, trước khi nứt do co ngót. Giữ ẩm rồi trám khe sau khi khô.",
            }, new[] { "Độ chặt nền, độ phẳng, chiều dày, cường độ bê tông, vị trí khe." });
            Phan("Hoàn thiện", new[] { "XAY", "OPLAT", "BAC", "MATTIEN", "CUA", "SON", "WC", "GIAO_THAO", "KHAC" }, new[]
            {
                "Làm từ trên xuống, từ trong ra ngoài. Chỉ hoàn thiện khu vực đã hết dột.",
                "Xây tường có dây căng, mạch no vữa. Đặt xong ống điện nước mới trát.",
                "Chống thấm khu vệ sinh, ngâm nước thử rồi mới lát nền.",
                "Lắp khung cửa, vách kính, chèn kín khe. Cửa chống cháy lắp đúng chứng nhận của nhà sản xuất.",
                "Bả, sơn khi tường đã khô. Che phủ sàn, cửa, thiết bị đã lắp.",
                "Tháo giàn giáo từ trên xuống, không thả vật từ trên cao.",
            }, new[] { "Độ phẳng, độ thẳng, mạch gạch, màu sơn, đóng mở cửa, theo TCVN 9377:2012." });
            Phan("Điện, nước, phòng cháy", new[] { "CD_AM", "PCCC", "CD_TB" }, new[]
            {
                "Đối chiếu bản vẽ cơ điện với kết cấu, chừa lỗ và đặt ống chờ trước khi đổ bê tông.",
                "Lắp giá treo, máng cáp, ống chính rồi đến nhánh. Chèn kín lỗ xuyên tường, sàn ngăn cháy bằng vật liệu đúng giới hạn chịu lửa.",
                "Thử áp lực đường ống, đo cách điện, đo điện trở nối đất trước khi đóng trần hoặc lấp.",
                "Lắp thiết bị, chạy thử từng hệ, sau đó chạy thử liên động báo cháy và chữa cháy.",
            }, new[] { "Biên bản thử áp, đo điện, chạy thử. Hệ phòng cháy nghiệm thu với cơ quan có thẩm quyền theo quy định." });
            Phan("Ngoài nhà, bàn giao", new[] { "NGOAI", "VESINH", "CHAYTHU", "BANGIAO" }, new[]
            {
                "Làm thoát nước ngoài nhà trước, sau đó đến nền đường, sân, vỉa hè, cây xanh.",
                "Dọn sạch công trình, sửa các lỗi trong danh sách nghiệm thu nội bộ.",
                "Chạy thử toàn bộ hệ thống, hướng dẫn người vận hành.",
                "Bàn giao công trình cùng hồ sơ hoàn công, quy trình bảo trì, chìa khoá và phiếu bảo hành.",
            });
            int stt = 0;
            foreach (var p in phan.OrderBy(p => p.Viec.Min(v => v.BatDau))) In(++stt, p.Ten, p.Viec, p.Buoc, p.KiemTra);
        }

        private static void ChatLuong(TaiLieu t, MoHinhDaDung m, KetQuaTienDo td)
        {
            t.Muc(1, "7. Quản lý chất lượng và nghiệm thu");
            t.Muc(2, "7.1. Vật liệu, thí nghiệm");
            var hang = new List<string[]>
            {
                new[] { "Bê tông", "Đo độ sụt từng xe. Mẫu 150 × 150 × 150 mm, mỗi tổ 3 viên. Cột, dầm, sàn: mỗi 20 m³ một tổ. Nền: mỗi 200 m³ một tổ", "TCVN 4453:1995" },
                new[] { "Cốt thép", "Chứng chỉ từng lô, thử kéo và uốn theo lô", "TCVN 1651:2018" },
            };
            if (m.KetCau.VatLieuKhung == VatLieuKc.Thep) hang.Add(new[] { "Thép kết cấu, bu lông, đường hàn", "Chứng chỉ, thử kéo, kiểm tra bằng mắt và siêu âm theo chỉ định", "TCVN 170:2007" });
            if (CoCoc(m)) hang.Add(new[] { "Cọc", "Chứng chỉ xuất xưởng, kiểm tra ngoại quan, nén tĩnh cọc thử, số cọc thử theo thiết kế", LaCocLyTam(m) ? "TCVN 7888:2014, 9393:2012, 9394:2012" : "TCVN 9393:2012, 9394:2012" });
            hang.Add(new[] { "Đất đắp, cấp phối", "Thí nghiệm độ chặt từng lớp", "TCVN 4447:2012" });
            t.Bang(new[] { "Đối tượng", "Cách kiểm tra", "Căn cứ" }, hang, "KIỂM TRA VẬT LIỆU", new double[] { 24, 52, 24 });
            t.Muc(2, "7.2. Nghiệm thu, hồ sơ");
            foreach (var d in new[]
            {
                "Tổ đội tự kiểm tra, kỹ sư nhà thầu kiểm tra lại, sau đó mới gửi đề nghị nghiệm thu cho giám sát.",
                "Giám sát nghiệm thu công việc trong 24 giờ kể từ khi nhận đề nghị (Nghị định 207/2026/NĐ-CP, Điều 22). Chưa nghiệm thu thì không làm việc che khuất.",
                "Nghiệm thu giai đoạn và nghiệm thu hoàn thành theo Điều 23 và Điều 24 của Nghị định 207/2026/NĐ-CP.",
                "Ghi nhật ký thi công hằng ngày, lập bản vẽ hoàn công theo Phụ lục II của Nghị định 207/2026/NĐ-CP.",
                "Việc không đạt phải lập biên bản, có biện pháp sửa được duyệt và nghiệm thu lại.",
            }) t.Doan("– " + d);
        }

        private static void AnToan(TaiLieu t, MoHinhDaDung m, KetQuaTienDo td)
        {
            t.Muc(1, "8. An toàn, phòng cháy, môi trường");
            t.Muc(2, "8.1. Nguy hiểm chính và biện pháp");
            var h = new List<string[]>();
            void N(bool co, string a, string b) { if (co) h.Add(new[] { a, b }); }
            N(Co(td, "COC_EP", "COC_LT"), "Lật máy ép, rơi cọc, đổ đối trọng", "Nền máy đứng được san phẳng, rải tấm thép. Xếp đối trọng cân hai bên. Không đứng dưới cọc đang cẩu");
            N(Co(td, "DAO"), "Sạt hố đào, ngã xuống hố", "Mái dốc hoặc chống vách, rào quanh hố, có thang lên xuống, không chất tải sát mép");
            N(Co(td, "LD_COT", "LD_KEO", "LD_DAM"), "Đổ cột, kèo khi lắp", "Néo tạm đủ hai phương, lắp khoang có giằng trước, không để kèo đứng một mình qua đêm khi chưa giằng");
            N(true, "Ngã cao", "Dây an toàn móc vào dây cứu sinh, lan can mép sàn và lỗ mở, lưới đỡ, giàn giáo có sàn thao tác kín");
            N(true, "Vật rơi", "Khoanh vùng cấm dưới chỗ làm trên cao, dụng cụ buộc dây, đội mũ bảo hộ");
            N(true, "Cẩu lắp", "Kiểm định cẩu và cáp, có người ra tín hiệu, không vượt bảng tải, chân cẩu kê tấm lót");
            N(Co(td, "DS_VK", "SAN", "DAM_BT"), "Sập giàn giáo, cây chống", "Có bản tính, nghiệm thu trước khi đổ bê tông, theo dõi trong lúc đổ, không tháo sớm");
            N(true, "Điện giật", "Thiết bị chống dòng rò, nối đất, cáp không nằm trong nước, chỉ thợ điện được sửa");
            N(true, "Xe máy trong công trường", "Tách lối người và lối xe, còi lùi, người dẫn xe, giới hạn tốc độ");
            t.Bang(new[] { "Nguy hiểm", "Biện pháp" }, h, "NHẬN DIỆN NGUY HIỂM", new double[] { 30, 70 });
            t.Muc(2, "8.2. Nội quy, huấn luyện, sức khoẻ");
            foreach (var d in new[]
            {
                "Người mới vào công trường phải được huấn luyện an toàn và khám sức khoẻ phù hợp công việc. Đầu ca họp ngắn nhắc nguy hiểm trong ngày.",
                "Mọi người đội mũ, đi giày, mặc áo phản quang. Làm trên cao đeo dây an toàn toàn thân. Hàn, cắt có kính và găng.",
                "Cấm rượu bia, cấm tự ý tháo rào chắn, lan can, thiết bị an toàn.",
                "Việc nguy hiểm (cẩu lắp, làm trên cao, hàn cắt, vào chỗ kín) phải có phiếu cho phép của cán bộ an toàn.",
                "Có tủ thuốc, người biết sơ cứu, nước uống và chỗ nghỉ. Ngày nắng nóng giảm việc ngoài trời giữa trưa.",
            }) t.Doan("– " + d);
            t.Muc(2, "8.3. Phòng cháy khi thi công");
            foreach (var d in new[]
            {
                "Lập đội chữa cháy công trường, có bình chữa cháy ở kho, lán trại, tủ điện và chỗ hàn cắt.",
                "Khi hàn cắt: dọn vật dễ cháy, che chắn tia lửa, có người trực bình chữa cháy và kiểm tra lại sau khi nghỉ. Không hàn cạnh panel, xốp, sơn chưa khô.",
                "Kho sơn, dung môi, bình khí để riêng, thông thoáng, cấm lửa.",
                "Giữ đường cho xe chữa cháy vào tới công trình.",
            }) t.Doan("– " + d);
            t.Muc(2, "8.4. Môi trường, hàng xóm");
            foreach (var d in new[]
            {
                "Tưới nước chống bụi, phủ bạt xe chở đất và vật liệu rời, rửa bánh xe trước khi ra đường.",
                "Lắng nước hố móng, nước rửa xe trước khi xả. Phân loại rác xây dựng, dầu mỡ và sơn thừa giao đơn vị có chức năng.",
                "Hạn chế việc gây ồn ban đêm. Kiểm tra và chụp ảnh hiện trạng nhà bên cạnh trước khi " + (CoCoc(m) ? "ép cọc" : "đào móng") + ".",
            }) t.Doan("– " + d);
            t.Muc(2, "8.5. Mưa bão và trường hợp khẩn cấp");
            foreach (var d in new[]
            {
                "Theo dõi dự báo thời tiết. Trước bão: hạ cần cẩu, néo khung và giàn giáo, buộc tấm lợp, đưa người ra khỏi lán trại yếu.",
                "Mưa lớn: ngừng đổ bê tông ngoài trời, che phần vừa đổ, bơm nước hố móng, kiểm tra vách đào trước khi làm lại.",
                "Khi có tai nạn: dừng việc, sơ cứu, gọi 115, giữ hiện trường, báo chỉ huy trưởng và chủ đầu tư.",
                "Khi cháy: báo động, cắt điện, chữa cháy ban đầu, gọi 114, đưa người ra điểm tập kết và điểm danh.",
            }) t.Doan("– " + d);
        }
    }
}
