using System;
using System.ComponentModel.DataAnnotations;

namespace ValidationTrack.Models
{
    /// <summary>
    /// Records an issue found during validation testing.
    /// Each issue belongs to a specific test case.
    /// </summary>
    public class ValidationIssue
    {
        public int Id { get; set; }

        // Links the issue to the test where it was found.
        [Required]
        public int TestCaseId { get; set; }

        [Required]
        [StringLength(100)]
        public string IssueTitle { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Tracks whether the issue has been addressed.
        public string Status { get; set; } = "Open";

        public DateTime ReportedDate { get; set; } = DateTime.Now;

        // Navigation to the associated test.
        public TestCase? TestCase { get; set; }
    }
}