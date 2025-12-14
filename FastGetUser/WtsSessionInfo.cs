using System.Runtime.InteropServices;

namespace FastGetUser;

[StructLayout(LayoutKind.Sequential)]
internal struct WtsSessionInfo
{
    public int SessionID;
    [MarshalAs(UnmanagedType.LPStr)] public string pWinStationName;
    public WtsConnectStateClass State;
}