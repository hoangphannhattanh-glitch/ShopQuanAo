namespace ShopQuanAo.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImageToCategory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.category", "image", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.category", "image");
        }
    }
}
