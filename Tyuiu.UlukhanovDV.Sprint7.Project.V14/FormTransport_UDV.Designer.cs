namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    partial class FormTransport_UDV
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            dataGridViewTransport_UDV = new DataGridView();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTransport_UDV).BeginInit();
            SuspendLayout();
            // 
            // Column1
            // 
            Column1.HeaderText = "Вид транспорта";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Стоимость проезда";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Расписание";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Количество мест";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // dataGridViewTransport_UDV
            // 
            dataGridViewTransport_UDV.AllowUserToAddRows = false;
            dataGridViewTransport_UDV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTransport_UDV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTransport_UDV.Columns.AddRange(new DataGridViewColumn[] { Column5, Column6, Column7, Column8 });
            dataGridViewTransport_UDV.Dock = DockStyle.Fill;
            dataGridViewTransport_UDV.Location = new Point(0, 0);
            dataGridViewTransport_UDV.Name = "dataGridViewTransport_UDV";
            dataGridViewTransport_UDV.ReadOnly = true;
            dataGridViewTransport_UDV.RowHeadersVisible = false;
            dataGridViewTransport_UDV.Size = new Size(405, 197);
            dataGridViewTransport_UDV.TabIndex = 0;
            dataGridViewTransport_UDV.CellContentClick += dataGridViewTransport_UDV_CellContentClick;
            // 
            // Column5
            // 
            Column5.HeaderText = "Вид транспорта";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.HeaderText = "Стоимость поездки";
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column7
            // 
            Column7.HeaderText = "Расписание";
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // Column8
            // 
            Column8.HeaderText = "Количество мест";
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            // 
            // FormTransport_UDV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(405, 197);
            Controls.Add(dataGridViewTransport_UDV);
            MaximumSize = new Size(421, 236);
            MinimumSize = new Size(421, 236);
            Name = "FormTransport_UDV";
            Text = "Вид транспорта";
            Load += FormTransport_UDV_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewTransport_UDV).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridView dataGridViewTransport_UDV;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
    }
}