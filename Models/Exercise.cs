using System.ComponentModel.DataAnnotations;

namespace BeFitApp.Models
{
    public class Exercise
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Serie")]
        public int Sets { get; set; }

        [Required]
        [Display(Name = "Powtórzenia")]
        public int Reps { get; set; }

        [Display(Name = "Ciężar (kg)")]
        public decimal Weight { get; set; }

        public int TrainingSessionId { get; set; }
        public TrainingSession TrainingSession { get; set; } = null!;

        public int ExerciseTypeId { get; set; }
        public ExerciseType ExerciseType { get; set; } = null!;
    }
}
