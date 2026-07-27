using HostelExpenseManagement.DataBase;
using HostelExpenseManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HostelExpenseManagement.Controllers
{
    public class UserController : Controller
    {
        private readonly Data _data;
        public UserController(Data datadb)
        {
            _data = datadb;
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(UserViewModel userViewModel)
        {
            var person = new User
            {
                Name = userViewModel.Name,
                IsActive = true
            };
            await _data.Users.AddAsync(person);
            await _data.SaveChangesAsync();
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var users = await _data.Users.ToListAsync();
            return View(users);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var users = await _data.Users.FindAsync(id);
            return View(users);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(User users)
        {
            var user = await _data.Users.FindAsync(users.Id);
            if (user != null)
            {
                user.Name = users.Name;
                await _data.SaveChangesAsync();
            }
            return RedirectToAction("List", "User");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(User users)
        {
            var user=await _data.Users.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==users.Id);
            if (user != null)
            {
                _data.Users.Remove(user);
                await _data.SaveChangesAsync();
            }
            return RedirectToAction("List", "User");
        }
    }
}
