using System.ComponentModel.DataAnnotations;

namespace ValidationTrack.Models
{
    /// <summary>
    /// Represents a test performed as part of a validation project.
    /// Stores the expected result, actual result, and test status.
    /// </summary>
    public class TestCase
    {
        public int Id { get; set; }

        // Links the test to a validation project.
        [Required]
        public int ValidationProjectId { get; set; }

        [Required]
        [StringLength(100)]
        public string TestName { get; set; } = string.Empty;

        [StringLength(500)]
        public string ExpectedResult { get; set; } = string.Empty;

        [StringLength(500)]
        public string ActualResult { get; set; } = string.Empty;

        // A new test starts with no result recorded.
        [Required]
        public string Status { get; set; } = "Not Tested";
        // Identifies who performed the validation test.
        [StringLength(100)]
        public string? TestedBy { get; set; }

        // Identifies who reviewed the test results.
        [StringLength(100)]
        public string? ReviewedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Links this test to its validation project.
        public ValidationProject? ValidationProject { get; set; }
    }
}