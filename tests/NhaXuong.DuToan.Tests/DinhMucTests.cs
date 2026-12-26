using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.Tests
{
    public class DinhMucTests
    {
        private static readonly BangTraDinhMuc Bang = BangTraDinhMuc.MacDinh();
        private static readonly DanhMucVatTu Dm = DanhMucVatTu.MacDinh();
        private static string TepMau(string ten) => Path.Combine(AppContext.BaseDirectory, "TepMau", ten);

        private static KetQuaGan Gan(string moTa, string dv = "", Dictionary<string, string>? td = null, ThuocTinhCongViec? tt = null) =>
            new GanMaDinhMuc(Bang, td).Gan(new CongViec { MoTa = moTa, DonVi = dv, ThuocTinh = tt });

        private static string ThuMucTam()
        {
            var p = Path.Combine(Path.GetTempPath(), "nx_dm_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(p);
            return p;
        }

        // ---------- Bảng tra ----------

        [Fact]
        public void BangMacDinh_DocKhongLoi_MaKhongTrung_DuHaoPhi()
        {
            Assert.Empty(Bang.CanhBao);
            Assert.True(Bang.Ma.Count >= 150, $"chỉ có {Bang.Ma.Count} mã");
            Assert.Equal(Bang.Ma.Count, Bang.Ma.Select(m => m.MaHieu).Distinct().Count());
            Assert.All(Bang.Ma, m => Assert.NotEmpty(m.HaoPhi));
            Assert.All(Bang.Ma, m => Assert.NotEmpty(m.Luat.BatBuoc));
            Assert.All(Bang.Ma.SelectMany(m => m.GoiY), g => Assert.NotNull(Bang.TheoMa(g)));
        }

        [Fact]
        public void BangMacDinh_PhuDuCacLoaiCongViecDeBai()
        {
            foreach (var nhom in new[] { "Đất", "Bê tông", "Cốt thép", "Ván khuôn", "Kết cấu thép", "Mái, vách", "Xây", "Trát", "Sơn", "Nền", "Cửa", "Thoát nước" })
                Assert.Contains(Bang.Ma, m => m.Nhom == nhom);
        }

        [Fact]
        public void BangMacDinh_MoiVatLieuCoTrongDanhMucVatTuHoacCapPhoi()
        {
            foreach (var m in Bang.Ma)
                foreach (var h in PhanTichVatTu.CuTheHoa(m, null, Bang).Where(h => h.Loai == LoaiHaoPhi.VL && !h.LaPhanTram))
                {
                    Assert.True(Dm.TheoMa(h.Ma) != null, $"{m.MaHieu}: vật tư {h.Ma} không có trong danh mục");
                    Assert.Equal("", h.GhiChu);
                }
        }

        [Fact]
        public void BangMacDinh_GhiNguonVaMucDoiChieu()
        {
            Assert.All(Bang.Ma, m => Assert.False(string.IsNullOrWhiteSpace(m.Nguon)));
            Assert.Contains(Bang.Ma, m => m.DoiChieu == MucDoiChieu.Trich && m.Nguon.Contains("38/2026"));
            Assert.All(Bang.Ma.Where(m => m.MaHieu.StartsWith("TT.")), m => Assert.Equal(MucDoiChieu.TamTinh, m.DoiChieu));
            // Số liệu trích TT 38/2026: AB.25112 (máy đào 0,8m3, rộng ≤6m, cấp II) nhân công 3,80, máy 0,372 ca.
            var ab = Bang.TheoMa("AB.25112")!;
            Assert.Equal(3.80, ab.HaoPhi.Single(h => h.Loai == LoaiHaoPhi.NC).HaoPhi);
            Assert.Equal(0.372, ab.HaoPhi.Single(h => h.Loai == LoaiHaoPhi.M).HaoPhi);
        }

        [Fact]
        public void XuatRoiDocLai_GiongMacDinh()
        {
            var d = ThuMucTam();
            BangTraDinhMuc.XuatMacDinh(d);
            var b = BangTraDinhMuc.DocThuMuc(d);
            Assert.Equal(Bang.Ma.Count, b.Ma.Count);
            Assert.Equal(Bang.Ma.Sum(m => m.HaoPhi.Count), b.Ma.Sum(m => m.HaoPhi.Count));
        }

        [Fact]
        public void BangSua_LoiDuocBaoRo()
        {
            var b = BangTraDinhMuc.Doc(
                "ma_hieu,ten,don_vi,nhom,tu_khoa,dieu_kien\nX.1,A,m3,N,abc,rong<=x\nX.1,B,m3,N,abc,\n",
                "ma_hieu,loai,ma,ten,don_vi,hao_phi\nY.9,NC,NC,a,công,1\nX.1,ZZ,NC,a,công,1\n", "ma_vua,ma_vat_tu,don_vi,luong\n");
            Assert.Contains(b.CanhBao, c => c.Contains("lặp lại"));
            Assert.Contains(b.CanhBao, c => c.Contains("Y.9"));
            Assert.Contains(b.CanhBao, c => c.Contains("VL, NC hoặc M"));
            Assert.Contains(b.CanhBao, c => c.Contains("chỉ dùng phép '='"));
        }

        // ---------- Đọc thuộc tính ----------

        [Theory]
        [InlineData("Đào móng bằng máy đào ≤0,8m3, rộng ≤6m, đất cấp II", "cap_dat", 2.0)]
        [InlineData("Đào móng bằng máy đào ≤0,8m3, rộng ≤6m, đất cấp II", "rong", 6.0)]
        [InlineData("Đào móng bằng máy đào ≤0,8m3, rộng ≤6m, đất cấp II", "gau", 0.8)]
        [InlineData("Bê tông lót móng, chiều rộng ≤250cm", "rong", 2.5)]
        [InlineData("Bê tông móng đá 1x2 mác 300", "mac", 300.0)]
        [InlineData("Bê tông móng B20", "mac", 250.0)]
        [InlineData("Xây tường dày ≤30cm vữa XM mác 75", "mac_vua", 75.0)]
        [InlineData("Xây tường dày ≤30cm vữa XM mác 75", "day", 30.0)]
        [InlineData("Xây tường dày 220", "day", 22.0)]
        [InlineData("Trát tường trong, chiều dày trát 1,5cm, vữa XM M75", "day", 1.5)]
        [InlineData("Cốt thép cột, đường kính ≤18mm, chiều cao ≤28m", "d", 18.0)]
        [InlineData("Cốt thép cột, đường kính ≤18mm, chiều cao ≤28m", "cao", 28.0)]
        [InlineData("Cốt thép móng Ø16", "d", 16.0)]
        [InlineData("Vận chuyển đất ô tô tự đổ 10T, phạm vi ≤1000m", "tai", 10.0)]
        [InlineData("Vận chuyển đất ô tô tự đổ 10T, phạm vi ≤1000m", "cu_ly", 1000.0)]
        [InlineData("Vận chuyển đất tiếp 1km, trong phạm vi ≤5km", "cu_ly", 5000.0)]
        [InlineData("Đắp đất bằng đầm cóc, độ chặt K=0,95", "k", 0.95)]
        [InlineData("Đắp đất nền độ chặt K95", "k", 0.95)]
        [InlineData("Lợp mái tôn dày 0,45mm", "day_ton", 0.45)]
        [InlineData("Lợp mái tôn mạ màu 0.40 ly", "day_ton", 0.40)]
        [InlineData("Sản xuất vì kèo khẩu độ 24m", "khau_do", 24.0)]
        [InlineData("Bê tông cột tiết diện ≤0,1m2", "td", 0.1)]
        public void DocThuocTinhSo(string moTa, string ten, double gt)
        {
            var tt = ThuocTinhCongViec.DocMoTa(moTa);
            Assert.True(tt.So.ContainsKey(ten), $"không đọc được {ten}: {tt}");
            Assert.Equal(gt, tt.So[ten].Duoi, 4);
        }

        [Fact]
        public void DocThuocTinh_LonHonLaLopTren()
        {
            var tt = ThuocTinhCongViec.DocMoTa("Đào móng rộng >20m, cốt thép d>18mm");
            Assert.True(tt.So["rong"].Duoi > 20);
            Assert.True(tt.So["d"].Duoi > 18);
        }

        [Theory]
        [InlineData("Bê tông móng thương phẩm đổ bằng máy bơm", "thi_cong", "bom")]
        [InlineData("Bê tông móng, vữa trộn bằng máy tại chỗ, đổ thủ công", "thi_cong", "tron")]
        [InlineData("Ván khuôn thép móng dài", "vk", "kim_loai")]
        [InlineData("Ván khuôn gỗ cột", "vk", "go")]
        [InlineData("Ván khuôn ván ép phủ phim cột", "vk", "cong_nghiep")]
        [InlineData("Sản xuất cột thép tổ hợp", "cot_thep", "to_hop")]
        [InlineData("Bê tông móng đá 1x2", "da", "1x2")]
        public void DocThuocTinhChu(string moTa, string ten, string gt)
        {
            var tt = ThuocTinhCongViec.DocMoTa(moTa);
            Assert.Equal(gt, tt.Chu[ten]);
        }

        [Fact]
        public void DocThuocTinh_KhongNhamChuDThanhDuongKinh()
        {
            var tt = ThuocTinhCongViec.DocMoTa("Đào đất, đắp đất, đá dăm 1x2, dày 10cm, dầm 6m");
            Assert.False(tt.So.ContainsKey("d"));
        }

        // ---------- Gán mã ----------

        [Theory]
        [InlineData("Đào móng bằng máy đào ≤0,8m3, rộng ≤6m, đất cấp II", "100m3", "AB.25112")]
        [InlineData("Đào móng bằng máy đào ≤1,25m3, rộng >20m, đất cấp III", "100m3", "AB.25423")]
        [InlineData("Đào móng cột, trụ, hố kiểm tra, rộng ≤1m, sâu ≤1m, đất cấp II", "m3", "AB.11412")]
        [InlineData("Đào móng cột, trụ, hố kiểm tra, rộng >1m, sâu >1m, đất cấp III", "m3", "AB.11443")]
        [InlineData("Vận chuyển đất bằng ô tô tự đổ 10T, phạm vi ≤1000m, đất cấp II", "100m3", "AB.41432")]
        [InlineData("Vận chuyển đất tiếp 1km bằng ô tô 10T trong phạm vi ≤5km, đất cấp II", "100m3/1km", "AB.42132")]
        [InlineData("Đắp cát nền móng công trình", "m3", "AB.13411")]
        [InlineData("Đắp đất nền móng công trình", "m3", "AB.13111")]
        [InlineData("Đắp đất nền móng bằng máy đầm cóc, độ chặt K=0,95", "100m3", "AB.65130")]
        [InlineData("Bê tông lót móng đá 4x6 mác 100, rộng ≤250cm", "m3", "AF.11111")]
        [InlineData("Bê tông móng SX qua dây chuyền trạm trộn, đổ bằng máy bơm, rộng ≤250cm, đá 1x2, mác 250", "m3", "AF.31110")]
        [InlineData("Bê tông móng thương phẩm đổ bằng bơm, rộng >250cm", "m3", "AF.31120")]
        [InlineData("Bê tông móng vữa trộn bằng máy tại chỗ, đổ thủ công, rộng ≤250cm, M200", "m3", "AF.11211")]
        [InlineData("Bê tông giằng móng thương phẩm đổ bằng bơm, rộng ≤250cm", "m3", "AF.31110")]
        [InlineData("Bê tông nền xưởng đá 1x2 M250 đổ bằng máy bơm", "m3", "AF.31310")]
        [InlineData("Bê tông cột tiết diện >0,1m2, cao ≤6m, thương phẩm, bơm", "m3", "AF.32221")]
        [InlineData("Bê tông xà dầm, giằng nhà, cao ≤6m, bê tông thương phẩm đổ bằng bơm", "m3", "AF.32311")]
        [InlineData("Bê tông sàn mái SX qua dây chuyền, bơm, cao ≤28m, B20", "m3", "AF.32412")]
        [InlineData("Sản xuất, lắp dựng cốt thép móng, đường kính ≤10mm", "tấn", "AF.61110")]
        [InlineData("Cốt thép móng d>18", "tấn", "AF.61130")]
        [InlineData("Sản xuất, lắp dựng cốt thép cột, đường kính ≤18mm, chiều cao ≤6m", "tấn", "AF.61421")]
        [InlineData("Cốt thép xà dầm, giằng, d>18mm, cao ≤28m", "tấn", "AF.61532")]
        [InlineData("Cốt thép sàn mái d≤10, cao ≤6m", "tấn", "AF.61711")]
        [InlineData("Cốt thép nền xưởng D10", "kg", "AF.61110")]
        [InlineData("Ván khuôn kim loại móng cột", "100m2", "AF.82521")]
        [InlineData("Ván khuôn thép móng dài, giằng móng", "100m2", "AF.82511")]
        [InlineData("Ván khuôn gỗ xà dầm, giằng", "100m2", "AF.81141")]
        [InlineData("Ván khuôn cột ván ép phủ phim, cao ≤16m", "100m2", "AF.83411")]
        [InlineData("Sản xuất cột thép tổ hợp tiết diện I", "tấn", "AI.11111")]
        [InlineData("Sản xuất cột bằng thép hình", "tấn", "AI.11211")]
        [InlineData("Sản xuất vì kèo thép khẩu độ 24m", "tấn", "AI.12121")]
        [InlineData("Sản xuất dầm cầu trục, dầm hãm", "tấn", "AI.13211")]
        [InlineData("Lắp dựng cột thép các loại", "tấn", "AI.61111")]
        [InlineData("Lắp dựng vì kèo thép, khẩu độ ≤18m", "tấn", "AI.63111")]
        [InlineData("Lắp dựng xà gồ thép C200", "tấn", "AI.64111")]
        [InlineData("Lắp dựng giằng mái, giằng cột", "tấn", "AI.65111")]
        [InlineData("Lắp dựng dầm cầu trục", "tấn", "AI.62111")]
        [InlineData("Lợp mái tôn múi chiều dài bất kỳ, tôn dày 0,45mm", "100m2", "AK.12221")]
        [InlineData("Lợp tấm lấy sáng polycarbonate", "100m2", "AK.12420")]
        [InlineData("Lắp đặt ống nhựa PVC thoát nước mưa D110", "100m", "BB.13107")]
        [InlineData("Xây tường thẳng gạch chỉ 6,5x10,5x22, dày ≤30cm, cao ≤6m, vữa XM mác 75", "m3", "AE.22214")]
        [InlineData("Xây tường gạch đặc dày 110, vữa XM M50", "m3", "AE.22113")]
        [InlineData("Trát tường ngoài dày 1,5cm, vữa XM M75", "m2", "AK.21124")]
        [InlineData("Trát tường trong, chiều dày trát 1,5cm, vữa XM mác 75", "m2", "AK.21224")]
        [InlineData("Trát tường trong dày 2cm vữa M50", "m2", "AK.21233")]
        [InlineData("Sơn tường trong nhà đã bả, 1 nước lót 2 nước phủ", "m2", "AK.84114")]
        [InlineData("Sơn tường ngoài nhà đã bả, 1 nước lót 2 nước phủ", "m2", "AK.84214")]
        [InlineData("Sơn kết cấu thép 1 nước chống gỉ, 2 nước phủ", "m2", "AK.83411")]
        [InlineData("Lát gạch nền khu vệ sinh", "m2", "AK.51250")]
        public void GanChacChan(string moTa, string dv, string ma)
        {
            var kq = Gan(moTa, dv);
            Assert.True(kq.TrangThai == TrangThaiGan.ChacChan, $"{moTa} → {kq.TrangThai} {kq.MaHieu} ({kq.LyDo}) gợi ý {string.Join(",", kq.GoiY.Select(g => g.MaHieu))}");
            Assert.Equal(ma, kq.MaHieu);
        }

        [Theory]
        [InlineData("Bê tông móng đá 1x2 M250", "AF.31110", "AF.11211")]                // thiếu cách thi công và chiều rộng
        [InlineData("Bê tông cột đá 1x2 M250, tiết diện ≤0,1m2, cao ≤6m", "AF.32211", "AF.12211")]
        [InlineData("Ván khuôn móng cột", "AF.82521", "AF.81122")]                      // thiếu loại ván khuôn
        [InlineData("Đào móng bằng máy đào ≤0,8m3, rộng ≤6m", "AB.25111", "AB.25112")]   // thiếu cấp đất
        [InlineData("Cốt thép cột d≤10", "AF.61411", "AF.61412")]                       // thiếu chiều cao
        public void ThieuThongTin_CanChonKemGoiY(string moTa, string goiY1, string goiY2)
        {
            var kq = Gan(moTa);
            Assert.Equal(TrangThaiGan.CanChon, kq.TrangThai);
            Assert.Null(kq.Ma);
            Assert.InRange(kq.GoiY.Count, 2, 3);
            var ma = kq.GoiY.Select(g => g.MaHieu).ToList();
            Assert.Contains(goiY1, ma);
            Assert.Contains(goiY2, ma);
            Assert.Contains("mô tả chưa ghi", kq.LyDo);
        }

        [Theory]
        [InlineData("Lắp dựng vách tôn dày 0.40mm", "TT.VACHTON", "AK.12221")]
        [InlineData("Lắp đặt bu lông neo M24 chân cột", "TT.BULONG.NEO", "AI.61111")]
        [InlineData("Xây tường gạch block bê tông", "TT.XAY.BLOCK", "AE.22214")]
        [InlineData("Cung cấp lắp dựng cửa cuốn", "TT.CUA.CUON", "AH.32111")]
        [InlineData("Cung cấp lắp dựng cửa gỗ công nghiệp", "TT.CUA.GO", "AH.32111")]
        [InlineData("Cung cấp lắp dựng cửa nhựa lõi thép uPVC", "TT.CUA.NHUA", "AH.32111")]
        [InlineData("Sản xuất lắp dựng máng xối tôn", "TT.MANGXOI", "AI.13111")]
        public void MaTamTinh_LuonCanChonKemMaVanDung(string moTa, string tt, string vanDung)
        {
            var kq = Gan(moTa);
            Assert.Equal(TrangThaiGan.CanChon, kq.TrangThai);
            Assert.Equal(tt, kq.GoiY[0].MaHieu);
            Assert.Contains(vanDung, kq.GoiY.Select(g => g.MaHieu));
        }

        [Fact]
        public void TraiDieuKien_CanChonVaNoiLyDo()
        {
            var kq = Gan("Bê tông cột tiết diện ≤0,1m2, cao 40m, bê tông thương phẩm đổ bằng bơm");
            Assert.Equal(TrangThaiGan.CanChon, kq.TrangThai);
            Assert.Contains("không mã nào thoả", kq.LyDo);
            Assert.NotEmpty(kq.GoiY);
        }

        [Fact]
        public void KhongCoTrongBang_KhongGoiYBua()
        {
            var kq = Gan("Lắp dựng hệ thống chống sét");
            Assert.Equal(TrangThaiGan.KhongCo, kq.TrangThai);
            Assert.Empty(kq.GoiY);
        }

        [Fact]
        public void DonViKhongDoiDuoc_LoaiMa()
        {
            var kq = Gan("Đắp cát nền móng công trình", "tấn");
            Assert.NotEqual(TrangThaiGan.ChacChan, kq.TrangThai);
            Assert.Contains("đơn vị", kq.LyDo);
        }

        [Fact]
        public void ThuocTinhTuMoHinh_DeLenMoTa()
        {
            var tt = new ThuocTinhCongViec();
            tt.DatSo("cap_dat", 3);
            tt.DatSo("rong", 8);
            var kq = Gan("Đào móng bằng máy đào ≤0,8m3, rộng ≤6m, đất cấp II", tt: tt);
            Assert.Equal("AB.25213", kq.MaHieu);
            tt = new ThuocTinhCongViec();
            tt.DatChu("thi_cong", "bom");
            tt.DatSo("rong", 1.2);
            Assert.Equal("AF.31110", Gan("Bê tông móng", tt: tt).MaHieu);
        }

        [Theory]
        [InlineData("m3", "100m3", 0.01)]
        [InlineData("100m3", "100m3", 1)]
        [InlineData("kg", "tấn", 0.001)]
        [InlineData("Tấn", "tấn", 1)]
        [InlineData("m2", "100m2", 0.01)]
        [InlineData("100m3", "100m3/1km", 1)]
        [InlineData("bộ", "cái", 1)]
        public void HeSoDonVi(string tu, string den, double hs) => Assert.Equal(hs, GanMaDinhMuc.HeSoDonVi(tu, den)!.Value, 6);

        [Fact]
        public void HeSoDonVi_KhacLoai_Null()
        {
            Assert.Null(GanMaDinhMuc.HeSoDonVi("m2", "m3"));
            Assert.Null(GanMaDinhMuc.HeSoDonVi("", "m3"));
        }

        [Fact]
        public void KhoaTuDien_GiuPhepSoSanh()
        {
            Assert.NotEqual(GanMaDinhMuc.KhoaTuDien("Cốt thép móng d≤18"), GanMaDinhMuc.KhoaTuDien("Cốt thép móng d>18"));
            Assert.Equal(GanMaDinhMuc.KhoaTuDien("Cốt thép móng d≤18"), GanMaDinhMuc.KhoaTuDien("cốt  thép MÓNG d<=18"));
        }

        [Fact]
        public void CotThepVaCotThep_KhongLanNhau()
        {
            Assert.StartsWith("AF.6", Gan("Lắp dựng cốt thép cột d≤10 cao ≤6m").MaHieu);
            Assert.Equal("AI.61111", Gan("Lắp dựng cột thép").MaHieu);
        }

        // ---------- Từ điển người dùng ----------

        [Fact]
        public void ChonMa_LuuTuDien_LanSauTuNhan()
        {
            var d = ThuMucTam();
            var moTa = "Ván khuôn móng cột";
            Assert.Equal(TrangThaiGan.CanChon, Gan(moTa).TrangThai);
            var kq = new List<KetQuaGan> { Gan(moTa) };
            var tep = Path.Combine(d, "x_can_chon.csv");
            var csv = XuLyDanhSach.CsvCanChon(kq);
            var dong = csv.TrimEnd('\n').Split('\n');
            File.WriteAllText(tep, dong[0] + "\n" + dong[1] + "AF.82521 – Ván khuôn…\n", new UTF8Encoding(true));
            var (n, loi) = XuLyDanhSach.ApDungChon(tep, Bang, d);
            Assert.Empty(loi);
            Assert.Equal(1, n);
            var lan2 = Gan(moTa, td: GanMaDinhMuc.DocTuDien(d));
            Assert.Equal(TrangThaiGan.NguoiDungChon, lan2.TrangThai);
            Assert.Equal("AF.82521", lan2.MaHieu);
        }

        [Fact]
        public void ChonMa_KhongCoTrongBang_BaoLoi()
        {
            var d = ThuMucTam();
            var tep = Path.Combine(d, "c.csv");
            File.WriteAllText(tep, "stt,mo_ta,chon_ma\n1,Ván khuôn móng cột,ZZ.99999\n");
            var (n, loi) = XuLyDanhSach.ApDungChon(tep, Bang, d);
            Assert.Equal(0, n);
            Assert.Single(loi);
        }

        // ---------- Hao phí, vật tư, giá ----------

        [Fact]
        public void CuTheHoa_ThayMacVaPhanTichVua()
        {
            var tt = ThuocTinhCongViec.DocMoTa("Bê tông móng bơm mác 300");
            var hp = PhanTichVatTu.CuTheHoa(Bang.TheoMa("AF.31110")!, tt, Bang);
            Assert.Contains(hp, h => h.Ma == "BT.M300" && h.HaoPhi == 1.015);
            Assert.Contains(PhanTichVatTu.CuTheHoa(Bang.TheoMa("AF.31110")!, null, Bang), h => h.Ma == "BT.M250");

            var xay = PhanTichVatTu.CuTheHoa(Bang.TheoMa("AE.22214")!, null, Bang);
            var xm = xay.Single(h => h.Ma == "XM.PCB40");
            Assert.Equal("VXM.M75", xm.TuVua);
            Assert.True(xm.HaoPhi > 50 && xm.HaoPhi < 150);
            Assert.DoesNotContain(xay, h => h.Ma.StartsWith("VXM"));
        }

        [Fact]
        public void CuTheHoa_ThepNhoDungThepCuon_TonTheoDoDay()
        {
            var hp = PhanTichVatTu.CuTheHoa(Bang.TheoMa("AF.61110")!, ThuocTinhCongViec.DocMoTa("cốt thép móng Ø8"), Bang);
            Assert.Contains(hp, h => h.Ma == "THEP.CUON");
            var ton = PhanTichVatTu.CuTheHoa(Bang.TheoMa("AK.12221")!, ThuocTinhCongViec.DocMoTa("lợp tôn dày 0,40mm"), Bang);
            Assert.Contains(ton, h => h.Ma == "TON.040");
        }

        private static BangGiaVatTu GiaMau(string noiDung)
        {
            var d = ThuMucTam();
            var p = Path.Combine(d, "bang_gia_chung.csv");
            File.WriteAllText(p, noiDung, new UTF8Encoding(true));
            return BangGiaVatTu.Doc(p);
        }

        [Fact]
        public void BangGia_KyMoiNhat_TrungVi_BoDongCanChon()
        {
            var gia = GiaMau(string.Join("\n",
                "tinh,ky,ma_noi_bo,trang_thai_khop,don_vi_dinh_muc,gia_quy_doi,khu_vuc",
                "A,2026-09,BT.M250,ChacChan,m3,1000000,X",
                "A,2026-10,BT.M250,ChacChan,m3,1200000,X",
                "A,2026-10,BT.M250,ChacChan,m3,1400000,Y",
                "A,2026-10,BT.M250,ChacChan,m3,1300000,Z",
                "A,2026-10,NUOC,CanChon,lít,10,X", ""));
            var g = gia.TimGia("BT.M250")!;
            Assert.Equal(1300000, g.Gia);
            Assert.Equal(3, g.SoDong);
            Assert.Null(gia.TimGia("NUOC"));
        }

        [Fact]
        public void DonGiaVatLieu_CongVLKhac_BaoThieuGia()
        {
            var gia = GiaMau("tinh,ky,ma_noi_bo,trang_thai_khop,don_vi_dinh_muc,gia_quy_doi\nA,2026-10,BT.M250,ChacChan,m3,1000000\n");
            var hp = PhanTichVatTu.CuTheHoa(Bang.TheoMa("AF.31110")!, null, Bang);
            var (dg, thieu) = PhanTichVatTu.DonGiaVatLieu(hp, gia);
            Assert.Equal(Math.Round(1.015 * 1000000 * 1.01), dg);
            Assert.Contains("NUOC", thieu);
        }

        [Fact]
        public void KiemTra_LietKeVatTuChuaCoGia()
        {
            var gia = GiaMau("tinh,ky,ma_noi_bo,trang_thai_khop,don_vi_dinh_muc,gia_quy_doi\nA,2026-10,XM.PCB40,ChacChan,kg,1600\n");
            var kq = KetQuaKiemTra.Chay(Bang, Dm, gia);
            Assert.Contains("XM.PCB40", kq.CoGia);
            Assert.True(kq.ChuaCoGia.ContainsKey("NUOC"));
            Assert.Contains("AE.22214", kq.ChuaCoGia["CAT.XAY"]);
            Assert.True(kq.ChuaCoGia.ContainsKey("BT.M400"), "phải xét mọi mác của mẫu BT.M{mac}");
            Assert.Empty(kq.KhongCoTrongDanhMuc);
            Assert.Empty(kq.MaThieuHaoPhi);
            Assert.Empty(kq.LoiKhac);
            Assert.Equal(Bang.Ma.Count, kq.SoTrich + kq.SoChua + kq.SoTamTinh);
        }

        // ---------- Danh sách, đối chiếu G8, nhập định mức ----------

        [Fact]
        public void DanhSachMau_GanDuocPhanLon()
        {
            var ds = DanhSachCongViec.Doc(TepMau("cong_viec_mau1_thep_24x72.csv"));
            Assert.Equal(52, ds.Count);
            Assert.Equal(2, ds[0].ThuocTinh!.So["cap_dat"].Duoi);
            var kq = ds.Select(new GanMaDinhMuc(Bang).Gan).ToList();
            var tk = XuLyDanhSach.Dem(kq, Bang, BangGiaVatTu.Rong());
            Assert.True(tk.DaGan >= 30, $"chỉ gán {tk.DaGan}");
            Assert.True(tk.CanChon >= 10);
            Assert.True(tk.KhongCo <= 2);
            Assert.Equal(0.0412, kq[0].KhoiLuongDinhMuc!.Value / 100, 6);
            var csv = XuLyDanhSach.CsvKetQua(kq, Bang, BangGiaVatTu.Rong());
            Assert.Equal(ds.Count + 1, DocBang.DocDongCsv(csv).Count);
        }

        [Fact]
        public void DoiChieuG8_PhatHienKhacMaVaMauThuan()
        {
            var ds = DanhSachCongViec.Doc(TepMau("du_toan_g8_gia_lap.csv"));
            Assert.Equal(22, ds.Count);                                         // bỏ dòng nhóm A/B và dòng diễn giải
            var kq = KetQuaDoiChieu.Chay(ds, new GanMaDinhMuc(Bang));
            Assert.Equal(22, kq.Tong);
            Assert.True(kq.Khop >= 17, kq.TaoVanBan("x"));
            Assert.Contains(kq.Dong, d => d.Loai == KetQuaDoiChieu.LoaiKhac && d.Kq.CongViec.MaHieuNguon == "AB.25122");
            // Mốc 5 thêm AK.31110 (ốp gạch tường) vào bảng tra: dòng này từ "mã G8 chưa có trong bảng tra" thành khớp.
            Assert.Contains(kq.Dong, d => d.Loai == KetQuaDoiChieu.LoaiKhop && d.Kq.CongViec.MaHieuNguon == "AK.31110");
            Assert.Single(kq.KhongNhatQuan);
            Assert.Contains("AK.21223", kq.KhongNhatQuan[0]);
        }

        [Fact]
        public void DoiChieuG8_Hoc_LanSauCungMa()
        {
            var d = ThuMucTam();
            var ds = DanhSachCongViec.Doc(TepMau("du_toan_g8_gia_lap.csv"));
            var kq = KetQuaDoiChieu.Chay(ds, new GanMaDinhMuc(Bang));
            Assert.True(kq.HocVaoTuDien(Bang, d) >= 1);
            var lai = KetQuaDoiChieu.Chay(ds, new GanMaDinhMuc(Bang, GanMaDinhMuc.DocTuDien(d)));
            Assert.Contains(lai.Dong, x => x.Kq.CongViec.MoTa == "Lắp dựng vách tôn" && x.Loai == KetQuaDoiChieu.LoaiKhop);
        }

        [Fact]
        public void NhapDinhMuc_ThayHaoPhi_GiuMauVaVua()
        {
            var d = ThuMucTam();
            var nhap = NhapDinhMuc.Doc(TepMau("dinh_muc_nhap_gia_lap.csv"), Dm);
            Assert.Equal(3, nhap.HaoPhi.Count);
            Assert.Contains(nhap.VatLieuChuaKhop, v => v.Contains("Bột màu lạ"));
            var (n, khongCo) = NhapDinhMuc.GhiVaoBangTra(nhap, d);
            Assert.Equal(2, n);
            Assert.Equal(new[] { "XX.99999" }, khongCo);

            var b = BangTraDinhMuc.DocThuMuc(d);
            Assert.Empty(b.CanhBao);
            var bt = b.TheoMa("AF.31110")!;
            Assert.Equal(0.31, bt.HaoPhi.Single(h => h.Loai == LoaiHaoPhi.NC).HaoPhi);
            Assert.Contains(bt.HaoPhi, h => h.Ma == "BT.M{mac:250}" && h.HaoPhi == 1.015);     // giữ mẫu theo mác
            Assert.Contains(bt.HaoPhi, h => h.Ma == "VLKHAC" && h.HaoPhi == 2);
            Assert.All(bt.HaoPhi, h => Assert.StartsWith("nhập từ", h.Nguon));
            var xay = b.TheoMa("AE.22214")!;
            Assert.Contains(xay.HaoPhi, h => h.Ma == "VXM.M75" && h.HaoPhi == 0.30);             // vữa giữ mã theo mác để phân tích cấp phối
            Assert.Contains(xay.HaoPhi, h => h.Ma == "GACH.DAC" && h.HaoPhi == 552);
            Assert.Equal(Bang.TheoMa("AB.25112")!.HaoPhi.Count, b.TheoMa("AB.25112")!.HaoPhi.Count); // mã khác giữ nguyên
        }

        [Theory]
        [InlineData("1,015", 1.015)]
        [InlineData("0,036", 0.036)]
        [InlineData("1.005", 1005)]
        [InlineData("552", 552)]
        [InlineData("0.31", 0.31)]
        [InlineData("1.234,5", 1234.5)]
        public void DocSoDinhMuc_QuyUocVietNam(string s, double v) => Assert.Equal(v, NhapDinhMuc.DocSoDinhMuc(s)!.Value, 6);
    }
}
