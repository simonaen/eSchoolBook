using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SchoolBook.BusinessLogicLayer.DTOs.Enums;
using SchoolBook.BusinessLogicLayer.DTOs.InputModels;
using SchoolBook.BusinessLogicLayer.Interfaces;
using SchoolBook.DataAccessLayer.Entities;
using SchoolBook.DataAccessLayer.Entities.SchoolUserEntities;
using SchoolBook.DataAccessLayer.Interfaces;

namespace SchoolBook.DataAccessLayer
{
    public class DatabaseInitializer : ISeeder
    {
        private readonly SchoolBookContext _ctx;
        private readonly IWebHostEnvironment _webHost;
        private readonly ILogger<DatabaseInitializer> _logger;
        private readonly IRepositories _repositories;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IAccountService _accountService;
        private readonly IConfiguration _configuration;

        public DatabaseInitializer(
            SchoolBookContext ctx,
            IWebHostEnvironment webHost,
            ILogger<DatabaseInitializer> logger,
            IRepositories repositories,
            RoleManager<IdentityRole> roleManager,
            IAccountService accountService,
            IConfiguration configuration
        )
        {
            _ctx = ctx;
            _webHost = webHost;
            _logger = logger;
            _repositories = repositories;
            _roleManager = roleManager;
            _accountService = accountService;
            _configuration = configuration;
        }

        public async Task Seed()
        {
            await SeedRoles();
            await SeedUserAdmin();
            SeedGrades();
            SeedSubjects();
            _ctx.SaveChanges();
            SeedSchool();
            SeedClass();
            await SeedSchoolUsers();
            _repositories.SaveChanges();
        }

        private async Task SeedSchoolUsers()
        {
            _logger.LogDebug("Start Seeding Student...");
            if (_ctx.Students.FirstOrDefault() == null)
            {
                var student = new Student
                {
                    FirstName = "Sladi",
                    SecondName = "Sladkov",
                    LastName = "Sladkov",
                    Pin = "0510043827",
                    Address = "Някъде от София",
                    Town = "София",
                    StartYear = 2018,
                    School = _ctx.Schools.FirstOrDefault(),
                    Class = _ctx.Classes.FirstOrDefault()
                };
                var account = await CreateAspUser(student, RoleTypes.Student);
                if (account != null)
                {
                    student.User = account;
                    student.Id = account.Id;
                    _ctx.Students.Add(student);
                    await _ctx.SaveChangesAsync();
                }
            }

            _logger.LogDebug("Student Seeded");

            _logger.LogDebug("Start Seeding Teacher...");
            if (_ctx.Teachers.FirstOrDefault() == null)
            {
                var teacher = new Teacher
                {
                    FirstName = "Dimitar",
                    SecondName = "Gospodinov",
                    LastName = "Prepodavatelov",
                    Pin = "124304932",
                    Address = "Shishman 52",
                    Town = "Sofia",
                    School = _ctx.Schools.FirstOrDefault()
                };

                var account = await CreateAspUser(teacher, RoleTypes.Teacher);
                var someClass = _ctx.Classes.FirstOrDefault();

                if (someClass != null && account != null)
                {
                    someClass.ClassTeacher = teacher;
                    teacher.User = account;
                    teacher.Id = account.Id;
                    _ctx.Teachers.Add(teacher);
                }
            }

            _logger.LogDebug("Teacher Seeded");
            await SeedTestSchoolTeachers();

            _logger.LogDebug("Start Seeding Parent...");
            if (_ctx.Parents.FirstOrDefault() == null)
            {
                var parent = new Parent
                {
                    FirstName = "Bashatata",
                    SecondName = "Na",
                    LastName = "Sladi",
                    Pin = "412412e2d324",
                    Address = "Някъде от София",
                    Town = "София",
                    School = _ctx.Schools.FirstOrDefault()
                };

                var student = _ctx.Students.FirstOrDefault();
                var account = await CreateAspUser(parent, RoleTypes.Parent);
                if (parent.Children != null && account != null)
                {
                    parent.User = account;
                    parent.Children.Add(student);
                    _logger.LogInformation(parent.ToString());
                    _ctx.Parents.Add(parent);
                }
            }

            _logger.LogDebug("Parent Seeded");
            
            _logger.LogDebug("Start Seeding Principal...");
            if (_ctx.Principals.FirstOrDefault() == null)
            {
                var principal = new Principal
                {
                    FirstName = "Principal",
                    SecondName = "Of",
                    LastName = "School",
                    Pin = "1243049888",
                    Address = "Street 52",
                    Town = "Sofia",
                    School = _ctx.Schools.FirstOrDefault()
                };


                var account = await CreateAspUser(principal, RoleTypes.Principal);

                if (account != null)
                {
                    principal.User = account;
                    principal.Id = account.Id;
                    _ctx.Principals.Add(principal);
                }
            }

            _logger.LogDebug("Principal Seeded");
            
            _logger.LogDebug("Start Seeding School Admin...");
            if (_ctx.SchoolUsers.FirstOrDefault(x => 
                    x.Role == RoleTypes.SchoolAdmin) == null)
            {
                var schoolAdmin = new SchoolAdmin
                {
                    FirstName = "School",
                    SecondName = "Admin",
                    LastName = "Test",
                    Pin = "1243049999",
                    Address = "45 Admin str.",
                    Town = "Sofia",
                    School = _ctx.Schools.FirstOrDefault()
                };


                var account = await CreateAspUser(schoolAdmin, RoleTypes.SchoolAdmin);

                if (account != null)
                {
                    schoolAdmin.User = account;
                    schoolAdmin.Id = account.Id;
                    _ctx.SchoolUsers.Add(schoolAdmin);
                }
            }

            _logger.LogDebug("School Admin Seeded");

            _ctx.SaveChanges();
        }

