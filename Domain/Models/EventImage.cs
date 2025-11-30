using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class EventImage
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public string Path { get; set; } = null!;

    public int SortOrder { get; set; }

    public virtual Event Event { get; set; } = null!;
}
