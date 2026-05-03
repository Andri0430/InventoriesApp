using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MicroserviceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class seed_suppliers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Suppliers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Suppliers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Suppliers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Suppliers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3870), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3874) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3920), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3921) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3931), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3932) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3941), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3941) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3949), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3950) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3961), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3961) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3968), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3969) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3975), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3976) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3982), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3983) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000010"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3994), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(3995) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4002), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4003) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4010), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4010) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4017), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4018) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4025), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4025) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4032), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4032) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4040), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4040) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4047), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4047) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4056), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4056) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4063), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4063) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4069), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4070) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4076), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4077) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4083), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4084) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4097), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4098) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000024"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4105), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4106) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000025"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4112), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4113) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000026"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4119), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4119) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000027"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4125), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4126) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000028"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4132), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4132) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000029"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4139), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4139) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000030"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4145), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4146) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000031"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4152), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4152) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000032"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4158), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4159) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000033"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4165), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4165) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000034"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4174), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4174) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000035"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4181), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4181) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000036"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4187), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4188) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000037"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4194), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4194) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000038"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4201), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4201) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000039"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4207), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4208) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000040"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4213), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4214) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000041"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4220), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4220) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000042"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4226), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4227) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000043"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4233), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4233) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000044"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4240), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4240) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000045"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4253), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4254) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000046"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4260), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4261) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000047"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4267), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4268) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000048"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4275), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4275) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000049"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4282), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4282) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000050"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4289), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(4289) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7069), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7071) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7106), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7107) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7122), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7123) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7138), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7138) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7152), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7152) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7169), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7169) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7193), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7193) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7206), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7207) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7220), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7220) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000010"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7238), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7239) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7253), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7253) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7267), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7267) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7280), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7281) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7294), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7295) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7308), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7308) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7321), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7322) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7335), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7335) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7356), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7357) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7370), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7371) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7383), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7384) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7397), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7397) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7410), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7411) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7423), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7424) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000024"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7437), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7437) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000025"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7450), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7450) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000026"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7463), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7464) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000027"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7477), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7477) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000028"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7490), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7491) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000029"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7511), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7511) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000030"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7524), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7525) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000031"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7538), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7538) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000032"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7551), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7551) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000033"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7564), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7564) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000034"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7579), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7579) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000035"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7592), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7593) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000036"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7605), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7606) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000037"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7619), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7619) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000038"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7632), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7632) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000039"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7645), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7646) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000040"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7665), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7666) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000041"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7679), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7679) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000042"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7692), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7692) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000043"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7705), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7705) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000044"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7718), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7718) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000045"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7731), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7731) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000046"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7744), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7745) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000047"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7758), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7758) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000048"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7771), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7771) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000049"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7784), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7784) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000050"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7797), new DateTime(2026, 4, 30, 4, 35, 1, 747, DateTimeKind.Utc).AddTicks(7798) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-0001-0001-0001-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(3033), new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(3034) });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Address", "CreatedAt", "Email", "Name", "Phone", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000001"), "Address for Supplier 1", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6078), "supplier_1@gmail.com", "Supplier 1", "081234567801", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6079) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000002"), "Address for Supplier 2", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6109), "supplier_2@gmail.com", "Supplier 2", "081234567802", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6110) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000003"), "Address for Supplier 3", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6188), "supplier_3@gmail.com", "Supplier 3", "081234567803", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6188) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000004"), "Address for Supplier 4", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6201), "supplier_4@gmail.com", "Supplier 4", "081234567804", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6202) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000005"), "Address for Supplier 5", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6214), "supplier_5@gmail.com", "Supplier 5", "081234567805", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6214) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000006"), "Address for Supplier 6", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6229), "supplier_6@gmail.com", "Supplier 6", "081234567806", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6229) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000007"), "Address for Supplier 7", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6241), "supplier_7@gmail.com", "Supplier 7", "081234567807", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6241) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000008"), "Address for Supplier 8", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6252), "supplier_8@gmail.com", "Supplier 8", "081234567808", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6253) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000009"), "Address for Supplier 9", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6265), "supplier_9@gmail.com", "Supplier 9", "081234567809", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6265) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000010"), "Address for Supplier 10", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6282), "supplier_10@gmail.com", "Supplier 10", "081234567810", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6282) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000011"), "Address for Supplier 11", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6295), "supplier_11@gmail.com", "Supplier 11", "081234567811", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6295) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000012"), "Address for Supplier 12", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6307), "supplier_12@gmail.com", "Supplier 12", "081234567812", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6307) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000013"), "Address for Supplier 13", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6319), "supplier_13@gmail.com", "Supplier 13", "081234567813", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6319) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000014"), "Address for Supplier 14", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6331), "supplier_14@gmail.com", "Supplier 14", "081234567814", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6331) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000015"), "Address for Supplier 15", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6343), "supplier_15@gmail.com", "Supplier 15", "081234567815", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6344) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000016"), "Address for Supplier 16", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6356), "supplier_16@gmail.com", "Supplier 16", "081234567816", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6356) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000017"), "Address for Supplier 17", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6375), "supplier_17@gmail.com", "Supplier 17", "081234567817", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6376) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000018"), "Address for Supplier 18", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6389), "supplier_18@gmail.com", "Supplier 18", "081234567818", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6390) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000019"), "Address for Supplier 19", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6402), "supplier_19@gmail.com", "Supplier 19", "081234567819", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6402) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000020"), "Address for Supplier 20", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6414), "supplier_20@gmail.com", "Supplier 20", "081234567820", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6414) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000021"), "Address for Supplier 21", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6426), "supplier_21@gmail.com", "Supplier 21", "081234567821", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6426) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000022"), "Address for Supplier 22", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6438), "supplier_22@gmail.com", "Supplier 22", "081234567822", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6438) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000023"), "Address for Supplier 23", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6450), "supplier_23@gmail.com", "Supplier 23", "081234567823", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6450) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000024"), "Address for Supplier 24", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6462), "supplier_24@gmail.com", "Supplier 24", "081234567824", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6463) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000025"), "Address for Supplier 25", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6474), "supplier_25@gmail.com", "Supplier 25", "081234567825", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6475) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000026"), "Address for Supplier 26", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6486), "supplier_26@gmail.com", "Supplier 26", "081234567826", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6487) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000027"), "Address for Supplier 27", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6499), "supplier_27@gmail.com", "Supplier 27", "081234567827", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6499) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000028"), "Address for Supplier 28", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6511), "supplier_28@gmail.com", "Supplier 28", "081234567828", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6511) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000029"), "Address for Supplier 29", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6523), "supplier_29@gmail.com", "Supplier 29", "081234567829", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6523) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000030"), "Address for Supplier 30", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6535), "supplier_30@gmail.com", "Supplier 30", "081234567830", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6535) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000031"), "Address for Supplier 31", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6554), "supplier_31@gmail.com", "Supplier 31", "081234567831", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6555) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000032"), "Address for Supplier 32", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6566), "supplier_32@gmail.com", "Supplier 32", "081234567832", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6567) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000033"), "Address for Supplier 33", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6579), "supplier_33@gmail.com", "Supplier 33", "081234567833", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6579) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000034"), "Address for Supplier 34", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6592), "supplier_34@gmail.com", "Supplier 34", "081234567834", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6593) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000035"), "Address for Supplier 35", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6604), "supplier_35@gmail.com", "Supplier 35", "081234567835", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6604) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000036"), "Address for Supplier 36", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6616), "supplier_36@gmail.com", "Supplier 36", "081234567836", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6616) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000037"), "Address for Supplier 37", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6628), "supplier_37@gmail.com", "Supplier 37", "081234567837", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6629) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000038"), "Address for Supplier 38", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6640), "supplier_38@gmail.com", "Supplier 38", "081234567838", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6641) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000039"), "Address for Supplier 39", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6652), "supplier_39@gmail.com", "Supplier 39", "081234567839", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6653) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000040"), "Address for Supplier 40", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6664), "supplier_40@gmail.com", "Supplier 40", "081234567840", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6664) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000041"), "Address for Supplier 41", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6676), "supplier_41@gmail.com", "Supplier 41", "081234567841", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6677) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000042"), "Address for Supplier 42", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6688), "supplier_42@gmail.com", "Supplier 42", "081234567842", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6688) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000043"), "Address for Supplier 43", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6700), "supplier_43@gmail.com", "Supplier 43", "081234567843", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6700) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000044"), "Address for Supplier 44", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6720), "supplier_44@gmail.com", "Supplier 44", "081234567844", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6720) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000045"), "Address for Supplier 45", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6732), "supplier_45@gmail.com", "Supplier 45", "081234567845", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6732) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000046"), "Address for Supplier 46", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6744), "supplier_46@gmail.com", "Supplier 46", "081234567846", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6744) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000047"), "Address for Supplier 47", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6755), "supplier_47@gmail.com", "Supplier 47", "081234567847", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6756) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000048"), "Address for Supplier 48", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6767), "supplier_48@gmail.com", "Supplier 48", "081234567848", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6768) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000049"), "Address for Supplier 49", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6779), "supplier_49@gmail.com", "Supplier 49", "081234567849", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6780) },
                    { new Guid("d1e2f3a4-0001-0001-0001-000000000050"), "Address for Supplier 50", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6791), "supplier_50@gmail.com", "Supplier 50", "081234567850", new DateTime(2026, 4, 30, 4, 35, 1, 748, DateTimeKind.Utc).AddTicks(6792) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000004"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000005"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000006"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000007"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000008"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000009"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000010"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000011"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000012"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000013"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000014"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000015"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000016"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000017"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000018"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000019"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000020"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000021"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000022"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000023"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000024"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000025"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000026"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000027"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000028"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000029"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000030"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000031"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000032"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000033"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000034"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000035"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000036"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000037"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000038"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000039"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000040"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000041"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000042"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000043"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000044"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000045"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000046"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000047"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000048"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000049"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-0001-0001-0001-000000000050"));

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Suppliers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Suppliers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Suppliers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Suppliers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2340), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2344) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2394), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2395) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2408), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2409) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2421), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2422) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2434), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2434) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2450), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2450) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2463), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2463) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2475), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2475) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2487), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2487) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000010"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2505), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2506) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2516), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2517) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2527), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2528) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2538), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2539) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2549), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2550) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2560), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2560) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2570), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2570) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2580), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2580) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2605), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2605) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2615), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2616) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2626), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2626) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2636), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2636) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2645), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2646) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2655), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2655) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000024"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2666), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2666) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000025"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2677), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2678) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000026"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2689), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2689) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000027"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2700), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2700) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000028"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2712), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2712) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000029"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2724), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2724) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000030"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2735), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2736) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000031"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2747), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2747) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000032"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2759), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2759) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000033"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2769), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2769) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000034"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2783), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2783) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000035"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2794), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2795) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000036"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2805), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2806) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000037"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2816), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2817) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000038"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2839), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2839) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000039"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2851), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2851) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000040"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2862), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2862) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000041"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2873), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2874) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000042"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2885), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2885) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000043"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2896), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2896) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000044"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2908), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2908) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000045"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2919), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2919) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000046"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2930), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2930) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000047"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2941), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2941) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000048"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2952), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2953) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000049"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2963), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2963) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("b1c2d3e4-0001-0001-0001-000000000050"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2973), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(2974) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9043), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9047) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000002"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9111), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9112) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000003"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9154), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9156) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000004"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9177), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9178) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000005"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9197), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9197) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000006"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9220), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9220) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000007"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9240), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9240) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000008"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9259), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9259) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000009"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9276), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9277) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000010"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9304), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9305) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000011"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9325), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9326) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000012"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9344), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9344) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000013"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9360), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9360) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000014"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9379), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9379) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000015"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9413), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9413) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000016"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9433), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9433) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000017"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9457), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9458) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000018"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9480), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9481) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000019"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9500), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9501) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000020"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9520), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9521) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000021"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9540), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9540) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000022"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9560), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9560) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000023"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9580), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9580) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000024"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9643), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9644) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000025"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9669), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9670) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000026"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9708), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9709) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000027"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9740), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9741) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000028"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9762), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9762) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000029"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9793), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9794) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000030"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9815), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9815) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000031"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9834), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9835) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000032"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9855), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9855) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000033"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9873), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9874) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000034"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9898), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9898) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000035"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9919), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9919) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000036"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9940), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9940) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000037"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9973), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9974) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000038"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9994), new DateTime(2026, 4, 28, 7, 53, 36, 517, DateTimeKind.Utc).AddTicks(9994) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000039"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(15), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(15) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000040"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(35), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(36) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000041"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(55), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(56) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000042"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(76), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(76) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000043"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(95), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(95) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000044"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(115), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(115) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000045"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(134), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(134) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000046"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(152), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(152) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000047"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(172), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(172) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000048"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(193), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(193) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000049"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(223), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(224) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c1d2e3f4-0001-0001-0001-000000000050"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(244), new DateTime(2026, 4, 28, 7, 53, 36, 518, DateTimeKind.Utc).AddTicks(244) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-0001-0001-0001-000000000001"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 4, 28, 7, 53, 36, 519, DateTimeKind.Utc).AddTicks(1574), new DateTime(2026, 4, 28, 7, 53, 36, 519, DateTimeKind.Utc).AddTicks(1578) });
        }
    }
}
