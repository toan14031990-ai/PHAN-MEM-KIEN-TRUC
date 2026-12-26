using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.CauHinh
{
    /// <summary>Quy tắc kết cấu sơ bộ (ket_cau.json): tiết diện kinh nghiệm, bố trí xà gồ, giằng, liên kết, móng, cốt thép sơ bộ.
    /// Mọi giá trị là cấu hình mặc định có ghi nguồn; kỹ sư thay bằng chuẩn công ty. Tiết diện tính toán do mốc thiết kế tiết diện chọn.</summary>
    public sealed class QuyTacKetCau
    {
        public string GhiChu { get; set; } = "";
        public QuyTacThepI Thep { get; set; } = new();
        public QuyTacXaGo XaGo { get; set; } = new();
        public QuyTacGiang Giang { get; set; } = new();
        public QuyTacChanCot ChanCot { get; set; } = new();
        public QuyTacMong Mong { get; set; } = new();
        public QuyTacTaiSoBo TaiSoBo { get; set; } = new();
        public QuyTacCotThep CotThep { get; set; } = new();
        public QuyTacVanPhongKc VanPhong { get; set; } = new();
        public QuyTacMoiNoi MoiNoi { get; set; } = new();
        /// <summary>Ray cầu trục theo sức nâng: tên, cao, rộng đáy, kg/m.</summary>
        public List<RayTheoSucNang> Ray { get; set; } = new();

        public static QuyTacKetCau MacDinh()
        {
            var asm = typeof(QuyTacKetCau).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Core.CauHinh.ket_cau.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình ket_cau.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<QuyTacKetCau>(r.ReadToEnd());
        }

        public static QuyTacKetCau DocTep(string duongDan) => JsonTuyChon.Doc<QuyTacKetCau>(File.ReadAllText(duongDan));

        public RayTheoSucNang TraRay(double q) =>
            Ray.OrderBy(r => r.SucNangToiDa).FirstOrDefault(r => q <= r.SucNangToiDa + 1e-9) ?? Ray.OrderBy(r => r.SucNangToiDa).LastOrDefault() ?? new RayTheoSucNang { Ten = "P24", H = 107, B = 92, KgM = 24 };
    }

    /// <summary>Chiều dày bản bụng/cánh chữ I tổ hợp theo chiều cao/bề rộng: chọn dòng đầu tiên có h ≤ HToiDa (b ≤ BToiDa).</summary>
    public sealed class QuyTacThepI
    {
        public List<NguongDay> BanBung { get; set; } = new();
        public List<NguongDay> BanCanh { get; set; } = new();
        public double CotHoiTw { get; set; } = 6;
        public double CotHoiTf { get; set; } = 8;
        public double ETHep { get; set; } = 210000;
        public double EBetong { get; set; } = 27500;
        public string CapBeTong { get; set; } = "B20";
        public string MacThep { get; set; } = "CCT38 (Q235B)";
        public string Nguon { get; set; } = "";

        public double Tw(double h) => (BanBung.OrderBy(n => n.ToiDa).FirstOrDefault(n => h <= n.ToiDa) ?? BanBung.LastOrDefault())?.Day ?? 8;
        public double Tf(double b) => (BanCanh.OrderBy(n => n.ToiDa).FirstOrDefault(n => b <= n.ToiDa) ?? BanCanh.LastOrDefault())?.Day ?? 12;
    }

    public sealed class NguongDay { public double ToiDa { get; set; } public double Day { get; set; } }

    public sealed class QuyTacXaGo
    {
        /// <summary>Khoảng cách lớn nhất giữa xà gồ mái theo loại tôn (SongVuong, SongTron, KlipLok, SeamLock), mm đo theo mặt dốc.</summary>
        public Dictionary<string, double> KhoangCachMaiTheoTon { get; set; } = new();
        /// <summary>Loại xà gồ mái khi mô hình không khai: Z200 tạm tính theo yêu cầu của anh Toản (22/12/2026).</summary>
        public LoaiXaGo MaiLoai { get; set; } = LoaiXaGo.Z;
        public double MaiB { get; set; } = 50;
        public double MaiC { get; set; } = 20;
        public double MaiT { get; set; } = 2.0;
        /// <summary>Xà gồ đầu tiên cách mép ngoài cột biên (theo mặt dốc), và hai xà gồ nóc cách đỉnh, mm.</summary>
        public double CachMepMai { get; set; } = 150;
        public double CachNoc { get; set; } = 150;
        public double TuongH { get; set; } = 150;
        public double TuongB { get; set; } = 50;
        public double TuongC { get; set; } = 20;
        public double TuongT { get; set; } = 1.8;
        public double KhoangCachTuong { get; set; } = 1500;
        /// <summary>Xà gồ tường đầu tiên cách đỉnh tường xây (hoặc cao độ chân tôn), mm.</summary>
        public double CachDinhTuongXay { get; set; } = 100;
        /// <summary>Thanh chống xà gồ (sag rod): 1 hàng giữa bước khi bước ≤ BuocMotHang, 2 hàng (1/3) khi lớn hơn.</summary>
        public double BuocMotHang { get; set; } = 6000;
        public double DuongKinhThanhChong { get; set; } = 12;
        public string Nguon { get; set; } = "";
    }

    public sealed class QuyTacGiang
    {
        public string GiangMai { get; set; } = "Φ20";
        public string GiangCot { get; set; } = "Φ22";
        /// <summary>Có cầu trục: giằng cột phần trên vai và phần dưới vai.</summary>
        public string GiangCotTrenCauTruc { get; set; } = "L75x6";
        public string GiangCotDuoiCauTruc { get; set; } = "2L75x6";
        public string ThanhChong { get; set; } = "D114x4";
        /// <summary>Khung thép một tầng: đoạn cột không có điểm giữ ngoài mặt phẳng khung dài hơn mức này (mm) thì thêm hàng thanh chống dọc nhà ở giữa.</summary>
        public double DoanCotCanChong { get; set; } = 12000;
        /// <summary>Khoảng cách lớn nhất giữa hai điểm giữ khi đã thêm thanh chống giữa cột, mm.</summary>
        public double DoanCotToiDa { get; set; } = 8000;
        /// <summary>Bề rộng lớn nhất một ô giằng mái theo phương ngang nhà, mm.</summary>
        public double RongOGiangMai { get; set; } = 7500;
        /// <summary>Khoảng cách lớn nhất giữa hai khoang giằng trong một khối nhiệt độ, mm (TCVN 5575: ≤ 50–60 m tuỳ loại).</summary>
        public double KhoangCachKhoangGiangToiDa { get; set; } = 60000;
        public string Nguon { get; set; } = "";
    }

    public sealed class QuyTacChanCot
    {
        public int SoBuLongKhop { get; set; } = 4;
        public double DuongKinhKhop { get; set; } = 24;
        public int SoBuLongNgam { get; set; } = 6;
        public int SoBuLongNgamCotLon { get; set; } = 8;
        /// <summary>Cột có h lớn hơn ngưỡng này dùng <see cref="SoBuLongNgamCotLon"/>.</summary>
        public double CotLonH { get; set; } = 600;
        public double DuongKinhNgam { get; set; } = 27;
        public double DuongKinhNgamCauTrucLon { get; set; } = 30;
        public double CauTrucLonTu { get; set; } = 10;
        public double DayBanDeKhop { get; set; } = 20;
        public double DayBanDeNgam { get; set; } = 30;
        /// <summary>Bản đế vươn ra ngoài tiết diện cột theo phương h và b, mm.</summary>
        public double VuonH { get; set; } = 100;
        public double VuonB { get; set; } = 75;
        /// <summary>Chiều dài neo bu lông = HeSoNeo × d.</summary>
        public double HeSoNeo { get; set; } = 25;
        public double DayBanMa { get; set; } = 12;
        public double DayBanBichKeo { get; set; } = 20;
        public string MacBuLong { get; set; } = "cấp bền 5.6 (thép C45)";
        public string MacBuLongLienKet { get; set; } = "cấp bền 8.8";
        public double DuongKinhBuLongLienKet { get; set; } = 20;
        public double ChieuCaoDuongHan { get; set; } = 6;
        public string Nguon { get; set; } = "";
    }

    public sealed class QuyTacMong
    {
        public double SucChiuTaiMacDinh { get; set; } = 150;
        public double ChieuSauChonMongMacDinh { get; set; } = 1500;
        /// <summary>R nhỏ hơn ngưỡng này (kPa) thì tự chọn móng cọc.</summary>
        public double NguongCoc { get; set; } = 80;
        /// <summary>Móng đơn có cạnh lớn hơn này (mm) thì tự chọn cọc.</summary>
        public double CanhDonToiDa { get; set; } = 4000;
        public double GammaTrungBinh { get; set; } = 20;
        public double TyLeLBNgam { get; set; } = 1.3;
        public double CanhToiThieu { get; set; } = 1200;
        public double LamTron { get; set; } = 100;
        public double ChieuCaoToiThieu { get; set; } = 400;
        /// <summary>Tỷ số phần vươn / chiều cao móng lớn nhất (móng cứng).</summary>
        public double TyLeVuonCao { get; set; } = 2.2;
        public double LopLot { get; set; } = 100;
        public double CaoDoMatMongThep { get; set; } = -250;
        public double CaoDoMatMongBtct { get; set; } = -500;
        /// <summary>Cổ móng cột thép rộng hơn bản đế mỗi phía, mm; cổ móng cột BTCT rộng hơn cột mỗi phía.</summary>
        public double CoMongThemThep { get; set; } = 100;
        public double CoMongThemBtct { get; set; } = 100;
        public double GiangMongB { get; set; } = 220;
        public double GiangMongH { get; set; } = 400;
        public double CaoDoDinhGiangMong { get; set; } = -300;
        /// <summary>Cỡ cọc khi tệp không ghi ketCau.canhCoc (tệp cũ), mm.</summary>
        public double CocCanh { get; set; } = 300;
        /// <summary>Đường kính cọc tròn cho nhà mới nhập địa chất, mm; ghi thẳng vào ketCau.canhCoc nên tệp cũ không đổi cỡ cọc.</summary>
        public double CocTronDuongKinhMoi { get; set; } = 400;
        public double CoCocMoi(MoHinh.LoaiCoc loai) => loai == MoHinh.LoaiCoc.LyTam ? CocTronDuongKinhMoi : CocCanh;
        public double CocDai { get; set; } = 18000;
        /// <summary>Sức chịu tải giả định khi chưa có địa chất: cọc vuông, cọc ly tâm, kN.</summary>
        public double CocSucChiuTai { get; set; } = 450;
        public double CocTronSucChiuTai { get; set; } = 350;
        /// <summary>Khoảng cách tim cọc = HeSoKhoangCachCoc × cạnh cọc; mép đài cách tim cọc ngoài = HeSoMepDai × cạnh.</summary>
        public double HeSoKhoangCachCoc { get; set; } = 3;
        public double HeSoMepDai { get; set; } = 1;
        public double DaiCocCao { get; set; } = 700;
        public int SoCocToiThieuNgam { get; set; } = 4;
        public int SoCocToiThieuKhop { get; set; } = 2;
        public double BangRongToiThieu { get; set; } = 800;
        public double BangCao { get; set; } = 400;
        public double BangSuonB { get; set; } = 300;
        public double BangSuonH { get; set; } = 600;
        public string Nguon { get; set; } = "";
    }

    /// <summary>Tải tính toán gần đúng chỉ để chọn kích thước móng sơ bộ (bộ giải nội lực và mốc thiết kế tiết diện sẽ thay).</summary>
    public sealed class QuyTacTaiSoBo
    {
        /// <summary>Tải mái tính toán (tĩnh + hoạt, đã nhân hệ số) trên mặt bằng, kN/m², chưa gồm trọng lượng bản thân dầm/kèo BTCT.</summary>
        public double MaiThep { get; set; } = 0.95;
        public double MaiBtct { get; set; } = 1.1;
        public double TuongBaoChe { get; set; } = 0.2;
        public double ApLucGioSoBo { get; set; } = 0.8;
        public double HeSoGio { get; set; } = 1.2;
        public double SanVanPhong { get; set; } = 8.0;
        /// <summary>Áp lực bánh xe lớn nhất Pmax (kN) theo sức nâng, tham khảo catalogue cầu trục dầm đơn/dầm đôi phổ biến.</summary>
        public List<NguongDay> PMaxTheoSucNang { get; set; } = new();
        public double TongTungDoDahAnhHuong { get; set; } = 1.8;
        public double HeSoCauTruc { get; set; } = 1.1;
        public string Nguon { get; set; } = "";

        public double PMax(double q) => (PMaxTheoSucNang.OrderBy(n => n.ToiDa).FirstOrDefault(n => q <= n.ToiDa + 1e-9) ?? PMaxTheoSucNang.LastOrDefault())?.Day ?? 10 * q + 40;
    }

    public sealed class QuyTacCotThep
    {
        public double HamLuongCot { get; set; } = 0.012;
        public double HamLuongDamDuoi { get; set; } = 0.008;
        public double HamLuongDamTren { get; set; } = 0.004;
        public double HamLuongMong { get; set; } = 0.0015;
        public List<double> DuongKinhChu { get; set; } = new() { 16, 18, 20, 22, 25, 28 };
        public double DaiPhi { get; set; } = 8;
        public double DaiBuocDau { get; set; } = 100;
        public double DaiBuocGiua { get; set; } = 200;
        public double LopBaoVeCot { get; set; } = 30;
        public double LopBaoVeMong { get; set; } = 50;
        public double MongPhiToiThieu { get; set; } = 12;
        public double MongBuocToiDa { get; set; } = 200;
        public double SanPhi { get; set; } = 8;
        public double SanBuoc { get; set; } = 200;
        public string MacThepChu { get; set; } = "CB400-V";
        public string MacThepDai { get; set; } = "CB240-T";
        public string Nguon { get; set; } = "";
    }

    public sealed class QuyTacVanPhongKc
    {
        public double SanDay { get; set; } = 120;
        public double DamB { get; set; } = 220;
        /// <summary>Dầm chính h = nhịp / DamTyLe, làm tròn 50, không nhỏ hơn DamHMin.</summary>
        public double DamTyLe { get; set; } = 12;
        public double DamHMin { get; set; } = 350;
        public string Nguon { get; set; } = "";
    }

    public sealed class QuyTacMoiNoi
    {
        /// <summary>Chiều dài lớn nhất một đoạn kèo vận chuyển, mm.</summary>
        public double DoanKeoToiDa { get; set; } = 12000;
        public string Nguon { get; set; } = "";
    }

    public sealed class RayTheoSucNang
    {
        public double SucNangToiDa { get; set; }
        public string Ten { get; set; } = "";
        public double H { get; set; }
        public double B { get; set; }
        public double KgM { get; set; }
    }
}
