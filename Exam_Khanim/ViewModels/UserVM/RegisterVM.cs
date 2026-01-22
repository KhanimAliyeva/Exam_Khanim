using System.ComponentModel.DataAnnotations;

namespace Exam_Khanim.ViewModels.UserVM
{
    public class RegisterVM
    {
        [Required,MaxLength(256)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string Fullname { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;


        [Required, DataType(DataType.Password),Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;

    }
}
