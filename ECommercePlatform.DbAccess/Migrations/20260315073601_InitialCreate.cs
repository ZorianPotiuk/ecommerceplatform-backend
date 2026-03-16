using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommercePlatform.DbAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Stocks = table.Column<int>(type: "integer", nullable: false),
                    ProductCategory = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    WeightGrams = table.Column<int>(type: "integer", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    ProductHeight = table.Column<int>(type: "integer", nullable: false),
                    ProductLength = table.Column<int>(type: "integer", nullable: false),
                    ProductWidth = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.CheckConstraint("CK_Products_Price_MinValue", "\"Price\" >= 0.01");
                    table.CheckConstraint("CK_Products_ProductCategory_Valid", "\"ProductCategory\" IN (0, 1)");
                    table.CheckConstraint("CK_Products_ProductHeight_Range", "\"ProductHeight\" >= 1 AND \"ProductHeight\" <= 600");
                    table.CheckConstraint("CK_Products_ProductLength_Range", "\"ProductLength\" >= 1 AND \"ProductLength\" <= 1200");
                    table.CheckConstraint("CK_Products_ProductWidth_Range", "\"ProductWidth\" >= 1 AND \"ProductWidth\" <= 600");
                    table.CheckConstraint("CK_Products_Stocks_MinValue", "\"Stocks\" >= 0");
                    table.CheckConstraint("CK_Products_WeightGrams_Range", "\"WeightGrams\" >= 1 AND \"WeightGrams\" <= 5000");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Surname = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    UserRole = table.Column<int>(type: "integer", nullable: false),
                    PhoneNumber = table.Column<string>(type: "text", nullable: false),
                    DeliveryAddress_AdditionalInfo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DeliveryAddress_Apartment = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    DeliveryAddress_City = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    DeliveryAddress_Country = table.Column<string>(type: "character varying(56)", maxLength: 56, nullable: true),
                    DeliveryAddress_PostalCode = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    DeliveryAddress_Region = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    DeliveryAddress_Street = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.CheckConstraint("CK_Users_DeliveryAddress_Consistency", "\r\n                    (\r\n                        \"DeliveryAddress_Country\" IS NULL AND\r\n                        \"DeliveryAddress_City\" IS NULL AND\r\n                        \"DeliveryAddress_Street\" IS NULL AND\r\n                        \"DeliveryAddress_PostalCode\" IS NULL AND\r\n                        \"DeliveryAddress_Region\" IS NULL AND\r\n                        \"DeliveryAddress_Apartment\" IS NULL AND\r\n                        \"DeliveryAddress_AdditionalInfo\" IS NULL\r\n                    )\r\n                    OR\r\n                    (\r\n                        \"DeliveryAddress_Country\" IS NOT NULL AND\r\n                        \"DeliveryAddress_City\" IS NOT NULL AND\r\n                        \"DeliveryAddress_Street\" IS NOT NULL AND\r\n                        \"DeliveryAddress_PostalCode\" IS NOT NULL AND\r\n                        length(\"DeliveryAddress_PostalCode\") = 6\r\n                    )");
                    table.CheckConstraint("CK_Users_UserRole_Valid", "\"UserRole\" IN (0, 1, 2, 3)");
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Author = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Language = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    PublicationYear = table.Column<int>(type: "integer", nullable: false),
                    Publisher = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    Pages = table.Column<int>(type: "integer", nullable: false),
                    PrimaryIsbn = table.Column<string>(type: "text", nullable: false),
                    SecondaryIsbn = table.Column<string>(type: "text", nullable: true),
                    TranslationPublisher = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true),
                    OriginalLanguage = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    CreationYear = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.CheckConstraint("CK_Books_CreationYear_Consistency", "(\"CreationYear\") IS NULL OR (\"CreationYear\") <> 0");
                    table.CheckConstraint("CK_Books_Isbn_Consistency", "\r\n                (\r\n                    char_length(\"PrimaryIsbn\") IN (10, 13)\r\n                )\r\n                AND\r\n                (\r\n                    \"SecondaryIsbn\" IS NULL\r\n                    OR char_length(\"SecondaryIsbn\") IN (10, 13)\r\n                )\r\n                AND\r\n                (\r\n                    \"SecondaryIsbn\" IS NULL\r\n                    OR char_length(\"PrimaryIsbn\") <> char_length(\"SecondaryIsbn\")\r\n                )");
                    table.CheckConstraint("CK_Books_Pages_MinValue", "\"Pages\" >= 1");
                    table.CheckConstraint("CK_Books_PublicationYear_Consistency", " \"PublicationYear\" <> 0");
                    table.ForeignKey(
                        name: "FK_Books_Products_Id",
                        column: x => x.Id,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    FinalPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    DeliveryMethod = table.Column<int>(type: "integer", nullable: false),
                    DeliveryPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    EstimatedDeliveryDateUtc = table.Column<DateOnly>(type: "date", nullable: true),
                    PickupPointCode = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    RecipientName = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RecipientPhoneNumber = table.Column<string>(type: "text", nullable: false),
                    AdditionalInfo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Apartment = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    City = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Country = table.Column<string>(type: "character varying(56)", maxLength: 56, nullable: true),
                    PostalCode = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    Region = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Street = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.CheckConstraint("CK_Orders_DeliveryInfo_Consistency", "\r\n                (\r\n                    \"DeliveryMethod\" = 1\r\n                    AND \"PickupPointCode\" IS NULL\r\n                    AND \"Country\" IS NOT NULL\r\n                    AND \"City\" IS NOT NULL\r\n                    AND \"Street\" IS NOT NULL\r\n                    AND \"PostalCode\" IS NOT NULL\r\n                    AND char_length(\"PostalCode\") = 6\r\n                )\r\n                OR\r\n                (\r\n                    (\r\n                     \"DeliveryMethod\" = 2 \r\n                     OR \"DeliveryMethod\" = 3\r\n                    )\r\n                    AND \"PickupPointCode\" IS NOT NULL\r\n                    AND \"Country\" IS NULL\r\n                    AND \"City\" IS NULL\r\n                    AND \"Street\" IS NULL\r\n                    AND \"PostalCode\" IS NULL\r\n                    AND \"Region\" IS NULL\r\n                    AND \"Apartment\" IS NULL\r\n                    AND \"AdditionalInfo\" IS NULL\r\n                )");
                    table.CheckConstraint("CK_Orders_DeliveryMethod_Valid", "\"DeliveryMethod\" IN (1, 2, 3)");
                    table.CheckConstraint("CK_Orders_DeliveryPrice_MinValue", "\"DeliveryPrice\" >= 0.01");
                    table.CheckConstraint("CK_Orders_FinalPrice_MinValue", "\"FinalPrice\" >= 0.01");
                    table.CheckConstraint("CK_Orders_Status_Valid", "\"Status\" IN (1, 2, 3, 4, 5)");
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BookGenres",
                columns: table => new
                {
                    BookId = table.Column<Guid>(type: "uuid", nullable: false),
                    Genre = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookGenres", x => new { x.BookId, x.Genre });
                    table.ForeignKey(
                        name: "FK_BookGenres_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemSnapshots",
                columns: table => new
                {
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductName = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemSnapshots", x => new { x.OrderId, x.ProductId });
                    table.CheckConstraint("CK_ItemSnapshots_Quantity_MinValue", "\"Quantity\" >= 1");
                    table.CheckConstraint("CK_ItemSnapshots_UnitPrice_MinValue", "\"UnitPrice\" >= 0.01");
                    table.ForeignKey(
                        name: "FK_ItemSnapshots_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemSnapshots_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemSnapshots_ProductId",
                table: "ItemSnapshots",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookGenres");

            migrationBuilder.DropTable(
                name: "ItemSnapshots");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
