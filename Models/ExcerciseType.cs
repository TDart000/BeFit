using System.ComponentModel.DataAnnotations;

namespace BeFitApp.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nazwa")]
        public string Name { get; set; } = string.Empty;

        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}
