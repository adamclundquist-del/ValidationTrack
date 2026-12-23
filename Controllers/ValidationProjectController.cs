using Microsoft.AspNetCore.Mvc;
using ValidationTrack.Models;
using ValidationTrack.Services;

namespace ValidationTrack.Controllers
{
    public class ValidationProjectController : Controller
    {
        private readonly ValidationProjectService _service;

        public ValidationProjectController(
            ValidationProjectService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var projects = _service.GetAllProjects();

            return View(projects);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(
            ValidationProject project)
        {
            if (!ModelState.IsValid)
            {
                return View(project);
            }

            _service.AddProject(project);

            return RedirectToAction(nameof(Index));
        }
    }
}