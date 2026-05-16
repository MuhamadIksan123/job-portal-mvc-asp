using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortalNew.DataAccesss.Migrations
{
    /// <inheritdoc />
    public partial class FixJobCandidateRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobCandidates_CompanyJobs_CompanyJobId",
                table: "JobCandidates");

            migrationBuilder.AddForeignKey(
                name: "FK_JobCandidates_CompanyJobs_CompanyJobId",
                table: "JobCandidates",
                column: "CompanyJobId",
                principalTable: "CompanyJobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobCandidates_CompanyJobs_CompanyJobId",
                table: "JobCandidates");

            migrationBuilder.AddForeignKey(
                name: "FK_JobCandidates_CompanyJobs_CompanyJobId",
                table: "JobCandidates",
                column: "CompanyJobId",
                principalTable: "CompanyJobs",
                principalColumn: "Id");
        }
    }
}
