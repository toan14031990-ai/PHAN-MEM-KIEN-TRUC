using NhaXuong.UngDung;
using Xunit;

namespace NhaXuong.Tests
{
    public class KhoiDongTruocTests
    {
        /// <summary>Lượt chạy thử lúc nạp phần mềm nuốt mọi lỗi, nên phải có test để biết nó vẫn thật sự dựng được hình.</summary>
        [Fact]
        public void DungDuocHinhXemTruoc() => Assert.True(KhoiDongTruoc.Chay() >= 5);
    }
}
