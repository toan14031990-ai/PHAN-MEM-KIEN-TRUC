using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;

namespace NhaXuong.DuToan.MoHinh.TienDo
{
    /// <summary>
    /// Ghi tiến độ ra tệp trao đổi XML của Microsoft Project (MSPDI), mở bằng File > Open. Có lịch nghỉ, nhóm công việc, liên kết trước sau, tổ đội và máy,
    /// nên Project tự tính lại được khi sửa. Tệp .mpp chỉ Project mới ghi được: mở tệp này rồi Save As.
    /// </summary>
    public static class XuatTienDoProject
    {
        private const string Ns = "http://schemas.microsoft.com/project";

        public static void Xuat(KetQuaTienDo kq, string duongDan)
        {
            int gio = kq.CauHinh.GioMoiNgay, phut = gio * 60;
            // Ca làm việc: sáng tối đa 4 giờ từ 7:30, nghỉ trưa 1 giờ 30, còn lại buổi chiều; ca dài hơn 14,5 giờ thì tính từ 0 giờ.
            var ca = CaLamViec(gio);
            TimeSpan vao = ca[0].Tu, ra = ca[ca.Count - 1].Den;
            string BatDau(DateTime d) => Gio(d.Date + vao);
            string KetThuc(DateTime d) => Gio(d.Date + ra);

            using var w = XmlWriter.Create(duongDan, new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) });
            void E(string ten, object v) => w.WriteElementString(ten, Ns, Convert.ToString(v, CultureInfo.InvariantCulture));
            string D(string s) => SongNguTienDo.MotDong(s, kq.ThieuDich);
            w.WriteStartDocument(true);
            w.WriteStartElement("Project", Ns);
            E("SaveVersion", 14);
            E("Name", kq.TenCongTrinh.Length > 0 ? kq.TenCongTrinh : "Tiến độ thi công");
            E("Title", D("Tiến độ thi công") + (kq.TenCongTrinh.Length > 0 ? " – " + kq.TenCongTrinh : ""));
            E("ScheduleFromStart", 1);
            E("StartDate", BatDau(kq.KhoiCong));
            E("FinishDate", KetThuc(kq.HoanThanh));
            E("CriticalSlackLimit", 0);
            E("CalendarUID", 1);
            E("DefaultStartTime", GioPhut(vao));
            E("DefaultFinishTime", GioPhut(ra));
            E("MinutesPerDay", phut);
            E("MinutesPerWeek", phut * (kq.CauHinh.LamChuNhat ? 7 : 6));
            E("DaysPerMonth", kq.CauHinh.LamChuNhat ? 30 : 26);
            E("DefaultTaskType", 1);
            E("DurationFormat", 7);
            E("HonorConstraints", 1);
            E("NewTasksEffortDriven", 0);
            E("NewTasksAreManual", 0);

            w.WriteStartElement("Calendars", Ns);
            w.WriteStartElement("Calendar", Ns);
            E("UID", 1); E("Name", D("Lịch công trường")); E("IsBaseCalendar", 1); E("BaseCalendarUID", -1);
            w.WriteStartElement("WeekDays", Ns);
            for (int t = 1; t <= 7; t++)
            {
                bool lam = t != 1 || kq.CauHinh.LamChuNhat;
                w.WriteStartElement("WeekDay", Ns);
                E("DayType", t); E("DayWorking", lam ? 1 : 0);
                if (lam)
                {
                    w.WriteStartElement("WorkingTimes", Ns);
                    foreach (var (tu, den) in ca) { w.WriteStartElement("WorkingTime", Ns); E("FromTime", GioPhut(tu)); E("ToTime", GioPhut(den)); w.WriteEndElement(); }
                    w.WriteEndElement();
                }
                w.WriteEndElement();
            }
            w.WriteEndElement();
            w.WriteStartElement("Exceptions", Ns);
            foreach (var (tu, den, ten) in DotNghi(kq.NgayNghi))
            {
                w.WriteStartElement("Exception", Ns);
                E("EnteredByOccurrences", 0);
                w.WriteStartElement("TimePeriod", Ns); E("FromDate", Gio(tu)); E("ToDate", Gio(den.AddHours(23).AddMinutes(59))); w.WriteEndElement();
                E("Occurrences", (den - tu).Days + 1); E("Name", D(ten)); E("Type", 1); E("DayWorking", 0);
                w.WriteEndElement();
            }
            w.WriteEndElement();
            w.WriteEndElement();
            w.WriteEndElement();

