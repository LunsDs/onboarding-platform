# Nowy w firmie – Platforma Onboardingowa

Aplikacja webowa w **ASP.NET Core MVC (.NET 10)** + **Entity Framework Core** + **SQL Server LocalDB**.

## Wymagania i szybki start

* **.NET 10 SDK**
* **Visual Studio 2022/2026** z komponentem **SQL Server Express LocalDB**

1. Sklonuj repozytorium i otwórz `OnboardingPlatform/OnboardingPlatform.slnx`.
2. Uruchom projekt (**F5** / przycisk ▶) w domyślnym profilu `Development`.
3. Przy pierwszym starcie aplikacja **sama utworzy bazę LocalDB (`OnboardingPlatformDb`), zastosuje migracje i wgra dane testowe** (`DbSeeder`).

---

## Baza danych i migracje (EF Core)

Wszystkie poniższe komendy wpisujemy w Visual Studio w **Package Manager Console** (*Tools → NuGet Package Manager → Package Manager Console*, upewniając się, że `Default project` to `OnboardingPlatform`):

### 1. Aktualizacja bazy po `git pull`
Gdy ktoś doda nową migrację (baza zaktualizuje się też sama przy starcie aplikacji, ale można to zrobić ręcznie):
```powershell
Update-Database
```

### 2. Dodanie nowej migracji (po zmianach w encjach lub `AppDbContext`)
Zawsze podajemy `-OutputDir Data/Migrations`, żeby migracje trafiały w jedno miejsce:
```powershell
Add-Migration NazwaZmiany -OutputDir Data/Migrations
Update-Database
```

### 3. Reset bazy i ponowne wgranie danych z `DbSeeder`
`DbSeeder` uruchamia się tylko na pustej bazie. Jeśli chcesz wyczyścić bazę lub wczytać nowe dane startowe:
```powershell
Drop-Database
```
*(potwierdź wpisując `Y`), a następnie po prostu **uruchom ponownie aplikację** — baza utworzy się od nowa i zasieeduje automatycznie.*

---

## Konta testowe (`DbSeeder`)

Wspólne hasło do wszystkich kont: **`Haslo123!`**

| Rola | Email |
| :--- | :--- |
| `Admin` | `admin@nowywfirmie.pl` |
| `HrSpecialist` | `hr@nowywfirmie.pl` |
| `TeamLeader` | `leader@nowywfirmie.pl` |
| `Mentor` | `mentor@nowywfirmie.pl`, `kasia.mentor@nowywfirmie.pl` |
| `NewEmployee` | `pracownik@nowywfirmie.pl`, `anna.nowak@nowywfirmie.pl` |
