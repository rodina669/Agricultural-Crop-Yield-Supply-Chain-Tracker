using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CropManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class PersistRecordImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "HarvestRecords",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "wheat.jpg");

            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "Farms",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "hero.jpg");

            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "Distributors",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "market.jpg");

            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "Distributions",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "truck.jpg");

            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "Crops",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "wheat.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "HarvestRecords");

            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "Farms");

            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "Distributors");

            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "Distributions");

            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "Crops");
        }
    }
}
