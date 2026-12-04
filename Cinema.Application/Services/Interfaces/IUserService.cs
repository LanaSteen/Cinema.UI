using Cinema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Application.Services.Interfaces
{
	public interface IUserService
	{
		void RegisterUser(User user);
	}
}
