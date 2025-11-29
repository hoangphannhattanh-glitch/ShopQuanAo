using Microsoft.AspNet.Identity;
using ShopQuanAo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace ShopQuanAo.Controllers
{
    [Authorize] // Bắt buộc đăng nhập mới xem được lịch sử
    public class OrdersController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // Danh sách đơn hàng của TÔI
        public ActionResult Index()
        {
            string userId = User.Identity.GetUserId();
            var orders = db.Orders
                           .Where(o => o.UserId == userId)
                           .OrderByDescending(o => o.OrderDate)
                           .ToList();
            return View(orders);
        }

        // Chi tiết 1 đơn hàng
        public ActionResult Details(int id)
        {
            string userId = User.Identity.GetUserId();
            // Chỉ xem được đơn hàng của chính mình
            var order = db.Orders.Include("OrderDetails.Product")
                                 .FirstOrDefault(o => o.OrderId == id && o.UserId == userId);

            if (order == null) return HttpNotFound();
            return View(order);
        }
    }
}