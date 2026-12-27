using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.RaSoat;
using static NhaXuong.Core.ThuyetMinh.TmChung;

namespace NhaXuong.Core.ThuyetMinh
{
    /// <summary>Tập thuyết minh thiết kế kiến trúc. Mọi kích thước, diện tích, số lượng đọc từ cùng mô hình với bản vẽ;
    /// việc phần mềm không có số liệu (khu đất, cơ điện…) để ô trống cho kỹ sư.</summary>
    public static class ThuyetMinhKienTruc
    {
        /// <param name="matTien">Khối lượng trang trí mặt tiền (mô tả, đơn vị, diễn giải, giá trị), lấy từ bản vẽ mặt tiền.</param>
        public static TaiLieu Tao(MoHinhDaDung m, string ngay, IReadOnlyList<(string MoTa, string DonVi, string DienGiai, double GiaTri)>? matTien = null, CanCuThuyetMinh? canCu = null)
        {
            var ct = m.CongTrinh;
            var kt = m.KienTruc;
            var t = Bia("THUYẾT MINH THIẾT KẾ KIẾN TRÚC", m, ngay, "KIẾN TRÚC",
                "Kích thước, diện tích, số lượng trong tập này lấy từ mô hình của phần mềm theo thông số đã nhập, khớp với bản vẽ xuất cùng phương án. Kiến trúc sư, kỹ sư có chứng chỉ hành nghề kiểm tra, bổ sung các ô còn trống và ký trước khi phát hành.",
                "THIẾT KẾ", "KIỂM TRA", "CHỦ TRÌ KIẾN TRÚC");

            t.Muc(1, "1. Căn cứ thiết kế");
            (canCu ?? CanCuThuyetMinh.MacDinh()).In(t, PhanThuyetMinh.KienTruc, m);

            QuyMo(t, m);
            MatBang(t, m);
            MatDungMatCat(t, m, matTien);
            VatLieu(t, m);
            Mai(t, m);
            Cua(t, m);
            Thang(t, m);
            VeSinh(t, m);
            PhongChay(t, m);
            NgoaiNha(t, m);

            t.Muc(1, "12. Phần kỹ sư bổ sung");
            OKySu(t, "Phần mềm không có số liệu cho các mục dưới đây. Kỹ sư điền trước khi phát hành.",
                ("Diện tích khu đất, ranh giới, mật độ xây dựng, hệ số sử dụng đất, tỷ lệ cây xanh", "theo quy hoạch được duyệt"),
                ("Chỉ giới xây dựng, khoảng lùi, khoảng cách tới nhà bên cạnh", "theo tổng mặt bằng"),
                ("Cấp công trình, thời hạn sử dụng theo thiết kế", "QCVN 03:2022/BXD"),
                ("Dây chuyền công nghệ, máy móc, số ca, số người", "theo chủ đầu tư"),
                ("Lối đi, vệ sinh cho người khuyết tật", "QCVN 10:2024/BXD"),
                ("Chiếu sáng, cấp điện, chống sét", "theo hồ sơ điện"),
                ("Cấp nước, xử lý nước thải, thông gió cơ khí", "theo hồ sơ nước, thông gió"),
                ("Hệ thống báo cháy, chữa cháy, hút khói", "theo hồ sơ phòng cháy"),
                ("Đánh giá tác động môi trường", "theo hồ sơ môi trường"));
            return t;
        }

        private static List<string[]> Cap(params (string A, string B)[] ds) => ds.Where(d => d.B != "").Select(d => new[] { d.A, d.B }).ToList();
        private static void Bang2(TaiLieu t, string tieuDe, List<string[]> hang) => t.Bang(new[] { "Nội dung", "Thông số" }, hang, tieuDe, new double[] { 42, 58 });

