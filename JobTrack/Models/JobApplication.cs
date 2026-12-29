using System.ComponentModel.DataAnnotations;

namespace JobTrack.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Company { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Location { get; set; }

        public DateTime DateApplied { get; set; } = DateTime.Today;

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;

        [StringLength(2000)]
        public string? Notes { get; set; }
    }

    public enum ApplicationStatus
    {
        Applied,
        Interview,
        Rejected,
        Offer
    }
}
