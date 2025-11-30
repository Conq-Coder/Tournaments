using System;
using System.Collections.Generic;

namespace Domain.Models;
public partial class EventTeam
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public string CommandName { get; set; } = null!;

    public int? Place { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual ICollection<EventTeamMember> EventTeamMembers { get; set; } = new List<EventTeamMember>();
}
