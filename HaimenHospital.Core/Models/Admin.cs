using System;

namespace HaimenHospital.Core.Models;
public class Admin : User
{
	public override Role Role => Role.Admin;
}
