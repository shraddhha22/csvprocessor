using System;

namespace CsvProcessor.Domain.Entities
{
    public class CsvRecord
    {
        public int Id { get; set; }
        public int FileProcessingJobId { get; set; }
        public int RowNumber { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public FileProcessingJob FileProcessingJob { get; set; } = null!;
    }
}
