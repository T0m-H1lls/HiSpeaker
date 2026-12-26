namespace WebApiHiSpeak.DTO;

public class FriendInfoDto
{
    
    public string Username { get; set; }
    public string PublicIp { get; set; }
    public int FriendId { get; set; }
    public int UdpPort { get; set; }
    public bool IsOnline { get; set; }
}