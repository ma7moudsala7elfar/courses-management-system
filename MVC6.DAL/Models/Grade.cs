using System.ComponentModel.DataAnnotations;

namespace MVC6.DAL.Models
{
	public class Grade
	{
		public int Id { get; set; }

		[Range(0, 100)]
		public int Value { get; set; }

		public int SessionId { get; set; }
		public Session? Session { get; set; }

		public int TraineeId { get; set; }
		public User? Trainee { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}


