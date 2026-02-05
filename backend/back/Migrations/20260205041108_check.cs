using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace back.Migrations
{
    /// <inheritdoc />
    public partial class check : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ServiceCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IconUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    Longitude = table.Column<double>(type: "float", nullable: true),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplacedByToken = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bids",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    WorkerId = table.Column<int>(type: "int", nullable: false),
                    WorkerUserId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Proposal = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    EstimatedHours = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcceptedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bids", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bids_Users_WorkerUserId",
                        column: x => x.WorkerUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Complaints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    FiledById = table.Column<int>(type: "int", nullable: false),
                    AgainstId = table.Column<int>(type: "int", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Evidence = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResolvedById = table.Column<int>(type: "int", nullable: true),
                    Resolution = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Complaints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Complaints_Users_AgainstId",
                        column: x => x.AgainstId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Complaints_Users_FiledById",
                        column: x => x.FiledById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Complaints_Users_ResolvedById",
                        column: x => x.ResolvedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    WorkerId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PlatformFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WorkerAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TransactionId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Users_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Users_WorkerId",
                        column: x => x.WorkerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    ReviewerId = table.Column<int>(type: "int", nullable: false),
                    RevieweeId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsWorkerReview = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_RevieweeId",
                        column: x => x.RevieweeId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_ReviewerId",
                        column: x => x.ReviewerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    AssignedWorkerId = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    EstimatedBudget = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FinalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PreferredDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PreferredTimeSlot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Images = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentTaskId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceTasks_ServiceTasks_ParentTaskId",
                        column: x => x.ParentTaskId,
                        principalTable: "ServiceTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceTasks_Users_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkerProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ServiceCategories = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExperienceYears = table.Column<int>(type: "int", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AverageRating = table.Column<double>(type: "float", nullable: false),
                    TotalReviews = table.Column<int>(type: "int", nullable: false),
                    CompletedTasks = table.Column<int>(type: "int", nullable: false),
                    ServiceRadius = table.Column<double>(type: "float", nullable: true),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    VerificationDocuments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CurrentTaskId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerProfiles_ServiceTasks_CurrentTaskId",
                        column: x => x.CurrentTaskId,
                        principalTable: "ServiceTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WorkerProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ServiceCategories",
                columns: new[] { "Id", "CreatedAt", "Description", "IconUrl", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 5, 4, 11, 8, 363, DateTimeKind.Utc).AddTicks(8091), "Home cleaning, deep cleaning, office cleaning", "cleaning.svg", true, "Cleaning" },
                    { 2, new DateTime(2026, 2, 5, 4, 11, 8, 363, DateTimeKind.Utc).AddTicks(8095), "Pipe repair, leak fixing, bathroom fixtures", "plumber.svg", true, "Plumber" },
                    { 3, new DateTime(2026, 2, 5, 4, 11, 8, 363, DateTimeKind.Utc).AddTicks(8096), "Wiring, switch repair, electrical installations", "electrician.svg", true, "Electrician" },
                    { 4, new DateTime(2026, 2, 5, 4, 11, 8, 363, DateTimeKind.Utc).AddTicks(8097), "Furniture repair, woodwork, installations", "carpenter.svg", true, "Carpenter" },
                    { 5, new DateTime(2026, 2, 5, 4, 11, 8, 363, DateTimeKind.Utc).AddTicks(8098), "AC servicing, gas refill, installation", "ac-repair.svg", true, "AC Repair" },
                    { 6, new DateTime(2026, 2, 5, 4, 11, 8, 363, DateTimeKind.Utc).AddTicks(8099), "Washing machine, refrigerator, microwave repair", "appliance.svg", true, "Appliance Repair" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "City", "CreatedAt", "Email", "FirstName", "IsActive", "IsEmailVerified", "LastName", "Latitude", "Longitude", "PasswordHash", "Phone", "ProfileImageUrl", "Role", "UpdatedAt", "ZipCode" },
                values: new object[,]
                {
                    { 1, "ServEase HQ", "Mumbai", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@servease.com", "System", true, true, "Admin", null, null, "$2a$11$G5m.oKMcidwOdPjPVQzfXezcjZ.9NYGGbqPYlADEuaDNCSOXN4Mj.", "1234567890", null, 3, null, "400001" },
                    { 2, "123 Koramangala", "Bangalore", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "customer1@test.com", "Rahul", true, true, "Sharma", null, null, "$2a$11$G5m.oKMcidwOdPjPVQzfXezcjZ.9NYGGbqPYlADEuaDNCSOXN4Mj.", "9876543210", null, 1, null, "560034" },
                    { 3, "456 Indiranagar", "Bangalore", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "customer2@test.com", "Priya", true, true, "Mehta", null, null, "$2a$11$G5m.oKMcidwOdPjPVQzfXezcjZ.9NYGGbqPYlADEuaDNCSOXN4Mj.", "9876543211", null, 1, null, "560038" },
                    { 4, "789 Whitefield", "Bangalore", new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), "worker1@test.com", "Rajesh", true, true, "Kumar", null, null, "$2a$11$G5m.oKMcidwOdPjPVQzfXezcjZ.9NYGGbqPYlADEuaDNCSOXN4Mj.", "9876543212", null, 2, null, "560066" },
                    { 5, "321 HSR Layout", "Bangalore", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "worker2@test.com", "Mohan", true, true, "Singh", null, null, "$2a$11$G5m.oKMcidwOdPjPVQzfXezcjZ.9NYGGbqPYlADEuaDNCSOXN4Mj.", "9876543213", null, 2, null, "560102" }
                });

            migrationBuilder.InsertData(
                table: "ServiceTasks",
                columns: new[] { "Id", "Address", "AssignedAt", "AssignedWorkerId", "Category", "City", "CompletedAt", "CreatedAt", "CustomerId", "Description", "EstimatedBudget", "FinalPrice", "Images", "Latitude", "Longitude", "Notes", "ParentTaskId", "PreferredDate", "PreferredTimeSlot", "StartedAt", "Status", "Title", "UpdatedAt", "ZipCode" },
                values: new object[,]
                {
                    { 1, "123 Koramangala", null, null, 5, "Bangalore", null, new DateTime(2024, 1, 31, 0, 0, 0, 0, DateTimeKind.Utc), 2, "My AC is running but not cooling the room. Needs servicing.", 2000m, null, null, 12.9352, 77.624499999999998, null, null, new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), "10:00 AM - 12:00 PM", null, 1, "AC Not Cooling", null, "560034" },
                    { 2, "123 Koramangala", null, null, 2, "Bangalore", null, new DateTime(2024, 1, 29, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Kitchen tap is leaking continuously. Need urgent repair.", 1500m, null, null, 12.9352, 77.624499999999998, null, null, new DateTime(2024, 2, 2, 0, 0, 0, 0, DateTimeKind.Utc), "2:00 PM - 4:00 PM", null, 1, "Kitchen Tap Leaking", null, "560034" }
                });

            migrationBuilder.InsertData(
                table: "WorkerProfiles",
                columns: new[] { "Id", "AverageRating", "Bio", "CompletedTasks", "CreatedAt", "CurrentTaskId", "ExperienceYears", "HourlyRate", "IsVerified", "ServiceCategories", "ServiceRadius", "Status", "TotalReviews", "UpdatedAt", "UserId", "VerificationDocuments" },
                values: new object[,]
                {
                    { 1, 4.7999999999999998, "Experienced AC technician with 8+ years of experience", 45, new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), null, 8, 500m, true, "5", 10.0, 1, 25, null, 4, null },
                    { 2, 4.9000000000000004, "Professional plumber specializing in residential and commercial work", 62, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), null, 10, 400m, true, "2", 10.0, 1, 38, null, 5, null }
                });

            migrationBuilder.InsertData(
                table: "Bids",
                columns: new[] { "Id", "AcceptedAt", "Amount", "CreatedAt", "EstimatedHours", "Proposal", "RejectedAt", "Status", "TaskId", "UpdatedAt", "WorkerId", "WorkerUserId" },
                values: new object[,]
                {
                    { 1, null, 1800m, new DateTime(2024, 1, 31, 0, 0, 0, 0, DateTimeKind.Utc), 2, "I can fix your AC. Will do full service.", null, 1, 1, null, 1, 4 },
                    { 2, null, 2000m, new DateTime(2024, 1, 31, 0, 0, 0, 0, DateTimeKind.Utc), 3, "Complete AC service with warranty.", null, 1, 1, null, 2, 5 },
                    { 3, null, 1200m, new DateTime(2024, 1, 29, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Quick tap repair. Same day service.", null, 1, 2, null, 2, 5 }
                });

            migrationBuilder.InsertData(
                table: "ServiceTasks",
                columns: new[] { "Id", "Address", "AssignedAt", "AssignedWorkerId", "Category", "City", "CompletedAt", "CreatedAt", "CustomerId", "Description", "EstimatedBudget", "FinalPrice", "Images", "Latitude", "Longitude", "Notes", "ParentTaskId", "PreferredDate", "PreferredTimeSlot", "StartedAt", "Status", "Title", "UpdatedAt", "ZipCode" },
                values: new object[,]
                {
                    { 3, "456 Indiranagar", new DateTime(2024, 1, 30, 0, 0, 0, 0, DateTimeKind.Utc), 1, 3, "Bangalore", null, new DateTime(2024, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc), 3, "3 switches in bedroom not working. Need immediate fix.", 1000m, 800m, null, 12.978400000000001, 77.640799999999999, null, null, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, 3, "Electrical Switch Repair", null, "560038" },
                    { 4, "123 Koramangala", new DateTime(2024, 1, 19, 0, 0, 0, 0, DateTimeKind.Utc), 2, 1, "Bangalore", new DateTime(2024, 1, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Full house deep cleaning required for 3BHK apartment.", 3000m, 2800m, null, 12.9352, 77.624499999999998, null, null, new DateTime(2024, 1, 21, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 21, 0, 0, 0, 0, DateTimeKind.Utc), 5, "Deep Home Cleaning", null, "560034" },
                    { 5, "456 Indiranagar", new DateTime(2024, 1, 9, 0, 0, 0, 0, DateTimeKind.Utc), 2, 2, "Bangalore", new DateTime(2024, 1, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 6, 0, 0, 0, 0, DateTimeKind.Utc), 3, "Bathroom drain pipe is blocked. Water not draining.", 1200m, 1000m, null, 12.978400000000001, 77.640799999999999, null, null, new DateTime(2024, 1, 11, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 11, 0, 0, 0, 0, DateTimeKind.Utc), 5, "Bathroom Pipe Repair", null, "560038" }
                });

            migrationBuilder.InsertData(
                table: "Bids",
                columns: new[] { "Id", "AcceptedAt", "Amount", "CreatedAt", "EstimatedHours", "Proposal", "RejectedAt", "Status", "TaskId", "UpdatedAt", "WorkerId", "WorkerUserId" },
                values: new object[,]
                {
                    { 4, null, 800m, new DateTime(2024, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Switch repair with quality parts.", null, 2, 3, null, 1, 4 },
                    { 5, null, 2800m, new DateTime(2024, 1, 17, 0, 0, 0, 0, DateTimeKind.Utc), 6, "Professional deep cleaning service.", null, 2, 4, null, 2, 5 },
                    { 6, null, 1000m, new DateTime(2024, 1, 7, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Expert drain unclogging.", null, 2, 5, null, 2, 5 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "CompletedAt", "CreatedAt", "CustomerId", "Notes", "PaymentMethod", "PlatformFee", "ProcessedAt", "Status", "TaskId", "TransactionId", "WorkerAmount", "WorkerId" },
                values: new object[,]
                {
                    { 1, 2800m, new DateTime(2024, 1, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 21, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, "UPI", 280m, null, 3, 4, "TXN001", 2520m, 5 },
                    { 2, 1000m, new DateTime(2024, 1, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 11, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, "Card", 100m, null, 3, 5, "TXN002", 900m, 5 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "CreatedAt", "IsVisible", "IsWorkerReview", "Rating", "RevieweeId", "ReviewerId", "TaskId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Excellent cleaning! Very thorough and professional.", new DateTime(2024, 1, 22, 0, 0, 0, 0, DateTimeKind.Utc), true, false, 5, 5, 2, 4, null },
                    { 2, "Fixed the drain quickly. Great work!", new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc), true, false, 5, 5, 3, 5, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bids_TaskId_WorkerId",
                table: "Bids",
                columns: new[] { "TaskId", "WorkerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bids_WorkerId",
                table: "Bids",
                column: "WorkerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bids_WorkerUserId",
                table: "Bids",
                column: "WorkerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_AgainstId",
                table: "Complaints",
                column: "AgainstId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_FiledById",
                table: "Complaints",
                column: "FiledById");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_ResolvedById",
                table: "Complaints",
                column: "ResolvedById");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_TaskId",
                table: "Complaints",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CustomerId",
                table: "Payments",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TaskId",
                table: "Payments",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_WorkerId",
                table: "Payments",
                column: "WorkerId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_RevieweeId",
                table: "Reviews",
                column: "RevieweeId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ReviewerId",
                table: "Reviews",
                column: "ReviewerId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_TaskId_ReviewerId_RevieweeId",
                table: "Reviews",
                columns: new[] { "TaskId", "ReviewerId", "RevieweeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTasks_AssignedWorkerId",
                table: "ServiceTasks",
                column: "AssignedWorkerId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTasks_CustomerId",
                table: "ServiceTasks",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTasks_ParentTaskId",
                table: "ServiceTasks",
                column: "ParentTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Phone",
                table: "Users",
                column: "Phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkerProfiles_CurrentTaskId",
                table: "WorkerProfiles",
                column: "CurrentTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerProfiles_UserId",
                table: "WorkerProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Bids_ServiceTasks_TaskId",
                table: "Bids",
                column: "TaskId",
                principalTable: "ServiceTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bids_WorkerProfiles_WorkerId",
                table: "Bids",
                column: "WorkerId",
                principalTable: "WorkerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_ServiceTasks_TaskId",
                table: "Complaints",
                column: "TaskId",
                principalTable: "ServiceTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_ServiceTasks_TaskId",
                table: "Payments",
                column: "TaskId",
                principalTable: "ServiceTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_ServiceTasks_TaskId",
                table: "Reviews",
                column: "TaskId",
                principalTable: "ServiceTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTasks_WorkerProfiles_AssignedWorkerId",
                table: "ServiceTasks",
                column: "AssignedWorkerId",
                principalTable: "WorkerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkerProfiles_ServiceTasks_CurrentTaskId",
                table: "WorkerProfiles");

            migrationBuilder.DropTable(
                name: "Bids");

            migrationBuilder.DropTable(
                name: "Complaints");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "ServiceCategories");

            migrationBuilder.DropTable(
                name: "ServiceTasks");

            migrationBuilder.DropTable(
                name: "WorkerProfiles");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
