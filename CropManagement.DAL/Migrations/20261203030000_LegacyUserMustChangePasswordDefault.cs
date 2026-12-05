using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CropManagement.DAL.Migrations
{
    /// <summary>
    /// Legacy databases contain MustChangePassword which is not part of the
    /// current ApplicationUser model. Give it a default so Identity inserts work.
    /// </summary>
    [DbContext(typeof(CropManagement.DAL.Database.CropManagementDbContext))]
    [Migration("20261203030000_LegacyUserMustChangePasswordDefault")]
    public partial class LegacyUserMustChangePasswordDefault : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.AspNetUsers', N'MustChangePassword') IS NOT NULL
                   AND NOT EXISTS (
                        SELECT 1 FROM sys.default_constraints dc
                        INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
                        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.AspNetUsers') AND c.name = N'MustChangePassword')
                    ALTER TABLE [dbo].[AspNetUsers] ADD CONSTRAINT [DF_AspNetUsers_MustChangePassword] DEFAULT(0) FOR [MustChangePassword];
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = N'DF_AspNetUsers_MustChangePassword')
                    ALTER TABLE [dbo].[AspNetUsers] DROP CONSTRAINT [DF_AspNetUsers_MustChangePassword];
                """);
        }
    }
}
