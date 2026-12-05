using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CropManagement.DAL.Migrations
{
    /// <summary>
    /// Legacy databases keep the old UserId / CreatedAt notification columns.
    /// They are no longer written by the application, so give them defaults
    /// instead of altering the indexed/foreign-keyed columns.
    /// </summary>
    [DbContext(typeof(CropManagement.DAL.Database.CropManagementDbContext))]
    [Migration("20261203010000_RelaxLegacyNotificationColumns")]
    public partial class RelaxLegacyNotificationColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'UserId') IS NOT NULL
                   AND NOT EXISTS (
                        SELECT 1 FROM sys.default_constraints dc
                        INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
                        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Notifications') AND c.name = N'UserId')
                    ALTER TABLE [dbo].[Notifications] ADD CONSTRAINT [DF_Notifications_UserId] DEFAULT(N'') FOR [UserId];
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'CreatedAt') IS NOT NULL
                   AND NOT EXISTS (
                        SELECT 1 FROM sys.default_constraints dc
                        INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
                        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Notifications') AND c.name = N'CreatedAt')
                    ALTER TABLE [dbo].[Notifications] ADD CONSTRAINT [DF_Notifications_CreatedAt] DEFAULT(GETUTCDATE()) FOR [CreatedAt];
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
