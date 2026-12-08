using System.ComponentModel.DataAnnotations;

namespace MVC_Demo_S04.ViewModels.Sessions
{
    public class CreateSessionViewModel
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Description must be between 2 and 200")]
        public string Description { get; set; } = default!;

        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }
    }
}