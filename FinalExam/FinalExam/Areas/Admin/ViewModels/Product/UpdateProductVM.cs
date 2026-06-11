using System.ComponentModel.DataAnnotations;

namespace FinalExam.Areas.Admin.ViewModels.Product
{
    public record UpdateProductVM
    {
        public int Id {  get; set; }
        [Required(ErrorMessage = "Name is required...")]
        [StringLength(40, ErrorMessage = "Name cannot be exceed 40 characters")]
        [MinLength(2, ErrorMessage = "Name should be contain at least 2 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required...")]
        [StringLength(300, ErrorMessage = "Description cannot be exceed 300 characters")]
        [MinLength(2, ErrorMessage = "Description should be contain at least 2 characters")]
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        [Required(ErrorMessage = "CategoryId is required...")]
        public int CategoryId { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
