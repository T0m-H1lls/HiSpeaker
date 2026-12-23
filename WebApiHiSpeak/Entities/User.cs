using System;
using System.Collections.Generic;

namespace WebApiHiSpeak.Entities;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? DateRegistration { get; set; }

    public virtual ICollection<CallHistory> CallHistoryUserCallOnes { get; set; } = new List<CallHistory>();

    public virtual ICollection<CallHistory> CallHistoryUserCallTwos { get; set; } = new List<CallHistory>();

    public virtual ICollection<Friend> FriendUserOnes { get; set; } = new List<Friend>();

    public virtual ICollection<Friend> FriendUserTwos { get; set; } = new List<Friend>();
}
