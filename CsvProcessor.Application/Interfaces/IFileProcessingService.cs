using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CsvProcessor.Application.DTOs;

namespace CsvProcessor.Application.Interfaces
{
    public interface IFileProcessingService
    {
        Task<ProcessingResultDto> StartProcessingAsync(int userId, FileProcessingRequestDto dto);
        Task<IEnumerable<FileProcessingJobDto>> GetUserJobsAsync(int userId);
        Task<FileProcessingJobDto?> GetJobByIdAsync(int jobId);
        Task ProcessCsvFileAsync(int jobId, CsvProcessor.Domain.Interfaces.IFileProcessingJobRepository jobRepository, CsvProcessor.Domain.Interfaces.ICsvRecordRepository recordRepository);
    }
}
