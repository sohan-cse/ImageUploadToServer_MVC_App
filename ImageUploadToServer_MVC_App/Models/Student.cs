using System.ComponentModel.DataAnnotations;

namespace ImageUploadToServer_MVC_App.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly Dob {  get; set; }
        public string Email { get; set; }
        public string ImageName { get; set; }

    }
}
