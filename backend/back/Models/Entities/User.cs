using System.ComponentModel.DataAnnotations;
using back.Models.Enums;

namespace back.Models.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(10)]
        public string? ZipCode { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsEmailVerified { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public string? ProfileImageUrl { get; set; }

        // Navigation properties
        public virtual WorkerProfile? WorkerProfile { get; set; }
        public virtual ICollection<ServiceTask> PostedTasks { get; set; } = new List<ServiceTask>();
        public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
        public virtual ICollection<Review> ReviewsGiven { get; set; } = new List<Review>();
        public virtual ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();
        public virtual ICollection<Complaint> ComplaintsFiled { get; set; } = new List<Complaint>();
        public virtual ICollection<Complaint> ComplaintsAgainst { get; set; } = new List<Complaint>();
        public virtual ICollection<Payment> PaymentsMade { get; set; } = new List<Payment>();
        public virtual ICollection<Payment> PaymentsReceived { get; set; } = new List<Payment>();

        public string FullName => $"{FirstName} {LastName}";
    }
}
