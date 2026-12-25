using ardakgulproje.Data;
using ardakgulproje.Models;
using Microsoft.AspNetCore.Mvc;

namespace ardakgulproje.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                ToplamDemirbas = _context.Demirbaslar.Count(d => d.IsDeleted == false),
                ZimmetliDemirbas = _context.Demirbaslar.Count(d => d.IsDeleted == false && d.ZimmetliMi == true),
                BostaDemirbas = _context.Demirbaslar.Count(d => d.IsDeleted == false && d.ZimmetliMi == false),
                ToplamAriza = _context.ArizaKayitlari.Count(),
                SonEklenenler = _context.Demirbaslar
                    .Where(d => d.IsDeleted == false)
                    .OrderByDescending(d => d.Id)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }
    }
}