using System.Threading.Tasks;
using CsvProcessor.Application.DTOs;

namespace CsvProcessor.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(UserRegistrationDto dto);
        Task<AuthResponseDto> LoginAsync(UserLoginDto dto);
        string GenerateJwtToken(int userId, string email);
    }
}
