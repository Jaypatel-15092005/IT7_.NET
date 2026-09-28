namespace SmartBloodAPI.Models
{
    public class Donor
    {
        public int DonorId { get; set; }

        public int UserId { get; set; }

        public int BloodGroupId { get; set; }

        public decimal? Weight { get; set; }

        public DateTime? LastDonationDate { get; set; }

        public string AvailableStatus { get; set; } = "";

        public string? MedicalCondition { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation property
        public User? User { get; set; }
    }
}
