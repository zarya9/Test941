using Microsoft.AspNetCore.Mvc;
using Test941.Interfaces;
using Test941.Requests;

namespace Test941.Controllers
{
    public class UsersLoginsController
    {
        private readonly IUsersLoginsService _usersLoginsService;
        public UsersLoginsController(IUsersLoginsService usersLoginsService)
        {
            _usersLoginsService = usersLoginsService;
        }

        [HttpGet]
        [Route("getUsersYow")]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            return await _usersLoginsService.GetAllUsersAsync();
        }

        [HttpPost]
        [Route("dfvijndfvijnjdfvijdvfivjn")]
        public async Task<IActionResult> CreateNewUserAndLoginAsync(CreateNewUser newUser)
        {
            return await _usersLoginsService.CreateNewUserAndLoginAsync(newUser);
        }
    }
}
