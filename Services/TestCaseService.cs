using Microsoft.EntityFrameworkCore;
using ValidationTrack.Data;
using ValidationTrack.Models;

namespace ValidationTrack.Services
{
    /// <summary>
    /// Handles saving and retrieving test cases
    /// associated with validation projects.
    /// </summary>
    public class TestCaseService
    {
        private readonly ValidationTrackContext _context;

        public TestCaseService(ValidationTrackContext context)
        {
            _context = context;
        }

        // Retrieves all tests for a specific validation project.
        public List<TestCase> GetTestsByProject(int projectId)
        {
            return _context.TestCases
                .AsNoTracking()
                .Where(t => t.ValidationProjectId == projectId)
                .ToList();
        }

        // Saves a new test case to the database.
        public void AddTestCase(TestCase testCase)
        {
            testCase.CreatedDate = DateTime.Now;

            _context.TestCases.Add(testCase);
            _context.SaveChanges();
        }
    }
}