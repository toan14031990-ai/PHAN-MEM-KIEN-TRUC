#if NETFRAMEWORK
// Bổ sung kiểu hệ thống cho .NET Framework 4.8 để dùng được record/init của C# mới.
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}
#endif
