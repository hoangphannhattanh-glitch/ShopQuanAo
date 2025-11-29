using Microsoft.AspNet.Identity;
using ShopQuanAo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShopQuanAo.Controllers
{   
        // GET: Cart
        public class CartController : Controller
        {
            private ApplicationDbContext db = new ApplicationDbContext();

            // Lấy giỏ hàng từ Session
            private List<CartItem> GetCart()
            {
                List<CartItem> cart = Session["Cart"] as List<CartItem>;
                if (cart == null)
                {
                    cart = new List<CartItem>();
                    Session["Cart"] = cart;
                }
                return cart;
            }

            // 1. HIỂN THỊ GIỎ HÀNG
            public ActionResult Index()
            {
                var cart = GetCart();
                ViewBag.TotalAmount = cart.Sum(item => item.Total);
                return View(cart);
            }

            // 2. THÊM VÀO GIỎ (Gọi bằng Ajax hoặc Link)
            public ActionResult AddToCart(int id, int quantity = 1)
            {
                var product = db.Products.Find(id);
                if (product != null)
                {
                    var cart = GetCart();
                    var item = cart.FirstOrDefault(p => p.ProductId == id);

                    if (item != null)
                    {
                        // Nếu đã có -> Tăng số lượng
                        item.Quantity += quantity;
                    }
                    else
                    {
                        // Chưa có -> Thêm mới
                        cart.Add(new CartItem
                        {
                            ProductId = product.ProductId,
                            ProductName = product.Name,
                            ProductImage = product.ImageUrl,
                            Price = product.Price,
                            Size = product.Size,  // (Lấy mặc định hoặc từ form)
                            Color = product.Color, // (Lấy mặc định hoặc từ form)
                            Quantity = quantity
                        });
                    }
                    Session["Cart"] = cart; // Cập nhật lại Session
                }
                return RedirectToAction("Index");
            }

            // 3. XÓA KHỎI GIỎ
            public ActionResult RemoveFromCart(int id)
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(p => p.ProductId == id);
                if (item != null)
                {
                    cart.Remove(item);
                    Session["Cart"] = cart;
                }
                return RedirectToAction("Index");
            }

            // 4. CẬP NHẬT SỐ LƯỢNG
            [HttpPost]
            public ActionResult UpdateCart(int id, int quantity)
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(p => p.ProductId == id);
                if (item != null)
                {
                    item.Quantity = quantity;
                    Session["Cart"] = cart;
                }
                return RedirectToAction("Index");
            }

        // 5. TRANG THANH TOÁN
        // Action: Trang Thanh toán
        // [Authorize] // Bỏ comment nếu muốn bắt buộc đăng nhập
        public ActionResult Checkout()
        {
            var cart = GetCart();
            if (cart.Count == 0) return RedirectToAction("Index"); // Giỏ rỗng thì quay về giỏ hàng

            ViewBag.TotalAmount = cart.Sum(i => i.Total);
            return View(cart); // Trả về View Checkout
        }


        // 6. XỬ LÝ THANH TOÁN (POST)
        [HttpPost]
        [Authorize]
        public ActionResult Checkout(string ShipName, string ShipAddress, string ShipPhone)
        {

            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || cart.Count == 0) return RedirectToAction("Index");

            // 1. Tạo đơn hàng mới
            var order = new Order
            {
                UserId = User.Identity.GetUserId(), // Lấy ID người đang đăng nhập
                OrderDate = DateTime.Now,
                ShipName = ShipName,
                ShipAddress = ShipAddress,
                ShipPhone = ShipPhone,
                Status = "Đang xử lý",
                TotalAmount = cart.Sum(n => n.Total)
            };

            db.Orders.Add(order);
            db.SaveChanges(); // Lưu để lấy OrderId

            // 2. Lưu chi tiết & TRỪ TỒN KHO
            foreach (var item in cart)
            {
                var detail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                };
                db.OrderDetails.Add(detail);

                // --- CẬP NHẬT KHO HÀNG ---
                var product = db.Products.Find(item.ProductId);
                if (product != null)
                {
                    product.Quantity = product.Quantity - item.Quantity; // Trừ đi số lượng mua

                    // Đảm bảo không bị âm (nếu có lỗi logic nào đó)
                    if (product.Quantity < 0) product.Quantity = 0;
                }
            }

            db.SaveChanges(); // Lưu cập nhật kho

            Session["Cart"] = null;
            return RedirectToAction("Success");

        }
        // --- CHỨC NĂNG MUA NGAY (Thêm vào giỏ -> Chuyển đến Checkout) ---
        public ActionResult BuyNow(int id, int quantity = 1)
        {
            // 1. Gọi hàm thêm vào giỏ (tái sử dụng hàm có sẵn)
            AddToCart(id, quantity);
            var product = db.Products.Find(id);
            if (product != null)
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(p => p.ProductId == id);
                if (item != null)
                {
                    item.Quantity += quantity;
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        ProductId = product.ProductId,
                        ProductName = product.Name,
                        ProductImage = product.ImageUrl,
                        Price = product.Price,
                        Size = product.Size,
                        Color = product.Color,
                        Quantity = quantity
                    });
                }
                Session["Cart"] = cart;
            }
           
            // 2. Chuyển hướng thẳng đến trang Thanh toán
            return RedirectToAction("Checkout");
        }
        [Authorize]
        public ActionResult Success(int? id)
        {
            ViewBag.OrderId = id;
            return View();
        }

    }
}
