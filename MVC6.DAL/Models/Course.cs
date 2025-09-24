namespace MVC6.DAL.Models
{
    public enum Categories
    {
        Frontend,
        Backend,
        Ai,
        Devops,
        Datascience,
        Mobile,
        cybersecurity,
        GraficDesign,
        UIUX,
        Marketing
    }
    public class Course
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public Categories Category { get; set; }
        public bool IsActive { get; set; }

        //navigation
        public int InstructorId { get; set; }
        public Instructor? Instructor { get; set; }
        public ICollection<Session>? Sessions { get; set; }


    }
}
