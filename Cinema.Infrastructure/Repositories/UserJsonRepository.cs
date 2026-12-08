using Cinema.Domain.Interfaces;
using Cinema.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Nodes;

namespace Cinema.Infrastructure.Repositories
{
	public class UserJsonRepository : IUserRepository
	{

		private readonly string _path = "C:\\Users\\l4nst\\Desktop\\Cinema.UI\\Cinema.Infrastructure\\Data\\User.json";
		public void AddUser(User user)
		{
			// json serialization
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
