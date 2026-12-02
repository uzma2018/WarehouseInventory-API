using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarehouseInventory.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReasonToStockTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "StockTransactions",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Reason",
                table: "StockTransactions");
        }
    }
}
