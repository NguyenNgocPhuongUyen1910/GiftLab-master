using System.Text.Json;
using GiftLab.Data;
using GiftLab.Data.Entities;
using GiftLab.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class OrderController : Controller
{
    private readonly GiftLabDbContext _context;
    private const string CART_KEY = "CART";

    public OrderController(GiftLabDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Place(string address, string paymentMethod)
    {
        var accountId = HttpContext.Session.GetInt32("AccountID");
        if (accountId == null)
            return Unauthorized();

        var email = HttpContext.Session.GetString("Email");
        if (string.IsNullOrEmpty(email))
            return Unauthorized();

        // 1️⃣ Lấy hoặc tạo Customer theo email
        var customer = _context.Customers.FirstOrDefault(c => c.Email == email);

        if (customer == null)
        {
            customer = new Customer
            {
                Email = email,
                FullName = HttpContext.Session.GetString("FullName"),
                Address = address,
                Active = true,
                CreateDate = DateTime.Now
            };
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }
        else
        {
            customer.Address = address;
            _context.SaveChanges();
        }

        // 2️⃣ Lấy giỏ hàng
        var cartJson = HttpContext.Session.GetString(CART_KEY);
        if (string.IsNullOrEmpty(cartJson))
            return BadRequest("Cart empty");

        var cart = JsonSerializer.Deserialize<List<CartItemViewModel>>(cartJson)!;

        // 3️⃣ Tạo Order
        var order = new Order
        {
            CustomerID = customer.CustomerID,
            OrderDate = DateTime.Now,
            Paid = false,
            TransactionStatusID = 1,
            Note = $"Thanh toán: {paymentMethod}"
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        // 4️⃣ OrderDetails
        foreach (var item in cart)
        {
            _context.OrderDetails.Add(new OrderDetail
            {
                OrderID = order.OrderID,
                ProductID = item.ProductId,
                Quantity = item.Quantity,
                Total = (int)(item.Price * item.Quantity)
            });
        }

        _context.SaveChanges();

        // 5️⃣ Clear cart
        HttpContext.Session.Remove(CART_KEY);

        return Ok(new { orderId = order.OrderID });
    }

    public IActionResult Success(int id)
    {
        ViewBag.OrderId = id;
        return View();
    }

    public IActionResult MyOrders()
    {
        var email = HttpContext.Session.GetString("Email");
        if (string.IsNullOrEmpty(email))
            return RedirectToAction("Login", "Account");

        var orders = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
            .Where(o => o.Customer!.Email == email)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new OrderListViewModel
            {
                OrderID = o.OrderID,
                OrderDate = o.OrderDate,
                TotalAmount = o.OrderDetails.Sum(d => d.Total ?? 0),
                Status = o.TransactionStatus != null
                    ? o.TransactionStatus.Status
                    : "Chờ xử lý"
            })
            .ToList();

        return View(orders);
    }

    public IActionResult Details(int id)
    {
        var email = HttpContext.Session.GetString("Email");
        if (string.IsNullOrEmpty(email))
            return RedirectToAction("Login", "Account");

        var order = _context.Orders
            .Include(o => o.Customer)
            .FirstOrDefault(o => o.OrderID == id && o.Customer!.Email == email);

        if (order == null)
            return NotFound();

        var details = (from d in _context.OrderDetails
                       join p in _context.Products
                       on d.ProductID equals p.ProductID
                       where d.OrderID == id
                       select new OrderDetailViewModel
                       {
                           ProductName = p.ProductName,
                           Image = p.Thumb!.Replace("~", ""),
                           Quantity = d.Quantity ?? 0,
                           Total = d.Total ?? 0
                       }).ToList();

        ViewBag.OrderId = order.OrderID;
        ViewBag.OrderDate = order.OrderDate;
        ViewBag.Status = order.TransactionStatusID;

        return View(details);
    }

}
