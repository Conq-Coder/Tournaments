using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Event
{
    public Guid Id { get; set; }

    public DateTime StartDatetime { get; set; }

    public DateTime FinishDatetime { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? OrganizeName { get; set; }

    public string MembersType { get; set; } = null!;

    public string EventType { get; set; } = null!;

    public DateTime DatePublish { get; set; }

    public Guid? CreatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<EventImage> EventImages { get; set; } = new List<EventImage>();

    public virtual ICollection<EventParticipant> EventParticipants { get; set; } = new List<EventParticipant>();

    public virtual ICollection<EventTeam> EventTeams { get; set; } = new List<EventTeam>();
}
