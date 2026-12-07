using System;

namespace HaimenHospital.Core.Models;
public class Receptionist : User
{
	public override Role Role => Role.Receptionist;
}
