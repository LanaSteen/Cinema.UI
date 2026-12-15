using Cinema.Application.DTOs;
using Cinema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Application.Services.Interfaces
{
	public interface IUserService
	{
		void RegisterUser(RegisterUserDTO user);

		void LogInUser(string email, string password);
		User GetUserByEmail(string email);
		void UpdateUser(User user);
	}
}
