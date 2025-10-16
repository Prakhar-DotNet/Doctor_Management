namespace Doctor_Management.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserTable : DbMigration
    {
        public override void Up()
        {
          CreateTable(
              "dbo.Doctors",
              c => new
                  {
                      DoctorId = c.Int(nullable: false, identity: true),
                      Name = c.String(maxLength: 100),
                      Specialty = c.String(maxLength: 50),
                      Experience = c.Int(),
                      Contact = c.String(maxLength: 50),
                      Location = c.String(maxLength: 100),
                      ProfileImage = c.String(maxLength: 200),
                  })
              .PrimaryKey(t => t.DoctorId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Username = c.String(nullable: false, maxLength: 100),
                        Email = c.String(nullable: false),
                        Password = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Users");
            DropTable("dbo.Doctors");
        }
    }
}