        /// <summary>Diện tích xây dựng theo mép ngoài tường bao (và khối văn phòng ghép ngoài), diện tích sàn từng tầng, m².</summary>
        public static (double XayDung, List<(string Ten, double DienTich)> San) DienTich(MoHinhDaDung m)
        {
            var kt = m.KienTruc;
            var n = kt.Nen;
            double nha = (n.XMax - n.XMin) * (n.YMax - n.YMin) / 1e6;
            var vp = kt.VungVanPhong;
            double hopVp = vp == null ? 0 : (vp.X1 - vp.X0) * (vp.Y1 - vp.Y0) / 1e6;
            bool ngoai = vp?.NgoaiXuong == true;
            var san = new List<(string, double)> { (m.CongTrinh.ChuTheoNha(kt.SoTangXuong > 1 ? "Tầng 1" : vp != null ? "Nền nhà xưởng" : "Tầng 1"), nha) };
            foreach (var s in kt.NhieuTang?.San ?? new List<SanTangDinhVi>()) san.Add(($"Tầng {s.Tang}", s.DienTich));
            if (vp != null)
                for (int i = ngoai ? 1 : 2; i <= m.CongTrinh.KhoiVanPhong!.SoTang; i++) san.Add(($"Khối văn phòng tầng {i}", hopVp));
            return (nha + (ngoai ? hopVp : 0), san);
        }

