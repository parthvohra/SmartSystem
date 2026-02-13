using Identity.API.Application.DTOs;
using Identity.API.Application.Interfaces;
using Identity.API.Common;
using Identity.API.Domain.Entities;
using Identity.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Identity.API.Application.Services
{
    public class LoginService : ILoginService
    {
        private readonly IdentityDbContext _dbContext;
        private readonly ITokenService _token;
        public LoginService(IdentityDbContext dbContext, ITokenService token)
        {
            _dbContext = dbContext;
            _token = token;
        }

        public async Task<Result> LoginAsync(LoginDto loginDto)
        {
            //try
            //{
            var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email.Equals(loginDto.Email) && x.IsActive);
            if (user == null)
            {
                return new Result
                {
                    IsSuccess = false,
                    Message = LoginError.UserNotFound
                };
            }
            if (!user.IsActive)
            {
                return new Result
                {
                    IsSuccess = false,
                    Message = LoginError.UserNotActive
                };
            }
            var passwordHash = PasswordHash(loginDto.Password);
            if (user.PasswordHash != passwordHash)
            {
                return new Result
                {
                    IsSuccess = false,
                    Message = LoginError.InvalidPassword
                };
            }
            var tokenData = await _token.GenerateJWTToken(user);
            if (tokenData == null)
            {
                return new Result
                {
                    IsSuccess = false,
                    Message = LoginError.TokenGenerationFailed
                };
            }
            return new Result
            {
                IsSuccess = true,
                Data = tokenData,
                Message = "Token generated successfully."
            };
        }
        //catch (Exception ex)
        //{
        //    return new Result
        //    {
        //        IsSuccess = false,
        //        Message = $"An error occurred during login: {ex.Message}"
        //    };
        //}
        //}

        private string PasswordHash(string password)
        {
            using var hash = SHA256.Create();
            var bytes = hash.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
