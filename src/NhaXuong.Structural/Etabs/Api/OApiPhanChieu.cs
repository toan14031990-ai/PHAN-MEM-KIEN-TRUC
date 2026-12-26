using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using NhaXuong.Core.KetCau;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>Bộ điều khiển ETABS qua CSI OAPI: nạp ETABSv1.dll của bản ETABS đã cài (đường dẫn trong etabs.json), tạo ETABS bằng
    /// cHelper.CreateObject(exe) / CreateObjectProgID(progId) hoặc gắn vào phiên đang mở (GetObject), rồi gọi các hàm OAPI bằng phản chiếu
    /// theo tên tham số (<see cref="PhanChieu"/>). Không tham chiếu ETABSv1.dll lúc biên dịch nên một bản nhaxuong dùng được cho nhiều bản ETABS.
    /// MỌI tên hàm OAPI nằm trong lớp này; khi một bản ETABS đổi tên hàm, thêm tên thay thế vào chuỗi "Ten|TenMoi" tương ứng.</summary>
    public sealed class OApiPhanChieu : IEtabsApi
    {
        // Giá trị enum OAPI (ETABSv1): eUnits.kN_m_C = 6; eMatType Steel 1, Concrete 2, Rebar 6; eItemType Objects 0, Group 1;
        // eItemTypeElm GroupElm 2; eCNameType LoadCase 0, LoadCombo 1; eLoadPatternType Dead 1, Live 3, Wind 6, Other 8, RoofLive 11.
        private const int KN_M_C = 6, MAT_THEP = 1, MAT_BETONG = 2, MAT_COTTHEP = 6, OBJ = 0, NHOM = 1, NHOM_ELM = 2;

        private readonly CauHinhEtabs _ch;
        private readonly DoiTuongOApi _oapi;
        private readonly DoiTuongOApi _sap;
        private readonly bool _tuMo;
        private readonly Dictionary<string, DoiTuongOApi> _con = new();
        public string PhienBan { get; private set; } = "";
        public List<string> CanhBao { get; } = new();
        /// <summary>Số lời gọi OAPI đã thực hiện (để in thống kê).</summary>
        public int SoLoiGoi { get; private set; }

        private readonly CanhGacEtabs _canh;

        private OApiPhanChieu(CauHinhEtabs ch, DoiTuongOApi oapi, bool tuMo, int? pid, Action<string>? ghi)
        {
            _ch = ch; _oapi = oapi; _tuMo = tuMo;
            _sap = PhanChieu.Con(oapi, "SapModel");
            _canh = new CanhGacEtabs(pid, tuMo, ghi);
        }

        /// <summary>Bước chạy lâu: canh cửa sổ thu nhỏ + giới hạn thời gian (xem <see cref="CanhGacEtabs"/>).</summary>
        private KetQuaGoi Canh(string viec, double phut, string doiTuong, string ham)
        {
            try { return _canh.Chay(viec, phut, () => B(doiTuong, ham)); }
            finally { lock (_canh.CanhBao) { CanhBao.AddRange(_canh.CanhBao); _canh.CanhBao.Clear(); } }
        }

        /// <summary>Kết nối ETABS theo cấu hình. <paramref name="dll"/> thay đường dẫn trong cấu hình (ví dụ trỏ tới bộ giả lập ETABSv1.dll).</summary>
        public static OApiPhanChieu KetNoi(CauHinhEtabs ch, string? dll = null, Action<string>? ghi = null)
        {
            string duong = dll ?? ch.DuongDanDll;
            if (string.IsNullOrWhiteSpace(duong) || !File.Exists(duong))
                throw new EtabsException($"Không tìm thấy thư viện ETABS API '{duong}'. Sửa \"duongDanDll\" trong etabs.json (thư mục cài ETABS, tệp ETABSv1.dll) hoặc dùng --dll <đường dẫn>.");
            Assembly asm;
            try { asm = Assembly.LoadFrom(Path.GetFullPath(duong)); }
            catch (Exception ex) { throw new EtabsException($"Không nạp được '{duong}': {ex.Message}. ETABS 21 trở về trước chỉ có thư viện COM cho .NET Framework – xem HUONG_DAN_ETABS_API.md.", ex); }
            var tHelper = asm.GetType("ETABSv1.Helper") ?? throw new EtabsException($"'{duong}' không có lớp ETABSv1.Helper – không phải thư viện ETABS API.");
            var tCHelper = asm.GetType("ETABSv1.cHelper") ?? tHelper;
            var tOapi = asm.GetType("ETABSv1.cOAPI") ?? throw new EtabsException($"'{duong}' không có giao diện ETABSv1.cOAPI.");
            var helper = new DoiTuongOApi(Activator.CreateInstance(tHelper)!, tCHelper);
            object? o;
            var truoc = CanhGacEtabs.TienTrinhEtabs();
            bool tuMo = !ch.GanVaoPhienDangMo;
            try
            {
                if (ch.GanVaoPhienDangMo)
                {
                    ghi?.Invoke($"Gắn vào ETABS đang mở ({ch.ProgId})…");
                    o = PhanChieu.Goi(helper, "GetObject", ("typeName", ch.ProgId)).GiaTri;
                }
                else if (!string.IsNullOrWhiteSpace(ch.DuongDanExe))
                {
                    ghi?.Invoke($"Mở ETABS: {ch.DuongDanExe}…");
                    o = PhanChieu.Goi(helper, "CreateObject", ("fullPath", ch.DuongDanExe)).GiaTri;
                }
                else
                {
                    ghi?.Invoke($"Mở ETABS theo ProgID {ch.ProgId}…");
                    o = PhanChieu.Goi(helper, "CreateObjectProgID", ("progID", ch.ProgId)).GiaTri;
                }
            }
            catch (EtabsException ex) { throw new EtabsException("Không tạo / gắn được ETABS: " + ex.Message + " (ETABS đã cài và có bản quyền? Chạy ETABS một lần bằng quyền quản trị để đăng ký COM, hoặc điền duongDanExe.)", ex); }
            if (o == null) throw new EtabsException(ch.GanVaoPhienDangMo ? "Không thấy phiên ETABS nào đang mở." : "cHelper trả về null – không mở được ETABS.");
            var oapi = new DoiTuongOApi(o, tOapi);
            if (tuMo)
            {
                var r = PhanChieu.Goi(oapi, "ApplicationStart");
                if (r.Ma != 0) throw new EtabsException($"cOAPI.ApplicationStart trả về {r.Ma}.");
                if (!ch.HienCuaSo) { try { PhanChieu.Goi(oapi, "Hide"); } catch (EtabsException) { } }
            }
            // Tiến trình ETABS của phiên này: tự mở → tiến trình mới xuất hiện; gắn vào phiên đang mở → chỉ biết khi máy có đúng 1 ETABS.
            var sau = CanhGacEtabs.TienTrinhEtabs();
            var moi = sau.Except(truoc).ToList();
            int? pid = tuMo ? (moi.Count == 1 ? moi[0] : (int?)null) : (sau.Count == 1 ? sau.First() : (int?)null);
            var d = new OApiPhanChieu(ch, oapi, tuMo, pid, ghi);
            try
            {
                var v = PhanChieu.Goi(d._sap, "GetVersion", ("Version", ""), ("MyVersionNumber", 0.0));
                d.PhienBan = $"ETABS {v.Lay<string>("Version")} (số hiệu {v.Lay<double>("MyVersionNumber").ToString("0.###", CultureInfo.InvariantCulture)}), thư viện {asm.GetName().Name} {asm.GetName().Version}";
            }
            catch (EtabsException) { d.PhienBan = $"(không đọc được phiên bản), thư viện {asm.GetName().Name} {asm.GetName().Version}"; }
            return d;
        }

        // ───────────────────────── tiện ích gọi ─────────────────────────

        private DoiTuongOApi C(string duong)
        {
            if (_con.TryGetValue(duong, out var d)) return d;
            d = _sap;
            foreach (var p in duong.Split('.')) d = PhanChieu.Con(d, p);
            return _con[duong] = d;
        }

        private KetQuaGoi G(string doiTuong, string ham, params (string, object?)[] ts)
        {
            SoLoiGoi++;
            return PhanChieu.Goi(doiTuong == "" ? _sap : C(doiTuong), ham, ts);
        }

        /// <summary>Gọi bắt buộc: mã khác 0 → lỗi.</summary>
        private KetQuaGoi B(string doiTuong, string ham, params (string, object?)[] ts)
        {
            var r = G(doiTuong, ham, ts);
            if (r.Ma != 0) throw new EtabsException($"{r.Ham}({MoTa(ts)}) trả về {r.Ma}.");
            return r;
        }

        /// <summary>Gọi tuỳ chọn: thiếu hàm hoặc mã khác 0 → ghi cảnh báo, chạy tiếp.</summary>
        private bool T(string doiTuong, string ham, params (string, object?)[] ts)
        {
            try
            {
                var r = G(doiTuong, ham, ts);
                if (r.Ma == 0) return true;
                CanhBaoMot($"{r.Ham}({MoTa(ts)}) trả về {r.Ma}");
            }
            catch (EtabsException ex) { CanhBaoMot(ex.Message); }
            return false;
        }

        private readonly Dictionary<string, int> _demCanhBao = new();
        private void CanhBaoMot(string s)
        {
            // gom cảnh báo cùng hàm để nhật ký không quá dài
            string k = s.Split('(')[0];
            _demCanhBao[k] = _demCanhBao.TryGetValue(k, out var n) ? n + 1 : 1;
            if (_demCanhBao[k] <= 3) CanhBao.Add(s);
            else if (_demCanhBao[k] == 4) CanhBao.Add($"{k}: còn nhiều lỗi tương tự (chỉ ghi 3 lỗi đầu).");
        }

        private static string MoTa((string, object?)[] ts) =>
            string.Join(", ", ts.Take(4).Select(t => $"{t.Item1}={(t.Item2 is Array a ? $"[{a.Length}]" : Convert.ToString(t.Item2, CultureInfo.InvariantCulture))}"));

        // ───────────────────────── mô hình ─────────────────────────

        public void MoHinhMoi()
        {
            T("", "SetModelIsLocked", ("LockIt", false));
            B("", "InitializeNewModel", ("Units", KN_M_C));
            B("File", "NewBlank");
            B("", "SetPresentUnits", ("Units", KN_M_C));
        }

        public void DatTang(double caoDoChan, IReadOnlyList<(string Ten, double Cao)> tang)
        {
            if (tang.Count == 0) return;
            int n = tang.Count;
            var ten = tang.Select(t => t.Ten).ToArray();
            var cao = tang.Select(t => t.Cao).ToArray();
            var elev = new double[n]; double z = caoDoChan;
            for (int i = 0; i < n; i++) { z += cao[i]; elev[i] = z; }
            T("Story", "SetStories_2|SetStories", ("BaseElevation", caoDoChan), ("NumberStories", n), ("StoryNames", ten), ("StoryHeights", cao),
                ("StoryElevations", elev), ("IsMasterStory", new bool[n]), ("SimilarToStory", Enumerable.Repeat("", n).ToArray()),
                ("SpliceAbove", new bool[n]), ("SpliceHeight", new double[n]), ("color", Enumerable.Repeat(-1, n).ToArray()));
        }

        public void ThemVatLieu(VatLieuE v)
        {
            B("PropMaterial", "SetMaterial", ("Name", v.Ten), ("MatType", v.Thep ? MAT_THEP : MAT_BETONG));
            B("PropMaterial", "SetMPIsotropic", ("Name", v.Ten), ("E", v.E), ("U", v.U), ("A", v.HeSoNhiet));
            T("PropMaterial", "SetWeightAndMass", ("Name", v.Ten), ("MyOption", 1), ("Value", v.Gamma));
            if (v.Thep)
                T("PropMaterial", "SetOSteel_1|SetOSteel", ("Name", v.Ten), ("Fy", v.Fy), ("Fu", v.Fu), ("EFy", v.Fy), ("EFu", v.Fu), ("SSType", 1), ("SSHysType", 1),
                    ("StrainAtHardening", 0.02), ("StrainAtMaxStress", 0.11), ("StrainAtRupture", 0.17), ("FinalSlope", -0.1));
            else
                T("PropMaterial", "SetOConcrete_1|SetOConcrete", ("Name", v.Ten), ("Fc", v.Fc), ("IsLightweight", false), ("FcsFactor", 0.0), ("SSType", 1), ("SSHysType", 2),
                    ("StrainAtFc", 0.002), ("StrainUltimate", 0.0035), ("FinalSlope", -0.1));
        }

        public void ThemVatLieuCotThep(string ten, double fy, double fu)
        {
            if (!T("PropMaterial", "SetMaterial", ("Name", ten), ("MatType", MAT_COTTHEP))) return;
            T("PropMaterial", "SetMPIsotropic|SetMPUniaxial", ("Name", ten), ("E", 2e8), ("U", 0.3), ("A", 1.17e-5));
            T("PropMaterial", "SetORebar_1|SetORebar", ("Name", ten), ("Fy", fy), ("Fu", fu), ("EFy", fy), ("EFu", fu), ("SSType", 1), ("SSHysType", 1),
                ("StrainAtHardening", 0.01), ("StrainUltimate", 0.09), ("FinalSlope", -0.1), ("UseCaltransSSDefaults", false));
        }

        public void ThemTietDien(TietDienE t)
        {
            string n = t.Ten, vl = t.VatLieu;
            switch (t.Dang)
            {
                case DangTietDien.I:
                    B("PropFrame", "SetISection", ("Name", n), ("MatProp", vl), ("T3", t.D), ("T2", t.B), ("Tf", t.Tf), ("Tw", t.Tw), ("T2b", t.B), ("Tfb", t.Tf)); break;
                case DangTietDien.ChuNhat:
                    B("PropFrame", "SetRectangle", ("Name", n), ("MatProp", vl), ("T3", t.D), ("T2", t.B)); break;
                case DangTietDien.C:
                case DangTietDien.Z:
                    B("PropFrame", "SetChannel", ("Name", n), ("MatProp", vl), ("T3", t.D), ("T2", t.B), ("Tf", t.Tw), ("Tw", t.Tw)); break;
                case DangTietDien.Ong:
                    B("PropFrame", "SetPipe", ("Name", n), ("MatProp", vl), ("T3", t.D), ("Tw", t.Tw)); break;
                case DangTietDien.L when t.SoThanh >= 2:
                    B("PropFrame", "SetDblAngle", ("Name", n), ("MatProp", vl), ("T3", t.D), ("T2", 2 * t.B + 0.01), ("Tf", t.Tw), ("Tw", t.Tw), ("Dis", 0.01)); break;
                case DangTietDien.L:
                    B("PropFrame", "SetAngle", ("Name", n), ("MatProp", vl), ("T3", t.D), ("T2", t.B), ("Tf", t.Tw), ("Tw", t.Tw)); break;
                case DangTietDien.Tron:
                    B("PropFrame", "SetCircle", ("Name", n), ("MatProp", vl), ("T3", t.D)); break;
                default:
                    B("PropFrame", "SetCircle", ("Name", n), ("MatProp", vl), ("T3", Math.Sqrt(4 * t.A / Math.PI))); break;
            }
            // Hệ số hiệu chỉnh [A, As2, As3, J, I22, I33, Mass, Weight]: As × 1000 = bỏ biến dạng trượt như bộ giải phần mềm (Euler–Bernoulli)
            var hs = t.HeSoCanNong;
            double ktTruot = _ch.BoBienDangTruot ? 1000 : 1;
            if (_ch.BoBienDangTruot || hs != null)
                T("PropFrame", "SetModifiers", ("Name", n), ("Value", new double[] { hs?.A ?? 1, ktTruot, ktTruot, 1, hs?.I22 ?? 1, hs?.I33 ?? 1, hs?.A ?? 1, hs?.A ?? 1 }));
        }

        public void KhaiBaoCotThep(string tietDien, bool laCot, string vatLieuThep, double lopBaoVe, string coThanhDoc, string coThanhDai)
        {
            if (laCot)
                T("PropFrame", "SetRebarColumn", ("Name", tietDien), ("MatPropLong", vatLieuThep), ("MatPropConfine", vatLieuThep), ("Pattern", 1), ("ConfineType", 1),
                    ("Cover", lopBaoVe), ("NumberCBars", 4), ("NumberR3Bars", 3), ("NumberR2Bars", 3), ("RebarSize", coThanhDoc), ("TieSize", coThanhDai),
                    ("TieSpacingLongit", 0.15), ("Number2DirTieBars", 2), ("Number3DirTieBars", 2), ("ToBeDesigned", true));
            else
                T("PropFrame", "SetRebarBeam", ("Name", tietDien), ("MatPropLong", vatLieuThep), ("MatPropConfine", vatLieuThep), ("CoverTop", lopBaoVe), ("CoverBot", lopBaoVe),
                    ("TopLeftArea", 0.0), ("TopRightArea", 0.0), ("BotLeftArea", 0.0), ("BotRightArea", 0.0));
        }

        public void ThemDanhSachTuChon(string ten, IReadOnlyList<string> tietDien, string tietDienBatDau)
        {
            B("PropFrame", "SetAutoSelectSteel", ("Name", ten), ("NumberItems", tietDien.Count), ("SectName", tietDien.ToArray()), ("AutoStartSection", tietDienBatDau));
        }

        public string ThemNut(double x, double y, double z, string tenMuon)
        {
            var r = B("PointObj", "AddCartesian", ("X", x), ("Y", y), ("Z", z), ("Name", ""), ("UserName", tenMuon), ("CSys", "Global"), ("MergeOff", true));
            var ten = r.Lay<string>("Name");
            return string.IsNullOrEmpty(ten) ? tenMuon : ten;
        }

        public string ThemThanh(string nutI, string nutJ, string tietDien, string tenMuon)
        {
            var r = B("FrameObj", "AddByPoint", ("Point1", nutI), ("Point2", nutJ), ("Name", ""), ("PropName", tietDien), ("UserName", tenMuon));
            var ten = r.Lay<string>("Name");
            return string.IsNullOrEmpty(ten) ? tenMuon : ten;
        }

        public (string I, string J) NutCuaThanh(string thanh)
        {
            var r = B("FrameObj", "GetPoints", ("Name", thanh), ("Point1", ""), ("Point2", ""));
            return (r.Lay<string>("Point1"), r.Lay<string>("Point2"));
        }

        public void GanTietDien(string thanh, string tietDien) => B("FrameObj", "SetSection", ("Name", thanh), ("PropName", tietDien), ("ItemType", OBJ));
        public void GanGoi(string nut, bool[] giu) => B("PointObj", "SetRestraint", ("Name", nut), ("Value", (bool[])giu.Clone()), ("ItemType", OBJ));
        public void GanKhop(string thanh, bool[] dauI, bool[] dauJ) =>
            B("FrameObj", "SetReleases", ("Name", thanh), ("II", (bool[])dauI.Clone()), ("JJ", (bool[])dauJ.Clone()), ("StartValue", new double[6]), ("EndValue", new double[6]), ("ItemType", OBJ));
        public void GanGocXoay(string thanh, double gocDo) => B("FrameObj", "SetLocalAxes", ("Name", thanh), ("Ang", gocDo), ("ItemType", OBJ));

        private readonly HashSet<string> _truongHop = new();
        public void ThemTruongHop(string ten, string loai)
        {
            int kieu = loai switch { "Dead" => 1, "Live" => 3, "Wind" => 6, "Roof Live" => 11, _ => 8 };
            B("LoadPatterns", "Add", ("Name", ten), ("MyType", kieu), ("SelfWTMultiplier", 0.0), ("AddAnalysisCase", true));
            if (_truongHop.Count == 0)
            {
                // Bỏ pattern mặc định của mô hình trống (Dead có hệ số bản thân 1 – phần mềm đã gộp bản thân vào TT1) và case Modal.
                foreach (var md in new[] { "Dead", "Live" })
                    if (md != ten) T("LoadPatterns", "Delete", ("Name", md));
            }
            _truongHop.Add(ten);
        }

        public void GanTaiPhanBo(string thanh, string truongHop, char huong, double q1, double q2)
        {
            int dir = huong switch { 'X' => 4, 'Y' => 5, _ => 6 };
            B("FrameObj", "SetLoadDistributed", ("Name", thanh), ("LoadPat", truongHop), ("MyType", 1), ("Dir", dir), ("Dist1", 0.0), ("Dist2", 1.0),
                ("Val1", q1), ("Val2", q2), ("CSys", "Global"), ("RelDist", true), ("Replace", false), ("ItemType", OBJ));
        }

        public void GanTaiNut(string nut, string truongHop, double[] luc) =>
            B("PointObj", "SetLoadForce", ("Name", nut), ("LoadPat", truongHop), ("Value", (double[])luc.Clone()), ("Replace", false), ("CSys", "Global"), ("ItemType", OBJ));

        public void ThemToHop(string ten, bool bao, IReadOnlyList<(string Ten, bool LaToHop, double HeSo)> thanhPhan)
        {
            B("RespCombo", "Add", ("Name", ten), ("ComboType", bao ? 1 : 0));
            foreach (var (t, laTh, hs) in thanhPhan)
                B("RespCombo", "SetCaseList", ("Name", ten), ("CNameType", laTh ? 1 : 0), ("CName", t), ("SF", hs));
        }

        private bool _daTatDoanCung;
        public void Luu(string duongDan)
        {
            // ETABS mặc định tự đặt đoạn cứng đầu thanh (End Length Offset) theo tiết diện thanh giao: nội lực đầu thanh báo tại mép cột/dầm,
            // lệch với phần mềm (báo tại tim nút) 5–14 % ở góc khung (chạy thử 14/12/2026). Tắt cho mọi thanh trước lần lưu đầu.
            if (!_ch.DoanCungTuDong && !_daTatDoanCung)
            {
                _daTatDoanCung = true;
                T("FrameObj", "SetEndLengthOffset", ("Name", "All"), ("AutoOffset", false), ("Length1", 0.0), ("Length2", 0.0), ("RZ", 0.0), ("ItemType", NHOM));
            }
            B("File", "Save", ("FileName", Path.GetFullPath(duongDan)));
        }

        public void ChayPhanTich()
        {
            // Không mở khoá trước khi chạy lại: ETABS tự chạy lại và lấy tiết diện thiết kế lần trước làm tiết diện phân tích cho thanh tự chọn.
            T("Analyze", "SetRunCaseFlag", ("Name", "Modal"), ("Run", false), ("All", false));
            Canh("Phân tích ETABS", _ch.GioiHanPhanTichPhut, "Analyze", "RunAnalysis");
        }

        // ───────────────────────── kết quả ─────────────────────────

        private void ChonTruongHop(IReadOnlyList<string> th)
        {
            B("Results.Setup", "DeselectAllCasesAndCombosForOutput");
            foreach (var t in th) B("Results.Setup", "SetCaseSelectedForOutput", ("Name", t), ("Selected", true));
        }

        public IReadOnlyList<NoiLucE> LayNoiLuc(IReadOnlyList<string> truongHop)
        {
            ChonTruongHop(truongHop);
            var r = B("Results", "FrameForce", ("Name", "All"), ("ItemTypeElm", NHOM_ELM));
            int n = r.Lay<int>("NumberResults");
            var obj = r.Mang<string>("Obj"); var sta = r.Mang<double>("ObjSta"); var lc = r.Mang<string>("LoadCase");
            var p = r.Mang<double>("P"); var v2 = r.Mang<double>("V2"); var v3 = r.Mang<double>("V3");
            var t = r.Mang<double>("T"); var m2 = r.Mang<double>("M2"); var m3 = r.Mang<double>("M3");
            var ds = new List<NoiLucE>(n);
            for (int i = 0; i < n; i++) ds.Add(new NoiLucE(obj[i], sta[i], lc[i], p[i], v2[i], v3[i], t[i], m2[i], m3[i]));
            return ds;
        }

        private IReadOnlyList<ChuyenViE> LayNut(string ham, IReadOnlyList<string> truongHop, string[] ten)
        {
            ChonTruongHop(truongHop);
            var r = B("Results", ham, ("Name", "All"), ("ItemTypeElm", NHOM_ELM));
            int n = r.Lay<int>("NumberResults");
            var obj = r.Mang<string>("Obj"); var lc = r.Mang<string>("LoadCase");
            var a = ten.Select(r.Mang<double>).ToArray();
            var ds = new List<ChuyenViE>(n);
            for (int i = 0; i < n; i++) ds.Add(new ChuyenViE(obj[i], lc[i], a[0][i], a[1][i], a[2][i], a[3][i], a[4][i], a[5][i]));
            return ds;
        }

        public IReadOnlyList<ChuyenViE> LayChuyenVi(IReadOnlyList<string> truongHop) => LayNut("JointDispl", truongHop, new[] { "U1", "U2", "U3", "R1", "R2", "R3" });
        public IReadOnlyList<ChuyenViE> LayPhanLuc(IReadOnlyList<string> truongHop) => LayNut("JointReact", truongHop, new[] { "F1", "F2", "F3", "M1", "M2", "M3" });

        // ───────────────────────── thiết kế ─────────────────────────

        private string? DatTieuChuan(string doiTuong, IReadOnlyList<string> ten)
        {
            foreach (var t in ten)
                try { if (G(doiTuong, "SetCode", ("CodeName", t)).Ma == 0) return t; }
                catch (EtabsException ex) { CanhBaoMot(ex.Message); return null; }
            CanhBao.Add($"{doiTuong}.SetCode: ETABS không nhận tên nào trong [{string.Join(", ", ten)}] – dùng tiêu chuẩn đang đặt trong ETABS.");
            return null;
        }

        public string? DatTieuChuanThep(IReadOnlyList<string> ten) => DatTieuChuan("DesignSteel", ten);
        public string? DatTieuChuanBtct(IReadOnlyList<string> ten) => DatTieuChuan("DesignConcrete", ten);

        public void ChonToHopThietKe(bool thep, IReadOnlyList<string> toHop)
        {
            string d = thep ? "DesignSteel" : "DesignConcrete";
            // Tắt tổ hợp thiết kế tự sinh của ETABS (nếu bản ETABS có hàm này) để chỉ dùng tổ hợp TCVN 2737 của phần mềm.
            if (PhanChieu.CoHam(C(d), "SetComboAutoGenerate")) T(d, "SetComboAutoGenerate", ("AutoGenerate", false));
            foreach (var t in toHop) T(d, "SetComboStrength", ("Name", t), ("Selected", true));
        }

        public IReadOnlyList<KetQuaThepE> ThietKeThep()
        {
            Canh("Thiết kế thép ETABS", _ch.GioiHanThietKePhut, "DesignSteel", "StartDesign");
            var r = B("DesignSteel", "GetSummaryResults", ("Name", "All"), ("ItemType", NHOM));
            int n = r.Lay<int>("NumberItems");
            var ten = r.Mang<string>("FrameName"); var ts = r.Mang<double>("Ratio"); var vt = r.Mang<double>("Location");
            var th = r.Mang<string>("ComboName"); var loi = r.Mang<string>("ErrorSummary"); var cb = r.Mang<string>("WarningSummary");
            var ds = new List<KetQuaThepE>(n);
            for (int i = 0; i < n; i++)
            {
                string td = "";
                try { td = G("DesignSteel", "GetDesignSection", ("Name", ten[i]), ("PropName", "")).Lay<string>("PropName") ?? ""; }
                catch (EtabsException ex) { CanhBaoMot(ex.Message); }
                ds.Add(new KetQuaThepE(ten[i], ts[i], At(th, i), At(vt, i), td, At(loi, i), At(cb, i)));
            }
            return ds;
        }

        public IReadOnlyList<string> ThanhKhacTietDien()
        {
            try
            {
                var r = G("DesignSteel", "VerifySections", ("NumberItems", 0), ("MyName", Array.Empty<string>()));
                return r.Mang<string>("MyName").Take(r.Lay<int>("NumberItems")).ToList();
            }
            catch (EtabsException ex) { CanhBaoMot(ex.Message); return Array.Empty<string>(); }
        }

        public IReadOnlyList<KetQuaBtctE> ThietKeBtct()
        {
            Canh("Thiết kế BTCT ETABS", _ch.GioiHanThietKePhut, "DesignConcrete", "StartDesign");
            var ds = new List<KetQuaBtctE>();
            try
            {
                var c = G("DesignConcrete", "GetSummaryResultsColumn", ("Name", "All"), ("ItemType", NHOM));
                if (c.Ma == 0)
                {
                    int n = c.Lay<int>("NumberItems");
                    var ten = c.Mang<string>("FrameName"); var vt = c.Mang<double>("Location"); var a = c.Mang<double>("PMMArea"); var ts = c.Mang<double>("PMMRatio");
                    var th = c.Mang<string>("PMMCombo"); var av = c.Mang<double>("AVmajor"); var loi = c.Mang<string>("ErrorSummary"); var cb = c.Mang<string>("WarningSummary");
                    for (int i = 0; i < n; i++) ds.Add(new KetQuaBtctE(ten[i], true, At(vt, i), At(a, i), At(ts, i), 0, 0, At(av, i), At(th, i), At(loi, i), At(cb, i)));
                }
                else CanhBaoMot($"DesignConcrete.GetSummaryResultsColumn trả về {c.Ma}");
            }
            catch (EtabsException ex) { CanhBaoMot(ex.Message); }
            try
            {
                var b = G("DesignConcrete", "GetSummaryResultsBeam", ("Name", "All"), ("ItemType", NHOM));
                if (b.Ma == 0)
                {
                    int n = b.Lay<int>("NumberItems");
                    var ten = b.Mang<string>("FrameName"); var vt = b.Mang<double>("Location"); var tr = b.Mang<double>("TopArea"); var du = b.Mang<double>("BotArea");
                    var th = b.Mang<string>("TopCombo"); var av = b.Mang<double>("VmajorArea"); var loi = b.Mang<string>("ErrorSummary"); var cb = b.Mang<string>("WarningSummary");
                    for (int i = 0; i < n; i++) ds.Add(new KetQuaBtctE(ten[i], false, At(vt, i), 0, 0, At(tr, i), At(du, i), At(av, i), At(th, i), At(loi, i), At(cb, i)));
                }
                else CanhBaoMot($"DesignConcrete.GetSummaryResultsBeam trả về {b.Ma}");
            }
            catch (EtabsException ex) { CanhBaoMot(ex.Message); }
            return ds;
        }

        private static T At<T>(T[] a, int i) => i < a.Length ? a[i] : default!;

        public void Dong(bool luu)
        {
            if (_tuMo && _ch.DongKhiXong) { try { PhanChieu.Goi(_oapi, "ApplicationExit", ("FileSave", luu)); } catch (EtabsException ex) { CanhBao.Add(ex.Message); } }
        }

        public void Dispose() { }
    }
}
