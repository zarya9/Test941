using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test941.DatabaseContext;
using Test941.Interfaces;
using Test941.Model;
using Test941.Requests;

namespace Test941.Services
{
    public class UsersLoginsService : IUsersLoginsService
    {
        private readonly ContextDb _context;
        public UsersLoginsService(ContextDb context)
        {
            _context = context;
        }
        public async Task<IActionResult> CreateNewUserAndLoginAsync(CreateNewUser newUser)
        {
            var login = new Login()
            {
                User = new User()
                {
                    Description = newUser.Description,
                    Name = newUser.Name,
                },
                Password = newUser.Password,
                Email = newUser.Email,
            };
            await _context.AddAsync(login);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }

        public async Task<IActionResult> GetAllUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            return new OkObjectResult(new
            {
                data = new { users = users },
                status = true
            });
        }
    }
}
