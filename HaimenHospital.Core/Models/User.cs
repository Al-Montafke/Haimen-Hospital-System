using System;

namespace HaimenHospital.Core.Models;
public abstract class User
{
	public Guid UserId { get; init; } = Guid.NewGuid();
	public string Name { get; set; } = "";
	public string NationalId { get; set; } = "";
	public string Gender { get; set; } = "";
	public string Email { get; set; } = "";
	public DateOnly Birthday { get; set; }
	public string Ethnicity { get; set; } = "";
	public string PasswordHash { get; set; } = ""; // from iteration.salt.hash in reference to PasswordHasher
	public abstract Role Role { get; }
	public DateTime CreatedAt { get; set; }

	public int AgeOnly(DateOnly today)
	{
		int age = today.Year - Birthday.Year;
		if (Birthday > today.AddYears(-age)) age--; // In case birthday is not yet reached
		return age;
	}
	public int Age => AgeOnly(DateOnly.FromDateTime(DateTime.Today));
}


