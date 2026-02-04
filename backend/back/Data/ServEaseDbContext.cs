using Microsoft.EntityFrameworkCore;
using back.Models.Entities;
using back.Models.Enums;

namespace back.Data
{
    public class ServEaseDbContext : DbContext
    {
        public ServEaseDbContext(DbContextOptions<ServEaseDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<WorkerProfile> WorkerProfiles { get; set; }
        public DbSet<ServiceTask> ServiceTasks { get; set; }
        public DbSet<Bid> Bids { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<ServiceCategoryEntity> ServiceCategories { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Phone).IsUnique();

                entity.HasOne(e => e.WorkerProfile)
                    .WithOne(e => e.User)
                    .HasForeignKey<WorkerProfile>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // WorkerProfile configuration
            modelBuilder.Entity<WorkerProfile>(entity =>
            {
                entity.HasIndex(e => e.UserId).IsUnique();

                entity.Property(e => e.HourlyRate).HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.CurrentTask)
                    .WithMany()
                    .HasForeignKey(e => e.CurrentTaskId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ServiceTask configuration
            modelBuilder.Entity<ServiceTask>(entity =>
            {
                entity.HasOne(e => e.Customer)
                    .WithMany(e => e.PostedTasks)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AssignedWorker)
                    .WithMany(e => e.AssignedTasks)
                    .HasForeignKey(e => e.AssignedWorkerId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.ParentTask)
                    .WithMany(e => e.ExtendedTasks)
                    .HasForeignKey(e => e.ParentTaskId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.EstimatedBudget).HasColumnType("decimal(18,2)");
                entity.Property(e => e.FinalPrice).HasColumnType("decimal(18,2)");
            });

            // Bid configuration
            modelBuilder.Entity<Bid>(entity =>
            {
                entity.HasOne(e => e.Task)
                    .WithMany(e => e.Bids)
                    .HasForeignKey(e => e.TaskId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Worker)
                    .WithMany(e => e.Bids)
                    .HasForeignKey(e => e.WorkerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.WorkerUser)
                    .WithMany(e => e.Bids)
                    .HasForeignKey(e => e.WorkerUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.TaskId, e.WorkerId }).IsUnique();
            });

            // Payment configuration
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasOne(e => e.Task)
                    .WithMany(e => e.Payments)
                    .HasForeignKey(e => e.TaskId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Customer)
                    .WithMany(e => e.PaymentsMade)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Worker)
                    .WithMany(e => e.PaymentsReceived)
                    .HasForeignKey(e => e.WorkerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Review configuration
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasOne(e => e.Task)
                    .WithMany(e => e.Reviews)
                    .HasForeignKey(e => e.TaskId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Reviewer)
                    .WithMany(e => e.ReviewsGiven)
                    .HasForeignKey(e => e.ReviewerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Reviewee)
                    .WithMany(e => e.ReviewsReceived)
                    .HasForeignKey(e => e.RevieweeId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.TaskId, e.ReviewerId, e.RevieweeId }).IsUnique();
            });

