namespace WebApiHiSpeak.DTO;

public class HeartbeatDto
{
    public int UserId  { get; set; } 
    public DateTime LastSeen { get; set; }
    public string PublicIp { get; set; }
    public int UdpPort { get; set; }
    
}