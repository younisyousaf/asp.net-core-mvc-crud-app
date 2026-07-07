using first_mvc_web_app.Data;
using first_mvc_web_app.DTOs.User;
using first_mvc_web_app.Models;
using first_mvc_web_app.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace first_mvc_web_app.Controllers
{
    // If your controller is inherited from Controller then it's MVC Controller. 
    // If your controller is inherited from ControllerBase then it's API Controller.
    //New Method
    public class AuthController(AppDbContext _context, JwtService _jwtService) : Controller
    {
        //Old Conventional Method Dependency Injection (DI)
        //private readonly AppDbContext _context;
        //public AuthController(AppDbContext context)
        //{
        //    _context = context;
        //}

        //private readonly JwtService _jwtService;
        //public AuthController(JwtService jwtService)
        //{
        //   _jwtService = jwtService;
        //}

        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"]; //Controller -> View
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public async Task<IActionResult> CreateUser(UserDto dto)
        {

            //Form Validation
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly fill all the details.";
                return View("Register");
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(
                u => u.Email == dto.Email
            );

            if (existingUser == null)
            {
                var user = new UserModel
                {
                    Username = dto.Username,
                    Email = dto.Email,
                    Password = dto.Password
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                ViewBag.ErrorMessage = "User with this email already exists!"; //Controller -> View
                return View("Register");
            }
            TempData["SuccessMessage"] = "User created successfully. Please log in.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> LoginUser(UserDto dto)
        {
            //Form Validation
            if (dto == null || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly fill all the details.";
                return View("Login");
            }

            var isUserExists = await _context.Users.FirstOrDefaultAsync(
                u => u.Email == dto.Email
            );

            if (isUserExists == null)
            {
                ViewBag.ErrorMessage = "User with this email doesn't exist!";
                return View("Login");
            }
            else
            {
                if (isUserExists.Password == dto.Password)
                {
                    string token = _jwtService.GenerateJwtToken(isUserExists);
                    Response.Cookies.Append("jwt_key", token, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTimeOffset.UtcNow.AddHours(1)
                    });
                    TempData["SuccessMessage"] = "Login Successful!";
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ViewBag.ErrorMessage = "Incorrect Password! please try again";
                    return View("Login");
                }
            }
        }
    
        public IActionResult LogoutUser()
        {
            Response.Cookies.Delete("jwt_key");
            return RedirectToAction("Login");
        }
    }
}
