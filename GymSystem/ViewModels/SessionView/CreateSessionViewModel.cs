using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.SessionView
{
    public class CreateSessionViewModel
    {
        [Required]
        [StringLength(500)]
        public string Description { get; set; } = null!;

        [Required]
        [Range(1, 25)]
        public int Capacity { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Required]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }
    }
}
