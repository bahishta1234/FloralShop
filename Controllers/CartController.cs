using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FloralShop.Models;

public class CartController : Controller
{
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    // GET: View Cart
    public IActionResult ViewCart()
    {
        var userId = GetCurrentUserId();

        var cartItems = _context.Cart
                        .Include(c => c.Bouquet)
                        .Where(c => c.UserID == userId)
                        .ToList();

        var totalAmount = cartItems.Sum(c => c.Quantity * c.Bouquet.Price);

        ViewBag.TotalAmount = totalAmount;

        return View(cartItems);
    }

    // POST: Add to Cart
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddToCart(int BouquetID, int Quantity = 1)
    {
        var userId = GetCurrentUserId();

        var bouquet = _context.Bouquets.Find(BouquetID);
        if (bouquet == null)
            return NotFound();

        var cartItem = _context.Cart
                        .FirstOrDefault(c => c.UserID == userId && c.BouquetID == BouquetID);

        if (cartItem != null)
        {
            cartItem.Quantity += Quantity;
        }
        else
        {
            cartItem = new Cart
            {
                UserID = userId,
                BouquetID = BouquetID,
                Quantity = Quantity,
                AddedAt = DateTime.Now
            };
            _context.Cart.Add(cartItem);
        }

        _context.SaveChanges();

        TempData["Success"] = $"{bouquet.Name} added to cart!";
        return RedirectToAction("ViewCart");
    }

    // POST: Update Quantity
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateCart(int CartID, int Quantity)
    {
        var cartItem = _context.Cart.Find(CartID);
        if (cartItem == null) return NotFound();

        if (Quantity <= 0)
            _context.Cart.Remove(cartItem);
        else
            cartItem.Quantity = Quantity;

        _context.SaveChanges();

        return RedirectToAction("ViewCart");
    }

    // GET: Remove Item
    public IActionResult RemoveFromCart(int CartID)
    {
        var cartItem = _context.Cart.Find(CartID);
        if (cartItem == null) return NotFound();

        _context.Cart.Remove(cartItem);
        _context.SaveChanges();

        return RedirectToAction("ViewCart");
    }

    // Helper: Get Current Logged-in User ID
    private int GetCurrentUserId()
    {
        // Example: fetch from session or identity
        // Replace with your auth system
        return int.Parse(HttpContext.User.FindFirst("UserID").Value);
    }
}
