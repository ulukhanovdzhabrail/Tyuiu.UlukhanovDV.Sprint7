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
    public partial class FormMarshrut_UDV : Form
    {
        public FormMarshrut_UDV()
        {
            InitializeComponent();
        }
        private bool routesTableFilled = false;
        private void dataGridViewMarshrut_UDV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (routesTableFilled) return;
                dataGridViewMarshrut_UDV.Rows.Clear();
                dataGridViewMarshrut_UDV.Rows.Add( "101", "Автобус", "Вокзал", "Аэропорт", "45 мин", "Работает ежедневно");
                dataGridViewMarshrut_UDV.Rows.Add( "5","Трамвай", "Центр", "Завод", "30 мин", "Часы пик");
                dataGridViewMarshrut_UDV.Rows.Add("12", "Троллейбус","Университет", "Парк", "35 мин", "Будние дни" );
                dataGridViewMarshrut_UDV.Rows.Add("24", "Маршрутное такси","Рынок", "Жилой район","25 мин","Экспресс");
                dataGridViewMarshrut_UDV.Rows.Add( "1", "Метро", "Северная", "Южная", "20 мин", "Основная линия");

                routesTableFilled = true;
            }
        }
    }
}
