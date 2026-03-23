using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.web.ViewModels;

namespace PruebaTecnica.web.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        [HttpGet]
        public IActionResult Profile()
        {
            var viewModel = new UserProfileModel();

            return View(viewModel);
        }
        public IActionResult Responsibilities(int id)
        {
            return View();
        }
        public IActionResult History(int id)
        {
            return View();
        }
    }
}
