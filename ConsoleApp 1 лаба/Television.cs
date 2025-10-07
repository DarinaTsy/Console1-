using System;

namespace Devices
{
    public class Television : AVDevices
    {
        public string screenResolution { get; set; }
        public float size { get; set; }

        // Конструктор Television
        public Television(string newFirm = "", string newScreenResolution = "", float newSize = 0.0f, float newPrice = 0.0f) : base(newFirm, newPrice)
        {
            screenResolution = newScreenResolution;
            size = newSize;
        }

        // Вывод информации об объекте
        public override void print()
        {
            Console.WriteLine("\nТелевизор: ");
            base.print();
            Console.WriteLine($"Разрешение экрана: {screenResolution}\n Размер: {size}");
        }
    }
}