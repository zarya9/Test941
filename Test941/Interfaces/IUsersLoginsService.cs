using Microsoft.AspNetCore.Mvc;
using Test941.Requests;

namespace Test941.Interfaces
{
    public interface IUsersLoginsService
    {
        Task<IActionResult> GetAllUsersAsync();
        Task<IActionResult> CreateNewUserAndLoginAsync(CreateNewUser newUser);
    }
}
