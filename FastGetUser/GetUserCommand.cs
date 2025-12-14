using System.Management.Automation;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace FastGetUser;

[Cmdlet(VerbsCommon.Get, "User")]
public class GetUserCommand : PSCmdlet
{
    [Parameter(
        Mandatory = true,
        Position = 0,
        ValueFromPipeline = true,
        HelpMessage = "Array of remote fqdn computer names"
    )]
    public string[] Lab { get; set; } = [];

    private List<Task<HostSessions>> _tasks = [];

    protected override void ProcessRecord()
    {
        try
        {
            _tasks = Lab.Select(CreateTask).ToList();
            Task.WaitAll(_tasks);
            foreach (var task in _tasks)
            {
                WriteObject(task.Result);
            }
        }
        catch (Exception e)
        {
            WriteError(new  ErrorRecord(e,"TaskError",ErrorCategory.NotSpecified,null));
        }
      
    }

    private static async Task<HostSessions> CreateTask(string hostname)
    {
        var addr = await ResolveByName(hostname);
        if (addr is null) return new HostSessions() { Hostname = hostname, Sessions = [], Status = "NoDnsRecord" };
        if (!await IsHostOnlineAsync(addr))
            return new HostSessions() { Hostname = hostname, Sessions = [], Status = "Offline" };
        return await GetSessions.ListSessions(hostname);
    }

    private static async Task<IPAddress?> ResolveByName(string hostname)
    {
        var ctSource = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));
        var cToken = ctSource.Token;
        try
        {
            var ipList = await Dns.GetHostAddressesAsync(hostname, AddressFamily.InterNetwork, cToken);
            return ipList[0];
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static async Task<bool> IsHostOnlineAsync(IPAddress addr)
    {
        var ping = new Ping();
        var reply = await ping.SendPingAsync(addr, 1000);
        return reply.Status == IPStatus.Success;
    }
}