using KleverFruitMVC.Data;
using KleverFruitMVC.Helpers;
using KleverFruitMVC.Models;
using KleverFruitMVC.Models.ViewModels;
using KleverFruitMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Controllers;

public class CartController(AppDbContext db, UserManager<ApplicationUser> userManager, IVnPayService vnPay, IConfiguration config) : Controller
{
    private const string CartKey = "KleverFruitCart";

    private List<CartItemViewModel> GetCart() => HttpContext.Session.GetObject<List<CartItemViewModel>>(CartKey) ?? [];
    private void SaveCart(List<CartItemViewModel> cart) => HttpContext.Session.SetObject(CartKey, cart);

    private Task<List<Voucher>> GetActiveVouchersAsync() => db.Vouchers
        .Where(v => v.IsActive && v.ExpiryDate >= DateTime.Now && v.UsedCount < v.UsageLimit)
        .OrderBy(v => v.MinOrderAmount).ToListAsync();

    private List<CartItemViewModel> SetCartItemQty(int variantId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.VariantId == variantId);
        if (item != null)
        {
            if (quantity <= 0) cart.Remove(item); else item.Quantity = quantity;
            SaveCart(cart);
        }
        return cart;
    }

    private async Task<(Voucher? Voucher, string? Error)> FindValidVoucherAsync(string? code, decimal subtotal)
    {
        var norm = (code ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(norm)) return (null, "Vui lòng nhập mã giảm giá.");
        var v = await db.Vouchers.FirstOrDefaultAsync(x => x.Code.ToUpper() == norm);
        if (v == null) return (null, $"Mã '{norm}' không tồn tại trong hệ thống.");
        if (!v.IsActive) return (null, $"Mã '{norm}' hiện đang tạm ngưng áp dụng.");
        if (v.ExpiryDate < DateTime.Now) return (null, $"Mã '{norm}' đã hết hạn sử dụng.");
        if (v.UsedCount >= v.UsageLimit) return (null, $"Mã '{norm}' đã hết lượt sử dụng.");
        if (subtotal < v.MinOrderAmount) return (null, $"Đơn hàng cần tối thiểu {v.MinOrderAmount:N0}₫ để dùng mã '{norm}'.");
        return (v, null);
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ActiveVouchers = await GetActiveVouchersAsync();
        return View(GetCart());
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int variantId, int quantity = 1)
    {
        quantity = Math.Max(1, quantity);
        var v = await db.ProductVariants.Include(x => x.Product).FirstOrDefaultAsync(x => x.Id == variantId);
        if (v?.Product == null) return Json(new { success = false, message = "Không tìm thấy sản phẩm." });

        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.VariantId == variantId);
        if (item != null) item.Quantity += quantity;
        else cart.Add(new CartItemViewModel
        {
            ProductId = v.ProductId, VariantId = v.Id, ProductName = v.Product.Name,
            VariantName = v.WeightOrSize, ImageUrl = v.Product.ImageUrl, UnitPrice = v.EffectivePrice, Quantity = quantity
        });

        SaveCart(cart);
        return Json(new
        {
            success = true, totalItems = cart.Sum(x => x.Quantity), totalAmount = $"{cart.Sum(x => x.LineTotal):N0}₫",
            productName = v.Product.Name, variantName = v.WeightOrSize, imageUrl = v.Product.ImageUrl,
            unitPrice = $"{v.EffectivePrice:N0}₫", itemQty = cart.First(c => c.VariantId == variantId).Quantity,
            message = $"Đã thêm {v.Product.Name} ({v.WeightOrSize}) vào giỏ hàng!"
        });
    }

    [HttpPost]
    public IActionResult UpdateItemAjax(int variantId, int quantity)
    {
        var cart = SetCartItemQty(variantId, quantity);
        return Json(new
        {
            success = true, totalItems = cart.Sum(x => x.Quantity),
            totalAmount = $"{cart.Sum(x => x.LineTotal):N0}₫",
            itemQty = cart.FirstOrDefault(x => x.VariantId == variantId)?.Quantity ?? 0
        });
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int variantId, int quantity) { SetCartItemQty(variantId, quantity); return RedirectToAction(nameof(Index)); }

    [HttpPost]
    public IActionResult Remove(int variantId) { SetCartItemQty(variantId, 0); return RedirectToAction(nameof(Index)); }

    [HttpPost]
    public async Task<IActionResult> ValidateVoucher(string code)
    {
        var cart = GetCart();
        if (!cart.Any()) return Json(new { success = false, message = "Giỏ hàng đang trống." });

        var subtotal = cart.Sum(x => x.LineTotal);
        var (v, err) = await FindValidVoucherAsync(code, subtotal);
        if (v == null) return Json(new { success = false, message = err });

        var discount = v.CalculateDiscount(subtotal);
        var finalTotal = Math.Max(0, subtotal + Math.Round(subtotal * 0.05m) - discount);
        return Json(new
        {
            success = true, code = v.Code, discountAmount = discount,
            discountFormatted = $"-{discount:N0}₫", finalTotalFormatted = $"{finalTotal:N0}₫",
            message = $"Áp dụng mã {v.Code} thành công (giảm {discount:N0}₫)!"
        });
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = GetCart();
        if (!cart.Any()) { TempData["Error"] = "Giỏ hàng của bạn đang trống."; return RedirectToAction(nameof(Index)); }

        var vm = new CheckoutViewModel
        {
            CartItems = cart, Stores = await db.Stores.Where(s => s.IsActive).OrderBy(s => s.City).ToListAsync(),
            ActiveVouchers = await GetActiveVouchersAsync(), StoreId = HttpContext.Session.GetInt32("SelectedStoreId")
        };
        if (User.Identity?.IsAuthenticated == true && await userManager.GetUserAsync(User) is { } user)
        {
            vm.CustomerName = user.FullName; vm.Phone = user.PhoneNumber ?? "";
            vm.Email = user.Email; vm.ShippingAddress = user.Address ?? "";
        }
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel vm)
    {
        var cart = GetCart();
        if (!cart.Any()) return RedirectToAction(nameof(Index));
        if (!ModelState.IsValid)
        {
            vm.CartItems = cart; vm.Stores = await db.Stores.Where(s => s.IsActive).ToListAsync();
            vm.ActiveVouchers = await GetActiveVouchersAsync();
            return View(vm);
        }

        var subtotal = cart.Sum(x => x.LineTotal);
        decimal discount = 0; string? appliedCode = null;
        if (!string.IsNullOrWhiteSpace(vm.VoucherCode))
        {
            var (v, _) = await FindValidVoucherAsync(vm.VoucherCode, subtotal);
            if (v != null) { discount = v.CalculateDiscount(subtotal); appliedCode = v.Code; v.UsedCount += 1; }
        }

        var order = new Order
        {
            OrderCode = "KF" + DateTime.Now.ToString("yyyyMMddHHmmss"),
            UserId = User.Identity?.IsAuthenticated == true ? userManager.GetUserId(User) : null,
            CustomerName = vm.CustomerName, Phone = vm.Phone, Email = vm.Email,
            ShippingAddress = vm.DeliveryMethod == "Pickup" ? "Nhận trực tiếp tại cửa hàng" : vm.ShippingAddress,
            DeliveryMethod = vm.DeliveryMethod, StoreId = vm.StoreId, PaymentMethod = vm.PaymentMethod,
            PaymentStatus = "Unpaid", Status = "Pending", Note = vm.Note,
            VoucherCode = appliedCode, DiscountAmount = discount,
            TotalAmount = Math.Max(0, subtotal + Math.Round(subtotal * 0.05m) - discount),
            CreatedAt = DateTime.Now,
            OrderItems = cart.Select(c => new OrderItem
            {
                ProductId = c.ProductId, ProductVariantId = c.VariantId, ProductName = c.ProductName,
                VariantName = c.VariantName, UnitPrice = c.UnitPrice, Quantity = c.Quantity
            }).ToList()
        };
        db.Orders.Add(order);

        // Tự động trừ tồn kho & ghi Nhật ký kho
        foreach (var item in cart)
        {
            var v = await db.ProductVariants.FindAsync(item.VariantId);
            if (v != null && v.StockQuantity >= item.Quantity)
            {
                v.StockQuantity -= item.Quantity;
                db.InventoryLogs.Add(new InventoryLog
                {
                    ProductVariantId = v.Id, ProductName = item.ProductName, VariantName = item.VariantName,
                    ChangeQuantity = -item.Quantity, StockAfter = v.StockQuantity,
                    Reason = $"Xuất bán đơn hàng {order.OrderCode}", CreatedBy = vm.CustomerName, CreatedAt = DateTime.Now
                });
            }
        }

        await db.SaveChangesAsync();
        HttpContext.Session.Remove(CartKey);

        if (vm.PaymentMethod == "VNPay" && vnPay.IsConfigured()) return Redirect(vnPay.CreatePaymentUrl(order, HttpContext));
        if (vm.PaymentMethod is "VNPay" or "VietQR") return RedirectToAction(nameof(QrPayment), new { code = order.OrderCode });
        return RedirectToAction(nameof(OrderSuccess), new { code = order.OrderCode });
    }

    [HttpGet]
    public async Task<IActionResult> QrPayment(string code)
    {
        var order = await db.Orders.Include(o => o.OrderItems).Include(o => o.Store).FirstOrDefaultAsync(o => o.OrderCode == code);
        if (order == null) return RedirectToAction("Index", "Home");

        var bankId = config["BankQr:BankId"] ?? "MB";
        var accountNo = config["BankQr:AccountNo"] ?? "0123456789";
        var accountName = config["BankQr:AccountName"] ?? "KLEVER FRUIT VIETNAM";
        ViewBag.QrImageUrl = $"https://img.vietqr.io/image/{bankId}-{accountNo}-compact2.png?amount={(long)order.TotalAmount}&addInfo={Uri.EscapeDataString($"Thanh toan {order.OrderCode}")}&accountName={Uri.EscapeDataString(accountName)}";
        ViewBag.BankName = config["BankQr:BankName"] ?? "MB Bank";
        ViewBag.AccountNo = accountNo; ViewBag.AccountName = accountName;
        ViewBag.IsVnPayConfigured = vnPay.IsConfigured();
        return View(order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmQrPayment(string code)
    {
        var order = await db.Orders.FirstOrDefaultAsync(o => o.OrderCode == code);
        if (order == null) return RedirectToAction("Index", "Home");
        order.PaymentStatus = "Paid"; order.Status = "Confirmed";
        order.VnPayTransactionNo = "QR" + DateTime.Now.ToString("HHmmssfff"); order.PaidAt = DateTime.Now;
        await db.SaveChangesAsync();
        TempData["VnPaySuccess"] = $"Đã xác nhận thanh toán QR thành công! Mã giao dịch: {order.VnPayTransactionNo}";
        return RedirectToAction(nameof(OrderSuccess), new { code = order.OrderCode });
    }

    [HttpGet]
    public async Task<IActionResult> VnPayReturn()
    {
        var res = vnPay.PaymentExecute(Request.Query);
        var order = await db.Orders.FirstOrDefaultAsync(o => o.OrderCode == res.OrderCode);
        if (order == null) { TempData["Error"] = "Không tìm thấy đơn hàng tương ứng với giao dịch VNPay."; return RedirectToAction("Index", "Home"); }

        if (res.Success)
        {
            order.PaymentStatus = "Paid"; order.Status = "Confirmed";
            order.VnPayTransactionNo = res.TransactionId; order.PaidAt = DateTime.Now;
            await db.SaveChangesAsync();
            TempData["VnPaySuccess"] = $"Thanh toán VNPay thành công! Mã giao dịch: {res.TransactionId}";
            return RedirectToAction(nameof(OrderSuccess), new { code = order.OrderCode });
        }
        order.PaymentStatus = "Failed"; await db.SaveChangesAsync();
        ViewBag.Message = res.Message; ViewBag.ResponseCode = res.VnPayResponseCode;
        return View("PaymentFail", order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RetryVnPay(string code)
    {
        var order = await db.Orders.FirstOrDefaultAsync(o => o.OrderCode == code);
        if (order == null || order.PaymentStatus == "Paid") return RedirectToAction("Index", "Home");
        return vnPay.IsConfigured() ? Redirect(vnPay.CreatePaymentUrl(order, HttpContext)) : RedirectToAction(nameof(QrPayment), new { code = order.OrderCode });
    }

    public async Task<IActionResult> OrderSuccess(string code)
    {
        var order = await db.Orders.Include(o => o.OrderItems).Include(o => o.Store).FirstOrDefaultAsync(o => o.OrderCode == code);
        return order == null ? RedirectToAction("Index", "Home") : View(order);
    }

    [Authorize]
    public async Task<IActionResult> MyOrders()
    {
        var uid = userManager.GetUserId(User);
        return View(await db.Orders.Include(o => o.OrderItems).Include(o => o.Store)
            .Where(o => o.UserId == uid).OrderByDescending(o => o.CreatedAt).ToListAsync());
    }
}
