using System.ComponentModel.DataAnnotations;

namespace JobTrack.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
    }
}
