using GiftLab.Data;
using GiftLab.Models;
using GiftLab.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("admin/orders")]
public class AdminOrdersController : Controller
{
    private readonly GiftLabDbContext _context;

    public AdminOrdersController(GiftLabDbContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    public IActionResult Index(AdminOrderFilterViewModel filter)
    {
        var query = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
            .Include(o => o.TransactionStatus)
            .AsQueryable();

        // 🔍 Tìm kiếm keyword
        if (!string.IsNullOrEmpty(filter.Keyword))
        {
            query = query.Where(o =>
                o.OrderID.ToString().Contains(filter.Keyword) ||
                o.Customer!.FullName!.Contains(filter.Keyword) ||
                o.Customer.Email!.Contains(filter.Keyword)
            );
        }

        // 🎯 Lọc trạng thái
        if (!string.IsNullOrEmpty(filter.Status))
        {
            query = query.Where(o => o.TransactionStatus!.Status == filter.Status);
        }

        // 📅 Lọc ngày
        if (filter.FromDate.HasValue)
        {
            query = query.Where(o => o.OrderDate >= filter.FromDate);
        }

        if (filter.ToDate.HasValue)
        {
            query = query.Where(o => o.OrderDate <= filter.ToDate.Value.AddDays(1));
        }

        var orders = query
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new AdminOrderViewModel
            {
                OrderID = o.OrderID,
                CustomerName = o.Customer!.FullName!,
                ProductCount = o.OrderDetails.Count,
                TotalAmount = o.OrderDetails.Sum(d => d.Total ?? 0),
                Status = o.TransactionStatus!.Status!,
                OrderDate = o.OrderDate
            })
            .ToList();

        // 💰 Lọc theo tiền (sau khi đã có Total)
        if (filter.MinAmount.HasValue)
            orders = orders.Where(o => o.TotalAmount >= filter.MinAmount.Value).ToList();

        if (filter.MaxAmount.HasValue)
            orders = orders.Where(o => o.TotalAmount <= filter.MaxAmount.Value).ToList();

        ViewBag.Filter = filter;

        return View("~/Views/Admin/Orders.cshtml", orders);
    }

    [HttpGet("detail/{id}")]
    public IActionResult Detail(int id)
    {
        var order = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.TransactionStatus)
            .Include(o => o.OrderDetails)
            .FirstOrDefault(o => o.OrderID == id);

        if (order == null) return NotFound();

        var items = (from d in order.OrderDetails
                     join p in _context.Products
                     on d.ProductID equals p.ProductID
                     select new AdminOrderDetailViewModel.Item
                     {
                         ProductName = p.ProductName,
                         Quantity = d.Quantity ?? 0,
                         Price = p.Price ?? 0
                     }).ToList();

        var vm = new AdminOrderDetailViewModel
        {
            OrderID = order.OrderID,
            CustomerName = order.Customer!.FullName!,
            Email = order.Customer.Email,
            Phone = order.Customer.Phone,
            Address = order.Customer.Address,
            OrderDate = order.OrderDate,
            Status = order.TransactionStatus!.Status!,
            Items = items,
            Total = items.Sum(i => i.Total)
        };

        return Json(vm);
    }

    // ✅ 3. CẬP NHẬT TRẠNG THÁI
    [HttpPost("change-status")]
    public IActionResult ChangeStatus(int orderId, int statusId, string? note)
    {
        var order = _context.Orders.FirstOrDefault(o => o.OrderID == orderId);
        if (order == null) return NotFound();

        order.TransactionStatusID = statusId;
        order.Note = note;

        _context.SaveChanges();

        return Ok(new { success = true });
    }
}
