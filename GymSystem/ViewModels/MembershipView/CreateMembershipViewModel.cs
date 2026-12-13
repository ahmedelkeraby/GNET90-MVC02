using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels.MembershipView
{
    public class CreateMembershipViewModel
    {
        [Display(Name = "MemberId")]
        [Range(1,int.MaxValue,ErrorMessage = "Please Choose a Member")]
        public int MemberId { get; set; }
        [Display(Name = "PLanId")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Plan")]
        public int PlanId { get; set; } = default!;
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }
    }
}
