using System;
using System.Collections.Generic;
using Domain.Models;
using Microsoft.EntityFrameworkCore;



namespace  Infrastructure.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<EventImage> EventImages { get; set; }

    public virtual DbSet<EventParticipant> EventParticipants { get; set; }

    public virtual DbSet<EventTeam> EventTeams { get; set; }

    public virtual DbSet<EventTeamMember> EventTeamMembers { get; set; }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<Quiz> Quizzes { get; set; }

    public virtual DbSet<QuizVariant> QuizVariants { get; set; }

    public virtual DbSet<QuizVote> QuizVotes { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=Tournaments;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__events__3213E83F728C3827");

            entity.ToTable("events");

            entity.HasIndex(e => e.DatePublish, "ix_events_date_publish");

            entity.HasIndex(e => e.Name, "ix_events_name");

            entity.HasIndex(e => new { e.StartDatetime, e.FinishDatetime }, "ix_events_start_finish");

            entity.HasIndex(e => e.EventType, "ix_events_type");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.DatePublish)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("date_publish");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.EventType)
                .HasMaxLength(30)
                .HasColumnName("event_type");
            entity.Property(e => e.FinishDatetime)
                .HasColumnType("datetime")
                .HasColumnName("finish_datetime");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.MembersType)
                .HasMaxLength(20)
                .HasColumnName("members_type");
            entity.Property(e => e.Name)
                .HasMaxLength(300)
                .HasColumnName("name");
            entity.Property(e => e.OrganizeName)
                .HasMaxLength(300)
                .HasColumnName("organize_name");
            entity.Property(e => e.StartDatetime)
                .HasColumnType("datetime")
                .HasColumnName("start_datetime");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Events)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_events_created_by");
        });

        modelBuilder.Entity<EventImage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__event_im__3213E83FFA096177");

            entity.ToTable("event_images");

            entity.HasIndex(e => e.EventId, "ix_eventimages_eventid");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.Path)
                .HasMaxLength(1024)
                .HasColumnName("path");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");

            entity.HasOne(d => d.Event).WithMany(p => p.EventImages)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("fk_eventimages_event");
        });

        modelBuilder.Entity<EventParticipant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__event_pa__3213E83F93C5D139");

            entity.ToTable("event_participants");

            entity.HasIndex(e => e.EventId, "ix_event_participants_eventid");

            entity.HasIndex(e => e.UserId, "ix_event_participants_userid");

            entity.HasIndex(e => new { e.EventId, e.UserId }, "ux_participant_event_user").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("joined_at");
            entity.Property(e => e.Place).HasColumnName("place");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Event).WithMany(p => p.EventParticipants)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("fk_participants_event");

            entity.HasOne(d => d.User).WithMany(p => p.EventParticipants)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_participants_user");
        });

        modelBuilder.Entity<EventTeam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__event_te__3213E83FDA6DB7E3");

            entity.ToTable("event_teams");

            entity.HasIndex(e => e.EventId, "ix_event_teams_eventid");

            entity.HasIndex(e => new { e.EventId, e.CommandName }, "ux_team_event_command").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.CommandName)
                .HasMaxLength(300)
                .HasColumnName("command_name");
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.Place).HasColumnName("place");

            entity.HasOne(d => d.Event).WithMany(p => p.EventTeams)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("fk_teams_event");
        });

        modelBuilder.Entity<EventTeamMember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__event_te__3213E83FD95F5325");

            entity.ToTable("event_team_members");

            entity.HasIndex(e => e.TeamId, "ix_team_members_teamid");

            entity.HasIndex(e => e.UserId, "ix_team_members_userid");

            entity.HasIndex(e => new { e.TeamId, e.UserId }, "ux_team_user").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("joined_at");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Team).WithMany(p => p.EventTeamMembers)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("fk_team_member_team");

            entity.HasOne(d => d.User).WithMany(p => p.EventTeamMembers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_team_member_user");
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PK__groups__72E12F1AF60D7AB5");

            entity.ToTable("groups");

            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__quizzes__3213E83F9945B14E");

            entity.ToTable("quizzes");

            entity.HasIndex(e => e.DatePublish, "ix_quizzes_date_publish");

            entity.HasIndex(e => e.Name, "ix_quizzes_name");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.DatePublish)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("date_publish");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.EndDatetime)
                .HasColumnType("datetime")
                .HasColumnName("end_datetime");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(300)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Quizzes)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_quiz_created_by");
        });

        modelBuilder.Entity<QuizVariant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__quiz_var__3213E83F6E9D554C");

            entity.ToTable("quiz_variants");

            entity.HasIndex(e => e.QuizId, "ix_quiz_variants_quizid");

            entity.HasIndex(e => new { e.QuizId, e.Value }, "ux_variant_unique_per_quiz").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.CurrentVotes).HasColumnName("current_votes");
            entity.Property(e => e.QuizId).HasColumnName("quiz_id");
            entity.Property(e => e.RenderText)
                .HasMaxLength(500)
                .HasColumnName("render_text");
            entity.Property(e => e.Value)
                .HasMaxLength(200)
                .HasColumnName("value");

            entity.HasOne(d => d.Quiz).WithMany(p => p.QuizVariants)
                .HasForeignKey(d => d.QuizId)
                .HasConstraintName("fk_variant_quiz");
        });

        modelBuilder.Entity<QuizVote>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__quiz_vot__3213E83FFC087493");

            entity.ToTable("quiz_votes");

            entity.HasIndex(e => e.QuizId, "ix_quiz_votes_quizid");

            entity.HasIndex(e => e.UserId, "ix_quiz_votes_userid");

            entity.HasIndex(e => new { e.QuizId, e.UserId }, "ux_vote_user_unique_quiz").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.QuizId).HasColumnName("quiz_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.VariantId).HasColumnName("variant_id");
            entity.Property(e => e.VotedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("voted_at");

            entity.HasOne(d => d.Quiz).WithMany(p => p.QuizVotes)
                .HasForeignKey(d => d.QuizId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vote_quiz");

            entity.HasOne(d => d.User).WithMany(p => p.QuizVotes)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vote_user");

            entity.HasOne(d => d.Variant).WithMany(p => p.QuizVotes)
                .HasForeignKey(d => d.VariantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vote_variant");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__refresh___3213E83F681B20E4");

            entity.ToTable("refresh_tokens");

            entity.HasIndex(e => e.Token, "UQ__refresh___CA90DA7A8F96D569").IsUnique();

            entity.HasIndex(e => e.ExpiresAt, "ix_refresh_expires_at");

            entity.HasIndex(e => e.UserId, "ix_refresh_user");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpiresAt)
                .HasColumnType("datetime")
                .HasColumnName("expires_at");
            entity.Property(e => e.Revoked).HasColumnName("revoked");
            entity.Property(e => e.Token)
                .HasMaxLength(512)
                .HasColumnName("token");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_refresh_user");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__users__3213E83FA3BB8433");

            entity.ToTable("users");

            entity.HasIndex(e => e.Login, "UQ__users__7838F272A72C2DC3").IsUnique();

            entity.HasIndex(e => e.GroupName, "ix_users_group_name");

            entity.HasIndex(e => e.Name, "ix_users_name");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("id");
            entity.Property(e => e.AvatarPath)
                .HasMaxLength(1024)
                .HasColumnName("avatar_path");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.GroupName)
                .HasMaxLength(100)
                .HasColumnName("group_name");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Login)
                .HasMaxLength(150)
                .HasColumnName("login");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(256)
                .HasColumnName("password_hash");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasColumnName("role");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.GroupNameNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.GroupName)
                .HasConstraintName("fk_users_groupname");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
