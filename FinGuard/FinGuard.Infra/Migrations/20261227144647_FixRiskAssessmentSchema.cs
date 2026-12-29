using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinGuard.Infra.Migrations
{
    /// <inheritdoc />
    public partial class FixRiskAssessmentSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskAssessmentRecord_Transactions_TransactionID",
                table: "RiskAssessmentRecord");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskAssessmentRecord",
                table: "RiskAssessmentRecord");

            migrationBuilder.RenameTable(
                name: "RiskAssessmentRecord",
                newName: "RiskAssessments");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskAssessments",
                table: "RiskAssessments",
                column: "TransactionID");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAssessments_Transactions_TransactionID",
                table: "RiskAssessments",
                column: "TransactionID",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskAssessments_Transactions_TransactionID",
                table: "RiskAssessments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskAssessments",
                table: "RiskAssessments");

            migrationBuilder.RenameTable(
                name: "RiskAssessments",
                newName: "RiskAssessmentRecord");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskAssessmentRecord",
                table: "RiskAssessmentRecord",
                column: "TransactionID");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAssessmentRecord_Transactions_TransactionID",
                table: "RiskAssessmentRecord",
                column: "TransactionID",
                principalTable: "Transactions",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
