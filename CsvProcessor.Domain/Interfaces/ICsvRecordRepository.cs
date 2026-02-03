using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CsvProcessor.Domain.Entities;

namespace CsvProcessor.Domain.Interfaces
{
    public interface ICsvRecordRepository : IRepository<CsvRecord>
    {
        Task<IEnumerable<CsvRecord>> GetByJobIdAsync(int jobId);
        Task<int> GetLastRowNumberByJobIdAsync(int jobId);
    }
}
