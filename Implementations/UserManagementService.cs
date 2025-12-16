using Azure.Identity;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using OAuth2Demo.abstractions;

namespace OAuth2Demo.Implementations
{
    public class UserManagementService : IUserManagementService
    {
        private readonly IConfiguration _config;
        private GraphServiceClient _client;

        public UserManagementService(IConfiguration config)
        {
            _config = config;     // ONLY store config - do nothing heavy here
        }

        private GraphServiceClient Client
        {
            get
            {
                if (_client == null)
                {
                    var tenantId = _config["AzureAd:TenantId"];
                    var clientId = _config["AzureAd:ClientId"];
                    var clientSecret = _config["AzureAd:ClientSecret"];

                    var clientSecretCredentails = new ClientSecretCredential(tenantId, clientId, clientSecret);

                    _client = new GraphServiceClient(clientSecretCredentails);
                }

                return _client;
            }
        }

        // Fetch AD users
        public async Task<List<User>> GetTenantUsers()
        {
            var result = await Client.Users.GetAsync(config =>
            {
                config.QueryParameters.Select = new[]
                {
                    "id","displayName","givenName","surname",
                    "mail","userPrincipalName","accountEnabled"
                };
                config.QueryParameters.Top = 50;
            });

            return result?.Value?.ToList() ?? new List<User>();
        }
    }
}
