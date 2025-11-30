using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class QuizVote
{
    public Guid Id { get; set; }

    public Guid QuizId { get; set; }

    public Guid VariantId { get; set; }

    public Guid UserId { get; set; }

    public DateTime VotedAt { get; set; }

    public virtual Quiz Quiz { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual QuizVariant Variant { get; set; } = null!;
}
