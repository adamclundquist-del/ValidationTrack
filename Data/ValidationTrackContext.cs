using Microsoft.EntityFrameworkCore;
using ValidationTrack.Models;

namespace ValidationTrack.Data
{
    /// <summary>
    /// Connects the application's project models
    /// to the SQL Server database.
    /// </summary>
    public class ValidationTrackContext : DbContext
    {
        public ValidationTrackContext(
            DbContextOptions<ValidationTrackContext> options)
            : base(options)
        {
        }

        // Represents the validation projects table.
        public DbSet<ValidationProject> ValidationProjects { get; set; }
        // Stores the test cases associated with validation projects.
        public DbSet<TestCase> TestCases { get; set; }
        // Stores issues found during validation testing.
        public DbSet<ValidationIssue> ValidationIssues { get; set; }
    }
}