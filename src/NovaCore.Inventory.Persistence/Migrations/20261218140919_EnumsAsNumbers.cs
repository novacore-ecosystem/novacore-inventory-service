using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Inventory.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnumsAsNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rewrite stored names as numbers, then cast; the provider cannot cast text to integer on its own
            migrationBuilder.Sql(@"
                UPDATE reservations SET
                    status = CASE status WHEN 'Active' THEN '1' WHEN 'Consumed' THEN '2' WHEN 'Failed' THEN '4' WHEN 'Released' THEN '3' ELSE status END;
                UPDATE stock_counts SET
                    status = CASE status WHEN 'Cancelled' THEN '3' WHEN 'Completed' THEN '2' WHEN 'Open' THEN '1' ELSE status END;
                UPDATE stock_documents SET
                    type = CASE type WHEN 'Adjustment' THEN '4' WHEN 'Issue' THEN '2' WHEN 'Receipt' THEN '1' WHEN 'Transfer' THEN '3' ELSE type END,
                    status = CASE status WHEN 'Cancelled' THEN '3' WHEN 'Confirmed' THEN '2' WHEN 'Draft' THEN '1' ELSE status END;
                UPDATE stock_movements SET
                    type = CASE type WHEN 'Adjustment' THEN '5' WHEN 'Count' THEN '6' WHEN 'Issue' THEN '2' WHEN 'Receipt' THEN '1' WHEN 'Release' THEN '8' WHEN 'Reservation' THEN '7' WHEN 'Return' THEN '10' WHEN 'Sale' THEN '9' WHEN 'TransferIn' THEN '4' WHEN 'TransferOut' THEN '3' ELSE type END;
                ALTER TABLE reservations
                    ALTER COLUMN status TYPE integer USING status::integer;
                ALTER TABLE stock_counts
                    ALTER COLUMN status TYPE integer USING status::integer;
                ALTER TABLE stock_documents
                    ALTER COLUMN type TYPE integer USING type::integer,
                    ALTER COLUMN status TYPE integer USING status::integer;
                ALTER TABLE stock_movements
                    ALTER COLUMN type TYPE integer USING type::integer;
            ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "stock_movements",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "stock_documents",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "stock_documents",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "stock_counts",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "reservations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