            // Công việc: nhóm giai đoạn cấp 1, việc cấp 2.
            var uid = new Dictionary<CongViecTienDo, int>();
            int so = 0;
            var hang = new List<(string Ma, string Ten, CongViecTienDo? V, List<CongViecTienDo> Con)>();
            int ng = 0;
            foreach (var g in kq.CauHinh.GiaiDoan)
            {
                var con = kq.CongViec.Where(v => v.Ch.GiaiDoan == g.Ma).ToList();
                if (con.Count == 0) continue;
                ng++;
                hang.Add(($"{ng}", g.Ten, null, con));
                for (int i = 0; i < con.Count; i++) hang.Add(($"{ng}.{i + 1}", con[i].Ten, con[i], con));
            }
            foreach (var h in hang) { so++; if (h.V != null) uid[h.V] = so; }

            w.WriteStartElement("Tasks", Ns);
            so = 0;
            foreach (var (ma, ten, v, con) in hang)
            {
                so++;
                DateTime bd = v?.NgayBatDau ?? con.Min(x => x.NgayBatDau), kt = v?.NgayKetThuc ?? con.Max(x => x.NgayKetThuc);
                int ngay = v?.SoNgay ?? con.Max(x => x.KetThuc) - con.Min(x => x.BatDau) + 1;
                w.WriteStartElement("Task", Ns);
                E("UID", so); E("ID", so); E("Name", D(ten)); E("Active", 1); E("Manual", 0);
                E("Type", 1); E("IsNull", 0); E("WBS", ma); E("OutlineNumber", ma); E("OutlineLevel", v == null ? 1 : 2);
                E("Priority", 500);
                E("Start", BatDau(bd)); E("Finish", KetThuc(kt)); E("Duration", Gio(ngay * gio)); E("DurationFormat", 7);
                E("PercentComplete", 0); E("ActualDuration", Gio(0)); E("RemainingDuration", Gio(ngay * gio));
                E("EffortDriven", 0); E("Estimated", 0); E("Milestone", 0); E("Summary", v == null ? 1 : 0);
                if (v != null) E("Critical", v.Gang ? 1 : 0);
                E("CalendarUID", -1);
                E("ConstraintType", 0);
                if (v != null)
                {
                    var gc = new List<string>();
                    if (v.KhoiLuong > 0) gc.Add($"Khối lượng: {v.KhoiLuong.ToString("#,##0.##", CultureInfo.GetCultureInfo("vi-VN"))} {v.DonVi}");
                    if (v.Cong > 0) gc.Add($"Công theo định mức: {v.Cong.ToString("#,##0.#", CultureInfo.GetCultureInfo("vi-VN"))}; hệ số năng suất {v.Ch.HeSoNangSuat.ToString("0.##", CultureInfo.GetCultureInfo("vi-VN"))} (giả thiết)");
                    if (gc.Count > 0) E("Notes", string.Join("\n", gc.Select(x => SongNguTienDo.HaiDong(x, kq.ThieuDich))));
                    foreach (var l in v.LienKet)
                    {
                        w.WriteStartElement("PredecessorLink", Ns);
                        E("PredecessorUID", uid[l.Truoc]);
                        E("Type", l.Kieu switch { KieuNoi.KetThucKetThuc => 0, KieuNoi.KetThucBatDau => 1, _ => 3 });
                        E("CrossProject", 0);
                        E("LinkLag", l.TreTinh * phut * 10); // đơn vị 1/10 phút
                        E("LagFormat", 7);
                        w.WriteEndElement();
                    }
                }
                w.WriteEndElement();
            }
            w.WriteEndElement();

            // Tổ đội và máy: nguồn lực kiểu công, mức sẵn có bằng lúc dùng nhiều nhất.
            var dung = kq.CongViec.SelectMany(v => new[] { (V: v, Ten: v.Ch.ToDoi, So: v.Nguoi, May: false) }.Concat(v.May().Select(m => (V: v, m.Ten, So: m.SoLuong, May: true)))).ToList();
            var nguon = dung.GroupBy(x => (x.Ten, x.May)).OrderBy(g => g.Key.May).Select((g, i) => (Uid: i + 1, g.Key.Ten, g.Key.May,
                Max: g.Max(a => g.Where(b => b.V.BatDau <= a.V.BatDau && a.V.BatDau <= b.V.KetThuc).Sum(b => b.So)))).ToList();
            w.WriteStartElement("Resources", Ns);
            foreach (var n in nguon)
            {
                w.WriteStartElement("Resource", Ns);
                E("UID", n.Uid); E("ID", n.Uid); E("Name", D(n.Ten).Replace(',', ' ').Replace("  ", " ")); E("Type", 1); E("IsNull", 0);
                E("Group", D(n.May ? "Máy, thiết bị" : "Nhân công")); E("MaxUnits", n.Max); E("CalendarUID", 1);
                w.WriteEndElement();
            }
            w.WriteEndElement();
            w.WriteStartElement("Assignments", Ns);
            int a1 = 0;
            foreach (var x in dung)
            {
                w.WriteStartElement("Assignment", Ns);
                E("UID", ++a1); E("TaskUID", uid[x.V]); E("ResourceUID", nguon.First(n => n.Ten == x.Ten && n.May == x.May).Uid);
                E("Finish", KetThuc(x.V.NgayKetThuc)); E("Start", BatDau(x.V.NgayBatDau));
                E("Units", x.So); E("Work", Gio(x.V.SoNgay * gio * x.So)); E("ActualWork", Gio(0)); E("RemainingWork", Gio(x.V.SoNgay * gio * x.So));
                w.WriteEndElement();
            }
            w.WriteEndElement();
            w.WriteEndElement();
            w.WriteEndDocument();
        }

        internal static List<(TimeSpan Tu, TimeSpan Den)> CaLamViec(int gio)
        {
            var t = TimeSpan.FromHours(7.5);
            if (gio <= 4) return new() { (t, t + TimeSpan.FromHours(gio)) };
            var chieu = TimeSpan.FromHours(13);
            if (gio <= 14) return new() { (t, t + TimeSpan.FromHours(4)), (chieu, chieu + TimeSpan.FromHours(gio - 4)) };
            return new() { (TimeSpan.Zero, TimeSpan.FromHours(gio)) };
        }

        /// <summary>Gộp các ngày nghỉ liền nhau cùng tên thành một đợt.</summary>
        private static IEnumerable<(DateTime Tu, DateTime Den, string Ten)> DotNghi(List<(DateTime Ngay, string Ten)> ds)
        {
            for (int i = 0; i < ds.Count;)
            {
                int j = i;
                while (j + 1 < ds.Count && ds[j + 1].Ten == ds[i].Ten && ds[j + 1].Ngay == ds[j].Ngay.AddDays(1)) j++;
                yield return (ds[i].Ngay, ds[j].Ngay, ds[i].Ten);
                i = j + 1;
            }
        }

        private static string Gio(DateTime d) => d.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
        private static string Gio(int gio) => $"PT{gio.ToString(CultureInfo.InvariantCulture)}H0M0S";
        private static string GioPhut(TimeSpan t) => t.TotalHours >= 24 ? "00:00:00" : t.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture);
    }
}
