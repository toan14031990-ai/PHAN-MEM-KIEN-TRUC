using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace NhaXuong.Ifc
{
    /// <summary>Tham chiếu tới một thực thể STEP (#n).</summary>
    public readonly struct R
    {
        public readonly int Id;
        public R(int id) { Id = id; }
        public override string ToString() => "#" + Id.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Giá trị liệt kê STEP (.BEAM.).</summary>
    public readonly struct E
    {
        public readonly string Ten;
        public E(string ten) { Ten = ten; }
        public override string ToString() => "." + Ten + ".";
    }

    /// <summary>Đoạn STEP ghi nguyên văn (giá trị có kiểu như IFCLABEL('x'), dấu * thuộc tính dẫn xuất).</summary>
    public readonly struct Tho
    {
        public readonly string Chu;
        public Tho(string chu) { Chu = chu; }
        public override string ToString() => Chu;
        public static readonly Tho Sao = new("*");
    }

    /// <summary>Bộ ghi tệp STEP (ISO 10303-21) tối thiểu cho IFC: đánh số thực thể, mã hoá chuỗi (tiếng Việt → \X2\), số thực, danh sách.</summary>
    public sealed class BoGhiStep
    {
        private readonly List<string> _dong = new();
        private int _id;

        public int SoThucThe => _id;

        public R Them(string kieu, params object?[] thamSo)
        {
            var sb = new StringBuilder();
            sb.Append('#').Append(++_id).Append('=').Append(kieu).Append('(');
            for (int i = 0; i < thamSo.Length; i++)
            {
                if (i > 0) sb.Append(',');
                GhiGiaTri(sb, thamSo[i]);
            }
            sb.Append(");");
            _dong.Add(sb.ToString());
            return new R(_id);
        }

        public static string So(double v)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) throw new ArgumentException("Giá trị số không hợp lệ khi ghi IFC.");
            if (Math.Abs(v) < 1e-9) v = 0;
            return v.ToString("0.0#########", CultureInfo.InvariantCulture);
        }

        public static void GhiGiaTri(StringBuilder sb, object? o)
        {
            switch (o)
            {
                case null: sb.Append('$'); break;
                case R r: sb.Append(r); break;
                case E e: sb.Append(e); break;
                case Tho t: sb.Append(t.Chu); break;
                case string s: sb.Append(Chuoi(s)); break;
                case bool b: sb.Append(b ? ".T." : ".F."); break;
                case int i: sb.Append(i.ToString(CultureInfo.InvariantCulture)); break;
                case long l: sb.Append(l.ToString(CultureInfo.InvariantCulture)); break;
                case double d: sb.Append(So(d)); break;
                case IEnumerable ds:
                    sb.Append('(');
                    bool dau = true;
                    foreach (var x in ds) { if (!dau) sb.Append(','); dau = false; GhiGiaTri(sb, x); }
                    sb.Append(')');
                    break;
                default: throw new ArgumentException($"Kiểu không ghi được STEP: {o.GetType().Name}");
            }
        }

        /// <summary>Chuỗi STEP: ' → '', \ → \\, ký tự ngoài ASCII in được → \X2\hhhh…\X0\ (UTF-16).</summary>
        public static string Chuoi(string s)
        {
            var sb = new StringBuilder("'");
            int i = 0;
            while (i < s.Length)
            {
                char c = s[i];
                if (c >= 0x20 && c <= 0x7E)
                {
                    if (c == '\'') sb.Append("''");
                    else if (c == '\\') sb.Append("\\\\");
                    else sb.Append(c);
                    i++;
                    continue;
                }
                sb.Append("\\X2\\");
                while (i < s.Length && !(s[i] >= 0x20 && s[i] <= 0x7E))
                {
                    sb.Append(((int)s[i]).ToString("X4", CultureInfo.InvariantCulture));
                    i++;
                }
                sb.Append("\\X0\\");
            }
            return sb.Append('\'').ToString();
        }

        public static Tho CoKieu(string kieu, object? giaTri)
        {
            var sb = new StringBuilder(kieu).Append('(');
            GhiGiaTri(sb, giaTri);
            return new Tho(sb.Append(')').ToString());
        }

        public string TaoTep(string tenTep, string thoiGian, string tacGia, string toChuc, string ungDung, string moTaView)
        {
            var sb = new StringBuilder();
            sb.Append("ISO-10303-21;\nHEADER;\n");
            sb.Append("FILE_DESCRIPTION((").Append(Chuoi(moTaView)).Append("),'2;1');\n");
            sb.Append("FILE_NAME(").Append(Chuoi(tenTep)).Append(',').Append(Chuoi(thoiGian)).Append(",(").Append(Chuoi(tacGia)).Append("),(")
              .Append(Chuoi(toChuc)).Append("),").Append(Chuoi(ungDung)).Append(',').Append(Chuoi(ungDung)).Append(",'');\n");
            sb.Append("FILE_SCHEMA(('IFC4'));\nENDSEC;\nDATA;\n");
            foreach (var d in _dong) sb.Append(d).Append('\n');
            sb.Append("ENDSEC;\nEND-ISO-10303-21;\n");
            return sb.ToString();
        }

        private const string KyTu64 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz_$";

        /// <summary>GlobalId IFC (22 ký tự base64 IFC) tất định từ khoá: cùng công trình + cùng mã phần tử → cùng GlobalId giữa các lần xuất.</summary>
        public static string GlobalId(string khoa)
        {
            byte[] b;
            using (var md5 = MD5.Create()) b = md5.ComputeHash(Encoding.UTF8.GetBytes(khoa));
            // UUID phiên bản 3 (băm tên) để đúng dạng GUID.
            b[6] = (byte)((b[6] & 0x0F) | 0x30);
            b[8] = (byte)((b[8] & 0x3F) | 0x80);
            return NenGuid(b);
        }

        /// <summary>Nén 16 byte GUID thành 22 ký tự theo quy ước IFC (byte đầu → 2 ký tự, 5 nhóm 3 byte → 4 ký tự).</summary>
        public static string NenGuid(byte[] b)
        {
            var sb = new StringBuilder(22);
            void B64(long v, int n) { var t = new char[n]; for (int i = n - 1; i >= 0; i--) { t[i] = KyTu64[(int)(v % 64)]; v /= 64; } sb.Append(t); }
            B64(b[0], 2);
            for (int i = 1; i < 16; i += 3) B64(((long)b[i] << 16) | ((long)b[i + 1] << 8) | b[i + 2], 4);
            return sb.ToString();
        }
    }
}
