using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WhiteLagoon.Infrastructure.Data;
using WhiteLagoon.Web.Models;

namespace WhiteLagoon.Web.Controllers
{    
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _dbcontext;
        public HomeController(ApplicationDbContext dbcontext)
        {
            _dbcontext=dbcontext;
        }

        public IActionResult Index()
        {
            var list = _dbcontext.Villas.ToList();
            return View(list);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
