using System;
using System.Data.Entity;
using System.Drawing.Printing;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.UI;
using ShopQuanAo.Models;

namespace ShopQuanAo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // ======================================================
        // HÀM DÙNG CHUNG: LOAD SIDEBAR
        // ======================================================
        private async Task LoadSidebarAsync()
        {
            ViewBag.CategoriesList = await db.Categories.AsNoTracking().ToListAsync();
            ViewBag.TagsList = await db.Tags.AsNoTracking().ToListAsync();
        }

        // ======================================================
        // 1. TRANG CHỦ
        // ======================================================
        public async Task<ActionResult> Index()
        {
            await LoadSidebarAsync();

            // SỬA Ở ĐÂY: Đổi từ "Nổi bật" thành "Thu Đông"
            ViewBag.Featured = await db.Products
                .Where(p => p.ProductTags.Any(pt => pt.Tag.Name == "Thu Đông")) // <-- Đổi tên Tag tại đây
                .OrderByDescending(p => p.ProductId)
                .Take(8)
                .ToListAsync();


            // 3. Công sở
            ViewBag.Office = await db.Products.AsNoTracking()
                .Where(p => p.ProductTags.Any(pt =>
                    pt.Tag != null && pt.Tag.Name == "Công sở"))
                .OrderByDescending(p => p.ProductId)
                .Take(4)
                .ToListAsync();

            // 4. Thể thao
            ViewBag.Sport = await db.Products.AsNoTracking()
                .Where(p => p.ProductTags.Any(pt =>
                    pt.Tag != null && pt.Tag.Name == "Thể thao"))
                .OrderByDescending(p => p.ProductId)
                .Take(4)
                .ToListAsync();

            ViewBag.Tops = await db.Products
                .Where(p => p.ProductTags.Any(pt => pt.Tag.Name == "Áo nam"))
                .OrderByDescending(p => p.ProductId).Take(4).ToListAsync();


            // 6. QUẦN NAM (Lấy 4 sản phẩm mới nhất có thẻ "Quần nam")
            ViewBag.Bottoms = await db.Products
                .Where(p => p.ProductTags.Any(pt => pt.Tag.Name == "Quần nam"))
                .OrderByDescending(p => p.ProductId).Take(4).ToListAsync();
            // Lấy sản phẩm SALE
            var saleProducts = await db.Products
                .Where(p => p.ProductTags.Any(t => t.Tag.Name == "Sale"))
                .OrderByDescending(p => p.ProductId)
                .Take(20)
                .ToListAsync();

            // Lấy sản phẩm mới
            var newProducts = await db.Products
                .Where(p => p.ProductTags.Any(t => t.Tag.Name == "New"))
                .OrderByDescending(p => p.ProductId)
                .Take(20)
                .ToListAsync(); ;

            // Truyền sang View
            ViewBag.SaleProducts = saleProducts;
            ViewBag.NewProducts = newProducts;

            return View();
        }

        // ======================================================
        // 2. XEM TẤT CẢ SẢN PHẨM THEO TAG
        // ======================================================
        public async Task<ActionResult> ViewByTag(string tagName)
        {
            ViewBag.CategoriesList = await db.Categories.ToListAsync();
            ViewBag.TagsList = await db.Tags.ToListAsync();

            var products = await db.Products
                .Where(p => p.ProductTags.Any(pt => pt.Tag.Name == tagName))
                .OrderByDescending(p => p.ProductId)
                .ToListAsync();

            ViewBag.Title = "Danh sách: " + tagName;
            return View("ProductList", products); // Dùng chung View "ProductList"
        }
        private async Task LoadSidebarData()
        {
            ViewBag.CategoriesList = await db.Categories.ToListAsync();
            ViewBag.TagsList = await db.Tags.ToListAsync();
        }
        // --- TRANG SẢN PHẨM MỚI ---
        public async Task<ActionResult> NewProducts()
        {
           
            // Lấy sản phẩm mới nhất (Sắp xếp ID giảm dần)
            var products = await db.Products
                                   .Include(p => p.Category)
                                   .OrderByDescending(p => p.ProductId)
                                   .ToListAsync();

            ViewBag.Title = "Sản phẩm mới";
            return View("ProductList", products); // Tái sử dụng View danh sách
        }
        public async Task<ActionResult> NewAoNam()
        {
            // Lấy dữ liệu Sidebar
            ViewBag.CategoriesList = await db.Categories.ToListAsync();
            ViewBag.TagsList = await db.Tags.ToListAsync();

            // Lấy sản phẩm mới nhất trong danh mục Áo nam
            var products = await db.Products
                                   .Include(p => p.Category)
                                   .Where(p => p.Category.Name == "Áo nam")
                                   .OrderByDescending(p => p.ProductId)
                                   .ToListAsync();

            ViewBag.Title = "Sản phẩm mới - Áo nam";
            return View("ProductList", products);
        }
        public async Task<ActionResult> NewQuanNam()
        {
            ViewBag.CategoriesList = await db.Categories.ToListAsync();
            ViewBag.TagsList = await db.Tags.ToListAsync();

            var products = await db.Products
                                   .Include(p => p.Category)
                                   .Where(p => p.Category.Name == "Quần nam")
                                   .OrderByDescending(p => p.ProductId)
                                   .ToListAsync();

            ViewBag.Title = "Sản phẩm mới - Quần nam";
            return View("ProductList", products);
        }
        public async Task<ActionResult> NewPhuKien()
        {
            ViewBag.CategoriesList = await db.Categories.ToListAsync();
            ViewBag.TagsList = await db.Tags.ToListAsync();

            var products = await db.Products
                                   .Include(p => p.Category)
                                   .Where(p => p.Category.Name == "Phụ kiện")
                                   .OrderByDescending(p => p.ProductId)
                                   .ToListAsync();

            ViewBag.Title = "Sản phẩm mới - Phụ kiện";
            return View("ProductList", products);
        }


        // --- TRANG DANH MỤC SALE ---
        public async Task<ActionResult> Sale()
        {
            ViewBag.CategoriesList = await db.Categories.ToListAsync();
            ViewBag.TagsList = await db.Tags.ToListAsync();

            // Lấy sản phẩm có Tag là "Giảm giá" hoặc "Sale"
            // (Hoặc bạn có thể lọc theo giá, ví dụ giá < 200000)
            var products = await db.Products
                                   .Where(p => p.ProductTags.Any(pt => pt.Tag.Name == "Giảm giá" || pt.Tag.Name == "Sale"))
                                   .OrderByDescending(p => p.ProductId)
                                   .ToListAsync();

            ViewBag.Title = "Danh mục Sale";
            return View("ProductList", products);
        }
        // ======================================================
        // 3. TRANG CHI TIẾT SẢN PHẨM
        // ======================================================
        public async Task<ActionResult> Details(int id)
        {
            await LoadSidebarAsync();

            var product = await db.Products
                .Include(p => p.Category)
                .Include(p => p.ProductTags.Select(pt => pt.Tag))
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return HttpNotFound();

            // Lấy sản phẩm liên quan
            ViewBag.RelatedProducts = await db.Products.AsNoTracking()
                .Where(p => p.CategoryId == product.CategoryId && p.ProductId != id)
                .Take(4)
                .ToListAsync();

            return View(product);
        }

        // ======================================================
        // 4. TRANG LỌC THEO DANH MỤC
        // ======================================================
        public async Task<ActionResult> Category(string name)
        {
            await LoadSidebarAsync();

            if (string.IsNullOrEmpty(name))
                return RedirectToAction("Index");

            var products = await db.Products.AsNoTracking()
                .Where(p => p.Category != null &&
                            p.Category.Name.Contains(name))
                .ToListAsync();

            ViewBag.Title = name;

            return View("ProductList", products);
        }

        // ======================================================
        // 5. GIẢI PHÓNG DB
        // ======================================================
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
