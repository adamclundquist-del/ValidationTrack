using Microsoft.AspNetCore.Mvc;
using ValidationTrack.Data;
using ValidationTrack.Models;
using ValidationTrack.Services;

namespace ValidationTrack.Controllers
{
    /// <summary>
    /// Handles reporting and viewing issues found
    /// during validation testing.
    /// </summary>
    public class ValidationIssueController : Controller
    {
        private readonly ValidationIssueService _service;
        private readonly ValidationTrackContext _context;

        public ValidationIssueController(
            ValidationIssueService service,
            ValidationTrackContext context)
        {
            _service = service;
            _context = context;
        }

        // Shows issues associated with a specific test.
        public IActionResult Index(int testCaseId)
        {
            var issues = _service.GetIssuesByTest(testCaseId);

            // Find the project associated with this test.
            var test = _context.TestCases
                .FirstOrDefault(t => t.Id == testCaseId);

            if (test == null)
            {
                return NotFound();
            }

            ViewBag.TestCaseId = testCaseId;
            ViewBag.ProjectId = test.ValidationProjectId;

            return View(issues);
        }

        // Opens the form for reporting a new issue.
        [HttpGet]
        public IActionResult Create(int testCaseId)
        {
            var issue = new ValidationIssue
            {
                TestCaseId = testCaseId
            };

            return View(issue);
        }

        // Saves the reported issue to the database.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ValidationIssue issue)
        {
            if (!ModelState.IsValid)
            {
                return View(issue);
            }

            // Confirm the selected test exists.
            bool testExists = _context.TestCases
                .Any(t => t.Id == issue.TestCaseId);

            if (!testExists)
            {
                ModelState.AddModelError(
                    "", "The selected test could not be found.");

                return View(issue);
            }

            _service.AddIssue(issue);

            return RedirectToAction(
                nameof(Index),
                new { testCaseId = issue.TestCaseId });
        }
    }
}