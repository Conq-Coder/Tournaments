using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class QuizVariant
{
    public Guid Id { get; set; }

    public Guid QuizId { get; set; }

    public string Value { get; set; } = null!;

    public string RenderText { get; set; } = null!;

    public int CurrentVotes { get; set; }

    public virtual Quiz Quiz { get; set; } = null!;

    public virtual ICollection<QuizVote> QuizVotes { get; set; } = new List<QuizVote>();
}
