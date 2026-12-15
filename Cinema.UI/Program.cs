using Cinema.Application.Services.Implementations;
using Cinema.Application.Services.Interfaces;
using Cinema.Domain.Interfaces;
using Cinema.Infrastructure.Repositories;
using Cinema.UI.Menus;
using Microsoft.Extensions.Configuration;

//solid

namespace Cinema.UI
{
	internal class Program
	{
		static void Main(string[] args)
		{
			IConfiguration configuration = new ConfigurationBuilder()
				.AddJsonFile("appsettings.json")
				.Build();
			IUserRepository	userRepository = new UserRespository();
			IEmailService emailSevrice = new EmailService(configuration);

			IUserService userService = new UserService(userRepository, emailSevrice);
			LogRepository logRepository = new LogRepository();
			UserMenu userMenu = new UserMenu();

	

			MainMenu menu = new MainMenu(userService, logRepository, configuration, userMenu);

			menu.Show();

		}
	}
}


//Microsoft.Extensions.Configuration
//Microsoft.Extensions.Configuration.Json
//Spectre.Console.Cli