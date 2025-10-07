using Microsoft.VisualStudio.TestTools.UnitTesting;
using Devices;
using System; 

namespace Test_1_laba
{
    [TestClass]
    public class TelevisionTests
    {
        [TestMethod]
        public void Constructor_Television()
        {
            var tv = new Television("Samsung", "4K", 55f, 1000f);
            Assert.AreEqual("Samsung", tv.Firm);
            Assert.AreEqual(1000f, tv.Price);

            //проверка вывода, метода print для телевизора
            using (var sw = new System.IO.StringWriter())
            {
                Console.SetOut(sw);
                tv.print();
                var output = sw.ToString();
                Assert.IsTrue(output.Contains("Телевизор"));
                Assert.IsTrue(output.Contains("Фирма: Samsung"));
                Assert.IsTrue(output.Contains("Цена: 1000"));
                Assert.IsTrue(output.Contains("Разрешение экрана: 4K"));
                Assert.IsTrue(output.Contains("Размер: 55"));
            }
        }
    }
}