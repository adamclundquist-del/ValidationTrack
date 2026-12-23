using Microsoft.EntityFrameworkCore;
using ValidationTrack.Data;
using ValidationTrack.Models;

namespace ValidationTrack.Services
{
    /// <summary>
    /// Handles saving and retrieving validation projects
    /// using the SQL Server database.
    /// </summary>
    public class ValidationProjectService
    {
        private readonly ValidationTrackContext _context;

        // The database context is provided by ASP.NET Core.
        public ValidationProjectService(ValidationTrackContext context)
        {
            _context = context;
        }

        // Retrieves projects from the database.
        public List<ValidationProject> GetAllProjects()
        {
            return _context.ValidationProjects
                .AsNoTracking()
                .ToList();
        }

        // Saves a new project to the database.
        public void AddProject(ValidationProject project)
        {
            project.CreatedDate = DateTime.Now;

            _context.ValidationProjects.Add(project);
            _context.SaveChanges();
        }
    }
}