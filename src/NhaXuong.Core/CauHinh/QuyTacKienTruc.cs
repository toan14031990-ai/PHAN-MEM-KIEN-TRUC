using System;
using System.Collections.Generic;
using System.IO;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.CauHinh
{
    /// <summary>Quy tắc kiến trúc (tường, cửa, văn phòng, nền), đọc từ kien_truc.json nhúng sẵn hoặc tệp riêng.</summary>
    public sealed class QuyTacKienTruc
    {
        public string GhiChu { get; set; } = "";
        /// <summary>Cao độ mặt phẳng cắt mặt bằng, mm: cửa có bậu cao hơn thì vẽ nét đứt, không cắt tường.</summary>
        public double CaoMatPhangCat { get; set; } = 1000;
        public TuongBaoMacDinh TuongBaoMacDinh { get; set; } = new();
        public double KhoangCachGiangTuongToiDa { get; set; } = 3000;
        public Dictionary<string, string> TienToMaCua { get; set; } = new();
        public Dictionary<string, string> VatLieuCuaMacDinh { get; set; } = new();
        public Dictionary<string, double> CaoDoBauMacDinh { get; set; } = new();
        public GioiHanCua GioiHanCua { get; set; } = new();
        public BoTriCuaTuDong BoTriCuaTuDong { get; set; } = new();
        public QuyTacVanPhong VanPhong { get; set; } = new();
        public QuyTacNen NenNgoaiNha { get; set; } = new();
        // Mốc 3
        public QuyTacMai Mai { get; set; } = new();
        public QuyTacMangXoi MangXoi { get; set; } = new();
        public QuyTacCauTruc CauTruc { get; set; } = new();
        public QuyTacTietDienSoBo TietDienSoBo { get; set; } = new();
        public QuyTacMatDung MatDung { get; set; } = new();
        public QuyTacCauTao CauTao { get; set; } = new();
        public QuyTacMatCat MatCat { get; set; } = new();
        // Mốc 4
        public QuyTacCauThang CauThang { get; set; } = new();

        /// <summary>Trần treo, đèn, độ rọi từng loại phòng.</summary>
        public QuyTacTran Tran { get; set; } = new();

        public static QuyTacKienTruc MacDinh()
        {
            var asm = typeof(QuyTacKienTruc).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Core.CauHinh.kien_truc.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình kien_truc.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<QuyTacKienTruc>(r.ReadToEnd());
        }

        public static QuyTacKienTruc DocTep(string duongDan) => JsonTuyChon.Doc<QuyTacKienTruc>(File.ReadAllText(duongDan));

        public string TienTo(LoaiCua l) => TienToMaCua.TryGetValue(l.ToString(), out var t) ? t : "C";
        public string VatLieuCua(LoaiCua l) => VatLieuCuaMacDinh.TryGetValue(l.ToString(), out var t) ? t : "";
        public double CaoDoBau(LoaiCua l) => CaoDoBauMacDinh.TryGetValue(l.ToString(), out var v) ? v : 0;
    }

    public sealed class TuongBaoMacDinh
    {
        public TuongXayKhaiBao PhanXay { get; set; } = new();
        public TamBaoCheKhaiBao PhanTren { get; set; } = new();
    }

    public sealed class GioiHanCua
    {
        public double CuaCuonRongToiDa { get; set; } = 6000;
        /// <summary>Khoảng hở nhỏ nhất từ mép cửa đến mép cột, mm.</summary>
        public double KhoangHoMepCot { get; set; } = 100;
        public string Nguon { get; set; } = "";
    }

    public sealed class KichThuocCua
    {
        public double Rong { get; set; }
        public double Cao { get; set; }
        public double CaoDoBau { get; set; }
        public double KhoangCachToiDa { get; set; }
        public double CaoDoBauCachDinhCot { get; set; }
        public double RongDai { get; set; }
    }

    public sealed class BoTriCuaTuDong
    {
        public KichThuocCua CuaCuonDauHoi { get; set; } = new() { Rong = 6000, Cao = 6000 };
        public KichThuocCua CuaThoatHiem { get; set; } = new() { Rong = 1200, Cao = 2400, KhoangCachToiDa = 30000 };
        /// <summary>Cửa sổ dưới dọc nhà (mẫu A01: 3000 × 2000, bậu = đỉnh tường xây). CaoDoBau = 0: lấy theo đỉnh tường xây.</summary>
        public KichThuocCua CuaSoDocNha { get; set; } = new() { Rong = 3000, Cao = 2000, CaoDoBau = 0 };
        /// <summary>Louver giữa dọc nhà (mẫu: 3000 × 1000, bậu +5.000 khi đỉnh tường +13.200).</summary>
        public KichThuocCua LouverDocNha { get; set; } = new() { Rong = 3000, Cao = 1000, CaoDoBau = 5000 };
        /// <summary>Cửa sổ trên dọc nhà (mẫu: 3000 × 1000, cánh lật, bậu +8.200 khi đỉnh tường +13.200).</summary>
        public KichThuocCua CuaSoTrenDocNha { get; set; } = new() { Rong = 3000, Cao = 1000, CaoDoBau = 8200 };
        /// <summary>Cao độ đỉnh tường bao và đỉnh tường xây của mặt đứng mẫu, để co giãn cao độ cửa theo tỷ lệ.</summary>
        public double CaoMauDinhTuong { get; set; } = 13200;
        public double CaoMauTuongXay { get; set; } = 1000;
        public KichThuocCua LouverDauHoi { get; set; } = new() { Rong = 2400, Cao = 800, CaoDoBauCachDinhCot = 1800 };
        public KichThuocCua CuaTroi { get; set; } = new() { RongDai = 3000, Cao = 1000 };
        public double RongToiThieu { get; set; } = 600;
    }

    public sealed class QuyTacVanPhong
    {
        public double RongHanhLang { get; set; } = 2000;
        public TuongXayKhaiBao TuongNgoai { get; set; } = new() { Day = 220, VatLieu = VatLieuXay.GachDac };
        public TuongXayKhaiBao TuongTrong { get; set; } = new() { Day = 110, VatLieu = VatLieuXay.GachDac };
        public ThangKhaiBao Thang { get; set; } = new();
        /// <summary>Tự bố trí ô thang thứ hai ở đầu hành lang đối diện khi tầng trên cần hai lối ra (QCVN 06:2022 3.2.6) hoặc
        /// khoảng cách thoát nạn tới một thang vượt giới hạn (3.3.2, Phụ lục G). Ngưỡng lấy từ rà soát TN-09, TN-10.</summary>
        public bool TuDongThangThuHai { get; set; } = true;
        public KichThuocCua CuaChinh { get; set; } = new() { Rong = 1400, Cao = 2400 };
        public KichThuocCua CuaPhong { get; set; } = new() { Rong = 900, Cao = 2200 };
        public KichThuocCua CuaWc { get; set; } = new() { Rong = 750, Cao = 2200 };
        public KichThuocCua CuaSo { get; set; } = new() { Rong = 1400, Cao = 1500, CaoDoBau = 900 };
        /// <summary>Vách giữa hai phòng được kéo về trục gần nhất nếu lệch không quá giá trị này, mm.</summary>
        public double BatDinhVaoTrucTrong { get; set; } = 600;
        /// <summary>Tỷ lệ lệch diện tích so với mong muốn để cảnh báo.</summary>
        public double LechDienTichCanhBao { get; set; } = 0.3;
        public List<PhongKhaiBao> PhongMacDinh { get; set; } = new();
    }

    public sealed class QuyTacNen
    {
        public double RongViaHe { get; set; } = 1000;
        public double RongRanh { get; set; } = 300;
        public double SauRam { get; set; } = 2000;
        public double MoRongRam { get; set; } = 500;
        public double DoDocRam { get; set; } = 10;
        public double CotNgoaiNha { get; set; } = -200;
        public double KheCoGianX { get; set; } = 6000;
        public double KheCoGianY { get; set; } = 6000;
    }
}
