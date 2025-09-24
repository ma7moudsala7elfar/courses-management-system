namespace MVC6.BLL.ViewModels.Session
{
    public class SessionDetailVM
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? CourseId { get; set; }
        public string? CourseTitle { get; set; }
       
    }
}
