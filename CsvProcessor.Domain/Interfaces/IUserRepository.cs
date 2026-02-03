using System;
using System.Threading.Tasks;
using CsvProcessor.Domain.Entities;

namespace CsvProcessor.Domain.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
    }
}
