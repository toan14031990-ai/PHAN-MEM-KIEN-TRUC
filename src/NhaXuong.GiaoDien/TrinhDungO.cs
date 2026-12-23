using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.MoHinh;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.GiaoDien
{
    /// <summary>
    /// Dựng ô nhập từ cây <see cref="NutTruong"/>: mỗi đối tượng một khung nhóm (ô có thể trống có ô đánh dấu "Có khai báo"),
    /// mỗi ô đơn một dòng (nhãn – hộp nhập – đơn vị), mỗi danh sách một hộp danh sách + nút Thêm / Sao chép / Xoá + chi tiết mục chọn.
    /// Không viết tay từng ô: thêm thuộc tính vào mô hình là hộp thoại có ô mới (nhãn lấy từ nhan_truong.json).
    /// </summary>
    internal sealed partial class TrinhDungO
    {
        private readonly PhuongAnNhap _pa;
        private readonly ToolTip _tip;
        private readonly ErrorProvider _loi;
        /// <summary>Ô nhập theo đường dẫn JSON, để tô lỗi và nhảy tới ô khi nhấp đúp thông báo.</summary>
        public Dictionary<string, Control> OTheoDuongDan { get; } = new();
        /// <summary>Gọi khi cấu trúc thay đổi (thêm / xoá mục, bật / tắt khai báo) để dựng lại trang.</summary>
        public event Action? CanDungLai;

        private const int RongNhan = 230, RongO = 210;
        /// <summary>Bề rộng ô nhập trong khung ô chính (trang gọn dùng ô hẹp hơn).</summary>
        private int _rongOChinh = 380;
        private readonly HashSet<string> _noiBat = new();
        private string? _coKhaiBao;

        public TrinhDungO(PhuongAnNhap pa, ToolTip tip, ErrorProvider loi) { _pa = pa; _tip = tip; _loi = loi; }

        // ---------------- Số tầng và chiều cao từng tầng ----------------

        /// <summary>Số tầng nhà xưởng: 1 khi không khai báo nhiều tầng.</summary>
        internal static int SoTang(KhoiNha k) => k.LaNhieuTang ? k.NhieuTang!.SoTang : 1;

        /// <summary>Chiều cao các tầng 1…n (mm). Tầng trên cùng = cao độ đỉnh cột − cao độ sàn tầng đó.</summary>
        internal static List<double> CacChieuCaoTang(KhoiNha k)
        {
            int n = SoTang(k);
            var h = new List<double>();
            for (int i = 1; i < n; i++) h.Add(k.NhieuTang!.CaoTang(i));
            h.Add(k.CaoDoDinhCot - (n > 1 ? k.NhieuTang!.CaoDoSan(n) : 0));
            return h;
        }

        /// <summary>Ghi lại số tầng và chiều cao từng tầng vào mô hình: tầng 1…n−1 vào nhieuTang.chieuCaoTang, tổng vào caoDoDinhCot.</summary>
        internal static void GhiTang(KhoiNha k, IList<double> h)
        {
            int n = h.Count;
            if (n <= 1) { k.NhieuTang = null; k.CaoDoDinhCot = n == 1 ? h[0] : k.CaoDoDinhCot; return; }
            k.NhieuTang ??= new NhieuTangKhaiBao();
            k.NhieuTang.SoTang = n;
            k.NhieuTang.ChieuCaoTang = h.Take(n - 1).ToList();
            k.CaoDoDinhCot = h.Sum();
        }

        /// <summary>Đổi số tầng; tầng thêm mới lấy chiều cao của tầng liền dưới.</summary>
        internal static void DatSoTang(KhoiNha k, int n)
        {
            var h = CacChieuCaoTang(k);
            while (h.Count > n && h.Count > 1) h.RemoveAt(h.Count - 1);
            while (h.Count < n) h.Add(h[h.Count - 1] > 0 ? h[h.Count - 1] : 4500);
            GhiTang(k, h);
        }

        /// <summary>Hai nút to chọn loại cột ở đầu trang; đổi loại thì dựng lại trang vì các ô thép / bê tông khác nhau.</summary>
        private int ThemOLoaiCot(TableLayoutPanel bang, int h, Color mau)
        {
            var k = _pa.CongTrinh.KhoiNha;
            var nhan = new Label { Text = "Loại cột", AutoSize = false, Width = 250, Height = 34, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = mau };
            var hang = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
            foreach (var (loai, ten) in new[] { (LoaiKhung.Btct, "CỘT BÊ TÔNG"), (LoaiKhung.ThepTienChe, "CỘT THÉP") })
            {
                bool chon = k.LoaiKhung == loai;
                var nut = new RadioButton { Text = ten, Checked = chon, Appearance = Appearance.Button, FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleCenter,
                    Height = 34, Margin = new Padding(3), Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    ForeColor = chon ? Color.White : mau, BackColor = chon ? mau : Color.White };
                nut.Width = Math.Max(_rongOChinh / 2 - 3, TextRenderer.MeasureText(ten, nut.Font).Width + 16); // đủ chỗ cho chữ dù font hiển thị rộng hẹp khác nhau
                nut.CheckedChanged += (_, _) =>
                {
                    if (!nut.Checked || k.LoaiKhung == loai) return;
                    k.LoaiKhung = loai;
                    _pa.DanhDauDaSua();
                    CanDungLai?.Invoke();
                };
                _tip.SetToolTip(nut, loai == LoaiKhung.Btct ? "Khung cột bê tông cốt thép: cột vẽ hình chữ nhật có ký hiệu bê tông." : "Khung thép tiền chế: cột vẽ tiết diện chữ I.");
                hang.Controls.Add(nut);
            }
            bang.Controls.Add(nhan, 0, h); bang.Controls.Add(hang, 1, h);
            OTheoDuongDan["khoiNha.loaiKhung"] = hang;
            return h + 1;
        }

        private int ThemOTang(TableLayoutPanel bang, int h, Color mau)
        {
            var k = _pa.CongTrinh.KhoiNha;
            Label Nhan(string t) => new() { Text = t, AutoSize = false, Width = 250, Height = 34, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = mau };
            Label DonVi(string t) => new() { Text = t, AutoSize = true, Font = new Font("Segoe UI", 11f, FontStyle.Regular), ForeColor = mau, Margin = new Padding(3, 10, 3, 3) };

            var soTang = new NumericUpDown { Minimum = 1, Maximum = 30, Value = Math.Max(1, Math.Min(30, SoTang(k))), Width = 120, Margin = new Padding(3),
                Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = mau };
            _tip.SetToolTip(soTang, "1 = xưởng một tầng. Nhập 3 thì hiện 3 ô chiều cao tầng 1, 2, 3.");
            soTang.ValueChanged += (_, _) =>
            {
                if ((int)soTang.Value == SoTang(k)) return;
                DatSoTang(k, (int)soTang.Value);
                _pa.DanhDauDaSua();
                CanDungLai?.Invoke();
            };
            bang.Controls.Add(Nhan("Số tầng"), 0, h); bang.Controls.Add(soTang, 1, h); bang.Controls.Add(DonVi("tầng"), 2, h);
            OTheoDuongDan["khoiNha.nhieuTang.soTang"] = soTang;
            h++;

            var cao = CacChieuCaoTang(k);
            bool thep = k.LoaiKhung == LoaiKhung.ThepTienChe;
            var caoDo = new Label { AutoSize = true, Margin = new Padding(3, 6, 3, 3), Font = new Font("Segoe UI", 10.5f, FontStyle.Italic), ForeColor = Color.FromArgb(90, 90, 90) };
            _caoDo = caoDo;
            void CapNhatCaoDo() => caoDo.Text = MoTaCaoDo(k);
            CapNhatCaoDo();
            for (int i = 0; i < cao.Count; i++)
            {
                int tang = i;
                var o = new TextBox { Text = cao[i].ToString("0.###", System.Globalization.CultureInfo.InvariantCulture), Width = _rongOChinh, Margin = new Padding(3),
                    Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = mau };
                bool tren = tang == cao.Count - 1;
                _tip.SetToolTip(o, !tren ? "Từ mặt sàn tầng này đến mặt sàn tầng trên."
                    : thep ? "Từ mặt sàn (nền) tầng trên cùng đến ĐỈNH CỘT, tức chỗ thấp nhất của mái (mép mái). Nóc mái phần mềm tự tính theo độ dốc."
                    : "Từ mặt sàn (nền) tầng trên cùng đến đỉnh cột / mặt sàn mái.");
                o.TextChanged += (_, _) =>
                {
                    if (NutTruong.DocSo(o.Text, out var v) && v > 0)
                    {
                        _loi.SetError(o, "");
                        var ds = CacChieuCaoTang(k);
                        if (tang < ds.Count && ds[tang] != v) { ds[tang] = v; GhiTang(k, ds); _pa.DanhDauDaSua(); CapNhatCaoDo(); }
                    }
                    else _loi.SetError(o, "Nhập chiều cao tầng (mm), lớn hơn 0.");
                };
                string ten = cao.Count == 1 ? "Chiều cao nhà" : $"Chiều cao tầng {tang + 1}";
                var nhan = Nhan(ten);
                if (tren && thep) { nhan.Height = 46; nhan.Text = ten + "\n(tới đỉnh cột – điểm thấp mái)"; nhan.Font = new Font("Segoe UI", 11f, FontStyle.Bold); }
                bang.Controls.Add(nhan, 0, h); bang.Controls.Add(o, 1, h); bang.Controls.Add(DonVi("mm"), 2, h);
                h++;
            }
            bang.Controls.Add(caoDo, 0, h); bang.SetColumnSpan(caoDo, 3);
            return h + 1;
        }

        /// <summary>Dòng xem cao độ: đỉnh cột (= tổng chiều cao tầng) và, với khung thép, nóc mái ước tính theo độ dốc và nhịp lớn nhất.</summary>
        internal static string MoTaCaoDo(KhoiNha k, NhaXuong.Core.QuyTac.MoHinhDaDung? daDung = null)
        {
            var iv = System.Globalization.CultureInfo.InvariantCulture;
            string m(double mm) => "+" + (mm / 1000).ToString("0.000", iv);
            string t = "→ Cao độ đỉnh cột " + m(k.CaoDoDinhCot);
            // Đã dựng được mô hình: lấy đúng nóc của dạng mái đang dùng (một nóc chung hay mỗi nhịp một nóc).
            if (daDung?.KienTruc.Mai is { Noc.Count: > 0 } mai)
                return t + $"   ·   nóc mái ≈ {m(mai.Mat.Max(x => Math.Max(x.Zt0, x.Zt1)))} (dốc {mai.DoDoc.ToString("0.#", iv)} %, {(mai.Noc.Count == 1 ? "một nóc" : mai.Noc.Count + " nóc")})";
            if (k.LoaiKhung != LoaiKhung.ThepTienChe) return t;
            double nhip = k.Nhip.Count > 0 ? k.Nhip.Max()
                : k.ChieuRong is double r && r > 0 ? r / Math.Max(1, Math.Round(r / (k.NhipMongMuon ?? 24000))) : 0;
            if (nhip <= 0) return t + "   (nóc mái: nhập chiều rộng để tính)";
            return t + $"   ·   nóc mái ≈ {m(k.CaoDoDinhCot + nhip / 2 * k.DoDocMai / 100)} (dốc {k.DoDocMai.ToString("0.#", iv)} %, nhịp {(nhip / 1000).ToString("0.#", iv)} m, tự tính)";
        }

        public Control DungTrang(TrangHopThoai trang)
        {
            _pa.TruocKhiBao = null; // trang đầy đủ sửa từng mặt riêng, không chép số chung
            var luong = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(6),
            };
            var goc = _pa.Goc();
            _rongOChinh = 380;
            _noiBat.Clear();
            var oChinh = trang.NoiBat.Select(d => goc.Tim(d)).Where(n => n != null && n.LaODon).ToList();
            // Ô đánh dấu "CÓ …" cho đối tượng tuỳ chọn (vd khối văn phòng): đặt to ở đầu trang.
            _coKhaiBao = trang.CoKhaiBao;
            var cha = trang.CoKhaiBao != null ? goc.Tim(trang.CoKhaiBao) : null;
            if (cha != null && cha.CoTheTrong)
            {
                var co = new CheckBox { Text = "CÓ " + cha.Nhan.ToUpperInvariant(), Checked = !cha.DangTrong, AutoSize = true, Margin = new Padding(3, 6, 3, 6),
                    Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 70, 160) };
                co.CheckedChanged += (_, _) =>
                {
                    if (co.Checked) cha.TaoMoi(); else cha.BoTrong();
                    _pa.DanhDauDaSua();
                    CanDungLai?.Invoke();
                };
                luong.Controls.Add(co);
            }
            if (trang.NhapTang)
            {
                // Số tầng và chiều cao từng tầng do khung ô chính quản lý: không lặp lại ở danh sách bên dưới.
                _noiBat.Add("khoiNha.loaiKhung");
                _noiBat.Add("khoiNha.caoDoDinhCot");
                _noiBat.Add("khoiNha.nhieuTang.soTang");
                _noiBat.Add("khoiNha.nhieuTang.chieuCaoTang");
            }
            if (oChinh.Count > 0 || trang.NhapTang)
            {
                // Ô chính: đầu trang, gần nhau, chữ và ô to, màu xanh đậm nổi bật.
                var mau = Color.FromArgb(0, 70, 160);
                var khung = new GroupBox { Text = "", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8, 6, 8, 8),
                    Margin = new Padding(0, 4, 4, 10), Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = mau, BackColor = Color.FromArgb(232, 241, 255) };
                var bang = new TableLayoutPanel { ColumnCount = 3, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Location = new Point(8, 14), Margin = new Padding(0) };
                int h = trang.NhapTang ? ThemOLoaiCot(bang, 0, mau) : 0;
                foreach (var con in oChinh)
                {
                    var nhan = new Label { Text = con!.Nhan, AutoSize = false, Width = 250, Height = 34, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 3, 3, 3),
                        Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = mau };
                    var o = DungO(con);
                    o.Font = new Font("Segoe UI", 13f, FontStyle.Bold); o.ForeColor = mau; o.Width = _rongOChinh; o.Margin = new Padding(3, 3, 3, 3);
                    var dv = new Label { Text = con.DonVi, AutoSize = true, Font = new Font("Segoe UI", 11f, FontStyle.Regular), ForeColor = mau, Margin = new Padding(3, 10, 3, 3) };
                    string tip = (con.GoiY == "" ? "" : con.GoiY + "\n") + "Ô JSON: " + con.DuongDan;
                    _tip.SetToolTip(nhan, tip); _tip.SetToolTip(o, tip);
                    bang.Controls.Add(nhan, 0, h); bang.Controls.Add(o, 1, h); bang.Controls.Add(dv, 2, h);
                    OTheoDuongDan[con.DuongDan] = o;
                    _noiBat.Add(con.DuongDan);
                    h++;
                }
                if (trang.NhapTang) h = ThemOTang(bang, h, mau);
                khung.Controls.Add(bang);
                luong.Controls.Add(khung);
            }
            foreach (var nhom in trang.Nhom)
            {
                var nut = goc.Tim(nhom.DuongDan);
                if (nut == null) continue;
                luong.Controls.Add(DungNut(nut, nhom.ChiGom, nhom.BoQua, 0, nhom.HienSan));
            }
            return luong;
        }

        private Control DungNut(NutTruong nut, List<string>? chiGom, List<string>? boQua, int sau, bool hienSan = false)
        {
            if (nut.Kieu == KieuTruong.DanhSach) return DungDanhSach(nut, sau);
            return DungDoiTuong(nut, chiGom, boQua, sau, hienSan);
        }

        private GroupBox KhungNhom(string tieuDe, int sau) => new()
        {
            Text = tieuDe, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(6, 4, 6, 6),
            Margin = new Padding(sau == 0 ? 0 : 4, 4, 4, 6), Font = new Font("Segoe UI", 9f, sau == 0 ? FontStyle.Bold : FontStyle.Regular),
        };

        private static TableLayoutPanel Bang() => new()
        {
            ColumnCount = 3, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Font = new Font("Segoe UI", 9f, FontStyle.Regular), Margin = new Padding(0),
        };

        /// <summary>Cột dọc trong khung nhóm: ô đánh dấu khai báo, bảng ô đơn, rồi các nhóm con / danh sách (không dùng ô gộp cột
        /// của TableLayoutPanel để bố cục ổn định cả trên Windows lẫn Mono).</summary>
        private static FlowLayoutPanel Cot() => new()
        {
            FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Location = new Point(6, 20), Margin = new Padding(0), Font = new Font("Segoe UI", 9f, FontStyle.Regular),
        };

        private Control DungDoiTuong(NutTruong nut, List<string>? chiGom, List<string>? boQua, int sau, bool hienSan)
        {
            if (hienSan && nut.CoTheTrong) nut.TaoMoi();
            // Điền sẵn chiều cao, chiều dày, loại tấm của tường bao theo cấu hình để người dùng thấy số đang dùng.
            if (nut.GiaTri is ChieuCaoTuongKhaiBao) KichThuocCoBan.DienTuongBao(_pa.CongTrinh);
            var khung = KhungNhom(nut.Nhan, sau);
            var cot = Cot();
            khung.Controls.Add(cot);
            var bang = Bang();
            if (!string.IsNullOrEmpty(nut.GoiY)) _tip.SetToolTip(khung, nut.GoiY);
            int hang = 0;
            var nhomCon = new List<Control>();
            if (nut.CoTheTrong && nut.DuongDan == _coKhaiBao && nut.DangTrong) return khung; // ô "CÓ …" đã ở đầu trang
            if (nut.CoTheTrong && nut.DuongDan != _coKhaiBao && !hienSan)
            {
                var cb = new CheckBox { Text = "Có khai báo" + (nut.GoiY != "" ? $"  ({nut.GoiY})" : ""), Checked = !nut.DangTrong, AutoSize = true, Margin = new Padding(3, 3, 3, 6) };
                cb.CheckedChanged += (_, _) =>
                {
                    if (cb.Checked) nut.TaoMoi(); else nut.BoTrong();
                    _pa.DanhDauDaSua();
                    CanDungLai?.Invoke();
                };
                cot.Controls.Add(cb);
                if (nut.DangTrong) return khung;
            }
            foreach (var con in nut.Con)
            {
                if (chiGom != null && !chiGom.Contains(con.Khoa)) continue;
                if (boQua != null && boQua.Contains(con.Khoa)) continue;
                if (con.LaODon && _noiBat.Contains(con.DuongDan)) continue; // đã đặt ở khung kích thước nhà đầu trang
                if (con.LaODon)
                {
                    var nhan = new Label { Text = con.Nhan, AutoSize = false, Width = RongNhan - sau * 12, Height = 23, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 2, 3, 2) };
                    var o = DungO(con);
                    var dv = new Label { Text = con.DonVi, AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(3, 6, 3, 2) };
                    string tip = (con.GoiY == "" ? "" : con.GoiY + "\n") + "Ô JSON: " + con.DuongDan + (con.CoTheTrong ? "\nĐể trống = phần mềm tự chọn theo cấu hình." : "");
                    _tip.SetToolTip(nhan, tip); _tip.SetToolTip(o, tip);
                    bang.Controls.Add(nhan, 0, hang); bang.Controls.Add(o, 1, hang); bang.Controls.Add(dv, 2, hang);
                    OTheoDuongDan[con.DuongDan] = o;
                    hang++;
                }
                else if (con.Kieu is KieuTruong.DoiTuong or KieuTruong.DanhSach)
                {
                    var c = DungNut(con, null, null, sau + 1);
                    nhomCon.Add(c);
                    OTheoDuongDan[con.DuongDan] = c;
                }
            }
            if (hang > 0) cot.Controls.Add(bang);
            foreach (var c in nhomCon) cot.Controls.Add(c);
            return khung;
        }

        /// <summary>Chọn tệp CAD của block cửa: đọc danh sách block, hỏi block cần lấy, đo bề rộng lỗ cửa rồi điền các ô tệp, tên block, rộng.</summary>
        private void ChonBlockCua(NutTruong o, Control cha)
        {
            using var d = new OpenFileDialog { Title = "Chọn tệp CAD chứa block cửa", Filter = "Tệp CAD (*.dwg;*.dxf)|*.dwg;*.dxf|Mọi tệp|*.*" };
            if (d.ShowDialog(cha.FindForm()) != DialogResult.OK) return;
            try
            {
                var ten = DocHinhCad.CacKhoi(d.FileName);
                string? chon = ten.Count == 0 ? null : HoiTenBlock(ten, cha.FindForm());
                if (chon == "") return;
                string l = ApBlockCua(_pa.CongTrinh, o.DuongDan, d.FileName, chon == ToanBoTep ? null : chon);
                _pa.DanhDauDaSua();
                CanDungLai?.Invoke();
                MessageBox.Show(cha.FindForm(), l, "Block cửa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex) { MessageBox.Show(cha.FindForm(), ex.Message, "Block cửa", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        internal const string ToanBoTep = "(toàn bộ hình vẽ trong tệp)";

        /// <summary>Ghi tệp, tên block và bề rộng đo được vào loại cửa của ô <paramref name="duongDan"/> (kienTruc.mauCua.cuaDi.tepBlock…). Trả về câu báo cho người dùng.</summary>
        internal static string ApBlockCua(CongTrinh ct, string duongDan, string tep, string? tenBlock)
        {
            var m = (ct.KienTruc ??= new KienTruc()).MauCua;
            var (mau, loai, ten) = duongDan.Contains(".cuaDi.") ? (m.CuaDi, LoaiCua.CuaDi1Canh, "Cửa đi") : duongDan.Contains(".cuaSo.") ? (m.CuaSo, LoaiCua.CuaSo, "Cửa sổ") : (m.CuaCuon, LoaiCua.CuaCuon, "Cửa cuốn");
            var b = BlockCua.Doc(tep, tenBlock, loai);
            mau.TepBlock = tep; mau.TenBlock = tenBlock; mau.Rong = Math.Round(b.Rong);
            return $"{ten}: đo được lỗ cửa rộng {mau.Rong:0} mm" + (b.CoCanh ? $", {b.SoCanh} cánh" : "") + ", đã điền vào ô Rộng. Lỗ trên tường mở theo kích thước này.\nSửa ô Rộng thì block co giãn theo. Chiều cao nhập ở ô Cao vì block mặt bằng không có chiều cao.";
        }

        private static string HoiTenBlock(List<string> ten, IWin32Window? cha)
        {
            using var f = new Form { Text = "Chọn block cửa trong tệp", Width = 420, Height = 460, StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false, Font = new Font("Segoe UI", 9.5f) };
            var ds = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };
            ds.Items.AddRange(ten.Cast<object>().ToArray()); ds.Items.Add(ToanBoTep); ds.SelectedIndex = 0;
            var ok = new Button { Text = "Lấy block này", Dock = DockStyle.Bottom, Height = 34, DialogResult = DialogResult.OK };
            ds.DoubleClick += (_, _) => { f.DialogResult = DialogResult.OK; f.Close(); };
            f.Controls.Add(ds); f.Controls.Add(ok); f.AcceptButton = ok;
            return f.ShowDialog(cha) == DialogResult.OK && ds.SelectedItem is string s ? s : "";
        }

        private Control DungO(NutTruong o)
        {
            if (o.Khoa == "tepBlock")
            {
                var hang = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
                var tb0 = new TextBox { Text = o.Chuoi, Width = RongO + 90, Margin = new Padding(3, 2, 3, 2) };
                tb0.Validating += (_, _) => { if (tb0.Text != o.Chuoi && o.DatChuoi(tb0.Text.Trim()) == null) _pa.DanhDauDaSua(); };
                var nut = new Button { Text = "Chọn tệp CAD…", AutoSize = true, Margin = new Padding(3, 0, 3, 0) };
                nut.Click += (_, _) => ChonBlockCua(o, nut);
                hang.Controls.Add(tb0); hang.Controls.Add(nut);
                return hang;
            }
            if (o.Kieu == KieuTruong.LuaChon || (o.Kieu == KieuTruong.CoKhong && o.CoTheTrong))
            {
                var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = RongO, Margin = new Padding(3, 2, 3, 2) };
                var ma = new List<string>();
                if (o.CoTheTrong) { cb.Items.Add("(tự động)"); ma.Add(""); }
                if (o.Kieu == KieuTruong.CoKhong) { cb.Items.Add("Có"); ma.Add("có"); cb.Items.Add("Không"); ma.Add("không"); }
                else foreach (var (m, n) in o.CacLuaChon) { cb.Items.Add(n); ma.Add(m); }
                string ht = o.Chuoi;
                cb.SelectedIndex = Math.Max(0, ma.FindIndex(x => string.Equals(x, ht, StringComparison.OrdinalIgnoreCase)));
                cb.SelectedIndexChanged += (_, _) =>
                {
                    var l = o.DatChuoi(ma[cb.SelectedIndex]);
                    _loi.SetError(cb, l ?? "");
                    if (l == null) _pa.DanhDauDaSua();
                };
                return cb;
            }
            if (o.Kieu == KieuTruong.CoKhong)
            {
                var ck = new CheckBox { Checked = o.GiaTri is true, AutoSize = true, Margin = new Padding(3, 5, 3, 2) };
                ck.CheckedChanged += (_, _) => { o.GiaTri = ck.Checked; _pa.DanhDauDaSua(); };
                return ck;
            }
            var tb = new TextBox { Text = o.Chuoi, Width = o.Kieu is KieuTruong.DanhSachSo or KieuTruong.DanhSachChu or KieuTruong.Chu ? RongO + 90 : RongO, Margin = new Padding(3, 2, 3, 2) };
            if (o.CoTheTrong && o.Chuoi == "") tb.BackColor = Color.FromArgb(250, 250, 240);
            tb.Validating += (_, _) =>
            {
                if (tb.Text == o.Chuoi) { _loi.SetError(tb, ""); return; }
                var l = o.DatChuoi(tb.Text);
                _loi.SetError(tb, l ?? "");
                if (l == null) { tb.Text = o.Chuoi; _pa.DanhDauDaSua(); }
            };
            tb.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; tb.Parent?.SelectNextControl(tb, true, true, true, true); } };
            return tb;
        }

        private Control DungDanhSach(NutTruong ds, int sau)
        {
            var khung = KhungNhom(ds.Nhan + (ds.GoiY != "" ? $"  –  {ds.GoiY}" : ""), sau);
            var cot = Cot();
            khung.Controls.Add(cot);
            var lb = new ListBox { Width = RongNhan + RongO + 60, Height = Math.Min(Math.Max(ds.Con.Count, 2), 6) * 17 + 6, IntegralHeight = false, Margin = new Padding(3) };
            foreach (var c in ds.Con) lb.Items.Add($"{int.Parse(c.Khoa.Trim('[', ']')) + 1}. {c.TomTat()}");
            var nut = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, WrapContents = false, Margin = new Padding(0) };
            var them = new Button { Text = "Thêm mục", Width = 100 };
            var saoChep = new Button { Text = "Sao chép mục", Width = 110 };
            var xoa = new Button { Text = "Xoá mục", Width = 100 };
            nut.Controls.AddRange(new Control[] { them, saoChep, xoa });
            var chiTiet = new Panel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = new Padding(0) };
            cot.Controls.Add(nut); cot.Controls.Add(lb); cot.Controls.Add(chiTiet);

            int chon = ChonNho.TryGetValue(ds.DuongDan, out var cn) ? Math.Min(cn, ds.Con.Count - 1) : ds.Con.Count > 0 ? 0 : -1;
            void HienChiTiet()
            {
                chiTiet.Controls.Clear();
                if (lb.SelectedIndex < 0 || lb.SelectedIndex >= ds.Con.Count) return;
                ChonNho[ds.DuongDan] = lb.SelectedIndex;
                var mucNut = ds.Con[lb.SelectedIndex];
                chiTiet.Controls.Add(mucNut.Kieu == KieuTruong.DoiTuong ? DungDoiTuong(mucNut, null, null, sau + 1, false) : DungO(mucNut));
            }
            lb.SelectedIndexChanged += (_, _) => HienChiTiet();
            them.Click += (_, _) => { ds.ThemPhanTu(false); ChonNho[ds.DuongDan] = ds.Con.Count - 1; _pa.DanhDauDaSua(); CanDungLai?.Invoke(); };
            saoChep.Click += (_, _) => { if (ds.Con.Count == 0) return; ds.ThemPhanTu(true); ChonNho[ds.DuongDan] = ds.Con.Count - 1; _pa.DanhDauDaSua(); CanDungLai?.Invoke(); };
            xoa.Click += (_, _) =>
            {
                if (lb.SelectedIndex < 0) return;
                ds.XoaPhanTu(lb.SelectedIndex);
                ChonNho[ds.DuongDan] = Math.Max(0, lb.SelectedIndex - 1);
                _pa.DanhDauDaSua(); CanDungLai?.Invoke();
            };
            if (chon >= 0) lb.SelectedIndex = chon;
            return khung;
        }

        /// <summary>Mục đang chọn của từng danh sách, giữ qua các lần dựng lại trang.</summary>
        public static Dictionary<string, int> ChonNho { get; } = new();
    }
}
