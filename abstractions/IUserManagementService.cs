using Microsoft.Graph.Models;

namespace OAuth2Demo.abstractions
{
    public interface IUserManagementService
    {
        Task<List<User>> GetTenantUsers();
    }
}
