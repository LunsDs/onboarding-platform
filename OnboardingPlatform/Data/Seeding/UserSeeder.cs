using Microsoft.AspNetCore.Identity;
using OnboardingPlatform.Models.Entities;
using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Data.Seeding;

internal sealed record SeededUsers(
    User Admin,
    User Hr,
    User Leader,
    User MentorMarek,
    User MentorKasia,
    User EmpJan,
    User EmpAnna);

internal static class UserSeeder
{
    public static SeededUsers Seed(AppDbContext context, IPasswordHasher<User> passwordHasher, DateTime now)
    {
        // Wspólne hasło testowe dla wszystkich kont: Haslo123!
        var admin = new User
        {
            Email = "admin@nowywfirmie.pl",
            FirstName = "Piotr",
            LastName = "Administrator",
            Role = UserRole.Admin,
            Department = DepartmentType.It,
            CanEditKnowledge = true,
            JobTitle = "Administrator Systemu",
            Availability = AvailabilityStatus.Available,
            CreatedAt = now.AddDays(-60)
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, "Haslo123!");

        var hrAgnieszka = new User
        {
            Email = "hr@nowywfirmie.pl",
            FirstName = "Agnieszka",
            LastName = "Kamińska",
            Role = UserRole.HrSpecialist,
            Department = DepartmentType.Hr,
            CanEditKnowledge = true,
            JobTitle = "Starszy Specjalista ds. HR",
            TeamsLink = "https://teams.microsoft.com/l/chat/0/0?users=hr@nowywfirmie.pl",
            Availability = AvailabilityStatus.Available,
            CreatedAt = now.AddDays(-50)
        };
        hrAgnieszka.PasswordHash = passwordHasher.HashPassword(hrAgnieszka, "Haslo123!");

        var leaderTomasz = new User
        {
            Email = "leader@nowywfirmie.pl",
            FirstName = "Tomasz",
            LastName = "Wójcik",
            Role = UserRole.TeamLeader,
            Department = DepartmentType.It,
            CanEditKnowledge = true,
            JobTitle = "Engineering Team Leader",
            TeamsLink = "https://teams.microsoft.com/l/chat/0/0?users=leader@nowywfirmie.pl",
            Availability = AvailabilityStatus.Busy,
            CreatedAt = now.AddDays(-45)
        };
        leaderTomasz.PasswordHash = passwordHasher.HashPassword(leaderTomasz, "Haslo123!");

        var mentorMarek = new User
        {
            Email = "mentor@nowywfirmie.pl",
            FirstName = "Marek",
            LastName = "Zieliński",
            Role = UserRole.Mentor,
            Department = DepartmentType.It,
            CanEditKnowledge = true,
            JobTitle = "Senior .NET Developer",
            TeamsLink = "https://teams.microsoft.com/l/chat/0/0?users=mentor@nowywfirmie.pl",
            Availability = AvailabilityStatus.Available,
            MentorPoints = 175,
            MentorLevel = MentorLevel.SeniorMentor,
            CreatedAt = now.AddDays(-40)
        };
        mentorMarek.PasswordHash = passwordHasher.HashPassword(mentorMarek, "Haslo123!");

        var mentorKasia = new User
        {
            Email = "kasia.mentor@nowywfirmie.pl",
            FirstName = "Katarzyna",
            LastName = "Wiśniewska",
            Role = UserRole.Mentor,
            Department = DepartmentType.Marketing,
            CanEditKnowledge = false,
            JobTitle = "Marketing Lead",
            TeamsLink = "https://teams.microsoft.com/l/chat/0/0?users=kasia.mentor@nowywfirmie.pl",
            Availability = AvailabilityStatus.Away,
            MentorPoints = 45,
            MentorLevel = MentorLevel.JuniorMentor,
            CreatedAt = now.AddDays(-35)
        };
        mentorKasia.PasswordHash = passwordHasher.HashPassword(mentorKasia, "Haslo123!");

        var empJan = new User
        {
            Email = "pracownik@nowywfirmie.pl",
            FirstName = "Jan",
            LastName = "Kowalski",
            Role = UserRole.NewEmployee,
            Department = DepartmentType.It,
            JobTitle = "Junior .NET Developer",
            TeamsLink = "https://teams.microsoft.com/l/chat/0/0?users=pracownik@nowywfirmie.pl",
            Availability = AvailabilityStatus.Available,
            CreatedAt = now.AddDays(-8)
        };
        empJan.PasswordHash = passwordHasher.HashPassword(empJan, "Haslo123!");

        var empAnna = new User
        {
            Email = "anna.nowak@nowywfirmie.pl",
            FirstName = "Anna",
            LastName = "Nowak",
            Role = UserRole.NewEmployee,
            Department = DepartmentType.Marketing,
            JobTitle = "Junior Marketing Specialist",
            TeamsLink = "https://teams.microsoft.com/l/chat/0/0?users=anna.nowak@nowywfirmie.pl",
            Availability = AvailabilityStatus.Available,
            CreatedAt = now.AddDays(-2)
        };
        empAnna.PasswordHash = passwordHasher.HashPassword(empAnna, "Haslo123!");

        context.Users.AddRange(admin, hrAgnieszka, leaderTomasz, mentorMarek, mentorKasia, empJan, empAnna);

        return new SeededUsers(admin, hrAgnieszka, leaderTomasz, mentorMarek, mentorKasia, empJan, empAnna);
    }
}
