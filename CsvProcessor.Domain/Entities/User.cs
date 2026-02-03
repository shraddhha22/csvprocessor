using System;
using System.Collections.Generic;

namespace CsvProcessor.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<FileProcessingJob> FileProcessingJobs { get; set; } = new List<FileProcessingJob>();
    }
}
