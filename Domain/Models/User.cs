using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? AvatarPath { get; set; }

    public string? GroupName { get; set; }

    public string Role { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<EventParticipant> EventParticipants { get; set; } = new List<EventParticipant>();

    public virtual ICollection<EventTeamMember> EventTeamMembers { get; set; } = new List<EventTeamMember>();

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual Group? GroupNameNavigation { get; set; }

    public virtual ICollection<QuizVote> QuizVotes { get; set; } = new List<QuizVote>();

    public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
