using System;
using System.Collections.Generic;

namespace Domain.Models;
public partial class EventParticipant
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public Guid UserId { get; set; }

    public int? Place { get; set; }

    public DateTime JoinedAt { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
