using System.ComponentModel.DataAnnotations;

namespace MVC6.DAL.Models
{
    public enum Specialization
    {
        [Display(Name = "Frontend Developer")]
        Frontend_Developer,

        [Display(Name = "Backend Developer")]
        Backend_Developer,

        [Display(Name = "AI Engineer")]
        Ai_Engineer,

        [Display(Name = "DevOps Engineer")]
        Devops_Engineer,

        [Display(Name = "Mobile Developer")]
        Mobile_Developer,

        [Display(Name = "Graphic Designer")]
        GraficDesigner,

        [Display(Name = "UI/UX Designer")]
        UIUX_Designer,

        [Display(Name = "Marketing Specialist")]
        Marketing_Specialist
    }
    public class Instructor
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Specialization Specialization { get; set; }
        public bool IsActive { get; set; } = true;

        //navigation
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
