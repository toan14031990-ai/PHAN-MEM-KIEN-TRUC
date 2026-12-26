using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.GraphicsInterface;
using Autodesk.AutoCAD.Runtime;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.GiaoDien;
using NhaXuong.TrichChiTiet;
using NhaXuong.UngDung;
using Viewport = Autodesk.AutoCAD.DatabaseServices.Viewport;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace NhaXuong.AutoCAD
{
    /// <summary>TRICHCHITIET (gõ tắt TCT): khoanh khung vuông, chữ nhật hoặc vòng tròn trên bộ bản vẽ do NHAXUONG vẽ; phần mềm đặt ký hiệu trích ở chỗ khoanh
    /// và vẽ thêm một tờ chi tiết có mặt bằng, mặt đứng, mặt cắt của đúng chỗ đó.</summary>
    public sealed class LenhTrichChiTiet
    {
        private static bool _tron;

        [CommandMethod("TCT", CommandFlags.Modal)]
        public void GoTat() => Trich();

        [CommandMethod("TRICHCHITIET", CommandFlags.Modal)]
        public void Trich()
        {
            var doc = AcApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            if (!CongTaiKhoan.ChoPhep(f => AcApp.ShowModalDialog(AcApp.MainWindow.Handle, f, false))) return;
            var ed = doc.Editor; var db = doc.Database;

            List<(ObjectId Id, SoTrich So)> cacSo;
            using (var tr = db.TransactionManager.StartTransaction()) { cacSo = KhoSoTrich.Doc(db, tr); tr.Commit(); }
            if (cacSo.Count == 0)
            {
                ed.WriteMessage("\nBản vẽ này chưa có dữ liệu công trình để trích chi tiết. Vẽ bộ bản vẽ bằng lệnh NHAXUONG rồi gõ lại TRICHCHITIET (bản vẽ do phiên bản cũ vẽ thì vẽ lại một lần).\n");
                return;
            }

            if (Khoanh(ed) is not { } k) return;
            bool tuGiay = !db.TileMode && Convert.ToInt32(AcApp.GetSystemVariable("CVPORT")) == 1;
            KetQuaTrich kq; ObjectId id; SoTrich so; double day;
            using (var tr = db.TransactionManager.StartTransaction())
            {
                var (a, b) = (k.A, k.B);
                if (tuGiay)
                {
                    if (QuaKhungNhin(db, tr, a) is not { } doi) { ed.WriteMessage("\nChỗ vừa khoanh không nằm trong hình nào của tờ này.\n"); return; }
                    a = doi(a); b = doi(b);
                }
                Diem A = new(a.X, a.Y), B = new(b.X, b.Y); var tam = k.Tron ? A : new Diem((A.X + B.X) / 2, (A.Y + B.Y) / 2);
                var thay = cacSo.Select(s => (s.Id, s.So, Cho: s.So.Tim(tam, ma => KhoSoTrich.ViTri(db, tr, ma)))).FirstOrDefault(s => s.Cho != null);
                if (thay.Cho is not { } cho) { ed.WriteMessage("\nChỗ vừa khoanh không nằm trên mặt bằng, mặt đứng, mặt cắt nào của bộ kiến trúc, kết cấu do phần mềm vẽ (chi tiết điển hình, bảng thống kê, phần vẽ tay không trích được). Khoanh trên các hình đó thì phần mềm mới biết là chỗ nào của nhà.\n"); return; }
                ed.WriteMessage($"\nĐang trích chi tiết từ {cho.Hinh.Ten}…");
                try { kq = TrichTrenBanVe.Lap(thay.So, cho.Hinh, cho.Lech, k.Tron, A, B, cacSo.Max(s => s.So.SoDaDung) + 1, ChuTrong(db, tr, cho.Hinh, cho.Lech)); }
                catch (InvalidOperationException ex) { ed.WriteMessage("\n" + ex.Message + "\n"); return; }
                (id, so, day) = (thay.Id, thay.So, cho.Hinh.Y0 + cho.Lech.Y);
                tr.Commit();
            }

            BeMatAutoCad be = null!; Hop khung = default;
            LenhNhaXuong.VeVaoBanVe(doc, tr =>
            {
                be = LenhNhaXuong.BeMat(doc, tr);
                be.BatDau(kq.Chuan, 1);
                db.UpdateExt(true);
                double x = Math.Ceiling((db.Extmax.X + 20000) / 1000) * 1000;
                var n = kq.To.KhungNhin[0].Nguon; khung = new Hop(x, day, x + n.RongGiay * n.TyLe, day + n.CaoGiay * n.TyLe);
                var phat = new TrinhPhatVe(be) { GocModel = new Diem(x, day) };
                be.TyLeNet(1);
                foreach (var e in kq.KyHieu) phat.PhatThucThe(e, "", kq.Doi);
                phat.PhatHoSo(kq.Bo, kq.Chuan, khoiTao: false, taoLayout: LenhNhaXuong._tuyChon.TaoLayout);
                be.KetThuc();
                so.SoDaDung = kq.So;
                KhoSoTrich.Sua(tr, id, so);
            });

            // Khoanh trên tờ layout thì mở tờ chi tiết; khoanh trong model thì đưa màn hình tới hình chi tiết.
            if (tuGiay && be.LayoutDaTao.Count > 0)
                using (doc.LockDocument()) LayoutManager.Current.CurrentLayout = be.LayoutDaTao[0];
            else DenKhung(ed, khung);
            foreach (var c in kq.CanhBao.Distinct().Take(10)) ed.WriteMessage("\n  " + c);
            foreach (var c in be.NhatKy.Distinct().Take(10)) ed.WriteMessage("\n  " + c);
            ed.WriteMessage($"\n=> Đã vẽ {kq.To.KhungNhin[0].Nguon.Ten}{(be.LayoutDaTao.Count > 0 ? $", layout {be.LayoutDaTao[0]}" : "")}; chỗ khoanh có ký hiệu số {kq.So}. Gõ U để bỏ, gõ TCT để trích chỗ khác.\n");
        }

        /// <summary>Hỏi chỗ khoanh. Mặc định khung vuông / chữ nhật hai góc; gõ T đổi sang vòng tròn tâm và bán kính. Nhớ kiểu đã dùng lần trước.</summary>
        private static (bool Tron, Point3d A, Point3d B)? Khoanh(Editor ed)
        {
            var ucs = ed.CurrentUserCoordinateSystem;
            while (true)
            {
                var op = new PromptPointOptions(_tron ? "\nTâm vòng tròn khoanh chi tiết hoặc [Vuong]: " : "\nGóc thứ nhất của khung khoanh chi tiết hoặc [Tron]: ");
                op.Keywords.Clear();
                if (_tron) op.Keywords.Add("Vuong", "Vuong", "Vuong"); else op.Keywords.Add("Tron", "Tron", "Tron");
                var r = ed.GetPoint(op);
                if (r.Status == PromptStatus.Keyword) { _tron = !_tron; continue; }
                if (r.Status != PromptStatus.OK) return null;
                var a = r.Value.TransformBy(ucs);
                if (!_tron)
                {
                    var g = ed.GetCorner(new PromptCornerOptions("\nGóc đối diện: ", r.Value));
                    return g.Status == PromptStatus.OK ? (false, a, g.Value.TransformBy(ucs)) : null;
                }
                using var vong = new VongTron(a);
                var kq = ed.Drag(vong);
                return kq.Status == PromptStatus.OK && vong.BanKinh > 0 ? (true, a, a + Vector3d.XAxis * vong.BanKinh) : null;
            }
        }

        /// <summary>Vòng tròn giãn theo con trỏ khi chọn bán kính.</summary>
        private sealed class VongTron : DrawJig, IDisposable
        {
            private readonly Circle _c;
            public VongTron(Point3d tam) => _c = new Circle(tam, Vector3d.ZAxis, 1);
            public double BanKinh { get; private set; }

            protected override SamplerStatus Sampler(JigPrompts prompts)
            {
                var r = prompts.AcquireDistance(new JigPromptDistanceOptions("\nBán kính: ") { BasePoint = _c.Center, UseBasePoint = true, UserInputControls = UserInputControls.NoZeroResponseAccepted | UserInputControls.NoNegativeResponseAccepted });
                if (r.Status != PromptStatus.OK) return SamplerStatus.Cancel;
                if (Math.Abs(r.Value - BanKinh) < 1e-6) return SamplerStatus.NoChange;
                BanKinh = r.Value;
                return SamplerStatus.OK;
            }

            protected override bool WorldDraw(WorldDraw draw)
            {
                if (BanKinh > 0) { _c.Radius = BanKinh; draw.Geometry.Draw(_c); }
                return true;
            }

            public void Dispose() => _c.Dispose();
        }

        /// <summary>Đổi điểm bấm trên giấy về model space qua viewport chứa điểm đó; null nếu bấm ngoài mọi viewport.</summary>
        private static Func<Point3d, Point3d>? QuaKhungNhin(Database db, Transaction tr, Point3d p)
        {
            Viewport? chon = null;
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                if (tr.GetObject(id, OpenMode.ForRead) is Viewport { Number: not 1, On: true } v && Math.Abs(p.X - v.CenterPoint.X) <= v.Width / 2 && Math.Abs(p.Y - v.CenterPoint.Y) <= v.Height / 2
                    && (chon == null || v.Width * v.Height < chon.Width * chon.Height)) chon = v;
            if (chon == null) return null;
            double k = chon.ViewHeight / chon.Height; var c = chon.CenterPoint; var t = chon.ViewTarget; var vc = chon.ViewCenter;
            return q => new Point3d(t.X + vc.X + (q.X - c.X) * k, t.Y + vc.Y + (q.Y - c.Y) * k, 0);
        }

        /// <summary>Hộp bao các chữ đang có trong phạm vi một hình.</summary>
        private static List<Hop> ChuTrong(Database db, Transaction tr, HinhDaVe h, Diem lech)
        {
            var vung = new Hop(h.X0 + lech.X, h.Y0 + lech.Y, h.X1 + lech.X, h.Y1 + lech.Y); var kq = new List<Hop>();
            void Them(Entity e)
            {
                try { var x = e.GeometricExtents; var o = new Hop(x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y); if (vung.Cat(o)) kq.Add(o); }
                catch (Autodesk.AutoCAD.Runtime.Exception) { } // chữ rỗng không có hộp bao
            }
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                switch (tr.GetObject(id, OpenMode.ForRead))
                {
                    case DBText or MText: Them((Entity)tr.GetObject(id, OpenMode.ForRead)); break;
                    case Dimension d: { double c = 2 * h.TyLe; var p = d.TextPosition; kq.Add(new Hop(p.X - 2 * c, p.Y - c, p.X + 2 * c, p.Y + c)); break; }
                    case BlockReference b: foreach (ObjectId t in b.AttributeCollection) if (tr.GetObject(t, OpenMode.ForRead) is Entity e) Them(e); break;
                }
            return kq;
        }

        private static void DenKhung(Editor ed, Hop h)
        {
            using var v = ed.GetCurrentView();
            double ty = v.Width / v.Height, cao = Math.Max(h.Cao, h.Rong / ty) * 1.05;
            v.CenterPoint = new Point2d(h.Tam.X, h.Tam.Y); v.Height = cao; v.Width = cao * ty;
            ed.SetCurrentView(v);
        }
    }
}