            // Complaint configuration
            modelBuilder.Entity<Complaint>(entity =>
            {
                entity.HasOne(e => e.Task)
                    .WithMany(e => e.Complaints)
                    .HasForeignKey(e => e.TaskId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.FiledBy)
                    .WithMany(e => e.ComplaintsFiled)
                    .HasForeignKey(e => e.FiledById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Against)
                    .WithMany(e => e.ComplaintsAgainst)
                    .HasForeignKey(e => e.AgainstId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ResolvedBy)
                    .WithMany()
                    .HasForeignKey(e => e.ResolvedById)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // RefreshToken configuration
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.Token).IsUnique();
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Service Categories
            modelBuilder.Entity<ServiceCategoryEntity>().HasData(
                new ServiceCategoryEntity { Id = 1, Name = "Cleaning", Description = "Home cleaning, deep cleaning, office cleaning", IconUrl = "cleaning.svg" },
                new ServiceCategoryEntity { Id = 2, Name = "Plumber", Description = "Pipe repair, leak fixing, bathroom fixtures", IconUrl = "plumber.svg" },
                new ServiceCategoryEntity { Id = 3, Name = "Electrician", Description = "Wiring, switch repair, electrical installations", IconUrl = "electrician.svg" },
                new ServiceCategoryEntity { Id = 4, Name = "Carpenter", Description = "Furniture repair, woodwork, installations", IconUrl = "carpenter.svg" },
                new ServiceCategoryEntity { Id = 5, Name = "AC Repair", Description = "AC servicing, gas refill, installation", IconUrl = "ac-repair.svg" },
                new ServiceCategoryEntity { Id = 6, Name = "Appliance Repair", Description = "Washing machine, refrigerator, microwave repair", IconUrl = "appliance.svg" }
            );

            // Password hash for Test@123
            var testPasswordHash = "$2a$11$G5m.oKMcidwOdPjPVQzfXezcjZ.9NYGGbqPYlADEuaDNCSOXN4Mj.";
            var baseDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Seed Users: Admin, 2 Customers, 2 Workers
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1, FirstName = "System", LastName = "Admin", Email = "admin@servease.com",
                    PasswordHash = testPasswordHash, Phone = "1234567890", Role = UserRole.Admin,
                    IsActive = true, IsEmailVerified = true, Address = "ServEase HQ", City = "Mumbai", ZipCode = "400001",
                    CreatedAt = baseDate
                },
                new User
                {
                    Id = 2, FirstName = "Rahul", LastName = "Sharma", Email = "customer1@test.com",
                    PasswordHash = testPasswordHash, Phone = "9876543210", Role = UserRole.Customer,
                    IsActive = true, IsEmailVerified = true, Address = "123 Koramangala", City = "Bangalore", ZipCode = "560034",
                    CreatedAt = baseDate.AddDays(1)
                },
                new User
                {
                    Id = 3, FirstName = "Priya", LastName = "Mehta", Email = "customer2@test.com",
                    PasswordHash = testPasswordHash, Phone = "9876543211", Role = UserRole.Customer,
                    IsActive = true, IsEmailVerified = true, Address = "456 Indiranagar", City = "Bangalore", ZipCode = "560038",
                    CreatedAt = baseDate.AddDays(2)
                },
                new User
                {
                    Id = 4, FirstName = "Rajesh", LastName = "Kumar", Email = "worker1@test.com",
                    PasswordHash = testPasswordHash, Phone = "9876543212", Role = UserRole.Worker,
                    IsActive = true, IsEmailVerified = true, Address = "789 Whitefield", City = "Bangalore", ZipCode = "560066",
                    CreatedAt = baseDate.AddDays(3)
                },
                new User
                {
                    Id = 5, FirstName = "Mohan", LastName = "Singh", Email = "worker2@test.com",
                    PasswordHash = testPasswordHash, Phone = "9876543213", Role = UserRole.Worker,
                    IsActive = true, IsEmailVerified = true, Address = "321 HSR Layout", City = "Bangalore", ZipCode = "560102",
                    CreatedAt = baseDate.AddDays(4)
                }
            );

            // Seed Worker Profiles
            modelBuilder.Entity<WorkerProfile>().HasData(
                new WorkerProfile
                {
                    Id = 1, UserId = 4, Bio = "Experienced AC technician with 8+ years of experience",
                    ServiceCategories = "5", HourlyRate = 500, IsVerified = true, Status = WorkerStatus.Available,
                    AverageRating = 4.8, TotalReviews = 25, CompletedTasks = 45, ExperienceYears = 8,
                    CreatedAt = baseDate.AddDays(3)
                },
                new WorkerProfile
                {
                    Id = 2, UserId = 5, Bio = "Professional plumber specializing in residential and commercial work",
                    ServiceCategories = "2", HourlyRate = 400, IsVerified = true, Status = WorkerStatus.Available,
                    AverageRating = 4.9, TotalReviews = 38, CompletedTasks = 62, ExperienceYears = 10,
                    CreatedAt = baseDate.AddDays(4)
                }
            );

            // Seed Tasks: 2 Open, 1 Assigned, 2 Completed
            modelBuilder.Entity<ServiceTask>().HasData(
                new ServiceTask
                {
                    Id = 1, Title = "AC Not Cooling", Description = "My AC is running but not cooling the room. Needs servicing.",
                    Category = ServiceCategory.ACRepair, Status = ServiceTaskStatus.Open, CustomerId = 2,
                    Address = "123 Koramangala", City = "Bangalore", ZipCode = "560034",
                    Latitude = 12.9352, Longitude = 77.6245, EstimatedBudget = 2000,
                    PreferredDate = baseDate.AddDays(35), PreferredTimeSlot = "10:00 AM - 12:00 PM",
                    CreatedAt = baseDate.AddDays(30)
                },
                new ServiceTask
                {
                    Id = 2, Title = "Kitchen Tap Leaking", Description = "Kitchen tap is leaking continuously. Need urgent repair.",
                    Category = ServiceCategory.Plumber, Status = ServiceTaskStatus.Open, CustomerId = 2,
                    Address = "123 Koramangala", City = "Bangalore", ZipCode = "560034",
                    Latitude = 12.9352, Longitude = 77.6245, EstimatedBudget = 1500,
                    PreferredDate = baseDate.AddDays(32), PreferredTimeSlot = "2:00 PM - 4:00 PM",
                    CreatedAt = baseDate.AddDays(28)
                },
                new ServiceTask
                {
                    Id = 3, Title = "Electrical Switch Repair", Description = "3 switches in bedroom not working. Need immediate fix.",
                    Category = ServiceCategory.Electrician, Status = ServiceTaskStatus.Assigned, CustomerId = 3,
                    AssignedWorkerId = 1, Address = "456 Indiranagar", City = "Bangalore", ZipCode = "560038",
                    Latitude = 12.9784, Longitude = 77.6408, EstimatedBudget = 1000, FinalPrice = 800,
                    PreferredDate = baseDate.AddDays(31), AssignedAt = baseDate.AddDays(29),
                    CreatedAt = baseDate.AddDays(27)
                },
                new ServiceTask
                {
                    Id = 4, Title = "Deep Home Cleaning", Description = "Full house deep cleaning required for 3BHK apartment.",
                    Category = ServiceCategory.Cleaning, Status = ServiceTaskStatus.Completed, CustomerId = 2,
                    AssignedWorkerId = 2, Address = "123 Koramangala", City = "Bangalore", ZipCode = "560034",
                    Latitude = 12.9352, Longitude = 77.6245, EstimatedBudget = 3000, FinalPrice = 2800,
                    PreferredDate = baseDate.AddDays(20), AssignedAt = baseDate.AddDays(18),
                    StartedAt = baseDate.AddDays(20), CompletedAt = baseDate.AddDays(20),
                    CreatedAt = baseDate.AddDays(15)
                },
                new ServiceTask
                {
                    Id = 5, Title = "Bathroom Pipe Repair", Description = "Bathroom drain pipe is blocked. Water not draining.",
                    Category = ServiceCategory.Plumber, Status = ServiceTaskStatus.Completed, CustomerId = 3,
                    AssignedWorkerId = 2, Address = "456 Indiranagar", City = "Bangalore", ZipCode = "560038",
                    Latitude = 12.9784, Longitude = 77.6408, EstimatedBudget = 1200, FinalPrice = 1000,
                    PreferredDate = baseDate.AddDays(10), AssignedAt = baseDate.AddDays(8),
                    StartedAt = baseDate.AddDays(10), CompletedAt = baseDate.AddDays(10),
                    CreatedAt = baseDate.AddDays(5)
                }
            );

            // Seed Bids
            modelBuilder.Entity<Bid>().HasData(
                new Bid { Id = 1, TaskId = 1, WorkerId = 1, WorkerUserId = 4, Amount = 1800, Proposal = "I can fix your AC. Will do full service.", EstimatedHours = 2, Status = BidStatus.Pending, CreatedAt = baseDate.AddDays(30) },
                new Bid { Id = 2, TaskId = 1, WorkerId = 2, WorkerUserId = 5, Amount = 2000, Proposal = "Complete AC service with warranty.", EstimatedHours = 3, Status = BidStatus.Pending, CreatedAt = baseDate.AddDays(30) },
                new Bid { Id = 3, TaskId = 2, WorkerId = 2, WorkerUserId = 5, Amount = 1200, Proposal = "Quick tap repair. Same day service.", EstimatedHours = 1, Status = BidStatus.Pending, CreatedAt = baseDate.AddDays(28) },
                new Bid { Id = 4, TaskId = 3, WorkerId = 1, WorkerUserId = 4, Amount = 800, Proposal = "Switch repair with quality parts.", EstimatedHours = 1, Status = BidStatus.Accepted, CreatedAt = baseDate.AddDays(27) },
                new Bid { Id = 5, TaskId = 4, WorkerId = 2, WorkerUserId = 5, Amount = 2800, Proposal = "Professional deep cleaning service.", EstimatedHours = 6, Status = BidStatus.Accepted, CreatedAt = baseDate.AddDays(16) },
                new Bid { Id = 6, TaskId = 5, WorkerId = 2, WorkerUserId = 5, Amount = 1000, Proposal = "Expert drain unclogging.", EstimatedHours = 2, Status = BidStatus.Accepted, CreatedAt = baseDate.AddDays(6) }
            );

            // Seed Reviews for completed tasks
            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, TaskId = 4, ReviewerId = 2, RevieweeId = 5, Rating = 5, Comment = "Excellent cleaning! Very thorough and professional.", CreatedAt = baseDate.AddDays(21) },
                new Review { Id = 2, TaskId = 5, ReviewerId = 3, RevieweeId = 5, Rating = 5, Comment = "Fixed the drain quickly. Great work!", CreatedAt = baseDate.AddDays(11) }
            );

            // Seed Payments for completed tasks
            modelBuilder.Entity<Payment>().HasData(
                new Payment { Id = 1, TaskId = 4, CustomerId = 2, WorkerId = 5, Amount = 2800, PlatformFee = 280, WorkerAmount = 2520, Status = PaymentStatus.Completed, PaymentMethod = "UPI", TransactionId = "TXN001", CreatedAt = baseDate.AddDays(20), CompletedAt = baseDate.AddDays(20) },
                new Payment { Id = 2, TaskId = 5, CustomerId = 3, WorkerId = 5, Amount = 1000, PlatformFee = 100, WorkerAmount = 900, Status = PaymentStatus.Completed, PaymentMethod = "Card", TransactionId = "TXN002", CreatedAt = baseDate.AddDays(10), CompletedAt = baseDate.AddDays(10) }
            );
        }
    }
}
