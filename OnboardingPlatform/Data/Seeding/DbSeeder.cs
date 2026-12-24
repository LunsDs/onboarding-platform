using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnboardingPlatform.Models.Entities;

namespace OnboardingPlatform.Data.Seeding;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, IPasswordHasher<User> passwordHasher)
    {
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;

        var users = UserSeeder.Seed(context, passwordHasher, now);
        var knowledge = KnowledgeSeeder.Seed(context, users, now);
        var templates = TemplateSeeder.Seed(context, users, knowledge, now);
        var onboarding = OnboardingSeeder.Seed(context, users, knowledge, templates, now);
        var meetings = MentoringSeeder.Seed(context, users, onboarding, now);
        GamificationSeeder.Seed(context, users, onboarding, meetings, now);
        var evaluations = EvaluationSeeder.Seed(context, users, onboarding, now);
        CoreSeeder.Seed(context, users, knowledge, templates, onboarding, meetings, evaluations, now);

        await context.SaveChangesAsync();
    }
}
