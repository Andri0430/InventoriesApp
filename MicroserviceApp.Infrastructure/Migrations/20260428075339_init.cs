using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MicroserviceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SellPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    ReserveStock = table.Column<int>(type: "int", nullable: false),
                    MinStock = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockIn",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DateDraft = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateApproved = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateCanceled = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockIn", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockIn_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockIn_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockOut",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DateDraft = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateApproved = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateCanceled = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOut", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockOut_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000001"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2340), "Category 1", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2344) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000002"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2394), "Category 2", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2395) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000003"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2408), "Category 3", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2409) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000004"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2421), "Category 4", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2422) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000005"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2434), "Category 5", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2434) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000006"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2450), "Category 6", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2450) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000007"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2463), "Category 7", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2463) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000008"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2475), "Category 8", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2475) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000009"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2487), "Category 9", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2487) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000010"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2505), "Category 10", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2506) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000011"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2516), "Category 11", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2517) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000012"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2527), "Category 12", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2528) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000013"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2538), "Category 13", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2539) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000014"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2549), "Category 14", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2550) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000015"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2560), "Category 15", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2560) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000016"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2570), "Category 16", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2570) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000017"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2580), "Category 17", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2580) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000018"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2605), "Category 18", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2605) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000019"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2615), "Category 19", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2616) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000020"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2626), "Category 20", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2626) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000021"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2636), "Category 21", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2636) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000022"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2645), "Category 22", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2646) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000023"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2655), "Category 23", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2655) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000024"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2666), "Category 24", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2666) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000025"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2677), "Category 25", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2678) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000026"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2689), "Category 26", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2689) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000027"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2700), "Category 27", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2700) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000028"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2712), "Category 28", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2712) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000029"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2724), "Category 29", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2724) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000030"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2735), "Category 30", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2736) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000031"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2747), "Category 31", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2747) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000032"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2759), "Category 32", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2759) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000033"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2769), "Category 33", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2769) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000034"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2783), "Category 34", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2783) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000035"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2794), "Category 35", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2795) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000036"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2805), "Category 36", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2806) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000037"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2816), "Category 37", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2817) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000038"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2839), "Category 38", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2839) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000039"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2851), "Category 39", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2851) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000040"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2862), "Category 40", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2862) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000041"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2873), "Category 41", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2874) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000042"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2885), "Category 42", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2885) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000043"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2896), "Category 43", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2896) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000044"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2908), "Category 44", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2908) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000045"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2919), "Category 45", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2919) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000046"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2930), "Category 46", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2930) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000047"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2941), "Category 47", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2941) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000048"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2952), "Category 48", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2953) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000049"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2963), "Category 49", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2963) },
                    { new Guid("b1c2d3e4-0001-0001-0001-000000000050"), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2973), "Category 50", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2974) }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-0001-0001-0001-000000000001"), new DateTime(2026, 4, 28, 7, 53, 36, 519, DateTimeKind.Utc).AddTicks(1574), "Admin", new DateTime(2026, 4, 28, 7, 53, 36, 519, DateTimeKind.Utc).AddTicks(1578) },
                    { new Guid("a1b2c3d4-0003-0003-0003-000000000003"), new DateTime(2025, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Staff", new DateTime(2025, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Code", "CreatedAt", "Description", "IsActive", "MinStock", "Name", "Price", "ReserveStock", "SellPrice", "Stock", "Unit", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000001"), new Guid("b1c2d3e4-0001-0001-0001-000000000001"), "P001", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9043), "Description for Product 1", true, 6, "Product 1", 11.00m, 0, 16.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9047) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000002"), new Guid("b1c2d3e4-0001-0001-0001-000000000002"), "P002", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9111), "Description for Product 2", true, 7, "Product 2", 12.00m, 0, 17.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9112) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000003"), new Guid("b1c2d3e4-0001-0001-0001-000000000003"), "P003", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9154), "Description for Product 3", true, 8, "Product 3", 13.00m, 0, 18.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9156) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000004"), new Guid("b1c2d3e4-0001-0001-0001-000000000004"), "P004", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9177), "Description for Product 4", true, 9, "Product 4", 14.00m, 0, 19.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9178) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000005"), new Guid("b1c2d3e4-0001-0001-0001-000000000005"), "P005", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9197), "Description for Product 5", true, 10, "Product 5", 15.00m, 0, 20.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9197) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000006"), new Guid("b1c2d3e4-0001-0001-0001-000000000006"), "P006", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9220), "Description for Product 6", true, 11, "Product 6", 16.00m, 0, 21.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9220) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000007"), new Guid("b1c2d3e4-0001-0001-0001-000000000007"), "P007", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9240), "Description for Product 7", true, 12, "Product 7", 17.00m, 0, 22.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9240) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000008"), new Guid("b1c2d3e4-0001-0001-0001-000000000008"), "P008", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9259), "Description for Product 8", true, 13, "Product 8", 18.00m, 0, 23.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9259) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000009"), new Guid("b1c2d3e4-0001-0001-0001-000000000009"), "P009", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9276), "Description for Product 9", true, 14, "Product 9", 19.00m, 0, 24.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9277) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000010"), new Guid("b1c2d3e4-0001-0001-0001-000000000010"), "P010", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9304), "Description for Product 10", true, 15, "Product 10", 20.00m, 0, 25.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9305) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000011"), new Guid("b1c2d3e4-0001-0001-0001-000000000011"), "P011", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9325), "Description for Product 11", true, 16, "Product 11", 21.00m, 0, 26.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9326) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000012"), new Guid("b1c2d3e4-0001-0001-0001-000000000012"), "P012", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9344), "Description for Product 12", true, 17, "Product 12", 22.00m, 0, 27.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9344) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000013"), new Guid("b1c2d3e4-0001-0001-0001-000000000013"), "P013", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9360), "Description for Product 13", true, 18, "Product 13", 23.00m, 0, 28.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9360) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000014"), new Guid("b1c2d3e4-0001-0001-0001-000000000014"), "P014", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9379), "Description for Product 14", true, 19, "Product 14", 24.00m, 0, 29.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9379) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000015"), new Guid("b1c2d3e4-0001-0001-0001-000000000015"), "P015", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9413), "Description for Product 15", true, 20, "Product 15", 25.00m, 0, 30.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9413) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000016"), new Guid("b1c2d3e4-0001-0001-0001-000000000016"), "P016", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9433), "Description for Product 16", true, 21, "Product 16", 26.00m, 0, 31.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9433) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000017"), new Guid("b1c2d3e4-0001-0001-0001-000000000017"), "P017", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9457), "Description for Product 17", true, 22, "Product 17", 27.00m, 0, 32.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9458) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000018"), new Guid("b1c2d3e4-0001-0001-0001-000000000018"), "P018", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9480), "Description for Product 18", true, 23, "Product 18", 28.00m, 0, 33.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9481) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000019"), new Guid("b1c2d3e4-0001-0001-0001-000000000019"), "P019", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9500), "Description for Product 19", true, 24, "Product 19", 29.00m, 0, 34.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9501) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000020"), new Guid("b1c2d3e4-0001-0001-0001-000000000020"), "P020", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9520), "Description for Product 20", true, 25, "Product 20", 30.00m, 0, 35.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9521) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000021"), new Guid("b1c2d3e4-0001-0001-0001-000000000021"), "P021", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9540), "Description for Product 21", true, 26, "Product 21", 31.00m, 0, 36.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9540) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000022"), new Guid("b1c2d3e4-0001-0001-0001-000000000022"), "P022", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9560), "Description for Product 22", true, 27, "Product 22", 32.00m, 0, 37.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9560) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000023"), new Guid("b1c2d3e4-0001-0001-0001-000000000023"), "P023", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9580), "Description for Product 23", true, 28, "Product 23", 33.00m, 0, 38.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9580) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000024"), new Guid("b1c2d3e4-0001-0001-0001-000000000024"), "P024", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9643), "Description for Product 24", true, 29, "Product 24", 34.00m, 0, 39.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9644) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000025"), new Guid("b1c2d3e4-0001-0001-0001-000000000025"), "P025", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9669), "Description for Product 25", true, 30, "Product 25", 35.00m, 0, 40.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9670) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000026"), new Guid("b1c2d3e4-0001-0001-0001-000000000026"), "P026", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9708), "Description for Product 26", true, 31, "Product 26", 36.00m, 0, 41.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9709) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000027"), new Guid("b1c2d3e4-0001-0001-0001-000000000027"), "P027", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9740), "Description for Product 27", true, 32, "Product 27", 37.00m, 0, 42.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9741) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000028"), new Guid("b1c2d3e4-0001-0001-0001-000000000028"), "P028", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9762), "Description for Product 28", true, 33, "Product 28", 38.00m, 0, 43.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9762) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000029"), new Guid("b1c2d3e4-0001-0001-0001-000000000029"), "P029", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9793), "Description for Product 29", true, 34, "Product 29", 39.00m, 0, 44.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9794) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000030"), new Guid("b1c2d3e4-0001-0001-0001-000000000030"), "P030", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9815), "Description for Product 30", true, 35, "Product 30", 40.00m, 0, 45.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9815) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000031"), new Guid("b1c2d3e4-0001-0001-0001-000000000031"), "P031", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9834), "Description for Product 31", true, 36, "Product 31", 41.00m, 0, 46.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9835) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000032"), new Guid("b1c2d3e4-0001-0001-0001-000000000032"), "P032", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9855), "Description for Product 32", true, 37, "Product 32", 42.00m, 0, 47.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9855) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000033"), new Guid("b1c2d3e4-0001-0001-0001-000000000033"), "P033", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9873), "Description for Product 33", true, 38, "Product 33", 43.00m, 0, 48.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9874) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000034"), new Guid("b1c2d3e4-0001-0001-0001-000000000034"), "P034", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9898), "Description for Product 34", true, 39, "Product 34", 44.00m, 0, 49.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9898) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000035"), new Guid("b1c2d3e4-0001-0001-0001-000000000035"), "P035", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9919), "Description for Product 35", true, 40, "Product 35", 45.00m, 0, 50.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9919) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000036"), new Guid("b1c2d3e4-0001-0001-0001-000000000036"), "P036", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9940), "Description for Product 36", true, 41, "Product 36", 46.00m, 0, 51.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9940) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000037"), new Guid("b1c2d3e4-0001-0001-0001-000000000037"), "P037", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9973), "Description for Product 37", true, 42, "Product 37", 47.00m, 0, 52.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9974) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000038"), new Guid("b1c2d3e4-0001-0001-0001-000000000038"), "P038", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9994), "Description for Product 38", true, 43, "Product 38", 48.00m, 0, 53.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9994) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000039"), new Guid("b1c2d3e4-0001-0001-0001-000000000039"), "P039", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(15), "Description for Product 39", true, 44, "Product 39", 49.00m, 0, 54.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(15) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000040"), new Guid("b1c2d3e4-0001-0001-0001-000000000040"), "P040", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(35), "Description for Product 40", true, 45, "Product 40", 50.00m, 0, 55.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(36) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000041"), new Guid("b1c2d3e4-0001-0001-0001-000000000041"), "P041", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(55), "Description for Product 41", true, 46, "Product 41", 51.00m, 0, 56.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(56) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000042"), new Guid("b1c2d3e4-0001-0001-0001-000000000042"), "P042", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(76), "Description for Product 42", true, 47, "Product 42", 52.00m, 0, 57.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(76) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000043"), new Guid("b1c2d3e4-0001-0001-0001-000000000043"), "P043", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(95), "Description for Product 43", true, 48, "Product 43", 53.00m, 0, 58.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(95) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000044"), new Guid("b1c2d3e4-0001-0001-0001-000000000044"), "P044", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(115), "Description for Product 44", true, 49, "Product 44", 54.00m, 0, 59.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(115) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000045"), new Guid("b1c2d3e4-0001-0001-0001-000000000045"), "P045", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(134), "Description for Product 45", true, 50, "Product 45", 55.00m, 0, 60.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(134) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000046"), new Guid("b1c2d3e4-0001-0001-0001-000000000046"), "P046", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(152), "Description for Product 46", true, 51, "Product 46", 56.00m, 0, 61.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(152) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000047"), new Guid("b1c2d3e4-0001-0001-0001-000000000047"), "P047", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(172), "Description for Product 47", true, 52, "Product 47", 57.00m, 0, 62.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(172) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000048"), new Guid("b1c2d3e4-0001-0001-0001-000000000048"), "P048", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(193), "Description for Product 48", true, 53, "Product 48", 58.00m, 0, 63.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(193) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000049"), new Guid("b1c2d3e4-0001-0001-0001-000000000049"), "P049", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(223), "Description for Product 49", true, 54, "Product 49", 59.00m, 0, 64.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(224) },
                    { new Guid("c1d2e3f4-0001-0001-0001-000000000050"), new Guid("b1c2d3e4-0001-0001-0001-000000000050"), "P050", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(244), "Description for Product 50", true, 55, "Product 50", 60.00m, 0, 65.00m, 0, "pcs", new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(244) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Code",
                table: "Products",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockIn_ProductId",
                table: "StockIn",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockIn_SupplierId",
                table: "StockIn",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOut_ProductId",
                table: "StockOut",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StockIn");

            migrationBuilder.DropTable(
                name: "StockOut");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
