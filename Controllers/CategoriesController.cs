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
using System.IO;

namespace ShopQuanAo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Categories
        public ActionResult Index()
        {
            return View(db.Categories.ToList());
        }

        // GET: Categories/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // GET: Categories/Create
        public ActionResult Create()
        {
            // Khởi tạo ViewModel rỗng để tránh lỗi null
            return View(new CategoryViewModel { Category = new Category() });
        }

        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategoryViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // XỬ LÝ ẢNH
                if (viewModel.ImageFile != null && viewModel.ImageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(viewModel.ImageFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/Uploads/Categories"), fileName);

                    // Tạo thư mục nếu chưa có
                    if (!Directory.Exists(Server.MapPath("~/Uploads/Categories")))
                        Directory.CreateDirectory(Server.MapPath("~/Uploads/Categories"));

                    viewModel.ImageFile.SaveAs(path);
                    viewModel.Category.Image = "/Uploads/Categories/" + fileName;
                }

                db.Categories.Add(viewModel.Category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(viewModel);
        }

        // GET: Categories/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            
            // Gửi ViewModel sang View Edit
            var viewModel = new CategoryViewModel { Category = category };
            return View(viewModel);
        }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CategoryViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Lấy đối tượng gốc từ DB để cập nhật (tránh lỗi mất dữ liệu cũ nếu có)
                var categoryInDb = db.Categories.Find(viewModel.Category.CategoryId);
                
                if (categoryInDb != null)
                {
                    // Cập nhật thông tin cơ bản
                    categoryInDb.Name = viewModel.Category.Name;
                    categoryInDb.Description = viewModel.Category.Description;

                    // XỬ LÝ ẢNH (NẾU CÓ UPLOAD MỚI)
                    if (viewModel.ImageFile != null && viewModel.ImageFile.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(viewModel.ImageFile.FileName);
                        var path = Path.Combine(Server.MapPath("~/Uploads/Categories"), fileName);

                        if (!Directory.Exists(Server.MapPath("~/Uploads/Categories")))
                            Directory.CreateDirectory(Server.MapPath("~/Uploads/Categories"));

                        viewModel.ImageFile.SaveAs(path);
                        
                        // Cập nhật đường dẫn ảnh mới
                        categoryInDb.Image = "/Uploads/Categories/" + fileName;
                    }
                    
                    // Lưu thay đổi
                    db.Entry(categoryInDb).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return View(viewModel);
        }

        // GET: Categories/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Category category = db.Categories.Find(id);
            db.Categories.Remove(category);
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