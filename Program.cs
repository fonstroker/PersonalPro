using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalPro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в систему подбора персонала!");
            Console.WriteLine("Введите ваше имя:");
            string name = Console.ReadLine();

            Console.WriteLine("Введите вашу специальность:");
            string position = Console.ReadLine();

            Console.WriteLine($"Добро пожаловать, {name}!");
            Console.WriteLine($"Специальность: {position}");

            Console.WriteLine("\nДоступные вакансии:");
            Console.WriteLine("1. Разработчик C#");
            Console.WriteLine("2. Менеджер проектов");
            Console.WriteLine("3. Тестировщик");

            Console.ReadLine();
        }
    }
}
