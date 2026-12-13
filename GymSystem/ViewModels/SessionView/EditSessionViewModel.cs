using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.SessionView
{
    public class EditSessionViewModel
    {
        [Required]
        [StringLength(500)]
        public string Description { get; set; } = null!;

      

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
