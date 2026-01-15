using ImageUploadToServer_MVC_App.Data;
using ImageUploadToServer_MVC_App.Models;
using ImageUploadToServer_MVC_App.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImageUploadToServer_MVC_App.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public StudentController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }
        public async  Task<IActionResult> Index()
        {
            List<Student>students= await _context.Students.ToListAsync();
            return View(students);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(StudentViewModel studentViewModel)
        {
            if (ModelState.IsValid)
            {
                if(studentViewModel.ImageName!=null)
                {
                    //unique file name creation
                    string fileName=Guid.NewGuid().ToString()+studentViewModel.ImageName.FileName;
                    //Combining hostroot with image directory where image to upload
                    string folder = Path.Combine(_webHostEnvironment.WebRootPath, "studentimages");
                    //Combining image directory with file name
                    string imagePath =Path.Combine(folder,fileName);
                    //uploading file
                    await studentViewModel.ImageName.CopyToAsync(new FileStream(imagePath,FileMode.Create));

                    //Add to database

                    Student student = new Student()
                    { 
                        Name = studentViewModel.Name,
                        Dob = studentViewModel.Dob,
                        Email = studentViewModel.Email,
                        ImageName=fileName
                    };
                    await _context.Students.AddAsync(student);
                    _context.SaveChanges();
                    TempData["message"] = "Student added successfully...";
                    return RedirectToAction("Index");
                }
                TempData["message"] = "Student added successfully...";
                return RedirectToAction("Index");
            }
            return View(studentViewModel);
        }
    }
}
