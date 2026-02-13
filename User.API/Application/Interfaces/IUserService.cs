using UserAPI.Application.DTOs;

namespace UserAPI.Application.Interfaces
{
    public interface IUserService
    {
        Task<bool> RegisterUserAsync(RegisterUserRequestDto requestDto);
    }
}
