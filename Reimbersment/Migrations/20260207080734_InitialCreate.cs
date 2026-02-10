using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reimbersment.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Companies",
                schema: "dbo",
                columns: table => new
                {
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Industry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateFormat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Companylogo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateFieldSeperator = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeFormat = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TimeDisplayFormat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Timezone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AdjustForDST = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SalaryProcessDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BiometricURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.CompanyId);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                schema: "dbo",
                columns: table => new
                {
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DepartmentId);
                });

            migrationBuilder.CreateTable(
                name: "Designations",
                schema: "dbo",
                columns: table => new
                {
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DesignationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designations", x => x.DesignationId);
                });

            migrationBuilder.CreateTable(
                name: "ReimbursementsHeads",
                schema: "dbo",
                columns: table => new
                {
                    ReimbursementsHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimbursementHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReimbursementDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaximumReimbursableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimbursementsHeads", x => x.ReimbursementsHeadId);
                });

            migrationBuilder.CreateTable(
                name: "ReimburshmentMasters",
                schema: "dbo",
                columns: table => new
                {
                    ReimburshmentMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimburshmentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimburshmentMasters", x => x.ReimburshmentMasterId);
                });

            migrationBuilder.CreateTable(
                name: "CompanyBranches",
                schema: "dbo",
                columns: table => new
                {
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyBranches", x => x.CompanyBranchId);
                    table.ForeignKey(
                        name: "FK_CompanyBranches_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReimburshmentLimits",
                schema: "dbo",
                columns: table => new
                {
                    ReimburshmentLimitsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LimitAmmount = table.Column<int>(type: "int", nullable: true),
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimburshmentMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimburshmentLimits", x => x.ReimburshmentLimitsId);
                    table.ForeignKey(
                        name: "FK_ReimburshmentLimits_Designations_DesignationId",
                        column: x => x.DesignationId,
                        principalSchema: "dbo",
                        principalTable: "Designations",
                        principalColumn: "DesignationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReimburshmentLimits_ReimburshmentMasters_ReimburshmentMasterId",
                        column: x => x.ReimburshmentMasterId,
                        principalSchema: "dbo",
                        principalTable: "ReimburshmentMasters",
                        principalColumn: "ReimburshmentMasterId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeBasicDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupLeader = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeFirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EmployeeMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfJoining = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateOfExit = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PostedInCity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ManagerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsOnProbation = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeBasicDetailes", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK_EmployeeBasicDetailes_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeBasicDetailes_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "dbo",
                        principalTable: "Departments",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeBasicDetailes_Designations_DesignationId",
                        column: x => x.DesignationId,
                        principalSchema: "dbo",
                        principalTable: "Designations",
                        principalColumn: "DesignationId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeBasicDetailes_EmployeeBasicDetailes_ManagerId",
                        column: x => x.ManagerId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                });

            migrationBuilder.CreateTable(
                name: "ReimbursementRequests",
                schema: "dbo",
                columns: table => new
                {
                    ReimbursementRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateOfExpense = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RequestAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReceiptImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfRequest = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReimburshmentMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimburshmentLimitsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GSTNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimbursementRequests", x => x.ReimbursementRequestId);
                    table.ForeignKey(
                        name: "FK_ReimbursementRequests_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReimbursementRequests_ReimburshmentLimits_ReimburshmentLimitsId",
                        column: x => x.ReimburshmentLimitsId,
                        principalSchema: "dbo",
                        principalTable: "ReimburshmentLimits",
                        principalColumn: "ReimburshmentLimitsId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ReimbursementRequests_ReimburshmentMasters_ReimburshmentMasterId",
                        column: x => x.ReimburshmentMasterId,
                        principalSchema: "dbo",
                        principalTable: "ReimburshmentMasters",
                        principalColumn: "ReimburshmentMasterId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranches_CompanyId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_DepartmentId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_ManagerId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimbursementRequests_EmployeeId",
                schema: "dbo",
                table: "ReimbursementRequests",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimbursementRequests_ReimburshmentLimitsId",
                schema: "dbo",
                table: "ReimbursementRequests",
                column: "ReimburshmentLimitsId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimbursementRequests_ReimburshmentMasterId",
                schema: "dbo",
                table: "ReimbursementRequests",
                column: "ReimburshmentMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimburshmentLimits_DesignationId",
                schema: "dbo",
                table: "ReimburshmentLimits",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimburshmentLimits_ReimburshmentMasterId",
                schema: "dbo",
                table: "ReimburshmentLimits",
                column: "ReimburshmentMasterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReimbursementRequests",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ReimbursementsHeads",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeBasicDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ReimburshmentLimits",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "CompanyBranches",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Departments",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Designations",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ReimburshmentMasters",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Companies",
                schema: "dbo");
        }
    }
}
