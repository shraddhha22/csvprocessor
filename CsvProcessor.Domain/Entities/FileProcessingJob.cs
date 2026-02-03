using System;
using System.Collections.Generic;

namespace CsvProcessor.Domain.Entities
{
    public class FileProcessingJob
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public FileProcessingStatus Status { get; set; } = FileProcessingStatus.InProgress;
        public int TotalRows { get; set; }
        public int ProcessedRows { get; set; }
        public int CurrentRowIndex { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        // Navigation property
        public User User { get; set; } = null!;
        public ICollection<CsvRecord> CsvRecords { get; set; } = new List<CsvRecord>();
    }

    public enum FileProcessingStatus
    {
        InProgress = 0,
        Completed = 1,
        Error = 2
    }
}
