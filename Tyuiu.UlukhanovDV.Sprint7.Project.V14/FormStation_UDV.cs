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
    public partial class FormStation_UDV : System.Windows.Forms.Form
    {
        public FormStation_UDV()
        {
            InitializeComponent();
        }
        private bool stopsTableFilled = false;


        private void dataGridViewStation_UDV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (stopsTableFilled) return;
            dataGridViewStation_UDV.Rows.Clear();
            dataGridViewStation_UDV.Rows.Add("Вокзал","101", "Начальная", "Крупный транспортный узел");
            dataGridViewStation_UDV.Rows.Add("Центр", "5", "Промежуточная", "Высокий пассажиропоток");
            dataGridViewStation_UDV.Rows.Add("Университет","12", "Начальная","Студенческий район");
            dataGridViewStation_UDV.Rows.Add("Парк", "12","Конечная","Зона отдыха");
            dataGridViewStation_UDV.Rows.Add("Рынок","24","Начальная","Торговая зона");
            dataGridViewStation_UDV.Rows.Add("Аэропорт", "101", "Конечная", "Международные рейсы");
            stopsTableFilled = true;
        }
    }
}
