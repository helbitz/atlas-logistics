using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Atlas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Organizations",
                columns: new[] { "Id", "City", "Country", "CreatedAt", "CreatedBy", "CurrentPlan", "Industry", "IsActive", "LegalName", "LogoUrl", "MaxUsers", "MaxVehicles", "MaxWarehouses", "Name", "PostalCode", "StateProvince", "StreetAddress", "StripeCustomerId", "SubscriptionEndsAt", "SubscriptionStartsAt", "TaxId", "TrialEndsAt", "UpdatedAt", "UpdatedBy", "Website" },
                values: new object[] { 1L, "", "US", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, null, true, null, null, 999999, 999999, 2, "Atlas Demo", "", "", "", null, null, null, null, null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Organizations",
                keyColumn: "Id",
                keyValue: 1L);
        }
    }
}
