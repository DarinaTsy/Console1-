
namespace Devices
{
    public class AVDevices
    {
        public string Firm { get; set; }
        public float Price { get; set; }
        public AVDevices(string newfirm = "", float newprice = 0.0f) // Конструктор AVDevice
        {
            Firm = newfirm;
            Price = newprice;
        }
        public virtual void print() // Вывод информации об объекте
        {

            Console.WriteLine($"\nФирма: {Firm}\n Цена: {Price}");
        }
    }
}