using System;
namespace Laba1and2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===========================================");
            Console.WriteLine("=== ПАМЯТКА: БЕЗОПАСНОСТЬ ЗА КОМПЬЮТЕРОМ ===");
            Console.WriteLine("===========================================\n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("1. ЭЛЕКТРОБЕЗОПАСНОСТЬ:");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" • Не трогайте провода и розетки мокрыми руками.");
            Console.WriteLine(" • Не ставьте еду и напитки рядом с техникой.");
            Console.WriteLine(" • Не пытайтесь самостоятельно разбирать компьютер.\n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("2. ОРГАНИЗАЦИЯ РАБОЧЕГО МЕСТА:");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" • Держите монитор на расстоянии 50-70 см от глаз.");
            Console.WriteLine(" • Держите спину прямо, опирайтесь на спинку стула.");
            Console.WriteLine(" • Обеспечьте хорошее освещение в комнате.\n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("3. РЕЖИМ РАБОТЫ И ЗДОРОВЬЕ:");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" • Делайте перерыв на 10-15 минут каждый час.");
            Console.WriteLine(" • Чаще моргайте и делайте гимнастику для глаз.");
            Console.WriteLine(" • Проветривайте комнату, где стоит компьютер.\n");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===========================================");
            Console.ResetColor();
            int num1;
            int num2;
            string userInput;
            string userName;
            string userLastName;
            Console.Write("Введите ваше имя: ");
            userName = Console.ReadLine();
            Console.Write("Введите ваше отчество: ");
            userLastName = Console.ReadLine();
            Console.WriteLine($"\nЗдравствуйте, {userName} {userLastName}! Добро пожаловать.\n");
            Console.WriteLine("Нажмите любую клавишу, чтобы перейти к меню...");
            Console.ReadKey();
            Console.Clear();
            while (true)
            {
                Console.WriteLine("Операции:");
                Console.WriteLine("1. +");
                Console.WriteLine("2. Выход");
                Console.Write("Ваш выбор: ");
                userInput = Console.ReadLine();
                if (userInput == "1")
                {
                    Console.Write("Введите первое число: ");
                    num1 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Введите второе число: ");
                    num2 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine($"Ответ: {num1 + num2}");

            
                }
                else if (userInput == "2")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Я не знаю такой операции");
                    Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
                    Console.ReadKey();
                }
                
            }
        }
    }
}
