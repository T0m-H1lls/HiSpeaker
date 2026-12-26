namespace WebApiHiSpeak.DTO;

public class HeartbeatDto
{
    
    public DateTime LastSeen { get; set; }
    public string PublicIp { get; set; }
    public int UdpPort { get; set; }
    
}