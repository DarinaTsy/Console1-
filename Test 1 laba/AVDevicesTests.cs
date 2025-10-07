using Microsoft.VisualStudio.TestTools.UnitTesting;
using Devices;

namespace Test_1_laba
{
    [TestClass]
    public class AVDevicesTests
    {
        [TestMethod]
        // Проверка конструктора: создаётся устройство и проверяется, что свойства установлены правильно
        public void Constructor_AVDevices() 
        {
            var device = new AVDevices("Sony", 200.5f);
            Assert.AreEqual("Sony", device.Firm);
            Assert.AreEqual(200.5f, device.Price);
        }

        [TestMethod]
        // Тест метода print: выводится информация о устройстве, проверяем содержимое вывода
        public void Print_AVDevices()
        {
            // Поскольку метод print пишет в консоль, можно перенаправить вывод и проверить содержимое.
            var device = new AVDevices("LG", 150f);
            using (var sw = new System.IO.StringWriter())
            {
                // Перенастраиваем стандартный вывод консоли на StringWriter. 
                //Все, что будет выводиться в Console, запишется в объект sw вместо стандартного вывода.
                Console.SetOut(sw);
                device.print();
                // Получаем весь накопленный текст из буфера sw как строку.
                var output = sw.ToString();

                // Проверяем, что вывод содержит подстроку "Фирма: LG". 
                // Это подтверждает, что в методе print была выведена информация о фирме устройства.
                Assert.IsTrue(output.Contains("Фирма: LG"));

                // Проверяем, что вывод содержит подстроку "Цена: 150".
                // Это подтверждает, что цена устройства также была выведена правильно в методе print.
                Assert.IsTrue(output.Contains("Цена: 150"));
            }
        }
    }
}