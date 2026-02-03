using System;
using CsvProcessor.Domain.Entities;

namespace CsvProcessor.Application.DTOs
{
    public class FileProcessingRequestDto
    {
        public string FilePath { get; set; } = string.Empty;
    }

    public class FileProcessingJobDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int TotalRows { get; set; }
        public int ProcessedRows { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    public class ProcessingResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public FileProcessingJobDto? Job { get; set; }
    }
}
