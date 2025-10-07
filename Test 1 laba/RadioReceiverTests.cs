using Microsoft.VisualStudio.TestTools.UnitTesting;
using Devices;
using System;

namespace Test_1_laba
{
    [TestClass]
    public class RadioReceiverTests
    {
        [TestMethod]
        // Проверка конструктора: создаётся устройство и проверяется, что свойства установлены правильно
        public void Constructor_Radio()
        {
            var radio = new RadioReceiver("Panasonic", "ModelX", "FM", 300f);
            Assert.AreEqual("Panasonic", radio.Firm);
            Assert.AreEqual(300f, radio.Price);

            //проверка вывода, метода print для радио
            using (var sw = new System.IO.StringWriter())
            {
                Console.SetOut(sw);
                radio.print();
                var output = sw.ToString();
                Assert.IsTrue(output.Contains("Радио"));
                Assert.IsTrue(output.Contains("Фирма: Panasonic"));
                Assert.IsTrue(output.Contains("Цена: 300"));
                Assert.IsTrue(output.Contains("Модель: ModelX"));
                Assert.IsTrue(output.Contains("Режим работы: FM"));
            }
        }
    }
}