using System;
using System.Collections.Generic;
using System.Linq;

namespace ETABSv1
{
    /// <summary>Điểm vào như thư viện thật: new Helper().CreateObjectProgID(...) → cOAPI.</summary>
    public class Helper : cHelper
    {
        internal static GiaLapEtabs DangMo;
        public cOAPI CreateObject(string fullPath) => DangMo = new GiaLapEtabs();
        public cOAPI CreateObjectProgID(string progID) => DangMo = new GiaLapEtabs();
        public cOAPI GetObject(string typeName) => DangMo;
    }

    /// <summary>Bộ giả lập ETABS: lưu mô hình nhận qua API, giải khung không gian tuyến tính (thanh Euler–Bernoulli 12 bậc tự do,
    /// trục địa phương theo quy ước ETABS, khớp bằng khử tĩnh, tải hình thang theo phương tổng thể, tích phân Gauss), trả kết quả qua
    /// các hàm Results / DesignSteel / DesignConcrete. "Thiết kế" chỉ là kiểm tra ứng suất đơn giản để thử luồng dữ liệu – KHÔNG phải ETABS.</summary>
    public sealed class GiaLapEtabs : cOAPI, cSapModel, cFile, cStory, cPropMaterial, cPropFrame, cPointObj, cFrameObj, cLoadPatterns, cRespCombo,
        cAnalyze, cAnalysisResults, cAnalysisResultsSetup, cDesignSteel, cDesignConcrete
    {
        // ───────── dữ liệu ─────────
        sealed class VatLieu { public eMatType Loai; public double E, U, Gamma, Fy = 235000, Fc = 20000; }
        sealed class TietDien { public string Ten, VatLieu, Dang; public double D, B, Tf, Tw, A, I33, I22, J, S33, S22, HsA = 1, HsI33 = 1, HsI22 = 1; }
        sealed class Nut { public string Ten; public double X, Y, Z; public bool[] Giu = new bool[6]; }
        sealed class Thanh
        {
            public string Ten; public int I, J; public string Prop, TdPhanTich, TdThietKe; public double Goc;
            public bool[] KI = new bool[6], KJ = new bool[6]; public List<TaiPb> Tai = new List<TaiPb>();
        }
        sealed class ToHop { public bool Bao; public List<(bool LaToHop, string Ten, double Sf)> Ds = new List<(bool, string, double)>(); }

        readonly Dictionary<string, VatLieu> _vl = new Dictionary<string, VatLieu>();
        readonly Dictionary<string, TietDien> _td = new Dictionary<string, TietDien>();
        readonly Dictionary<string, (List<string> Ds, string BatDau)> _auto = new Dictionary<string, (List<string>, string)>();
        readonly List<Nut> _nut = new List<Nut>();
        readonly Dictionary<string, int> _nutTen = new Dictionary<string, int>();
        readonly List<Thanh> _thanh = new List<Thanh>();
        readonly Dictionary<string, int> _thanhTen = new Dictionary<string, int>();
        readonly List<string> _pat = new List<string>();
        readonly List<(int Nut, string Pat, double[] V)> _taiNut = new List<(int, string, double[])>();
        readonly Dictionary<string, ToHop> _toHop = new Dictionary<string, ToHop>();
        readonly HashSet<string> _chonXuat = new HashSet<string>();
        readonly HashSet<string> _toHopThep = new HashSet<string>(), _toHopBt = new HashSet<string>();
        bool _khoa, _daChay, _daThietKeThep, _daThietKeBt;
        public int SoBacTuDoGiuThem { get; private set; }

        // kết quả: pattern → chuyển vị toàn bộ bậc tự do; lực đầu thanh địa phương (12)
        readonly Dictionary<string, double[]> _u = new Dictionary<string, double[]>();
        readonly Dictionary<string, double[][]> _f = new Dictionary<string, double[][]>();
        PhanTu[] _pt;

        // ───────── cOAPI ─────────
        public cSapModel SapModel => this;
        public int ApplicationStart() => 0;
        public int ApplicationExit(bool FileSave) => 0;
        public int Hide() => 0;
        public int Unhide() => 0;

        // ───────── cSapModel ─────────
        public cFile File => this;
        public cStory Story => this;
        public cPropMaterial PropMaterial => this;
        public cPropFrame PropFrame => this;
        public cPointObj PointObj => this;
        public cFrameObj FrameObj => this;
        public cLoadPatterns LoadPatterns => this;
        public cRespCombo RespCombo => this;
        public cAnalyze Analyze => this;
        public cAnalysisResults Results => this;
        public cAnalysisResultsSetup Setup => this;
        public cDesignSteel DesignSteel => this;
        public cDesignConcrete DesignConcrete => this;
        public int InitializeNewModel(eUnits Units = eUnits.kip_in_F) => Units == eUnits.kN_m_C ? 0 : 1;
        public int SetPresentUnits(eUnits Units) => Units == eUnits.kN_m_C ? 0 : 1;
        public int SetModelIsLocked(bool LockIt)
        {
            if (!LockIt && _khoa) { _daChay = false; _u.Clear(); _f.Clear(); }
            _khoa = LockIt; return 0;
        }
        public int GetVersion(ref string Version, ref double MyVersionNumber) { Version = "GiaLap-0.11 (bo gia lap NhaXuong, KHONG phai ETABS)"; MyVersionNumber = 0.11; return 0; }

        int cFile.NewBlank()
        {
            _vl.Clear(); _td.Clear(); _auto.Clear(); _nut.Clear(); _nutTen.Clear(); _thanh.Clear(); _thanhTen.Clear(); _pat.Clear(); _taiNut.Clear(); _toHop.Clear();
            _pat.Add("Dead"); _pat.Add("Live"); _daChay = false; _khoa = false;
            return 0;
        }
        int cFile.Save(string FileName) { if (string.IsNullOrEmpty(FileName)) return 1; System.IO.File.WriteAllText(FileName, $"GiaLap ETABS: {_nut.Count} nut, {_thanh.Count} thanh\n"); return 0; }

        int cStory.SetStories_2(double BaseElevation, int NumberStories, ref string[] StoryNames, ref double[] StoryHeights, ref bool[] IsMasterStory,
            ref string[] SimilarToStory, ref bool[] SpliceAbove, ref double[] SpliceHeight, ref int[] color)
            => StoryNames != null && StoryNames.Length == NumberStories && StoryHeights.All(h => h > 0) ? 0 : 1;

        // ───────── vật liệu, tiết diện ─────────
        public int SetMaterial(string Name, eMatType MatType, int Color = -1, string Notes = "", string GUID = "")
        { if (!_vl.ContainsKey(Name)) _vl[Name] = new VatLieu(); _vl[Name].Loai = MatType; return 0; }
        public int SetMPIsotropic(string Name, double E, double U, double A, double Temp = 0)
        { if (!_vl.TryGetValue(Name, out var v)) return 1; v.E = E; v.U = U; return 0; }
        public int SetWeightAndMass(string Name, int MyOption, double Value, double Temp = 0) { if (!_vl.TryGetValue(Name, out var v)) return 1; v.Gamma = Value; return 0; }
        public int SetOSteel_1(string Name, double Fy, double Fu, double EFy, double EFu, int SSType, int SSHysType, double StrainAtHardening, double StrainAtMaxStress, double StrainAtRupture, double FinalSlope, double Temp = 0)
        { if (!_vl.TryGetValue(Name, out var v)) return 1; v.Fy = Fy; return 0; }
        public int SetOConcrete_1(string Name, double Fc, bool IsLightweight, double FcsFactor, int SSType, int SSHysType, double StrainAtFc, double StrainUltimate, double FinalSlope, double FrictionAngle = 0, double DilatationalAngle = 0, double Temp = 0)
        { if (!_vl.TryGetValue(Name, out var v)) return 1; v.Fc = Fc; return 0; }
        public int SetORebar_1(string Name, double Fy, double Fu, double EFy, double EFu, int SSType, int SSHysType, double StrainAtHardening, double StrainUltimate, double FinalSlope, bool UseCaltransSSDefaults, double Temp = 0)
        { if (!_vl.TryGetValue(Name, out var v)) return 1; v.Fy = Fy; return 0; }

        int TaoTd(string ten, string vl, string dang, double d, double b, double tf, double tw, double a, double i33, double i22, double j, double c3, double c2)
        {
            if (!_vl.ContainsKey(vl) || d <= 0) return 1;
            _td[ten] = new TietDien { Ten = ten, VatLieu = vl, Dang = dang, D = d, B = b, Tf = tf, Tw = tw, A = a, I33 = i33, I22 = i22, J = j, S33 = i33 / c3, S22 = i22 / c2 };
            return 0;
        }
        public int SetISection(string Name, string MatProp, double T3, double T2, double Tf, double Tw, double T2b, double Tfb, int Color = -1, string Notes = "", string GUID = "")
        {
            double hw = T3 - 2 * Tf;
            return TaoTd(Name, MatProp, "I", T3, T2, Tf, Tw, 2 * T2 * Tf + hw * Tw, (T2 * T3 * T3 * T3 - (T2 - Tw) * hw * hw * hw) / 12,
                2 * Tf * T2 * T2 * T2 / 12 + hw * Tw * Tw * Tw / 12, (2 * T2 * Tf * Tf * Tf + (T3 - Tf) * Tw * Tw * Tw) / 3, T3 / 2, T2 / 2);
        }
        public int SetChannel(string Name, string MatProp, double T3, double T2, double Tf, double Tw, int Color = -1, string Notes = "", string GUID = "")
        {
            double hw = T3 - 2 * Tf, a = 2 * T2 * Tf + hw * Tw;
            double xc = (2 * T2 * Tf * T2 / 2 + hw * Tw * Tw / 2) / a;
            double i22 = 2 * (Tf * T2 * T2 * T2 / 12 + T2 * Tf * Math.Pow(T2 / 2 - xc, 2)) + hw * Tw * Tw * Tw / 12 + hw * Tw * Math.Pow(Tw / 2 - xc, 2);
            return TaoTd(Name, MatProp, "C", T3, T2, Tf, Tw, a, (T2 * T3 * T3 * T3 - (T2 - Tw) * hw * hw * hw) / 12, i22, (2 * T2 * Tf * Tf * Tf + hw * Tw * Tw * Tw) / 3, T3 / 2, Math.Max(xc, T2 - xc));
        }
        public int SetAngle(string Name, string MatProp, double T3, double T2, double Tf, double Tw, int Color = -1, string Notes = "", string GUID = "")
        {
            double a = T2 * Tf + (T3 - Tf) * Tw, i = T3 * T3 * T3 * Tw / 3 * 0.25;
            return TaoTd(Name, MatProp, "L", T3, T2, Tf, Tw, a, i, i, (T2 * Tf * Tf * Tf + T3 * Tw * Tw * Tw) / 3, T3 * 0.7, T2 * 0.7);
        }
        public int SetDblAngle(string Name, string MatProp, double T3, double T2, double Tf, double Tw, double Dis, int Color = -1, string Notes = "", string GUID = "")
        {
            double b1 = (T2 - Dis) / 2, a1 = b1 * Tf + (T3 - Tf) * Tw, i = 2 * T3 * T3 * T3 * Tw / 3 * 0.25;
            return TaoTd(Name, MatProp, "2L", T3, T2, Tf, Tw, 2 * a1, i, i * 2, 2 * (b1 * Tf * Tf * Tf + T3 * Tw * Tw * Tw) / 3, T3 * 0.7, T2 / 2);
        }
        public int SetPipe(string Name, string MatProp, double T3, double TW, int Color = -1, string Notes = "", string GUID = "")
        {
            double r0 = T3 / 2, r1 = r0 - TW, i = Math.PI / 4 * (Math.Pow(r0, 4) - Math.Pow(r1, 4));
            return TaoTd(Name, MatProp, "Pipe", T3, T3, TW, TW, Math.PI * (r0 * r0 - r1 * r1), i, i, 2 * i, r0, r0);
        }
        public int SetCircle(string Name, string MatProp, double T3, int Color = -1, string Notes = "", string GUID = "")
        {
            double r = T3 / 2, i = Math.PI * Math.Pow(r, 4) / 4;
            return TaoTd(Name, MatProp, "Circle", T3, T3, 0, 0, Math.PI * r * r, i, i, 2 * i, r, r);
        }
        public int SetRectangle(string Name, string MatProp, double T3, double T2, int Color = -1, string Notes = "", string GUID = "")
        {
            double a = Math.Max(T3, T2), b = Math.Min(T3, T2);
            double j = a * b * b * b * (1.0 / 3 - 0.21 * b / a * (1 - Math.Pow(b / a, 4) / 12));
            return TaoTd(Name, MatProp, "Rect", T3, T2, 0, 0, T3 * T2, T2 * T3 * T3 * T3 / 12, T3 * T2 * T2 * T2 / 12, j, T3 / 2, T2 / 2);
        }
        public int SetAutoSelectSteel(string Name, int NumberItems, ref string[] SectName, string AutoStartSection = "Median", string Notes = "", string GUID = "")
        {
            if (SectName == null || SectName.Length < NumberItems || SectName.Take(NumberItems).Any(s => !_td.ContainsKey(s))) return 1;
            var ds = SectName.Take(NumberItems).OrderBy(s => _td[s].A).ToList();
            string bd = AutoStartSection == "Median" || !_td.ContainsKey(AutoStartSection) ? ds[ds.Count / 2] : AutoStartSection;
            _auto[Name] = (ds, bd);
            return 0;
        }
        public int SetRebarColumn(string Name, string MatPropLong, string MatPropConfine, int Pattern, int ConfineType, double Cover, int NumberCBars, int NumberR3Bars, int NumberR2Bars,
            string RebarSize, string TieSize, double TieSpacingLongit, int Number2DirTieBars, int Number3DirTieBars, bool ToBeDesigned)
        { if (!_td.TryGetValue(Name, out var t) || !_vl.ContainsKey(MatPropLong)) return 1; t.Dang = "RectCot"; return 0; }
        public int SetModifiers(string Name, ref double[] Value)
        {
            if (Value == null || Value.Length != 8 || !_td.TryGetValue(Name, out var td)) return 1;
            td.HsA = Value[0]; td.HsI22 = Value[4]; td.HsI33 = Value[5];
            return 0;
        }
        public int SetRebarBeam(string Name, string MatPropLong, string MatPropConfine, double CoverTop, double CoverBot, double TopLeftArea, double TopRightArea, double BotLeftArea, double BotRightArea)
        { if (!_td.TryGetValue(Name, out var t) || !_vl.ContainsKey(MatPropLong)) return 1; t.Dang = "RectDam"; return 0; }

        // ───────── đối tượng ─────────
        public int AddCartesian(double X, double Y, double Z, ref string Name, string UserName = "", string CSys = "Global", bool MergeOff = false, int MergeNumber = 0)
        {
            if (CSys != "Global") return 1;
            string ten = string.IsNullOrEmpty(UserName) || _nutTen.ContainsKey(UserName) ? (_nut.Count + 1).ToString() : UserName;
            _nutTen[ten] = _nut.Count; _nut.Add(new Nut { Ten = ten, X = X, Y = Y, Z = Z }); Name = ten; return 0;
        }
        public int SetRestraint(string Name, ref bool[] Value, eItemType ItemType = eItemType.Objects)
        { if (!_nutTen.TryGetValue(Name, out var i) || Value == null || Value.Length != 6) return 1; _nut[i].Giu = (bool[])Value.Clone(); return 0; }
        public int SetLoadForce(string Name, string LoadPat, ref double[] Value, bool Replace = false, string CSys = "Global", eItemType ItemType = eItemType.Objects)
        {
            if (!_nutTen.TryGetValue(Name, out var i) || !_pat.Contains(LoadPat) || Value == null || Value.Length != 6) return 1;
            if (Replace) _taiNut.RemoveAll(t => t.Nut == i && t.Pat == LoadPat);
            _taiNut.Add((i, LoadPat, (double[])Value.Clone())); return 0;
        }
        public int AddByPoint(string Point1, string Point2, ref string Name, string PropName = "Default", string UserName = "")
        {
            if (!_nutTen.TryGetValue(Point1, out var i) || !_nutTen.TryGetValue(Point2, out var j) || i == j) return 1;
            if (!_td.ContainsKey(PropName) && !_auto.ContainsKey(PropName)) return 1;
            // như ETABS 22 (chạy thử 14/12/2026): không nhận thanh thứ hai chung cả hai nút với thanh đã có
            if (_thanh.Exists(x => (x.I == i && x.J == j) || (x.I == j && x.J == i))) return 1;
            var a = _nut[i]; var b = _nut[j];
            // như ETABS: cột (thanh đứng) luôn vẽ từ dưới lên – đầu I ở dưới
            if (Math.Abs(a.X - b.X) < 1e-9 && Math.Abs(a.Y - b.Y) < 1e-9 && a.Z > b.Z) (i, j) = (j, i);
            string ten = string.IsNullOrEmpty(UserName) || _thanhTen.ContainsKey(UserName) ? (_thanh.Count + 1).ToString() : UserName;
            _thanhTen[ten] = _thanh.Count;
            var t = new Thanh { Ten = ten, I = i, J = j };
            DatTd(t, PropName);
            _thanh.Add(t); Name = ten; return 0;
        }
        void DatTd(Thanh t, string prop)
        {
            t.Prop = prop;
            t.TdPhanTich = _auto.TryGetValue(prop, out var au) ? au.BatDau : prop;
            t.TdThietKe = t.TdPhanTich;
        }
        public int GetPoints(string Name, ref string Point1, ref string Point2)
        { if (!_thanhTen.TryGetValue(Name, out var k)) return 1; Point1 = _nut[_thanh[k].I].Ten; Point2 = _nut[_thanh[k].J].Ten; return 0; }
        public int SetSection(string Name, string PropName, eItemType ItemType = eItemType.Objects, double SVarRelStartLoc = 0, double SVarTotalLength = 0)
        {
            if (!_thanhTen.TryGetValue(Name, out var k) || (!_td.ContainsKey(PropName) && !_auto.ContainsKey(PropName)) || _khoa) return 1;
            DatTd(_thanh[k], PropName); return 0;
        }
        // Bộ giải giả lập lấy nội lực tại tim nút (không có đoạn cứng) – chỉ nhận lệnh.
        public int SetEndLengthOffset(string Name, bool AutoOffset, double Length1, double Length2, double RZ, eItemType ItemType = eItemType.Objects) => 0;
        public int SetReleases(string Name, ref bool[] II, ref bool[] JJ, ref double[] StartValue, ref double[] EndValue, eItemType ItemType = eItemType.Objects)
        {
            if (!_thanhTen.TryGetValue(Name, out var k) || II?.Length != 6 || JJ?.Length != 6) return 1;
            for (int d = 0; d < 6; d++) if (II[d] && JJ[d] && d < 4) return 1; // không ổn định (như ETABS)
            _thanh[k].KI = (bool[])II.Clone(); _thanh[k].KJ = (bool[])JJ.Clone(); return 0;
        }
        public int SetLocalAxes(string Name, double Ang, eItemType ItemType = eItemType.Objects)
        { if (!_thanhTen.TryGetValue(Name, out var k)) return 1; _thanh[k].Goc = Ang; return 0; }
        public int SetLoadDistributed(string Name, string LoadPat, int MyType, int Dir, double Dist1, double Dist2, double Val1, double Val2, string CSys = "Global",
            bool RelDist = true, bool Replace = true, eItemType ItemType = eItemType.Objects)
        {
            if (!_thanhTen.TryGetValue(Name, out var k) || !_pat.Contains(LoadPat) || MyType != 1 || CSys != "Global" || Dir < 4 || Dir > 6 && Dir != 10) return 1;
            var t = _thanh[k];
            if (Replace) t.Tai.RemoveAll(x => x.Pat == LoadPat);
            t.Tai.Add(new TaiPb { Pat = LoadPat, Dir = Dir, D1 = Dist1, D2 = Dist2, V1 = Val1, V2 = Val2, Rel = RelDist }); return 0;
        }

        // ───────── tải, tổ hợp ─────────
        public int Add(string Name, eLoadPatternType MyType, double SelfWTMultiplier = 0, bool AddAnalysisCase = true)
        { if (_pat.Contains(Name) || SelfWTMultiplier != 0) return 1; _pat.Add(Name); return 0; }
        public int Delete(string Name) => _pat.Remove(Name) ? 0 : 1;
        public int Add(string Name, int ComboType)
        { if (_toHop.ContainsKey(Name) || _pat.Contains(Name)) return 1; _toHop[Name] = new ToHop { Bao = ComboType == 1 }; return 0; }
        public int SetCaseList(string Name, ref eCNameType CNameType, string CName, double SF)
        {
            if (!_toHop.TryGetValue(Name, out var c)) return 1;
            bool laTh = CNameType == eCNameType.LoadCombo;
            if (laTh ? !_toHop.ContainsKey(CName) : !_pat.Contains(CName)) return 1;
            c.Ds.Add((laTh, CName, SF)); return 0;
        }

        // ───────── phân tích ─────────
        public int SetRunCaseFlag(string Name, bool Run, bool All = false) => 0;

        public int RunAnalysis()
        {
            // như ETABS: thanh tự chọn lấy tiết diện thiết kế lần trước làm tiết diện phân tích
            foreach (var t in _thanh) if (_auto.ContainsKey(t.Prop)) t.TdPhanTich = t.TdThietKe;
            _pt = _thanh.Select(TaoPhanTu).ToArray();
            int n = _nut.Count * 6;
            var so = new int[n];
            int nf = 0;
            for (int i = 0; i < _nut.Count; i++) for (int d = 0; d < 6; d++) so[i * 6 + d] = _nut[i].Giu[d] ? -1 : nf++;
            var dau = Enumerable.Range(0, nf).ToArray();
            foreach (var p in _pt)
            {
                var ds = p.Dof(so).Where(x => x >= 0).ToList();
                if (ds.Count == 0) continue;
                int mn = ds.Min();
                foreach (var x in ds) if (mn < dau[x]) dau[x] = mn;
            }
            var cot = new double[nf][];
            for (int j = 0; j < nf; j++) cot[j] = new double[j - dau[j] + 1];
            foreach (var p in _pt)
            {
                var ds = p.Dof(so);
                for (int a = 0; a < 12; a++)
                {
                    int r = ds[a]; if (r < 0) continue;
                    for (int b = 0; b < 12; b++)
                    {
                        int c = ds[b]; if (c < 0 || r > c) continue;
                        cot[c][r - dau[c]] += p.Kg[a, b];
                    }
                }
            }
            var goc = new double[nf];
            for (int j = 0; j < nf; j++) goc[j] = cot[j][j - dau[j]];
            // LDLᵀ dạng cột (skyline)
            SoBacTuDoGiuThem = 0;
            for (int j = 0; j < nf; j++)
            {
                var cj = cot[j]; int fj = dau[j];
                for (int i = fj; i < j; i++)
                {
                    var ci = cot[i]; int fi = dau[i];
                    int k0 = Math.Max(fi, fj);
                    double s = 0;
                    for (int k = k0; k < i; k++) s += ci[k - fi] * cj[k - fj];
                    cj[i - fj] -= s;
                }
                double dj = cj[j - fj];
                for (int i = fj; i < j; i++)
                {
                    double g = cj[i - fj];
                    double l = g / cot[i][i - dau[i]];
                    dj -= l * g;
                    cj[i - fj] = l;
                }
                if (!(dj > 1e-9 * Math.Abs(goc[j])) || Math.Abs(goc[j]) < 1e-14) { dj = Math.Max(Math.Abs(goc[j]), 1.0) * 1e10; SoBacTuDoGiuThem++; }
                cj[j - fj] = dj;
            }
            _u.Clear(); _f.Clear();
            foreach (var pat in _pat)
            {
                var F = new double[n];
                foreach (var (nut, pp, v) in _taiNut) if (pp == pat) for (int d = 0; d < 6; d++) F[nut * 6 + d] += v[d];
                var pe = new double[_pt.Length][];
                for (int e = 0; e < _pt.Length; e++)
                {
                    pe[e] = _pt[e].TaiQuyDoi(_thanh[e].Tai.Where(x => x.Pat == pat).ToList());
                    var pg = _pt[e].RaTongThe(pe[e]);
                    var ds = _pt[e].Dof(Enumerable.Range(0, n).ToArray());
                    for (int a = 0; a < 12; a++) F[ds[a]] += pg[a];
                }
                var x = new double[nf];
                for (int i = 0; i < n; i++) if (so[i] >= 0) x[so[i]] = F[i];
                for (int j = 0; j < nf; j++) { double s = 0; int fj = dau[j]; var cj = cot[j]; for (int i = fj; i < j; i++) s += cj[i - fj] * x[i]; x[j] -= s; }
                for (int j = 0; j < nf; j++) x[j] /= cot[j][j - dau[j]];
                for (int j = nf - 1; j >= 0; j--) { int fj = dau[j]; var cj = cot[j]; double xj = x[j]; for (int i = fj; i < j; i++) x[i] -= cj[i - fj] * xj; }
                var u = new double[n];
                for (int i = 0; i < n; i++) u[i] = so[i] >= 0 ? x[so[i]] : 0;
                _u[pat] = u;
                _f[pat] = _pt.Select((p, e) => p.LucDau(u, pe[e])).ToArray();
            }
            _daChay = true; _khoa = true;
            return 0;
        }

        PhanTu TaoPhanTu(Thanh t)
        {
            var td = _td[t.TdPhanTich]; var vl = _vl[td.VatLieu];
            var a = _nut[t.I]; var b = _nut[t.J];
            return new PhanTu(t.I, t.J, b.X - a.X, b.Y - a.Y, b.Z - a.Z, t.Goc, vl.E, vl.E / (2 * (1 + vl.U)), td.A * td.HsA, td.I33 * td.HsI33, td.I22 * td.HsI22, td.J, t.KI, t.KJ);
        }

        // ───────── kết quả ─────────
        public int DeselectAllCasesAndCombosForOutput() { _chonXuat.Clear(); return 0; }
        public int SetCaseSelectedForOutput(string Name, bool Selected = true)
        { if (!_pat.Contains(Name)) return 1; if (Selected) _chonXuat.Add(Name); else _chonXuat.Remove(Name); return 0; }
        public int SetComboSelectedForOutput(string Name, bool Selected = true) => _toHop.ContainsKey(Name) ? 0 : 1;

        public int FrameForce(string Name, eItemTypeElm ItemTypeElm, ref int NumberResults, ref string[] Obj, ref double[] ObjSta, ref string[] Elm, ref double[] ElmSta,
            ref string[] LoadCase, ref string[] StepType, ref double[] StepNum, ref double[] P, ref double[] V2, ref double[] V3, ref double[] T, ref double[] M2, ref double[] M3)
        {
            if (!_daChay) return 1;
            var ds = new List<(string, double, string, double[])>();
            var chon = ItemTypeElm == eItemTypeElm.GroupElm && Name == "All" ? Enumerable.Range(0, _thanh.Count) : _thanhTen.TryGetValue(Name, out var k) ? new[] { k } : Enumerable.Empty<int>();
            foreach (var e in chon)
                foreach (var pat in _pat.Where(_chonXuat.Contains))
                {
                    var tai = _thanh[e].Tai.Where(x => x.Pat == pat).ToList();
                    double L = _pt[e].L;
                    foreach (var x in new[] { 0, L / 2, L }) ds.Add((_thanh[e].Ten, x, pat, _pt[e].NoiLuc(_f[pat][e], tai, x)));
                }
            NumberResults = ds.Count;
            Obj = ds.Select(d => d.Item1).ToArray(); Elm = Obj.ToArray(); ObjSta = ds.Select(d => d.Item2).ToArray(); ElmSta = ObjSta.ToArray();
            LoadCase = ds.Select(d => d.Item3).ToArray(); StepType = ds.Select(_ => "").ToArray(); StepNum = new double[ds.Count];
            P = ds.Select(d => d.Item4[0]).ToArray(); V2 = ds.Select(d => d.Item4[1]).ToArray(); V3 = ds.Select(d => d.Item4[2]).ToArray();
            T = ds.Select(d => d.Item4[3]).ToArray(); M2 = ds.Select(d => d.Item4[4]).ToArray(); M3 = ds.Select(d => d.Item4[5]).ToArray();
            return 0;
        }

        int Nut6(string Name, eItemTypeElm it, bool phanLuc, ref int NumberResults, ref string[] Obj, ref string[] Elm, ref string[] LoadCase, ref string[] StepType,
            ref double[] StepNum, out double[][] v)
        {
            v = null;
            if (!_daChay) return 1;
            var ds = new List<(string, string, double[])>();
            var chon = it == eItemTypeElm.GroupElm && Name == "All" ? Enumerable.Range(0, _nut.Count) : _nutTen.TryGetValue(Name, out var k) ? new[] { k } : Enumerable.Empty<int>();
            foreach (var i in chon)
            {
                if (phanLuc && !_nut[i].Giu.Any(g => g)) continue;
                foreach (var pat in _pat.Where(_chonXuat.Contains))
                    ds.Add((_nut[i].Ten, pat, phanLuc ? PhanLuc(i, pat) : Enumerable.Range(0, 6).Select(d => _u[pat][i * 6 + d]).ToArray()));
            }
            NumberResults = ds.Count;
            Obj = ds.Select(d => d.Item1).ToArray(); Elm = Obj.ToArray(); LoadCase = ds.Select(d => d.Item2).ToArray();
            StepType = ds.Select(_ => "").ToArray(); StepNum = new double[ds.Count];
            v = Enumerable.Range(0, 6).Select(d => ds.Select(x => x.Item3[d]).ToArray()).ToArray();
            return 0;
        }

        double[] PhanLuc(int nut, string pat)
        {
            var r = new double[6];
            for (int e = 0; e < _pt.Length; e++)
            {
                var p = _pt[e];
                if (p.I != nut && p.J != nut) continue;
                var fg = p.RaTongThe(_f[pat][e]);
                int o = p.I == nut ? 0 : 6;
                for (int d = 0; d < 6; d++) r[d] += fg[o + d];
            }
            foreach (var (n, pp, v) in _taiNut) if (n == nut && pp == pat) for (int d = 0; d < 6; d++) r[d] -= v[d];
            for (int d = 0; d < 6; d++) if (!_nut[nut].Giu[d]) r[d] = 0;
            return r;
        }

        public int JointDispl(string Name, eItemTypeElm ItemTypeElm, ref int NumberResults, ref string[] Obj, ref string[] Elm, ref string[] LoadCase, ref string[] StepType,
            ref double[] StepNum, ref double[] U1, ref double[] U2, ref double[] U3, ref double[] R1, ref double[] R2, ref double[] R3)
        {
            int r = Nut6(Name, ItemTypeElm, false, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, out var v);
            if (r == 0) { U1 = v[0]; U2 = v[1]; U3 = v[2]; R1 = v[3]; R2 = v[4]; R3 = v[5]; }
            return r;
        }

        public int JointReact(string Name, eItemTypeElm ItemTypeElm, ref int NumberResults, ref string[] Obj, ref string[] Elm, ref string[] LoadCase, ref string[] StepType,
            ref double[] StepNum, ref double[] F1, ref double[] F2, ref double[] F3, ref double[] M1, ref double[] M2, ref double[] M3)
        {
            int r = Nut6(Name, ItemTypeElm, true, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, out var v);
            if (r == 0) { F1 = v[0]; F2 = v[1]; F3 = v[2]; M1 = v[3]; M2 = v[4]; M3 = v[5]; }
            return r;
        }

        // ───────── thiết kế (giả lập đơn giản) ─────────
        string _maThep = "", _maBt = "";
        static readonly string[] MaThepNhan = { "AISC 360-16", "AISC 360-22", "Eurocode 3-2005" };
        static readonly string[] MaBtNhan = { "ACI 318-19", "Eurocode 2-2004", "TCVN 5574:2012" };
        int cDesignSteel.SetCode(string CodeName) { if (!MaThepNhan.Contains(CodeName)) return 1; _maThep = CodeName; return 0; }
        int cDesignConcrete.SetCode(string CodeName) { if (!MaBtNhan.Contains(CodeName)) return 1; _maBt = CodeName; return 0; }
        int cDesignSteel.SetComboStrength(string Name, bool Selected) { if (!_toHop.ContainsKey(Name)) return 1; if (Selected) _toHopThep.Add(Name); else _toHopThep.Remove(Name); return 0; }
        int cDesignConcrete.SetComboStrength(string Name, bool Selected) { if (!_toHop.ContainsKey(Name)) return 1; if (Selected) _toHopBt.Add(Name); else _toHopBt.Remove(Name); return 0; }

        Dictionary<string, double> HeSoPhang(string toHop)
        {
            var kq = new Dictionary<string, double>();
            void Cong(string th, double k)
            {
                foreach (var (laTh, ten, sf) in _toHop[th].Ds)
                    if (laTh) Cong(ten, k * sf); else kq[ten] = (kq.TryGetValue(ten, out var v) ? v : 0) + k * sf;
            }
            Cong(toHop, 1); return kq;
        }

        /// <summary>Nội lực tổ hợp tại 3 trạm: (tổ hợp, trạm, [P V2 V3 T M2 M3]). Nội lực từng trường hợp tính một lần mỗi thanh;
        /// giả lập chỉ xét tối đa 1500 tổ hợp đầu (đủ để thử luồng; ETABS thật xét mọi tổ hợp đã chọn).</summary>
        IEnumerable<(string ToHop, double X, double[] F)> NoiLucToHop(int e, IEnumerable<string> toHop)
        {
            double L = _pt[e].L;
            var xs = new[] { 0, L / 2, L };
            var pats = _f.Keys.ToList();
            var tram = new Dictionary<string, double[][]>();
            foreach (var pat in pats)
            {
                var tai = _thanh[e].Tai.Where(q => q.Pat == pat).ToList();
                tram[pat] = xs.Select(x => _pt[e].NoiLuc(_f[pat][e], tai, x)).ToArray();
            }
            foreach (var th in toHop.Take(1500))
            {
                if (!_hsPhang.TryGetValue(th, out var hs)) _hsPhang[th] = hs = HeSoPhang(th);
                for (int k = 0; k < 3; k++)
                {
                    var f = new double[6];
                    foreach (var kv in hs)
                    {
                        if (!tram.TryGetValue(kv.Key, out var r)) continue;
                        for (int d = 0; d < 6; d++) f[d] += kv.Value * r[k][d];
                    }
                    yield return (th, xs[k], f);
                }
            }
        }
        readonly Dictionary<string, Dictionary<string, double>> _hsPhang = new Dictionary<string, Dictionary<string, double>>();

        double TiSoThep(TietDien td, double fy, double[] f) =>
            Math.Abs(f[0]) / (td.A * fy) + Math.Abs(f[5]) / (td.S33 * fy) + Math.Abs(f[4]) / (td.S22 * fy);

        readonly Dictionary<int, (double TiSo, string ToHop, double X)> _kqThep = new Dictionary<int, (double, string, double)>();
        int cDesignSteel.StartDesign()
        {
            if (!_daChay) return 1;
            var th = _toHopThep.Count > 0 ? _toHopThep.ToList() : _toHop.Where(c => !c.Value.Bao).Select(c => c.Key).ToList();
            _kqThep.Clear();
            for (int e = 0; e < _thanh.Count; e++)
            {
                var t = _thanh[e]; var td = _td[t.TdPhanTich]; var vl = _vl[td.VatLieu];
                if (vl.Loai != eMatType.Steel) continue;
                var nl = NoiLucToHop(e, th).ToList();
                (double, string, double) Kt(TietDien s)
                {
                    var m = nl.Select(x => (TiSoThep(s, _vl[s.VatLieu].Fy, x.F), x.ToHop, x.X)).DefaultIfEmpty((0, "", 0)).OrderByDescending(x => x.Item1).First();
                    return m;
                }
                if (_auto.TryGetValue(t.Prop, out var au))
                {
                    string chon = au.Ds.FirstOrDefault(s => Kt(_td[s]).Item1 <= 1.0) ?? au.Ds.Last();
                    t.TdThietKe = chon;
                    _kqThep[e] = Kt(_td[chon]);
                }
                else { t.TdThietKe = t.TdPhanTich; _kqThep[e] = Kt(td); }
            }
            _daThietKeThep = true; return 0;
        }

        public int GetSummaryResults(string Name, ref int NumberItems, ref string[] FrameName, ref double[] Ratio, ref int[] RatioType, ref double[] Location,
            ref string[] ComboName, ref string[] ErrorSummary, ref string[] WarningSummary, eItemType ItemType = eItemType.Objects)
        {
            if (!_daThietKeThep) return 1;
            var ds = _kqThep.Where(kv => ItemType == eItemType.Group && Name == "All" || _thanh[kv.Key].Ten == Name).OrderBy(kv => kv.Key).ToList();
            NumberItems = ds.Count;
            FrameName = ds.Select(kv => _thanh[kv.Key].Ten).ToArray(); Ratio = ds.Select(kv => kv.Value.TiSo).ToArray(); RatioType = ds.Select(_ => 1).ToArray();
            Location = ds.Select(kv => kv.Value.X).ToArray(); ComboName = ds.Select(kv => kv.Value.ToHop).ToArray();
            ErrorSummary = ds.Select(_ => "").ToArray(); WarningSummary = ds.Select(kv => kv.Value.TiSo > 1 ? "O/S" : "").ToArray();
            return 0;
        }

        public int GetDesignSection(string Name, ref string PropName)
        { if (!_thanhTen.TryGetValue(Name, out var k)) return 1; PropName = _thanh[k].TdThietKe; return 0; }

        public int VerifySections(ref int NumberItems, ref string[] MyName)
        {
            var ds = _thanh.Where(t => t.TdThietKe != t.TdPhanTich).Select(t => t.Ten).ToArray();
            NumberItems = ds.Length; MyName = ds; return 0;
        }

        readonly Dictionary<int, (bool Cot, double X, double As, double TiSo, double Tren, double Duoi, double Dai, string ToHop)> _kqBt = new Dictionary<int, (bool, double, double, double, double, double, double, string)>();
        int cDesignConcrete.StartDesign()
        {
            if (!_daChay) return 1;
            var th = _toHopBt.Count > 0 ? _toHopBt.ToList() : _toHop.Where(c => !c.Value.Bao).Select(c => c.Key).ToList();
            _kqBt.Clear();
            double fy = _vl.Values.Where(v => v.Loai == eMatType.Rebar).Select(v => v.Fy).DefaultIfEmpty(400000).First();
            for (int e = 0; e < _thanh.Count; e++)
            {
                var t = _thanh[e]; var td = _td[t.TdPhanTich]; var vl = _vl[td.VatLieu];
                if (vl.Loai != eMatType.Concrete) continue;
                bool cot = td.Dang != "RectDam";
                var nl = NoiLucToHop(e, th).ToList();
                double ag = td.A, h = td.D, d = 0.9 * h;
                if (cot)
                {
                    var m = nl.Select(x => (As: Math.Max(0.008 * ag, 2 * Math.Abs(x.F[5]) / (0.8 * h * fy) + Math.Max(0, -x.F[0] - 0.6 * vl.Fc * ag) / fy), x.ToHop, x.X))
                        .OrderByDescending(x => x.As).First();
                    _kqBt[e] = (true, m.X, m.As, m.As / (0.04 * ag), 0, 0, nl.Max(x => Math.Abs(x.F[1])) / (0.8 * fy * d), m.ToHop);
                }
                else
                {
                    double tren = nl.Max(x => Math.Max(0, -x.F[5])) / (0.9 * fy * 0.9 * d), duoi = nl.Max(x => Math.Max(0, x.F[5])) / (0.9 * fy * 0.9 * d);
                    var m = nl.OrderByDescending(x => Math.Abs(x.F[5])).First();
                    _kqBt[e] = (false, m.X, 0, 0, tren, duoi, nl.Max(x => Math.Abs(x.F[1])) / (0.8 * fy * d), m.ToHop);
                }
            }
            _daThietKeBt = true; return 0;
        }

        public int GetSummaryResultsColumn(string Name, ref int NumberItems, ref string[] FrameName, ref int[] MyOption, ref double[] Location, ref string[] PMMCombo,
            ref double[] PMMArea, ref double[] PMMRatio, ref string[] VmajorCombo, ref double[] AVmajor, ref string[] VminorCombo, ref double[] AVminor,
            ref string[] ErrorSummary, ref string[] WarningSummary, eItemType ItemType = eItemType.Objects)
        {
            if (!_daThietKeBt) return 1;
            var ds = _kqBt.Where(kv => kv.Value.Cot).OrderBy(kv => kv.Key).ToList();
            NumberItems = ds.Count; FrameName = ds.Select(kv => _thanh[kv.Key].Ten).ToArray(); MyOption = ds.Select(_ => 1).ToArray();
            Location = ds.Select(kv => kv.Value.X).ToArray(); PMMCombo = ds.Select(kv => kv.Value.ToHop).ToArray(); PMMArea = ds.Select(kv => kv.Value.As).ToArray();
            PMMRatio = ds.Select(kv => kv.Value.TiSo).ToArray(); VmajorCombo = PMMCombo.ToArray(); AVmajor = ds.Select(kv => kv.Value.Dai).ToArray();
            VminorCombo = PMMCombo.ToArray(); AVminor = new double[ds.Count]; ErrorSummary = ds.Select(_ => "").ToArray(); WarningSummary = ErrorSummary.ToArray();
            return 0;
        }

        public int GetSummaryResultsBeam(string Name, ref int NumberItems, ref string[] FrameName, ref double[] Location, ref string[] TopCombo, ref double[] TopArea,
            ref string[] BotCombo, ref double[] BotArea, ref string[] VmajorCombo, ref double[] VmajorArea, ref string[] TLCombo, ref double[] TLArea,
            ref string[] TTCombo, ref double[] TTArea, ref string[] ErrorSummary, ref string[] WarningSummary, eItemType ItemType = eItemType.Objects)
        {
            if (!_daThietKeBt) return 1;
            var ds = _kqBt.Where(kv => !kv.Value.Cot).OrderBy(kv => kv.Key).ToList();
            NumberItems = ds.Count; FrameName = ds.Select(kv => _thanh[kv.Key].Ten).ToArray(); Location = ds.Select(kv => kv.Value.X).ToArray();
            TopCombo = ds.Select(kv => kv.Value.ToHop).ToArray(); TopArea = ds.Select(kv => kv.Value.Tren).ToArray(); BotCombo = TopCombo.ToArray();
            BotArea = ds.Select(kv => kv.Value.Duoi).ToArray(); VmajorCombo = TopCombo.ToArray(); VmajorArea = ds.Select(kv => kv.Value.Dai).ToArray();
            TLCombo = TopCombo.ToArray(); TLArea = new double[ds.Count]; TTCombo = TopCombo.ToArray(); TTArea = new double[ds.Count];
            ErrorSummary = ds.Select(_ => "").ToArray(); WarningSummary = ErrorSummary.ToArray();
            return 0;
        }
    }
}
