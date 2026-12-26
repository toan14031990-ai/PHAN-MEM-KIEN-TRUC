using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.NhapNhanh
{
    /// <summary>Dựng nhà văn phòng đứng riêng từ các ô nhập nhanh: khung BTCT đổ toàn khối nhiều tầng, hành lang giữa, phòng hai bên.</summary>
    public static partial class DungTuThongSo
    {
        public const double RongVanPhongRieng = 16000, DaiVanPhongRieng = 42000, BuocVanPhongRieng = 6000, CaoTang1VanPhongRieng = 3900;
        public const int SoTangVanPhongRieng = 4;

        private static KetQuaDungNhanh DungNhaVanPhong(ThongSoNhanh vao, QuyTacKienTruc qkt)
        {
            const double lui = 220; // tường bao gạch 220, trục biên trùng mặt trong tường
            var tb = new DanhSachThongBao();
            var md = new HashSet<string>();
            T Lay<T>(T? gt, string khoa, T macDinh) where T : struct { if (gt.HasValue) return gt.Value; md.Add(khoa); return macDinh; }

            if (vao.LoaiKhung == LoaiKhung.ThepTienChe) tb.CanhBao("loaiKhung", "Nhà văn phòng đứng riêng hiện chỉ thiết kế được khung bê tông cốt thép: đổi sang BTCT.");
            if (vao.LoaiKhung == null) md.Add("loaiKhung");
            if (vao.SucNangCauTruc > 0) tb.CanhBao("sucNangCauTruc", "Nhà văn phòng không có cầu trục: bỏ qua.");
            if (vao.DocXe == true) tb.CanhBao("docXe", "Nhà văn phòng không có dốc xe: bỏ qua.");

            // ── số tầng, chiều cao tầng ──
            int soTang = vao.SoTangXuong ?? Lay(vao.SoTangVanPhong, "soTangXuong", SoTangVanPhongRieng);
            if (soTang < 2 || soTang > 30) { tb.Loi("soTangXuong", $"Nhà văn phòng {soTang} tầng: phần mềm nhận từ 2 đến 30 tầng."); soTang = Math.Min(Math.Max(soTang, 2), 30); }
            double? caoNhap = vao.ChieuCaoTangXuong ?? vao.ChieuCaoTangVanPhong;
            if (caoNhap == null) md.Add("chieuCaoTangXuong");
            double cao = caoNhap ?? QuyTacNhaVanPhong.ChieuCaoTang;
            var caoTang = caoNhap != null || soTang == 2 ? new List<double> { caoNhap ?? CaoTang1VanPhongRieng }
                : new List<double> { CaoTang1VanPhongRieng }.Concat(Enumerable.Repeat(cao, soTang - 2)).ToList();
            double sanTren = Enumerable.Range(0, soTang - 1).Sum(i => caoTang[Math.Min(i, caoTang.Count - 1)]);
            double h = Lay(vao.CaoDoDinhCot, "caoDoDinhCot", sanTren + cao);
            if (h < sanTren + 3000) tb.CanhBao("caoDoDinhCot", $"Đỉnh cột {ThongSoNhanh.M(h)} m thấp hơn mức cần cho {soTang} tầng (≥ {ThongSoNhanh.M(sanTren + 3000)} m): lấy {ThongSoNhanh.M(sanTren + cao)} m.");
            if (h < sanTren + 3000) h = sanTren + cao;

            // ── nhịp, bước ──
            List<double> dn;
            double? rongNhap = vao.BeRong;
            if (vao.Nhip is { Count: > 1 }) dn = vao.Nhip.ToList();
            else
            {
                double w = rongNhap ?? vao.Nhip?.Sum() ?? RongVanPhongRieng;
                if (rongNhap == null && vao.Nhip == null) md.Add("beRong");
                md.Add("nhip");
                dn = QuyTacNhaVanPhong.ChiaNhip(w);
                tb.ThongTin("nhip", $"Chia bề rộng {ThongSoNhanh.M(w)} m thành {string.Join(" + ", dn.Select(x => ThongSoNhanh.M(x)))} m, nhịp hẹp là hành lang.");
            }
            double dai = Lay(vao.ChieuDai, "chieuDai", DaiVanPhongRieng), buoc = Lay(vao.Buoc, "buoc", BuocVanPhongRieng);
            if (buoc < 3000 || buoc > 12000) { tb.Loi("buoc", $"Bước cột {ThongSoNhanh.M(buoc)} m không hợp lý: kiểm tra đơn vị."); buoc = Math.Min(Math.Max(buoc, 3000), 12000); }
            if (dai > 300000 || dai < buoc) { tb.Loi("chieuDai", $"Chiều dài nhà {ThongSoNhanh.M(dai)} m không hợp lý."); dai = Math.Min(Math.Max(dai, buoc), 300000); }
            var nhip = dn.ToList(); nhip[0] -= lui; nhip[nhip.Count - 1] -= lui;

            double doc = Lay(vao.DoDocMai, "doDocMai", 10.0);
            bool cuaTroi = Lay(vao.CuaTroi, "cuaTroi", false), chanMai = Lay(vao.TuongChanMai, "tuongChanMai", true);
            var ct = new CongTrinh
            {
                ThongTin = new ThongTinCongTrinh
                {
                    Ten = vao.Ten ?? TenNhaVanPhong(soTang, dn.Sum(), dai), HangMuc = "NHÀ VĂN PHÒNG",
                    DiaDiem = new DiaDiem { Ten = vao.DiaDiem ?? "", VungGio = vao.VungGio ?? "II-B", DangDiaHinh = vao.DangDiaHinh ?? MoHinh.DangDiaHinh.B },
                },
                KhoiNha = new KhoiNha
                {
                    LoaiKhung = LoaiKhung.Btct, PhuongPhapThiCong = PhuongPhapThiCong.ToanKhoi, Nhip = nhip,
                    ChiaBuoc = new ChiaBuocTuDong { ChieuDaiTong = dai, BuocMongMuon = buoc },
                    CaoDoDinhCot = h, DoDocMai = doc, CuaTroi = cuaTroi,
                    BaoChe = new BaoChe { MepNgoaiDenTruc = lui, TinhPhuBi = true },
                    BuocCotHoiToiDa = 12000, // tường hồi tựa vào sàn từng tầng, không cần cột hồi trung gian
                    KheNhiet = new KheNhietKhaiBao { CheDo = CheDoKheNhiet.Khong },
                    NhieuTang = new NhieuTangKhaiBao { SoTang = soTang, ChieuCaoTang = caoTang, HoatTaiSan = vao.HoatTaiSan, TinhTaiThem = QuyTacNhaVanPhong.TinhTaiVachNgan },
                },
                KienTruc = new KienTruc { TrangTriMatTien = false, Mai = new MaiKhaiBaoKt { TuongChanMai = chanMai }, Tran = new TranKhaiBao { Loai = LoaiTran.ThachCaoTha, DenThang = true } },
                NhaVanPhong = new NhaVanPhongKhaiBao(),
            };
            ct.KienTruc.ChieuCaoTuong.TuongBao = h;
            ct.KienTruc.ChieuCaoTuong.DayTuongBao = lui;
            ct.KienTruc.Nen.CotNgoaiNha = -450;
            if (vao.BacChiuLua != null || vao.ChuaChayTuDong != null) ct.RaSoat = new RaSoatKhaiBao { BacChiuLua = vao.BacChiuLua, CoSprinkler = vao.ChuaChayTuDong };

            if (vao.Ten == null) md.Add("ten");
            if (vao.HoatTaiSan == null) md.Add("hoatTaiSan");
            if (vao.PhuongPhapThiCong == null) md.Add("phuongPhapThiCong");
            if (vao.VungGio == null) { md.Add("vungGio"); tb.ThongTin("vungGio", "Chưa nhập vùng gió: tạm lấy II-B. Hãy nhập theo địa điểm xây dựng (TCVN 2737:2023 phụ lục F)."); }
            if (vao.DangDiaHinh == null) md.Add("dangDiaHinh");
            ChinhKhoangGiang(ct, ChiaBuoc.ChiaDeu(dai, buoc, lui), qkt, tb);

            var ra = new ThongSoNhanh
            {
                NhaVanPhong = true, Ten = ct.ThongTin.Ten, DiaDiem = vao.DiaDiem, VungGio = ct.ThongTin.DiaDiem.VungGio, DangDiaHinh = ct.ThongTin.DiaDiem.DangDiaHinh,
                LoaiKhung = LoaiKhung.Btct, PhuongPhapThiCong = PhuongPhapThiCong.ToanKhoi, BeRong = dn.Sum(), Nhip = dn, ChieuDai = dai, Buoc = buoc,
                CaoDoDinhCot = h, DoDocMai = doc, CuaTroi = cuaTroi, TuongChanMai = chanMai, SoTangXuong = soTang, ChieuCaoTangXuong = cao, HoatTaiSan = vao.HoatTaiSan ?? QuyTacNhaVanPhong.HoatTaiSan,
                BacChiuLua = vao.BacChiuLua, ChuaChayTuDong = vao.ChuaChayTuDong,
            };
            return new KetQuaDungNhanh { CongTrinh = ct, ThongSo = ra, OMacDinh = md, ThongBao = tb };
        }

        private static string TenNhaVanPhong(int soTang, double rong, double dai) => $"Nhà văn phòng {soTang} tầng {ThongSoNhanh.M(rong)} × {ThongSoNhanh.M(dai)} m";

        /// <summary>Tên mặc định theo loại nhà và kích thước đang khai báo.</summary>
        public static string TenMacDinh(CongTrinh ct)
        {
            var k = ct.KhoiNha;
            string ten = TenMacDinh(k);
            if (!ct.LaNhaVanPhong) return ten;
            return ten.Replace("Nhà xưởng ", $"Nhà văn phòng {(k.LaNhieuTang ? k.NhieuTang!.SoTang : 1)} tầng ");
        }
    }
}
