using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessLogic.Interfaces;
using BusinessLogic.Services;
using Security.Auth.Models;

namespace Presentation.Services
{
    public class AuthUIService
    {
        private readonly IAuthService _authService;

        public AuthUIService(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<string> LoginAsync()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("✨ Авторизація\n");
            Console.ResetColor();

            Console.Write("Логін: ");
            string username = Console.ReadLine();

            Console.Write("Пароль: ");
            string password = Console.ReadLine();

            var token = await _authService.LoginAsync(username, password);
            return token;
        }

        public async Task AddUserAsync(string adminToken)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("👤 Новий користувач\n");
            Console.ResetColor();

            Console.Write("Логін нового користувача: ");
            var username = Console.ReadLine();

            Console.Write("Пароль нового користувача: ");
            var password = Console.ReadLine();

            Console.WriteLine("Виберіть роль: 1-Cook, 2-Waiter, 3-Manager, 4-Admin");
            var roleChoice = Console.ReadLine();
            string role = roleChoice switch
            {
                "1" => "Cook",
                "2" => "Waiter",
                "3" => "Manager",
                "4" => "Admin",
                _ => "User"
            };

            bool success = await _authService.AddUserAsync(username, password, role, adminToken);
            Console.WriteLine(success ? "Користувача додано ✅" : "Помилка ❌");
        }

        public async Task ShowUsersAsync(string adminToken)
        {
            Console.Clear();
            var users = await _authService.GetUsersAsync(adminToken);

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("👥 Список користувачів\n");
            Console.ResetColor();
            foreach (var user in users)
            {
                Console.WriteLine($"Логін: {user.UserName}, Роль: {user.Role}");
            }

            Console.WriteLine("Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public async Task DeleteUserAsync(string adminToken)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("🗑️ Видалення користувача\n");
            Console.ResetColor();

            Console.Write("Введіть логін користувача, якого потрібно видалити: ");
            string username = Console.ReadLine();

            Console.Write($"Ви впевнені, що хочете видалити користувача '{username}'? (+/-): ");
            var key = Console.ReadKey(intercept: true);
            Console.WriteLine();

            if (key.KeyChar != '+')
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("⚠️ Видалення скасовано.");
                Console.ResetColor();
                return;
            }

            bool success = await _authService.DeleteUserAsync(username, adminToken);

            if (success)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✅ Користувач '{username}' успішно видалений!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Не вдалося видалити користувача '{username}'.");
            }

            Console.ResetColor();
        }



    }
}
