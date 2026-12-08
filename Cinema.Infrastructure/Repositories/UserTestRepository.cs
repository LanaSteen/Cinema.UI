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

		public void DeleteUser(int id)
		{
			throw new NotImplementedException();
		}

		public User GetUserByEmail(string email)
		{
			throw new NotImplementedException();
		}

		public User GetUserById(int id)
		{
			throw new NotImplementedException();
		}

		public void UpdateUser(User user)
		{
			throw new NotImplementedException();
		}
	}
}
