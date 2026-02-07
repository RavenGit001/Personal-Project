using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyProject.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoriesAndAccounts2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Acoounts_Users_UserId",
                table: "Acoounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Acoounts_AccountId",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Income_Acoounts_AccountId",
                table: "Income");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Acoounts",
                table: "Acoounts");

            migrationBuilder.RenameTable(
                name: "Acoounts",
                newName: "Accounts");

            migrationBuilder.RenameIndex(
                name: "IX_Acoounts_UserId",
                table: "Accounts",
                newName: "IX_Accounts_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Accounts",
                table: "Accounts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Users_UserId",
                table: "Accounts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Accounts_AccountId",
                table: "Expenses",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Income_Accounts_AccountId",
                table: "Income",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Users_UserId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Accounts_AccountId",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Income_Accounts_AccountId",
                table: "Income");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Accounts",
                table: "Accounts");

            migrationBuilder.RenameTable(
                name: "Accounts",
                newName: "Acoounts");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_UserId",
                table: "Acoounts",
                newName: "IX_Acoounts_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Acoounts",
                table: "Acoounts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Acoounts_Users_UserId",
                table: "Acoounts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Acoounts_AccountId",
                table: "Expenses",
                column: "AccountId",
                principalTable: "Acoounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Income_Acoounts_AccountId",
                table: "Income",
                column: "AccountId",
                principalTable: "Acoounts",
                principalColumn: "Id");
        }
    }
}
