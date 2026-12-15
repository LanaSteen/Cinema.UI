using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Domain.Models
{
	public class User
	{
		public int Id { get; set; }
		public string? UserName { get; set; } = string.Empty;	
		public string? Email { get; set; }
		public string? Password { get; set; }

		public bool IsActive { get; set; } = true;

		public string VerificationCode { get; set; }
		public bool IsVerified { get; set; } = false;

		public UserRole Role { get; set; } = UserRole.User;

		public override string? ToString()
		{
			return $"{Id}|{UserName}|{Email}|{Password}|{IsActive}|{VerificationCode}|{IsVerified}|{Role}";
		}
	}


	public enum UserRole
	{
		Admin,
		User 
	}
}
