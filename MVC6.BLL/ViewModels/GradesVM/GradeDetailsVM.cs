namespace MVC6.BLL.ViewModels.GradesVM
{
	public class GradeDetailsVM
	{
		public int Id { get; set; }
		public int Value { get; set; }
		public int SessionId { get; set; }
		public string? SessionTitle { get; set; }
		public int TraineeId { get; set; }
		public string? TraineeName { get; set; }
	}
}


