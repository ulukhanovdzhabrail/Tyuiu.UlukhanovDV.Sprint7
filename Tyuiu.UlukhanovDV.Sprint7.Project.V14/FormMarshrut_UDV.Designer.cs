namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    partial class FormMarshrut_UDV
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
            dataGridViewMarshrut_UDV = new DataGridView();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            Column11 = new DataGridViewTextBoxColumn();
            Column12 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMarshrut_UDV).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewMarshrut_UDV
            // 
            dataGridViewMarshrut_UDV.AllowUserToAddRows = false;
            dataGridViewMarshrut_UDV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMarshrut_UDV.Columns.AddRange(new DataGridViewColumn[] { Column7, Column8, Column9, Column10, Column11, Column12 });
            dataGridViewMarshrut_UDV.Dock = DockStyle.Fill;
            dataGridViewMarshrut_UDV.Location = new Point(0, 0);
            dataGridViewMarshrut_UDV.Name = "dataGridViewMarshrut_UDV";
            dataGridViewMarshrut_UDV.RowHeadersVisible = false;
            dataGridViewMarshrut_UDV.Size = new Size(734, 153);
            dataGridViewMarshrut_UDV.TabIndex = 0;
            dataGridViewMarshrut_UDV.CellContentClick += dataGridViewMarshrut_UDV_CellContentClick;
            // 
            // Column7
            // 
            Column7.HeaderText = "Номер маршрута";
            Column7.Name = "Column7";
            // 
            // Column8
            // 
            Column8.HeaderText = "Вид транспорта";
            Column8.Name = "Column8";
            // 
            // Column9
            // 
            Column9.HeaderText = "Начальная остановка";
            Column9.Name = "Column9";
            // 
            // Column10
            // 
            Column10.HeaderText = "Конечная остановка";
            Column10.Name = "Column10";
            // 
            // Column11
            // 
            Column11.HeaderText = "Время в пути";
            Column11.Name = "Column11";
            // 
            // Column12
            // 
            Column12.HeaderText = "Примечание";
            Column12.Name = "Column12";
            // 
            // Column1
            // 
            Column1.HeaderText = "Номер маршрута";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Вид транспорта";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Начальная остановка";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Конечная остановка";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Время в пути";
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "Примечание";
            Column6.Name = "Column6";
            // 
            // FormMarshrut_UDV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 153);
            Controls.Add(dataGridViewMarshrut_UDV);
            MaximumSize = new Size(750, 192);
            MinimumSize = new Size(750, 192);
            Name = "FormMarshrut_UDV";
            Text = "Маршруты";
            ((System.ComponentModel.ISupportInitialize)dataGridViewMarshrut_UDV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewMarshrut_UDV;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column11;
        private DataGridViewTextBoxColumn Column12;
    }
}