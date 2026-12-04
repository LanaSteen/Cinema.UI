using Cinema.Domain.Interfaces;
using Cinema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Infrastructure.Repositories
{
	public class UserTestRepository : IUserRepository
	{
		private readonly string _ppath = "C:\\Users\\l4nst\\Desktop\\Cinema.UI\\Cinema.Infrastructure\\Data\\Usertest.txt";
		public void AddUser(User user)
		{
			File.AppendAllLines(_ppath, [user.ToString()]);
		}
	}
}
