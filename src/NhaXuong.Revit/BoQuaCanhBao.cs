using Autodesk.Revit.DB;

namespace NhaXuong.Revit
{
    /// <summary>Xử lý cảnh báo khi commit: xoá cảnh báo (dầm chồng, tường chồng…) để không hiện hàng nghìn hộp thoại; lỗi có cách giải thì giải theo mặc định.</summary>
    internal sealed class BoQuaCanhBao : IFailuresPreprocessor
    {
        public int SoCanhBao { get; private set; }

        public FailureProcessingResult PreprocessFailures(FailuresAccessor a)
        {
            bool daGiai = false;
            foreach (var f in a.GetFailureMessages())
            {
                if (f.GetSeverity() == FailureSeverity.Warning) { a.DeleteWarning(f); SoCanhBao++; }
                else if (f.HasResolutions()) { a.ResolveFailure(f); daGiai = true; }
            }
            return daGiai ? FailureProcessingResult.ProceedWithCommit : FailureProcessingResult.Continue;
        }

        public static Transaction Tao(Document doc, string ten, out BoQuaCanhBao bq)
        {
            var t = new Transaction(doc, ten);
            var o = t.GetFailureHandlingOptions();
            bq = new BoQuaCanhBao();
            o.SetFailuresPreprocessor(bq);
            o.SetClearAfterRollback(true);
            t.SetFailureHandlingOptions(o);
            return t;
        }
    }
}
