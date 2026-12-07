using System;

namespace HaimenHospital.Core.Models;

public record WorkingHours(DayOfWeek Day, TimeOnly Start, TimeOnly End);
public class Doctor : User
{
	public override Role Role => Role.Doctor;
	public string Speciality { get; set; } = "";
	public int ExperienceYears { get; set; }
	public int Room { get; set; }
	public string? PhotoPath { get; set; }
	public List<WorkingHours> Schedule { get; } = new();

	public bool IsAvailable(DayOfWeek day, TimeOnly time) => 
		Schedule.Any(h => h.Day == day && time >= h.Start && time < h.End);
}


