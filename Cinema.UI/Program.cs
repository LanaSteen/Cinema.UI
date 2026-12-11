using Cinema.Application.Services.Implementations;
using Cinema.Application.Services.Interfaces;
using Cinema.Domain.Interfaces;
using Cinema.Infrastructure.Repositories;
using Cinema.UI.Menus;

//solid

namespace Cinema.UI
{
	internal class Program
	{
		static void Main(string[] args)
		{
			IUserRepository	userRepository = new UserRespository();
			IEmailService emailSevrice = new EmailService();

			IUserService userService = new UserService(userRepository, emailSevrice);


			MainMenu menu = new MainMenu(userService);

			menu.Show();

		}
	}
}
