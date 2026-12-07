using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using PavelNikolaevKt_31_23.Database;
using PavelNikolaevKt_31_23.Filters;
using PavelNikolaevKt_31_23.Models;
using PavelNikolaevKt_31_23.Services;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace PavelNikolaevKt_31_23.Tests
{
    public class StudentServiceIntegrationTests
    {
        [Fact]
        public async Task GetStudentsAsync_FilterByGroupName_ReturnsCorrectCount()
        {
            var options = new DbContextOptionsBuilder<UniversityDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var ctx = new UniversityDbContext(options);
            var studentService = new StudentService(ctx);

            // 0. Обязательная Specialty (FK у Grouprequired)
            var specialty = new Specialty { Title = "Прикладная информатика", Code = "PI" };
            ctx.Specialties.Add(specialty);
            await ctx.SaveChangesAsync();

            // 1. Группы с валидным SpecialtyId
            var group1 = new Group { Name = "GroupA", SpecialtyId = specialty.SpecialtyId };
            var group2 = new Group { Name = "GroupB", SpecialtyId = specialty.SpecialtyId };
            await ctx.Groups.AddRangeAsync(group1, group2);
            await ctx.SaveChangesAsync();

            // 2. Студенты
            var students = new List<Student>
            {
                new Student { FirstName = "Ivan",  LastName = "Ivanov",  GroupId = group1.GroupId, IsDeleted = false },
                new Student { FirstName = "Petr",  LastName = "Petrov",  GroupId = group1.GroupId, IsDeleted = false },
                new Student { FirstName = "Sidor", LastName = "Sidorov", GroupId = group2.GroupId, IsDeleted = false }
            };
            await ctx.Students.AddRangeAsync(students);
            await ctx.SaveChangesAsync();

            var filter = new StudentFilter { GroupName = "GroupA" };

            // Act
            var result = await studentService.GetStudentsAsync(filter, CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Count);
        }
    }
}