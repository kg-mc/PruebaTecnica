using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.web.Data;
using PruebaTecnica.web.Entities;
using PruebaTecnica.web.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace PruebaTecnica.web.Controllers
{

    public class AuthController : Controller
    {
        public readonly int maxIntentos = 5;
        public readonly int minutosBloqueo = 15;
        private readonly AppDbContext _appDbContext;
        private readonly IPasswordHasher<User> _hasher;
        public AuthController(AppDbContext appDbContext, IPasswordHasher<User> hasher)
        {
            _appDbContext = appDbContext;
            _hasher = hasher;
        }


        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel newUser)
        {
            if (!ModelState.IsValid)
            {
                return View(newUser);
            }

            var user = new User()
            {
                Username = newUser.NumeroDocumento,
                PasswordHash = _hasher.HashPassword(null!, newUser.Password),
                NombreCompleto = newUser.NombreCompleto,
                Email = newUser.Email,
            };

            _appDbContext.Users.Add(user);
            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public IActionResult AccountBlocked()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.MaxIntentos = maxIntentos;
            ViewBag.MinutosBloqueo = minutosBloqueo;
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            var userDb = await _appDbContext.Users
                .FirstOrDefaultAsync(u => u.Username == user.NumeroDocumento);

            if (userDb == null)
            {
                ModelState.AddModelError("NumeroDocumento", "Usuario incorrecto.");
                return View(user);
            }

            if (userDb.BloqueadoHasta.HasValue)
            {
                if (userDb.BloqueadoHasta > DateTime.UtcNow)
                {
                    return RedirectToAction("AccountBlocked");
                }
                else
                {
                    userDb.CVF = 0;
                    userDb.BloqueadoHasta = null;
                    await _appDbContext.SaveChangesAsync();
                }
            }
            var result = _hasher.VerifyHashedPassword(null!, userDb.PasswordHash, user.Password);
            if (result == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed)
            {
                userDb.CVF += 1;

                if(userDb.CVF >= maxIntentos)
                {
                    userDb.BloqueadoHasta = DateTime.UtcNow.AddMinutes(minutosBloqueo);
                    await _appDbContext.SaveChangesAsync();
                    return RedirectToAction("AccountBlocked");
                }
                await _appDbContext.SaveChangesAsync();
                ModelState.AddModelError("Password", "Contraseña incorrecta.");
                return View(user);
            }

            userDb.CVF = 0;
            userDb.BloqueadoHasta = null;
            await _appDbContext.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userDb.NombreCompleto),
                new Claim(ClaimTypes.NameIdentifier, userDb.Username),
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity)
                );

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ActivatedAccount()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        [Authorize]
        [HttpPost]
        public IActionResult ExtendSession()
        {
            return Ok();
        }
    }
}   
