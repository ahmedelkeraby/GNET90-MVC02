namespace GymSystem.ViewModels.TrainerView
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        
        public string Gender { get; set; } = default!;
        public  DateTime HireDate { get; set; } = default!;
        public string sessions { get; set; } = default!;
    }
}
