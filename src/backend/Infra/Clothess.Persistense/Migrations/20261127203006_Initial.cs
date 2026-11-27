using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clothess.Persistense.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "clothess");

            migrationBuilder.CreateTable(
                name: "orders",
                schema: "clothess",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    address_apartment = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    address_building = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    address_city = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    address_country = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    address_latitude = table.Column<decimal>(type: "numeric(10,7)", precision: 10, scale: 7, nullable: false),
                    address_longitude = table.Column<decimal>(type: "numeric(10,7)", precision: 10, scale: 7, nullable: false),
                    address_postal_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    address_region_code = table.Column<int>(type: "integer", nullable: false),
                    address_street = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    client_email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    client_firstname = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    client_lastname = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    client_phone = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                schema: "clothess",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Color = table.Column<int>(type: "integer", nullable: false),
                    Gender = table.Column<int>(type: "integer", nullable: false),
                    Size = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<int>(type: "integer", nullable: false),
                    Stock = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "order_products",
                schema: "clothess",
                columns: table => new
                {
                    ClothesId = table.Column<int>(type: "integer", nullable: false),
                    OrderId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_products", x => new { x.ClothesId, x.OrderId });
                    table.ForeignKey(
                        name: "FK_order_products_orders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "clothess",
                        principalTable: "orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_order_products_products_ClothesId",
                        column: x => x.ClothesId,
                        principalSchema: "clothess",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_images",
                schema: "clothess",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    SortOrdering = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_images_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "clothess",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_order_products_OrderId",
                schema: "clothess",
                table: "order_products",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_product_images_ProductId_SortOrdering",
                schema: "clothess",
                table: "product_images",
                columns: new[] { "ProductId", "SortOrdering" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_products",
                schema: "clothess");

            migrationBuilder.DropTable(
                name: "product_images",
                schema: "clothess");

            migrationBuilder.DropTable(
                name: "orders",
                schema: "clothess");

            migrationBuilder.DropTable(
                name: "products",
                schema: "clothess");
        }
    }
}
