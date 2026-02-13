using Identity.API.Common;
using Identity.API.Domain.Entities;

namespace Identity.API.Application.Interfaces
{
    public interface ITokenService
    {
        Task<Data> GenerateJWTToken(User user);
    }
}
