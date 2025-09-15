using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingApp.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingManual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
               name: "Bookings",
               columns: table => new
               {
                   Id = table.Column<int>(nullable: false)
                       .Annotation("SqlServer:Identity", "1, 1"),

                   CheckInDate = table.Column<DateTime>(nullable: false),
                   CheckOutDate = table.Column<DateTime>(nullable: false),

                   EstimatedArrivalTime = table.Column<TimeSpan>(nullable: true),
                   Comment = table.Column<string>(nullable: true),

                   GuestsCount = table.Column<int>(nullable: false),
                   TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),

                   CreatedAt = table.Column<DateTime>(nullable: false),
                   Status = table.Column<int>(nullable: false),

                   ListingId = table.Column<int>(nullable: false),
                   ClientId = table.Column<int>(nullable: false),

                   FirstName = table.Column<string>(nullable: false),
                   LastName = table.Column<string>(nullable: false),
                   Email = table.Column<string>(nullable: false),
                   PhoneNumber = table.Column<string>(nullable: false),
                   Country = table.Column<string>(nullable: false),

                   ReceiveConfirmationEmail = table.Column<bool>(nullable: false),
                   ForAnotherPerson = table.Column<bool>(nullable: false),

                   CardHolderName = table.Column<string>(nullable: false),
                   CardNumber = table.Column<string>(nullable: false),
                   Expiration = table.Column<string>(nullable: false),
                   Cvc = table.Column<string>(nullable: false)
               },
               constraints: table =>
               {
                   table.PrimaryKey("PK_Bookings", x => x.Id);

                   table.ForeignKey(
                       name: "FK_Bookings_Listings_ListingId",
                       column: x => x.ListingId,
                       principalTable: "Listings",
                       principalColumn: "Id",
                       onDelete: ReferentialAction.Cascade);

                   table.ForeignKey(
                       name: "FK_Bookings_AspNetUsers_ClientId",
                       column: x => x.ClientId,
                       principalTable: "AspNetUsers",
                       principalColumn: "Id",
                       onDelete: ReferentialAction.Cascade);
               });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ListingId",
                table: "Bookings",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ClientId",
                table: "Bookings",
                column: "ClientId");
            //migrationBuilder.AlterColumn<bool>(
            //    name: "ReceiveConfirmationEmail",
            //    table: "Bookings",
            //    type: "bit",
            //    nullable: false,
            //    defaultValue: false,
            //    oldClrType: typeof(bool),
            //    oldType: "bit",
            //    oldNullable: true);

            //migrationBuilder.AlterColumn<string>(
            //    name: "PhoneNumber",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "",
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)",
            //    oldNullable: true);

            //migrationBuilder.AlterColumn<string>(
            //    name: "LastName",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "",
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)",
            //    oldNullable: true);

            //migrationBuilder.AlterColumn<bool>(
            //    name: "ForAnotherPerson",
            //    table: "Bookings",
            //    type: "bit",
            //    nullable: false,
            //    defaultValue: false,
            //    oldClrType: typeof(bool),
            //    oldType: "bit",
            //    oldNullable: true);

            //migrationBuilder.AlterColumn<string>(
            //    name: "FirstName",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "",
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)",
            //    oldNullable: true);

            //migrationBuilder.AlterColumn<string>(
            //    name: "Email",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "",
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)",
            //    oldNullable: true);

            //migrationBuilder.AlterColumn<string>(
            //    name: "Country",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "",
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)",
            //    oldNullable: true);

            //migrationBuilder.UpdateData(
            //    table: "AspNetUsers",
            //    keyColumn: "Id",
            //    keyValue: 1,
            //    column: "ConcurrencyStamp",
            //    value: "22969a81-8833-4ee9-a687-55570526dbe5");

            //migrationBuilder.UpdateData(
            //    table: "AspNetUsers",
            //    keyColumn: "Id",
            //    keyValue: 2,
            //    column: "ConcurrencyStamp",
            //    value: "cf41bd5a-a593-4823-b1d7-821c22b3770b");

            //migrationBuilder.UpdateData(
            //    table: "AspNetUsers",
            //    keyColumn: "Id",
            //    keyValue: 3,
            //    column: "ConcurrencyStamp",
            //    value: "061c3f5f-d6a2-42d6-a7b4-aa6ee1eeaaa6");

            //migrationBuilder.UpdateData(
            //    table: "AspNetUsers",
            //    keyColumn: "Id",
            //    keyValue: 4,
            //    column: "ConcurrencyStamp",
            //    value: "0194121a-c2e5-407e-ac34-47ab57ed62d6");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
               name: "Bookings");
            //migrationBuilder.AlterColumn<bool>(
            //    name: "ReceiveConfirmationEmail",
            //    table: "Bookings",
            //    type: "bit",
            //    nullable: true,
            //    oldClrType: typeof(bool),
            //    oldType: "bit");

            //migrationBuilder.AlterColumn<string>(
            //    name: "PhoneNumber",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: true,
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)");

            //migrationBuilder.AlterColumn<string>(
            //    name: "LastName",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: true,
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)");

            //migrationBuilder.AlterColumn<bool>(
            //    name: "ForAnotherPerson",
            //    table: "Bookings",
            //    type: "bit",
            //    nullable: true,
            //    oldClrType: typeof(bool),
            //    oldType: "bit");

            //migrationBuilder.AlterColumn<string>(
            //    name: "FirstName",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: true,
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)");

            //migrationBuilder.AlterColumn<string>(
            //    name: "Email",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: true,
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)");

            //migrationBuilder.AlterColumn<string>(
            //    name: "Country",
            //    table: "Bookings",
            //    type: "nvarchar(max)",
            //    nullable: true,
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)");

            //migrationBuilder.UpdateData(
            //    table: "AspNetUsers",
            //    keyColumn: "Id",
            //    keyValue: 1,
            //    column: "ConcurrencyStamp",
            //    value: "e7929d33-ec7e-4a22-9a03-18a01c87fc3e");

            //migrationBuilder.UpdateData(
            //    table: "AspNetUsers",
            //    keyColumn: "Id",
            //    keyValue: 2,
            //    column: "ConcurrencyStamp",
            //    value: "e8b03796-e9d6-4534-a58a-915f110834c9");

            //migrationBuilder.UpdateData(
            //    table: "AspNetUsers",
            //    keyColumn: "Id",
            //    keyValue: 3,
            //    column: "ConcurrencyStamp",
            //    value: "1cfb0747-f0f3-4217-bd3c-7dfdda64f9bf");

            //migrationBuilder.UpdateData(
            //    table: "AspNetUsers",
            //    keyColumn: "Id",
            //    keyValue: 4,
            //    column: "ConcurrencyStamp",
            //    value: "c45f8115-0dc5-4c4f-b728-d97af3e35c14");
        }
    }
}
