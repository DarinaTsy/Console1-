using System;
using System.Collections.Generic;

namespace Devices
{
    public static class Menu
    {
        public static List<AVDevices> AddTelevision(List<AVDevices> liST)
        {
            Console.Write("Введите фирму: ");
            string firm = Console.ReadLine();
            Console.Write("Введите разрешение экрана: ");
            string screenResolution = Console.ReadLine();
            Console.Write("Введите размер телевизора: ");
            float size = float.Parse(Console.ReadLine());
            float price;
            while (true)
            {
                Console.Write("Введите цену: ");
                price = float.Parse(Console.ReadLine());
                if (price > 0)
                    break;
            }

            liST.Add(new Television(firm, screenResolution, size, price));
            return liST;
        }

        public static List<AVDevices> AddRadio(List<AVDevices> liST)
        {
            Console.Write("Введите фирму: ");
            string firm = Console.ReadLine();
            Console.Write("Введите модель: ");
            string model = Console.ReadLine();
            Console.Write("Введите режим работы: ");
            string operatingMode = Console.ReadLine();
            float price;
            while (true)
            {
                Console.Write("Введите цену: ");
                price = float.Parse(Console.ReadLine());
                if (price > 0)
                    break;
            }

            liST.Add(new RadioReceiver(firm, model, operatingMode, price));
            return liST;
        }
        public static List<AVDevices> AddDevice(List<AVDevices> liST)
        {
            Console.Write("Введите фирму: ");
            string firm = Console.ReadLine();
            float price;
            while (true)
            {
                Console.Write("Введите цену: ");
                price = float.Parse(Console.ReadLine());
                if(price > 0)
                    break;
            }
            liST.Add(new AVDevices(firm, price));
            return liST;
        }

        public static void PrintLIST(List <AVDevices> liST)
        {
            if (liST.Count == 0)
            {
                Console.WriteLine("Список пустой.\n");
            }
            else
            {
                Console.Write("\nСписок: \n");
                foreach (AVDevices obj in liST)
                    obj.print();
            }
        }

        public static void DeleteLIST(List <AVDevices> liST)
        {
            liST.Clear();
        }

        public static List<AVDevices> choice (int number, List<AVDevices> liST)
        {
            switch (number)
            {
                case 1:
                    liST = AddTelevision(liST);
                    break;
                case 2:
                    liST = AddRadio(liST);
                    break;
                case 3:
                    liST = AddDevice(liST);
                    break;
                case 4:
                    PrintLIST(liST);
                    break;
                case 5:
                    DeleteLIST(liST);
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Нет такого номера!\n");
                    break;
            }
            return liST;
        }
    }
}