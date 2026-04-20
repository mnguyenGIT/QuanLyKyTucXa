using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QuanLyKyTucXa.Controllers
{
    [Authorize]
    public class TrangChuController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}