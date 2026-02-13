using Identity.API.Application.DTOs;
using Identity.API.Common;

namespace Identity.API.Application.Interfaces
{
    public interface ILoginService
    {
        Task<Result> LoginAsync(LoginDto loginDto);
    }
}
