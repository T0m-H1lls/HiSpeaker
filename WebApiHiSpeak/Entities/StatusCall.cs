using System;
using System.Collections.Generic;

namespace WebApiHiSpeak.Entities;

public partial class StatusCall
{
    
    public int Id { get; set; }

    public string? StatusName { get; set; }

    public virtual ICollection<CallHistory> CallHistories { get; set; } = new List<CallHistory>();
    
}
