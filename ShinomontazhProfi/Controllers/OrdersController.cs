using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShinomontazhProfi.Data;
using ShinomontazhProfi.Models;

namespace ShinomontazhProfi.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search)
        {
            var orders = _context.Orders.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();

                orders = orders.Where(o =>
                    o.Client.ToLower().Contains(search) ||
                    o.Phone.Contains(search) ||
                    o.Car.ToLower().Contains(search) ||
                    o.Master.ToLower().Contains(search) ||
                    o.Services.ToLower().Contains(search) ||
                    o.Products.ToLower().Contains(search) ||
                    o.Date.ToString().Contains(search)
                );
            }

            return View(orders.OrderByDescending(o => o.Date).ToList());
        }

        [HttpGet]
        public IActionResult Search(string term)
        {
            var orders = _context.Orders.AsQueryable();

            if (!string.IsNullOrWhiteSpace(term))
            {
                term = term.Trim();

                orders = orders.Where(o =>
                    (o.Client != null && EF.Functions.Like(o.Client, $"%{term}%")) ||
                    (o.Phone != null && EF.Functions.Like(o.Phone, $"%{term}%")) ||
                    (o.Car != null && EF.Functions.Like(o.Car, $"%{term}%")) ||
                    (o.Master != null && EF.Functions.Like(o.Master, $"%{term}%")) ||
                    (o.Services != null && EF.Functions.Like(o.Services, $"%{term}%")) ||
                    (o.Products != null && EF.Functions.Like(o.Products, $"%{term}%")) ||
                    o.Date.ToString().Contains(term)
                );
            }

            return PartialView("_OrdersTable",
                orders.OrderByDescending(o => o.Date).ToList());
        }



        [HttpPost]
        public IActionResult Add(Order order)
        {
            if (order.Date == DateTime.MinValue)
                order.Date = DateTime.Now;

            _context.Orders.Add(order);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Edit(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        public IActionResult Edit(Order order)
        {
            _context.Orders.Update(order);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
