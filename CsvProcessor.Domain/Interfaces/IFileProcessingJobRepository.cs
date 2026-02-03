using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CsvProcessor.Domain.Entities;

namespace CsvProcessor.Domain.Interfaces
{
    public interface IFileProcessingJobRepository : IRepository<FileProcessingJob>
    {
        Task<IEnumerable<FileProcessingJob>> GetByUserIdAsync(int userId);
        Task<FileProcessingJob?> GetWithRecordsAsync(int id);
    }
}
