using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using UserAPI.Application.DTOs;
using UserAPI.Application.Interfaces;
using UserAPI.Domain.Entities;
using UserAPI.Infrastructure.Persistence;

namespace UserAPI.Application.Services
{
    public class UserService : IUserService
    {
        private readonly UserDbContext _dbContext;
        //private readonly ITokenService _token;
        public UserService(UserDbContext dbContext)
        {
            _dbContext = dbContext;
            //_token = token;
        }

        public async Task<bool> RegisterUserAsync(RegisterUserRequestDto registerUser)
        {
            var isExists = _dbContext.Users.Any(x => x.Email == registerUser.Email);
            if (isExists)
            {
                throw new Exception("User already exists.");
            }

            var passwordHash = PasswordHash(registerUser.Password);

            var user = new User()
            {
                Id = Guid.NewGuid(),
                Email = registerUser.Email,
                PasswordHash = passwordHash,
                RoleId = Convert.ToInt32(registerUser.Role)
            };

            await _dbContext.Users.AddAsync(user);
            var result = await _dbContext.SaveChangesAsync();

            return result > 0;
        }

        private string PasswordHash(string password)
        {
            using var hash = SHA256.Create();
            var bytes = hash.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
