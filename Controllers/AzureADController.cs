using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph.Models;
using OAuth2Demo.abstractions;

namespace OAuth2Demo.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class AzureADController : Controller
    {
        private readonly IUserManagementService _userService;

        public AzureADController(IUserManagementService userService)
        {
            _userService = userService;
        }

        //[AllowAnonymous]
        //[HttpGet("users")]
        //public async Task<IEnumerable<User>> GetUsers()
        //{
        //    return await _userService.GetTenantUsers();
        //}
    }
}
