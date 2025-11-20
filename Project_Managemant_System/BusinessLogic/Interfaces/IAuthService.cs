using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Security.Auth.Models;

namespace BusinessLogic.Interfaces
{
    public interface IAuthService
    {
        Task<string> LoginAsync(string username, string password);
        string GetUserRole(string token);
        Task<bool> AddUserAsync(string username, string password, string role, string adminToken);
        Task<IEnumerable<UsersResponse>> GetUsersAsync(string adminToken);
        Task<bool> DeleteUserAsync(string username, string adminToken);
    }
}
