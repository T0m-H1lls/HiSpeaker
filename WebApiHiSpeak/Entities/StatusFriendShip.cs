using System;
using System.Collections.Generic;

namespace WebApiHiSpeak.Entities;

public partial class StatusFriendShip
{
    public int Id { get; set; }

    public string? FriendShipName { get; set; }

    public virtual ICollection<Friend> Friends { get; set; } = new List<Friend>();
}
