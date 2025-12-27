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
    public partial class FormGrafic : Form
    {
        public FormGrafic()
        {
            InitializeComponent();
        }
        
        private void PlotTransportPrices(int startYear)
        {
            var plt = formsPlot_UDV.Plot;
            plt.Clear();


            double[] metroPrices = { 38, 42, 45 };
            double[] busPrices = { 32, 36, 40 };

            int len = metroPrices.Length;

            double[] years = new double[len];
            for (int i = 0; i < len; i++)
            {
                years[i] = startYear + i;
            }


            var metroScatter = plt.Add.Scatter(years, metroPrices);
            metroScatter.LineWidth = 2;
            metroScatter.MarkerSize = 5;
            metroScatter.Label = "Метро";


            var busScatter = plt.Add.Scatter(years, busPrices);
            busScatter.LineWidth = 2;
            busScatter.MarkerSize = 5;
            busScatter.Label = "Автобус";


            plt.Title("Изменение стоимости проезда");
            plt.XLabel("Год");
            plt.YLabel("Цена (₽)");


            plt.Axes.AutoScale();
            formsPlot_UDV.Refresh();
        }

        private void formsPlot_UDV_Load(object sender, EventArgs e)
        {

        }

        private void button_UDV_Click(object sender, EventArgs e)
        {
            PlotTransportPrices(2023);
        }
    }

}
