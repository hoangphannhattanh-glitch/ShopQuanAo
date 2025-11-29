using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ShopQuanAo.Models;
using Microsoft.AspNet.Identity;
using System.IO; // <-- Thêm using này để xử lý file

namespace ShopQuanAo.Controllers
{
    [Authorize(Roles = "Admin")] // Bảo vệ toàn bộ controller
    public class ProductsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Products
        // Thêm tham số searchString (Tên) và categoryId (Danh mục)
        public ActionResult Index(string searchString, int? categoryId)
        {
            // 1. Tạo câu truy vấn cơ bản (chưa thực thi)
            var products = db.Products.Include(p => p.Category);

            // 2. Lọc theo Tên sản phẩm (nếu có nhập)
            if (!String.IsNullOrEmpty(searchString))
            {
                products = products.Where(s => s.Name.Contains(searchString));
            }

            // 3. Lọc theo Danh mục (nếu có chọn)
            if (categoryId.HasValue)
            {
                products = products.Where(x => x.CategoryId == categoryId);
            }

            // 4. Sắp xếp mới nhất lên đầu
            products = products.OrderByDescending(p => p.ProductId);

            // 5. Chuẩn bị dữ liệu cho Dropdown danh mục bên View
            // "0" là giá trị mặc định, "Tất cả danh mục" là text hiển thị
            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "Name", categoryId);

            // Giữ lại từ khóa tìm kiếm trên ô text để người dùng biết mình đang tìm gì
            ViewBag.CurrentFilter = searchString;

            return View(products.ToList());
        }
        // GET: Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // ===================================================================
        // SỬA LẠI HÀM CREATE (GET)
        // ===================================================================
        // GET: Products/Create
        public ActionResult Create()
        {
            // Gửi ViewModel sang View, mang theo danh sách Category và Tag
            var viewModel = new ProductViewModel
            {
                Product = new Product(),
                Categories = db.Categories.ToList(),
                AllTags = db.Tags.ToList(),
                SelectedTagIds = new List<int>()
            };
            return View(viewModel);
        }

        // ===================================================================
        // SỬA LẠI HÀM CREATE (POST)
        // ===================================================================
        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // 1. XỬ LÝ UPLOAD ẢNH (NẾU CÓ)
                if (viewModel.ImageFile != null && viewModel.ImageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(viewModel.ImageFile.FileName);

                    // Tạo thư mục (nếu chưa có)
                    var uploadDir = Server.MapPath("~/Uploads/Products");
                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }

                    var path = Path.Combine(uploadDir, fileName);
                    viewModel.ImageFile.SaveAs(path);

                    // Lưu đường dẫn tương đối vào CSDL
                    viewModel.Product.ImageUrl = "/Uploads/Products/" + fileName;
                }

                // 2. LƯU SẢN PHẨM VÀO DB
                db.Products.Add(viewModel.Product);
                db.SaveChanges(); // Phải lưu sản phẩm trước để lấy ProductId

                // 3. XỬ LÝ TAGS (Nhiêu-Nhiều)
                if (viewModel.SelectedTagIds != null)
                {
                    foreach (var tagId in viewModel.SelectedTagIds)
                    {
                        var productTag = new ProductTag
                        {
                            ProductId = viewModel.Product.ProductId, // Lấy ID vừa tạo
                            TagId = tagId
                        };
                        db.ProductTags.Add(productTag);
                    }
                    db.SaveChanges();
                }
                         

                return RedirectToAction("Index", "Home");
            }

            // Nếu model lỗi, tải lại danh sách
            viewModel.Categories = db.Categories.ToList();
            viewModel.AllTags = db.Tags.ToList();
            return View(viewModel);
        }

        // ===================================================================
        // SỬA LẠI HÀM EDIT (GET)
        // ===================================================================
        // GET: Products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            // Lấy danh sách Tag ID mà sản phẩm này đang có
            var existingTagIds = db.ProductTags
                                    .Where(pt => pt.ProductId == id)
                                    .Select(pt => pt.TagId)
                                    .ToList();

            // Gửi ViewModel sang View
            var viewModel = new ProductViewModel
            {
                Product = product,
                Categories = db.Categories.ToList(),
                AllTags = db.Tags.ToList(),
                SelectedTagIds = existingTagIds // Gửi các Tag đã chọn
            };

            return View(viewModel);
        }

        // ===================================================================
        // SỬA LẠI HÀM EDIT (POST)
        // ===================================================================
        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // 1. XỬ LÝ UPLOAD ẢNH (NẾU CÓ ẢNH MỚI)
                if (viewModel.ImageFile != null && viewModel.ImageFile.ContentLength > 0)
                {
                    // (Tùy chọn: Xóa file ảnh cũ)
                    if (!string.IsNullOrEmpty(viewModel.Product.ImageUrl))
                    {
                        var oldPath = Server.MapPath(viewModel.Product.ImageUrl);
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    // Lưu file ảnh mới
                    var fileName = Path.GetFileName(viewModel.ImageFile.FileName);
                    var uploadDir = Server.MapPath("~/Uploads/Products");
                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }
                    var path = Path.Combine(uploadDir, fileName);
                    viewModel.ImageFile.SaveAs(path);
                    viewModel.Product.ImageUrl = "/Uploads/Products/" + fileName;
                }

                // 2. CẬP NHẬT THÔNG TIN SẢN PHẨM
                db.Entry(viewModel.Product).State = EntityState.Modified;

                // 3. XỬ LÝ TAGS (Phức tạp)

                // 3.1. Lấy danh sách Tag cũ từ CSDL
                var existingTags = db.ProductTags.Where(pt => pt.ProductId == viewModel.Product.ProductId).ToList();

                // 3.2. Lấy danh sách Tag mới (được chọn) từ Form
                var selectedTagIds = viewModel.SelectedTagIds ?? new List<int>();

                // 3.3. Xóa các Tag (Bỏ chọn)
                foreach (var tag in existingTags)
                {
                    if (!selectedTagIds.Contains(tag.TagId))
                    {
                        db.ProductTags.Remove(tag);
                    }
                }

                // 3.4. Thêm các Tag (Mới chọn)
                foreach (var tagId in selectedTagIds)
                {
                    if (!existingTags.Any(t => t.TagId == tagId))
                    {
                        db.ProductTags.Add(new ProductTag { ProductId = viewModel.Product.ProductId, TagId = tagId });
                    }
                }

                // 4. LƯU TẤT CẢ THAY ĐỔI
                db.SaveChanges();
                         
                return RedirectToAction("Index");
            }

            // Nếu model lỗi, tải lại danh sách
            viewModel.Categories = db.Categories.ToList();
            viewModel.AllTags = db.Tags.ToList();
            return View(viewModel);
        }

        // GET: Products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // ===================================================================
        // SỬA LẠI HÀM DELETECONFIRMED (POST)
        // ===================================================================
        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);

            // XÓA FILE ẢNH TRÊN SERVER
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                var serverPath = Server.MapPath(product.ImageUrl);
                if (System.IO.File.Exists(serverPath))
                {
                    System.IO.File.Delete(serverPath);
                }
            }

            // (Không cần xóa ProductTags thủ công vì CSDL đã cài "ON DELETE CASCADE")

            db.Products.Remove(product);
            db.SaveChanges();   
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}