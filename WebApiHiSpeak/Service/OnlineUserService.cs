using System.Collections.Concurrent;
using System.Runtime.InteropServices.JavaScript;
using WebApiHiSpeak.DTO;

namespace WebApiHiSpeak.Service;

public class OnlineUserService
{

    private readonly ConcurrentDictionary<int, HeartbeatDto> _userOnline = new ();

    public void UpdateHandler(int userId, string publicIp, int udpPort)
    {
        _userOnline[userId] = new HeartbeatDto()
        {
            PublicIp = publicIp,
            UdpPort = udpPort,
            LastSeen = DateTime.UtcNow
        };
    }

    public bool IsOnline(int userId)
    {
        if (_userOnline.TryGetValue(userId, out var userOnline))
        {
            return (DateTime.UtcNow - userOnline.LastSeen).TotalMinutes < 30;
        }
        return false;
    }

    public HeartbeatDto? GetUserInfo(int userId)
    {
        _userOnline.TryGetValue(userId, out var userOnline);
        return userOnline;
    }



}