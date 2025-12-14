using System.Runtime.InteropServices;

namespace FastGetUser;

public partial class PInvoke
{
    [LibraryImport("wtsapi32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool WTSEnumerateSessionsW(
        IntPtr hServer,
        int reserved,
        int version,
        out IntPtr ppSessionInfo,
        out int pCount
    );

    [LibraryImport("wtsapi32.dll")]
    public static partial void WTSFreeMemory(IntPtr pMemory);

    [DllImport("wtsapi32.dll", SetLastError = true)]
    public static extern bool WTSQuerySessionInformation(
        IntPtr hServer,
        int sessionId,
        WtsInfoClass wtsInfoClass,
        out IntPtr ppBuffer,
        out int pBytesReturned
    );

    [DllImport("wtsapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern IntPtr WTSOpenServer(string pServerName);

    [LibraryImport("wtsapi32.dll")]
    public static partial void WTSCloseServer(IntPtr hServer);
}