        private async Task SeedRoles()
        {
            _logger.LogInformation("Start Seeding Roles...");

            var roleNames = Enum.GetNames(typeof(RoleTypes));

            foreach (var roleName in roleNames)
            {
                var roleExist = await _roleManager.RoleExistsAsync(roleName);

                if (!roleExist)
                {
                    await _roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            _logger.LogInformation("End Seeding Roles...");
        }

        private async Task SeedUserAdmin()
        {
            _logger.LogInformation("Start Seeding Admin...");

            var userSettingsSection = _configuration.GetSection("UserSettings");

            var adminModel = new RegisterInputModel
            {
                Email = userSettingsSection["Email"],
                Password = userSettingsSection["Password"]
            };

            await _accountService.SeedAdmin(adminModel);
            _logger.LogInformation("End Seeding Admin...");
        }

        private void SeedGrades()
        {
            if (_ctx.Grades.FirstOrDefault() != null)
            {
                return;
            }

            _logger.LogInformation("Grades definition filepath ");

            var filepath = Path.Combine(_webHost.ContentRootPath,
                "DataAccessLayer/grades-bg.json");
            var gradesJson = File.ReadAllText(filepath);

            var grades =
                JsonConvert.DeserializeObject<ICollection<Grade>>(gradesJson);

            foreach (var grade in grades)
            {
                _repositories.Grades.Create(grade);
            }

            _logger.LogInformation("End Seeding Grades...");
        }

        private void SeedSubjects()
        {
            _logger.LogInformation("Start Seeding Subjects...");

            var filepath = Path.Combine(_webHost.ContentRootPath,
                "DataAccessLayer/subjects-bg.json");
            var subjectsJson = File.ReadAllText(filepath);
            var subjects =
                JsonConvert.DeserializeObject<ICollection<Subject>>(subjectsJson);
            if (subjects == null)
            {
                throw new InvalidDataException("Subject definitions file is empty or invalid.");
            }

            var existingSubjects = new HashSet<(int GradeYear, string Name)>(
                _ctx.Subjects
                    .Select(subject => new { subject.GradeYear, subject.Name })
                    .ToList()
                    .Select(subject => (subject.GradeYear, subject.Name)));

            foreach (var subject in subjects)
            {
                if (!existingSubjects.Add((subject.GradeYear, subject.Name)))
                {
                    continue;
                }

                subject.Id = Guid.NewGuid().ToString();
                _ctx.Subjects.Add(subject);
            }

            _logger.LogInformation("End Seeding Subjects...");
        }

        private void SeedSchool()
        {
            if (_ctx.Schools.Any(school => school.Name == "Test School"))
            {
                return;
            }

            var defaultSchool = new School
            {
                Name = "Test School",
                Address = "Somewhere in Sofia"
            };
            _ctx.Schools.Add(defaultSchool);
            _ctx.SaveChanges();
        }

        private void SeedClass()
        {
            if (_ctx.Classes.FirstOrDefault() != null)
            {
                return;
            }

            var school = _ctx.Schools.FirstOrDefault();
            var defaultClass = new Class
            {
                StartYear = 2019,
                Grade = 1,
                GradeLetter = 'A',
            };
            if (school == null) return;
            defaultClass.School = school;
            _ctx.Classes.Add(defaultClass);
            _ctx.SaveChanges();
        }

        private async Task SeedTestSchoolTeachers()
        {
            var filepath = Path.Combine(_webHost.ContentRootPath,
                "DataAccessLayer/teachers-test-school.json");
            var teachersJson = File.ReadAllText(filepath);
            var teachers =
                JsonConvert.DeserializeObject<ICollection<TestTeacherSeed>>(teachersJson);

            if (teachers == null || teachers.Count == 0)
            {
                throw new InvalidDataException("Teacher definitions file is empty or invalid.");
            }

            if (teachers.Any(teacher =>
                    string.IsNullOrWhiteSpace(teacher.Name) ||
                    string.IsNullOrWhiteSpace(teacher.Pin) ||
                    string.IsNullOrWhiteSpace(teacher.School) ||
                    string.IsNullOrWhiteSpace(teacher.Subject)) ||
                teachers.Select(teacher => teacher.Pin).Distinct().Count() != teachers.Count ||
                teachers.Select(teacher => teacher.Subject).Distinct().Count() != teachers.Count)
            {
                throw new InvalidDataException("Teacher definitions must have names, unique PINs, and unique subjects.");
            }

            Teacher firstTeacher = null;
            foreach (var teacherSeed in teachers)
            {
                var school = _ctx.Schools.FirstOrDefault(item => item.Name == teacherSeed.School);
                if (school == null)
                {
                    throw new InvalidDataException(
                        $"Teacher '{teacherSeed.Name}' references unknown school '{teacherSeed.School}'.");
                }

                var subjects = _ctx.Subjects
                    .Where(subject => subject.Name == teacherSeed.Subject)
                    .ToList();
                if (subjects.Count == 0)
                {
                    throw new InvalidDataException(
                        $"Teacher '{teacherSeed.Name}' references unknown subject '{teacherSeed.Subject}'.");
                }

                var teacher = _ctx.Teachers.FirstOrDefault(item => item.Pin == teacherSeed.Pin);
                if (teacher == null)
                {
                    if (_ctx.SchoolUsers.Any(item => item.Pin == teacherSeed.Pin))
                    {
                        throw new InvalidDataException(
                            $"Teacher PIN '{teacherSeed.Pin}' is already used by another school user.");
                    }

                    var nameParts = teacherSeed.Name.Split(
                        new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (nameParts.Length < 2)
                    {
                        throw new InvalidDataException(
                            $"Teacher '{teacherSeed.Name}' must include a first and last name.");
                    }

                    teacher = new Teacher
                    {
                        FirstName = nameParts[0],
                        LastName = string.Join(" ", nameParts.Skip(1)),
                        Pin = teacherSeed.Pin,
                        School = school
                    };

                    var account = await CreateAspUser(teacher, RoleTypes.Teacher);
                    if (account == null)
                    {
                        throw new InvalidOperationException(
                            $"Unable to create an account for teacher '{teacherSeed.Name}'.");
                    }

                    teacher.User = account;
                    teacher.Id = account.Id;
                    _ctx.Teachers.Add(teacher);
                }
                else
                {
                    teacher.School = school;
                }

                firstTeacher = firstTeacher ?? teacher;
                foreach (var subject in subjects)
                {
                    var relationshipExists = _ctx.TeachersToSubjects.Any(item =>
                        item.TeacherId == teacher.Id && item.SubjectId == subject.Id);
                    if (!relationshipExists)
                    {
                        teacher.Subjects.Add(new TeacherToSubject
                        {
                            Teacher = teacher,
                            Subject = subject
                        });
                    }
                }
            }

            var classWithoutTeacher = _ctx.Classes.FirstOrDefault(item =>
                item.SchoolId == firstTeacher.School.Id && item.ClassTeacher == null);
            if (classWithoutTeacher != null)
            {
                classWithoutTeacher.ClassTeacher = firstTeacher;
            }

            _logger.LogInformation("Seeded test-school teachers from {TeacherFile}.", filepath);
        }

        private async Task<User> CreateAspUser(SchoolUser schoolUser, RoleTypes role)
        {
            var accountRegister = new FullRegisterInputModel
            {
                Pin = schoolUser.Pin,
                FirstName = schoolUser.FirstName,
                LastName = schoolUser.LastName,
                RoleName = role.ToString()
            };
            return await _accountService.Register(accountRegister);
        }

        private class TestTeacherSeed
        {
            public string Name { get; set; }

            public string Pin { get; set; }

            public string School { get; set; }

            public string Subject { get; set; }
        }
    }
}