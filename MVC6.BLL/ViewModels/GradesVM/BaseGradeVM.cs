using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.ViewModels.GradesVM
{
	public class BaseGradeVM
	{
		[Required(ErrorMessage = "Value is required")]
		[Range(0, 100, ErrorMessage = "Value must be between 0 and 100")]
		public int Value { get; set; }

		[Required(ErrorMessage = "Session is required")]
		public int? SessionId { get; set; }

		[Required(ErrorMessage = "Trainee is required")]
		public int? TraineeId { get; set; }
	}
}


