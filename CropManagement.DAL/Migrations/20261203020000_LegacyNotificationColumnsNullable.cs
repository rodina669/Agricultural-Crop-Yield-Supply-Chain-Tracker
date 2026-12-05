using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CropManagement.DAL.Migrations
{
    /// <summary>
    /// The old notification columns (UserId / CreatedAt) are no longer written.
    /// Remove their legacy defaults, index and foreign key, then allow NULL so the
    /// application can insert rows using RecipientUserId / CreatedOn only.
    /// </summary>
    [DbContext(typeof(CropManagement.DAL.Database.CropManagementDbContext))]
    [Migration("20261203020000_LegacyNotificationColumnsNullable")]
    public partial class LegacyNotificationColumnsNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = N'DF_Notifications_UserId')
                    ALTER TABLE [dbo].[Notifications] DROP CONSTRAINT [DF_Notifications_UserId];
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = N'DF_Notifications_CreatedAt')
                    ALTER TABLE [dbo].[Notifications] DROP CONSTRAINT [DF_Notifications_CreatedAt];
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Notifications_AspNetUsers_UserId')
                    ALTER TABLE [dbo].[Notifications] DROP CONSTRAINT [FK_Notifications_AspNetUsers_UserId];
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Notifications_UserId' AND object_id = OBJECT_ID(N'dbo.Notifications'))
                    DROP INDEX [IX_Notifications_UserId] ON [dbo].[Notifications];
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'UserId') IS NOT NULL
                    ALTER TABLE [dbo].[Notifications] ALTER COLUMN [UserId] nvarchar(max) NULL;
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'CreatedAt') IS NOT NULL
                    ALTER TABLE [dbo].[Notifications] ALTER COLUMN [CreatedAt] datetime2 NULL;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Legacy schema is intentionally not restored.
        }
    }
}
