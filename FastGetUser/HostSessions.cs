namespace FastGetUser;

public class HostSessions
{
    public string Hostname { get; set; }
    public string Status { get; set; }
    public List<Session> Sessions { get; set; } = [];
}