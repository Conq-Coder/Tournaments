using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Quiz
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? EndDatetime { get; set; }

    public DateTime DatePublish { get; set; }

    public Guid? CreatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<QuizVariant> QuizVariants { get; set; } = new List<QuizVariant>();

    public virtual ICollection<QuizVote> QuizVotes { get; set; } = new List<QuizVote>();
}
