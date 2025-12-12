using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneForwardAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhoneForwards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OracleNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OracleName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Extension = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    DestinationNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ForwardedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ForwardedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ScheduledUnforwardAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UnforwardedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Ten4ForwardId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    LastErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhoneForwards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhoneForwardId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<int>(type: "int", nullable: false),
                    PerformedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PerformedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    Details = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_PhoneForwards_PhoneForwardId",
                        column: x => x.PhoneForwardId,
                        principalTable: "PhoneForwards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ErrorNotifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhoneForwardId = table.Column<int>(type: "int", nullable: false),
                    ErrorType = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotificationSent = table.Column<bool>(type: "bit", nullable: false),
                    NotificationSentAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolvedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ResolutionNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ErrorNotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ErrorNotifications_PhoneForwards_PhoneForwardId",
                        column: x => x.PhoneForwardId,
                        principalTable: "PhoneForwards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Action",
                table: "AuditLogs",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_PerformedAt",
                table: "AuditLogs",
                column: "PerformedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_PhoneForwardId",
                table: "AuditLogs",
                column: "PhoneForwardId");

            migrationBuilder.CreateIndex(
                name: "IX_ErrorNotifications_PhoneForwardId",
                table: "ErrorNotifications",
                column: "PhoneForwardId");

            migrationBuilder.CreateIndex(
                name: "IX_ErrorNotifications_ResolvedAt",
                table: "ErrorNotifications",
                column: "ResolvedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ErrorNotifications_ResolvedAt_NotificationSent",
                table: "ErrorNotifications",
                columns: new[] { "ResolvedAt", "NotificationSent" });

            migrationBuilder.CreateIndex(
                name: "IX_PhoneForwards_OracleNumber",
                table: "PhoneForwards",
                column: "OracleNumber");

            migrationBuilder.CreateIndex(
                name: "IX_PhoneForwards_PhoneNumber",
                table: "PhoneForwards",
                column: "PhoneNumber");

            migrationBuilder.CreateIndex(
                name: "IX_PhoneForwards_ScheduledUnforwardAt",
                table: "PhoneForwards",
                column: "ScheduledUnforwardAt");

            migrationBuilder.CreateIndex(
                name: "IX_PhoneForwards_Status",
                table: "PhoneForwards",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PhoneForwards_Status_ScheduledUnforwardAt",
                table: "PhoneForwards",
                columns: new[] { "Status", "ScheduledUnforwardAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "ErrorNotifications");

            migrationBuilder.DropTable(
                name: "PhoneForwards");
        }
    }
}
