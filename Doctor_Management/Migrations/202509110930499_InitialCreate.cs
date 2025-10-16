//namespace Doctor_Management.Migrations
//{
//    using System;
//    using System.Data.Entity.Migrations;
    
//    public partial class InitialCreate : DbMigration
//    {
//        public override void Up()
//        {
//            CreateTable(
//                "dbo.Doctors",
//                c => new
//                    {
//                        DoctorId = c.Int(nullable: false, identity: true),
//                        Name = c.String(maxLength: 100),
//                        Specialty = c.String(maxLength: 50),
//                        Experience = c.Int(),
//                        Contact = c.String(maxLength: 50),
//                        Location = c.String(maxLength: 100),
//                        ProfileImage = c.String(maxLength: 200),
//                    })
//                .PrimaryKey(t => t.DoctorId);
            
//        }
        
//        public override void Down()
//        {
//            DropTable("dbo.Doctors");
//        }
//    }
//}
