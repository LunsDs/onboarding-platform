using Microsoft.EntityFrameworkCore;
using OnboardingPlatform.Models.Entities;

namespace OnboardingPlatform.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Rdzeń
    public DbSet<User> Users { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    // Moduł 4: Panel Działu HR i Managerów
    public DbSet<OnboardingTemplate> OnboardingTemplates { get; set; }
    public DbSet<TemplateTask> TemplateTasks { get; set; }

    // Moduł 1: Portal Nowego Pracownika
    public DbSet<OnboardingProcess> OnboardingProcesses { get; set; }
    public DbSet<OnboardingTask> OnboardingTasks { get; set; }
    public DbSet<OnboardingSubtask> OnboardingSubtasks { get; set; }
    public DbSet<TaskAttachment> TaskAttachments { get; set; }

    // Moduł 2: Panel Mentora
    public DbSet<TaskComment> TaskComments { get; set; }
    public DbSet<OneOnOneMeeting> OneOnOneMeetings { get; set; }

    // Moduł 3: Grywalizacja i Odznaki
    public DbSet<MentorBadge> MentorBadges { get; set; }
    public DbSet<PointTransaction> PointTransactions { get; set; }

    // Moduł 5: Baza Wiedzy, FAQ i Słowniczek
    public DbSet<KnowledgeArticle> KnowledgeArticles { get; set; }
    public DbSet<FaqItem> FaqItems { get; set; }
    public DbSet<GlossaryTerm> GlossaryTerms { get; set; }

    // Moduł 6: Ewaluacja, Ankiety i Quizy
    public DbSet<Evaluation> Evaluations { get; set; }
    public DbSet<EvaluationQuestion> EvaluationQuestions { get; set; }
    public DbSet<EvaluationOption> EvaluationOptions { get; set; }
    public DbSet<EvaluationAssignment> EvaluationAssignments { get; set; }
    public DbSet<EvaluationAnswer> EvaluationAnswers { get; set; }
    public DbSet<MentorAssessment> MentorAssessments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Rdzeń

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => new { u.Role, u.Department });
            entity.HasIndex(u => new { u.Role, u.MentorPoints });

            entity.Property(u => u.Email).HasMaxLength(256);
            entity.Property(u => u.PasswordHash).HasMaxLength(512);
            entity.Property(u => u.FirstName).HasMaxLength(100);
            entity.Property(u => u.LastName).HasMaxLength(100);
            entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(50);
            entity.Property(u => u.Department).HasConversion<string>().HasMaxLength(50);
            entity.Property(u => u.JobTitle).HasMaxLength(120);
            entity.Property(u => u.AvatarUrl).HasMaxLength(500);
            entity.Property(u => u.TeamsLink).HasMaxLength(500);
            entity.Property(u => u.Availability).HasConversion<string>().HasMaxLength(50);
            entity.Property(u => u.MentorLevel).HasConversion<string>().HasMaxLength(50);
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasIndex(n => new { n.RecipientId, n.IsRead, n.CreatedAt });

            entity.Property(n => n.Type).HasConversion<string>().HasMaxLength(50);
            entity.Property(n => n.Title).HasMaxLength(200);
            entity.Property(n => n.Message).HasMaxLength(1000);
            entity.Property(n => n.RelatedEntityType).HasConversion<string>().HasMaxLength(50);
            entity.Property(n => n.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(n => n.Recipient)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.RecipientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasIndex(a => new { a.EntityType, a.EntityId, a.CreatedAt });
            entity.HasIndex(a => new { a.ActorId, a.CreatedAt });

            entity.Property(a => a.EntityType).HasConversion<string>().HasMaxLength(50);
            entity.Property(a => a.Action).HasConversion<string>().HasMaxLength(50);
            entity.Property(a => a.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(a => a.Actor)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(a => a.ActorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Moduł 4: Panel Działu HR i Managerów

        modelBuilder.Entity<OnboardingTemplate>(entity =>
        {
            entity.Property(t => t.Title).HasMaxLength(150);
            entity.Property(t => t.Description).HasMaxLength(1000);
            entity.Property(t => t.TargetPosition).HasMaxLength(120);
            entity.Property(t => t.Department).HasConversion<string>().HasMaxLength(50);
            entity.Property(t => t.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(t => t.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(t => t.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(t => t.CreatedBy)
                .WithMany(u => u.CreatedTemplates)
                .HasForeignKey(t => t.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TemplateTask>(entity =>
        {
            entity.HasIndex(tt => new { tt.TemplateId, tt.Stage, tt.SortOrder });

            entity.Property(tt => tt.Title).HasMaxLength(200);
            entity.Property(tt => tt.Stage).HasConversion<string>().HasMaxLength(50);
            entity.Property(tt => tt.TaskType).HasConversion<string>().HasMaxLength(50);
            entity.Property(tt => tt.Category).HasConversion<string>().HasMaxLength(50);

            entity.HasOne(tt => tt.Article)
                .WithMany(a => a.TemplateTasks)
                .HasForeignKey(tt => tt.ArticleId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Moduł 1: Portal Nowego Pracownika

        modelBuilder.Entity<OnboardingProcess>(entity =>
        {
            entity.HasIndex(p => new { p.EmployeeId, p.Status });
            entity.HasIndex(p => new { p.MainMentorId, p.Status });

            entity.Property(p => p.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(p => p.Employee)
                .WithMany(u => u.OnboardingProcesses)
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Template)
                .WithMany(t => t.OnboardingProcesses)
                .HasForeignKey(p => p.TemplateId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.MainMentor)
                .WithMany(u => u.MentoredProcesses)
                .HasForeignKey(p => p.MainMentorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.AssignedByHr)
                .WithMany(u => u.AssignedProcesses)
                .HasForeignKey(p => p.AssignedByHrId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OnboardingTask>(entity =>
        {
            entity.HasIndex(t => new { t.ProcessId, t.Stage, t.SortOrder });
            entity.HasIndex(t => new { t.AssignedMentorId, t.Status });
            entity.HasIndex(t => new { t.Status, t.DueDate });

            entity.Property(t => t.Title).HasMaxLength(200);
            entity.Property(t => t.Stage).HasConversion<string>().HasMaxLength(50);
            entity.Property(t => t.TaskType).HasConversion<string>().HasMaxLength(50);
            entity.Property(t => t.Category).HasConversion<string>().HasMaxLength(50);
            entity.Property(t => t.Status).HasConversion<string>().HasMaxLength(50);

            entity.HasOne(t => t.AssignedMentor)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.AssignedMentorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.Article)
                .WithMany(a => a.OnboardingTasks)
                .HasForeignKey(t => t.ArticleId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(t => t.VerifiedBy)
                .WithMany(u => u.VerifiedTasks)
                .HasForeignKey(t => t.VerifiedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OnboardingSubtask>(entity =>
        {
            entity.Property(s => s.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<TaskAttachment>(entity =>
        {
            entity.Property(a => a.Type).HasConversion<string>().HasMaxLength(50);
            entity.Property(a => a.FileName).HasMaxLength(255);
            entity.Property(a => a.PathOrUrl).HasMaxLength(1000);
            entity.Property(a => a.UploadedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(a => a.UploadedBy)
                .WithMany(u => u.UploadedAttachments)
                .HasForeignKey(a => a.UploadedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Moduł 2: Panel Mentora

        modelBuilder.Entity<TaskComment>(entity =>
        {
            entity.HasIndex(c => new { c.TaskId, c.CreatedAt });

            entity.Property(c => c.Type).HasConversion<string>().HasMaxLength(50);
            entity.Property(c => c.Content).HasMaxLength(1500);
            entity.Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(c => c.Author)
                .WithMany(u => u.TaskComments)
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OneOnOneMeeting>(entity =>
        {
            entity.HasIndex(m => new { m.MentorId, m.ScheduledAt });
            entity.HasIndex(m => new { m.EmployeeId, m.ScheduledAt });

            entity.Property(m => m.Frequency).HasConversion<string>().HasMaxLength(50);
            entity.Property(m => m.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(m => m.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(m => m.Mentor)
                .WithMany(u => u.MentorMeetings)
                .HasForeignKey(m => m.MentorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Employee)
                .WithMany(u => u.EmployeeMeetings)
                .HasForeignKey(m => m.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Moduł 3: Grywalizacja i Odznaki

        modelBuilder.Entity<MentorBadge>(entity =>
        {
            entity.HasIndex(b => new { b.MentorId, b.Badge }).IsUnique();

            entity.Property(b => b.Badge).HasConversion<string>().HasMaxLength(50);
            entity.Property(b => b.AwardedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(b => b.Mentor)
                .WithMany(u => u.MentorBadges)
                .HasForeignKey(b => b.MentorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PointTransaction>(entity =>
        {
            entity.HasIndex(pt => pt.IdempotencyKey).IsUnique();
            entity.HasIndex(pt => new { pt.MentorId, pt.CreatedAt });

            entity.Property(pt => pt.ActivityType).HasConversion<string>().HasMaxLength(50);
            entity.Property(pt => pt.ReferenceEntityId).HasMaxLength(64);
            entity.Property(pt => pt.IdempotencyKey).HasMaxLength(120);
            entity.Property(pt => pt.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(pt => pt.Mentor)
                .WithMany(u => u.PointTransactions)
                .HasForeignKey(pt => pt.MentorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Moduł 5: Baza Wiedzy, FAQ i Słowniczek

        modelBuilder.Entity<KnowledgeArticle>(entity =>
        {
            entity.HasIndex(a => new { a.Status, a.Category });

            entity.Property(a => a.Category).HasConversion<string>().HasMaxLength(50);
            entity.Property(a => a.Title).HasMaxLength(200);
            entity.Property(a => a.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(a => a.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(a => a.Author)
                .WithMany(u => u.AuthoredArticles)
                .HasForeignKey(a => a.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.LastModifiedBy)
                .WithMany(u => u.ModifiedArticles)
                .HasForeignKey(a => a.LastModifiedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FaqItem>(entity =>
        {
            entity.HasIndex(f => new { f.Status, f.Category, f.SortOrder });

            entity.Property(f => f.Category).HasConversion<string>().HasMaxLength(50);
            entity.Property(f => f.Question).HasMaxLength(500);
            entity.Property(f => f.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(f => f.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(f => f.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(f => f.AskedBy)
                .WithMany(u => u.AskedFaqItems)
                .HasForeignKey(f => f.AskedById)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.AnsweredBy)
                .WithMany(u => u.AnsweredFaqItems)
                .HasForeignKey(f => f.AnsweredById)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.ApprovedByHr)
                .WithMany(u => u.ApprovedFaqItems)
                .HasForeignKey(f => f.ApprovedByHrId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GlossaryTerm>(entity =>
        {
            entity.HasIndex(g => g.Term).IsUnique();

            entity.Property(g => g.Term).HasMaxLength(120);
            entity.Property(g => g.Synonyms).HasMaxLength(300);
            entity.Property(g => g.Definition).HasMaxLength(1000);
            entity.Property(g => g.UsageExample).HasMaxLength(500);
            entity.Property(g => g.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(g => g.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(g => g.Author)
                .WithMany(u => u.AuthoredGlossaryTerms)
                .HasForeignKey(g => g.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(g => g.LastModifiedBy)
                .WithMany(u => u.ModifiedGlossaryTerms)
                .HasForeignKey(g => g.LastModifiedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Moduł 6: Ewaluacja, Ankiety i Quizy

        modelBuilder.Entity<Evaluation>(entity =>
        {
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Type).HasConversion<string>().HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(e => e.CreatedBy)
                .WithMany(u => u.CreatedEvaluations)
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EvaluationQuestion>(entity =>
        {
            entity.HasIndex(q => new { q.EvaluationId, q.SortOrder });

            entity.Property(q => q.QuestionText).HasMaxLength(500);
            entity.Property(q => q.QuestionType).HasConversion<string>().HasMaxLength(50);
        });

        modelBuilder.Entity<EvaluationOption>(entity =>
        {
            entity.Property(o => o.OptionText).HasMaxLength(300);
        });

        modelBuilder.Entity<EvaluationAssignment>(entity =>
        {
            entity.HasIndex(ea => ea.SubmissionToken).IsUnique();
            entity.HasIndex(ea => new { ea.EmployeeId, ea.Status });
            entity.HasIndex(ea => new { ea.EvaluationId, ea.Status });

            entity.Property(ea => ea.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(ea => ea.ScorePercent).HasPrecision(5, 2);
            entity.Property(ea => ea.GeneralComment).HasMaxLength(1500);
            entity.Property(ea => ea.AssignedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(ea => ea.Evaluation)
                .WithMany(e => e.Assignments)
                .HasForeignKey(ea => ea.EvaluationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ea => ea.Employee)
                .WithMany(u => u.EvaluationAssignments)
                .HasForeignKey(ea => ea.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ea => ea.Process)
                .WithMany(p => p.EvaluationAssignments)
                .HasForeignKey(ea => ea.ProcessId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(ea => ea.AssignedBy)
                .WithMany(u => u.AssignedEvaluations)
                .HasForeignKey(ea => ea.AssignedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EvaluationAnswer>(entity =>
        {
            entity.HasIndex(a => new { a.AssignmentId, a.QuestionId });

            entity.Property(a => a.TextAnswer).HasMaxLength(1500);

            entity.HasOne(a => a.Question)
                .WithMany(q => q.Answers)
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.SelectedOption)
                .WithMany(o => o.SelectedInAnswers)
                .HasForeignKey(a => a.SelectedOptionId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<MentorAssessment>(entity =>
        {
            entity.HasIndex(ma => new { ma.EmployeeId, ma.AssessedAt });

            entity.Property(ma => ma.SkillArea).HasMaxLength(150);
            entity.Property(ma => ma.Readiness).HasConversion<string>().HasMaxLength(50);
            entity.Property(ma => ma.AreasForImprovement).HasMaxLength(1500);
            entity.Property(ma => ma.AssessedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(ma => ma.Employee)
                .WithMany(u => u.ReceivedAssessments)
                .HasForeignKey(ma => ma.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ma => ma.Mentor)
                .WithMany(u => u.GivenAssessments)
                .HasForeignKey(ma => ma.MentorId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
