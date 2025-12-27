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
    public partial class FormTransport_UDV : System.Windows.Forms.Form
    {
        public FormTransport_UDV()
        {
            InitializeComponent();
        }

        private void dataGridViewTransport_UDV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridViewTransport_UDV.Rows.Clear();
            dataGridViewTransport_UDV.Rows.Add( "Автобус", "40 ₽","06:00 – 23:00",  "40");
            dataGridViewTransport_UDV.Rows.Add( "Троллейбус",  "35 ₽", "06:30 – 22:30", "35");
            dataGridViewTransport_UDV.Rows.Add( "Трамвай", "30 ₽", "05:30 – 23:30", "50" );
            dataGridViewTransport_UDV.Rows.Add( "Маршрутное такси", "50 ₽","06:00 – 21:00", "18" );
            dataGridViewTransport_UDV.Rows.Add("Метро", "45 ₽", "05:45 – 00:30", "300" );
            dataGridViewTransport_UDV.Rows.Add( "Электробус", "40 ₽", "06:00 – 22:00","45");           
        }

        private void FormTransport_UDV_Load(object sender, EventArgs e)
        {
        
        }
    }
}
