namespace AvukatMuvekkilSistemi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AvukatIdEklendi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Müvekkil", "AvukatId", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Müvekkil", "AvukatId");
        }
    }
}
