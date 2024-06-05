using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketingSystem.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SuggestedCategory = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                });

            // Create stored procedure
            migrationBuilder.Sql(@"
                CREATE PROCEDURE GetTicketsByStatus
                    @Status INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    SELECT 
                        Id,
                        Title,
                        Description,
                        Status,
                        CreatedAt,
                        UpdatedAt,
                        SuggestedCategory
                    FROM Tickets
                    WHERE Status = @Status
                    ORDER BY CreatedAt DESC;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetTicketsByStatus");
            migrationBuilder.DropTable(name: "Tickets");
        }
    }
}
