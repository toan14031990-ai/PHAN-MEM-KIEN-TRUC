#if NETSTANDARD2_0
// Bổ sung kiểu hệ thống cho netstandard2.0 để dùng được record/init của C# mới.
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

#endif
