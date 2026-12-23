using Microsoft.AspNetCore.Mvc;
using ValidationTrack.Models;
using ValidationTrack.Services;

namespace ValidationTrack.Controllers
{
    /// <summary>
    /// Handles viewing and creating test cases
    /// associated with validation projects.
    /// </summary>
    public class TestCaseController : Controller
    {
        private readonly TestCaseService _service;

        public TestCaseController(TestCaseService service)
        {
            _service = service;
        }

        // Displays tests belonging to a selected project.
        public IActionResult Index(int projectId)
        {
            var tests = _service.GetTestsByProject(projectId);

            ViewBag.ProjectId = projectId;

            return View(tests);
        }

        // Opens the form for creating a test.
        [HttpGet]
        public IActionResult Create(int projectId)
        {
            var testCase = new TestCase
            {
                ValidationProjectId = projectId
            };

            return View(testCase);
        }

        // Processes the completed test form.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TestCase testCase)
        {
            if (!ModelState.IsValid)
            {
                return View(testCase);
            }

            _service.AddTestCase(testCase);

            return RedirectToAction(
                nameof(Index),
                new { projectId = testCase.ValidationProjectId });
        }
    }
}