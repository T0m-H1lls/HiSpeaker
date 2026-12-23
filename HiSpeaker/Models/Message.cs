using System.Collections.Generic;

namespace HiSpeaker.Models;

public class Message
{
    public List<Message> Messages { get; set; }
    public List<User> Users { get; set; }
    public int Id { get; set; }
    public string Name { get; set; }
    
    
}