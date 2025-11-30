using System.ComponentModel.DataAnnotations;

namespace BeFitApp.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Data")]
        public DateTime SessionDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Czas (min)")]
        public int DurationMinutes { get; set; } = 60;

        public string UserId { get; set; } = string.Empty;


        public ApplicationUser? User { get; set; }

        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}
