namespace MVC6.BLL.ViewModels.Session
{
    public class SessionVM
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? CourseId { get; set; }
        public string? CourseTitle { get; set; }
    }
}
