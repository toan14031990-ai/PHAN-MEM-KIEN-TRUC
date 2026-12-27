using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace NhaXuong.Core.ThuyetMinh
{
    /// <summary>Ghi <see cref="HinhVe"/> thành EMF (đặc tả MS-EMF) để chèn vào Word: hình vẫn là nét và chữ, sửa được trong Word, không cần thư viện ảnh.
    /// Thiết bị khai 100 điểm mỗi mm nên toạ độ trong tệp là phần trăm mm.</summary>
    public static class GhiEmf
    {
        private const int DiemMoiMm = 100;
        private const uint ButRong = 0x80000008, CoRong = 0x80000005, PhongMay = 0x8000000D;

        private static int Mau(int rgb) => ((rgb & 0xFF) << 16) | (rgb & 0xFF00) | ((rgb >> 16) & 0xFF);
        private static int D(double mm) => (int)Math.Round(mm * DiemMoiMm);

        public static byte[] Ghi(HinhVe h)
        {
            using var ms = new MemoryStream();
            using var w = new BinaryWriter(ms);
            int soLenh = 0, soDoiTuong = 1;
            void Lenh(uint loai, Action<BinaryWriter> than)
            {
                using var m2 = new MemoryStream();
                using (var w2 = new BinaryWriter(m2, Encoding.Unicode, true)) than(w2);
                while (m2.Length % 4 != 0) m2.WriteByte(0);
                w.Write(loai); w.Write((uint)(8 + m2.Length)); w.Write(m2.ToArray());
                soLenh++;
            }
            void Chon(uint so) => Lenh(37, x => x.Write(so));

            w.Write(new byte[108]);
            soLenh++;
            Lenh(17, x => x.Write(8));                                             // MM_ANISOTROPIC
            Lenh(10, x => { x.Write(0); x.Write(0); });
            Lenh(9, x => { x.Write(D(h.Rong)); x.Write(D(h.Cao)); });
            Lenh(12, x => { x.Write(0); x.Write(0); });
            Lenh(11, x => { x.Write(D(h.Rong)); x.Write(D(h.Cao)); });
            Lenh(18, x => x.Write(1));                                             // nền chữ trong suốt

            // Mỗi bút, cọ, phông tạo một lần rồi dùng lại: mô hình không gian có hàng nghìn thanh.
            var doiTuong = new Dictionary<string, uint>();
            uint Tao(string khoa, uint loai, Action<BinaryWriter> than)
            {
                if (doiTuong.TryGetValue(khoa, out var so)) return so;
                so = (uint)soDoiTuong++;
                Lenh(loai, x => { x.Write(so); than(x); });
                return doiTuong[khoa] = so;
            }
            uint But(PhanTuHinh p) => p.MauNet is not { } m ? ButRong : Tao($"b{m}/{D(p.DayNet)}", 95, x =>
            {
                // Bút hình học: LibreOffice bỏ qua bề dày của bút thường.
                x.Write(0); x.Write(0); x.Write(0); x.Write(0);
                x.Write(0x00010000); x.Write(Math.Max(1, D(p.DayNet))); x.Write(0); x.Write(Mau(m)); x.Write(0); x.Write(0);
            });
            uint Co(PhanTuHinh p) => p.MauTo is not { } m ? CoRong : Tao($"c{m}", 39, x => { x.Write(0); x.Write(Mau(m)); x.Write(0); });
            uint Phong(PhanTuHinh p) => Tao($"f{p.CoChu}/{p.Dam}", 82, x =>
            {
                x.Write(-D(p.CoChu * HinhVe.MmMoiPt)); x.Write(0); x.Write(0); x.Write(0); x.Write(p.Dam ? 700 : 400);
                x.Write((byte)0); x.Write((byte)0); x.Write((byte)0); x.Write((byte)1);  // DEFAULT_CHARSET
                x.Write((byte)0); x.Write((byte)0); x.Write((byte)0); x.Write((byte)0);
                x.Write(Encoding.Unicode.GetBytes("Arial".PadRight(32, '\0')));
                x.Write(new byte[320 - 92]);                                       // phần còn lại của LogFontPanose
            });

            uint butDang = 0, coDang = 0, phongDang = 0; int mauDang = -1; int canhDang = -1;
            foreach (var p in h.PhanTu)
            {
                if (p.Chu is { } chu)
                {
                    if (chu.Length == 0) continue;
                    uint f = Phong(p);
                    if (f != phongDang) { Chon(f); phongDang = f; }
                    if (mauDang != (p.MauNet ?? 0)) { mauDang = p.MauNet ?? 0; int m = Mau(mauDang); Lenh(24, x => x.Write(m)); }
                    int canh = 24 | (p.Canh == CanhChu.Giua ? 6 : p.Canh == CanhChu.Phai ? 2 : 0); // theo đường chân chữ
                    if (canh != canhDang) { canhDang = canh; Lenh(22, x => x.Write(canh)); }
                    int cx = D(p.Diem[0].X), cy = D(p.Diem[0].Y + 0.36 * p.CoChu * HinhVe.MmMoiPt);
                    int dem = chu.Length, offDx = 76 + (dem * 2 + 3) / 4 * 4;
                    Lenh(84, x =>
                    {
                        x.Write(0); x.Write(0); x.Write(-1); x.Write(-1);          // khung bao rỗng: trình đọc tự tính
                        x.Write(1); x.Write(1f); x.Write(1f);
                        x.Write(cx); x.Write(cy); x.Write(dem); x.Write(76); x.Write(0);
                        x.Write(0); x.Write(0); x.Write(-1); x.Write(-1);
                        x.Write(offDx);
                        x.Write(Encoding.Unicode.GetBytes(chu));
                        if (dem % 2 == 1) x.Write((short)0);
                        foreach (char c in chu) x.Write(D(HinhVe.RongKyTu(c, p.Dam) * p.CoChu * HinhVe.MmMoiPt));
                    });
                    continue;
                }
                uint b = But(p), co = Co(p);
                if (b != butDang) { Chon(b); butDang = b; }
                if (p.Kin && co != coDang) { Chon(co); coDang = co; }
                var d = p.Diem.Select(q => (X: D(q.X), Y: D(q.Y))).ToList();
                Lenh(p.Kin ? 3u : 4u, x =>
                {
                    x.Write(d.Min(q => q.X)); x.Write(d.Min(q => q.Y)); x.Write(d.Max(q => q.X)); x.Write(d.Max(q => q.Y));
                    x.Write(d.Count);
                    foreach (var (dx, dy) in d) { x.Write(dx); x.Write(dy); }
                });
            }
            Chon(ButRong); Chon(CoRong); Chon(PhongMay);
            foreach (var so in doiTuong.Values) Lenh(40, x => x.Write(so));
            Lenh(14, x => { x.Write(0); x.Write(0); x.Write(20); });

            w.Flush();
            int dai = (int)ms.Length;
            ms.Position = 0;
            w.Write(1); w.Write(108);
            w.Write(0); w.Write(0); w.Write(D(h.Rong)); w.Write(D(h.Cao));
            w.Write(0); w.Write(0); w.Write(D(h.Rong)); w.Write(D(h.Cao));         // khung hình, phần trăm mm
            w.Write(0x464D4520); w.Write(0x00010000); w.Write(dai); w.Write(soLenh);
            w.Write((ushort)soDoiTuong); w.Write((ushort)0); w.Write(0); w.Write(0); w.Write(0);
            w.Write(210 * DiemMoiMm); w.Write(297 * DiemMoiMm); w.Write(210); w.Write(297);
            w.Write(0); w.Write(0); w.Write(0); w.Write(210000); w.Write(297000);
            w.Flush();
            return ms.ToArray();
        }
    }
}
