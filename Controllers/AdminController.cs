using FloralShop.Data;
using FloralShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Controllers
{
    public class AdminController : Controller
    {
        private readonly FlowerShopContext _context;

        public AdminController(FlowerShopContext context)
        {
            _context = context;
        }

        // ================= DASHBOARD =================
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
                return RedirectToAction("Login", "User");

            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalCustomers = await _context.Customers.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalBouquets = await _context.Bouquets.CountAsync();

            var latestOrders = await _context.Orders
                .Include(o => o.Cust)
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .Select(o => new
                {
                    OrderID = o.OrderId,
                    CustomerName = o.Cust.FName + " " + o.Cust.LName,
                    o.TotalAmount,
                    o.OrderDate,
                    o.Status
                }).ToListAsync();

            ViewBag.LatestOrders = latestOrders;
            return View();
        }

        // ================= BOUQUETS CRUD =================
        public async Task<IActionResult> Bouquets()
        {
            var bouquets = await _context.Bouquets.Include(b => b.Occ).ToListAsync();
            return View(bouquets);
        }

        public IActionResult AddBouquet()
        {
            ViewBag.Occasions = _context.OccasionsMasters.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddBouquet(Bouquet model)
        {
            _context.Bouquets.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Bouquets");
        }

        public async Task<IActionResult> EditBouquet(int id)
        {
            var bouquet = await _context.Bouquets.FindAsync(id);
            ViewBag.Occasions = _context.OccasionsMasters.ToList();
            return View(bouquet);
        }

        [HttpPost]
        public async Task<IActionResult> EditBouquet(Bouquet model)
        {
            _context.Bouquets.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Bouquets");
        }

        public async Task<IActionResult> DeleteBouquet(int id)
        {
            var bouquet = await _context.Bouquets.FindAsync(id);
            _context.Bouquets.Remove(bouquet);
            await _context.SaveChangesAsync();
            return RedirectToAction("Bouquets");
        }

        // ================= OCCASIONS CRUD =================
        public async Task<IActionResult> Occasions()
        {
            var occasions = await _context.OccasionsMasters.ToListAsync();
            return View(occasions);
        }

        public IActionResult AddOccasion()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddOccasion(OccasionsMaster model)
        {
            _context.OccasionsMasters.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Occasions");
        }

        public async Task<IActionResult> EditOccasion(int id)
        {
            var occ = await _context.OccasionsMasters.FindAsync(id);
            return View(occ);
        }

        [HttpPost]
        public async Task<IActionResult> EditOccasion(OccasionsMaster model)
        {
            _context.OccasionsMasters.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Occasions");
        }

        public async Task<IActionResult> DeleteOccasion(int id)
        {
            var occ = await _context.OccasionsMasters.FindAsync(id);
            _context.OccasionsMasters.Remove(occ);
            await _context.SaveChangesAsync();
            return RedirectToAction("Occasions");
        }

        // ================= MESSAGES CRUD =================
        public async Task<IActionResult> Messages()
        {
            var messages = await _context.Messages.Include(m => m.Occ).ToListAsync();
            return View(messages);
        }

        public IActionResult AddMessage()
        {
            ViewBag.Occasions = _context.OccasionsMasters.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddMessage(Message model)
        {
            _context.Messages.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Messages");
        }

        public async Task<IActionResult> EditMessage(int id)
        {
            var msg = await _context.Messages.FindAsync(id);
            ViewBag.Occasions = _context.OccasionsMasters.ToList();
            return View(msg);
        }

        [HttpPost]
        public async Task<IActionResult> EditMessage(Message model)
        {
            _context.Messages.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Messages");
        }

        public async Task<IActionResult> DeleteMessage(int id)
        {
            var msg = await _context.Messages.FindAsync(id);
            _context.Messages.Remove(msg);
            await _context.SaveChangesAsync();
            return RedirectToAction("Messages");
        }

        // ================= BOUQUETS CRUD =================

        // List all Bouquets
        public async Task<IActionResult> Bouquets()
        {
            // Include Occasion for display
            var bouquets = await _context.Bouquets.Include(b => b.Occ).ToListAsync();
            return View(bouquets);
        }

        // Show Add Bouquet Form
        [HttpGet]
        public IActionResult AddBouquet()
        {
            ViewBag.Occasions = _context.OccasionsMasters.ToList();
            return View();
        }

        // Handle Add Bouquet POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBouquet(Bouquet model)
        {
            if (ModelState.IsValid)
            {
                _context.Bouquets.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Bouquet added successfully!";
                return RedirectToAction("Bouquets");
            }

            ViewBag.Occasions = _context.OccasionsMasters.ToList();
            return View(model);
        }

        // Show Edit Bouquet Form
        [HttpGet]
        public async Task<IActionResult> EditBouquet(int id)
        {
            var bouquet = await _context.Bouquets.FindAsync(id);
            if (bouquet == null) return NotFound();

            ViewBag.Occasions = _context.OccasionsMasters.ToList();
            return View(bouquet);
        }

        // Handle Edit Bouquet POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBouquet(Bouquet model)
        {
            if (ModelState.IsValid)
            {
                _context.Bouquets.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Bouquet updated successfully!";
                return RedirectToAction("Bouquets");
            }

            ViewBag.Occasions = _context.OccasionsMasters.ToList();
            return View(model);
        }

        // Delete Bouquet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBouquet(int id)
        {
            var bouquet = await _context.Bouquets.FindAsync(id);
            if (bouquet != null)
            {
                _context.Bouquets.Remove(bouquet);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Bouquet deleted successfully!";
            }
            return RedirectToAction("Bouquets");
        }











        // ================= ORDERS VIEW + STATUS UPDATE =================
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.Cust)
                .ToListAsync();
            return View(orders);
        }

        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Orders");
        }
    }
}


