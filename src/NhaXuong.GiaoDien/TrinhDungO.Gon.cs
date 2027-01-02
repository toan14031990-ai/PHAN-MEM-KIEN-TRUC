using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.GiaoDien
{
    internal sealed partial class TrinhDungO
    {
        private Label? _ketQuaChia, _soThietBiWc, _phanKhac, _caoDo, _tamTren;
        private readonly Dictionary<string, Label> _coCua = new();

        /// <summary>Dựng trang duy nhất của giao diện gọn theo <c>trangGon</c> trong nhan_truong.json.</summary>
        public Control DungTrangGon(TrangGon trang)
        {
            var luong = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(0), BackColor = KieuDang.Nen };
            var mau = KieuDang.Chu;
            _rongOChinh = 250;
            _coKhaiBao = null;
            _noiBat.Clear();
            _coCua.Clear();
            _ketQuaChia = _soThietBiWc = _tamTren = _ghiChuCot = null;
            // Khối kiến trúc để trống thì tạo rỗng, kết quả như chưa khai (như các trang "hiện sẵn").
            var ct = _pa.CongTrinh;
            ct.KienTruc ??= new KienTruc();
            ct.KienTruc.Mai ??= new MaiKhaiBaoKt(); // để hiện được ô tường chắn mái
            KichThuocCoBan.DienTuongBao(ct);
            var cu = KichThuocCoBan.SoTuongBao(ct);
            _pa.TruocKhiBao = () =>
            {
                if (!ReferenceEquals(_pa.CongTrinh, ct)) return;
                KichThuocCoBan.ChepTuongBaoRaCacMat(ct, cu);
                cu = KichThuocCoBan.SoTuongBao(ct);
            };
            var goc = _pa.Goc();
            bool laVp = ct.LaNhaVanPhong;
            foreach (var nhom in trang.Nhom)
            {
                if (laVp && nhom.ChiXuong) continue;
                bool to = nhom.NhapTang;
                var khung = new KhungThe(nhom.Ten) { Margin = new Padding(0, 0, 4, 6) };
                var bang = new TableLayoutPanel { ColumnCount = 3, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Location = KhungThe.GocNoiDung, Margin = new Padding(0) };
                int h = to ? ThemOLoaiCot(bang, ThemOLoaiNha(bang, 0, mau), mau) : 0;
                foreach (var dong in nhom.Dong) if (!laVp || !dong.ChiXuong) h = ThemDongGon(bang, h, dong, goc, to, mau);
                if (to) h = ThemOTang(bang, h, mau);
                if (nhom.Dong.Any(d => d.O.Contains(KichThuocCoBan.BuocCot)))
                {
                    _ketQuaChia = new Label { AutoSize = true, Margin = new Padding(3, 3, 3, 0), Font = KieuDang.Phong(9.5f), ForeColor = KieuDang.ChuPhu };
                    bang.Controls.Add(_ketQuaChia, 0, h); bang.SetColumnSpan(_ketQuaChia, 3);
                }
                if (nhom.Dong.Any(d => d.O.Contains("kienTruc.veSinhTheoNguoi.soNam")))
                {
                    _soThietBiWc = new Label { AutoSize = true, Margin = new Padding(3, 3, 3, 0), Font = KieuDang.Phong(9.5f), ForeColor = KieuDang.ChuPhu };
                    bang.Controls.Add(_soThietBiWc, 0, h); bang.SetColumnSpan(_soThietBiWc, 3);
                    ThemOKhuWc(bang, h + 1, mau);
                }
                // Khung ôm sát bảng: GroupBox tự co giãn chừa thừa một dòng ở đáy, đẩy ô cuối trang ra khỏi màn hình.
                void OmSat() => khung.Size = new Size(Math.Max(588, bang.Right + 12), bang.Bottom + 8);
                bang.SizeChanged += (_, _) => OmSat();
                khung.Controls.Add(bang);
                OmSat();
                luong.Controls.Add(khung);
            }
            _phanKhac = new Label { AutoSize = true, MaximumSize = new Size(560, 0), Margin = new Padding(4, 4, 4, 4), Font = KieuDang.Phong(9.5f), ForeColor = KieuDang.Nhac };
            luong.Controls.Add(_phanKhac);
            return luong;
        }

        /// <summary>Bọc ô nhập trong viền mảnh; biểu tượng báo lỗi nằm trong lòng ô để không bị viền che.</summary>
        private Control Boc(Control o)
        {
            if (o is TextBox) _loi.SetIconPadding(o, -18); else if (o is ComboBox or NumericUpDown) _loi.SetIconPadding(o, -38);
            return KieuDang.Boc(o);
        }

        private int ThemDongGon(TableLayoutPanel bang, int h, DongGon dong, NutTruong goc, bool to, Color mau)
        {
            if (dong.O.Contains(DuongCauTruc)) return ThemOCauTruc(bang, h, mau);
            var hang = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
            NutTruong? dau = null;
            string tenDau = "", donVi = "";
            foreach (var dd in dong.O)
            {
                Control o;
                string tip;
                if (KichThuocCoBan.LaKichThuoc(dd))
                {
                    o = DungOKichThuoc(dd);
                    tenDau = tenDau == "" ? _pa.Nhan.Nhan(dd, dd) : tenDau; donVi = _pa.Nhan.DonVi(dd); tip = _pa.Nhan.GoiY(dd);
                }
                else
                {
                    var n = goc.Tim(dd);
                    if (n == null || !n.LaODon) continue; // thuộc phần đang tắt (vd chưa có văn phòng)
                    dau ??= n;
                    o = dd == KichThuocCoBan.NocGio ? DungONocGio() : dd == KichThuocCoBan.ChanMai ? DungOChanMai() : dd == KichThuocCoBan.MatTien ? DungOMatTien() : dd == KichThuocCoBan.TuongXenKe ? DungOXenKe() : dd is KichThuocCoBan.MauVach or KichThuocCoBan.MauVachDam or KichThuocCoBan.MauVien ? DungOMau(n) : n.KieuDuLieu == typeof(LoaiTamBaoChe) ? DungOTonPanel(n) : DungO(n);
                    tenDau = tenDau == "" ? n.Nhan : tenDau; donVi = n.DonVi;
                    tip = n.GoiY + (n.CoTheTrong ? "\nĐể trống = phần mềm tự chọn." : "");
                }
                if (o is TextBox oChu && goc.Tim(dd) is { } nut && !KichThuocCoBan.LaKichThuoc(dd)) VeKhiGo(oChu, nut);
                if (hang.Controls.Count > 0) hang.Controls.Add(new Label { Text = dong.Ngan, AutoSize = true, Margin = new Padding(2, 7, 2, 0), Font = KieuDang.Phong(10f), ForeColor = KieuDang.ChuPhu });
                o.Font = KieuDang.Phong(to ? 11f : 10f);
                o.ForeColor = mau;
                if (o is TextBox or ComboBox) o.Width = to ? _rongOChinh : dong.O.Count > 1 ? (o is ComboBox ? 160 : 78) : o is ComboBox ? 220 : dau?.Kieu == KieuTruong.Chu ? 340 : 120;
                o.Margin = new Padding(3, 1, 3, 1);
                _tip.SetToolTip(o, tip.Trim());
                OTheoDuongDan[dd] = o;
                hang.Controls.Add(Boc(o));
            }
            if (hang.Controls.Count == 0) return h;
            if (dong.O.Contains(KichThuocCoBan.TuongXenKe) && hang.Controls.OfType<CheckBox>().FirstOrDefault() is { } tich && hang.Controls.OfType<OMau>().FirstOrDefault() is { } mauHai) { NoiXenKe(tich, mauHai); tich.Margin = new Padding(3, 5, 3, 1); mauHai.Width = 190; }
            var nhan = new Label { Text = dong.Nhan != "" ? dong.Nhan : tenDau, AutoSize = false, Width = to ? 250 : 200, Height = to ? 30 : 28, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 1, 3, 1),
                Font = KieuDang.Phong(to ? 10.5f : 10f, to), ForeColor = mau };
            var dv = new Label { Text = donVi, AutoSize = true, Margin = new Padding(3, to ? 9 : 8, 3, 0), Font = KieuDang.Phong(9.5f), ForeColor = KieuDang.ChuPhu };
            if (dau?.KieuDuLieu == typeof(LoaiTamBaoChe)) _tamTren = dv;
            int cat = dong.O[0].LastIndexOf('.');
            if (cat > 0 && dong.O[0].StartsWith("kienTruc.mauCua.", StringComparison.Ordinal) && dong.O[0].EndsWith(".rong", StringComparison.Ordinal)) _coCua[dong.O[0].Substring(0, cat)] = dv;
            bang.Controls.Add(nhan, 0, h); bang.Controls.Add(hang, 1, h);
            // Hai danh sách chọn cạnh nhau dài hơn các ô số: cho lấn sang cột đơn vị để khung không bị đẩy rộng ra.
            if (donVi == "" && dong.O.Count > 1 && (dau?.Kieu == KieuTruong.LuaChon || hang.Controls.OfType<OMau>().Any())) bang.SetColumnSpan(hang, 2);
            else bang.Controls.Add(dv, 2, h);
            return h + 1;
        }

        /// <summary>Ghi ngay khi đang gõ (bản xem trước vẽ lại sau một nhịp ngắn), không đợi rời ô. Số chưa hợp lệ thì để bước rời ô báo lỗi.</summary>
        private void VeKhiGo(TextBox tb, NutTruong n) => tb.TextChanged += (_, _) =>
        {
            string s = tb.Text.Trim();
            if (!tb.Focused || s == n.Chuoi || (s == "" && !n.CoTheTrong) || n.DatChuoi(s) != null) return;
            _loi.SetError(tb, "");
            _pa.DanhDauDaSua();
        };

        /// <summary>Chọn một trong hai: tôn hoặc panel. Loại panel (EPS, PU, bông khoáng) và chiều dày sửa ở trang Tường của giao diện đầy đủ.</summary>
        private FlowLayoutPanel DungOTonPanel(NutTruong n)
        {
            var hang = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
            bool LaPanel() => n.GiaTri is LoaiTamBaoChe l && l is not (LoaiTamBaoChe.Ton1Lop or LoaiTamBaoChe.Khong);
            void Nut(string ten, bool panel)
            {
                var r = new OTron { Text = ten, Margin = new Padding(3, 4, 14, 3), Checked = panel ? LaPanel() : n.GiaTri is LoaiTamBaoChe.Ton1Lop };
                r.CheckedChanged += (_, _) =>
                {
                    if (!r.Checked || (panel ? LaPanel() : n.GiaTri is LoaiTamBaoChe.Ton1Lop)) return;
                    n.GiaTri = panel ? LoaiTamBaoChe.PanelEps : LoaiTamBaoChe.Ton1Lop;
                    _pa.CongTrinh.KienTruc!.ChieuCaoTuong.DayTamTuongBao = null; // chiều dày của loại cũ không còn đúng
                    _pa.DanhDauDaSua();
                };
                hang.Controls.Add(r);
            }
            Nut("Tôn", false); Nut("Panel", true);
            return hang;
        }

        /// <summary>Chọn một trong hai: có hoặc không có nóc gió.</summary>
        private FlowLayoutPanel DungONocGio()
        {
            var hang = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
            foreach (var (ten, co) in new[] { ("Có", true), ("Không", false) })
            {
                var r = new OTron { Text = ten, Margin = new Padding(3, 4, 14, 3), Checked = KichThuocCoBan.CoNocGio(_pa.CongTrinh) == co };
                r.CheckedChanged += (_, _) =>
                {
                    if (!r.Checked || KichThuocCoBan.CoNocGio(_pa.CongTrinh) == co) return;
                    KichThuocCoBan.DatNocGio(_pa.CongTrinh, co);
                    _pa.DanhDauDaSua();
                };
                hang.Controls.Add(r);
            }
            return hang;
        }

        /// <summary>Ô tích có / không tường chắn mái.</summary>
        private CheckBox DungOChanMai()
        {
            var o = new CheckBox { Text = "Có", AutoSize = true, Checked = KichThuocCoBan.CoChanMai(_pa.CongTrinh) };
            o.CheckedChanged += (_, _) =>
            {
                if (KichThuocCoBan.CoChanMai(_pa.CongTrinh) == o.Checked) return;
                KichThuocCoBan.DatChanMai(_pa.CongTrinh, o.Checked);
                _pa.DanhDauDaSua();
            };
            return o;
        }

        /// <summary>Chọn mẫu mặt tiền hoặc để tường trơn.</summary>
        private ComboBox DungOMatTien()
        {
            var o = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            var ds = KichThuocCoBan.CacMatTien(_pa.CongTrinh);
            foreach (var (ten, _) in ds) o.Items.Add(ten);
            int DangChon() { var c = KichThuocCoBan.MatTienDangChon(_pa.CongTrinh); for (int i = 0; i < ds.Count; i++) if (ds[i].Mau == c) return i; return -1; }
            o.SelectedIndex = DangChon();
            o.SelectedIndexChanged += (_, _) =>
            {
                if (o.SelectedIndex < 0 || o.SelectedIndex == DangChon()) return;
                KichThuocCoBan.ChonMatTien(_pa.CongTrinh, ds[o.SelectedIndex].Mau);
                _pa.DanhDauDaSua();
            };
            return o;
        }

        /// <summary>Ô tích có / không phối tường dọc nhà hai màu xen kẽ.</summary>
        private CheckBox DungOXenKe()
        {
            var o = new CheckBox { Text = "Có", AutoSize = true, Checked = KichThuocCoBan.CoXenKe(_pa.CongTrinh) };
            o.CheckedChanged += (_, _) =>
            {
                if (KichThuocCoBan.CoXenKe(_pa.CongTrinh) == o.Checked) return;
                KichThuocCoBan.DatXenKe(_pa.CongTrinh, o.Checked);
                _pa.DanhDauDaSua();
            };
            return o;
        }

        private TextBox DungOKichThuoc(string dd)
        {
            var k = _pa.CongTrinh.KhoiNha;
            string Chu() => KichThuocCoBan.Doc(k, dd)?.ToString("0.###", CultureInfo.InvariantCulture) ?? "";
            var tb = new TextBox { Text = Chu() };
            tb.TextChanged += (_, _) =>
            {
                // Vẽ lại ngay khi đang gõ, chỉ khi con số đã đủ lớn để là kích thước thật (gõ dở "78" của 78000 thì chờ).
                if (!tb.Focused || tb.Text.Trim() == Chu() || !NutTruong.DocSo(tb.Text, out var v) || v < 3000) return;
                if (KichThuocCoBan.Ghi(k, dd, tb.Text) == null) { _loi.SetError(tb, ""); _pa.DanhDauDaSua(); }
            };
            tb.Validating += (_, _) =>
            {
                if (tb.Text.Trim() == Chu()) { _loi.SetError(tb, ""); return; }
                var l = KichThuocCoBan.Ghi(k, dd, tb.Text);
                _loi.SetError(tb, l ?? "");
                if (l == null) { tb.Text = Chu(); _pa.DanhDauDaSua(); }
            };
            tb.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; tb.FindForm()?.SelectNextControl(tb, true, true, true, true); } };
            return tb;
        }

        /// <summary>Cập nhật các dòng "phần mềm tự tính" trên trang gọn sau mỗi lần dựng mô hình (null = dữ liệu còn lỗi).</summary>
        public void CapNhatTrangGon(MoHinhDaDung? m)
        {
            if (_ketQuaChia != null) _ketQuaChia.Text = m == null ? "" : "→ " + KichThuocCoBan.KetQuaChia(m);
            if (_soThietBiWc != null) _soThietBiWc.Text = m == null ? "" : KichThuocCoBan.ThietBiVeSinh(m);
            if (_tamTren != null) _tamTren.Text = m == null || KichThuocCoBan.TamDangDung(m) is not string tam ? "" : $"(đang: {tam})";
            if (_caoDo is { IsDisposed: false }) _caoDo.Text = MoTaCaoDo(_pa.CongTrinh.KhoiNha, m);
            foreach (var kv in _coCua)
            {
                string? co = m == null ? null : KichThuocCoBan.CuaDangDung(m, kv.Key);
                kv.Value.Text = m == null ? "mm" : co == null ? "mm (nhà này chưa có)" : $"mm (đang: {co})";
            }
            HienOCauTruc();
            CapNhatKhuWc(m);
            if (_phanKhac == null) return;
            var khac = KichThuocCoBan.PhanKhongHien(_pa.CongTrinh);
            _phanKhac.Text = khac.Count == 0 ? "" : "Phương án còn có: " + string.Join(", ", khac) + ". Sửa ở \"Thông số đầy đủ\".";
        }
    }
}
