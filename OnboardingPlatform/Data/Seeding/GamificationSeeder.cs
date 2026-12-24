using OnboardingPlatform.Models.Entities;
using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Data.Seeding;

internal static class GamificationSeeder
{
    public static void Seed(
        AppDbContext context,
        SeededUsers users,
        SeededOnboarding onboarding,
        SeededMeetings meetings,
        DateTime now)
    {
        context.MentorBadges.AddRange(
            new MentorBadge { Mentor = users.MentorMarek, Badge = BadgeType.FirstHelp, AwardedAt = now.AddDays(-30) },
            new MentorBadge { Mentor = users.MentorMarek, Badge = BadgeType.FastReviewer, AwardedAt = now.AddDays(-20) },
            new MentorBadge { Mentor = users.MentorMarek, Badge = BadgeType.ActiveMentor, AwardedAt = now.AddDays(-12) },
            new MentorBadge { Mentor = users.MentorMarek, Badge = BadgeType.OnboardingMaster, AwardedAt = now.AddDays(-5) },
            new MentorBadge { Mentor = users.MentorKasia, Badge = BadgeType.FirstHelp, AwardedAt = now.AddDays(-10) });

        context.PointTransactions.AddRange(
            new PointTransaction
            {
                Mentor = users.MentorMarek,
                ActivityType = GamificationActivityType.TaskVerified,
                Points = 25,
                ReferenceEntityId = onboarding.JanTask1.Id.ToString(),
                IdempotencyKey = $"TASK_VERIFY_{onboarding.JanTask1.Id}",
                CreatedAt = now.AddDays(-7).AddHours(6)
            },
            new PointTransaction
            {
                Mentor = users.MentorMarek,
                ActivityType = GamificationActivityType.ProblemSolved,
                Points = 30,
                ReferenceEntityId = onboarding.JanTask2.Id.ToString(),
                IdempotencyKey = $"PROBLEM_SOLVED_{onboarding.JanTask2.Id}",
                CreatedAt = now.AddDays(-6).AddHours(3)
            },
            new PointTransaction
            {
                Mentor = users.MentorMarek,
                ActivityType = GamificationActivityType.MeetingCompleted,
                Points = 20,
                ReferenceEntityId = meetings.MeetingPast.Id.ToString(),
                IdempotencyKey = $"MEETING_COMPLETED_{meetings.MeetingPast.Id}",
                CreatedAt = now.AddDays(-4)
            },
            new PointTransaction
            {
                Mentor = users.MentorMarek,
                ActivityType = GamificationActivityType.OnboardingCompleted,
                Points = 100,
                ReferenceEntityId = onboarding.ProcessJan.Id.ToString(),
                IdempotencyKey = $"ONBOARDING_COMPLETED_PREV_{users.MentorMarek.Id}",
                CreatedAt = now.AddDays(-15)
            },
            new PointTransaction
            {
                Mentor = users.MentorKasia,
                ActivityType = GamificationActivityType.TaskVerified,
                Points = 25,
                ReferenceEntityId = onboarding.AnnaTask1.Id.ToString(),
                IdempotencyKey = $"TASK_VERIFY_SEED_{users.MentorKasia.Id}",
                CreatedAt = now.AddDays(-10)
            },
            new PointTransaction
            {
                Mentor = users.MentorKasia,
                ActivityType = GamificationActivityType.MeetingCompleted,
                Points = 20,
                ReferenceEntityId = meetings.MeetingUpcomingAnna.Id.ToString(),
                IdempotencyKey = $"MEETING_COMPLETED_SEED_{users.MentorKasia.Id}",
                CreatedAt = now.AddDays(-8)
            });
    }
}
