using System;

namespace HaimenHospital.Core.Models;
public class Patient: User
{
	public override Role Role => Role.Patient;
}
