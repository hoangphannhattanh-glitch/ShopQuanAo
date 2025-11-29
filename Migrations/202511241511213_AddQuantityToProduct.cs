namespace ShopQuanAo.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddQuantityToProduct : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.product", "Quantity", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.product", "Quantity");
        }
    }
}
