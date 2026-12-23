using Microsoft.EntityFrameworkCore;
using ValidationTrack.Data;
using ValidationTrack.Models;

namespace ValidationTrack.Services
{
    /// <summary>
    /// Handles saving and retrieving validation issues.
    /// Each issue is connected to a specific test case.
    /// </summary>
    public class ValidationIssueService
    {
        private readonly ValidationTrackContext _context;

        public ValidationIssueService(ValidationTrackContext context)
        {
            _context = context;
        }

        // Gets the issues reported against one test.
        public List<ValidationIssue> GetIssuesByTest(int testCaseId)
        {
            return _context.ValidationIssues
                .AsNoTracking()
                .Where(i => i.TestCaseId == testCaseId)
                .ToList();
        }

        // Saves a new issue in SQL Server.
        public void AddIssue(ValidationIssue issue)
        {
            issue.ReportedDate = DateTime.Now;

            _context.ValidationIssues.Add(issue);
            _context.SaveChanges();
        }
    }
}