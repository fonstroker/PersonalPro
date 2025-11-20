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
            try
            {
                string status = "0";
                do
                {
                    List<string> Vacancies = new List<string> { "Midle программист C#", "Системный аналитик", "Тестировщик игр" };

                    Console.WriteLine("Добро пожаловать в систему подбора персонала!");
                    string val;
                    do
                    {
                        Console.WriteLine($"Введите цифру:\n--1-- Для поиска вакансии\n--2-- Для публикации вакансии");
                        val = Console.ReadLine();
                    } while (val != "1" && val != "2");

                    if (val == "1")
                    {
                        Console.WriteLine("Введите ваше имя:");
                        string name = Console.ReadLine();

                        Console.WriteLine("Введите вашу специальность:");
                        string position = Console.ReadLine();

                        Console.WriteLine($"Добро пожаловать, {name}!");
                        Console.WriteLine($"Специальность: {position}");

                        Console.WriteLine("Список вакансий:");
                        for (int i = 0; i < Vacancies.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {Vacancies[i]}\n");
                        }
                        Console.WriteLine("Для завершения и сохранения введите 1, для перезагрузки введите любой символ");
                        status = Console.ReadLine();
                    }
                    else if (val == "2")
                    {
                        Console.WriteLine("Введите название вакансии:");
                        Vacancies.Add(Console.ReadLine());

                        Console.WriteLine("Для завершения и сохранения введите 1, для перезагрузки введите любой символ");
                        status = Console.ReadLine();
                    }
                    else
                    {
                        Console.WriteLine("Ошибка...");
                    }

                } while (status != "1");

                Console.ReadLine();
            } catch (Exception ex) { Console.WriteLine(ex.Message); }
        }
    }
}
