using EasyHousing.Auth.Data;
using EasyHousing.Auth.DTOs;
using EasyHousing.Auth.Models;
using Microsoft.AspNetCore.Mvc;

namespace EasyHousing.Auth.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register() //Register page
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }


             var existingUser = _context.Users
    .FirstOrDefault(u => u.Email == dto.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError(
                    "Email",
                    "Email already registered.");

                return View(dto);
            }
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password
            };

            _context.Users.Add(user);

           


            await _context.SaveChangesAsync();

            return RedirectToAction("Login");

        }


        [HttpGet]
        public IActionResult Login() //Login page
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var user = _context.Users.FirstOrDefault(
                u => u.Email == dto.Email &&
                     u.Password == dto.Password);

            if (user == null)
            {
                ViewBag.Message = "Invalid Email or Password";
                return View(dto);
            }

            TempData["UserName"] = user.Name;
            TempData["Email"] = user.Email;

            return RedirectToAction("Dashboard");
        }



        public IActionResult Dashboard()
        {
            ViewBag.UserName = TempData["UserName"];
            ViewBag.Email = TempData["Email"];

            return View();
        }
        }
}