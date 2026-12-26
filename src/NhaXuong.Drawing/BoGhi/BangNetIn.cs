using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.Drawing.BoGhi
{
    /// <summary>
    /// Bảng nét in (plot style .ctb) gán cho layout. Mặc định <see cref="TenMau"/>: in màu theo <see cref="MauNenTrang"/>, độ dày nét theo layer.
    /// Bản đen trắng để nộp hồ sơ dùng monochrome.ctb có sẵn của AutoCAD.
    /// </summary>
    public static class BangNetIn
    {
        public const string TenMau = "NX-MAU.ctb";
        public const string TenDenTrang = "monochrome.ctb";

        public static string Ten(bool denTrang) => denTrang ? TenDenTrang : TenMau;

        /// <summary>Nội dung tệp <see cref="TenMau"/>, để lớp AutoCAD chép vào thư mục Plot Styles của người dùng.</summary>
        public static byte[] TaoTepMau()
        {
            var s = new StringBuilder();
            void D(string dong) => s.Append(dong).Append('\n');
            D("description=\"In mau tren giay trang, do day net theo layer");
            D("aci_table_available=TRUE");
            D("scale_factor=1.0");
            D("apply_factor=FALSE");
            D("custom_lineweight_display_units=0");
            D("aci_table{");
            for (int i = 0; i < 255; i++) D($" {i}=\"Color_{i + 1}");
            D("}");
            D("plot_style{");
            for (int i = 0; i < 255; i++)
            {
                var (r, g, b) = MauNenTrang.Lay(i + 1);
                int mau = unchecked((int)0xC2000000) | r << 16 | g << 8 | b; // 0xC2: màu RGB
                D($" {i}{{");
                D($"  name=\"Color_{i + 1}");
                D($"  localized_name=\"Color_{i + 1}");
                D("  description=\"");
                D("  color=" + mau.ToString(CultureInfo.InvariantCulture));
                D("  mode_color=" + mau.ToString(CultureInfo.InvariantCulture));
                D("  color_policy=1");
                D("  physical_pen_number=0");
                D("  virtual_pen_number=0");
                D("  screen=100");
                D("  linepattern_size=0.5");
                D("  linetype=31");            // theo đối tượng
                D("  adaptive_linetype=FALSE"); // giữ đúng độ dài nét đứt, không co giãn theo từng đoạn
                D("  lineweight=0");           // theo đối tượng
                D("  fill_style=73");
                D("  end_style=4");
                D("  join_style=5");
                D(" }");
            }
            D("}");
            D("custom_lineweight_table{");
            var day = new[] { 0, 0.05, 0.09, 0.10, 0.13, 0.15, 0.18, 0.20, 0.25, 0.30, 0.35, 0.40, 0.45, 0.50, 0.53, 0.60, 0.65, 0.70, 0.80, 0.90, 1.00, 1.06, 1.20, 1.40, 1.58, 2.00, 2.11 };
            for (int i = 0; i < day.Length; i++) D($" {i}={day[i].ToString("0.00", CultureInfo.InvariantCulture)}");
            D("}");
            s.Append('\0');
            return Nen(Encoding.ASCII.GetBytes(s.ToString()));
        }

        /// <summary>Đóng gói theo khuôn tệp PIA của Autodesk: đầu tệp 48 byte, Adler-32 của phần nén, cỡ trước và sau khi nén, rồi dữ liệu zlib.</summary>
        private static byte[] Nen(byte[] nd)
        {
            using var z = new MemoryStream();
            z.WriteByte(0x78); z.WriteByte(0x9C);
            using (var d = new DeflateStream(z, CompressionLevel.Optimal, leaveOpen: true)) d.Write(nd, 0, nd.Length);
            uint a = Adler32(nd);
            foreach (int dich in new[] { 24, 16, 8, 0 }) z.WriteByte((byte)(a >> dich));
            var than = z.ToArray();
            using var ra = new MemoryStream();
            using var w = new BinaryWriter(ra);
            w.Write(Encoding.ASCII.GetBytes("PIAFILEVERSION_2.0,CTBVER1,compress\r\npmzlibcodec"));
            w.Write(Adler32(than)); w.Write((uint)nd.Length); w.Write((uint)than.Length);
            w.Write(than);
            w.Flush();
            return ra.ToArray();
        }

        private static uint Adler32(byte[] nd)
        {
            uint a = 1, b = 0;
            foreach (var x in nd) { a = (a + x) % 65521; b = (b + a) % 65521; }
            return b << 16 | a;
        }
    }
}
