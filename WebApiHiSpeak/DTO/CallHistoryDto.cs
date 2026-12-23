using WebApiHiSpeak.Entities;

namespace WebApiHiSpeak.DTO;

public class CallHistoryDto
{
    public int Id { get; set; }

    public int UserCallOneId { get; set; }

    public int UserCallTwoId { get; set; }

    public DateTime DateStartCall { get; set; }

    public int StatusId { get; set; }

    public virtual StatusCall Status { get; set; } = null!;

    public virtual User UserCallOne { get; set; } = null!;

    public virtual User UserCallTwo { get; set; } = null!;
}