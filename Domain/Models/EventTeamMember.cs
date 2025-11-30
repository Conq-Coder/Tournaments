using System;
using System.Collections.Generic;

namespace Domain.Models;
public partial class EventTeamMember
{
    public Guid Id { get; set; }

    public Guid TeamId { get; set; }

    public Guid UserId { get; set; }

    public DateTime JoinedAt { get; set; }

    public virtual EventTeam Team { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
