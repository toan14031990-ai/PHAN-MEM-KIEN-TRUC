using System.Collections.Generic;
using System.IO;
using System.Linq;
using UglyToad.PdfPig.Writer;

namespace CapPhep.TepTin
{
    /// <summary>Gộp nhiều tệp PDF thành một (để nộp trực tuyến một lần).</summary>
    public static class GopPdf
    {
        public static void Gop(IEnumerable<string> tep, string tepRa)
        {
            var ds = tep.Where(File.Exists).ToArray();
            if (ds.Length == 0) return;
            File.WriteAllBytes(tepRa, PdfMerger.Merge(ds));
        }
    }
}
