namespace EMSRMS.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MaintenanceRequests",
                c => new
                {
                    ID = c.Int(nullable: false, identity: true),
                    EquipmentName = c.String(nullable: false),
                    AssetID = c.String(nullable: false),
                    Location = c.String(),
                    FaultDescription = c.String(nullable: false),
                    PriorityLevel = c.String(),
                    RequestDate = c.DateTime(nullable: false),
                    MaintenanceStatus = c.String(),
                    AssignedTechnician = c.String(),
                    ContactEmail = c.String(),
                })
                .PrimaryKey(t => t.ID);
        }

        public override void Down()
        {
            DropTable("dbo.MaintenanceRequests");
        }
    }
}
