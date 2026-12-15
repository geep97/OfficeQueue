using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OfficeQueue.Models;

namespace OfficeQueue.Data;

public static class SeedData
{
    private const string Password = "Practice#2026";
    private const int LecturersPerDepartment = 2;
    private const int StudentCount = 500;

    private static readonly (string College, string Faculty, string Department, string Code)[] School =
    [
        ("College of Science", "Faculty of Physical and Computational Sciences", "Computer Science", "CS"),
        ("College of Science", "Faculty of Physical and Computational Sciences", "Mathematics", "MATH"),
        ("College of Science", "Faculty of Biosciences", "Biochemistry", "BCHM"),
        ("College of Science", "Faculty of Biosciences", "Applied Biology", "BIOL"),
        ("College of Engineering", "Faculty of Electrical and Computer Engineering", "Computer Engineering", "COE"),
        ("College of Engineering", "Faculty of Electrical and Computer Engineering", "Electrical Engineering", "EE"),
        ("College of Engineering", "Faculty of Civil and Geo-Engineering", "Civil Engineering", "CE"),
        ("College of Engineering", "Faculty of Civil and Geo-Engineering", "Geological Engineering", "GE"),
    ];

    private static readonly string[] FirstNames =
    [
        "Ama", "Kofi", "Akosua", "Kwame", "Abena", "Yaw", "Efua", "Kojo", "Adwoa", "Kwaku",
        "Esi", "Kwabena", "Afia", "Fiifi", "Araba", "Selorm", "Dzifa", "Edem", "Naa", "Nii",
        "Maame", "Ebo", "Yaa"
    ];

    private static readonly string[] LastNames =
    [
        "Mensah", "Owusu", "Boateng", "Asante", "Addo", "Quaye", "Tetteh", "Agyeman", "Amoah",
        "Darko", "Ofori", "Appiah", "Lartey", "Sarpong", "Agbeko", "Nyarko", "Donkor", "Osei",
        "Antwi", "Badu", "Frimpong", "Gyasi", "Kumah", "Opoku", "Wiredu"
    ];

    public static async Task RunAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();

        if (await db.Colleges.AnyAsync()) return;

        await using var transaction = await db.Database.BeginTransactionAsync();

        // 1. Roles
        foreach (var role in new[] { "Student", "Lecturer", "Admin" })
            Check(await roleManager.CreateAsync(new IdentityRole<int>(role)));

        // 2. School structure
        var departments = new List<Department>();

        foreach (var college in School.GroupBy(s => s.College))
        {
            var newCollege = new College { Name = college.Key };
            db.Colleges.Add(newCollege);

            foreach (var faculty in college.GroupBy(s => s.Faculty))
            {
                var newFaculty = new Faculty { Name = faculty.Key, College = newCollege };
                db.Faculties.Add(newFaculty);

                foreach (var row in faculty)
                {
                    var department = new Department { Name = row.Department, Faculty = newFaculty };
                    var programme = new Programme
                    {
                        Name = row.Department,
                        AwardName = $"BSc {row.Department}",
                        ShortCode = row.Code
                    };
                    db.ProgrammeStreams.Add(new ProgrammeStream
                    {
                        Name = "Regular",
                        StreamCode = $"{row.Code}-R",
                        Programme = programme,
                        Department = department,
                        IsActive = true
                    });
                    departments.Add(department);
                }
            }
        }

        await db.SaveChangesAsync();

        // Practice accounts share one hash to save time. Real users each get their own.
        var passwordHash = userManager.PasswordHasher.HashPassword(null!, Password);
        var people = 0;
        var staffNumber = 9001;
        var studentNumber = 90000001;

        // 3. Lecturers
        foreach (var department in departments)
        {
            for (var i = 0; i < LecturersPerDepartment; i++)
            {
                var number = $"L{staffNumber++}";
                db.Lecturers.Add(new Lecturer
                {
                    User = await CreateUserAsync(number, "Lecturer"),
                    StaffNumber = number,
                    Department = department,
                    Title = "Dr.",
                    Office = $"Room {100 + i}",
                    OfficeHours =
                    [
                        new OfficeHours
                        {
                            DayOfWeek = i == 0 ? DayOfWeek.Tuesday : DayOfWeek.Thursday,
                            StartTime = new TimeOnly(10, 0),
                            EndTime = new TimeOnly(12, 0),
                            Location = $"Room {100 + i}"
                        }
                    ]
                });
            }
        }

        // 4. Students, dealt out to the departments in turn
        for (var i = 0; i < StudentCount; i++)
        {
            var department = departments[i % departments.Count];
            var number = $"{studentNumber++}";
            db.Students.Add(new Student
            {
                User = await CreateUserAsync(number, "Student"),
                StudentNumber = number,
                DateOfBirth = new DateOnly(2003, 1, 1).AddDays(i * 13 % 1800),
                ProgrammeStream = department.ProgrammeStreams[0]
            });
        }

        // 5. Admins: whole school, one college, one faculty
        var firstFaculty = departments[0].Faculty;
        db.Admins.Add(new Admin { User = await CreateUserAsync("admin", "Admin") });
        db.Admins.Add(new Admin { User = await CreateUserAsync("admin.science", "Admin"), College = firstFaculty.College });
        db.Admins.Add(new Admin { User = await CreateUserAsync("admin.computing", "Admin"), Faculty = firstFaculty });

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        async Task<ApplicationUser> CreateUserAsync(string userName, string role)
        {
            var user = new ApplicationUser
            {
                UserName = userName,
                Email = $"{userName}@example.com",
                FirstName = FirstNames[people % FirstNames.Length],
                LastName = LastNames[people % LastNames.Length],
                MustChangePassword = false,
                IsActive = true,
                PasswordHash = passwordHash
            };
            people++;

            Check(await userManager.CreateAsync(user));
            Check(await userManager.AddToRoleAsync(user, role));
            return user;
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}