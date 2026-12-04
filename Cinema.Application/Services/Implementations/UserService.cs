using Cinema.Application.Services.Interfaces;
using Cinema.Domain.Interfaces;
using Cinema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

//DI

namespace Cinema.Application.Services.Implementations
{
	public class UserService  : IUserService
	{

		private readonly IUserRepository _userRepository;

		public UserService(IUserRepository userRepository)
		{
			_userRepository = userRepository;
		}

		public void RegisterUser(User user)
		{
			// todo validationns
			_userRepository.AddUser(user);
		}
	}
}
