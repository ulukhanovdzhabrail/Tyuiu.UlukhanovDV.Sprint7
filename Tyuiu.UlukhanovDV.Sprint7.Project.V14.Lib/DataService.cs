namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14.Lib
{
    public class DataService
    {
        public string SearchMarchrute(string numberMarchrute)
        {
            string res = "";
            if (numberMarchrute == "1")
            {
                res += "Маршрут: 1" + ". Транспорт: Метро" + ". Начальная остановка: Северная" + ". Конечная остановка: Южная" + ". Время в пути: 20 мин" + ". Цена: 45руб" + ", Примечание: Основная линия";
            }
            else if (numberMarchrute == "5")
            {
                res += "Маршрут: 5" + ". Транспорт: Трамвай" + ". Начальная остановка: Центр" + ". Конечная остановка: Завод" + ". Время в пути: 30 мин" + ". Цена: 30руб" + ", Часы пик";
            }
            else if (numberMarchrute == "12")
            {
                res += "Маршрут: 12" + ". Транспорт: Троллейбус" + ". Начальная остановка: Университет" + ". Конечная остановка: Парк" + ". Время в пути: 35 мин" + ". Цена: 35руб" + ", Будние дни";
            }
            else if (numberMarchrute == "24")
            {
                res += "Маршрут: 24" + ". Транспорт: Маршрутное такси" + ". Начальная остановка: Рынок" + ". Конечная остановка: Жилой район" + ". Время в пути: 25 мин" + ". Цена: 50руб" + ", Экспресс";
            }
            else
            {
                res += "Маршрут: 101" + ". Транспорт: Автобус" + ". Начальная остановка: Вокзал" + ". Конечная остановка: Аэропорт" + ". Время в пути: 45 мин" + ". Цена: 40руб" + ", Работает ежедневно";
            }
            return res;
            


        }
        public string TextFromFile(string path)
        {
            string strLine = "";
            string res = "";
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    for (int i = 0; i < line.Length; i++)
                    {
                        if (char.IsDigit(line[i]))
                        {
                            strLine = strLine + line[i] + ",";
                        }
                    }
                    res = strLine.Remove(strLine.Length - 1);
                    strLine = "";
                }
            }
            return res;
        }

    }
    }
}
