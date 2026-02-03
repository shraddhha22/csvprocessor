using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CsvProcessor.Domain.Entities;
using CsvProcessor.Domain.Interfaces;
using CsvProcessor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CsvProcessor.Infrastructure.Repositories
{
    public class CsvRecordRepository : Repository<CsvRecord>, ICsvRecordRepository
    {
        public CsvRecordRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<CsvRecord>> GetByJobIdAsync(int jobId)
        {
            return await _dbSet
                .Where(r => r.FileProcessingJobId == jobId)
                .OrderBy(r => r.RowNumber)
                .ToListAsync();
        }

        public async Task<int> GetLastRowNumberByJobIdAsync(int jobId)
        {
            var lastRecord = await _dbSet
                .Where(r => r.FileProcessingJobId == jobId)
                .OrderByDescending(r => r.RowNumber)
                .FirstOrDefaultAsync();

            return lastRecord?.RowNumber ?? 0;
        }
    }
}
