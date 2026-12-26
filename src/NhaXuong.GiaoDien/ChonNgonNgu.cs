using System;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.SongNgu;

namespace NhaXuong.GiaoDien
{
    /// <summary>Ô chọn thứ tiếng ghi kèm dưới chữ Việt, dùng chung cho bản vẽ, thuyết minh, tiến độ.</summary>
    internal static class ChonNgonNgu
    {
        private static readonly NgonNguDich[] Cac = new[] { NgonNguDich.Khong }.Concat(NgonNgu.TatCa).ToArray();

        public static ComboBox Tao(NgonNguDich dang, Action<NgonNguDich>? khiChon = null)
        {
            var o = new ComboBox { Name = "chonNgonNgu", DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
            foreach (var n in Cac) o.Items.Add(n == NgonNguDich.Khong ? NgonNgu.Ten(n) : "Việt + " + NgonNgu.Ten(n).Replace("Tiếng ", ""));
            o.SelectedIndex = Array.IndexOf(Cac, dang);
            o.SelectedIndexChanged += (_, _) => khiChon?.Invoke(Chon(o));
            return o;
        }

        public static NgonNguDich Chon(ComboBox o) => o.SelectedIndex < 0 ? NgonNguDich.Khong : Cac[o.SelectedIndex];
    }
}
