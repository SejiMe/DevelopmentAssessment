using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.infrastructure.efcore.migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    PK_Customer = table.Column<Guid>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.PK_Customer);
                });

            migrationBuilder.CreateTable(
                name: "OnboardingEvent",
                columns: table => new
                {
                    PK_OnboardingEvent = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EventName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EventDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnboardingEvent", x => x.PK_OnboardingEvent);
                });

            migrationBuilder.CreateTable(
                name: "OnboardedCustomers",
                columns: table => new
                {
                    PK_CustomerOnboard = table.Column<Guid>(type: "TEXT", nullable: false),
                    FK_Customer = table.Column<Guid>(type: "TEXT", nullable: false),
                    FK_OnboardingEvent = table.Column<int>(type: "INTEGER", nullable: false),
                    OnboardingStatus = table.Column<char>(type: "TEXT", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CustomerSignature = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnboardedCustomers", x => x.PK_CustomerOnboard);
                    table.ForeignKey(
                        name: "FK_OnboardedCustomers_Customer_FK_Customer",
                        column: x => x.FK_Customer,
                        principalTable: "Customer",
                        principalColumn: "PK_Customer",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OnboardedCustomers_OnboardingEvent_FK_OnboardingEvent",
                        column: x => x.FK_OnboardingEvent,
                        principalTable: "OnboardingEvent",
                        principalColumn: "PK_OnboardingEvent",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OnboardedCustomers_FK_Customer",
                table: "OnboardedCustomers",
                column: "FK_Customer");

            migrationBuilder.CreateIndex(
                name: "IX_OnboardedCustomers_FK_OnboardingEvent",
                table: "OnboardedCustomers",
                column: "FK_OnboardingEvent");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OnboardedCustomers");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "OnboardingEvent");
        }
    }
}
