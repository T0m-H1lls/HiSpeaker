using System;
using System.Collections.Generic;

namespace WebApiHiSpeak.Entities;

public partial class Friend
{
    public int Id { get; set; }

    public int UserOneId { get; set; }

    public int UserTwoId { get; set; }

    public int StatusFriendShipId { get; set; }

    public DateTime? DateFriendShip { get; set; }

    public virtual StatusFriendShip StatusFriendShip { get; set; } = null!;

    public virtual User UserOne { get; set; } = null!;

    public virtual User UserTwo { get; set; } = null!;
}
