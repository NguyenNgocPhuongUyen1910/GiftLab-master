using GiftLab.Data;
using GiftLab.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiftLab.Controllers
{
    public class AccountController : Controller
    {
        private readonly GiftLabDbContext _context;

        public AccountController(GiftLabDbContext context)
        {
            _context = context;
        }

        // =================== LOGIN ===================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 1️⃣ Tìm account theo email
            var account = await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a =>
                    a.Email == model.Email &&
                    a.Password == model.Password &&   // (chưa hash – đồ án OK)
                    a.Active == true
                );

            if (account == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View(model);
            }

            // 2️⃣ Lưu session
            HttpContext.Session.SetInt32("AccountID", account.AccountID);
            HttpContext.Session.SetString("FullName", account.Fullname ?? "");
            HttpContext.Session.SetString("Email", account.Email ?? "");
            HttpContext.Session.SetString("Role", account.Role?.RoleName ?? "");

            // 3️⃣ Điều hướng theo quyền
            if (account.Role?.RoleName == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }

        // =================== LOGOUT ===================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        // 2. Trang Đăng ký
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 1️⃣ Kiểm tra Email đã tồn tại chưa
            var existEmail = await _context.Accounts
                .AnyAsync(a => a.Email == model.Email);

            if (existEmail)
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng");
                return View(model);
            }

            // 2️⃣ Lấy Role = Customer (RoleID = 1)
            var customerRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleID == 1);

            if (customerRole == null)
            {
                ModelState.AddModelError("", "Không tìm thấy Role Customer");
                return View(model);
            }

            // 3️⃣ Tạo Account mới
            var newAccount = new GiftLab.Data.Entities.Account
            {
                AccountID = _context.Accounts.Any()
    ? _context.Accounts.Max(a => a.AccountID) + 1
    : 1,
                Email = model.Email.Trim(),
                Password = model.Password, // (đồ án: chưa hash)
                Fullname = $"{model.Ho} {model.Ten}",
                Active = true,
                RoleID = 3,
                CreateDate = DateTime.Now
            };

            // 4️⃣ Lưu DB
            _context.Accounts.Add(newAccount);
            await _context.SaveChangesAsync();

            // 5️⃣ Redirect về Login
            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login", "Account");
        }


        // =================== FORGOT PASSWORD ===================

        // 1️⃣ Nhập email
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Email == model.Email && a.Active == true);

            // ⚠️ KHÔNG tiết lộ email có tồn tại hay không
            if (account != null)
            {
                // Với đồ án: cho reset trực tiếp (KHÔNG TOKEN)
                TempData["ResetEmail"] = model.Email;
                return RedirectToAction("ResetPassword");
            }

            ViewBag.Message = "Nếu email tồn tại, chúng tôi đã gửi hướng dẫn đặt lại mật khẩu.";
            return View(model);
        }

        // 2️⃣ Trang đặt lại mật khẩu
        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (TempData["ResetEmail"] == null)
                return RedirectToAction("ForgotPassword");

            var model = new ResetPasswordViewModel
            {
                Email = TempData["ResetEmail"]!.ToString()!
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Email == model.Email && a.Active == true);

            if (account == null)
            {
                ModelState.AddModelError("", "Email không tồn tại");
                return View(model);
            }

            // 🔑 Cập nhật mật khẩu mới
            account.Password = model.NewPassword;
            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đặt lại mật khẩu thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        // =================== PROFILE ===================

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var accountId = HttpContext.Session.GetInt32("AccountID");
            if (accountId == null)
                return RedirectToAction("Login");

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountID == accountId);

            if (account == null)
                return RedirectToAction("Login");

            var model = new UpdateProfileViewModel
            {
                AccountID = account.AccountID,
                Fullname = account.Fullname ?? "",
                Email = account.Email ?? "",
                Phone = account.Phone
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetInt32("AccountID") == null)
                return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var accountId = HttpContext.Session.GetInt32("AccountID");
            if (accountId == null)
                return RedirectToAction("Login");

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountID == accountId);

            if (account == null)
                return RedirectToAction("Login");

            if (account.Password != model.CurrentPassword)
            {
                ModelState.AddModelError("", "Mật khẩu hiện tại không đúng");
                return View(model);
            }

            account.Password = model.NewPassword;
            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công";
            return RedirectToAction("Profile");
        }
        // =================== PROFILE (POST) ===================

        [HttpPost]
        public async Task<IActionResult> Profile(UpdateProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var accountId = HttpContext.Session.GetInt32("AccountID");
            if (accountId == null)
                return RedirectToAction("Login");

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountID == accountId);

            if (account == null)
                return RedirectToAction("Login");

            // Cập nhật thông tin
            account.Fullname = model.Fullname;
            account.Phone = model.Phone;

            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();

            // Cập nhật lại session hiển thị header
            HttpContext.Session.SetString("FullName", account.Fullname ?? "");

            ViewBag.Success = "Cập nhật thông tin thành công ✔";
            return View(model);
        }


        // 4. Trang Đơn hàng của tôi
        [Route("account/orders")]
        public IActionResult Orders()
        {
            ViewData["Title"] = "Đơn hàng của tôi";
            return View();
        }

        // 5. Chi tiết đơn hàng
        [Route("account/orders/{id}")]
        public IActionResult OrderDetails(int id)
        {
            ViewData["Title"] = "Chi tiết đơn hàng #" + id;
            ViewData["OrderId"] = id;
            return View();
        }
    }
}