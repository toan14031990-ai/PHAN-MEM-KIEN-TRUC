using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>
    /// Mặt đứng khối văn phòng ngoài xưởng: mỗi mặt không ghép vào xưởng một hình. Tường xây, sàn tầng, sàn mái + tường chắn mái,
    /// cửa đi / cửa sổ / vách kính mặt tiền (chia ô khung nhôm), trục và cao độ.
    /// </summary>
    public sealed class MatDungVanPhong : HinhDungCoSo
    {
        private const double DaySan = 120;
        private double ChanMai => _m.CongTrinh.KienTruc?.ChieuCaoTuong.ChanMaiVanPhong ?? 900;
        private readonly int _canh;
        private readonly string _ten;
        private readonly VungVanPhong _v;
        private readonly KhoiVanPhong _kvp;
        private readonly List<TuongDinhVi> _tuong;
        private readonly List<(Hop Hop, CuaDinhVi Cua)> _lo = new();
        private double _a, _b, _zMai;

        /// <summary>Các mặt đứng văn phòng: (cạnh 0 trái, 1 phải, 2 dưới, 3 trên; tên hình). Rỗng nếu không có văn phòng ngoài xưởng.</summary>
        public static List<(int Canh, string Ten)> CacMat(MoHinhDaDung m)
        {
            var kq = new List<(int, string)>();
            // Khối văn phòng luôn vẽ thêm trên mặt đứng xưởng; tờ riêng có thể tắt bằng GopVaoMatDungXuong.
            if (GopVaoMatDungXuong || m.KienTruc.VungVanPhong is not { NgoaiXuong: true } v) return kq;
            var chung = new[] { v.ChungTrai, v.ChungPhai, v.ChungDuoi, v.ChungTren };
            for (int c = 0; c < 4; c++)
            {
                if (chung[c]) continue;
                var n = HuongNhin(c);
                var r = new Diem2(n.Y, -n.X);
                var truc = (c < 2 ? v.TrucDoc : v.TrucNgang).OrderBy(t => c < 2 ? t.ToaDo * r.Y : t.ToaDo * r.X).ToList();
                kq.Add((c, truc.Count > 1 ? $"MẶT ĐỨNG VĂN PHÒNG TRỤC {truc[0].Ten}-{truc[truc.Count - 1].Ten}" : "MẶT ĐỨNG VĂN PHÒNG"));
            }
            return kq;
        }

        /// <summary>true: chỉ vẽ văn phòng trên mặt đứng xưởng, bỏ tờ riêng. Mặc định false: có cả tờ riêng và hình trên mặt đứng xưởng.</summary>
        public static bool GopVaoMatDungXuong { get; set; } = false;

        private static Diem2 HuongNhin(int canh) => canh switch { 0 => new Diem2(1, 0), 1 => new Diem2(-1, 0), 2 => new Diem2(0, 1), _ => new Diem2(0, -1) };

        public MatDungVanPhong(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, int canh, string ten)
            : base(m, c, tc, HuongNhin(canh))
        {
            _canh = canh; _ten = ten;
            _v = m.KienTruc.VungVanPhong!;
            _kvp = m.CongTrinh.KhoiVanPhong!;
            double toaDo = canh switch { 0 => _v.X0, 1 => _v.X1, 2 => _v.Y0, _ => _v.Y1 };
            bool doc = canh < 2;
            _tuong = m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.VanPhong && (doc
                ? Math.Abs(w.Dau.X - toaDo) < 1 && Math.Abs(w.Cuoi.X - toaDo) < 1
                : Math.Abs(w.Dau.Y - toaDo) < 1 && Math.Abs(w.Cuoi.Y - toaDo) < 1)).ToList();
        }

        protected override string TieuDeTo => _ten;
        protected override string KyHieuTo() => _tc.KyHieu ?? "";

        private double CotTang(int t)
        {
            double z = _kvp.CotNenTang1;
            for (int i = 1; i < t; i++) z += _kvp.CaoTang(i);
            return z;
        }

        protected override void ChuanBi()
        {
            var goc = new[] { new Diem2(_v.X0, _v.Y0), new Diem2(_v.X1, _v.Y0), new Diem2(_v.X1, _v.Y1), new Diem2(_v.X0, _v.Y1) };
            double h = (_kvp.TuongNgoai?.Day ?? 220) / 2;
            _a = goc.Min(p => U(p)) - h; _b = goc.Max(p => U(p)) + h;
            _zMai = CotTang(_kvp.SoTang + 1);
            U0 = _a - 1500; U1 = _b + 1500;
            Z0 = -150 - 400; Z1 = _zMai + ChanMai;

            foreach (var c in KT.Cua.Where(c => c.Tuong != null && _tuong.Contains(c.Tuong)))
            {
                double uc = U(c.Tam), z = CotTang(c.Tang) + c.CaoDoBau;
                _lo.Add((new Hop(uc - c.Rong / 2, z, uc + c.Rong / 2, z + c.Cao), c));
            }

            _cotCao.Add((-150, "SÂN"));
            _cotCao.Add((0, "NỀN TẦNG 1"));
            for (int t = 2; t <= _kvp.SoTang; t++) _cotCao.Add((CotTang(t), $"SÀN TẦNG {t}"));
            _cotCao.Add((_zMai, "SÀN MÁI"));
            _cotCao.Add((_zMai + ChanMai, "ĐỈNH TƯỜNG CHẮN MÁI"));

            foreach (var t in _canh < 2 ? _v.TrucDoc : _v.TrucNgang)
                _truc.Add((U(_canh < 2 ? new Diem2(0, t.ToaDo) : new Diem2(t.ToaDo, 0)), t.Ten));

            var kinh = _lo.Where(l => l.Cua.VatLieu.Contains("Vách kính")).ToList();
            if (kinh.Count > 0)
                _ghiChu.Add(new GhiChuMuc { NoiDung = kinh[0].Cua.VatLieu, Dich = kinh.Select(l => P(l.Hop.Tam.X, l.Hop.Tam.Y)).ToList() });
            _ghiChu.Add(new GhiChuMuc { NoiDung = "Tường xây gạch, trát vữa xi măng, sơn nước ngoài nhà", Dich = new List<Diem> { P(_b - 300, CotTang(1) + 2900), P(_a + 300, CotTang(1) + 2900), P(_b - 300, _zMai - 400) } });
            _ghiChu.Add(new GhiChuMuc { NoiDung = $"Tường chắn mái cao {So(ChanMai)} mm, sàn mái BTCT chống thấm", Dich = new List<Diem> { P(_b - 300, _zMai + ChanMai / 2) } });
        }

        protected override void VeHinh()
        {
            // Mặt đất
            Duong("KT-MD-NET", P(U0, -150), P(U1, -150));
            Duong("KT-MD-NET", P(_a, 0), P(_b, 0));
            // Đường bao khối văn phòng + tường chắn mái
            ToNen(DaGiac.TuHop(new Hop(_a, -150, _b, _zMai + ChanMai)), MauMatNgoai.TuongSon);
            DaTuyen("KT-MD-NET", new[] { P(_a, -150), P(_b, -150), P(_b, _zMai + ChanMai), P(_a, _zMai + ChanMai) }, true);
            Duong("KT-MD-NET", P(_a, _zMai + ChanMai - 100), P(_b, _zMai + ChanMai - 100));
            // Gờ sàn các tầng và sàn mái (vạch chỉ ngang mặt tường)
            for (int t = 2; t <= _kvp.SoTang + 1; t++)
            {
                double z = CotTang(t);
                HinhChuNhat("KT-MD-NET", _a, z - DaySan, _b, z);
            }
            // Cửa, vách kính
            GhiChoCua(_lo, _tuong, CotTang);
            foreach (var (h, c) in _lo)
            {
                DongKhoiCua(h, c, "_VP", () =>
                {
                ToNenCua(h, c);
                if (c.SoO != null) { VeNetCuaDung(h, c); return; }
                DaTuyen("KT-MD-CUA", DaGiac.TuHop(h), true);
                const string L = "KT-MD-CUA-CT";
                double e = Math.Min(50, h.Rong / 10);
                if (c.Loai == LoaiCua.CuaSo)
                {
                    HinhChuNhat(L, h.XMin + e, h.YMin + e, h.XMax - e, h.YMax - e);
                    bool kinh = c.VatLieu.Contains("Vách kính");
                    int n = Math.Max(1, (int)Math.Round(h.Rong / (kinh ? 1200 : 900)));
                    for (int k = 1; k < n; k++) { double u = h.XMin + h.Rong * k / n; Duong(L, P(u, h.YMin + e), P(u, h.YMax - e)); }
                    if (kinh) { double z = h.YMin + Math.Min(900, h.Cao / 3); Duong(L, P(h.XMin + e, z), P(h.XMax - e, z)); }
                }
                else
                {
                    HinhChuNhat(L, h.XMin + e, h.YMin, h.XMax - e, h.YMax - e);
                    if (c.HaiCanh) Duong(L, P(h.Tam.X, h.YMin), P(h.Tam.X, h.YMax - e));
                }
                });
                double ch = _c.CoChu.MaCua * _s;
                Them(new Chu { Lop = "KT-MD-CUA", NoiDung = c.Ma, ViTri = P(h.Tam.X, h.YMin - 1.1 * ch), ChieuCao = ch, CanLe = CanLe.Giua });
            }
        }

        protected override List<BangChuanBi> BangRieng() => new()
        {
            BangGhiChuChung(new[]
            {
                "Kích thước ghi bằng mm, cao độ ghi bằng m. Cốt ±0.000 là cốt nền hoàn thiện tầng 1 văn phòng.",
                "Khối văn phòng ngoài xưởng là kết cấu BTCT riêng, tách nhà xưởng bằng khe lún " + So(_kvp.KheLun) + " mm.",
                "Mã cửa, vách kính theo bảng thống kê cửa; màu sơn, vật liệu hoàn thiện chủ đầu tư chọn khi thi công.",
                "Bản vẽ sinh tự động từ mô hình công trình. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.",
            }),
        };
    }
}
