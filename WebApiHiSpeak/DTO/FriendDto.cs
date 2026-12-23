using WebApiHiSpeak.Entities;

namespace WebApiHiSpeak.DTO;

public class FriendDto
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