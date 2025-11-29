using System;
using System.Linq;
using System.Web.Mvc;
using ShopQuanAo.Models;

namespace ShopQuanAo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            // 1. Thống kê số liệu
            ViewBag.TotalProducts = db.Products.Count();
            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.TotalCategories = db.Categories.Count();

            // Tổng doanh thu (Nếu chưa có đơn hàng nào thì trả về 0)
            ViewBag.TotalRevenue = db.Orders.Any() ? db.Orders.Sum(o => o.TotalAmount) : 0;

            // 2. Lấy 5 đơn hàng mới nhất
            var recentOrders = db.Orders.OrderByDescending(o => o.OrderDate).Take(5).ToList();

            return View(recentOrders);
        }
    }
}