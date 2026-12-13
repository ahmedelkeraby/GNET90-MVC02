namespace GymSystem.Entites
{
    public class Session : BaseEntity
    {
        public string Description { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }   
        public Trainer Trainer { get; set; }
        public int TrainerID { get; set; }

    }
}
