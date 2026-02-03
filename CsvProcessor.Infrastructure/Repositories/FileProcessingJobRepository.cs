using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CsvProcessor.Domain.Entities;
using CsvProcessor.Domain.Interfaces;
using CsvProcessor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CsvProcessor.Infrastructure.Repositories
{
    public class FileProcessingJobRepository : Repository<FileProcessingJob>, IFileProcessingJobRepository
    {
        public FileProcessingJobRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<FileProcessingJob>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(j => j.UserId == userId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<FileProcessingJob?> GetWithRecordsAsync(int id)
        {
            return await _dbSet
                .Include(j => j.CsvRecords)
                .FirstOrDefaultAsync(j => j.Id == id);
        }
    }
}
