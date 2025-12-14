using System.Runtime.InteropServices;

namespace FastGetUser;

using static PInvoke;

public class GetSessions
{
    private static string? GetSessionInfo(IntPtr server, int sessionId, WtsInfoClass infoClass)
    {
        if (!WTSQuerySessionInformation(server, sessionId, infoClass, out var buffer, out _) ||
            buffer == IntPtr.Zero) return "";
        var str = Marshal.PtrToStringAnsi(buffer);
        WTSFreeMemory(buffer);
        return str;
    }

    public static Task<HostSessions> ListSessions(string computerName)
    {
        
        return Task.Run(() =>
        {
            var server = computerName.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                ? IntPtr.Zero
                : WTSOpenServer(computerName);
            var result = new HostSessions
            {
                Hostname = computerName
            };
            try
            {
                if (!WTSEnumerateSessionsW(server, 0, 1, out var ppSessionInfo, out var count))
                {
                    result.Sessions = [];
                    result.Status = "Failure";
                    return result;
                }

                result.Status = "Success";
                var dataSize = Marshal.SizeOf<WtsSessionInfo>();

                for (var i = 0; i < count; i++)
                {
                    var current = new IntPtr(ppSessionInfo.ToInt64() + i * dataSize);
                    var si = Marshal.PtrToStructure<WtsSessionInfo>(current);

                    var user = GetSessionInfo(server, si.SessionID, WtsInfoClass.WtsUserName);
                    var domain = GetSessionInfo(server, si.SessionID, WtsInfoClass.WtsDomainName);

                    if (string.IsNullOrEmpty(user)) continue;
                    result.Sessions.Add(new Session
                        { Id = si.SessionID, State = si.State.ToString(), Username = user, Domain = domain ?? "" });
                    //$"{computerName,-15} | {si.SessionID,3} | {domain}\\{user,-20} | {si.State,-12} | {si.pWinStationName}";
                }

                WTSFreeMemory(ppSessionInfo);
            }
            finally
            {
                if (server != IntPtr.Zero)
                    WTSCloseServer(server);
            }

            return result;
        });
    }
}