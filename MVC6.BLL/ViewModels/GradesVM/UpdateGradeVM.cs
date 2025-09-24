using System.ComponentModel.DataAnnotations;

namespace MVC6.BLL.ViewModels.GradesVM
{
	public class UpdateGradeVM : BaseGradeVM
	{
		[Required]
		public int Id { get; set; }
	}
}


