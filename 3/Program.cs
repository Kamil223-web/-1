using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Введите размер массива: ");
                int size = int.Parse(Console.ReadLine());

                if (size <= 0)
                {
                    Console.WriteLine("Ошибка: Размер массива должен быть положительным числом!");
                    return;
                }

                int[] array = new int[size];

                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Введите элемент массива [{i}]: ");
                    array[i] = int.Parse(Console.ReadLine());
                }

                Console.WriteLine("Введенный массив:");
                for (int i = 0; i < size; i++)
                {
                    Console.Write($"{array[i]} ");
                }
                Console.WriteLine();
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введено не число!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла неизвестная ошибка: {ex.Message}");
            }
        }
    }
}
