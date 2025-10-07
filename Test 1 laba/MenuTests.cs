using Microsoft.VisualStudio.TestTools.UnitTesting;
using Devices;
using System;
using System.Collections.Generic;
using System.IO;

namespace Test_1_laba
{
    [TestClass]
    public class MenuTests
    {
        [TestMethod]
        public void AddTelevision_Menu()
        {
            var list = new List<AVDevices>(); //создание пустого списка устройств, куда будет добавлен телевизор.

            var input = new StringReader("Samsung\n8K_HD\n30\n20399\n"); //входные данные для имитации пользовательского ввода
            Console.SetIn(input); //Замена стандартного ввода консоли на имитационный ввод

            var resList = Menu.AddTelevision(list); //вызов метода добавления телевизора,
                                                    //который читает данные из консоли и возвращает обновлённый список

            Assert.AreEqual(1, resList.Count); //проверка что в финальном списке 1 объект
            Assert.IsInstanceOfType(resList[0], typeof(Television)); //проверка, что добавленный элемент — объект типа Television
            var tele = (Television)resList[0]; //приводим объект к типу Television

            // Проверим через вывод
            using (var sw = new StringWriter()) //перенаправка вывода метода print() в буфер для проверки
            {
                Console.SetOut(sw); //перенаправка стандартного вывода в буфер
                tele.print(); // метод print() для вывода информации о телевизоре
                var output = sw.ToString(); // весь вывод в строку

                Assert.IsTrue(output.Contains("Samsung")); //проверка необходимого содержания в выводе
                Assert.IsTrue(output.Contains("8K_HD"));
                Assert.IsTrue(output.Contains("30"));
                Assert.IsTrue(output.Contains("20399"));
            }
        }

        [TestMethod]
        public void AddRadio_Menu()
        {
            var list = new List<AVDevices>(); //создание пустого списка устройств, куда будет добавлено радио.

            var input = new StringReader("Yaesu\nL21\nOnline\n4799\n");
            Console.SetIn(input);

            var resList = Menu.AddRadio(list);

            Assert.AreEqual(1, resList.Count);
            Assert.IsInstanceOfType(resList[0], typeof(RadioReceiver));
            var radio = (RadioReceiver)resList[0];

            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);
                radio.print();
                var output = sw.ToString();

                Assert.IsTrue(output.Contains("Yaesu"));
                Assert.IsTrue(output.Contains("L21"));
                Assert.IsTrue(output.Contains("Online"));
                Assert.IsTrue(output.Contains("4799"));
            }
        }

        [TestMethod]
        public void PrintLIST_AllOut()
        {
            var list = new List<AVDevices>();
            list.Add(new Television("Sony", "16K", 34.6f, 35262f));
            list.Add(new RadioReceiver("Motorola", "V34C", "FM", 4524f));

            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);
                Menu.PrintLIST(list);
                var output = sw.ToString();

                Assert.IsTrue(output.Contains("Телевизор"));
                Assert.IsTrue(output.Contains("Радио"));
                Assert.IsTrue(output.Contains("Sony"));
                Assert.IsTrue(output.Contains("Motorola"));
            }
        }

        [TestMethod]
        public void DeleteLIST_Clean()
        {
            var list = new List<AVDevices>();
            list.Add(new Television("Sony", "16K", 34.6f, 4345f));
            Menu.DeleteLIST(list);
            Assert.AreEqual(0, list.Count);
        }
    }
}