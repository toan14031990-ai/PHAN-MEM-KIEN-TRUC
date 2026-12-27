using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.NhapNhanh
{
    public sealed class KetQuaDungNhanh
    {
        public CongTrinh CongTrinh { get; init; } = new();
        /// <summary>Các ô sau khi đã điền mặc định (để hiển thị lại trên form).</summary>
        public ThongSoNhanh ThongSo { get; init; } = new();
        /// <summary>Khoá các ô lấy giá trị mặc định (người dùng / mẫu không nhập).</summary>
        public HashSet<string> OMacDinh { get; init; } = new();
        public DanhSachThongBao ThongBao { get; init; } = new();
    }

    /// <summary>
    /// Dựng tệp mô hình trung tâm (<see cref="CongTrinh"/>) từ các ô nhập nhanh. Ô trống lấy mặc định (ghi rõ),
    /// cao độ đỉnh ray và λ cầu trục tự chọn rồi thử bằng chính bộ kiểm tra khe hở của mô hình (mốc 3) cho tới khi đạt.
    /// </summary>
    public static partial class DungTuThongSo
    {
        public const double NhipToiDaThep = 36000, NhipToiDaBtct = 24000;
        public const double ChieuDaiVanPhongMacDinh = 12000;
        /// <summary>Xưởng nhiều tầng: tầng trên cùng cao ít nhất, và đỉnh ray cách sàn tầng đó ít nhất (cùng mức với kiểm tra của mô hình), mm.</summary>
        private const double TangTrenCungMin = 4000, RayTrenSanMin = 3500;

        public static KetQuaDungNhanh Dung(ThongSoNhanh vao, QuyTacKienTruc? qkt = null)
        {
            qkt ??= QuyTacKienTruc.MacDinh();
            if (vao.NhaVanPhong == true) return DungNhaVanPhong(vao, qkt);
            var tb = new DanhSachThongBao();
            var md = new HashSet<string>();
            T Lay<T>(T? gt, string khoa, T macDinh) where T : struct { if (gt.HasValue) return gt.Value; md.Add(khoa); return macDinh; }

            var loai = Lay(vao.LoaiKhung, "loaiKhung", LoaiKhung.ThepTienChe);
            bool thep = loai == LoaiKhung.ThepTienChe;

            // ── nhịp ──
            List<double> nhip;
            if (vao.Nhip is { Count: > 0 })
            {
                nhip = vao.Nhip.ToList();
                if (vao.BeRong is double br && Math.Abs(br - nhip.Sum()) > 1)
                    tb.CanhBao("beRong", $"Bề rộng {ThongSoNhanh.M(br)} m khác tổng các nhịp {ThongSoNhanh.M(nhip.Sum())} m: lấy theo nhịp.");
            }
            else if (vao.BeRong is double w && w > 0)
            {
                double max = thep ? NhipToiDaThep : NhipToiDaBtct;
                int n = (int)Math.Ceiling(w / max - 1e-9);
                nhip = Enumerable.Repeat(Math.Round(w / n), n).ToList();
                md.Add("nhip");
                tb.ThongTin("nhip", $"Chưa nhập nhịp: chia bề rộng {ThongSoNhanh.M(w)} m thành {n} nhịp {ThongSoNhanh.M(nhip[0])} m (nhịp tối đa mặc định {ThongSoNhanh.M(max)} m cho khung {(thep ? "thép" : "BTCT")}).");
            }
            else { nhip = new List<double> { thep ? 24000 : 18000 }; md.Add("nhip"); md.Add("beRong"); }

            if (nhip.Count > 12 || nhip.Any(n => n < 3000 || n > 60000))
            {
                tb.Loi("nhip", $"Nhịp không hợp lý ({nhip.Count} nhịp: {string.Join(" + ", nhip.Take(6).Select(n => ThongSoNhanh.M(n)))}{(nhip.Count > 6 ? "…" : "")} m). Kiểm tra lại đơn vị (m hay mm) hoặc số nhịp.");
                nhip = nhip.Take(12).Select(n => Math.Min(Math.Max(n, 3000), 60000)).ToList();
            }
            double buoc = Lay(vao.Buoc, "buoc", 6000.0);
            double dai = Lay(vao.ChieuDai, "chieuDai", 72000.0);
            if (buoc < 3000 || buoc > 18000) { tb.Loi("buoc", $"Bước cột {ThongSoNhanh.M(buoc)} m không hợp lý: kiểm tra đơn vị."); buoc = Math.Min(Math.Max(buoc, 3000), 18000); }
            if (dai > 600000) { tb.Loi("chieuDai", $"Chiều dài nhà {ThongSoNhanh.M(dai)} m không hợp lý: kiểm tra đơn vị."); dai = 600000; }
            if (dai < buoc) { tb.Loi("chieuDai", $"Chiều dài nhà {ThongSoNhanh.M(dai)} m nhỏ hơn bước cột {ThongSoNhanh.M(buoc)} m."); dai = buoc; }
            // Dài, rộng tính phủ bì tường: trục biên lùi vào trong mép tường.
            const double lui = 220; // tường bao gạch 220, cột áp sát mặt trong tường
            var nhipDanhNghia = nhip.ToList();
            nhip = nhip.ToList(); nhip[0] -= lui; nhip[nhip.Count - 1] -= lui;
            var dsBuoc = ChiaBuoc.ChiaDeu(dai, buoc, lui);
            int soBuoc = dsBuoc.Count;

            double sucNang = Lay(vao.SucNangCauTruc, "sucNangCauTruc", 0.0);
            bool coCt = sucNang > 0;
            double hMacDinh = !coCt ? (thep ? 7000 : 7200) : sucNang <= 5 ? 8000 : sucNang <= 10 ? 9000 : sucNang <= 20 ? 10500 : 12000;
            // Xưởng nhiều tầng: cầu trục chạy ở tầng trên cùng nên đỉnh cột, đỉnh ray tính từ sàn tầng đó.
            bool nhieuTang = vao.SoTangXuong >= 2;
            double zTrenCung = nhieuTang ? (vao.SoTangXuong!.Value - 1) * (vao.ChieuCaoTangXuong ?? QuyTac.QuyTacNhieuTang.ChieuCaoTang) : 0;
            double hMax = QuyTacThietKe.MacDinh().GioiHanNhapLieu.CaoDoDinhCotMax;
            if (nhieuTang)
            {
                // Tầng trên cùng cao như các tầng dưới; vượt chiều cao cho phép thì hạ tầng này xuống mức tối thiểu.
                hMacDinh = zTrenCung + Math.Max(TangTrenCungMin, vao.ChieuCaoTangXuong ?? QuyTac.QuyTacNhieuTang.ChieuCaoTang);
                if (hMacDinh > hMax) hMacDinh = Math.Max(hMax, zTrenCung + TangTrenCungMin);
            }
            double h = Lay(vao.CaoDoDinhCot, "caoDoDinhCot", hMacDinh);
            double doc = Lay(vao.DoDocMai, "doDocMai", thep ? 10.0 : 15.0);
            bool cuaTroi = Lay(vao.CuaTroi, "cuaTroi", true);
            bool chanMai = Lay(vao.TuongChanMai, "tuongChanMai", true);

            var ct = new CongTrinh
            {
                ThongTin = new ThongTinCongTrinh
                {
                    Ten = vao.Ten ?? TenMacDinh(nhipDanhNghia.Sum(), dai),
                    HangMuc = "NHÀ XƯỞNG",
                    DiaDiem = new DiaDiem { Ten = vao.DiaDiem ?? "", VungGio = vao.VungGio ?? "II-B", DangDiaHinh = vao.DangDiaHinh ?? MoHinh.DangDiaHinh.B },
                },
                KhoiNha = new KhoiNha
                {
                    LoaiKhung = loai, KieuCotThep = vao.KieuCotThep ?? KieuCotThep.ToHop,
                    PhuongPhapThiCong = thep ? PhuongPhapThiCong.LapGhep : vao.PhuongPhapThiCong ?? PhuongPhapThiCong.LapGhep,
                    Nhip = nhip,
                    ChiaBuoc = new ChiaBuocTuDong { ChieuDaiTong = dai, BuocMongMuon = buoc },
                    CaoDoDinhCot = h,
                    DoDocMai = doc,
                    CuaTroi = cuaTroi,
                    BaoChe = new BaoChe { MepNgoaiDenTruc = lui, TinhPhuBi = true },
                    // Không tự vẽ khe nhiệt, cột đôi; nhà dài quá giới hạn vẫn có cảnh báo.
                    KheNhiet = new KheNhietKhaiBao { CheDo = CheDoKheNhiet.Khong },
                },
            };
            ct.KienTruc = new KienTruc { Mai = new MaiKhaiBaoKt { TuongChanMai = chanMai }, Tran = new TranKhaiBao { Loai = LoaiTran.ThachCaoTha, Xuong = CongViecXuong.LapRapTrungBinh, DenThang = true } };
            ct.KienTruc.ChieuCaoTuong.TuongBao = qkt.TuongBaoMacDinh.PhanXay.Cao;
            ct.KienTruc.ChieuCaoTuong.DayTuongBao = lui;
            ct.KienTruc.ChieuCaoTuong.TamTuongBao = qkt.TuongBaoMacDinh.PhanTren.Loai;
            ct.KienTruc.CuaMatTien = Lay(vao.CuaMatTien, "cuaMatTien", CuaMatTien.CuaCuon);
            ct.KienTruc.VeSinhTheoNguoi.SoNam = vao.SoNam; ct.KienTruc.VeSinhTheoNguoi.SoNu = vao.SoNu;
            if (vao.BacChiuLua != null || vao.ChuaChayTuDong != null) ct.RaSoat = new RaSoatKhaiBao { BacChiuLua = vao.BacChiuLua, CoSprinkler = vao.ChuaChayTuDong };
            if (vao.SoNam == null) md.Add("soNam"); if (vao.SoNu == null) md.Add("soNu");
            // Xưởng nhiều tầng: bước cột phải đủ chứa buồng thang, tính trước để văn phòng và khoang giằng theo đúng lưới trục.
            if (vao.SoTangXuong is int tangX && tangX >= 2)
            {
                ct.KhoiNha.NhieuTang = new NhieuTangKhaiBao { SoTang = tangX, ChieuCaoTang = new List<double> { vao.ChieuCaoTangXuong ?? QuyTac.QuyTacNhieuTang.ChieuCaoTang } };
                dsBuoc = ChiaBuoc.TuDong(ct, QuyTacThietKe.MacDinh(), qkt);
                soBuoc = dsBuoc.Count;
            }
            if (vao.Ten == null) md.Add("ten");
            if (vao.PhuongPhapThiCong == null) md.Add("phuongPhapThiCong");
            if (vao.VungGio == null) { md.Add("vungGio"); tb.ThongTin("vungGio", "Chưa nhập vùng gió: tạm lấy II-B. Hãy nhập theo địa điểm xây dựng (TCVN 2737:2023 phụ lục F)."); }
            if (vao.DangDiaHinh == null) md.Add("dangDiaHinh");

            // ── cầu trục ──
            var nhipCt = new List<int>();
            Func<int, double> rayBanDau = _ => 0;
            int soCt = 1; var cheDo = CheDoLamViec.TrungBinh;
            if (coCt)
            {
                nhipCt = (vao.NhipCoCauTruc is { Count: > 0 } ? vao.NhipCoCauTruc : Enumerable.Range(1, nhip.Count).ToList()).Distinct().OrderBy(x => x).ToList();
                if (vao.NhipCoCauTruc is not { Count: > 0 }) md.Add("nhipCoCauTruc");
                foreach (var k in nhipCt.Where(k => k < 1 || k > nhip.Count).ToList())
                {
                    tb.Loi("nhipCoCauTruc", $"Nhịp có cầu trục số {k} không tồn tại (nhà có {nhip.Count} nhịp).");
                    nhipCt.Remove(k);
                }
                soCt = Lay(vao.SoCauTrucMoiNhip, "soCauTrucMoiNhip", 1);
                cheDo = Lay(vao.CheDoCauTruc, "cheDoCauTruc", CheDoLamViec.TrungBinh);
                var g = qkt.CauTruc.Tra(sucNang);
                rayBanDau = k =>
                {
                    double L = nhip[k - 1];
                    double hKeo = thep ? Math.Max(L / qkt.TietDienSoBo.KeoThepTyLe, qkt.TietDienSoBo.KeoThepMin) * qkt.TietDienSoBo.NachTyLe : Math.Max(L / 20, 500);
                    double r = Math.Floor((h - hKeo - g.Hk - 300) / 100) * 100;
                    // Nhà nhập quá thấp thì giữ số tính theo đỉnh cột, để thông báo nói đúng chỗ thiếu.
                    return nhieuTang && zTrenCung + RayTrenSanMin <= h - 1000 ? Math.Max(r, zTrenCung + RayTrenSanMin) : r;
                };
                foreach (var k in nhipCt)
                {
                    double L = nhip[k - 1], ray = rayBanDau(k);
                    ct.CauTruc.Add(new CauTruc
                    {
                        Nhip = k, SoLuong = soCt, SucNang = sucNang, CheDoLamViec = cheDo,
                        TimRayDenTruc = 1000, NhipCauTruc = L - 2000, CaoDoDinhRay = ray,
                        DamCauTruc = new DamCauTruc { ChieuCao = Math.Max(450, Math.Ceiling(buoc / 12 / 50) * 50), BeRongCanh = sucNang <= 5 ? 200 : 250 },
                    });
                }
            }
            else { md.Add("soCauTrucMoiNhip"); md.Add("nhipCoCauTruc"); md.Add("cheDoCauTruc"); }

            // ── văn phòng ──
            int soTang = Lay(vao.SoTangVanPhong, "soTangVanPhong", 0);
            Action? kiemTraVp = null;
            if (soTang > 0 && vao.SoTangXuong >= 2)
            {
                // Nhà nhiều tầng: văn phòng là dải phòng trên chính sàn xưởng, không dựng khối riêng chồng lên.
                double daiVp = Lay(vao.ChieuDaiVanPhong, "chieuDaiVanPhong", dai / soBuoc);
                md.Add("viTriVanPhong"); md.Add("chieuCaoTangVanPhong");
                ct.KienTruc.VanPhongTang = new VanPhongTangKhaiBao { SoTang = Math.Min(soTang, vao.SoTangXuong!.Value), SoBuoc = Math.Max(1, (int)Math.Ceiling(daiVp / (dai / soBuoc) - 0.05)) };
            }
            else if (soTang > 0)
            {
                var viTri = Lay(vao.ViTriVanPhong, "viTriVanPhong", NhapNhanh.ViTriVanPhong.DauHoiDau);
                double daiVp = Lay(vao.ChieuDaiVanPhong, "chieuDaiVanPhong", ChieuDaiVanPhongMacDinh);
                double caoTang = Lay(vao.ChieuCaoTangVanPhong, "chieuCaoTangVanPhong", 3600.0);
                int soBuocVp = Math.Max(1, (int)Math.Ceiling(daiVp / (dai / soBuoc) - 0.05));
                if (soBuocVp >= soBuoc) { soBuocVp = Math.Max(1, soBuoc - 1); tb.CanhBao("chieuDaiVanPhong", $"Văn phòng dài hơn nhà: giảm còn {soBuocVp} bước cột."); }
                double daiThuc = dsBuoc.Take(soBuocVp).Sum();
                if (Math.Abs(daiThuc - daiVp) > 1)
                    tb.ThongTin("chieuDaiVanPhong", $"Văn phòng dài {ThongSoNhanh.M(daiVp)} m được làm tròn theo bước cột: {soBuocVp} bước = {ThongSoNhanh.M(daiThuc)} m.");
                // Ưu tiên đặt văn phòng ở nhịp không có cầu trục.
                int nhipVp = Enumerable.Range(1, nhip.Count).FirstOrDefault(k => !nhipCt.Contains(k));
                if (nhipVp == 0) nhipVp = 1;
                else if (nhipVp != 1) tb.ThongTin("viTriVanPhong", $"Đặt văn phòng ở nhịp {nhipVp} (nhịp đầu tiên không có cầu trục).");
                string tuN = viTri == NhapNhanh.ViTriVanPhong.DauHoiDau ? "1" : DatTenTruc.TrucNgang(soBuoc - soBuocVp);
                string denN = viTri == NhapNhanh.ViTriVanPhong.DauHoiDau ? DatTenTruc.TrucNgang(soBuocVp) : DatTenTruc.TrucNgang(soBuoc);
                ct.KhoiVanPhong = new KhoiVanPhong
                {
                    TuTrucNgang = tuN, DenTrucNgang = denN,
                    TuTrucDoc = DatTenTruc.TrucDoc(nhipVp - 1), DenTrucDoc = DatTenTruc.TrucDoc(nhipVp),
                    SoTang = soTang, ChieuCaoTang = new List<double> { caoTang },
                };
                // Kiểm tra văn phòng dưới cầu trục SAU khi đã tự chọn đỉnh ray (ChinhCauTruc), để thông báo dùng đúng cao độ ray cuối.
                kiemTraVp = () =>
                {
                    double caoVp = soTang * caoTang;
                    foreach (var ctVp in ct.CauTruc.Where(c => c.Nhip == nhipVp))
                    {
                        if (caoVp <= ctVp.CaoDoDinhRay - qkt.CauTruc.ChieuCaoRay - ctVp.DamCauTruc.ChieuCao - qkt.CauTruc.KheHoDinhToiThieu) continue;
                        // Văn phòng ở đầu hồi cao hơn đường chạy: ray, dầm cầu trục dừng trước văn phòng, có chặn cuối ray.
                        string truc = viTri == NhapNhanh.ViTriVanPhong.DauHoiDau ? denN : tuN;
                        if (viTri == NhapNhanh.ViTriVanPhong.DauHoiDau) ctVp.TuTrucNgang = denN; else ctVp.DenTrucNgang = tuN;
                        tb.ThongTin("viTriVanPhong", $"Khối văn phòng {soTang} tầng (cao {ThongSoNhanh.M(caoVp)} m) nằm trong nhịp {nhipVp} có cầu trục, đỉnh ray +{ThongSoNhanh.M(ctVp.CaoDoDinhRay)}: " +
                            $"đường chạy cầu trục dừng tại trục {truc} trước văn phòng, có chặn cuối ray (dầm cầu trục, ray, vai cột chỉ trong đường chạy). Muốn cầu trục chạy suốt nhà thì chuyển văn phòng sang nhịp không có cầu trục / ra ngoài nhà.");
                    }
                };
            }
            else { md.Add("viTriVanPhong"); md.Add("chieuDaiVanPhong"); md.Add("chieuCaoTangVanPhong"); }

            // ── xưởng nhiều tầng ──
            int soTangX = Math.Max(1, Lay(vao.SoTangXuong, "soTangXuong", 1));
            if (soTangX >= 2)
            {
                double caoX = Lay(vao.ChieuCaoTangXuong, "chieuCaoTangXuong", QuyTac.QuyTacNhieuTang.ChieuCaoTang);
                bool docXe = Lay(vao.DocXe, "docXe", false);
                ct.KhoiNha.NhieuTang = new NhieuTangKhaiBao
                {
                    SoTang = soTangX, ChieuCaoTang = new List<double> { caoX }, HoatTaiSan = vao.HoatTaiSan,
                    LoiLenCao = new LoiLenCaoKhaiBao { DocXe = docXe },
                };
                if (vao.HoatTaiSan == null) md.Add("hoatTaiSan");
                double canDinh = (soTangX - 1) * caoX + 4000;
                if (h < canDinh) tb.CanhBao("caoDoDinhCot", $"Xưởng {soTangX} tầng, tầng cao {ThongSoNhanh.M(caoX)} m: đỉnh cột {ThongSoNhanh.M(h)} m thấp – tầng trên cùng cần ≥ 4 m (đỉnh cột ≥ {ThongSoNhanh.M(canDinh)} m).");
            }
            else { md.Add("chieuCaoTangXuong"); md.Add("hoatTaiSan"); md.Add("docXe"); }

            if (coCt)
            {
                var tbCt = new DanhSachThongBao();
                ChinhCauTruc(ct, qkt, tbCt);
                // Chưa nhập đỉnh cột: nâng dần tới khi cầu trục ở tầng trên cùng đủ chiều cao.
                while (nhieuTang && vao.CaoDoDinhCot == null && h + 500 <= hMax && ct.CauTruc.Any(c => c.CaoDoDinhRay < zTrenCung + RayTrenSanMin))
                {
                    ct.KhoiNha.CaoDoDinhCot = h += 500;
                    foreach (var c in ct.CauTruc) { c.TimRayDenTruc = 1000; c.NhipCauTruc = nhip[c.Nhip - 1] - 2000; c.CaoDoDinhRay = rayBanDau(c.Nhip); }
                    tbCt = new DanhSachThongBao();
                    ChinhCauTruc(ct, qkt, tbCt);
                }
                tb.AddRange(tbCt);
            }
            if (nhieuTang && vao.CaoDoDinhCot == null)
                tb.ThongTin("caoDoDinhCot", $"Chưa nhập cao độ đỉnh cột: lấy {ThongSoNhanh.M(h)} m cho xưởng {soTangX} tầng, tầng trên cùng cao {ThongSoNhanh.M(h - zTrenCung)} m.");
            kiemTraVp?.Invoke();
            ChinhKhoangGiang(ct, dsBuoc, qkt, tb);

            var ra = new ThongSoNhanh
            {
                Ten = ct.ThongTin.Ten, DiaDiem = vao.DiaDiem, VungGio = ct.ThongTin.DiaDiem.VungGio, DangDiaHinh = ct.ThongTin.DiaDiem.DangDiaHinh,
                LoaiKhung = loai, KieuCotThep = thep ? ct.KhoiNha.KieuCotThep : null, PhuongPhapThiCong = thep ? null : ct.KhoiNha.PhuongPhapThiCong, BeRong = nhip.Sum(), Nhip = nhip, ChieuDai = dai, Buoc = buoc, CaoDoDinhCot = h, DoDocMai = doc, CuaTroi = cuaTroi, TuongChanMai = chanMai,
                SucNangCauTruc = sucNang, SoCauTrucMoiNhip = coCt ? soCt : null, NhipCoCauTruc = coCt ? nhipCt : null, CheDoCauTruc = coCt ? cheDo : null,
                SoTangVanPhong = soTang, ViTriVanPhong = soTang > 0 ? vao.ViTriVanPhong ?? NhapNhanh.ViTriVanPhong.DauHoiDau : null,
                ChieuDaiVanPhong = soTang > 0 ? vao.ChieuDaiVanPhong ?? ChieuDaiVanPhongMacDinh : null,
                ChieuCaoTangVanPhong = soTang > 0 ? vao.ChieuCaoTangVanPhong ?? 3600 : null,
                SoTangXuong = soTangX, ChieuCaoTangXuong = soTangX >= 2 ? vao.ChieuCaoTangXuong ?? QuyTac.QuyTacNhieuTang.ChieuCaoTang : null,
                HoatTaiSan = soTangX >= 2 ? vao.HoatTaiSan : null, DocXe = soTangX >= 2 ? vao.DocXe ?? false : null,
                CuaMatTien = ct.KienTruc.CuaMatTien, SoNam = vao.SoNam, SoNu = vao.SoNu, BacChiuLua = vao.BacChiuLua, ChuaChayTuDong = vao.ChuaChayTuDong,
            };
            return new KetQuaDungNhanh { CongTrinh = ct, ThongSo = ra, OMacDinh = md, ThongBao = tb };
        }

        private static string TenMacDinh(double rong, double dai) => $"Nhà xưởng {ThongSoNhanh.M(rong)} × {ThongSoNhanh.M(dai)} m";

        /// <summary>Tên công trình mặc định theo kích thước nhà đang khai báo (phủ bì tường nếu nhập theo phủ bì), ví dụ "Nhà xưởng 33 × 78 m".</summary>
        public static string TenMacDinh(KhoiNha k)
        {
            double lui = ChiaBuoc.LuiTrucBien(k);
            double dai = k.BuocCot is { Count: > 0 } bc ? bc.Sum() + 2 * lui : k.ChiaBuoc?.ChieuDaiTong ?? 0;
            // Có nhập chiều rộng thì lấy ngay số đó: danh sách nhịp chỉ được chia lại ở lần dựng mô hình kế tiếp.
            return TenMacDinh(k.ChieuRong is double w && w > 0 ? w : k.Nhip.Sum() + 2 * lui, dai);
        }

        /// <summary>
        /// Nhà dài: quy tắc giằng mặc định chỉ đặt khoang thứ 2 từ hai đầu; nếu bộ kiểm tra kết cấu báo khoảng cách giữa hai khoang
        /// giằng vượt giới hạn thì khai báo thêm khoang giằng ở giữa, chia đều (ketCau.khoangGiang).
        /// </summary>
        private static void ChinhKhoangGiang(CongTrinh ct, List<double> dsBuoc, QuyTacKienTruc qkt, DanhSachThongBao tb)
        {
            bool Vuot(KetQuaDung k) => k.ThongBao.Any(t => t.MucDo == MucDo.CanhBao && t.DuongDan == "ketCau.khoangGiang");
            var kq = DungMoHinh.Dung(ct, null, qkt);
            if (kq.MoHinh == null || !Vuot(kq)) return;
            int n = dsBuoc.Count;
            if (n < 5) return;
            var x = new List<double> { 0 };
            foreach (var b in dsBuoc) x.Add(x[x.Count - 1] + b);
            const double gioiHan = 60000;
            int dau = 2, cuoi = n - 1;
            double khoang = x[cuoi - 1] - x[dau];
            int soGiua = Math.Max(1, (int)Math.Ceiling(khoang / gioiHan - 1e-9) - 1);
            var ds = new SortedSet<int> { dau, cuoi };
            for (int j = 1; j <= soGiua; j++)
            {
                double tam = x[dau] + khoang * j / (soGiua + 1);
                // khoang i nằm giữa x[i-1] và x[i]; chọn khoang có tâm gần nhất
                int i = Enumerable.Range(1, n).OrderBy(k => Math.Abs((x[k - 1] + x[k]) / 2 - tam)).First();
                ds.Add(i);
            }
            ct.KetCau ??= new KetCauKhaiBao();
            ct.KetCau.KhoangGiang = ds.ToList();
            var kq2 = DungMoHinh.Dung(ct, null, qkt);
            if (kq2.MoHinh == null || Vuot(kq2)) { ct.KetCau.KhoangGiang = null; if (ct.KetCau.DiaChat == null && ct.KetCau.Mong == null) ct.KetCau = null; return; }
            tb.ThongTin("ketCau.khoangGiang", $"Nhà dài {ThongSoNhanh.M(x[n])} m: đặt khoang giằng mái + cột tại khoang {string.Join(", ", ds)} để khoảng cách giữa hai khoang giằng ≤ {ThongSoNhanh.M(gioiHan)} m.");
        }

        /// <summary>
        /// Hạ đỉnh ray (bước 100 mm) và tăng λ (bước 250 mm) cho tới khi bộ kiểm tra khe hở cầu trục của mô hình không còn cảnh báo.
        /// </summary>
        private static void ChinhCauTruc(CongTrinh ct, QuyTacKienTruc qkt, DanhSachThongBao tb)
        {
            for (int lan = 0; lan < 60; lan++)
            {
                var kq = DungMoHinh.Dung(ct, null, qkt);
                if (kq.MoHinh == null) return;
                bool doi = false;
                for (int i = 0; i < ct.CauTruc.Count; i++)
                {
                    var c = ct.CauTruc[i];
                    if (kq.ThongBao.Any(t => t.MucDo == MucDo.CanhBao && t.DuongDan == $"cauTruc[{i}].timRayDenTruc") && c.TimRayDenTruc < 1500)
                    { c.TimRayDenTruc += 250; c.NhipCauTruc -= 500; doi = true; }
                    if (kq.ThongBao.Any(t => t.MucDo == MucDo.CanhBao && t.DuongDan == $"cauTruc[{i}].caoDoDinhRay") && c.CaoDoDinhRay > 3000)
                    { c.CaoDoDinhRay -= 100; doi = true; }
                }
                if (!doi) break;
            }
            // Nâng lại đỉnh ray (bước 100 mm) tới mức cao nhất còn đạt khe hở, để tận dụng chiều cao móc cẩu.
            for (int i = 0; i < ct.CauTruc.Count; i++)
            {
                var c = ct.CauTruc[i];
                for (int lan = 0; lan < 40 && c.CaoDoDinhRay + 100 < ct.KhoiNha.CaoDoDinhCot; lan++)
                {
                    c.CaoDoDinhRay += 100;
                    var kq = DungMoHinh.Dung(ct, null, qkt);
                    if (kq.MoHinh == null || kq.ThongBao.Any(t => t.MucDo == MucDo.CanhBao && t.DuongDan == $"cauTruc[{i}].caoDoDinhRay")) { c.CaoDoDinhRay -= 100; break; }
                }
            }
            var g = qkt.CauTruc.Tra(ct.CauTruc[0].SucNang);
            foreach (var c in ct.CauTruc)
            {
                tb.ThongTin("sucNangCauTruc", $"Cầu trục nhịp {c.Nhip}: Q = {ThongSoNhanh.So(c.SucNang)} T, Lk = {ThongSoNhanh.M(c.NhipCauTruc)} m, λ = {c.TimRayDenTruc:0} mm, đỉnh ray tự chọn +{ThongSoNhanh.M(c.CaoDoDinhRay)} (đạt khe hở với Hk = {g.Hk:0} mm tra bảng). Kỹ sư thay bằng số liệu catalogue cầu trục thực.");
                double hMoc = c.CaoDoDinhRay - 1000;
                if (c.CaoDoDinhRay <= 3000 || hMoc < 3000)
                    tb.CanhBao("caoDoDinhCot", $"Cao độ đỉnh cột +{ThongSoNhanh.M(ct.KhoiNha.CaoDoDinhCot)} thấp so với cầu trục {ThongSoNhanh.So(c.SucNang)} T: đỉnh ray chỉ còn +{ThongSoNhanh.M(c.CaoDoDinhRay)}. Nên tăng chiều cao nhà.");
            }
        }
    }
}
