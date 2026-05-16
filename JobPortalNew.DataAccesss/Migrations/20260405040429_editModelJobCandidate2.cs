using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortalNew.DataAccesss.Migrations
{
    /// <inheritdoc />
    public partial class editModelJobCandidate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobCandidates_AspNetUsers_CandidateId",
                table: "JobCandidates");

            migrationBuilder.AlterColumn<int>(
                name: "Salary",
                table: "CompanyJobs",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateIndex(
                name: "IX_JobCandidates_CompanyJobId",
                table: "JobCandidates",
                column: "CompanyJobId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobCandidates_AspNetUsers_CandidateId",
                table: "JobCandidates",
                column: "CandidateId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JobCandidates_CompanyJobs_CompanyJobId",
                table: "JobCandidates",
                column: "CompanyJobId",
                principalTable: "CompanyJobs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobCandidates_AspNetUsers_CandidateId",
                table: "JobCandidates");

            migrationBuilder.DropForeignKey(
                name: "FK_JobCandidates_CompanyJobs_CompanyJobId",
                table: "JobCandidates");

            migrationBuilder.DropIndex(
                name: "IX_JobCandidates_CompanyJobId",
                table: "JobCandidates");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salary",
                table: "CompanyJobs",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_JobCandidates_AspNetUsers_CandidateId",
                table: "JobCandidates",
                column: "CandidateId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
