using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FloralShop.Models;

public class OrderController : Controller
{
    private readonly AppDbContext _context;

    public OrderController(AppDbContext context)
    {
        _context = context;
    }

    // Customer: Order History
    public IActionResult OrderHistory()
    {
        var userId = GetCurrentUserId();
        var orders = _context.Orders
                    .Where(o => o.UserID == userId)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList();

        return View(orders);
    }

    // Customer/Admin: View Order Details
    public IActionResult ViewOrder(int id)
    {
        var order = _context.Orders
                        .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Bouquet)
                        .Include(o => o.User)
                        .FirstOrDefault(o => o.OrderID == id);

        if (order == null)
            return NotFound();

        return View(order);
    }

    // Admin: Update Order Status
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateOrderStatus(int OrderID, string OrderStatus, string PaymentStatus)
    {
        var order = _context.Orders.Find(OrderID);
        if (order == null) return NotFound();

        order.OrderStatus = OrderStatus;
        order.PaymentStatus = PaymentStatus;
        _context.SaveChanges();

        TempData["Success"] = "Order updated successfully!";
        return RedirectToAction("AdminOrders");
    }

    // Admin: List All Orders
    public IActionResult AdminOrders()
    {
        var orders = _context.Orders
                        .Include(o => o.User)
                        .OrderByDescending(o => o.CreatedAt)
                        .ToList();

        return View(orders);
    }

    private int GetCurrentUserId()
    {
        return int.Parse(HttpContext.User.FindFirst("UserID").Value);
    }
}
