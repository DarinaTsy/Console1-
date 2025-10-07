using System;
using System.Collections.Generic;

namespace Devices
{
    class Program
    {
        static void Main(string[] args)
        {
            List<AVDevices> listOfDevices = new List<AVDevices>();
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("1 - Добавить телевизор\n2 - Добавить радио\n3 - Добавить прибор\n4 - Вывести список\n5 - Завершить работу\n");

            while (true)
            {
                Console.Write("\nВведите число от 1 до 4: ");
                int number = int.Parse(Console.ReadLine());
                Console.Write("\n");
                listOfDevices = Menu.choice(number, listOfDevices);
            }
        }
    }
}