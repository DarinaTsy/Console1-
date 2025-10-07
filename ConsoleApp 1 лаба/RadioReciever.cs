using System;

namespace Devices
{
    public class RadioReceiver : AVDevices
    {
        public string model { get; set; }
        public string operatingMode { get; set; }
        //конструктор RadioReceiver
        public RadioReceiver(string newFirm = "", string newModel = "", string  newOperatingMode = "", float newPrice = 0.0f) : base(newFirm, newPrice)
        {
            model = newModel;
            operatingMode = newOperatingMode;
        }
        //вывод информации об объекте
        public override void print()
        {
            Console.WriteLine("\nРадио: ");
            base.print();
            Console.WriteLine($"Модель: {model} \n Режим работы: {operatingMode}");
        }
    }
}