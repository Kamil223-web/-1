using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("введите размер массивов: ");
                int size = int.Parse(Console.ReadLine());

                if (size <= 0)
                {
                    Console.WriteLine("Ошибка:Размер массивов должен быть положительным числом!");
                    return;
                }

                double[] array1 = new double[size];
                double[] array2 = new double[size];
                double[] resultArray = new double[size];

                Console.WriteLine("Введите элементы первого массива:");
                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Элемент {i + 1}: ");
                    array1[i] = Convert.ToDouble(Console.ReadLine());
                }

                Console.WriteLine("Введите элементы второго массива:");
                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Элемент {i + 1}: ");
                    array2[i] = Convert.ToDouble(Console.ReadLine());
                }
                Console.WriteLine("Результат деления элементов первого массива на элементы второго:");
                for (int i = 0; i < size; i++)
                {
                    try
                    {
                        if (array2[i] == 0)
                        {
                            throw new DivideByZeroException();
                        }
                        resultArray[i] = array1[i] / array2[i];
                        Console.WriteLine($"[{i}] {array1[i]} / {array2[i]} = {resultArray[i]:F4}");
                    }
                    catch (DivideByZeroException)
                    {
                        Console.WriteLine($"[{i}] {array1[i]} / {array2[i]} = ОШИБКА: деление на ноль!");
                        resultArray[i] = double.NaN;
                    }
                }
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
