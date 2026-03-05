using BlazorPortal.Application.Contracts;
using BlazorPortal.Domain.Entities;
using BlazorPortal.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorPortal.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var userNameParam = new SqlParameter("@UserName", username);
            var passwordParam = new SqlParameter("@Password", password);

            var user = await _context.Users
                .FromSqlRaw("EXEC dbo.usp_UserLogin @UserName, @Password", userNameParam, passwordParam)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return user;
        }

        public async Task<IReadOnlyList<string>> GetRolesAsync(int userId)
        {
            return await _context.UserRoles
                .Where(r => r.UserId == userId)
                .Select(r => r.RoleName)
                .ToListAsync();
        }
    }
}
