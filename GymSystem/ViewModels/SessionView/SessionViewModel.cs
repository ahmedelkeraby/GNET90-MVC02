using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.SessionView
{
    public class SessionViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; } = null!;

        [Display(Name = "Capacity")]
        public int Capacity { get; set; }

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Trainer")]
        public string TrainerName { get; set; } = null!;
        public string Status { get; set; } 

        public int TrainerId { get; set; }
        public string TimeRangeDisplay =>
      $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
        public TimeSpan Duration =>
       EndDate - StartDate;

        public string DurationDisplay
        {
            get
            {
                var hours = Duration.TotalHours;

                return hours >= 1
                    ? $"{(int)hours}h {Duration.Minutes:00}m"
                    : $"{Duration.TotalMinutes:0} min";
            }
        }


    }
}
