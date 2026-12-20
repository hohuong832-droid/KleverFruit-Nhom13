using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class VouchersController : Controller
{
    private readonly AppDbContext _db;
    public VouchersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Vouchers.OrderByDescending(v => v.Id).ToListAsync());

    [HttpGet]
    public IActionResult Create() => View(new Voucher { ExpiryDate = DateTime.Now.AddMonths(3) });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Voucher model)
    {
        model.Code = (model.Code ?? "").Trim().ToUpperInvariant();
        if (await _db.Vouchers.AnyAsync(v => v.Code.ToUpper() == model.Code))
        {
            ModelState.AddModelError("Code", "Mã Voucher này đã tồn tại.");
        }
        if (!ModelState.IsValid) return View(model);

        _db.Vouchers.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Đã tạo mã giảm giá {model.Code}!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var v = await _db.Vouchers.FindAsync(id);
        if (v == null) return NotFound();
        return View(v);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Voucher model)
    {
        model.Code = (model.Code ?? "").Trim().ToUpperInvariant();
        if (!ModelState.IsValid) return View(model);

        var v = await _db.Vouchers.FindAsync(model.Id);
        if (v == null) return NotFound();

        v.Code = model.Code;
        v.Title = model.Title;
        v.Description = model.Description;
        v.DiscountType = model.DiscountType;
        v.DiscountValue = model.DiscountValue;
        v.MinOrderAmount = model.MinOrderAmount;
        v.MaxDiscountAmount = model.MaxDiscountAmount;
        v.UsageLimit = model.UsageLimit;
        v.ExpiryDate = model.ExpiryDate;
        v.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật mã {v.Code}!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var v = await _db.Vouchers.FindAsync(id);
        if (v != null)
        {
            v.IsActive = !v.IsActive;
            await _db.SaveChangesAsync();
            TempData["Success"] = v.IsActive ? $"Đã bật mã {v.Code}." : $"Đã tạm tắt mã {v.Code}.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var v = await _db.Vouchers.FindAsync(id);
        if (v != null)
        {
            _db.Vouchers.Remove(v);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa mã giảm giá.";
        }
        return RedirectToAction(nameof(Index));
    }
}
