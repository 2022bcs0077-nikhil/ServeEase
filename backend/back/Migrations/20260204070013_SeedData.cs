using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace back.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 7, 0, 12, 238, DateTimeKind.Utc).AddTicks(5765));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 7, 0, 12, 238, DateTimeKind.Utc).AddTicks(5769));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 7, 0, 12, 238, DateTimeKind.Utc).AddTicks(5770));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 7, 0, 12, 238, DateTimeKind.Utc).AddTicks(5771));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 7, 0, 12, 238, DateTimeKind.Utc).AddTicks(5773));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 7, 0, 12, 238, DateTimeKind.Utc).AddTicks(5774));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "City", "CreatedAt", "Email", "FirstName", "IsActive", "IsEmailVerified", "LastName", "Latitude", "Longitude", "PasswordHash", "Phone", "ProfileImageUrl", "Role", "UpdatedAt", "ZipCode" },
                values: new object[,]
                {
                    { 2, "123 Koramangala", "Bangalore", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "customer1@test.com", "Rahul", true, true, "Sharma", null, null, "$2a$11$Zqu7onNGGp14XZGey7.W4uabHRAKSpomccMVk5BFWpDv.7U9tFA0C", "9876543210", null, 1, null, "560034" },
                    { 3, "456 Indiranagar", "Bangalore", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "customer2@test.com", "Priya", true, true, "Mehta", null, null, "$2a$11$Zqu7onNGGp14XZGey7.W4uabHRAKSpomccMVk5BFWpDv.7U9tFA0C", "9876543211", null, 1, null, "560038" },
                    { 4, "789 Whitefield", "Bangalore", new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), "worker1@test.com", "Rajesh", true, true, "Kumar", null, null, "$2a$11$Zqu7onNGGp14XZGey7.W4uabHRAKSpomccMVk5BFWpDv.7U9tFA0C", "9876543212", null, 2, null, "560066" },
                    { 5, "321 HSR Layout", "Bangalore", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "worker2@test.com", "Mohan", true, true, "Singh", null, null, "$2a$11$Zqu7onNGGp14XZGey7.W4uabHRAKSpomccMVk5BFWpDv.7U9tFA0C", "9876543213", null, 2, null, "560102" }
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Bids",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ServiceTasks",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ServiceTasks",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ServiceTasks",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ServiceTasks",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ServiceTasks",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "WorkerProfiles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "WorkerProfiles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 6, 16, 8, 156, DateTimeKind.Utc).AddTicks(9207));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 6, 16, 8, 156, DateTimeKind.Utc).AddTicks(9211));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 6, 16, 8, 156, DateTimeKind.Utc).AddTicks(9212));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 6, 16, 8, 156, DateTimeKind.Utc).AddTicks(9214));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 6, 16, 8, 156, DateTimeKind.Utc).AddTicks(9215));

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 4, 6, 16, 8, 156, DateTimeKind.Utc).AddTicks(9216));
        }
    }
}
