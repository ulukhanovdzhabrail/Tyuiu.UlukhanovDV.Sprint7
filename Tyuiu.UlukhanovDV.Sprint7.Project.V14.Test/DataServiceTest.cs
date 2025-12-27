using Tyuiu.UlukhanovDV.Sprint7.Project.V14.Lib;
namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string res = ds.SearchMarchrute("1");
            string wait = ("Маршрут: 1. Транспорт: Метро. Начальная остановка: Северная. Конечная остановка: Южная. Время в пути: 20 мин. Цена: 45руб, Примечание: Основная линия");
            Assert.AreEqual(res, wait);
        }
    }
}
