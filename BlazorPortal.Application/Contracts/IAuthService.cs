using BlazorPortal.Domain.Entities;
namespace BlazorPortal.Application.Contracts
{
    public interface IAuthService
    {
        Task<User?> AuthenticateAsync(string username, string password);
        Task<IReadOnlyList<string>> GetRolesAsync(int userId);
    }
}