        private static void QuyMo(TaiLieu t, MoHinhDaDung m)
        {
            var ct = m.CongTrinh;
            var kt = m.KienTruc;
            t.Muc(1, "2. Quy mô công trình");
            t.Muc(2, "2.1. Đặc điểm chung");
            var nhip = ct.KhoiNha.Nhip;
            string soTang = kt.SoTangXuong > 1 ? $"{kt.SoTangXuong} tầng" : "1 tầng";
            t.Doan($"{ct.ThongTin.Ten} là {ct.ChuTheoNha("nhà xưởng")} {soTang}, {TenKhung(m)}, kích thước theo trục {M(m.LuoiTruc.ChieuRong)} × {M(m.LuoiTruc.ChieuDai)} m, gồm {nhip.Count} nhịp và {m.BuocCot.Count} bước cột." +
                   (ct.KhoiVanPhong is { } vp ? $" Khối văn phòng {vp.SoTang} tầng {(vp.LaNgoaiXuong() ? "ghép ngoài nhà xưởng, tách bằng khe lún" : "đặt trong nhà xưởng")}." : "") +
                   (ct.CauTruc.Count > 0 ? $" Nhà có {ct.CauTruc.Sum(c => c.SoLuong)} cầu trục." : ""));
            var (xd, san) = DienTich(m);
            Bang2(t, "THÔNG SỐ CHÍNH", Cap(
                ("Kích thước theo trục (rộng × dài)", $"{M(m.LuoiTruc.ChieuRong)} × {M(m.LuoiTruc.ChieuDai)} m"),
                ("Nhịp ngang nhà", Gom(nhip)),
                ("Bước cột dọc nhà", Gom(m.BuocCot)),
                ("Số tầng", soTang),
                ("Diện tích xây dựng, theo mép ngoài tường bao", $"{S(xd, "0.#")} m²"),
                ("Tổng diện tích sàn", $"{S(san.Sum(s => s.DienTich), "0.#")} m²"),
                ("Cao độ đỉnh cột", CaoDo(kt.Mai.CaoDoDinhCot)),
                ("Cao độ đỉnh mái", CaoDo(kt.Mai.DinhMai)),
                ("Cốt nền ±0,000", ct.ThongTin.CotNen != 0 ? $"tương ứng cốt chuẩn {CaoDo(ct.ThongTin.CotNen)}" : ""),
                ("Vùng gió, dạng địa hình", $"{ct.ThongTin.DiaDiem.VungGio}, địa hình {ct.ThongTin.DiaDiem.DangDiaHinh}")));
            t.Bang(new[] { "Tầng", "Diện tích sàn (m²)" }, san.Select(s => new[] { s.Ten, S(s.DienTich, "0.#") }).Concat(new[] { new[] { "Tổng", S(san.Sum(s => s.DienTich), "0.#") } }).ToList(),
                "DIỆN TÍCH SÀN", new double[] { 60, 40 }, new[] { san.Count });
            t.Doan("Tầng 1 tính theo mép ngoài tường bao. Các tầng trên tính theo mép sàn, đã trừ ô thang và lỗ sàn.");
            if (ct.CauTruc.Count > 0)
                t.Bang(new[] { "Nhịp", "Số lượng", "Sức nâng (tấn)", "Nhịp cầu trục (m)", "Cao độ đỉnh ray", "Chế độ làm việc" },
                    ct.CauTruc.Select(c => new[] { c.Nhip.ToString(), c.SoLuong.ToString(), S(c.SucNang), M(c.NhipCauTruc), CaoDo(c.CaoDoDinhRay),
                        c.CheDoLamViec switch { CheDoLamViec.Nhe => "nhẹ", CheDoLamViec.TrungBinh => "trung bình", CheDoLamViec.Nang => "nặng", _ => "rất nặng" } }).ToList(), "CẦU TRỤC");
        }

        /// <summary>Dãy kích thước mm viết gọn, vd "2 × 6 + 8 × 7,5 m".</summary>
        public static string Gom(IEnumerable<double> ds)
        {
            var nhom = new List<(double V, int N)>();
            foreach (var d in ds)
                if (nhom.Count > 0 && Math.Abs(nhom[nhom.Count - 1].V - d) < 0.5) nhom[nhom.Count - 1] = (d, nhom[nhom.Count - 1].N + 1);
                else nhom.Add((d, 1));
            return string.Join(" + ", nhom.Select(n => n.N > 1 ? $"{n.N} × {M(n.V, "0.###")}" : M(n.V, "0.###"))) + " m";
        }

        private static void MatBang(TaiLieu t, MoHinhDaDung m)
        {
            var kt = m.KienTruc;
            var ct = m.CongTrinh;
            t.Muc(1, "3. Giải pháp mặt bằng");
            t.Muc(2, "3.1. Bố trí chung");
            if (ct.LaNhaVanPhong)
                t.Doan("Mặt bằng văn phòng có hành lang chạy dọc nhà. Phòng làm việc nằm bên hành lang để lấy sáng, thông gió qua tường ngoài. Buồng thang và khu vệ sinh đặt cùng vị trí ở các tầng để đường ống và kết cấu đi thẳng.");
            else
                t.Doan($"Gian sản xuất để trống giữa các hàng cột, nhịp {Gom(ct.KhoiNha.Nhip)}, thuận tiện đặt dây chuyền và đường xe nâng. Cửa xe, cửa thoát hiểm và cửa sổ bố trí trên tường bao theo bước cột." +
                       (kt.SoTangXuong > 1 ? " Buồng thang thoát nạn đặt sát tường ngoài và đi thẳng qua các tầng." : ""));
            if (m.KheNhiet.Count > 0) t.Doan($"Khe nhiệt đặt tại trục {string.Join(", ", m.KheNhiet.Select(k => k.TenTruc))}, bề rộng giữa hai hàng cột {S(m.KheNhiet[0].BeRong)} mm.");
            foreach (var b in kt.NhieuTang?.Buong ?? new List<BuongThangDinhVi>())
                t.Doan($"– {(b.LaThangMay ? "Thang máy hàng" : "Buồng thang")} {b.Ma}: {M(b.X1 - b.X0)} × {M(b.Y1 - b.Y0)} m{(b.ViTri == "" ? "" : ", " + ct.ChuTheoNha(b.ViTri))}.");
            if (kt.NhieuTang?.DocXe is { } d)
                t.Doan($"– Dốc xe chạy dọc trục {d.Truc}: làn xe rộng {M(d.RongLanXe)} m, độ dốc {S(d.DoDoc)}%, kết cấu tách rời nhà.");
            if (kt.Phong.Count > 0)
            {
                t.Muc(2, "3.2. Bảng phòng");
                t.Bang(new[] { "Tầng", "Tên phòng", "Kích thước theo tim tường (m)", "Diện tích thông thuỷ (m²)" },
                    kt.Phong.OrderBy(p => p.Tang).Select(p => new[] { p.Tang.ToString(), p.Ten, $"{M(p.X1 - p.X0)} × {M(p.Y1 - p.Y0)}", S(p.DienTich, "0.0") }).ToList(), "BẢNG DIỆN TÍCH PHÒNG", new double[] { 8, 44, 26, 22 });
            }
            else t.Doan("Mặt bằng không khai báo phòng riêng; toàn bộ diện tích là " + ct.ChuTheoNha("gian xưởng") + ".");
        }

        private static void MatDungMatCat(TaiLieu t, MoHinhDaDung m, IReadOnlyList<(string MoTa, string DonVi, string DienGiai, double GiaTri)>? matTien)
        {
            var kt = m.KienTruc;
            t.Muc(1, "4. Giải pháp mặt đứng, mặt cắt");
            t.Muc(2, "4.1. Mặt đứng");
            var bao = kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe).ToList();
            var tam = bao.Where(w => w.LoaiTam != LoaiTamBaoChe.Khong).Select(w => TenTam(w.LoaiTam, w.DayTam)).Distinct().ToList();
            if (bao.Count > 0 && bao.All(w => w.CaoXay >= kt.Mai.CaoDoDinhCot - 1))
                t.Doan("Mặt đứng là tường xây suốt chiều cao tới đỉnh cột. Cửa sổ, cửa đi đặt đều theo bước cột nên nhịp mặt đứng khớp với kết cấu.");
            else t.Doan($"Mặt đứng gồm {(bao.Any(w => w.CaoXay > 0) ? "phần tường xây phía dưới" + (tam.Count > 0 ? " và " : "") : "")}{(tam.Count > 0 ? string.Join(", ", tam) + " phía trên" : "")}. Cửa sổ, cửa đi đặt đều theo bước cột nên nhịp mặt đứng khớp với kết cấu.");
            if (matTien is { Count: > 0 })
            {
                t.Doan("Mặt tiền có phần trang trí theo mẫu đã chọn trên phần mềm:");
                t.Bang(new[] { "Hạng mục", "Đơn vị", "Khối lượng" }, matTien.GroupBy(x => (x.MoTa, x.DonVi)).Select(g => new[] { DauHoa(System.Text.RegularExpressions.Regex.Replace(g.Key.MoTa, "^(Cung cấp, lắp dựng|Gia công, lắp đặt) ", "")), g.Key.DonVi, S(g.Sum(x => x.GiaTri)) }).ToList(), "TRANG TRÍ MẶT TIỀN", new double[] { 66, 14, 20 });
            }
            foreach (var o in kt.OpTrangTri) t.Doan($"– Ốp trang trí mặt trục {o.Truc}: {o.VatLieu}, dài {M(o.S1 - o.S0)} m, từ {CaoDo(o.Z0)} đến {CaoDo(o.Z1)}.");
            t.Muc(2, "4.2. Mặt cắt, cao độ");
            var moc = kt.Mai.CaoDo.Select(c => (Ten: m.CongTrinh.ChuTheoNha(c.Ten), c.CaoDo)).ToList();
            foreach (var s in kt.NhieuTang?.San ?? new List<SanTangDinhVi>()) if (!moc.Any(c => Math.Abs(c.CaoDo - s.Z) < 1 && c.Ten.Contains("TẦNG"))) moc.Add(($"MẶT SÀN TẦNG {s.Tang}", s.Z));
            t.Bang(new[] { "Vị trí", "Cao độ (m)" }, moc.OrderBy(c => c.CaoDo).Select(c => new[] { m.CongTrinh.LaNhaVanPhong ? c.Ten.Replace("NỀN XƯỞNG", "NỀN NHÀ") : c.Ten, CaoDo(c.CaoDo) }).ToList(), "CÁC CAO ĐỘ CHÍNH", new double[] { 60, 40 });
            if (kt.NhieuTang is { } nt)
                t.Doan("Chiều cao tầng: " + string.Join("; ", Enumerable.Range(1, nt.SoTang).Select(i => $"tầng {i} cao {M(i < nt.SoTang ? nt.ZTang(i + 1) - nt.ZTang(i) : kt.Mai.CaoDoDinhCot - nt.ZTang(i))} m{(i == nt.SoTang ? " tới đỉnh cột" : "")}")) + ".");
        }

        private static string TenTam(LoaiTamBaoChe l, double day) => l switch
        {
            LoaiTamBaoChe.Ton1Lop => $"tôn một lớp dày {S(day)} mm", LoaiTamBaoChe.PanelEps => $"panel EPS dày {S(day)} mm", LoaiTamBaoChe.PanelPu => $"panel PU dày {S(day)} mm",
            LoaiTamBaoChe.PanelBongKhoang => $"panel bông khoáng dày {S(day)} mm", _ => "",
        };

        private static string TenVatLieu(VatLieuCat v) => v switch
        {
            VatLieuCat.GachDac => "gạch đặc", VatLieuCat.GachRong => "gạch rỗng", VatLieuCat.Block => "gạch block", VatLieuCat.Panel => "panel", VatLieuCat.Ton => "tôn", _ => "thạch cao",
        };

        private static void VatLieu(TaiLieu t, MoHinhDaDung m)
        {
            var kt = m.KienTruc;
            t.Muc(1, "5. Vật liệu, cấu tạo tường và nền");
            t.Muc(2, "5.1. Tường");
            var hang = new List<string[]>();
            foreach (var g in kt.Tuong.GroupBy(w => (w.TenLoai, w.VatLieu, Day: Math.Round(w.Day), Cao: w.Loai == LoaiTuong.BaoChe ? w.CaoXay : -1, Tam: w.Loai == LoaiTuong.BaoChe ? TenTam(w.LoaiTam, w.DayTam) : "")).OrderBy(g => g.Key.TenLoai))
            {
                var k = g.Key;
                bool xay = k.Cao != 0;
                string cau = xay ? $"xây {TenVatLieu(k.VatLieu)} dày {S(k.Day)} mm" : "không xây";
                if (k.VatLieu is VatLieuCat.Panel or VatLieuCat.Ton or VatLieuCat.ThachCao && xay) cau = $"vách {TenVatLieu(k.VatLieu)} dày {S(k.Day)} mm";
                if (k.Cao > 0) cau += $", cao {(g.First().ToiMai ? "tới mái" : M(k.Cao) + " m")}";
                if (k.Tam != "") cau += (k.Cao >= kt.Mai.CaoDoDinhCot - 1 ? "; phần trên đỉnh cột là " : xay ? "; phía trên là " : "; ") + k.Tam;
                hang.Add(new[] { k.TenLoai, cau, S(g.Sum(w => w.ChieuDai) / 1000, "0.#") });
            }
            t.Bang(new[] { "Loại", "Cấu tạo", "Tổng chiều dài (m)" }, hang, "CẤU TẠO TƯỜNG", new double[] { 20, 60, 20 });
            var mau = kt.Tuong.SelectMany(w => new[] { w.MaMauXay, w.MaMauTren })
                .Concat(GiaoDien.KichThuocCoBan.CoXenKe(m.CongTrinh) && !m.CongTrinh.LaNhaVanPhong ? new[] { m.CongTrinh.KienTruc?.MauTuongSang, m.CongTrinh.KienTruc?.MauTuongDam } : new string?[0]).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            if (mau.Count > 0) t.Doan("Màu hoàn thiện đã nhập: " + string.Join("; ", mau) + ".");
            t.Muc(2, "5.2. Nền, sàn");
            if (kt.Mai.LopNen.Count > 0)
            {
                t.Doan(m.CongTrinh.ChuTheoNha("Cấu tạo nền nhà xưởng từ trên xuống:"));
                foreach (var l in kt.Mai.LopNen) t.Doan("– " + m.CongTrinh.ChuTheoNha(l));
            }
            if (kt.Nen.KheCoGianX > 0 && kt.Nen.KheCoGianY > 0) t.Doan($"Khe co giãn nền chia ô {M(kt.Nen.KheCoGianX)} × {M(kt.Nen.KheCoGianY)} m.");
            if (kt.NhieuTang is { } nt) t.Doan($"Sàn các tầng bằng bê tông cốt thép dày {S(nt.DaySan)} mm, hoạt tải đã nhập {S(nt.HoatTaiSan)} kN/m².");
        }

        private static void Mai(TaiLieu t, MoHinhDaDung m)
        {
            var mai = m.KienTruc.Mai;
            t.Muc(1, "6. Mái và thoát nước mái");
            string dang = mai.Dang switch
            {
                DangMai.HaiMaiDoc => "hai mái dốc", DangMai.MotMaiDoc => "một mái dốc", DangMai.RangCua => "mái răng cưa", _ => "mỗi nhịp hai mái dốc, máng xối giữa các nhịp",
            };
            t.Doan($"Mái dạng {dang}, độ dốc {S(mai.DoDoc)}%, diện tích mái chiếu bằng {S(mai.DienTichMai, "0.#")} m²." + (mai.ChanMai is { } c ? $" Quanh nhà có tường chắn mái, đỉnh ở cao độ {CaoDo(c.ZDinh)}." : ""));
            t.Doan("Các lớp mái từ trên xuống:");
            foreach (var l in mai.LopMai) t.Doan("– " + l);
            foreach (var g in mai.CuaTroi.GroupBy(x => x.Ten)) t.Doan($"– {g.Key}: {g.Count()} dãy, rộng {M(g.First().Rong)} m, cao {M(g.First().Cao)} m, tổng chiều dài {S(g.Sum(x => x.X1 - x.X0) / 1000, "0.#")} m, thoát khí nóng tự nhiên.");
            if (mai.TamLaySang.Count > 0) t.Doan($"– Tấm lấy sáng: {mai.VatLieuTamLaySang}, {S(mai.TamLaySang.Sum(x => x.DienTich), "0.#")} m², bằng {S(mai.TyLeLaySangThucTe, "0.#")}% diện tích mái.");
            if (mai.MangXoi.Count > 0)
            {
                t.Bang(new[] { "Máng", "Kích thước (mm)", "Dốc (%)", "Diện tích mái thu nước (m²)", "Số ống", "Ống đứng" },
                    mai.MangXoi.Select(x => new[] { x.Ma, x.KichThuoc, S(x.DoDoc), S(x.DienTichThu, "0.#"), x.Ong.Count.ToString(), x.Ong.Count == 0 ? "" : $"D{S(x.Ong[0].DuongKinh)} {x.Ong[0].VatLieu}" }).ToList(), "MÁNG XỐI, ỐNG THOÁT NƯỚC MÁI", new double[] { 10, 18, 10, 24, 10, 28 });
                foreach (var cc in mai.MangXoi.Select(x => x.CanCu).Where(x => x != "").Distinct()) t.Doan("Căn cứ chọn số ống: " + cc);
            }
        }

        private static string TenCua(LoaiCua l) => l switch
        {
            LoaiCua.CuaCuon => "Cửa cuốn", LoaiCua.CuaTruot => "Cửa trượt", LoaiCua.CuaDi1Canh => "Cửa đi một cánh", LoaiCua.CuaDi2Canh => "Cửa đi hai cánh",
            LoaiCua.CuaThoatHiem => "Cửa thoát hiểm", LoaiCua.CuaSo => "Cửa sổ", LoaiCua.Louver => "Cửa chớp thông gió", _ => "Cửa trời",
        };

        private static void Cua(TaiLieu t, MoHinhDaDung m)
        {
            var kt = m.KienTruc;
            t.Muc(1, "7. Cửa, lấy sáng và thông gió");
            t.Bang(new[] { "Mã", "Loại", "Rộng × cao (mm)", "Số lượng", "Vật liệu" },
                kt.ThongKeCua.Select(n => new[] { n.Ma, TenCua(n.Loai), $"{S(n.Rong)} × {S(n.Cao)}", n.SoLuong.ToString(), n.VatLieu }).ToList(), "THỐNG KÊ CỬA", new double[] { 9, 20, 18, 11, 42 });
            double kinh = kt.ThongKeCua.Where(n => n.Loai == LoaiCua.CuaSo).Sum(n => n.Rong * n.Cao * n.SoLuong) / 1e6, san = DienTich(m).San.Sum(s => s.DienTich);
            double sang = kt.Mai.TamLaySang.Sum(x => x.DienTich);
            t.Doan($"Tổng diện tích lỗ cửa sổ {S(kinh, "0.#")} m²{(sang > 0 ? $", tấm lấy sáng mái {S(sang, "0.#")} m²" : "")}, cộng lại bằng {S((kinh + sang) / san * 100, "0.#")}% diện tích sàn. Kỹ sư kiểm tra độ rọi theo công năng từng khu.");
        }

        private static void Thang(TaiLieu t, MoHinhDaDung m)
        {
            var kt = m.KienTruc;
            t.Muc(1, "8. Cầu thang");
            if (kt.CauThang.Count == 0) { t.Doan("Công trình không có cầu thang."); return; }
            t.Bang(new[] { "Mã", "Từ tầng", "Vật liệu", "Số bậc", "Bậc cao × rộng (mm)", "Rộng vế (mm)", "Lan can cao (mm)", "Kiểm tra" },
                kt.CauThang.Select(c => new[] { c.Ma, $"{c.TangChan} lên {c.TangDinh}", c.VatLieu switch { VatLieuCauThang.Btct => "bê tông cốt thép", _ => "thép" }, c.SoBac.ToString(), $"{S(c.H, "0.#")} × {S(c.B, "0.#")}", S(c.RongVe), S(c.CaoLanCan), c.DatTatCa ? "Đạt" : "Cần xem" }).ToList(),
                "CẦU THANG", new double[] { 9, 11, 17, 9, 18, 12, 12, 12 }, kt.CauThang.Select((c, i) => (c, i)).Where(x => !x.c.DatTatCa).Select(x => x.i));
            foreach (var g in kt.CauThang.SelectMany(c => c.KiemTra.Where(k => !k.Dat).Select(k => $"– {c.Ma}: {k.Ten} {k.GiaTri}, giới hạn {k.GioiHan}.")).Distinct()) t.Doan(g);
        }

        private static void VeSinh(TaiLieu t, MoHinhDaDung m)
        {
            var kt = m.KienTruc;
            t.Muc(1, "9. Khu vệ sinh");
            if (kt.ThietBiVs.Count == 0) { t.Doan("Chưa nhập số người nên chưa bố trí khu vệ sinh. Kỹ sư nhập số nam, số nữ mỗi ca để phần mềm tính số thiết bị."); return; }
            int Dem(int tang, LoaiThietBiVs l) => kt.ThietBiVs.Count(x => x.Tang == tang && x.Loai == l);
            t.Bang(new[] { "Tầng", "Xí bệt", "Tiểu nam", "Bàn lavabo", "Phễu thu" }, kt.ThietBiVs.Select(x => x.Tang).Distinct().OrderBy(x => x).Select(x => new[]
                { x.ToString(), Dem(x, LoaiThietBiVs.XiBet).ToString(), Dem(x, LoaiThietBiVs.TieuNam).ToString(), Dem(x, LoaiThietBiVs.Lavabo).ToString(), Dem(x, LoaiThietBiVs.PheuThu).ToString() }).ToList(), "THIẾT BỊ VỆ SINH");
            var ng = m.CongTrinh.KienTruc?.VeSinhTheoNguoi;
            if (kt.KhuVeSinh.Any(k => k.Them == null) && ng != null) t.Doan($"Số thiết bị tính theo số người đã nhập cho mỗi tầng: {ng.SoNam ?? 0} nam, {ng.SoNu ?? 0} nữ, căn cứ {SoThietBiVeSinh.CanCu}.");
            if (kt.KhuVeSinh.Any(k => k.Them != null)) t.Doan($"Khu vệ sinh đặt thêm, số thiết bị tính theo số người mỗi tầng: {string.Join("; ", kt.KhuVeSinh.Where(k => k.Them != null).Select(k => $"WC{k.Thu} {ng!.Them[k.Them!.Value].SoNam ?? 0} nam, {ng.Them[k.Them.Value].SoNu ?? 0} nữ"))}, căn cứ {SoThietBiVeSinh.CanCu}.");
        }

        private static void PhongChay(TaiLieu t, MoHinhDaDung m)
        {
            var ct = m.CongTrinh;
            t.Muc(1, "10. Thoát nạn, phòng cháy");
            var kq = RaSoatTieuChuan.Chay(m);
            t.Bang(new[] { "Thông số", "Giá trị", "Nguồn" }, kq.ThongSo.Select(x => new[] { ct.ChuTheoNha(x.Ten), ct.ChuTheoNha(x.GiaTri), ct.ChuTheoNha(Nguon(x.Nguon)) }).ToList(), "THÔNG SỐ PHÒNG CHÁY", new double[] { 40, 28, 32 });
            if (GhiChuPhongChay.Dong(ct) is { } g) t.Doan(g);
            if (m.KienTruc.NhieuTang is { KhoangCachThoatNan.Count: > 0 } nt)
                t.Doan($"Khoảng cách xa nhất tới lối ra thoát nạn: {string.Join("; ", nt.KhoangCachThoatNan.Select(k => $"tầng {k.Tang} {S(k.DoDuoc, "0.#")} m"))}. Giới hạn {S(nt.KhoangCachGioiHan, "0.#")} m ({System.Text.RegularExpressions.Regex.Replace(ct.ChuTheoNha(nt.CanCuKhoangCach), @"(\d+)\.(\d+)(?= (m|nghìn))", "$1,$2")}).");
            int khong = kq.Muc.Count(x => x.KetLuan == KetLuan.KhongDat);
            t.Doan($"Phần mềm rà soát {kq.Muc.Count} mục theo tiêu chuẩn: {kq.SoDat} mục đạt, {khong} mục cần xem lại, {kq.Muc.Count(x => x.KetLuan == KetLuan.ChuaKiemTra)} mục chưa đủ số liệu để kiểm tra.");
            if (khong > 0)
                t.Bang(new[] { "Vị trí", "Nội dung", "Giá trị", "Giới hạn", "Căn cứ" }, kq.Muc.Where(x => x.KetLuan == KetLuan.KhongDat)
                    .GroupBy(x => (x.Ma, x.TenQuyTac, x.GiaTri, x.GioiHan, x.CanCu)).Select(x => new[] { ct.ChuTheoNha(string.Join("; ", x.Select(y => y.DoiTuong != "" ? y.DoiTuong : y.ViTri).Where(y => y != "").Distinct().Take(4)) + (x.Count() > 4 ? $"… ({x.Count()} chỗ)" : "")), ct.ChuTheoNha(x.Key.TenQuyTac), ct.ChuTheoNha(x.Key.GiaTri), ct.ChuTheoNha(x.Key.GioiHan), x.Key.CanCu }).ToList(),
                    "CÁC MỤC CẦN XEM LẠI", new double[] { 18, 26, 18, 18, 20 });
            t.Doan("Kỹ sư phòng cháy kiểm tra hạng nguy hiểm cháy, bậc chịu lửa và số người trước khi thẩm duyệt.");
        }

        /// <summary>Nguồn số liệu của bộ rà soát ghi theo tên ô trong tệp phương án; đổi sang lời cho người đọc thuyết minh.</summary>
        private static string Nguon(string s) => System.Text.RegularExpressions.Regex.Replace(s, @" – NHẬP raSoat\.\w+ ĐỂ CHÍNH XÁC", ", kỹ sư nhập số thật")
            .Replace("nhập (raSoat)", "đã nhập").Replace("mặc định cấu hình", "giá trị mặc định, kỹ sư xác nhận");

        private static void NgoaiNha(TaiLieu t, MoHinhDaDung m)
        {
            var n = m.KienTruc.Nen;
            t.Muc(1, "11. Ngoài nhà");
            t.Doan($"Sân quanh nhà ở cao độ {CaoDo(n.CotNgoaiNha)} so với nền trong nhà." + (n.RongViaHe > 0 ? $" Vỉa hè quanh nhà rộng {M(n.RongViaHe)} m." : "") + (n.RongRanh > 0 ? $" Rãnh thoát nước rộng {S(n.RongRanh)} mm." : ""));
            foreach (var g in n.Ram.GroupBy(r => Math.Round(r.DoDoc, 1))) t.Doan($"– {g.Count()} đường dốc vào cửa xe, độ dốc {S(g.Key)}%.");
            foreach (var c in m.KienTruc.TamCap) t.Doan($"– Tam cấp trước cửa {c.Cua.Ma}: {c.SoBac} bậc, bậc {S(c.CaoBac)} × {S(c.RongBac)} mm.");
            t.Doan("Đường nội bộ, bãi đỗ xe và đường cho xe chữa cháy theo bản vẽ tổng mặt bằng.");
        }
    }
}
