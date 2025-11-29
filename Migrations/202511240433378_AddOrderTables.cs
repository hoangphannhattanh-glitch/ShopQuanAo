namespace ShopQuanAo.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOrderTables : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.order_details",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        ProductId = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.orders", t => t.OrderId, cascadeDelete: true)
                .ForeignKey("dbo.product", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.OrderId)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.orders",
                c => new
                    {
                        OrderId = c.Int(nullable: false, identity: true),
                        UserId = c.String(),
                        OrderDate = c.DateTime(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ShipName = c.String(),
                        ShipAddress = c.String(),
                        ShipPhone = c.String(),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.OrderId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.order_details", "ProductId", "dbo.product");
            DropForeignKey("dbo.order_details", "OrderId", "dbo.orders");
            DropIndex("dbo.order_details", new[] { "ProductId" });
            DropIndex("dbo.order_details", new[] { "OrderId" });
            DropTable("dbo.orders");
            DropTable("dbo.order_details");
        }
    }
}
