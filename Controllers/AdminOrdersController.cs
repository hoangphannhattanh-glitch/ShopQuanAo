using ShopQuanAo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace ShopQuanAo.Controllers
{
    [Authorize(Roles = "Admin")] // Chỉ Admin mới được vào
    public class AdminOrdersController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // 1. DANH SÁCH TẤT CẢ ĐƠN HÀNG
        public ActionResult Index()
        {
            // Lấy tất cả đơn hàng, sắp xếp mới nhất lên đầu
            var orders = db.Orders.OrderByDescending(o => o.OrderDate).ToList();
            return View(orders);
        }

        // 2. XEM CHI TIẾT ĐƠN HÀNG
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var order = db.Orders.Find(id);
            if (order == null) return HttpNotFound();

            return View(order);
        }

        // 3. CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG (Vd: Đang xử lý -> Đã giao)
        [HttpPost]
        public ActionResult UpdateStatus(int id, string trangThai)
        {
            var order = db.Orders.Find(id);
            if (order != null)
            {
                order.Status = trangThai;
                db.SaveChanges();
            }
            return RedirectToAction("Details", new { id = id });
        }

        // IN HÓA ĐƠN (Giao diện in ấn)
        public ActionResult Print(int id)
        {
            var order = db.Orders.Include("OrderDetails.Product").FirstOrDefault(o => o.OrderId == id);
            if (order == null) return HttpNotFound();

            return View(order);
        }
    }
}