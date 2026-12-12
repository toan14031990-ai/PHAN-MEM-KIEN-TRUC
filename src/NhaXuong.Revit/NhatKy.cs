using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NhaXuong.Revit
{
    /// <summary>Nhật ký dựng: đếm phần tử theo nhóm / cách dựng, lỗi, ghi chú; ghi ra tệp cạnh mô hình.</summary>
    public sealed class NhatKy
    {
        private readonly List<string> _dong = new();
        private readonly Dictionary<string, int> _dem = new();
        private readonly Dictionary<string, List<string>> _loi = new();

        public void Ghi(string s) => _dong.Add(s);
        public void Dem(string nhom, int n = 1) { _dem.TryGetValue(nhom, out var c); _dem[nhom] = c + n; }
        public int SoLoi => _loi.Values.Sum(v => v.Count);
        public int Dem(string nhom) => _dem.TryGetValue(nhom, out var c) ? c : 0;

        public void Loi(string nhom, string chiTiet)
        {
            if (!_loi.TryGetValue(nhom, out var ds)) _loi[nhom] = ds = new List<string>();
            ds.Add(chiTiet);
        }

        public string TomTat()
        {
            var sb = new StringBuilder();
            foreach (var kv in _dem.OrderBy(k => k.Key)) sb.AppendLine($"  {kv.Key}: {kv.Value}");
            if (_loi.Count > 0)
            {
                sb.AppendLine($"Lỗi: {SoLoi}");
                foreach (var kv in _loi) sb.AppendLine($"  {kv.Key}: {kv.Value.Count} (vd: {kv.Value[0]})");
            }
            return sb.ToString();
        }

        public string ToanBo()
        {
            var sb = new StringBuilder();
            foreach (var d in _dong) sb.AppendLine(d);
            sb.AppendLine();
            sb.AppendLine("TỔNG HỢP");
            sb.Append(TomTat());
            if (_loi.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("CHI TIẾT LỖI");
                foreach (var kv in _loi) foreach (var x in kv.Value) sb.AppendLine($"  [{kv.Key}] {x}");
            }
            return sb.ToString();
        }
    }
}
