using Microsoft.AspNetCore.Mvc;
using ShinomontazhProfi.Data;

namespace ShinomontazhProfi.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(DateTime? from, DateTime? to)
        {
            var orders = _context.Orders.AsQueryable();

            if (from.HasValue)
                orders = orders.Where(o => o.Date >= from.Value);

            if (to.HasValue)
                orders = orders.Where(o => o.Date <= to.Value);

            ViewBag.Total = orders.Sum(o => o.Sum);
            return View(orders.ToList());
        }
    }
}
