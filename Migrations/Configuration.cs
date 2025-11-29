namespace ShopQuanAo.Migrations
{
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using ShopQuanAo.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<ShopQuanAo.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(ShopQuanAo.Models.ApplicationDbContext context)
        {
            // 1. Tạo Role "Admin"
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
            if (!roleManager.RoleExists("Admin"))
            {
                roleManager.Create(new IdentityRole("Admin"));
            }

            // 2. Tạo User Manager
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));

            // 3. Tìm tài khoản admin
            var adminUser = userManager.FindByEmail("admin@shop.com");

            if (adminUser == null)
            {
                // TRƯỜNG HỢP 1: TÀI KHOẢN CHƯA TỒN TẠI -> TẠO MỚI
                adminUser = new ApplicationUser
                {
                    UserName = "admin@shop.com",
                    Email = "admin@shop.com",
                    EmailConfirmed = true // TỰ ĐỘNG XÁC NHẬN EMAIL
                };

                var result = userManager.Create(adminUser, "Admin@12B"); // ĐỔI MẬT KHẨU
                if (result.Succeeded)
                {
                    userManager.AddToRole(adminUser.Id, "Admin");
                }
            }
            else
            {
                // TRƯỜNG HỢP 2: TÀI KHOẢN ĐÃ TỒN TẠI -> RESET MẬT KHẨU

                // 2.1 Tự động xác nhận email nếu chưa
                if (!adminUser.EmailConfirmed)
                {
                    adminUser.EmailConfirmed = true;
                    userManager.Update(adminUser);
                }

                // 2.2 Xóa mật khẩu cũ (nếu có)
                if (userManager.HasPassword(adminUser.Id))
                {
                    userManager.RemovePassword(adminUser.Id);
                }

                // 2.3 Đặt mật khẩu mới là "Admin@12B"
                userManager.AddPassword(adminUser.Id, "Admin@12B"); // ĐỔI MẬT KHẨU

                // 2.4 Gán vào role Admin nếu chưa
                if (!userManager.IsInRole(adminUser.Id, "Admin"))
                {
                    userManager.AddToRole(adminUser.Id, "Admin");
                }
            }
        }
    }
}