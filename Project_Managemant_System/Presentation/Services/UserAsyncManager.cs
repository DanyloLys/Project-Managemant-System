using System;
using System.Threading.Tasks;
using Presentation.Services;

namespace Presentation.Managers
{
    public class UserAsyncManager
    {
        private readonly AuthUIService _authUI;
        private readonly string _adminToken;

        public UserAsyncManager(AuthUIService authUI, string adminToken)
        {
            _authUI = authUI;
            _adminToken = adminToken;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 - Додати користувача");
                Console.WriteLine("2 - Переглянути користувачів");
                Console.WriteLine("3 - Видалити користувача");
                Console.WriteLine("0 - Вийти");
                Console.Write("Вибір: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await _authUI.AddUserAsync(_adminToken);
                        break;
                    case "2":
                        await _authUI.ShowUsersAsync(_adminToken);
                        break;
                    case "3":
                        await _authUI.DeleteUserAsync(_adminToken);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}