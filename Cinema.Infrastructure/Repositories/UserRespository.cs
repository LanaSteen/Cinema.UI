
using Cinema.Domain.Interfaces;
using Cinema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Infrastructure.Repositories
{
	public class UserRespository : IUserRepository
	{

		private readonly string _path = "C:\\Users\\l4nst\\Desktop\\Cinema.UI\\Cinema.Infrastructure\\Data\\User.txt";


		public void AddUser(User user)
		{
			File.AppendAllLines(_path, [user.ToString()]);
		}

	}
}
