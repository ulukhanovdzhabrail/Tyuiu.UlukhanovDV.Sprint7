using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    public partial class FormStatistic_UDV : Form
    {
        public FormStatistic_UDV()
        {
            InitializeComponent();
        }

        private void FormStatistic_UDV_Load(object sender, EventArgs e)
        {
            ShowAllStatistics();
        }

        private void textBoxStatistics_TextChanged(object sender, EventArgs e)
        {

        }
        private void ShowAllStatistics()
        {
            textBoxStatistics.Clear();

            Dictionary<string, double[]> transportPrices = new Dictionary<string, double[]>
        {
            { "Метро",        new double[] { 38, 42, 45 } },
            { "Автобус",      new double[] { 32, 36, 40 } },
            { "Трамвай",      new double[] { 30, 33, 36 } },
            { "Троллейбус",   new double[] { 31, 34, 37 } },
            { "Маршрутка",    new double[] { 45, 50, 55 } }
        };

            foreach (var transport in transportPrices)
            {
                textBoxStatistics.AppendText(
                    GetStatistics(transport.Key, transport.Value)
                );
            }
        }

        private string GetStatistics(string transportName, double[] prices)
        {
            string nl = Environment.NewLine;

            double min = prices.Min();
            double max = prices.Max();
            double avg = prices.Average();
            double growth = prices.Last() - prices.First();
            double percent = (growth / prices.First()) * 100;

            return
                transportName + nl +
                $"Минимальная цена: {min} ₽" + nl +
                $"Максимальная цена: {max} ₽" + nl +
                $"Средняя цена: {avg:F1} ₽" + nl +
                $"Рост за 3 года: {growth} ₽" + nl +
                $"Рост в процентах: {percent:F1} %" + nl + nl;
        }
    }
}
