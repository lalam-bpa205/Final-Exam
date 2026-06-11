using System.ComponentModel.DataAnnotations;

namespace FinalExam.ViewModels.Account
{
    public record RegisterVM
    {

        [Required(ErrorMessage = "UserName is required...")]
        [StringLength(20, ErrorMessage = "UserName cannot be exceed 20 characters")]
        [MinLength(2, ErrorMessage = "UserName should be contain at least 2 characters")]
        public string UserName {  get; set; }

        [Required(ErrorMessage = "Name is required...")]
        [StringLength(20, ErrorMessage = "Name cannot be exceed 20 characters")]
        [MinLength(2, ErrorMessage = "Name should be contain at least 2 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is required...")]
        [StringLength(40, ErrorMessage = "Surname cannot be exceed 40 characters")]
        [MinLength(2, ErrorMessage = "Surname should be contain at least 2 characters")]
        public string Surname {  get; set; }
        [Required(ErrorMessage = "Email is required...")]
        [EmailAddress(ErrorMessage ="Email is not valid")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required...")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required(ErrorMessage = "ConfirmPassword is required...")]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage ="Password do not match")]
        public string ConfirmPassword {  get; set; }
    }
}
