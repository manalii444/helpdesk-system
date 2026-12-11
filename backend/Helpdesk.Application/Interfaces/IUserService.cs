using Helpdesk.Application.DTOs.User;

namespace Helpdesk.Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(RegisterUserDto request);

    Task<UserResponseDto?> GetByIdAsync(int id);

    Task<IEnumerable<UserResponseDto>> GetAllAsync();

    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
}
