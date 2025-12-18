using Microsoft.AspNetCore.Mvc;
using GiftLab.ViewModels;
using GiftLab.Data;
using System.Text.Json;

namespace GiftLab.Controllers
{
    public class CartController : Controller
    {
        private readonly GiftLabDbContext _context;
        private const string CART_KEY = "CART";

        public CartController(GiftLabDbContext context)
        {
            _context = context;
        }

        // =========================
        // 🔐 LẤY GIỎ HÀNG TỪ SESSION
        // =========================
        private List<CartItemViewModel> GetCart()
        {
            var data = HttpContext.Session.GetString(CART_KEY);

            if (string.IsNullOrEmpty(data))
                return new List<CartItemViewModel>();

            var cart = JsonSerializer.Deserialize<List<CartItemViewModel>>(data)
                       ?? new List<CartItemViewModel>();

            // Chuẩn hóa ImagePath: bỏ dấu ~ nếu có
            foreach (var item in cart)
            {
                if (!string.IsNullOrEmpty(item.ImagePath) && item.ImagePath.StartsWith("~"))
                {
                    item.ImagePath = item.ImagePath.Substring(1);
                }
            }

            return cart;
        }


        private void SaveCart(List<CartItemViewModel> cart)
        {
            HttpContext.Session.SetString(CART_KEY, JsonSerializer.Serialize(cart));
        }

        // =========================
        // 🛒 XEM GIỎ HÀNG
        // =========================
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("AccountID") == null)
                return RedirectToAction("Login", "Account");

            return View(GetCart());
        }

        // =========================
        // ➕ THÊM VÀO GIỎ (THEO PRODUCT)
        // =========================
        [HttpPost]
        public IActionResult Add(int productId, int quantity)
        {
            if (HttpContext.Session.GetInt32("AccountID") == null)
                return Unauthorized();

            var product = _context.Products
                .Where(p => p.ProductID == productId)
                .Select(p => new
                {
                    p.ProductID,
                    p.ProductName,
                    p.Thumb,
                    Price = p.Price ?? 0
                })
                .FirstOrDefault();

            if (product == null)
                return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                item.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemViewModel
                {
                    ProductId = product.ProductID,
                    ProductName = product.ProductName,
                    ImagePath = product.Thumb,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            SaveCart(cart);

            return Ok(new { count = cart.Sum(x => x.Quantity) });
        }

        // =========================
        // ✏️ CẬP NHẬT SỐ LƯỢNG (PRODUCT)
        // =========================
        [HttpPost]
        public IActionResult Update(int productId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item == null)
                return NotFound();

            item.Quantity = Math.Max(1, quantity);
            SaveCart(cart);

            return Ok(new
            {
                success = true,
                totalQuantity = cart.Sum(x => x.Quantity),
                itemQuantity = item.Quantity
            });
        }

        // =========================
        // ❌ XÓA SẢN PHẨM (PRODUCT)
        // =========================
        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.ProductId == productId);
            SaveCart(cart);

            return Ok(new
            {
                success = true,
                totalQuantity = cart.Sum(x => x.Quantity)
            });
        }

        // =========================
        // 🔢 SỐ LƯỢNG TRÊN ICON
        // =========================
        public IActionResult Count()
        {
            var cart = GetCart();
            return Json(cart.Sum(x => x.Quantity));
        }
    }
}
