using Microsoft.AspNetCore.Mvc;
using demo3.DataAccess;
using demo3.Models;
using System.Security.Claims;

public class VoucherController : Controller
{
    private readonly ApplicationDbContext _db;

    public VoucherController(ApplicationDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // 🔥 voucher user đã lưu
        var myVoucherIds = _db.UserVouchers
            .Where(x => x.UserId == userId)
            .Select(x => x.VoucherId)
            .ToList();

        // 🔥 voucher của tôi
        var myVouchers = _db.Vouchers
            .Where(v => myVoucherIds.Contains(v.Id))
            .ToList();

        // 🔥 voucher chưa lưu
        var availableVouchers = _db.Vouchers
            .Where(v => !myVoucherIds.Contains(v.Id))
            .ToList();

        ViewBag.MyVouchers = myVouchers;

        return View(availableVouchers);
    }

    // ================= SAVE =================
    public IActionResult Save(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var exist = _db.UserVouchers
            .FirstOrDefault(x => x.UserId == userId && x.VoucherId == id);

        if (exist == null)
        {
            _db.UserVouchers.Add(new UserVoucher
            {
                UserId = userId,
                VoucherId = id
            });

            _db.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}