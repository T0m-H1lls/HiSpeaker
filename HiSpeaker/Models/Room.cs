using System.Collections.Generic;

namespace HiSpeaker.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string PasswordHash { get; set; }
    
    public List<User> Users { get; set; }
    
}