using System;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests;
public class UserTests
{
	[Fact]
	public void AgeOnly_IsOneLess_BeforeThisYearBirthday()
	{
		var p = new Patient { Birthday = new DateOnly(2000, 12, 10) };
		Assert.Equal(25, p.AgeOnly(new DateOnly(2026, 12, 7)));
	}

	[Fact]
	public void AgeOnly_CountsTheBirthdayItself()
	{
		var p = new Patient { Birthday = new DateOnly(2000, 12, 10) };
		Assert.Equal(26, p.AgeOnly(new DateOnly(2026, 12, 10)));
	}
	[Fact]
	public void Doctor_IsAvailable_OnlyInsideTheirHours()
	{
		var d = new Doctor();
		d.Schedule.Add(new WorkingHours(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(17, 0)));

		Assert.True(d.IsAvailable(DayOfWeek.Monday, new TimeOnly(10, 0)));
		Assert.False(d.IsAvailable(DayOfWeek.Monday, new TimeOnly(17, 0)));
		Assert.False(d.IsAvailable(DayOfWeek.Tuesday, new TimeOnly(10, 0)));
	}
}
