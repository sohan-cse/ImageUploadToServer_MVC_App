using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ImageUploadToServer_MVC_App.ViewModel
{
    public class StudentViewModel
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [Required]
        [DisplayName("Student Name")]
        public string Name { get; set; }
        [Required]
        [DisplayName("Date of Birth")]
        public DateOnly Dob { get; set; }
        [EmailAddress]
        [DisplayName("Email Id")]
        public string Email { get; set; }
        [Required]
        [DisplayName("Student Photo")]
        public IFormFile ?ImageName { get; set; }
    }
}
