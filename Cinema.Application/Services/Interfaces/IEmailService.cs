using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Application.Services.Interfaces
{
	public interface IEmailService
	{
		void SendEmail(string to, string subject, string body);
	}
}
