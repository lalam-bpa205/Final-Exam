using System.ComponentModel.DataAnnotations;

namespace FinalExam.Areas.Admin.ViewModels.Category
{
    public record UpdateCategoryVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required...")]
        [StringLength(20, ErrorMessage = "Name cannot be exceed 20 characters")]
        [MinLength(2, ErrorMessage = "Name should be contain at least 2 characters")]
        public string Name { get; set; }
    }
}
