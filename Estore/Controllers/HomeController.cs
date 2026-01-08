using Estore.Data;
using Estore.HomeVM;
using Estore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Estore.Controllers
{
    public class HomeController : Controller
    {
        private EstoreDbContext _context { get; }
        public HomeController(EstoreDbContext context)
        {
            _context= context;
        }
        public IActionResult Index()
        {
            List<Product> products = _context.Products.Where(p => !p.IsDeleted)
                .Include(c => c.Category).Include(pi=>pi.Images).ToList();
            List<Category> categories= _context.Categories.Where(c => !c.IsDeleted).ToList();
            HomeViewModel model = new HomeViewModel
            {
                Products=products,
                Categories=categories

            };
            return View();
        }
    }
}
