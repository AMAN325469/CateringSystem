using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CateringSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    AdminId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.AdminId);
                    table.CheckConstraint("CK_Admin_Email", "[Email] LIKE '_%@_%._%'");
                });

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessage",
                columns: table => new
                {
                    MessageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessage", x => x.MessageId);
                    table.CheckConstraint("CK_ContactMessage_Email", "[Email] LIKE '_%@_%._%'");
                    table.CheckConstraint("CK_ContactMessage_Phone", "[Phone] IS NULL OR (LEN([Phone]) = 10 AND [Phone] NOT LIKE '%[^0-9]%')");
                });

            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.CustomerId);
                    table.CheckConstraint("CK_Customer_Email", "[Email] LIKE '_%@_%._%'");
                    table.CheckConstraint("CK_Customer_Phone", "LEN([Phone]) = 10 AND [Phone] NOT LIKE '%[^0-9]%'");
                });

            migrationBuilder.CreateTable(
                name: "Package",
                columns: table => new
                {
                    PackageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MinGuests = table.Column<int>(type: "int", nullable: false),
                    MaxGuests = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package", x => x.PackageId);
                    table.CheckConstraint("CK_Package_MaxGuests", "[MaxGuests] >= [MinGuests]");
                    table.CheckConstraint("CK_Package_MinGuests", "[MinGuests] >= 1");
                    table.CheckConstraint("CK_Package_Price", "[Price] > 0");
                });

            migrationBuilder.CreateTable(
                name: "Service",
                columns: table => new
                {
                    ServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Service", x => x.ServiceId);
                });

            migrationBuilder.CreateTable(
                name: "MenuItem",
                columns: table => new
                {
                    MenuItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItem", x => x.MenuItemId);
                    table.CheckConstraint("CK_MenuItem_Price", "[Price] > 0");
                    table.ForeignKey(
                        name: "FK_MenuItem_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Booking",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingReference = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EventDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Guests = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AdditionalRequirements = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Booking", x => x.BookingId);
                    table.CheckConstraint("CK_Booking_Guests", "[Guests] >= 10 AND [Guests] <= 5000");
                    table.CheckConstraint("CK_Booking_Status", "[Status] IN ('Pending', 'Confirmed', 'Rejected', 'Completed')");
                    table.ForeignKey(
                        name: "FK_Booking_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Booking_Package_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Package",
                        principalColumn: "PackageId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Starters" },
                    { 2, "Main Course" },
                    { 3, "Breads & Rice" },
                    { 4, "Desserts" },
                    { 5, "Beverages" }
                });

            migrationBuilder.InsertData(
                table: "Package",
                columns: new[] { "PackageId", "Description", "IsActive", "MaxGuests", "MinGuests", "PackageName", "Price" },
                values: new object[,]
                {
                    { 1, "2 Starters, 2 Main Course Dishes, 1 Dal Preparation, Assorted Breads & Jeera Rice, 1 Dessert, Welcome Beverage, Buffet Setup & Service Staff", true, 150, 50, "Silver", 450.00m },
                    { 2, "4 Starters, 3 Main Course Dishes, Dal Makhani, Assorted Tandoori Breads, Veg Biryani & Pulao, 2 Desserts, 2 Welcome Beverages, 1 Live Chaat Counter, Uniformed Service Team", true, 300, 100, "Gold", 750.00m },
                    { 3, "6 Artisanal Starters, 4 Signature Main Course Dishes, Dal Makhani & Kadhi, Full Bread & Dum Biryani Bar, 3 Royal Desserts, Mocktail & Masala Chai Bar, 3 Live Counters, Dedicated Event Supervisor & Full Table Service", true, 1000, 200, "Platinum", 1200.00m }
                });

            migrationBuilder.InsertData(
                table: "Service",
                columns: new[] { "ServiceId", "Description", "ImagePath", "IsActive", "ServiceName" },
                values: new object[,]
                {
                    { 1, "Grand multi-course wedding banquets, sangeet dinners, and reception hospitality crafted with royal presentation.", "/images/services/wedding-catering.svg", true, "Wedding catering" },
                    { 2, "Punctual, refined buffet and boxed-meal catering for conferences, annual galas, and executive offsites.", "/images/services/corporate-events.svg", true, "Corporate events" },
                    { 3, "Warm, customizable menus for milestone birthdays, anniversaries, and intimate home celebrations.", "/images/services/house-parties.svg", true, "Birthday and house parties" },
                    { 4, "Interactive chef-manned chaat, tandoor, dosa, and dessert stations prepared fresh for your guests.", "/images/services/live-counters.svg", true, "Live counters" }
                });

            migrationBuilder.InsertData(
                table: "MenuItem",
                columns: new[] { "MenuItemId", "CategoryId", "Description", "ImagePath", "IsAvailable", "ItemName", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Char-grilled cottage cheese cubes marinated in spiced yogurt, bell peppers, and aromatic herbs.", "/images/menu/paneer-tikka.svg", true, "Paneer Tikka", 180.00m },
                    { 2, 1, "Crisp golden pastry rolls stuffed with julienned garden vegetables and toasted sesame.", "/images/menu/spring-rolls.svg", true, "Veg Spring Rolls", 140.00m },
                    { 3, 2, "Whole black lentils slow-simmered overnight with tomatoes, butter, and velvety cream.", "/images/menu/dal-makhani.svg", true, "Dal Makhani", 210.00m },
                    { 4, 2, "Soft paneer medallions simmered in a rich cashew, saffron, and cardamom tomato gravy.", "/images/menu/shahi-paneer.svg", true, "Shahi Paneer", 260.00m },
                    { 5, 2, "Seasonal farm-fresh vegetables tossed in a homestyle roasted onion and coriander masala.", "/images/menu/mix-veg.svg", true, "Mix Veg Curry", 190.00m },
                    { 6, 3, "Hand-stretched tandoor-baked flatbread brushed generously with clarified butter.", "/images/menu/butter-naan.svg", true, "Butter Naan", 45.00m },
                    { 7, 3, "Long-grain aged basmati rice layered with spiced vegetables, mint, and saffron steam.", "/images/menu/veg-biryani.svg", true, "Veg Biryani", 230.00m },
                    { 8, 4, "Warm milk-solid dumplings steeped in rose and green-cardamom sugar syrup.", "/images/menu/gulab-jamun.svg", true, "Gulab Jamun", 80.00m },
                    { 9, 4, "Delicate chhena patties soaked in chilled saffron milk garnished with pistachios.", "/images/menu/rasmalai.svg", true, "Rasmalai", 110.00m },
                    { 10, 5, "Freshly brewed Assam tea infused with crushed ginger, cardamom, and whole spices.", "/images/menu/masala-chai.svg", true, "Masala Chai", 30.00m },
                    { 11, 5, "Traditional churned yogurt cooler finished with rose water and toasted almond slivers.", "/images/menu/sweet-lassi.svg", true, "Sweet Lassi", 70.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Admin_Email",
                table: "Admin",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Admin_Username",
                table: "Admin",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Booking_BookingReference",
                table: "Booking",
                column: "BookingReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Booking_CustomerId",
                table: "Booking",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_EventDate",
                table: "Booking",
                column: "EventDate");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_PackageId",
                table: "Booking",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_Status",
                table: "Booking",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Category_CategoryName",
                table: "Category",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessage_IsRead",
                table: "ContactMessage",
                column: "IsRead");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_Email",
                table: "Customer",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MenuItem_CategoryId_ItemName",
                table: "MenuItem",
                columns: new[] { "CategoryId", "ItemName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Package_PackageName",
                table: "Package",
                column: "PackageName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Service_ServiceName",
                table: "Service",
                column: "ServiceName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "Booking");

            migrationBuilder.DropTable(
                name: "ContactMessage");

            migrationBuilder.DropTable(
                name: "MenuItem");

            migrationBuilder.DropTable(
                name: "Service");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "Package");

            migrationBuilder.DropTable(
                name: "Category");
        }
    }
}
