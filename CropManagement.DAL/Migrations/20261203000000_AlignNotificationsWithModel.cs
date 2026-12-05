using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CropManagement.DAL.Migrations
{
    /// <summary>
    /// Non-destructive alignment for databases created from the earlier
    /// IdentityAndNotifications schema (UserId / CreatedAt column names).
    /// New databases already have the columns, so every statement is guarded.
    /// </summary>
    [DbContext(typeof(CropManagement.DAL.Database.CropManagementDbContext))]
    [Migration("20261203000000_AlignNotificationsWithModel")]
    public partial class AlignNotificationsWithModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'RecipientUserId') IS NULL
                    ALTER TABLE [dbo].[Notifications] ADD [RecipientUserId] nvarchar(max) NOT NULL CONSTRAINT [DF_Notifications_RecipientUserId] DEFAULT(N'');
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'CreatedOn') IS NULL
                    ALTER TABLE [dbo].[Notifications] ADD [CreatedOn] datetime2 NOT NULL CONSTRAINT [DF_Notifications_CreatedOn] DEFAULT(GETUTCDATE());
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'UserId') IS NOT NULL
                    EXEC(N'UPDATE [dbo].[Notifications] SET [RecipientUserId] = [UserId]
                    WHERE [UserId] IS NOT NULL AND ([RecipientUserId] IS NULL OR [RecipientUserId] = N'''')');
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'CreatedAt') IS NOT NULL
                    EXEC(N'UPDATE [dbo].[Notifications] SET [CreatedOn] = [CreatedAt]
                    WHERE [CreatedAt] IS NOT NULL');
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'RecipientUserId') IS NOT NULL
                    ALTER TABLE [dbo].[Notifications] DROP COLUMN [RecipientUserId];
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Notifications', N'U') IS NOT NULL
                   AND COL_LENGTH(N'dbo.Notifications', N'CreatedOn') IS NOT NULL
                    ALTER TABLE [dbo].[Notifications] DROP COLUMN [CreatedOn];
                """);
        }
    }
}
