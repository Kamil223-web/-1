using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практика_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите целое число:");
            try
            {
                int number = int.Parse(Console.ReadLine());
                Console.WriteLine($"Вы ввели число: {number}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Введено не число!");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Произошла неизвестная ошибка{e.Message}");
            }
        }
    }
}
